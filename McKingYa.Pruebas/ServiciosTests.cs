using McKingYa.Servicios;
using Xunit;

namespace McKingYa.Pruebas;

public class ServiciosTests
{
    [Fact]
    public async Task VistaPrevia_CalculaTotalDe7300()
    {
        var repositorio = new RepositorioFalso();
        repositorio.Items[1] = new Item { Id = 1, CadenaId = 1, Nombre = "Combo Clásico", Tipo = "COMBO", Precio = 3200, Disponible = true };
        repositorio.Items[2] = new Item { Id = 2, CadenaId = 1, Nombre = "Limonada", Precio = 900, Disponible = true };

        var servicio = new ServicioPedidos(repositorio);
        var entrada = new PedidoEntrada
        {
            CadenaId = 1,
            Items = new List<LineaPedidoEntrada>
            {
                new() { ItemId = 1, Cantidad = 2 },
                new() { ItemId = 2, Cantidad = 1 }
            }
        };

        var resultado = await servicio.VistaPrevia(entrada);

        Assert.Equal(7300m, resultado.Total);
        Assert.Equal(2, resultado.Lineas.Count);
    }

    [Fact]
    public async Task VistaPrevia_RechazaCantidadCero()
    {
        var servicio = new ServicioPedidos(new RepositorioFalso());
        var entrada = new PedidoEntrada { CadenaId = 1, Items = new() { new() { ItemId = 1, Cantidad = 0 } } };

        await Assert.ThrowsAsync<ArgumentException>(() => servicio.VistaPrevia(entrada));
    }

    [Fact]
    public async Task VistaPrevia_RechazaCarritoDeOtraCadena()
    {
        var repositorio = new RepositorioFalso();
        repositorio.Items[5] = new Item { Id = 5, CadenaId = 2, Nombre = "Agua", Precio = 700, Disponible = true };
        var servicio = new ServicioPedidos(repositorio);
        var entrada = new PedidoEntrada { CadenaId = 1, Items = new() { new() { ItemId = 5, Cantidad = 1 } } };

        await Assert.ThrowsAsync<InvalidOperationException>(() => servicio.VistaPrevia(entrada));
    }

    [Fact]
    public async Task Confirmar_RechazaClienteInexistente()
    {
        var repositorio = new RepositorioFalso();
        var servicio = new ServicioPedidos(repositorio);
        var entrada = new PedidoEntrada { CadenaId = 1, ClienteId = 99, Items = new() { new() { ItemId = 1, Cantidad = 1, PrecioAceptado = 3200 } } };

        await Assert.ThrowsAsync<KeyNotFoundException>(() => servicio.Confirmar(entrada));
    }

    [Fact]
    public async Task Confirmar_RechazaPrecioDesactualizado()
    {
        var repositorio = new RepositorioFalso();
        repositorio.Clientes.Add(1);
        repositorio.Items[1] = new Item { Id = 1, CadenaId = 1, Nombre = "Combo", Precio = 3500, Disponible = true };
        var servicio = new ServicioPedidos(repositorio);
        var entrada = new PedidoEntrada { CadenaId = 1, ClienteId = 1, Items = new() { new() { ItemId = 1, Cantidad = 1, PrecioAceptado = 3200 } } };

        await Assert.ThrowsAsync<InvalidOperationException>(() => servicio.Confirmar(entrada));
        Assert.Equal(0, repositorio.PedidosGuardados);
    }

    [Fact]
    public async Task ServicioCatalogo_RechazaComponenteDeOtraCadena()
    {
        var repositorio = new RepositorioFalso();
        repositorio.Categorias[1] = new Categoria { Id = 1, CadenaId = 1, Nombre = "Combos" };
        repositorio.Items[8] = new Item { Id = 8, CadenaId = 2, Tipo = "PRODUCTO", Nombre = "Agua" };
        var servicio = new ServicioCatalogo(repositorio);
        var combo = new Item { CadenaId = 1, CategoriaId = 1, Nombre = "Combo", Tipo = "COMBO", Precio = 1000, Componentes = new() { new() { ProductoId = 8, Cantidad = 1 } } };

        await Assert.ThrowsAsync<ArgumentException>(() => servicio.GuardarItem(combo));
    }

    private sealed class RepositorioFalso : IRepositorio
    {
        public Dictionary<int, Item> Items { get; } = new();
        public Dictionary<int, Categoria> Categorias { get; } = new();
        public HashSet<int> Clientes { get; } = new();
        public int PedidosGuardados { get; private set; }

        public Task<IEnumerable<Cadena>> ListarCadenas(bool incluirInactivas) => Task.FromResult<IEnumerable<Cadena>>(Array.Empty<Cadena>());
        public Task<Cadena?> ObtenerCadena(int id) => Task.FromResult<Cadena?>(new Cadena { Id = id, Nombre = "Cadena" });
        public Task<int> GuardarCadena(Cadena cadena) => Task.FromResult(1);
        public Task<bool> ActualizarCadena(Cadena cadena) => Task.FromResult(true);
        public Task<IEnumerable<Categoria>> ListarCategorias(int cadenaId, bool incluirInactivas) => Task.FromResult<IEnumerable<Categoria>>(Categorias.Values);
        public Task<Categoria?> ObtenerCategoria(int id) => Task.FromResult(Categorias.GetValueOrDefault(id));
        public Task<int> GuardarCategoria(Categoria categoria) => Task.FromResult(1);
        public Task<bool> ActualizarCategoria(Categoria categoria) => Task.FromResult(true);
        public Task<IEnumerable<Item>> ListarItems(int cadenaId, string? busqueda, int? categoriaId, bool incluirNoDisponibles) => Task.FromResult<IEnumerable<Item>>(Items.Values);
        public Task<Item?> ObtenerItem(int id) => Task.FromResult(Items.GetValueOrDefault(id));
        public Task<int> GuardarItem(Item item) => Task.FromResult(1);
        public Task<bool> ActualizarItem(Item item) => Task.FromResult(true);
        public Task<bool> ExisteCliente(int clienteId) => Task.FromResult(Clientes.Contains(clienteId));
        public Task<int> RegistrarPedido(Pedido pedido) { PedidosGuardados++; return Task.FromResult(1); }
        public Task<IEnumerable<Pedido>> ListarPedidos(int clienteId) => Task.FromResult<IEnumerable<Pedido>>(Array.Empty<Pedido>());
        public Task<Pedido?> ObtenerPedido(int id) => Task.FromResult<Pedido?>(null);
    }
}
