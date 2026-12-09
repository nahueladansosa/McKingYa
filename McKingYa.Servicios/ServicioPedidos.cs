namespace McKingYa.Servicios;

public class ServicioPedidos
{
    private readonly IRepositorio _repositorio;

    public ServicioPedidos(IRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<ResultadoPedido> VistaPrevia(PedidoEntrada entrada)
    {
        ValidarEntrada(entrada);
        var lineas = new List<LineaPedido>();
        decimal total = 0;

        foreach (var solicitado in entrada.Items)
        {
            var item = await _repositorio.ObtenerItem(solicitado.ItemId);
            if (item == null)
                throw new KeyNotFoundException("El producto indicado no existe.");
            if (!item.Disponible || item.CadenaId != entrada.CadenaId)
                throw new InvalidOperationException("El producto no está disponible o pertenece a otra cadena.");

            var linea = new LineaPedido
            {
                ItemId = item.Id,
                Nombre = item.Nombre,
                Cantidad = solicitado.Cantidad,
                PrecioUnitario = item.Precio
            };
            lineas.Add(linea);
            total += linea.Subtotal;
        }

        return new ResultadoPedido { Estado = "VISTA_PREVIA", Total = total, Lineas = lineas };
    }

    public async Task<ResultadoPedido> Confirmar(PedidoEntrada entrada)
    {
        ValidarEntrada(entrada);
        if (!await _repositorio.ExisteCliente(entrada.ClienteId))
            throw new KeyNotFoundException("El cliente indicado no existe.");

        var vista = await VistaPrevia(entrada);
        foreach (var solicitado in entrada.Items)
        {
            var linea = vista.Lineas.First(x => x.ItemId == solicitado.ItemId);
            if (linea.PrecioUnitario != solicitado.PrecioAceptado)
                throw new InvalidOperationException("El precio cambió. Solicite una nueva vista previa.");
        }

        var pedido = new Pedido
        {
            ClienteId = entrada.ClienteId,
            CadenaId = entrada.CadenaId,
            Total = vista.Total,
            Lineas = vista.Lineas
        };
        pedido.Id = await _repositorio.RegistrarPedido(pedido);
        return new ResultadoPedido { Numero = pedido.Id, Estado = "CONFIRMADO", Total = pedido.Total, Lineas = pedido.Lineas };
    }

    private static void ValidarEntrada(PedidoEntrada entrada)
    {
        if (entrada.CadenaId <= 0) throw new ArgumentException("Debe indicar una cadena válida.");
        if (entrada.Items == null || entrada.Items.Count == 0) throw new ArgumentException("El pedido no tiene productos.");
        if (entrada.Items.Any(x => x.ItemId <= 0 || x.Cantidad <= 0))
            throw new ArgumentException("Los productos y las cantidades deben ser válidos y las cantidades positivas.");
        if (entrada.Items.GroupBy(x => x.ItemId).Any(g => g.Count() > 1))
            throw new ArgumentException("No repita el mismo producto en distintas líneas.");
    }
}
