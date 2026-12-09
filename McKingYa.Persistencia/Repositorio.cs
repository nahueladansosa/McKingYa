using System.Data;
using System.Text.Json;
using Dapper;
using McKingYa.Servicios;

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
        return await db.QueryAsync<Cadena>("SELECT id, nombre, descripcion, activa AS Activa FROM cadenas WHERE (@incluir = 1 OR activa = 1)", new { incluir = incluirInactivas });
    }

    public async Task<Cadena?> ObtenerCadena(int id)
    {
        using var db = _conexion.Crear();
        return await db.QueryFirstOrDefaultAsync<Cadena>("SELECT id, nombre, descripcion, activa AS Activa FROM cadenas WHERE id=@id", new { id });
    }

    public async Task<int> GuardarCadena(Cadena cadena)
    {
        using var db = _conexion.Crear();
        var parametros = new DynamicParameters();
        parametros.Add("p_nombre", cadena.Nombre);
        parametros.Add("p_descripcion", cadena.Descripcion);
        parametros.Add("p_activa", cadena.Activa);
        parametros.Add("p_id", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await db.ExecuteAsync("sp_guardar_cadena", parametros, commandType: CommandType.StoredProcedure);
        return parametros.Get<int>("p_id");
    }

    public async Task<bool> ActualizarCadena(Cadena cadena)
    {
        using var db = _conexion.Crear();
        var existe = await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM cadenas WHERE id=@id", new { id = cadena.Id });
        if (existe == 0) return false;
        await db.ExecuteAsync("sp_actualizar_cadena", new { p_id = cadena.Id, p_nombre = cadena.Nombre, p_descripcion = cadena.Descripcion, p_activa = cadena.Activa }, commandType: CommandType.StoredProcedure);
        return true;
    }

    public async Task<IEnumerable<Categoria>> ListarCategorias(int cadenaId, bool incluirInactivas)
    {
        using var db = _conexion.Crear();
        return await db.QueryAsync<Categoria>("SELECT id, cadena_id AS CadenaId, nombre, activa AS Activa FROM categorias WHERE cadena_id=@cadenaId AND (@incluir=1 OR activa=1)", new { cadenaId, incluir = incluirInactivas });
    }

    public async Task<Categoria?> ObtenerCategoria(int id)
    {
        using var db = _conexion.Crear();
        return await db.QueryFirstOrDefaultAsync<Categoria>("SELECT id, cadena_id AS CadenaId, nombre, activa AS Activa FROM categorias WHERE id=@id", new { id });
    }

    public async Task<int> GuardarCategoria(Categoria categoria)
    {
        using var db = _conexion.Crear();
        var parametros = new DynamicParameters();
        parametros.Add("p_cadena_id", categoria.CadenaId);
        parametros.Add("p_nombre", categoria.Nombre);
        parametros.Add("p_activa", categoria.Activa);
        parametros.Add("p_id", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await db.ExecuteAsync("sp_guardar_categoria", parametros, commandType: CommandType.StoredProcedure);
        return parametros.Get<int>("p_id");
    }

    public async Task<bool> ActualizarCategoria(Categoria categoria)
    {
        using var db = _conexion.Crear();
        var existe = await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM categorias WHERE id=@id", new { id = categoria.Id });
        if (existe == 0) return false;
        await db.ExecuteAsync("sp_actualizar_categoria", new { p_id = categoria.Id, p_nombre = categoria.Nombre, p_activa = categoria.Activa }, commandType: CommandType.StoredProcedure);
        return true;
    }

    public async Task<IEnumerable<Item>> ListarItems(int cadenaId, string? busqueda, int? categoriaId, bool incluirNoDisponibles)
    {
        using var db = _conexion.Crear();
        var items = (await db.QueryAsync<Item>("SELECT id, cadena_id AS CadenaId, categoria_id AS CategoriaId, nombre, tipo, precio, imagen_url AS ImagenUrl, disponible AS Disponible FROM items WHERE cadena_id=@cadenaId AND (@incluir=1 OR disponible=1) AND (@categoriaId IS NULL OR categoria_id=@categoriaId) AND (@busqueda IS NULL OR nombre LIKE CONCAT('%',@busqueda,'%'))", new { cadenaId, busqueda, categoriaId, incluir = incluirNoDisponibles })).ToList();
        foreach (var item in items)
            item.Componentes = (await db.QueryAsync<ComponenteCombo>("SELECT producto_id AS ProductoId, cantidad FROM combo_componentes WHERE combo_id=@id", new { id = item.Id })).ToList();
        return items;
    }

    public async Task<Item?> ObtenerItem(int id)
    {
        using var db = _conexion.Crear();
        var item = await db.QueryFirstOrDefaultAsync<Item>("SELECT id, cadena_id AS CadenaId, categoria_id AS CategoriaId, nombre, tipo, precio, imagen_url AS ImagenUrl, disponible AS Disponible FROM items WHERE id=@id", new { id });
        if (item != null)
            item.Componentes = (await db.QueryAsync<ComponenteCombo>("SELECT producto_id AS ProductoId, cantidad FROM combo_componentes WHERE combo_id=@id", new { id })).ToList();
        return item;
    }

    public async Task<int> GuardarItem(Item item)
    {
        using var db = _conexion.Crear();
        db.Open();
        using var tx = db.BeginTransaction();
        try
        {
            var parametros = new DynamicParameters();
            parametros.Add("p_cadena_id", item.CadenaId);
            parametros.Add("p_categoria_id", item.CategoriaId);
            parametros.Add("p_nombre", item.Nombre);
            parametros.Add("p_tipo", item.Tipo);
            parametros.Add("p_precio", item.Precio);
            parametros.Add("p_imagen_url", item.ImagenUrl);
            parametros.Add("p_disponible", item.Disponible);
            parametros.Add("p_id", dbType: DbType.Int32, direction: ParameterDirection.Output);
            await db.ExecuteAsync("sp_guardar_item", parametros, tx, commandType: CommandType.StoredProcedure);
            var id = parametros.Get<int>("p_id");
            await GuardarComponentes(db, tx, id, item.Componentes);
            tx.Commit();
            return id;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public async Task<bool> ActualizarItem(Item item)
    {
        using var db = _conexion.Crear();
        db.Open();
        using var tx = db.BeginTransaction();
        try
        {
            var existe = await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM items WHERE id=@id", new { id = item.Id }, tx);
            if (existe == 0)
            {
                tx.Rollback();
                return false;
            }
            await db.ExecuteAsync("sp_actualizar_item", new { p_id = item.Id, p_categoria_id = item.CategoriaId, p_nombre = item.Nombre, p_tipo = item.Tipo, p_precio = item.Precio, p_imagen_url = item.ImagenUrl, p_disponible = item.Disponible }, tx, commandType: CommandType.StoredProcedure);
            await db.ExecuteAsync("DELETE FROM combo_componentes WHERE combo_id=@id", new { id = item.Id }, tx);
            await GuardarComponentes(db, tx, item.Id, item.Componentes);
            tx.Commit();
            return true;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    private static async Task GuardarComponentes(IDbConnection db, IDbTransaction tx, int comboId, List<ComponenteCombo> componentes)
    {
        foreach (var componente in componentes)
            await db.ExecuteAsync("INSERT INTO combo_componentes(combo_id,producto_id,cantidad) VALUES(@comboId,@ProductoId,@Cantidad)", new { comboId, componente.ProductoId, componente.Cantidad }, tx);
    }

    public async Task<bool> ExisteCliente(int clienteId)
    {
        using var db = _conexion.Crear();
        return await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM clientes WHERE id=@clienteId", new { clienteId }) > 0;
    }

    public async Task<int> RegistrarPedido(Pedido pedido)
    {
        using var db = _conexion.Crear();
        var lineas = pedido.Lineas.Select(x => new { itemId = x.ItemId, nombre = x.Nombre, cantidad = x.Cantidad, precioUnitario = x.PrecioUnitario });
        var parametros = new DynamicParameters();
        parametros.Add("p_cliente_id", pedido.ClienteId);
        parametros.Add("p_cadena_id", pedido.CadenaId);
        parametros.Add("p_total", pedido.Total);
        parametros.Add("p_lineas", JsonSerializer.Serialize(lineas));
        parametros.Add("p_pedido_id", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await db.ExecuteAsync("sp_registrar_pedido", parametros, commandType: CommandType.StoredProcedure);
        return parametros.Get<int>("p_pedido_id");
    }

    public async Task<IEnumerable<Pedido>> ListarPedidos(int clienteId)
    {
        using var db = _conexion.Crear();
        return await db.QueryAsync<Pedido>("SELECT id,cliente_id AS ClienteId,cadena_id AS CadenaId,estado,total,fecha FROM pedidos WHERE cliente_id=@clienteId ORDER BY id DESC", new { clienteId });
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
