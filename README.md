# Banco UH - Plataforma de exámenes

Plataforma web de exámenes hecha en **ASP.NET WebForms (.NET Framework 4.7.2) + C# + SQL Server**.
Parte del proyecto `bancouh1` (sistema de reparaciones) y lo convierte en una plataforma donde un
administrador arma un banco de preguntas y los estudiantes presentan exámenes con nota automática.

> El sistema original de reparaciones **no se perdió**: quedó guardado en la rama `reparaciones-bancouh`
> de este mismo repositorio.

## 1. Cómo ejecutarlo (en un computador limpio)

Requisitos: Visual Studio 2022/2026 con la carga de trabajo **ASP.NET y desarrollo web**, y SQL Server (Express sirve) con SSMS.

1. **Base de datos.** Abrir SSMS, conectarse a `.\SQLEXPRESS`, abrir `BD/ExamenDB.sql` y ejecutarlo completo (F5).
   Crea la base `ExamenDB`, las tablas, los procedimientos almacenados y los datos de ejemplo
   (2 usuarios y 20 preguntas). Se puede volver a ejecutar: borra y recrea la base.
2. **Cadena de conexión.** Si su instancia no se llama `.\SQLEXPRESS`, cambiar `Data Source` en
   `ExamenUH.Web/Web.config` (cadena `ExamenDB`).
3. Abrir `ExamenUH.sln` en Visual Studio, clic derecho en el proyecto **ExamenUH.Web → Establecer como proyecto de inicio**.
4. Presionar **F5**. Se abre el login.

Usuarios de prueba (clave de ambos: `Prueba123`):

| Correo | Rol |
|---|---|
| `admin@prueba.com` | Administrador |
| `estudiante@prueba.com` | Estudiante |

## 2. Arquitectura en capas

```
   Navegador
       |
       v
+--------------------------+
|  Presentación            |   ExamenUH.Web       (páginas .aspx, MasterPage, CSS)
|  solo llama a Lógica     |
+------------+-------------+
             |
             v
+--------------------------+
|  Lógica de negocio       |   ExamenUH.Logica    (validaciones, hash de claves,
|  solo llama a Datos      |                       cálculo de la nota, reglas)
+------------+-------------+
             |
             v
+--------------------------+
|  Datos                   |   ExamenUH.Datos     (ADO.NET, solo procedimientos almacenados)
+------------+-------------+
             |
             v
      SQL Server  ->  base ExamenDB (tablas + usp_*)

   ExamenUH.Entidades  (clases Rol, Usuario, Pregunta, ...) es usada por las tres capas
   pero no depende de ninguna: es un proyecto transversal.
```

Referencias entre proyectos (lo que cada capa "conoce"):

| Proyecto | Referencia a |
|---|---|
| ExamenUH.Web (Presentación) | Logica, Entidades |
| ExamenUH.Logica | Datos, Entidades |
| ExamenUH.Datos | Entidades |
| ExamenUH.Entidades | nada |

La Presentación **no** tiene referencia a Datos, por lo que no puede abrir conexiones ni llamar procedimientos.

## 3. Cinco decisiones de diseño

> *Texto base: cada integrante debe poder explicar y defender estas decisiones con sus propias palabras.*

1. **Entidades en un proyecto aparte.** Las clases como `Usuario` o `Pregunta` solo guardan datos y viajan entre las tres capas.
   Si estuvieran dentro de la capa de Datos, la Presentación tendría que referenciar Datos para usarlas y se rompería la regla
   de que cada capa solo conoce la de abajo. Por eso se justifica como proyecto transversal.
2. **La nota se calcula en la capa lógica.** SQL solo entrega qué opción eligió el estudiante y cuál era la correcta;
   `ExamenLogica.CalcularNota` cuenta los aciertos y calcula `aciertos / total * 100`. Así la regla vive en un solo lugar,
   no en la página ni en SQL, y se puede probar. Las preguntas sin responder cuentan como falladas.
3. **Claves con hash PBKDF2 y sal.** Nunca se guarda la clave en claro: se guarda un hash PBKDF2-SHA256 (100 000 iteraciones)
   con una sal distinta por usuario. Al iniciar sesión se compara en tiempo constante y se muestra **siempre el mismo mensaje**
   ("Correo o contraseña incorrectos") sin importar si falló el correo, la clave o el usuario está inactivo.
4. **Aislamiento y anti-trampa en base de datos y lógica.** Todos los procedimientos del examen reciben el `UsuarioID` de la
   sesión y verifican que el intento sea suyo; la pregunta que ve el estudiante **no incluye** cuál opción es la correcta;
   hay una sola respuesta por pregunta (llave primaria), el intento se finaliza una sola vez y un índice único garantiza una sola
   opción correcta por pregunta. Solo el administrador ve intentos de otros usuarios.
5. **Errores controlados.** Los procedimientos lanzan errores propios (`THROW 50001...`) con mensajes en español. La capa de Datos
   los convierte en `ReglaNegocioException` (mensaje que sí se muestra) y cualquier otro fallo en `ErrorDatosException`
   (en pantalla solo sale un mensaje genérico). Así no se filtran detalles internos de SQL Server.

Otra decisión: **"Tipo"** se interpretó como la **categoría de la pregunta** (por ejemplo: Arquitectura en capas, SQL Server, Seguridad).

## 4. Variante asignada

No se asignó variante a este grupo; se desarrolló el enunciado base completo.

## 5. Mejoras visuales

Se reemplazó el menú copiado en cada página por una **MasterPage** (`Site.Master`) con barra superior, menú según el rol
(el administrador ve Preguntas, Usuarios, Personas, Tipos y Roles; el estudiante solo Inicio, Examen e Historial),
pantalla de inicio con tarjetas de resumen y accesos rápidos, y estilos externos responsivos (`css/site.css`) que se adaptan al celular.

## 6. Qué cumple cada requisito

| Req. | Dónde |
|---|---|
| R1 Hallazgos | `Hallazgos.pdf` |
| R2 Base de datos | `BD/ExamenDB.sql` (procedimientos con parámetros, corre en servidor limpio) |
| R3 Capas | 4 proyectos de la solución, diagrama de la sección 2 |
| R4 Login y seguridad | `AutenticacionLogica`, `Seguridad`, `PaginaBase` (sesión, rol, páginas protegidas), `Salir.aspx` |
| R5 CRUD | `Admin/Roles`, `Tipos`, `Personas`, `Usuarios`, `Preguntas` (maestro-detalle con sus opciones) |
| R6 Examen | `Examen.aspx` (Anterior/Siguiente, respuestas guardadas), `Resultado.aspx`, `Historial.aspx`, `ExamenLogica` |
| R7 Presentación | `Site.Master`, `css/site.css` (CSS externo, responsivo) |

Reglas de aprobación: se aprueba con 60 o más (`ExamenLogica.NotaAprobatoria`).

## 7. Declaración de uso de IA

Se usó el asistente de IA **Claude (Anthropic)** como apoyo para: revisar el proyecto original, proponer la estructura en capas,
escribir una primera versión del script `ExamenDB.sql`, del código C# y de los estilos, y redactar borradores de este
README y del informe de hallazgos. El grupo revisó, ejecutó y probó el sistema, y se compromete a poder explicar y modificar
cualquier parte del código en la sustentación oral.

*(Integrantes: completar nombres y ajustar esta declaración a lo que realmente hizo cada quien.)*
