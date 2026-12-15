using Dapper;
using McKingYa.Servicios;
using MySqlConnector;

namespace McKingYa.Persistencia;

public class Repositorio : IRepositorio
{
    private readonly Conexion _conexion;
    public Repositorio(Conexion conexion)
    {
        _conexion = conexion;
    }

    public async Task<IEnumerable<Cadena>> ListarCadenas(bool incluirInactivas)
    {
        using var db = _conexion.Crear();
        return await db.QueryAsync<Cadena>(
            "SELECT id, nombre, descripcion, activa AS Activa FROM cadenas WHERE (@incluir = 1 OR activa = 1)",
            new { incluir = incluirInactivas });
    }

    public async Task<Cadena?> ObtenerCadena(int id)
    {
        using var db = _conexion.Crear();
        return await db.QueryFirstOrDefaultAsync<Cadena>(
            "SELECT id, nombre, descripcion, activa AS Activa FROM cadenas WHERE id=@id",
            new { id });
    }

    public async Task<int> GuardarCadena(Cadena c)
    {
        using var db = _conexion.Crear();
        return await db.ExecuteScalarAsync<int>(
            "INSERT INTO cadenas(nombre, descripcion, activa) VALUES(@Nombre,@Descripcion,@Activa); SELECT LAST_INSERT_ID();",
            c);
    }

    public async Task<bool> ActualizarCadena(Cadena c)
    {
        using var db = _conexion.Crear();
        return await db.ExecuteAsync(
            "UPDATE cadenas SET nombre=@Nombre, descripcion=@Descripcion, activa=@Activa WHERE id=@Id",
            c) > 0;
    }

    public async Task<IEnumerable<Categoria>> ListarCategorias(int cadenaId, bool incluirInactivas)
    {
        using var db = _conexion.Crear();
        return await db.QueryAsync<Categoria>(
            "SELECT id, cadena_id AS CadenaId, nombre, activa AS Activa FROM categorias WHERE cadena_id=@cadenaId AND (@incluir=1 OR activa=1)",
            new { cadenaId, incluir = incluirInactivas });
    }

    public async Task<int> GuardarCategoria(Categoria c)
    {
        using var db = _conexion.Crear();
        return await db.ExecuteScalarAsync<int>("INSERT INTO categorias(cadena_id,nombre,activa) VALUES(@CadenaId,@Nombre,@Activa); SELECT LAST_INSERT_ID();", c);
    }

    public async Task<bool> ActualizarCategoria(Categoria c)
    {
        using var db = _conexion.Crear();
        return await db.ExecuteAsync("UPDATE categorias SET nombre=@Nombre, activa=@Activa WHERE id=@Id", c) > 0;
    }

    public async Task<IEnumerable<Item>> ListarItems(int cadenaId, string? busqueda, int? categoriaId, bool incluirNoDisponibles)
    {
        using var db = _conexion.Crear();
        return await db.QueryAsync<Item>("SELECT id, cadena_id AS CadenaId, categoria_id AS CategoriaId, nombre, tipo, precio, imagen_url AS ImagenUrl, disponible AS Disponible FROM items WHERE cadena_id=@cadenaId AND (@incluir=1 OR disponible=1) AND (@categoriaId IS NULL OR categoria_id=@categoriaId) AND (@busqueda IS NULL OR nombre LIKE CONCAT('%',@busqueda,'%'))", new { cadenaId, busqueda, categoriaId, incluir = incluirNoDisponibles });
    }

    public async Task<Item?> ObtenerItem(int id)
    {
        using var db = _conexion.Crear();
        return await db.QueryFirstOrDefaultAsync<Item>("SELECT id, cadena_id AS CadenaId, categoria_id AS CategoriaId, nombre, tipo, precio, imagen_url AS ImagenUrl, disponible AS Disponible FROM items WHERE id=@id", new { id });
    }

    public async Task<int> GuardarItem(Item i)
    {
        using var db = _conexion.Crear();
        return await db.ExecuteScalarAsync<int>("INSERT INTO items(cadena_id,categoria_id,nombre,tipo,precio,imagen_url,disponible) VALUES(@CadenaId,@CategoriaId,@Nombre,@Tipo,@Precio,@ImagenUrl,@Disponible); SELECT LAST_INSERT_ID();", i);
    }

    public async Task<bool> ActualizarItem(Item i)
    {
        using var db = _conexion.Crear();
        return await db.ExecuteAsync("UPDATE items SET categoria_id=@CategoriaId,nombre=@Nombre,tipo=@Tipo,precio=@Precio,imagen_url=@ImagenUrl,disponible=@Disponible WHERE id=@Id", i) > 0;
    }

    public async Task<bool> ExisteCliente(int clienteId)
    {
        using var conexion = (MySqlConnection)_conexion.Crear();
        await conexion.OpenAsync();
        return await conexion.ExecuteScalarAsync<bool>("SELECT EXISTS(SELECT 1 FROM clientes WHERE id=@clienteId)",
        new { clienteId }
        );
    }

    public async Task<int> RegistrarPedido(Pedido p)
    {
        using var db = (MySqlConnection)_conexion.Crear();
        await db.OpenAsync();
        using var tx = await db.BeginTransactionAsync();
        try
        {
            var id = await db.ExecuteScalarAsync<int>("INSERT INTO pedidos(cliente_id,cadena_id,estado,total,fecha) VALUES(@ClienteId,@CadenaId,'CONFIRMADO',@Total,NOW()); SELECT LAST_INSERT_ID();", p, tx);
            foreach (var l in p.Lineas)
            {
                await db.ExecuteAsync(
                    "INSERT INTO pedido_lineas(pedido_id,item_id,nombre, cantidad,precio_unitario) VALUES(@id,@ItemId,@Nombre,@Cantidad,@PrecioUnitario)",
                    new { id, l.ItemId, l.Nombre, l.Cantidad, l.PrecioUnitario },
                    tx);
            }
            tx.Commit();
            return id;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public async Task<IEnumerable<Pedido>> ListarPedidos(int clienteId)
    {
        using var db = _conexion.Crear();
        var pedidos = await db.QueryAsync<Pedido>("SELECT id,cliente_id AS ClienteId,cadena_id AS CadenaId,estado,total,fecha FROM pedidos WHERE cliente_id=@clienteId ORDER BY id DESC", new { clienteId });
        return pedidos;
    }

    public async Task<Pedido?> ObtenerPedido(int id)
    {
        using var db = _conexion.Crear();
        var pedido = await db.QueryFirstOrDefaultAsync<Pedido>("SELECT id,cliente_id AS ClienteId,cadena_id AS CadenaId,estado,total,fecha FROM pedidos WHERE id=@id", new { id });
        if (pedido != null)
            pedido.Lineas = (await db.QueryAsync<LineaPedido>("SELECT item_id AS ItemId,nombre,cantidad,precio_unitario AS PrecioUnitario FROM pedido_lineas WHERE pedido_id=@id", new { id })).ToList();
        return pedido;
    }
}
