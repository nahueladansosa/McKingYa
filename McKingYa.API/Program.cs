using McKingYa.Persistencia;
using McKingYa.Servicios;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
var cadenaConexion = builder.Configuration.GetConnectionString("MySql") ?? "Server=localhost;Database=mckingya;User ID=root;Password=;";
builder.Services.AddSingleton(new Conexion(cadenaConexion));
builder.Services.AddScoped<IRepositorio, Repositorio>();
builder.Services.AddScoped<ServicioPedidos>();

var app = builder.Build();

// Genera el documento OpenAPI y publica la interfaz interactiva de Scalar.
app.MapOpenApi();
app.MapScalarApiReference(options => options.WithTitle("McKingYa API"));

// Al entrar a la dirección principal, abrir Scalar automáticamente.
app.MapGet("/", () => Results.Redirect("/scalar"));

app.MapGet(
    "/api/cadenas",
    async (IRepositorio r) => Results.Ok(await r.ListarCadenas(false)));
app.MapGet("/api/cadenas/{id:int}/catalogo", async (int id, string? busqueda, int? categoriaId, IRepositorio r) =>
{
    var cadena = await r.ObtenerCadena(id);
    if (cadena == null || !cadena.Activa) return Results.NotFound();
    return Results.Ok(new { cadena, categorias = await r.ListarCategorias(id, false), items = await r.ListarItems(id, busqueda, categoriaId, false) });
});
app.MapGet(
    "/api/admin/cadenas",
    async (IRepositorio r) => Results.Ok(await r.ListarCadenas(true)));
app.MapPost("/api/admin/cadenas", async (Cadena c, IRepositorio r) => Results.Created($"/api/admin/cadenas/{await r.GuardarCadena(c)}", c));
app.MapPatch("/api/admin/cadenas/{id:int}", async (int id, Cadena c, IRepositorio r) =>
{
    c.Id = id;
    return await r.ActualizarCadena(c) ? Results.Ok(c) : Results.NotFound();
});
app.MapGet("/api/admin/cadenas/{id:int}/catalogo", async (int id, IRepositorio r) =>
{
    var c = await r.ObtenerCadena(id);
    return c == null ? Results.NotFound() : Results.Ok(new { cadena = c, categorias = await r.ListarCategorias(id, true), items = await r.ListarItems(id, null, null, true) });
});
app.MapPost("/api/admin/cadenas/{id:int}/categorias", async (int id, Categoria c, IRepositorio r) =>
{
    c.CadenaId = id;
    return Results.Created($"/api/admin/categorias/{await r.GuardarCategoria(c)}", c);
});
app.MapPatch("/api/admin/categorias/{id:int}", async (int id, Categoria c, IRepositorio r) =>
{
    c.Id = id;
    return await r.ActualizarCategoria(c) ? Results.Ok(c) : Results.NotFound();
});
app.MapPost("/api/admin/cadenas/{id:int}/items", async (int id, Item i, IRepositorio r) =>
{
    // Evita guardar productos con un precio menor que cero.
    if (i.Precio < 0) return Results.BadRequest("El precio no puede ser negativo.");
    i.CadenaId = id;
    var nuevoId = await r.GuardarItem(i);
    return Results.Created($"/api/admin/items/{nuevoId}", i);
});
app.MapPatch("/api/admin/items/{id:int}", async (int id, Item i, IRepositorio r) =>
{
    if (i.Precio < 0) return Results.BadRequest("El precio no puede ser negativo.");
    i.Id = id;
    return await r.ActualizarItem(i) ? Results.Ok(i) : Results.NotFound();
});
app.MapPost("/api/pedidos/vista-previa", async (PedidoEntrada p, ServicioPedidos s) =>
{
    try
    {
        return Results.Ok(await s.VistaPrevia(p));
    }
    catch (ArgumentException e)
    {
        return Results.BadRequest(e.Message);
    }
    catch (InvalidOperationException e)
    {
        return Results.Conflict(e.Message);
    }
});
app.MapPost("/api/pedidos", async (PedidoEntrada p, ServicioPedidos s) =>
{
    try
    {
        var resultado = await s.Confirmar(p);
        return Results.Created($"/api/pedidos/{resultado.Numero}", resultado);
    }
    catch (KeyNotFoundException e)
    {
        return Results.NotFound(e.Message);
    }
    catch (ArgumentException e)
    {
        return Results.BadRequest(e.Message);
    }
    catch (InvalidOperationException e)
    {
        return Results.Conflict(e.Message);
    }
});
app.MapGet(
    "/api/pedidos",
    async (int clienteId, IRepositorio r) => Results.Ok(await r.ListarPedidos(clienteId)));
app.MapGet(
    "/api/pedidos/{id:int}",
    async (int id, IRepositorio r) =>
    {
        var pedido = await r.ObtenerPedido(id);
        return pedido == null ? Results.NotFound() : Results.Ok(pedido);
    });

app.Run();
