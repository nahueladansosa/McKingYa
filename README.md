# McKingYa

### API web para gestionar pedidos

McKingYa es un proyecto académico que hice para las materias Software 2, Laboratorio de Objetos y Administración y Gestión de Bases de Datos.

La idea es tener una API para consultar cadenas, ver sus catálogos y gestionar pedidos.

## Tecnologías utilizadas

- .NET 10 y ASP.NET Core Minimal API
- MySQL 8.4
- Dapper
- MySqlConnector

## Organización del proyecto

- `McKingYa.API`: recibe las solicitudes y devuelve las respuestas.
- `McKingYa.Servicios`: contiene los modelos y la lógica de las operaciones.
- `McKingYa.Persistencia`: se encarga de conectarse a MySQL y ejecutar las consultas.
- `BaseDatos`: contiene los scripts SQL.

## Base de datos

Los scripts se tienen que ejecutar en este orden:

1. `BaseDatos/01_ddl.sql`
2. `BaseDatos/02_procedimientos.sql`
3. `BaseDatos/03_datos_prueba.sql`

Primero se crean las tablas, después los procedimientos y por último se cargan los datos de prueba.

## Requisitos

Para ejecutar el proyecto necesitás:

- .NET SDK 10
- MySQL 8.4
- Visual Studio o Visual Studio Code (o algún editor de código)

También hay que configurar la conexión a MySQL en `McKingYa.API/appsettings.json`, tomando como referencia `appsettings.example.json`. No se deben subir contraseñas reales a GitHub.

## Cómo ejecutar

Desde la carpeta principal del repositorio, abrir una terminal y ejecutar:

```bash
dotnet restore
dotnet build
dotnet run --project McKingYa.API
```

Cuando la API esté iniciada, se puede entrar a Scalar agregando `/scalar` a la dirección local que aparece en la terminal. Desde ahí se pueden revisar y probar las rutas.

## Algunas rutas de la API

| Método | Ruta |
|---|---|
| GET | `/api/cadenas` |
| GET | `/api/cadenas/{id}/catalogo` |
| GET | `/api/admin/cadenas` |
| POST | `/api/admin/cadenas` |
| PATCH | `/api/admin/cadenas/{id}` |
| POST | `/api/pedidos/vista-previa` |
| POST | `/api/pedidos` |
| GET | `/api/pedidos?clienteId=1` |
| GET | `/api/pedidos/{id}` |

La API usa GET para consultar información, POST para crear registros y PATCH para modificar datos.

## Cómo funciona

Cuando llega una solicitud, la API la recibe y se comunica con la parte de servicios. Si necesita consultar o guardar información, la capa de persistencia se conecta con MySQL. Finalmente, la API devuelve una respuesta, normalmente en formato JSON.

## Estado del proyecto

El proyecto cuenta con la estructura principal, los scripts de base de datos y las rutas de la API. Todavía falta terminar de comprobar su funcionamiento completo con MySQL y realizar las pruebas correspondientes.

---

McKingYa - Proyecto académico de una API web para gestionar pedidos.
