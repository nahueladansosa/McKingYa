# McKingYa
### API web para gestionar pedidos

McKingYa es un proyecto académico que estamos desarrollando para las materias Software 2, Laboratorio de Objetos y Administración y Gestión de Bases de Datos.

La idea es crear una API que permita consultar cadenas y sus catálogos, además de gestionar pedidos. En este archivo explico de forma sencilla qué usamos, cómo está organizado el proyecto y qué hay que hacer para ejecutarlo.

## Tecnologías

Estas son las principales tecnologías que usamos:

- **.NET 10 y ASP.NET Core Minimal API:** para crear la API y sus rutas.
- **MySQL 8.4 LTS:** para guardar la información.
- **InnoDB:** motor de almacenamiento de MySQL.
- **Dapper 2.1.66:** para trabajar con los datos desde C#.
- **MySqlConnector 2.4.0:** para conectar C# con MySQL.

## Cómo está organizado el proyecto

El proyecto está separado en varias partes para que cada una se encargue de algo distinto:

- **McKingYa.API:** recibe las solicitudes y devuelve las respuestas.
- **McKingYa.Servicios:** contiene los modelos, contratos y la lógica relacionada con las operaciones y los pedidos.
- **McKingYa.Persistencia:** se conecta con MySQL y ejecuta las consultas usando Dapper.
- **BaseDatos:** contiene los archivos SQL para crear las tablas, los procedimientos almacenados y los datos de prueba.

## Cómo funciona una API

La API permite que otros programas se comuniquen con nuestro sistema. Para eso usamos distintos métodos HTTP:

- **GET:** sirve para consultar información, como la lista de cadenas.
- **POST:** sirve para enviar información y crear registros, como un pedido.
- **PATCH:** sirve para modificar algunos datos de un registro existente.

Las rutas también pueden recibir parámetros. Por ejemplo, en `/api/pedidos/{id}`, el valor de `id` indica qué pedido queremos consultar. Si el identificador es 5, la dirección queda `/api/pedidos/5`. Las llaves no se escriben en la solicitud final.

También se pueden usar parámetros de consulta. Por ejemplo, `/api/pedidos?clienteId=1` permite consultar los pedidos de un cliente.

## Datos en formato JSON

La API usa JSON para recibir y devolver información. Es una forma de organizar datos usando nombres y valores.

Por ejemplo, cuando queremos enviar información para crear un pedido, la aplicación recibe los datos en JSON, los procesa y devuelve una respuesta.

## Preparar la base de datos

Para crear y cargar la base de datos hay que ejecutar estos archivos desde MySQL y respetar el orden:

1. `BaseDatos/01_ddl.sql`
2. `BaseDatos/02_procedimientos.sql`
3. `BaseDatos/03_datos_prueba.sql`

Primero se crean la base de datos y las tablas, después se agregan los procedimientos almacenados y por último se cargan los datos de prueba.

### Copia de seguridad

Para generar un respaldo de la base de datos, incluyendo los procedimientos almacenados, se puede usar:

```bash
mysqldump -u usuario -p --routines --databases mckingya > BaseDatos/backup.sql
```

Para restaurarlo:

```bash
mysql -u usuario -p < BaseDatos/backup.sql
```

## Configurar la conexión con MySQL

Antes de ejecutar la API, hay que configurar los datos para conectarse a MySQL:

1. Copiar el archivo `McKingYa.API/appsettings.example.json`.
2. Ponerle a la copia el nombre `appsettings.json`, dentro de la carpeta `McKingYa.API`.
3. Abrirlo y completar los datos para que coincidan con la instalación local de MySQL.

No hay que subir contraseñas reales ni datos privados de conexión a GitHub.

## Qué hace falta para ejecutar el proyecto

Antes de empezar, hay que tener instaladas estas herramientas:

- **.NET SDK 10:** para restaurar, compilar y ejecutar la API.
- **MySQL 8.4:** para crear y usar la base de datos.
- **Un editor de código:** por ejemplo, Visual Studio o Visual Studio Code.

Para comprobar si .NET está instalado, se puede abrir una terminal y ejecutar:

```bash
dotnet --version
```

Para comprobar el cliente de MySQL:

```bash
mysql --version
```

Si alguno de los comandos no funciona, puede ser que la herramienta no esté instalada o que no esté agregada al PATH de Windows.

## Cómo ejecutar el proyecto

Abrir una terminal en la carpeta principal del repositorio y ejecutar estos comandos, uno por uno:

```bash
dotnet restore
dotnet build
dotnet run --project McKingYa.API
```

Cada comando sirve para algo distinto:

- `dotnet restore`: descarga y prepara las dependencias.
- `dotnet build`: compila el proyecto y permite comprobar si hay errores de compilación.
- `dotnet run --project McKingYa.API`: inicia la API.

Cuando la aplicación esté funcionando, se puede abrir Scalar agregando `/scalar` a la dirección local que aparece en la terminal. La descripción OpenAPI está disponible en `/openapi/v1.json`.

### OpenAPI y Scalar

OpenAPI describe las rutas de la API y qué información reciben o devuelven. Scalar usa esa descripción para mostrar una página donde podemos revisar los endpoints y probar solicitudes.

## Cómo probar la API

Una vez iniciada la aplicación:

1. Abrir la dirección local de Scalar que muestra la terminal y agregar `/scalar`.
2. Elegir una ruta.
3. Revisar qué método HTTP utiliza.
4. Completar los parámetros que sean necesarios.
5. En las operaciones que reciben información, revisar el formato del JSON.
6. Enviar la solicitud y mirar la respuesta y el código HTTP.

Para empezar, conviene probar las rutas GET. Las operaciones que crean o modifican información pueden cambiar los datos de la base, por eso es mejor probarlas en un entorno de desarrollo.

## Algunas palabras que aparecen en el proyecto

- **API:** permite que distintos programas se comuniquen.
- **Endpoint:** es una ruta de la API que realiza una operación.
- **Request:** es la solicitud que se envía.
- **Response:** es la respuesta que devuelve la API.
- **Base de datos:** es donde se guarda y organiza la información.

## Rutas principales

Estas son algunas de las rutas que tiene el proyecto:

| Método | Ruta |
|---|---|
| GET | `/api/cadenas` |
| GET | `/api/cadenas/{id}/catalogo` |
| GET | `/api/admin/cadenas` |
| POST | `/api/admin/cadenas` |
| PATCH | `/api/admin/cadenas/{id}` |
| GET | `/api/admin/cadenas/{id}/catalogo` |
| POST | `/api/admin/cadenas/{id}/categorias` |
| PATCH | `/api/admin/categorias/{id}` |
| POST | `/api/admin/cadenas/{id}/items` |
| PATCH | `/api/admin/items/{id}` |
| POST | `/api/pedidos/vista-previa` |
| POST | `/api/pedidos` |
| GET | `/api/pedidos?clienteId=1` |
| GET | `/api/pedidos/{id}` |

## Ejemplo de un pedido

Para hacer la vista previa y confirmar un pedido se envían datos como:

- `cadenaId`: identifica la cadena.
- `clienteId`: identifica al cliente.
- `itemId`: identifica el producto.
- `cantidad`: indica cuántas unidades se piden.
- `precioAceptado`: indica el precio aceptado para ese producto.

Por ejemplo, si se piden dos combos de $3.200 cada uno y una limonada de $900, el total es de $7.300.

## Qué pasa cuando llega una solicitud

El recorrido general dentro del proyecto es este:

1. Un cliente, como Scalar u otra aplicación, envía una solicitud.
2. **McKingYa.API** recibe la solicitud y busca qué operación tiene que realizar.
3. **McKingYa.Servicios** aplica la lógica correspondiente.
4. Si hace falta guardar o consultar información, **McKingYa.Persistencia** accede a MySQL.
5. La API devuelve el resultado, normalmente en formato JSON.

Así se conectan las distintas partes del proyecto.

## Códigos de respuesta HTTP

Los códigos HTTP sirven para saber cómo terminó una solicitud. Algunos de los más comunes son:

- **200 – OK:** la solicitud salió correctamente.
- **201 – Created:** se creó un registro.
- **400 – Bad Request:** los datos enviados no son válidos.
- **404 – Not Found:** no se encontró lo que se estaba buscando.
- **500 – Internal Server Error:** ocurrió un error en el servidor.

El código que devuelve cada ruta depende de cómo esté programada.

## Si aparece algún error

Si la aplicación no funciona como se espera, conviene revisar lo siguiente:

- **Error al compilar:** comprobar que esté instalado .NET SDK 10 y que se hayan restaurado las dependencias.
- **No se conecta con MySQL:** revisar que el servidor esté iniciado y que los datos de conexión de `appsettings.json` sean correctos.
- **No encuentra una tabla o procedimiento:** comprobar que se hayan ejecutado los scripts SQL en el orden indicado.
- **No abre Scalar:** comprobar que la API siga ejecutándose y que se esté usando la dirección local correcta con `/scalar`.

Si el error sigue apareciendo, revisar el mensaje completo de la terminal porque normalmente da información sobre qué está fallando.

## Estado del proyecto

El repositorio ya cuenta con la estructura principal, los archivos SQL, las clases de persistencia y las rutas de la API.

Todavía hay que comprobar el funcionamiento completo: compilar el proyecto, ejecutar las pruebas y verificar la conexión real con MySQL 8.4. Por eso, no se considera que todo esté validado hasta completar esas pruebas.

---

**McKingYa**  
Proyecto académico de una API web para gestionar pedidos.
