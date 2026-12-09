# McKingYa - Web API de pedidos

Proyecto académico de Software 2 para Laboratorio de Objetos y Administración y Gestión de Bases de Datos.

## Tecnologías
- .NET SDK 10.0, destino net10.0 y ASP.NET Core 10 Minimal APIs.
- MySQL 8.4 LTS con InnoDB.
- Dapper 2.1.66 y MySqlConnector 2.4.0.

## Arquitectura
`McKingYa.API` recibe HTTP y devuelve JSON. `McKingYa.Servicios` contiene modelos, contratos y reglas de catálogo y pedidos. `McKingYa.Persistencia` implementa el acceso a MySQL con Dapper.

Flujo: HTTP → API → servicios → repositorio Dapper → MySQL. Los endpoints no ejecutan SQL ni calculan importes.

## Requisitos previos
- .NET SDK 10.0.
- MySQL Server 8.4 LTS.
- Visual Studio 2022 actualizado para .NET 10 o Visual Studio Code.

Comprobar versiones:
```bash
dotnet --version
mysql --version
```

## Base de datos
Ejecutar los scripts en este orden desde la raíz del repositorio:
```bash
mysql -u root -p < BaseDatos/01_ddl.sql
mysql -u root -p < BaseDatos/02_procedimientos.sql
mysql -u root -p < BaseDatos/03_datos_prueba.sql
```
Los scripts están pensados para una base de práctica vacía. No volver a ejecutar el script de datos sin limpiar la base, porque los IDs de prueba ya existen.

Clientes ficticios:
- ID 1: Cliente Prueba Uno.
- ID 2: Cliente Prueba Dos.

El caso de prueba del enunciado usa dos Combo Clásico de $3.200 y una Limonada de $900: total $7.300.

## Configuración de conexión
Copiar `McKingYa.API/appsettings.example.json` como `McKingYa.API/appsettings.json` y completar usuario y contraseña locales. No subir el archivo local con credenciales reales.

También se puede usar la variable de entorno `ConnectionStrings__MySql`.

## Restaurar un backup
Para generar un backup real con esquema, datos y rutinas:
```bash
mysqldump -u root -p --routines --triggers --databases mckingya > BaseDatos/backup.sql
```
Para restaurarlo en otra base/instancia descartable:
```bash
mysql -u root -p < BaseDatos/backup.sql
```
Después verificar que existen las siete tablas, las rutinas `sp_guardar_*`, `sp_actualizar_*` y `sp_registrar_pedido`, los dos clientes y las dos cadenas. El archivo `BaseDatos/backup.sql` del repositorio es un respaldo reproducible de referencia; el respaldo real debe generarse desde MySQL con el comando anterior.

## Compilar y ejecutar
```bash
dotnet restore McKingYa.sln
dotnet build McKingYa.sln
dotnet run --project McKingYa.API
```
OpenAPI: `/openapi/v1.json`.

## Pruebas
Pruebas unitarias de servicios:
```bash
dotnet test McKingYa.Pruebas/McKingYa.Pruebas.csproj
```

Pruebas de integración de persistencia (requieren una base de pruebas con los tres scripts ejecutados):
```powershell
$env:MCKINGYA_TEST_CONNECTION="Server=localhost;Port=3306;Database=mckingya;User ID=root;Password=TU_CLAVE;"
dotnet test McKingYa.Pruebas.Integracion/McKingYa.Pruebas.Integracion.csproj
```
En Linux/macOS:
```bash
export MCKINGYA_TEST_CONNECTION="Server=localhost;Port=3306;Database=mckingya;User ID=root;Password=TU_CLAVE;"
dotnet test McKingYa.Pruebas.Integracion/McKingYa.Pruebas.Integracion.csproj
```
La prueba de rollback provoca un error de clave foránea al insertar una línea después del encabezado y comprueba desde otra conexión que no quedó el pedido. Si la variable no está configurada, esa prueba informa que no se ejecutó; no debe considerarse evidencia de rollback.

## Endpoints
1. GET /api/cadenas
2. GET /api/cadenas/{id}/catalogo?busqueda=&categoriaId=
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

Las rutas `/admin` son administrativas por convención del enunciado; no hay autenticación ni roles.

## Ejemplo de pedido
Vista previa:
```json
{
  "cadenaId": 1,
  "items": [
    { "itemId": 1, "cantidad": 2, "precioAceptado": 3200 },
    { "itemId": 2, "cantidad": 1, "precioAceptado": 900 }
  ]
}
```
Para confirmar, agregar `"clienteId": 1` y enviar el mismo cuerpo a POST /api/pedidos. La API calcula los importes con los precios de MySQL y compara `precioAceptado`. La respuesta exitosa es HTTP 201.

## Combos
Para crear o editar un combo, enviar `tipo: "COMBO"` y una lista `componentes` con `productoId` y `cantidad`. Cada componente debe ser un producto de la misma cadena. Para un producto normal usar `tipo: "PRODUCTO"` y una lista de componentes vacía.

## Integración continua
GitHub Actions compila la solución y ejecuta las pruebas unitarias en cada push a main/completar-consigna y en pull requests hacia main. Las pruebas de integración requieren una base MySQL configurada localmente y se ejecutan por separado.

## Estado
Se agregaron procedimientos de catálogo y de pedido, servicio de catálogo, componentes de combos, pruebas unitarias, prueba de rollback y workflow de compilación. La validación definitiva requiere ejecutar los comandos de compilación, pruebas y restauración en un entorno con .NET 10 y MySQL 8.4.
