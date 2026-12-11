# obligatorioProg2
Aplicación de escritorio para la gestión de una empresa de alquiler de equipamiento audiovisual para eventos.

Obligatorio de Programación II — Instituto Tecnológico CTC Colonia, Analista Programador (2026).

**Integrantes:** Tomas Icardi y Valentina Vázquez
**Docente:** Fernando Laguarda

## Tecnologías

- C# con .NET 10 y Windows Forms (Visual Studio 2026, solución `Obligatorio.slnx`)
- SQL Server (base `alquiler_audiovisual`, hecha en conjunto con Base de Datos I)


## Cómo ejecutarlo

1. En SQL Server Management Studio ejecutar `BaseDeDatos/01_Script_Creacion_BD.sql` y después `BaseDeDatos/02_Datos_de_Prueba.sql`.
2. Si SQL Server no es la instancia predeterminada, cambiar `Data Source` en `Obligatorio_AccesoDatos/Constantes.cs` (por ejemplo `localhost\\SQLEXPRESS`).
3. Abrir `Obligatorio.slnx`, establecer `Obligatorio_Presentacion` como proyecto de inicio y presionar F5.

## Estructura

| Carpeta | Contenido |
|---|---|
| `Obligatorio_Entidades` | Clases del dominio (clientes, equipamiento, solicitudes, contrataciones, etc.) |
| `Obligatorio_AccesoDatos` | Interfaces de repositorios y clases que acceden a SQL Server |
| `Obligatorio_Negocio` | Servicios con las reglas de negocio |
| `Obligatorio_Presentacion` | Formularios de Windows Forms |
| `BaseDeDatos` | Script de creación y datos de prueba|
| `Obligatorio_Documentacion` | Documento de la entrega, manual de instalación, manual de usuario y casos de prueba |

Las capas se comunican así: **Presentación → Negocio → AccesoDatos**, y todas usan Entidades.
