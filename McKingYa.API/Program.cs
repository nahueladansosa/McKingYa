using McKingYa.Persistencia;
using McKingYa.Servicios;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
var cadenaConexion = builder.Configuration.GetConnectionString("MySql")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión MySql en la configuración.");
builder.Services.AddSingleton(new Conexion(cadenaConexion));
builder.Services.AddScoped<IRepositorio, Repositorio>();
builder.Services.AddScoped<ServicioPedidos>();

var app = builder.Build();
app.MapOpenApi();
app.MapScalarApiReference(options => options.WithTitle("McKingYa API"));
app.MapGet("/", () => Results.Redirect("/scalar"));

app.MapGet(
    "/api/cadenas",
    (IRepositorio r) => Results.Ok(r.ListarCadenas(false)));
app.MapGet("/api/cadenas/{id:int}/catalogo", (int id, string? busqueda, int? categoriaId, IRepositorio r) =>
{
    var cadena = r.ObtenerCadena(id);
    if (cadena == null || !cadena.Activa) return Results.NotFound();
    return Results.Ok(new { cadena, categorias = r.ListarCategorias(id, false), items = r.ListarItems(id, busqueda, categoriaId, false) });
});
app.MapGet(
    "/api/admin/cadenas",
    (IRepositorio r) => Results.Ok(r.ListarCadenas(true)));
app.MapPost("/api/admin/cadenas", (Cadena c, IRepositorio r) => Results.Created($"/api/admin/cadenas/{r.GuardarCadena(c)}", c));
app.MapPatch("/api/admin/cadenas/{id:int}", (int id, Cadena c, IRepositorio r) =>
{
    c.Id = id;
    return r.ActualizarCadena(c) ? Results.Ok(c) : Results.NotFound();
});
app.MapGet("/api/admin/cadenas/{id:int}/catalogo", (int id, IRepositorio r) =>
{
    var c = r.ObtenerCadena(id);
    return c == null ? Results.NotFound() : Results.Ok(new { cadena = c, categorias = r.ListarCategorias(id, true), items = r.ListarItems(id, null, null, true) });
});
app.MapPost("/api/admin/cadenas/{id:int}/categorias", (int id, Categoria c, IRepositorio r) =>
{
    c.CadenaId = id;
    return Results.Created($"/api/admin/categorias/{r.GuardarCategoria(c)}", c);
});
app.MapPatch("/api/admin/categorias/{id:int}", (int id, Categoria c, IRepositorio r) =>
{
    c.Id = id;
    return r.ActualizarCategoria(c) ? Results.Ok(c) : Results.NotFound();
});
app.MapPost("/api/admin/cadenas/{id:int}/items", (int id, Item i, IRepositorio r) =>
{
    if (i.Precio < 0) return Results.BadRequest("El precio no puede ser negativo.");
    i.CadenaId = id;
    var nuevoId = r.GuardarItem(i);
    return Results.Created($"/api/admin/items/{nuevoId}", i);
});
app.MapPatch("/api/admin/items/{id:int}", (int id, Item i, IRepositorio r) =>
{
    if (i.Precio < 0) return Results.BadRequest("El precio no puede ser negativo.");
    i.Id = id;
    return r.ActualizarItem(i) ? Results.Ok(i) : Results.NotFound();
});
app.MapPost("/api/pedidos/vista-previa", (PedidoEntrada p, ServicioPedidos s) =>
{
    try
    {
        return Results.Ok(s.VistaPrevia(p));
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
app.MapPost("/api/pedidos", (PedidoEntrada p, ServicioPedidos s) =>
{
    try
    {
        var resultado = s.Confirmar(p);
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
    (int clienteId, IRepositorio r) => Results.Ok(r.ListarPedidos(clienteId)));
app.MapGet(
    "/api/pedidos/{id:int}",
    (int id, IRepositorio r) =>
    {
        var pedido = r.ObtenerPedido(id);
        return pedido == null ? Results.NotFound() : Results.Ok(pedido);
    });

app.Run();
