namespace McKingYa.Servicios;

public interface IRepositorio
{
    Task<IEnumerable<Cadena>> ListarCadenas(
        bool incluirInactivas);
    Task<Cadena?> ObtenerCadena(int id);
    Task<int> GuardarCadena(Cadena cadena);
    Task<bool> ActualizarCadena(Cadena cadena);
    Task<IEnumerable<Categoria>> ListarCategorias(
        int cadenaId,
        bool incluirInactivas);
    Task<int> GuardarCategoria(Categoria categoria);
    Task<bool> ActualizarCategoria(Categoria categoria);
    Task<IEnumerable<Item>> ListarItems(
        int cadenaId,
        string? busqueda,
        int? categoriaId,
        bool incluirNoDisponibles);
    Task<Item?> ObtenerItem(int id);
    Task<int> GuardarItem(Item item);
    Task<bool> ActualizarItem(Item item);
    Task<bool> ExisteCliente(int clienteId);
    Task<int> RegistrarPedido(
        Pedido pedido);
    Task<IEnumerable<Pedido>> ListarPedidos(int clienteId);
    Task<Pedido?> ObtenerPedido(int id);
}
