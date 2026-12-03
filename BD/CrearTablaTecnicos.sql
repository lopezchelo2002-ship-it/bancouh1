-- Tabla para almacenar los tecnicos
USE BancoUH;
GO

IF OBJECT_ID('dbo.Tecnicos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tecnicos
    (
        tecnicoID INT NOT NULL PRIMARY KEY,
        nombre VARCHAR(100) NOT NULL,
        especialidad VARCHAR(100) NOT NULL
    );
END;
GO

-- Consultar tecnicos
SELECT * FROM dbo.Tecnicos;
GO
