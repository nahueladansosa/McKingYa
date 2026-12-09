using System.Data;
using Dapper;
using McKingYa.Persistencia;
using McKingYa.Servicios;
using MySqlConnector;
using Xunit;

namespace McKingYa.Pruebas.Integracion;

public class RepositorioIntegracionTests
{
    private readonly string? _cadena = Environment.GetEnvironmentVariable("MCKINGYA_TEST_CONNECTION");

    [Fact]
    public async Task ProcedimientoPedido_HaceRollbackSiFallaUnaLinea()
    {
        if (string.IsNullOrWhiteSpace(_cadena))
            throw new InvalidOperationException("Configure MCKINGYA_TEST_CONNECTION. La prueba de rollback no puede omitirse.");

        await using var conexion = new MySqlConnection(_cadena);
        await conexion.OpenAsync();
        var antes = await conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM pedidos");

        var parametros = new DynamicParameters();
        parametros.Add("p_cliente_id", 1);
        parametros.Add("p_cadena_id", 1);
        parametros.Add("p_total", 1.00m);
        parametros.Add("p_lineas", """[{"itemId":999999,"nombre":"Falla intencional","cantidad":1,"precioUnitario":1.00}]""");
        parametros.Add("p_pedido_id", dbType: DbType.Int32, direction: ParameterDirection.Output);

        var error = await Record.ExceptionAsync(() =>
            conexion.ExecuteAsync("sp_registrar_pedido", parametros, commandType: CommandType.StoredProcedure));

        Assert.NotNull(error);
        await using var otraConexion = new MySqlConnection(_cadena);
        var despues = await otraConexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM pedidos");
        Assert.Equal(antes, despues);
    }

    [Fact]
    public async Task Repositorio_GuardaCadenaUsandoProcedimientoAlmacenado()
    {
        if (string.IsNullOrWhiteSpace(_cadena))
            throw new InvalidOperationException("Configure MCKINGYA_TEST_CONNECTION para ejecutar las pruebas de integración.");

        var repositorio = new Repositorio(new Conexion(_cadena));
        var nombre = "Cadena prueba " + Guid.NewGuid().ToString("N");
        var id = await repositorio.GuardarCadena(new Cadena { Nombre = nombre, Descripcion = "Prueba automatizada", Activa = true });

        try
        {
            var guardada = await repositorio.ObtenerCadena(id);
            Assert.NotNull(guardada);
            Assert.Equal(nombre, guardada.Nombre);
        }
        finally
        {
            await using var conexion = new MySqlConnection(_cadena);
            await conexion.ExecuteAsync("DELETE FROM cadenas WHERE id=@id", new { id });
        }
    }

    [Fact]
    public async Task Repositorio_RegistraPedidoCompletoYConservaDetalle()
    {
        if (string.IsNullOrWhiteSpace(_cadena))
            throw new InvalidOperationException("Configure MCKINGYA_TEST_CONNECTION para ejecutar las pruebas de integración.");

        var repositorio = new Repositorio(new Conexion(_cadena));
        var pedido = new Pedido
        {
            ClienteId = 1,
            CadenaId = 1,
            Total = 7300m,
            Lineas = new List<LineaPedido>
            {
                new() { ItemId = 1, Nombre = "Combo Clásico", Cantidad = 2, PrecioUnitario = 3200m },
                new() { ItemId = 2, Nombre = "Limonada", Cantidad = 1, PrecioUnitario = 900m }
            }
        };

        var id = await repositorio.RegistrarPedido(pedido);
        try
        {
            var recuperado = await repositorio.ObtenerPedido(id);
            Assert.NotNull(recuperado);
            Assert.Equal(7300m, recuperado.Total);
            Assert.Equal(2, recuperado.Lineas.Count);
        }
        finally
        {
            await using var conexion = new MySqlConnection(_cadena);
            await conexion.ExecuteAsync("DELETE FROM pedido_lineas WHERE pedido_id=@id; DELETE FROM pedidos WHERE id=@id;", new { id });
        }
    }
}
