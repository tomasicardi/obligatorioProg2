using Microsoft.Data.SqlClient;
using Obligatorio_Entidades;

namespace Obligatorio_AccesoDatos;

public class DepositoDb : IDepositoRepositorio
{
    public int Alta(Deposito deposito)
    {
        string query = "INSERT INTO deposito (nombre, direccion, activo) VALUES (@Nombre, @Direccion, 1); " +
                       "SELECT CAST(SCOPE_IDENTITY() AS INT);";
        deposito.Id = DatosHelper.EjecutarEscalar(query,
            new SqlParameter("@Nombre", deposito.Nombre),
            new SqlParameter("@Direccion", deposito.Direccion));
        return deposito.Id;
    }

    public void Modificar(Deposito deposito)
    {
        DatosHelper.EjecutarComando(
            "UPDATE deposito SET nombre = @Nombre, direccion = @Direccion WHERE id_deposito = @Id",
            new SqlParameter("@Nombre", deposito.Nombre),
            new SqlParameter("@Direccion", deposito.Direccion),
            new SqlParameter("@Id", deposito.Id));
    }

    public Deposito ObtenerPorId(int id)
    {
        List<Deposito> lista = Consultar("SELECT id_deposito, nombre, direccion, activo FROM deposito WHERE id_deposito = @Id", id);
        return lista.FirstOrDefault();
    }

    // Solo los activos (los dados de baja no se muestran)
    public List<Deposito> ObtenerTodos()
    {
        return Consultar("SELECT id_deposito, nombre, direccion, activo FROM deposito WHERE activo = 1 ORDER BY nombre", null);
    }

    public bool ExisteNombre(string nombre, int? excluirId)
    {
        return DatosHelper.EjecutarEscalar(
            "SELECT COUNT(*) FROM deposito WHERE nombre = @Nombre AND id_deposito <> @Id",
            new SqlParameter("@Nombre", nombre),
            new SqlParameter("@Id", excluirId ?? 0)) > 0;
    }

    public bool TieneUnidadesOStock(int id)
    {
        string query = "SELECT (SELECT COUNT(*) FROM equipo WHERE id_deposito = @Id) + " +
                       "(SELECT COUNT(*) FROM stock_deposito WHERE id_deposito = @Id AND cantidad > 0)";
        return DatosHelper.EjecutarEscalar(query, new SqlParameter("@Id", id)) > 0;
    }

    public void Desactivar(int id)
    {
        DatosHelper.EjecutarComando("UPDATE deposito SET activo = 0 WHERE id_deposito = @Id", new SqlParameter("@Id", id));
    }

    private List<Deposito> Consultar(string query, int? id)
    {
        List<Deposito> depositos = new List<Deposito>();
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            SqlCommand command = new SqlCommand(query, connection);
            if (id.HasValue)
                command.Parameters.AddWithValue("@Id", id.Value);
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                depositos.Add(new Deposito
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Direccion = reader.GetString(2),
                    Activo = DatosHelper.LeerBool(reader, 3)
                });
            }
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
        return depositos;
    }
}
