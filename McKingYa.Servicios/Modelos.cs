namespace McKingYa.Servicios;

public class Cadena
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public bool Activa { get; set; }
}

public class Categoria
{
    public int Id { get; set; }
    public int CadenaId { get; set; }
    public string Nombre { get; set; } = "";
    public bool Activa { get; set; }
}

public class Item
{
    public int Id { get; set; }
    public int CadenaId { get; set; }
    public int CategoriaId { get; set; }
    public string Nombre { get; set; } = "";
    public string Tipo { get; set; } = "PRODUCTO";
    public decimal Precio { get; set; }
    public string? ImagenUrl { get; set; }
    public bool Disponible { get; set; }
}

public class ComponenteCombo
{
    public int ProductoId
    {
        get;
        set;
    }

    public int Cantidad
    {
        get;
        set;
    }
}

public class LineaPedidoEntrada
{
    public int ItemId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioAceptado { get; set; }
}

public class PedidoEntrada
{
    public int CadenaId { get; set; }
    public int ClienteId { get; set; }
    public List<LineaPedidoEntrada> Items { get; set; } = new List<LineaPedidoEntrada>();
}

public class LineaPedido
{
    public int ItemId
    {
        get;
        set;
    }

    public string Nombre
    {
        get;
        set;
    } = "";

    public int Cantidad
    {
        get;
        set;
    }

    public decimal PrecioUnitario
    {
        get;
        set;
    }

    public decimal Subtotal => Cantidad * PrecioUnitario;
}

public class Pedido
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int CadenaId { get; set; }
    public string Estado { get; set; } = "CONFIRMADO";
    public decimal Total { get; set; }
    public DateTime Fecha { get; set; }
    public List<LineaPedido> Lineas { get; set; } = new();
}

public class ResultadoPedido
{
    public int Numero { get; set; }
    public string Estado { get; set; } = "";
    public decimal Total { get; set; }
    public List<LineaPedido> Lineas { get; set; } = new();
}
