using MySqlConnector;
using System.Data;

namespace McKingYa.Persistencia;

public class Conexion
{
    private readonly string _cadenaConexion;

    public Conexion(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    public IDbConnection Crear()
    {
        return new MySqlConnection(_cadenaConexion);
    }
}
