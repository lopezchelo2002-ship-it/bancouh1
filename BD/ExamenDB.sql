/* =====================================================================
   ExamenDB.sql  -  Plataforma de examenes (ASP.NET WebForms + SQL Server)
   Se ejecuta de principio a fin en un servidor limpio (SQL Server 2016+).
   ATENCION: si ya existe la base ExamenDB, se BORRA y se vuelve a crear.

   DECISIONES DE DISENO (justificacion R2)
   1. Usuario guarda ClaveHash + ClaveSalt (PBKDF2-SHA256, 100000 vueltas).
      Nunca se guarda la clave. El hash se calcula en la capa logica (C#).
   2. Persona (datos del ser humano) se separa de Usuario (credenciales y rol).
   3. Intento representa un examen realizado por un usuario: cuando empezo,
      cuando termino, la nota y su estado (EnCurso / Finalizado).
   4. IntentoPregunta congela QUE preguntas y EN QUE ORDEN tiene cada intento.
      Si luego el admin cambia el banco, los intentos viejos no se alteran.
   5. IntentoRespuesta guarda la opcion elegida por pregunta. Su clave
      primaria (IntentoID, PreguntaID) impide dos respuestas a la misma
      pregunta: elegir de nuevo reemplaza la anterior.
   6. Un indice unico filtrado garantiza UNA sola respuesta correcta por
      pregunta desde la propia base de datos.
   7. Los procedimientos de examen reciben el UsuarioID y verifican que el
      intento le pertenezca; ninguno devuelve EsCorrecta mientras el examen
      esta en curso, para que no se pueda ver la clave de respuestas.
   8. La nota la CALCULA la capa logica (C#) y se guarda con
      usp_Intento_GuardarNota, que solo funciona una vez por intento.
   9. Los errores de validacion se lanzan con THROW (50001 en adelante) y
      un mensaje claro que la capa logica puede mostrar.
   ===================================================================== */

USE master;
GO

IF DB_ID('ExamenDB') IS NOT NULL
BEGIN
    ALTER DATABASE ExamenDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ExamenDB;
END;
GO

CREATE DATABASE ExamenDB;
GO

USE ExamenDB;
GO

/* =========================  TABLAS  ========================= */

CREATE TABLE dbo.Roles
(
    RolID  INT IDENTITY(1,1) NOT NULL,
    Nombre VARCHAR(50) NOT NULL,
    CONSTRAINT PK_Roles PRIMARY KEY (RolID),
    CONSTRAINT UQ_Roles_Nombre UNIQUE (Nombre)
);
GO

CREATE TABLE dbo.Tipo
(
    TipoID INT IDENTITY(1,1) NOT NULL,
    Nombre VARCHAR(80) NOT NULL,
    CONSTRAINT PK_Tipo PRIMARY KEY (TipoID),
    CONSTRAINT UQ_Tipo_Nombre UNIQUE (Nombre)
);
GO

CREATE TABLE dbo.Persona
(
    PersonaID INT IDENTITY(1,1) NOT NULL,
    Nombre    VARCHAR(100) NOT NULL,
    Apellido  VARCHAR(100) NOT NULL,
    Telefono  VARCHAR(20) NULL,
    CONSTRAINT PK_Persona PRIMARY KEY (PersonaID)
);
GO

CREATE TABLE dbo.Usuario
(
    UsuarioID INT IDENTITY(1,1) NOT NULL,
    PersonaID INT NOT NULL,
    RolID     INT NOT NULL,
    Correo    VARCHAR(100) NOT NULL,
    ClaveHash VARBINARY(32) NOT NULL,
    ClaveSalt VARBINARY(16) NOT NULL,
    Activo    BIT NOT NULL CONSTRAINT DF_Usuario_Activo DEFAULT 1,
    CONSTRAINT PK_Usuario PRIMARY KEY (UsuarioID),
    CONSTRAINT UQ_Usuario_Correo UNIQUE (Correo),
    CONSTRAINT FK_Usuario_Persona FOREIGN KEY (PersonaID) REFERENCES dbo.Persona(PersonaID),
    CONSTRAINT FK_Usuario_Roles FOREIGN KEY (RolID) REFERENCES dbo.Roles(RolID)
);
GO

CREATE TABLE dbo.Pregunta
(
    PreguntaID INT IDENTITY(1,1) NOT NULL,
    TipoID     INT NOT NULL,
    Enunciado  VARCHAR(500) NOT NULL,
    Activa     BIT NOT NULL CONSTRAINT DF_Pregunta_Activa DEFAULT 1,
    CONSTRAINT PK_Pregunta PRIMARY KEY (PreguntaID),
    CONSTRAINT FK_Pregunta_Tipo FOREIGN KEY (TipoID) REFERENCES dbo.Tipo(TipoID)
);
GO

CREATE TABLE dbo.Respuesta
(
    RespuestaID INT IDENTITY(1,1) NOT NULL,
    PreguntaID  INT NOT NULL,
    Texto       VARCHAR(300) NOT NULL,
    EsCorrecta  BIT NOT NULL CONSTRAINT DF_Respuesta_EsCorrecta DEFAULT 0,
    CONSTRAINT PK_Respuesta PRIMARY KEY (RespuestaID),
    CONSTRAINT FK_Respuesta_Pregunta FOREIGN KEY (PreguntaID) REFERENCES dbo.Pregunta(PreguntaID)
);
GO

-- Una sola respuesta correcta por pregunta (regla garantizada por la BD).
CREATE UNIQUE INDEX UX_Respuesta_UnicaCorrecta
    ON dbo.Respuesta (PreguntaID) WHERE EsCorrecta = 1;
GO

CREATE TABLE dbo.Intento
(
    IntentoID   INT IDENTITY(1,1) NOT NULL,
    UsuarioID   INT NOT NULL,
    FechaInicio DATETIME NOT NULL CONSTRAINT DF_Intento_Inicio DEFAULT GETDATE(),
    FechaFin    DATETIME NULL,
    Nota        DECIMAL(5,2) NULL,
    Aciertos    INT NULL,
    Estado      VARCHAR(20) NOT NULL CONSTRAINT DF_Intento_Estado DEFAULT 'EnCurso',
    CONSTRAINT PK_Intento PRIMARY KEY (IntentoID),
    CONSTRAINT FK_Intento_Usuario FOREIGN KEY (UsuarioID) REFERENCES dbo.Usuario(UsuarioID),
    CONSTRAINT CK_Intento_Estado CHECK (Estado IN ('EnCurso', 'Finalizado')),
    CONSTRAINT CK_Intento_Nota CHECK (Nota IS NULL OR (Nota >= 0 AND Nota <= 100))
);
GO

CREATE TABLE dbo.IntentoPregunta
(
    IntentoID  INT NOT NULL,
    PreguntaID INT NOT NULL,
    Orden      INT NOT NULL,
    CONSTRAINT PK_IntentoPregunta PRIMARY KEY (IntentoID, PreguntaID),
    CONSTRAINT UQ_IntentoPregunta_Orden UNIQUE (IntentoID, Orden),
    CONSTRAINT FK_IntentoPregunta_Intento FOREIGN KEY (IntentoID) REFERENCES dbo.Intento(IntentoID),
    CONSTRAINT FK_IntentoPregunta_Pregunta FOREIGN KEY (PreguntaID) REFERENCES dbo.Pregunta(PreguntaID)
);
GO

CREATE TABLE dbo.IntentoRespuesta
(
    IntentoID   INT NOT NULL,
    PreguntaID  INT NOT NULL,
    RespuestaID INT NOT NULL,
    FechaRespuesta DATETIME NOT NULL CONSTRAINT DF_IntentoRespuesta_Fecha DEFAULT GETDATE(),
    CONSTRAINT PK_IntentoRespuesta PRIMARY KEY (IntentoID, PreguntaID),
    CONSTRAINT FK_IntentoRespuesta_IntentoPregunta FOREIGN KEY (IntentoID, PreguntaID)
        REFERENCES dbo.IntentoPregunta(IntentoID, PreguntaID),
    CONSTRAINT FK_IntentoRespuesta_Respuesta FOREIGN KEY (RespuestaID) REFERENCES dbo.Respuesta(RespuestaID)
);
GO

/* ==================  PROCEDIMIENTOS: ROLES  ================== */

CREATE PROCEDURE dbo.usp_Roles_Crear @Nombre VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Roles WHERE Nombre = @Nombre)
        THROW 50001, 'Ya existe un rol con ese nombre.', 1;
    INSERT INTO dbo.Roles (Nombre) VALUES (@Nombre);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS RolID;
END;
GO

CREATE PROCEDURE dbo.usp_Roles_Consultar @RolID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT RolID, Nombre FROM dbo.Roles
    WHERE @RolID IS NULL OR RolID = @RolID
    ORDER BY Nombre;
END;
GO

CREATE PROCEDURE dbo.usp_Roles_Modificar @RolID INT, @Nombre VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Roles WHERE Nombre = @Nombre AND RolID <> @RolID)
        THROW 50001, 'Ya existe un rol con ese nombre.', 1;
    UPDATE dbo.Roles SET Nombre = @Nombre WHERE RolID = @RolID;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

CREATE PROCEDURE dbo.usp_Roles_Borrar @RolID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE RolID = @RolID)
        THROW 50002, 'No se puede borrar: hay usuarios con este rol.', 1;
    DELETE FROM dbo.Roles WHERE RolID = @RolID;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

/* ==================  PROCEDIMIENTOS: TIPO  ================== */

CREATE PROCEDURE dbo.usp_Tipo_Crear @Nombre VARCHAR(80)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Tipo WHERE Nombre = @Nombre)
        THROW 50003, 'Ya existe un tipo con ese nombre.', 1;
    INSERT INTO dbo.Tipo (Nombre) VALUES (@Nombre);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS TipoID;
END;
GO

CREATE PROCEDURE dbo.usp_Tipo_Consultar @TipoID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TipoID, Nombre FROM dbo.Tipo
    WHERE @TipoID IS NULL OR TipoID = @TipoID
    ORDER BY Nombre;
END;
GO

CREATE PROCEDURE dbo.usp_Tipo_Modificar @TipoID INT, @Nombre VARCHAR(80)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Tipo WHERE Nombre = @Nombre AND TipoID <> @TipoID)
        THROW 50003, 'Ya existe un tipo con ese nombre.', 1;
    UPDATE dbo.Tipo SET Nombre = @Nombre WHERE TipoID = @TipoID;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

CREATE PROCEDURE dbo.usp_Tipo_Borrar @TipoID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Pregunta WHERE TipoID = @TipoID)
        THROW 50004, 'No se puede borrar: hay preguntas de este tipo.', 1;
    DELETE FROM dbo.Tipo WHERE TipoID = @TipoID;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

/* ==================  PROCEDIMIENTOS: PERSONA  ================== */

CREATE PROCEDURE dbo.usp_Persona_Crear
    @Nombre VARCHAR(100), @Apellido VARCHAR(100), @Telefono VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Persona (Nombre, Apellido, Telefono) VALUES (@Nombre, @Apellido, @Telefono);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS PersonaID;
END;
GO

CREATE PROCEDURE dbo.usp_Persona_Consultar @PersonaID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT PersonaID, Nombre, Apellido, Telefono FROM dbo.Persona
    WHERE @PersonaID IS NULL OR PersonaID = @PersonaID
    ORDER BY Apellido, Nombre;
END;
GO

CREATE PROCEDURE dbo.usp_Persona_Modificar
    @PersonaID INT, @Nombre VARCHAR(100), @Apellido VARCHAR(100), @Telefono VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Persona SET Nombre = @Nombre, Apellido = @Apellido, Telefono = @Telefono
    WHERE PersonaID = @PersonaID;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

CREATE PROCEDURE dbo.usp_Persona_Borrar @PersonaID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE PersonaID = @PersonaID)
        THROW 50005, 'No se puede borrar: la persona tiene un usuario asociado.', 1;
    DELETE FROM dbo.Persona WHERE PersonaID = @PersonaID;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

/* ==================  PROCEDIMIENTOS: USUARIO  ================== */

CREATE PROCEDURE dbo.usp_Usuario_Crear
    @PersonaID INT, @RolID INT, @Correo VARCHAR(100),
    @ClaveHash VARBINARY(32), @ClaveSalt VARBINARY(16)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE Correo = @Correo)
        THROW 50006, 'Ya existe un usuario con ese correo.', 1;
    INSERT INTO dbo.Usuario (PersonaID, RolID, Correo, ClaveHash, ClaveSalt)
    VALUES (@PersonaID, @RolID, @Correo, @ClaveHash, @ClaveSalt);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS UsuarioID;
END;
GO

-- Nunca devuelve hash ni sal.
CREATE PROCEDURE dbo.usp_Usuario_Consultar @UsuarioID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT U.UsuarioID, U.PersonaID, U.RolID, U.Correo, U.Activo,
           P.Nombre, P.Apellido, R.Nombre AS NombreRol
    FROM dbo.Usuario U
    INNER JOIN dbo.Persona P ON P.PersonaID = U.PersonaID
    INNER JOIN dbo.Roles R ON R.RolID = U.RolID
    WHERE @UsuarioID IS NULL OR U.UsuarioID = @UsuarioID
    ORDER BY P.Apellido, P.Nombre;
END;
GO

CREATE PROCEDURE dbo.usp_Usuario_Modificar
    @UsuarioID INT, @PersonaID INT, @RolID INT, @Correo VARCHAR(100), @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE Correo = @Correo AND UsuarioID <> @UsuarioID)
        THROW 50006, 'Ya existe un usuario con ese correo.', 1;
    UPDATE dbo.Usuario
    SET PersonaID = @PersonaID, RolID = @RolID, Correo = @Correo, Activo = @Activo
    WHERE UsuarioID = @UsuarioID;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

CREATE PROCEDURE dbo.usp_Usuario_CambiarClave
    @UsuarioID INT, @ClaveHash VARBINARY(32), @ClaveSalt VARBINARY(16)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Usuario SET ClaveHash = @ClaveHash, ClaveSalt = @ClaveSalt
    WHERE UsuarioID = @UsuarioID;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

CREATE PROCEDURE dbo.usp_Usuario_Borrar @UsuarioID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Intento WHERE UsuarioID = @UsuarioID)
        THROW 50007, 'No se puede borrar: el usuario tiene intentos de examen. Desactivelo en su lugar.', 1;
    DELETE FROM dbo.Usuario WHERE UsuarioID = @UsuarioID;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

-- Para el login: la capa logica compara el hash. Devuelve 0 filas si el correo no existe.
CREATE PROCEDURE dbo.usp_Usuario_ObtenerParaLogin @Correo VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT U.UsuarioID, U.RolID, R.Nombre AS NombreRol, U.Activo,
           U.ClaveHash, U.ClaveSalt,
           P.Nombre + ' ' + P.Apellido AS NombreCompleto
    FROM dbo.Usuario U
    INNER JOIN dbo.Persona P ON P.PersonaID = U.PersonaID
    INNER JOIN dbo.Roles R ON R.RolID = U.RolID
    WHERE U.Correo = @Correo;
END;
GO

/* ============  PROCEDIMIENTOS: PREGUNTA y RESPUESTA  ============ */

CREATE PROCEDURE dbo.usp_Pregunta_Crear @TipoID INT, @Enunciado VARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES (@TipoID, @Enunciado);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS PreguntaID;
END;
GO

CREATE PROCEDURE dbo.usp_Pregunta_Consultar @PreguntaID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Q.PreguntaID, Q.TipoID, T.Nombre AS NombreTipo, Q.Enunciado, Q.Activa,
           (SELECT COUNT(*) FROM dbo.Respuesta R WHERE R.PreguntaID = Q.PreguntaID) AS CantidadRespuestas
    FROM dbo.Pregunta Q
    INNER JOIN dbo.Tipo T ON T.TipoID = Q.TipoID
    WHERE @PreguntaID IS NULL OR Q.PreguntaID = @PreguntaID
    ORDER BY Q.PreguntaID;
END;
GO

CREATE PROCEDURE dbo.usp_Pregunta_Modificar
    @PreguntaID INT, @TipoID INT, @Enunciado VARCHAR(500), @Activa BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Pregunta SET TipoID = @TipoID, Enunciado = @Enunciado, Activa = @Activa
    WHERE PreguntaID = @PreguntaID;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

-- Borra la pregunta junto con sus opciones, salvo que ya se haya usado en un intento.
CREATE PROCEDURE dbo.usp_Pregunta_Borrar @PreguntaID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF EXISTS (SELECT 1 FROM dbo.IntentoPregunta WHERE PreguntaID = @PreguntaID)
        THROW 50010, 'No se puede borrar: la pregunta ya se uso en examenes. Desactivela en su lugar.', 1;
    BEGIN TRANSACTION;
        DELETE FROM dbo.Respuesta WHERE PreguntaID = @PreguntaID;
        DELETE FROM dbo.Pregunta WHERE PreguntaID = @PreguntaID;
        SELECT @@ROWCOUNT AS FilasAfectadas;
    COMMIT TRANSACTION;
END;
GO

CREATE PROCEDURE dbo.usp_Respuesta_Crear
    @PreguntaID INT, @Texto VARCHAR(300), @EsCorrecta BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF @EsCorrecta = 1 AND EXISTS (SELECT 1 FROM dbo.Respuesta WHERE PreguntaID = @PreguntaID AND EsCorrecta = 1)
        THROW 50011, 'La pregunta ya tiene una respuesta correcta.', 1;
    INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@PreguntaID, @Texto, @EsCorrecta);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS RespuestaID;
END;
GO

CREATE PROCEDURE dbo.usp_Respuesta_Consultar @PreguntaID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT RespuestaID, PreguntaID, Texto, EsCorrecta
    FROM dbo.Respuesta WHERE PreguntaID = @PreguntaID
    ORDER BY RespuestaID;
END;
GO

CREATE PROCEDURE dbo.usp_Respuesta_Modificar
    @RespuestaID INT, @Texto VARCHAR(300), @EsCorrecta BIT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @PreguntaID INT = (SELECT PreguntaID FROM dbo.Respuesta WHERE RespuestaID = @RespuestaID);
    IF @EsCorrecta = 1 AND EXISTS (SELECT 1 FROM dbo.Respuesta
                                   WHERE PreguntaID = @PreguntaID AND EsCorrecta = 1 AND RespuestaID <> @RespuestaID)
        THROW 50011, 'La pregunta ya tiene una respuesta correcta.', 1;
    UPDATE dbo.Respuesta SET Texto = @Texto, EsCorrecta = @EsCorrecta WHERE RespuestaID = @RespuestaID;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

CREATE PROCEDURE dbo.usp_Respuesta_Borrar @RespuestaID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.IntentoRespuesta WHERE RespuestaID = @RespuestaID)
        THROW 50012, 'No se puede borrar: la opcion ya fue elegida en algun examen.', 1;
    DELETE FROM dbo.Respuesta WHERE RespuestaID = @RespuestaID;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

/* ==================  PROCEDIMIENTOS: EXAMEN  ================== */

-- Inicia un intento (o retoma el que el usuario tenga EnCurso). Devuelve IntentoID.
-- @Cantidad NULL = todas las preguntas activas. El orden es aleatorio por intento.
CREATE PROCEDURE dbo.usp_Intento_Iniciar @UsuarioID INT, @Cantidad INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @IntentoID INT = (SELECT TOP 1 IntentoID FROM dbo.Intento
                              WHERE UsuarioID = @UsuarioID AND Estado = 'EnCurso'
                              ORDER BY IntentoID DESC);
    IF @IntentoID IS NOT NULL
    BEGIN
        SELECT @IntentoID AS IntentoID;
        RETURN;
    END;

    -- Solo cuentan preguntas con al menos 2 opciones y exactamente 1 correcta.
    IF NOT EXISTS (SELECT 1 FROM dbo.Pregunta Q
                   WHERE Q.Activa = 1
                     AND (SELECT COUNT(*) FROM dbo.Respuesta R WHERE R.PreguntaID = Q.PreguntaID) >= 2
                     AND (SELECT COUNT(*) FROM dbo.Respuesta R WHERE R.PreguntaID = Q.PreguntaID AND R.EsCorrecta = 1) = 1)
        THROW 50020, 'No hay preguntas disponibles para el examen.', 1;

    BEGIN TRANSACTION;
        INSERT INTO dbo.Intento (UsuarioID) VALUES (@UsuarioID);
        SET @IntentoID = SCOPE_IDENTITY();

        INSERT INTO dbo.IntentoPregunta (IntentoID, PreguntaID, Orden)
        SELECT @IntentoID, S.PreguntaID, ROW_NUMBER() OVER (ORDER BY S.Azar)
        FROM (
            SELECT TOP (ISNULL(@Cantidad, 2147483647)) Q.PreguntaID, NEWID() AS Azar
            FROM dbo.Pregunta Q
            WHERE Q.Activa = 1
              AND (SELECT COUNT(*) FROM dbo.Respuesta R WHERE R.PreguntaID = Q.PreguntaID) >= 2
              AND (SELECT COUNT(*) FROM dbo.Respuesta R WHERE R.PreguntaID = Q.PreguntaID AND R.EsCorrecta = 1) = 1
            ORDER BY NEWID()
        ) S;
    COMMIT TRANSACTION;

    SELECT @IntentoID AS IntentoID;
END;
GO

-- Estado general del intento (para saber cuantas preguntas hay y cuantas respondio).
CREATE PROCEDURE dbo.usp_Intento_Resumen @IntentoID INT, @UsuarioID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Intento WHERE IntentoID = @IntentoID AND UsuarioID = @UsuarioID)
        THROW 50021, 'Intento no encontrado.', 1;
    SELECT I.IntentoID, I.Estado,
           (SELECT COUNT(*) FROM dbo.IntentoPregunta WHERE IntentoID = I.IntentoID) AS TotalPreguntas,
           (SELECT COUNT(*) FROM dbo.IntentoRespuesta WHERE IntentoID = I.IntentoID) AS Respondidas
    FROM dbo.Intento I WHERE I.IntentoID = @IntentoID;
END;
GO

-- Devuelve la pregunta numero @Orden y sus opciones, marcando la elegida.
-- NO devuelve EsCorrecta. Cantidad de opciones: la que tenga la pregunta.
CREATE PROCEDURE dbo.usp_Intento_ObtenerPregunta
    @IntentoID INT, @UsuarioID INT, @Orden INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Intento WHERE IntentoID = @IntentoID AND UsuarioID = @UsuarioID AND Estado = 'EnCurso')
        THROW 50021, 'Intento no encontrado o ya finalizado.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.IntentoPregunta WHERE IntentoID = @IntentoID AND Orden = @Orden)
        THROW 50022, 'La pregunta solicitada no existe en este examen.', 1;

    DECLARE @PreguntaID INT = (SELECT PreguntaID FROM dbo.IntentoPregunta WHERE IntentoID = @IntentoID AND Orden = @Orden);

    SELECT IP.Orden, (SELECT COUNT(*) FROM dbo.IntentoPregunta WHERE IntentoID = @IntentoID) AS TotalPreguntas,
           Q.PreguntaID, Q.Enunciado
    FROM dbo.IntentoPregunta IP
    INNER JOIN dbo.Pregunta Q ON Q.PreguntaID = IP.PreguntaID
    WHERE IP.IntentoID = @IntentoID AND IP.PreguntaID = @PreguntaID;

    SELECT R.RespuestaID, R.Texto,
           CAST(CASE WHEN IR.RespuestaID IS NULL THEN 0 ELSE 1 END AS BIT) AS Seleccionada
    FROM dbo.Respuesta R
    LEFT JOIN dbo.IntentoRespuesta IR
           ON IR.IntentoID = @IntentoID AND IR.PreguntaID = R.PreguntaID AND IR.RespuestaID = R.RespuestaID
    WHERE R.PreguntaID = @PreguntaID
    ORDER BY R.RespuestaID;
END;
GO

-- Guarda (o reemplaza) la opcion elegida. Valida duenio, estado y pertenencia.
CREATE PROCEDURE dbo.usp_Intento_GuardarRespuesta
    @IntentoID INT, @UsuarioID INT, @PreguntaID INT, @RespuestaID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Intento WHERE IntentoID = @IntentoID AND UsuarioID = @UsuarioID AND Estado = 'EnCurso')
        THROW 50021, 'Intento no encontrado o ya finalizado.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.IntentoPregunta WHERE IntentoID = @IntentoID AND PreguntaID = @PreguntaID)
        THROW 50022, 'La pregunta no pertenece a este examen.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Respuesta WHERE RespuestaID = @RespuestaID AND PreguntaID = @PreguntaID)
        THROW 50023, 'La opcion no pertenece a esa pregunta.', 1;

    IF EXISTS (SELECT 1 FROM dbo.IntentoRespuesta WHERE IntentoID = @IntentoID AND PreguntaID = @PreguntaID)
        UPDATE dbo.IntentoRespuesta
        SET RespuestaID = @RespuestaID, FechaRespuesta = GETDATE()
        WHERE IntentoID = @IntentoID AND PreguntaID = @PreguntaID;
    ELSE
        INSERT INTO dbo.IntentoRespuesta (IntentoID, PreguntaID, RespuestaID)
        VALUES (@IntentoID, @PreguntaID, @RespuestaID);
END;
GO

-- Datos para que la capa logica CALCULE la nota (solo con el intento en curso).
CREATE PROCEDURE dbo.usp_Intento_ObtenerParaCalificar @IntentoID INT, @UsuarioID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Intento WHERE IntentoID = @IntentoID AND UsuarioID = @UsuarioID AND Estado = 'EnCurso')
        THROW 50021, 'Intento no encontrado o ya finalizado.', 1;

    SELECT IP.PreguntaID,
           IR.RespuestaID AS RespuestaElegidaID,
           (SELECT TOP 1 R.RespuestaID FROM dbo.Respuesta R
            WHERE R.PreguntaID = IP.PreguntaID AND R.EsCorrecta = 1) AS RespuestaCorrectaID
    FROM dbo.IntentoPregunta IP
    LEFT JOIN dbo.IntentoRespuesta IR ON IR.IntentoID = IP.IntentoID AND IR.PreguntaID = IP.PreguntaID
    WHERE IP.IntentoID = @IntentoID
    ORDER BY IP.Orden;
END;
GO

-- Guarda la nota calculada en C#. Solo se puede hacer una vez por intento.
CREATE PROCEDURE dbo.usp_Intento_GuardarNota
    @IntentoID INT, @UsuarioID INT, @Nota DECIMAL(5,2), @Aciertos INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Intento
    SET Nota = @Nota, Aciertos = @Aciertos, Estado = 'Finalizado', FechaFin = GETDATE()
    WHERE IntentoID = @IntentoID AND UsuarioID = @UsuarioID AND Estado = 'EnCurso';
    IF @@ROWCOUNT = 0
        THROW 50024, 'El examen ya estaba finalizado o no existe.', 1;
END;
GO

-- Resultado detallado. @EsAdmin = 1 permite ver intentos de otros usuarios.
CREATE PROCEDURE dbo.usp_Intento_ObtenerResultado
    @IntentoID INT, @UsuarioID INT, @EsAdmin BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Intento
                   WHERE IntentoID = @IntentoID AND Estado = 'Finalizado'
                     AND (UsuarioID = @UsuarioID OR @EsAdmin = 1))
        THROW 50021, 'Resultado no encontrado.', 1;

    SELECT I.IntentoID, I.FechaInicio, I.FechaFin, I.Nota, I.Aciertos,
           (SELECT COUNT(*) FROM dbo.IntentoPregunta WHERE IntentoID = I.IntentoID) AS TotalPreguntas,
           P.Nombre + ' ' + P.Apellido AS NombreCompleto
    FROM dbo.Intento I
    INNER JOIN dbo.Usuario U ON U.UsuarioID = I.UsuarioID
    INNER JOIN dbo.Persona P ON P.PersonaID = U.PersonaID
    WHERE I.IntentoID = @IntentoID;

    SELECT IP.Orden, Q.Enunciado,
           RE.Texto AS RespuestaElegida,
           RC.Texto AS RespuestaCorrecta,
           CAST(CASE WHEN IR.RespuestaID = RC.RespuestaID THEN 1 ELSE 0 END AS BIT) AS Acerto
    FROM dbo.IntentoPregunta IP
    INNER JOIN dbo.Pregunta Q ON Q.PreguntaID = IP.PreguntaID
    LEFT JOIN dbo.IntentoRespuesta IR ON IR.IntentoID = IP.IntentoID AND IR.PreguntaID = IP.PreguntaID
    LEFT JOIN dbo.Respuesta RE ON RE.RespuestaID = IR.RespuestaID
    LEFT JOIN dbo.Respuesta RC ON RC.PreguntaID = IP.PreguntaID AND RC.EsCorrecta = 1
    WHERE IP.IntentoID = @IntentoID
    ORDER BY IP.Orden;
END;
GO

-- Historial: el usuario ve los suyos; el administrador (@EsAdmin = 1) ve todos.
CREATE PROCEDURE dbo.usp_Intento_Historial @UsuarioID INT, @EsAdmin BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT I.IntentoID, I.UsuarioID, P.Nombre + ' ' + P.Apellido AS NombreCompleto,
           I.FechaInicio, I.FechaFin, I.Nota, I.Aciertos, I.Estado,
           (SELECT COUNT(*) FROM dbo.IntentoPregunta WHERE IntentoID = I.IntentoID) AS TotalPreguntas
    FROM dbo.Intento I
    INNER JOIN dbo.Usuario U ON U.UsuarioID = I.UsuarioID
    INNER JOIN dbo.Persona P ON P.PersonaID = U.PersonaID
    WHERE @EsAdmin = 1 OR I.UsuarioID = @UsuarioID
    ORDER BY I.FechaInicio DESC;
END;
GO

/* ==================  DATOS INICIALES  ================== */

INSERT INTO dbo.Roles (Nombre) VALUES ('Administrador'), ('Estudiante');
GO

INSERT INTO dbo.Persona (Nombre, Apellido, Telefono) VALUES
    ('Admin', 'Sistema', NULL),
    ('Estudiante', 'Prueba', NULL);
GO

-- Clave de ambos usuarios de prueba: Prueba123  (guardada como hash PBKDF2, no en claro)
INSERT INTO dbo.Usuario (PersonaID, RolID, Correo, ClaveHash, ClaveSalt) VALUES
    (1, (SELECT RolID FROM dbo.Roles WHERE Nombre = 'Administrador'), 'admin@prueba.com',
     0x0CFBAA4AA9AD412F8F3929EF5B6101DF5CDD26E098C5364B6A104241DC641E13, 0xA1B2C3D4E5F60718293A4B5C6D7E8F90),
    (2, (SELECT RolID FROM dbo.Roles WHERE Nombre = 'Estudiante'), 'estudiante@prueba.com',
     0xC1F5D5E7CDDD9CFDD982B476E59D3EC822FDAD99A2095869B6D11D59F8EC2953, 0x0F1E2D3C4B5A69788796A5B4C3D2E1F0);
GO

/* ==================  BANCO DE 20 PREGUNTAS  ================== */

DECLARE @p INT;
INSERT INTO dbo.Tipo (Nombre) VALUES (N'Arquitectura en capas');
INSERT INTO dbo.Tipo (Nombre) VALUES (N'ASP.NET WebForms');
INSERT INTO dbo.Tipo (Nombre) VALUES (N'C# y ADO.NET');
INSERT INTO dbo.Tipo (Nombre) VALUES (N'SQL Server');
INSERT INTO dbo.Tipo (Nombre) VALUES (N'Seguridad');

INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'Arquitectura en capas'), N'¿Cuál es la responsabilidad principal de la capa de presentación?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Calcular la nota y decidir si el estudiante aprueba', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Mostrar la interfaz y recoger lo que hace el usuario, sin reglas de negocio', 1);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Abrir las conexiones a SQL Server', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Definir los procedimientos almacenados', 0);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'Arquitectura en capas'), N'En una arquitectura en tres capas estricta, ¿qué capa se comunica directamente con la capa de datos?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'La capa de presentación', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Las páginas maestras', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Cualquier capa que lo necesite', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'La capa lógica', 1);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'Arquitectura en capas'), N'¿Dónde debe calcularse la nota de un examen?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'En la capa lógica', 1);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'En el code-behind de la página de resultado', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'En el CSS', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'En JavaScript, dentro del navegador', 0);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'Arquitectura en capas'), N'¿Cuál es la ventaja principal de separar una aplicación en capas?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'La aplicación se ejecuta siempre más rápido', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Ya no es necesario usar una base de datos', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Se puede cambiar o probar una capa con poco impacto en las demás', 1);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Se evita escribir clases', 0);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'ASP.NET WebForms'), N'¿Qué objeto de ASP.NET guarda datos de un usuario entre varias peticiones, de forma separada para cada usuario?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Application', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Session', 1);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Cache compartida', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Una variable static', 0);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'ASP.NET WebForms'), N'¿Para qué sirve la propiedad IsPostBack en Page_Load?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Para cerrar la sesión del usuario', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Para saber si el usuario tiene permisos de administrador', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Para saber si la página se carga por primera vez o como respuesta a un evento de su propio formulario', 1);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Para guardar la página en caché', 0);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'ASP.NET WebForms'), N'¿Qué archivo permite definir un diseño común (encabezado, menú) para varias páginas?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Web.config', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Una MasterPage (.master)', 1);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Global.asax', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Un archivo .css', 0);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'ASP.NET WebForms'), N'¿Por qué no se debe guardar el examen en curso en una variable static de una clase?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Porque las variables static no pueden guardar listas', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Porque son más lentas que la sesión', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Porque C# no permite variables static en WebForms', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Porque la variable es compartida por todos los usuarios y se mezclarían los exámenes', 1);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'ASP.NET WebForms'), N'Respecto al ViewState, ¿cuál afirmación es correcta?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Guarda el estado de los controles y viaja al navegador en un campo oculto, por lo que no debe usarse para datos sensibles', 1);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Guarda los datos únicamente en el servidor y nunca se envía al navegador', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Reemplaza por completo a la sesión', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Solo se usa para guardar contraseñas', 0);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'C# y ADO.NET'), N'¿Qué ventaja ofrece el bloque using al trabajar con SqlConnection?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Convierte la consulta en un procedimiento almacenado', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Evita tener que escribir parámetros', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Cierra y libera la conexión aunque ocurra una excepción', 1);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Hace que la consulta se ejecute más de una vez', 0);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'C# y ADO.NET'), N'Al usar CommandType.StoredProcedure en un SqlCommand, el CommandText debe contener:');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'El nombre del procedimiento almacenado', 1);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Una consulta SELECT completa', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'La cadena de conexión', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'El nombre de la página que lo llama', 0);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'C# y ADO.NET'), N'¿Qué representa un DataTable en ADO.NET?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Una conexión abierta permanente con SQL Server', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Una tabla en memoria con filas y columnas, desconectada de la base de datos', 1);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Un procedimiento almacenado compilado', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Un archivo de configuración', 0);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'SQL Server'), N'¿Qué evita una clave foránea (FOREIGN KEY)?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Que se repitan los valores de una columna', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Que una columna quede vacía', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Que se creen más de diez tablas', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Registrar filas hijas que apunten a una fila padre que no existe', 1);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'SQL Server'), N'¿Qué devuelve SCOPE_IDENTITY()?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'El último valor IDENTITY generado en la sesión y el ámbito actuales', 1);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'El número de filas de la tabla', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'El mayor valor IDENTITY de la tabla, sin importar quién lo insertó', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'El nombre de la columna identidad', 0);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'SQL Server'), N'¿Cómo se puede garantizar que cada pregunta tenga una sola respuesta correcta?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Con una clave primaria en la tabla Respuesta', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Con un índice único filtrado sobre PreguntaID donde EsCorrecta = 1', 1);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Con un campo de texto en la tabla Pregunta', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'No se puede garantizar desde la base de datos', 0);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'SQL Server'), N'¿Qué relación existe entre Pregunta y Respuesta en un examen de opción múltiple?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Uno a uno', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Muchos a muchos', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Uno a muchos: una pregunta tiene varias respuestas', 1);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'No tienen relación', 0);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'Seguridad'), N'¿Cuál es la defensa principal contra la inyección SQL?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Usar consultas con parámetros o procedimientos almacenados con parámetros', 1);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Concatenar el texto del usuario y reemplazar las comillas', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Ocultar los nombres de las tablas', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Validar los datos solo con JavaScript', 0);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'Seguridad'), N'¿Cómo debe guardarse una contraseña en la base de datos?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'En texto plano, para poder recuperarla', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Cifrada con una clave que se envía por correo', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'En Base64, porque es difícil de leer', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Como hash con sal, usando un algoritmo lento como PBKDF2', 1);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'Seguridad'), N'¿Qué mensaje de error es más seguro cuando falla el inicio de sesión?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'La contraseña es incorrecta', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'El correo no está registrado', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Correo o contraseña incorrectos, sin indicar cuál falló', 1);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Error de SQL Server con el detalle de la consulta', 0);
INSERT INTO dbo.Pregunta (TipoID, Enunciado) VALUES ((SELECT TipoID FROM dbo.Tipo WHERE Nombre = N'Seguridad'), N'¿Por qué hay que validar los datos también en el servidor, aunque ya existan validaciones en el navegador?');
SET @p = SCOPE_IDENTITY();
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Porque el navegador no puede mostrar mensajes de error', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Porque el usuario puede manipular o saltarse el código que corre en su navegador', 1);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'Porque el servidor es más lento y así se compensa', 0);
INSERT INTO dbo.Respuesta (PreguntaID, Texto, EsCorrecta) VALUES (@p, N'No es necesario, con el navegador es suficiente', 0);
GO

/* ==================  VERIFICACION RAPIDA  ================== */
SELECT 'Preguntas' AS Tabla, COUNT(*) AS Filas FROM dbo.Pregunta
UNION ALL SELECT 'Respuestas', COUNT(*) FROM dbo.Respuesta
UNION ALL SELECT 'Usuarios', COUNT(*) FROM dbo.Usuario;
GO
