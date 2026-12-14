# McKingYa - Web API de pedidos

Proyecto académico de Software 2 para Laboratorio de Objetos y Administración y Gestión de Bases de Datos.

## Tecnologías
- .NET SDK 10.0, destino net10.0 y ASP.NET Core 10 Minimal APIs.
- MySQL 8.4 LTS con InnoDB.
- Dapper 2.1.66 y MySqlConnector 2.4.0.

## Arquitectura
`McKingYa.API` recibe HTTP y devuelve JSON. `McKingYa.Servicios` contiene modelos, contratos y reglas de pedidos. `McKingYa.Persistencia` implementa el acceso a MySQL con Dapper.

## Organización del proyecto
El repositorio está dividido en carpetas según la responsabilidad de cada parte:

- `BaseDatos`: contiene los scripts SQL para crear las tablas, definir los procedimientos almacenados y cargar datos de prueba.
- `McKingYa.API`: contiene el punto de entrada de la aplicación (`Program.cs`) y la configuración de la API.
- `McKingYa.Persistencia`: contiene las clases encargadas de conectarse a MySQL y realizar las operaciones de acceso a datos.
- `McKingYa.Servicios`: contiene los modelos, contratos y servicios que representan las operaciones del sistema.

Esta separación permite encontrar más fácilmente cada parte del proyecto y mantener organizada la solución.

## Métodos HTTP utilizados
Los endpoints de la API utilizan distintos métodos HTTP según la operación que se necesita realizar:

- `GET`: se utiliza para consultar información, por ejemplo, para listar las cadenas disponibles.
- `POST`: se utiliza para enviar información y crear un registro, por ejemplo, para registrar un pedido.
- `PATCH`: se utiliza para modificar algunos datos de un registro existente, por ejemplo, para actualizar una cadena.

Estos métodos permiten identificar qué acción realiza cada endpoint.

## Parámetros de las rutas
Algunas rutas reciben datos para indicar qué registro se quiere consultar o modificar:

- Los valores escritos entre llaves, como `{id}`, representan un parámetro de ruta. Por ejemplo, en `GET /api/pedidos/{id}`, se indica el identificador del pedido.
- Los datos que aparecen después del signo `?` son parámetros de consulta. Por ejemplo, en `GET /api/pedidos?clienteId=1`, se utiliza `clienteId` para indicar de qué cliente se quieren consultar los pedidos.

Estos parámetros permiten que una misma ruta pueda trabajar con distintos registros según los valores recibidos.

## Formato JSON
La API utiliza JSON para intercambiar información. JSON es un formato de texto que organiza los datos mediante pares de nombres y valores, y también permite agrupar listas de elementos.

En una solicitud, el cliente puede enviar datos en JSON cuando el endpoint necesita recibir información. En una respuesta, la API puede devolver los datos consultados o el resultado de una operación en ese mismo formato.

## Glosario básico
- **API:** interfaz que permite que distintos programas se comuniquen entre sí.
- **Endpoint:** dirección de la API que permite realizar una operación determinada.
- **Solicitud (request):** mensaje que un cliente envía a la API para pedir información o realizar una acción.
- **Respuesta (response):** mensaje que la API devuelve al cliente con el resultado de la solicitud.

## Base de datos
Ejecutar en este orden desde MySQL:
1. `BaseDatos/01_ddl.sql`
2. `BaseDatos/02_procedimientos.sql`
3. `BaseDatos/03_datos_prueba.sql`

Para generar un respaldo completo con rutinas:
`mysqldump -u usuario -p --routines --databases mckingya > BaseDatos/backup.sql`

Para restaurar:
`mysql -u usuario -p < BaseDatos/backup.sql`

## Configuración
Copiar `McKingYa.API/appsettings.example.json` a `McKingYa.API/appsettings.json` y modificar los datos locales de conexión. No subir contraseñas reales.

## Ejecución
Desde la carpeta principal del repositorio, ejecutar:

```bash
dotnet restore
dotnet build
dotnet run --project McKingYa.API
```

### ¿Para qué sirve cada comando?
- `dotnet restore`: descarga y prepara las dependencias que necesita el proyecto.
- `dotnet build`: compila el código para comprobar que se pueda construir.
- `dotnet run --project McKingYa.API`: inicia la aplicación de la API.

La documentación interactiva de la API está disponible en `/scalar`. El documento OpenAPI se publica en `/openapi/v1.json`.

### ¿Qué es OpenAPI?
OpenAPI es una descripción estructurada de las rutas de una API y de los datos que reciben y devuelven. Scalar utiliza esa descripción para mostrar la documentación de forma interactiva y facilitar la consulta de los endpoints.

## Clientes ficticios
- ID 1: Cliente Prueba Uno
- ID 2: Cliente Prueba Dos

## Ejemplo del pedido mínimo
La vista previa y confirmación reciben `cadenaId`, `clienteId` y líneas con `itemId`, `cantidad` y `precioAceptado`. Para el caso mínimo se pueden solicitar dos combos de $3.200 y una limonada de $900: total $7.300. En la confirmación, repetir el precio aceptado de cada ítem.

## Endpoints
1. GET /api/cadenas
2. GET /api/cadenas/{id}/catalogo
3. GET /api/admin/cadenas
4. POST /api/admin/cadenas
5. PATCH /api/admin/cadenas/{id}
6. GET /api/admin/cadenas/{id}/catalogo
7. POST /api/admin/cadenas/{id}/categorias
8. PATCH /api/admin/categorias/{id}
9. POST /api/admin/cadenas/{id}/items
10. PATCH /api/admin/items/{id}
11. POST /api/pedidos/vista-previa
12. POST /api/pedidos
13. GET /api/pedidos?clienteId=1
14. GET /api/pedidos/{id}

## Estado de implementación
La estructura inicial, scripts de esquema y datos, repositorios y rutas están incluidos. Antes de considerar la entrega validada, ejecutar compilación, pruebas automatizadas y pruebas de integración contra MySQL 8.4. El backup se genera en el entorno local con el comando indicado.
