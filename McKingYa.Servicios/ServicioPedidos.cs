namespace McKingYa.Servicios;

public class ServicioPedidos
{
    private const string EstadoVistaPrevia = "VISTA_PREVIA";
    private const string EstadoConfirmado = "CONFIRMADO";

    private readonly IRepositorio _repositorio;

    public ServicioPedidos(IRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<ResultadoPedido> VistaPrevia(PedidoEntrada entrada)
    {
        if (entrada.Items == null || entrada.Items.Count == 0)
        {
            throw new ArgumentException("El pedido no tiene productos.");
        }
        if (entrada.Items.Any(x => x is null || x.Cantidad <= 0))
        {
            throw new ArgumentException("Las cantidades deben ser positivas.");
        }

        var lineas = new List<LineaPedido>();
        decimal total = 0;

        foreach (var solicitado in entrada.Items)
        {
            var item = await _repositorio.ObtenerItem(solicitado.ItemId);
            if (item == null || !item.Disponible || item.CadenaId != entrada.CadenaId)
            {
                throw new InvalidOperationException("El producto no existe, no está disponible o pertenece a otra cadena.");
            }

            var linea = CrearLineaPedido(item, solicitado.Cantidad);
            lineas.Add(linea);
            total += linea.Subtotal;
        }

        return new ResultadoPedido
        {
            Estado = EstadoVistaPrevia,
            Total = total,
            Lineas = lineas
        };
    }


    private static LineaPedido CrearLineaPedido(Item item, int cantidad)
    {
        return new LineaPedido
        {
            ItemId = item.Id,
            Nombre = item.Nombre,
            Cantidad = cantidad,
            PrecioUnitario = item.Precio
        };
    }

    public async Task<ResultadoPedido> Confirmar(PedidoEntrada entrada)
    {
        if (!await _repositorio.ExisteCliente(entrada.ClienteId))
        {
            throw new KeyNotFoundException("El cliente indicado no existe.");
        }

        var vista = await VistaPrevia(entrada);
        foreach (var solicitado in entrada.Items)
        {
            var item = await _repositorio.ObtenerItem(solicitado.ItemId);
            if (item == null || item.Precio != solicitado.PrecioAceptado)
            {
                throw new InvalidOperationException("El precio cambió. Solicite una nueva vista previa.");
            }
        }

        var pedido = new Pedido
        {
            ClienteId = entrada.ClienteId,
            CadenaId = entrada.CadenaId,
            Total = vista.Total,
            Lineas = vista.Lineas
        };
        pedido.Id = await _repositorio.RegistrarPedido(pedido);
        return new ResultadoPedido
        {
            Numero = pedido.Id,
            Estado = EstadoConfirmado,
            Total = pedido.Total,
            Lineas = pedido.Lineas
        };
    }
}
