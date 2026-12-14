# McKingYa 🍔
### API web para gestionar pedidos

¡Bienvenido a McKingYa! Este es un proyecto académico desarrollado para las materias Software 2, Laboratorio de Objetos y Administración y Gestión de Bases de Datos.

La idea del proyecto es trabajar con una API que permita consultar información de cadenas y catálogos, además de gestionar pedidos. En este README te contamos cómo está organizado, qué tecnologías utiliza y cómo ponerlo en marcha.

## 🧰 Tecnologías que usamos

Estas son las principales herramientas y tecnologías del proyecto:

- **.NET 10 y ASP.NET Core Minimal APIs:** para desarrollar la API y sus rutas.
- **MySQL 8.4 LTS:** para almacenar la información.
- **InnoDB:** motor de almacenamiento utilizado por MySQL.
- **Dapper 2.1.66:** para facilitar el acceso a los datos desde C#.
- **MySqlConnector 2.4.0:** para conectar la aplicación con MySQL.

## 🧩 ¿Cómo está organizado?

Cada parte del proyecto tiene una responsabilidad distinta. La idea es mantener el código ordenado y que sea más fácil encontrar dónde se realiza cada tarea.

- **McKingYa.API:** recibe las solicitudes HTTP y devuelve las respuestas en formato JSON.
- **McKingYa.Servicios:** reúne los modelos, contratos y servicios que contienen las operaciones y reglas relacionadas con los pedidos.
- **McKingYa.Persistencia:** se ocupa de acceder a la base de datos MySQL utilizando Dapper.
- **BaseDatos:** guarda los scripts SQL necesarios para crear las tablas, definir los procedimientos almacenados y cargar datos de prueba.

## 🌐 Métodos HTTP

La API utiliza distintos métodos HTTP dependiendo de lo que se quiera hacer:

- **GET:** sirve para consultar información. Por ejemplo, obtener la lista de cadenas disponibles.
- **POST:** permite enviar información y crear registros. Por ejemplo, registrar un pedido.
- **PATCH:** permite actualizar algunos datos de un registro existente. Por ejemplo, modificar una cadena.

De esta manera, cada método indica qué tipo de operación se está solicitando.

## 🔎 Parámetros de las rutas

Algunas rutas necesitan recibir información para saber sobre qué registro trabajar. Hay dos formas que aparecen en este proyecto:

- **Parámetro de ruta:** aparece entre llaves. Por ejemplo, en `GET /api/pedidos/{id}`, el valor de `id` indica qué pedido queremos consultar.
- **Parámetro de consulta:** aparece después del signo `?`. Por ejemplo, en `GET /api/pedidos?clienteId=1`, `clienteId` permite indicar de qué cliente queremos ver los pedidos.

## 🧭 Cómo leer una ruta

Cuando veas una ruta con un valor entre llaves, como `/api/pedidos/{id}`, significa que tenés que reemplazar `{id}` por el identificador real del pedido que querés consultar.

Por ejemplo, si el identificador es `5`, la dirección queda `/api/pedidos/5`. Las llaves son solo una forma de indicar que ahí va un valor; no se escriben al enviar la solicitud.

## 📦 Intercambio de información con JSON

La API utiliza **JSON** para recibir y devolver información. Es un formato de texto que permite organizar datos con nombres y valores, y también representar listas.

Por ejemplo, cuando una operación necesita recibir datos, el cliente puede enviarlos en formato JSON. Luego, la API procesa la solicitud y devuelve una respuesta con el resultado.

## 🧪 ¿Cómo probar la API?

Una vez que la aplicación esté en ejecución, podés usar **Scalar** para explorar las rutas disponibles y enviar solicitudes de prueba.

Algunas recomendaciones para empezar:

1. Abrí la dirección local de Scalar que muestra la aplicación al iniciarse, agregando `/scalar`.
2. Elegí una ruta y revisá qué método HTTP utiliza.
3. Si la operación necesita parámetros, completalos antes de enviarla.
4. Para las rutas que reciben información, revisá el formato esperado del cuerpo JSON.
5. Leé la respuesta y el código HTTP para saber cómo se procesó la solicitud.

Conviene empezar por las rutas de consulta (`GET`) y utilizar datos de prueba válidos. Las operaciones que crean o modifican información pueden cambiar los datos de la base, así que es mejor probarlas en un entorno de desarrollo.

## 📖 Algunas palabras que vas a encontrar

- **API:** permite que distintos programas se comuniquen entre sí.
- **Endpoint:** es una dirección de la API que sirve para realizar una operación.
- **Request (solicitud):** es el mensaje que el cliente envía para pedir información o realizar una acción.
- **Response (respuesta):** es el mensaje que la API devuelve después de procesar la solicitud.
- **Base de datos:** es el lugar donde se almacena y organiza la información del sistema.

## 🗄️ Preparar la base de datos

Para crear y cargar la base de datos, hay que ejecutar los siguientes scripts desde MySQL y respetar este orden:

1. `BaseDatos/01_ddl.sql`
2. `BaseDatos/02_procedimientos.sql`
3. `BaseDatos/03_datos_prueba.sql`

El orden es importante porque primero se crean las estructuras, después los procedimientos y finalmente se cargan los datos de prueba.

### Copia de seguridad

Si necesitás generar un respaldo completo de la base de datos, incluyendo los procedimientos almacenados, podés utilizar:

```bash
mysqldump -u usuario -p --routines --databases mckingya > BaseDatos/backup.sql
```

Para restaurar ese respaldo:

```bash
mysql -u usuario -p < BaseDatos/backup.sql
```

## ⚙️ Configurar la conexión

Antes de ejecutar la aplicación, hay que configurar los datos de conexión a MySQL.

1. Copiá el archivo `McKingYa.API/appsettings.example.json`.
2. Guardá la copia con el nombre `appsettings.json` dentro de `McKingYa.API`.
3. Editá los datos para que coincidan con tu configuración local de MySQL.

**Importante:** no subas contraseñas reales ni datos privados de conexión al repositorio.

## 📋 Antes de empezar

Antes de poner en marcha McKingYa, asegurate de tener instaladas estas herramientas:

- **.NET SDK 10:** necesario para restaurar, compilar y ejecutar la API.
- **MySQL 8.4:** necesario para crear y utilizar la base de datos.
- **Un editor de código:** por ejemplo, Visual Studio o Visual Studio Code, para revisar los archivos del proyecto.

Podés comprobar si .NET está disponible abriendo una terminal y ejecutando `dotnet --version`. Para verificar el cliente de MySQL, podés ejecutar `mysql --version`.

Si alguno de esos comandos no se reconoce, revisá que la herramienta esté instalada y agregada al PATH del sistema.

## ▶️ ¿Cómo ejecutar el proyecto?

Abrí una terminal en la carpeta principal del repositorio y ejecutá estos comandos, uno por uno:

```bash
dotnet restore
dotnet build
dotnet run --project McKingYa.API
```

¿Para qué sirve cada uno?

- `dotnet restore`: prepara y descarga las dependencias necesarias.
- `dotnet build`: compila el proyecto para comprobar que se pueda construir.
- `dotnet run --project McKingYa.API`: inicia la aplicación de la API.

Una vez iniciada, podés consultar la documentación interactiva desde **`/scalar`**. La descripción OpenAPI está disponible en **`/openapi/v1.json`**.

### ¿Qué son OpenAPI y Scalar?

OpenAPI describe las rutas de la API y la información que cada una recibe y devuelve. Scalar toma esa descripción y la presenta en una página interactiva, donde es más cómodo revisar los endpoints y conocer cómo funcionan.

## 🛠️ Si aparece algún error al ejecutar

Si la aplicación no inicia como esperabas, podés revisar algunos puntos antes de continuar:

- **Error al compilar:** comprobá que estés usando el SDK de .NET 10 y que se hayan restaurado las dependencias.
- **No se puede conectar con MySQL:** revisá que el servidor esté iniciado y que los datos de conexión de `appsettings.json` sean correctos.
- **No se encuentra una tabla o procedimiento:** verificá que hayas ejecutado los scripts SQL en el orden indicado en la sección de base de datos.
- **No abre Scalar:** confirmá que la API siga ejecutándose y que estés usando la dirección local correcta con la ruta `/scalar`.

Si el problema continúa, revisá el mensaje completo que aparece en la terminal: suele dar una pista sobre qué parte necesita atención.

## 👥 Clientes ficticios para las pruebas

El proyecto incluye estos clientes de ejemplo:

- **ID 1:** Cliente Prueba Uno.
- **ID 2:** Cliente Prueba Dos.

## 🛒 Ejemplo de un pedido mínimo

Para la vista previa y la confirmación de un pedido se reciben los siguientes datos:

- `cadenaId`: identificador de la cadena.
- `clienteId`: identificador del cliente.
- `itemId`: identificador del producto o ítem.
- `cantidad`: cantidad solicitada.
- `precioAceptado`: precio aceptado para ese ítem.

Como ejemplo, se pueden solicitar dos combos de $3.200 cada uno y una limonada de $900. El total sería de **$7.300**. Al confirmar el pedido, se vuelve a enviar el precio aceptado de cada ítem.

## 📍 Rutas disponibles

Estas son las rutas principales incluidas en el proyecto:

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

## 🔄 ¿Qué pasa cuando se hace una solicitud?

A grandes rasgos, el recorrido de una solicitud dentro del proyecto es el siguiente:

1. Un cliente (por ejemplo, una aplicación o una herramienta como Scalar) envía una solicitud a una ruta de la API.
2. **McKingYa.API** recibe la solicitud y la dirige a la operación correspondiente.
3. La lógica de **McKingYa.Servicios** se encarga de las reglas de esa operación.
4. Cuando hace falta consultar o guardar información, **McKingYa.Persistencia** accede a MySQL.
5. La API devuelve una respuesta al cliente, normalmente en formato JSON.

Este esquema sirve para entender cómo se relacionan las partes del proyecto sin necesidad de conocer todavía todos los detalles del código.

## 📬 Códigos de respuesta HTTP

Además de los datos, cada respuesta de una API incluye un código que ayuda a entender cómo salió la solicitud. Algunos códigos habituales son:

- **200 – OK:** la solicitud se procesó correctamente.
- **201 – Created:** se creó un recurso nuevo.
- **400 – Bad Request:** los datos enviados no son válidos o la solicitud está mal formada.
- **404 – Not Found:** no se encontró el recurso solicitado.
- **500 – Internal Server Error:** ocurrió un problema inesperado en el servidor.

Estos son significados generales de HTTP. El código concreto que devuelve cada ruta depende de cómo esté implementada esa operación.

## 📝 Estado del proyecto

El repositorio incluye la estructura inicial, los scripts de base de datos, los repositorios y las rutas de la API.

Todavía es importante realizar las verificaciones correspondientes antes de dar la entrega por validada: compilar el proyecto, ejecutar las pruebas automatizadas y probar la integración con MySQL 8.4. El respaldo de la base de datos se genera en el entorno local utilizando el comando indicado más arriba.

---

**McKingYa** — Proyecto académico de desarrollo de una API web para la gestión de pedidos.
