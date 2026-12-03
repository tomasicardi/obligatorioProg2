using Microsoft.Data.SqlClient;
using Obligatorio_Entidades;

namespace Obligatorio_AccesoDatos;

public class CaracteristicaDb : ICatalogoRepositorio<Caracteristica>
{
    public int Alta(Caracteristica caracteristica)
    {
        string query = "INSERT INTO caracteristica (nombre, unidad) VALUES (@Nombre, @Unidad); " +
                       "SELECT CAST(SCOPE_IDENTITY() AS INT);";
        caracteristica.Id = DatosHelper.EjecutarEscalar(query,
            new SqlParameter("@Nombre", caracteristica.Nombre),
            new SqlParameter("@Unidad", DatosHelper.ValorONulo(caracteristica.Unidad)));
        return caracteristica.Id;
    }

    public void Modificar(Caracteristica caracteristica)
    {
        DatosHelper.EjecutarComando(
            "UPDATE caracteristica SET nombre = @Nombre, unidad = @Unidad WHERE id_caracteristica = @Id",
            new SqlParameter("@Nombre", caracteristica.Nombre),
            new SqlParameter("@Unidad", DatosHelper.ValorONulo(caracteristica.Unidad)),
            new SqlParameter("@Id", caracteristica.Id));
    }

    public Caracteristica ObtenerPorId(int id)
    {
        return Consultar("SELECT id_caracteristica, nombre, unidad FROM caracteristica WHERE id_caracteristica = @Id", id)
            .FirstOrDefault();
    }

    public List<Caracteristica> ObtenerTodos()
    {
        return Consultar("SELECT id_caracteristica, nombre, unidad FROM caracteristica ORDER BY nombre", null);
    }

    public bool ExisteNombre(string nombre, int? excluirId)
    {
        return DatosHelper.EjecutarEscalar(
            "SELECT COUNT(*) FROM caracteristica WHERE nombre = @Nombre AND id_caracteristica <> @Id",
            new SqlParameter("@Nombre", nombre),
            new SqlParameter("@Id", excluirId ?? 0)) > 0;
    }

    // Está en uso si algún tipo la tiene asignada o algún equipo tiene un valor para ella
    public bool EstaEnUso(int id)
    {
        string query = "SELECT (SELECT COUNT(*) FROM tipo_equipo_caracteristica WHERE id_caracteristica = @Id) + " +
                       "(SELECT COUNT(*) FROM equipo_caracteristica WHERE id_caracteristica = @Id)";
        return DatosHelper.EjecutarEscalar(query, new SqlParameter("@Id", id)) > 0;
    }

    public void Baja(int id)
    {
        DatosHelper.EjecutarComando("DELETE FROM caracteristica WHERE id_caracteristica = @Id", new SqlParameter("@Id", id));
    }

    private List<Caracteristica> Consultar(string query, int? id)
    {
        List<Caracteristica> lista = new List<Caracteristica>();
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
                lista.Add(new Caracteristica
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Unidad = DatosHelper.LeerTexto(reader, 2)
                });
            }
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
        return lista;
    }
}
