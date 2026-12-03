USE BancoUH;
GO

-- Agrega la columna para la contraseña de acceso si todavía no existe.
IF COL_LENGTH('dbo.Usuarios', 'Clave') IS NULL
BEGIN
    ALTER TABLE dbo.Usuarios ADD Clave VARCHAR(255) NULL;
END;
GO

-- IMPORTANTE:
-- Asigne una contraseña a cada usuario registrado antes de permitirle ingresar.
-- Ejemplo (cambie el correo y la contraseña por los datos deseados):
-- UPDATE dbo.Usuarios
-- SET Clave = 'CambiarEstaClave'
-- WHERE CorreoElectronico = 'usuario@correo.com';
--
-- Compruebe los usuarios que todavía no tienen contraseña:
SELECT UsuarioID, Nombre, CorreoElectronico
FROM dbo.Usuarios
WHERE Clave IS NULL;
GO