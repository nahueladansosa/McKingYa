namespace McKingYa.Servicios;

public class ServicioCatalogo
{
    private readonly IRepositorio _repositorio;

    public ServicioCatalogo(IRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<int> GuardarCadena(Cadena cadena)
    {
        if (string.IsNullOrWhiteSpace(cadena.Nombre))
            throw new ArgumentException("El nombre de la cadena es obligatorio.");
        return await _repositorio.GuardarCadena(cadena);
    }

    public async Task<bool> ActualizarCadena(Cadena cadena)
    {
        if (cadena.Id <= 0 || string.IsNullOrWhiteSpace(cadena.Nombre))
            throw new ArgumentException("El ID y el nombre de la cadena son obligatorios.");
        return await _repositorio.ActualizarCadena(cadena);
    }

    public async Task<int> GuardarCategoria(Categoria categoria)
    {
        if (categoria.CadenaId <= 0 || string.IsNullOrWhiteSpace(categoria.Nombre))
            throw new ArgumentException("La cadena y el nombre de la categoría son obligatorios.");
        var cadena = await _repositorio.ObtenerCadena(categoria.CadenaId);
        if (cadena == null) throw new KeyNotFoundException("La cadena no existe.");
        return await _repositorio.GuardarCategoria(categoria);
    }

    public async Task<bool> ActualizarCategoria(Categoria categoria)
    {
        if (categoria.Id <= 0 || string.IsNullOrWhiteSpace(categoria.Nombre))
            throw new ArgumentException("El ID y el nombre de la categoría son obligatorios.");
        if (await _repositorio.ObtenerCategoria(categoria.Id) == null)
            return false;
        return await _repositorio.ActualizarCategoria(categoria);
    }

    public async Task<int> GuardarItem(Item item)
    {
        ValidarItem(item);
        var categoria = await _repositorio.ObtenerCategoria(item.CategoriaId);
        if (categoria == null) throw new KeyNotFoundException("La categoría no existe.");
        if (categoria.CadenaId != item.CadenaId)
            throw new ArgumentException("La categoría debe pertenecer a la misma cadena.");
        await ValidarComponentes(item);
        return await _repositorio.GuardarItem(item);
    }

    public async Task<bool> ActualizarItem(Item item)
    {
        var existente = await _repositorio.ObtenerItem(item.Id);
        if (existente == null) return false;
        item.CadenaId = existente.CadenaId;
        ValidarItem(item);
        var categoria = await _repositorio.ObtenerCategoria(item.CategoriaId);
        if (categoria == null) throw new KeyNotFoundException("La categoría no existe.");
        if (categoria.CadenaId != existente.CadenaId)
            throw new ArgumentException("La categoría debe pertenecer a la misma cadena.");
        item.CadenaId = existente.CadenaId;
        await ValidarComponentes(item);
        return await _repositorio.ActualizarItem(item);
    }

    private static void ValidarItem(Item item)
    {
        if (item.CadenaId <= 0 || item.CategoriaId <= 0 || string.IsNullOrWhiteSpace(item.Nombre))
            throw new ArgumentException("La cadena, categoría y nombre son obligatorios.");
        if (item.Precio < 0) throw new ArgumentException("El precio no puede ser negativo.");
        if (item.Tipo != "PRODUCTO" && item.Tipo != "COMBO")
            throw new ArgumentException("El tipo debe ser PRODUCTO o COMBO.");
        if (item.Tipo == "PRODUCTO" && item.Componentes.Count > 0)
            throw new ArgumentException("Un producto no puede tener componentes de combo.");
        if (item.Tipo == "COMBO" && item.Componentes.Count == 0)
            throw new ArgumentException("Un combo debe tener al menos un componente.");
    }

    private async Task ValidarComponentes(Item item)
    {
        foreach (var componente in item.Componentes)
        {
            if (componente.Cantidad <= 0) throw new ArgumentException("La cantidad de cada componente debe ser positiva.");
            var producto = await _repositorio.ObtenerItem(componente.ProductoId);
            if (producto == null || producto.Tipo != "PRODUCTO" || producto.CadenaId != item.CadenaId)
                throw new ArgumentException("Cada componente debe ser un producto existente de la misma cadena.");
        }
    }
}
