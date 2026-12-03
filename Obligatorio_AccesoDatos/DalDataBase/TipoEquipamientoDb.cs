using Microsoft.Data.SqlClient;
using Obligatorio_Entidades;

namespace Obligatorio_AccesoDatos;

public class TipoEquipamientoDb : ITipoEquipamientoRepositorio
{
    private const string SELECT_TIPO =
        "SELECT id_tipo_equipo, nombre, descripcion, individualizable, activo FROM tipo_equipo ";

    public int Alta(TipoEquipamiento tipo)
    {
        string query = "INSERT INTO tipo_equipo (nombre, descripcion, individualizable, activo) " +
                       "VALUES (@Nombre, @Descripcion, @Individualizable, 1); " +
                       "SELECT CAST(SCOPE_IDENTITY() AS INT);";
        tipo.Id = DatosHelper.EjecutarEscalar(query,
            new SqlParameter("@Nombre", tipo.Nombre),
            new SqlParameter("@Descripcion", DatosHelper.ValorONulo(tipo.Descripcion)),
            new SqlParameter("@Individualizable", tipo.Individualizable ? 1 : 0));
        return tipo.Id;
    }

    public void Modificar(TipoEquipamiento tipo)
    {
        DatosHelper.EjecutarComando(
            "UPDATE tipo_equipo SET nombre = @Nombre, descripcion = @Descripcion, individualizable = @Individualizable " +
            "WHERE id_tipo_equipo = @Id",
            new SqlParameter("@Nombre", tipo.Nombre),
            new SqlParameter("@Descripcion", DatosHelper.ValorONulo(tipo.Descripcion)),
            new SqlParameter("@Individualizable", tipo.Individualizable ? 1 : 0),
            new SqlParameter("@Id", tipo.Id));
    }

    public TipoEquipamiento ObtenerPorId(int id)
    {
        return Consultar(SELECT_TIPO + "WHERE id_tipo_equipo = @Id", id).FirstOrDefault();
    }

    // Solo los activos
    public List<TipoEquipamiento> ObtenerTodos()
    {
        return Consultar(SELECT_TIPO + "WHERE activo = 1 ORDER BY nombre", null);
    }

    public bool ExisteNombre(string nombre, int? excluirId)
    {
        return DatosHelper.EjecutarEscalar(
            "SELECT COUNT(*) FROM tipo_equipo WHERE nombre = @Nombre AND id_tipo_equipo <> @Id",
            new SqlParameter("@Nombre", nombre),
            new SqlParameter("@Id", excluirId ?? 0)) > 0;
    }

    public List<Caracteristica> ObtenerCaracteristicas(int tipoId)
    {
        List<Caracteristica> lista = new List<Caracteristica>();
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            string query = "SELECT c.id_caracteristica, c.nombre, c.unidad FROM caracteristica c " +
                           "JOIN tipo_equipo_caracteristica tc ON tc.id_caracteristica = c.id_caracteristica " +
                           "WHERE tc.id_tipo_equipo = @TipoId ORDER BY c.nombre";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TipoId", tipoId);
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

    // Borra las características anteriores del tipo y guarda las nuevas, todo junto
    public void GuardarCaracteristicas(int tipoId, List<int> caracteristicaIds)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        SqlTransaction transaccion = null;
        try
        {
            connection.Open();
            transaccion = connection.BeginTransaction();
            SqlCommand borrar = new SqlCommand(
                "DELETE FROM tipo_equipo_caracteristica WHERE id_tipo_equipo = @TipoId", connection, transaccion);
            borrar.Parameters.AddWithValue("@TipoId", tipoId);
            borrar.ExecuteNonQuery();

            foreach (int caracteristicaId in caracteristicaIds)
            {
                SqlCommand insertar = new SqlCommand(
                    "INSERT INTO tipo_equipo_caracteristica (id_tipo_equipo, id_caracteristica) VALUES (@TipoId, @CarId)",
                    connection, transaccion);
                insertar.Parameters.AddWithValue("@TipoId", tipoId);
                insertar.Parameters.AddWithValue("@CarId", caracteristicaId);
                insertar.ExecuteNonQuery();
            }
            transaccion.Commit();
        }
        catch
        {
            transaccion?.Rollback();
            throw;
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
    }

    // Está en uso si tiene equipos, stock o aparece en alguna solicitud
    public bool EstaEnUso(int tipoId)
    {
        string query = "SELECT (SELECT COUNT(*) FROM equipo WHERE id_tipo_equipo = @Id) + " +
                       "(SELECT COUNT(*) FROM stock_deposito WHERE id_tipo_equipo = @Id AND cantidad > 0) + " +
                       "(SELECT COUNT(*) FROM solicitud_tipo_equipo WHERE id_tipo_equipo = @Id)";
        return DatosHelper.EjecutarEscalar(query, new SqlParameter("@Id", tipoId)) > 0;
    }

    public void Desactivar(int id)
    {
        DatosHelper.EjecutarComando("UPDATE tipo_equipo SET activo = 0 WHERE id_tipo_equipo = @Id", new SqlParameter("@Id", id));
    }

    private List<TipoEquipamiento> Consultar(string query, int? id)
    {
        List<TipoEquipamiento> tipos = new List<TipoEquipamiento>();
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
                tipos.Add(new TipoEquipamiento
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Descripcion = DatosHelper.LeerTexto(reader, 2),
                    Individualizable = DatosHelper.LeerBool(reader, 3),
                    Activo = DatosHelper.LeerBool(reader, 4)
                });
            }
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
        return tipos;
    }
}
