using Dapper;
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
        {
            Console.WriteLine("PRUEBA NO EJECUTADA: configure MCKINGYA_TEST_CONNECTION con una base de pruebas ya inicializada.");
            return;
        }

        await using var conexion = new MySqlConnection(_cadena);
        await conexion.OpenAsync();
        var antes = await conexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM pedidos");

        var error = await Record.ExceptionAsync(async () =>
        {
            await conexion.ExecuteAsync(
                "sp_registrar_pedido",
                new
                {
                    p_cliente_id = 1,
                    p_cadena_id = 1,
                    p_total = 1.00m,
                    p_lineas = "[{\\"itemId\\":999999,\\"nombre\\":\\"Falla intencional\\",\\"cantidad\\":1,\\"precioUnitario\\":1.00}]",
                    p_pedido_id = 0
                },
                commandType: System.Data.CommandType.StoredProcedure);
        });

        Assert.NotNull(error);
        await using var otraConexion = new MySqlConnection(_cadena);
        var despues = await otraConexion.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM pedidos");
        Assert.Equal(antes, despues);
    }
}
