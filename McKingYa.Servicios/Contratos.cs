namespace McKingYa.Servicios;

public interface IRepositorio
{
    IEnumerable<Cadena> ListarCadenas(bool incluirInactivas);
    Cadena? ObtenerCadena(int id);
    int GuardarCadena(Cadena cadena);
    bool ActualizarCadena(Cadena cadena);
    IEnumerable<Categoria> ListarCategorias(int cadenaId, bool incluirInactivas);
    int GuardarCategoria(Categoria categoria);
    bool ActualizarCategoria(Categoria categoria);
    IEnumerable<Item> ListarItems(int cadenaId, string? busqueda, int? categoriaId, bool incluirNoDisponibles);
    Item? ObtenerItem(int id);
    int GuardarItem(Item item);
    bool ActualizarItem(Item item);
    bool ExisteCliente(int clienteId);
    int RegistrarPedido(Pedido pedido);
    IEnumerable<Pedido> ListarPedidos(int clienteId);
    Pedido? ObtenerPedido(int id);
}
