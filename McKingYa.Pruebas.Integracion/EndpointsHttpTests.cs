using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace McKingYa.Pruebas.Integracion;

public class EndpointsHttpTests
{
    [Fact]
    public async Task LosCatorceEndpoints_RespondenSegunElContrato()
    {
        var cadenaConexion = Environment.GetEnvironmentVariable("MCKINGYA_TEST_CONNECTION");
        if (string.IsNullOrWhiteSpace(cadenaConexion))
            throw new InvalidOperationException("Configure MCKINGYA_TEST_CONNECTION para ejecutar las pruebas HTTP.");

        await using var fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((context, configuration) =>
            {
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:MySql"] = cadenaConexion
                });
            });
        });

        var cliente = fabrica.CreateClient();

        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/cadenas")).StatusCode);

        var nombreCadena = "Cadena HTTP " + Guid.NewGuid().ToString("N");
        var crearCadena = await cliente.PostAsJsonAsync("/api/admin/cadenas", new
        {
            nombre = nombreCadena,
            descripcion = "Prueba HTTP",
            activa = true
        });
        Assert.Equal(HttpStatusCode.Created, crearCadena.StatusCode);
        var cadenaJson = JsonDocument.Parse(await crearCadena.Content.ReadAsStringAsync());
        var cadenaId = cadenaJson.RootElement.GetProperty("id").GetInt32();

        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/admin/cadenas")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await cliente.PatchAsJsonAsync($"/api/admin/cadenas/{cadenaId}", new
        {
            nombre = nombreCadena,
            descripcion = "Actualizada",
            activa = true
        })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync($"/api/admin/cadenas/{cadenaId}/catalogo")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync($"/api/cadenas/{cadenaId}/catalogo")).StatusCode);

        var crearCategoria = await cliente.PostAsJsonAsync($"/api/admin/cadenas/{cadenaId}/categorias", new
        {
            nombre = "Productos",
            activa = true
        });
        Assert.Equal(HttpStatusCode.Created, crearCategoria.StatusCode);
        var categoriaJson = JsonDocument.Parse(await crearCategoria.Content.ReadAsStringAsync());
        var categoriaId = categoriaJson.RootElement.GetProperty("id").GetInt32();

        Assert.Equal(HttpStatusCode.OK, (await cliente.PatchAsJsonAsync($"/api/admin/categorias/{categoriaId}", new
        {
            nombre = "Menú",
            activa = true
        })).StatusCode);

        var crearProducto = await cliente.PostAsJsonAsync($"/api/admin/cadenas/{cadenaId}/items", new
        {
            categoriaId,
            nombre = "Hamburguesa de prueba",
            tipo = "PRODUCTO",
            precio = 1800m,
            imagenUrl = (string?)null,
            disponible = true,
            componentes = Array.Empty<object>()
        });
        Assert.Equal(HttpStatusCode.Created, crearProducto.StatusCode);
        var productoJson = JsonDocument.Parse(await crearProducto.Content.ReadAsStringAsync());
        var productoId = productoJson.RootElement.GetProperty("id").GetInt32();

        var crearCombo = await cliente.PostAsJsonAsync($"/api/admin/cadenas/{cadenaId}/items", new
        {
            categoriaId,
            nombre = "Combo HTTP",
            tipo = "COMBO",
            precio = 3200m,
            imagenUrl = (string?)null,
            disponible = true,
            componentes = new[] { new { productoId, cantidad = 1 } }
        });
        Assert.Equal(HttpStatusCode.Created, crearCombo.StatusCode);
        var comboJson = JsonDocument.Parse(await crearCombo.Content.ReadAsStringAsync());
        var comboId = comboJson.RootElement.GetProperty("id").GetInt32();

        Assert.Equal(HttpStatusCode.OK, (await cliente.PatchAsJsonAsync($"/api/admin/items/{comboId}", new
        {
            categoriaId,
            nombre = "Combo HTTP actualizado",
            tipo = "COMBO",
            precio = 3200m,
            imagenUrl = (string?)null,
            disponible = true,
            componentes = new[] { new { productoId, cantidad = 1 } }
        })).StatusCode);

        var vistaPrevia = await cliente.PostAsJsonAsync("/api/pedidos/vista-previa", new
        {
            cadenaId,
            items = new[] { new { itemId = comboId, cantidad = 2, precioAceptado = 3200m } }
        });
        Assert.Equal(HttpStatusCode.OK, vistaPrevia.StatusCode);

        var confirmar = await cliente.PostAsJsonAsync("/api/pedidos", new
        {
            cadenaId,
            clienteId = 1,
            items = new[] { new { itemId = comboId, cantidad = 2, precioAceptado = 3200m } }
        });
        Assert.Equal(HttpStatusCode.Created, confirmar.StatusCode);
        var pedidoJson = JsonDocument.Parse(await confirmar.Content.ReadAsStringAsync());
        var pedidoId = pedidoJson.RootElement.GetProperty("numero").GetInt32();

        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/pedidos?clienteId=1")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync($"/api/pedidos/{pedidoId}")).StatusCode);
    }
}
