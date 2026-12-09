using McKingYa.Persistencia;
using McKingYa.Servicios;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

var cadenaConexion = builder.Configuration.GetConnectionString("MySql");
if (string.IsNullOrWhiteSpace(cadenaConexion))
    throw new InvalidOperationException("Configure ConnectionStrings:MySql en appsettings.json o mediante variables de entorno.");

builder.Services.AddSingleton(new Conexion(cadenaConexion));
builder.Services.AddScoped<IRepositorio, Repositorio>();
builder.Services.AddScoped<ServicioCatalogo>();
builder.Services.AddScoped<ServicioPedidos>();

var app = builder.Build();
app.MapOpenApi();

app.MapGet("/api/cadenas", async (IRepositorio r) =>
    Results.Ok(await r.ListarCadenas(false)));

app.MapGet("/api/cadenas/{id:int}/catalogo", async (int id, string? busqueda, int? categoriaId, IRepositorio r) =>
{
    var cadena = await r.ObtenerCadena(id);
    if (cadena == null || !cadena.Activa) return Results.NotFound();
    return Results.Ok(new
    {
        cadena,
        categorias = await r.ListarCategorias(id, false),
        items = await r.ListarItems(id, busqueda, categoriaId, false)
    });
});

app.MapGet("/api/admin/cadenas", async (IRepositorio r) =>
    Results.Ok(await r.ListarCadenas(true)));

app.MapPost("/api/admin/cadenas", async (Cadena cadena, ServicioCatalogo servicio) =>
{
    try
    {
        var id = await servicio.GuardarCadena(cadena);
        cadena.Id = id;
        return Results.Created($"/api/admin/cadenas/{id}", cadena);
    }
    catch (ArgumentException e) { return Results.BadRequest(e.Message); }
});

app.MapPatch("/api/admin/cadenas/{id:int}", async (int id, Cadena cadena, ServicioCatalogo servicio) =>
{
    cadena.Id = id;
    try { return await servicio.ActualizarCadena(cadena) ? Results.Ok(cadena) : Results.NotFound(); }
    catch (ArgumentException e) { return Results.BadRequest(e.Message); }
});

app.MapGet("/api/admin/cadenas/{id:int}/catalogo", async (int id, IRepositorio r) =>
{
    var cadena = await r.ObtenerCadena(id);
    if (cadena == null) return Results.NotFound();
    return Results.Ok(new
    {
        cadena,
        categorias = await r.ListarCategorias(id, true),
        items = await r.ListarItems(id, null, null, true)
    });
});

app.MapPost("/api/admin/cadenas/{id:int}/categorias", async (int id, Categoria categoria, ServicioCatalogo servicio) =>
{
    categoria.CadenaId = id;
    try
    {
        categoria.Id = await servicio.GuardarCategoria(categoria);
        return Results.Created($"/api/admin/categorias/{categoria.Id}", categoria);
    }
    catch (ArgumentException e) { return Results.BadRequest(e.Message); }
    catch (KeyNotFoundException e) { return Results.NotFound(e.Message); }
});

app.MapPatch("/api/admin/categorias/{id:int}", async (int id, Categoria categoria, ServicioCatalogo servicio) =>
{
    categoria.Id = id;
    try { return await servicio.ActualizarCategoria(categoria) ? Results.Ok(categoria) : Results.NotFound(); }
    catch (ArgumentException e) { return Results.BadRequest(e.Message); }
});

app.MapPost("/api/admin/cadenas/{id:int}/items", async (int id, Item item, ServicioCatalogo servicio) =>
{
    item.CadenaId = id;
    try
    {
        item.Id = await servicio.GuardarItem(item);
        return Results.Created($"/api/admin/items/{item.Id}", item);
    }
    catch (ArgumentException e) { return Results.BadRequest(e.Message); }
    catch (KeyNotFoundException e) { return Results.NotFound(e.Message); }
});

app.MapPatch("/api/admin/items/{id:int}", async (int id, Item item, ServicioCatalogo servicio) =>
{
    item.Id = id;
    try { return await servicio.ActualizarItem(item) ? Results.Ok(item) : Results.NotFound(); }
    catch (ArgumentException e) { return Results.BadRequest(e.Message); }
    catch (KeyNotFoundException e) { return Results.NotFound(e.Message); }
});

app.MapPost("/api/pedidos/vista-previa", async (PedidoEntrada pedido, ServicioPedidos servicio) =>
{
    try { return Results.Ok(await servicio.VistaPrevia(pedido)); }
    catch (ArgumentException e) { return Results.BadRequest(e.Message); }
    catch (KeyNotFoundException e) { return Results.NotFound(e.Message); }
    catch (InvalidOperationException e) { return Results.Conflict(e.Message); }
});

app.MapPost("/api/pedidos", async (PedidoEntrada pedido, ServicioPedidos servicio) =>
{
    try
    {
        var resultado = await servicio.Confirmar(pedido);
        return Results.Created($"/api/pedidos/{resultado.Numero}", resultado);
    }
    catch (KeyNotFoundException e) { return Results.NotFound(e.Message); }
    catch (ArgumentException e) { return Results.BadRequest(e.Message); }
    catch (InvalidOperationException e) { return Results.Conflict(e.Message); }
});

app.MapGet("/api/pedidos", async (int clienteId, IRepositorio r) =>
{
    if (clienteId <= 0) return Results.BadRequest("Debe indicar un clienteId válido.");
    return Results.Ok(await r.ListarPedidos(clienteId));
});

app.MapGet("/api/pedidos/{id:int}", async (int id, IRepositorio r) =>
{
    var pedido = await r.ObtenerPedido(id);
    return pedido == null ? Results.NotFound() : Results.Ok(pedido);
});

app.Run();

public partial class Program { }
