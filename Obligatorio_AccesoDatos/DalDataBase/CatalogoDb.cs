using Microsoft.Data.SqlClient;
using Obligatorio_Entidades;

namespace Obligatorio_AccesoDatos;

// Base para los catálogos que solo tienen id y nombre (tipo_evento, modalidad, tipo_incidencia).
// Cada clase hija indica su tabla, su columna id y cuándo un registro está en uso.
public abstract class CatalogoDb<T> : ICatalogoRepositorio<T> where T : ItemCatalogo, new()
{
    protected abstract string Tabla { get; }
    protected abstract string ColumnaId { get; }
    protected abstract string ConsultaEnUso { get; }

    public int Alta(T item)
    {
        string query = $"INSERT INTO {Tabla} (nombre) VALUES (@Nombre); SELECT CAST(SCOPE_IDENTITY() AS INT);";
        item.Id = DatosHelper.EjecutarEscalar(query, new SqlParameter("@Nombre", item.Nombre));
        return item.Id;
    }

    public void Modificar(T item)
    {
        DatosHelper.EjecutarComando($"UPDATE {Tabla} SET nombre = @Nombre WHERE {ColumnaId} = @Id",
            new SqlParameter("@Nombre", item.Nombre),
            new SqlParameter("@Id", item.Id));
    }

    public T ObtenerPorId(int id)
    {
        return Consultar($"SELECT {ColumnaId}, nombre FROM {Tabla} WHERE {ColumnaId} = @Id", id).FirstOrDefault();
    }

    public List<T> ObtenerTodos()
    {
        return Consultar($"SELECT {ColumnaId}, nombre FROM {Tabla} ORDER BY nombre", null);
    }

    public bool ExisteNombre(string nombre, int? excluirId)
    {
        return DatosHelper.EjecutarEscalar($"SELECT COUNT(*) FROM {Tabla} WHERE nombre = @Nombre AND {ColumnaId} <> @Id",
            new SqlParameter("@Nombre", nombre),
            new SqlParameter("@Id", excluirId ?? 0)) > 0;
    }

    public bool EstaEnUso(int id)
    {
        return DatosHelper.EjecutarEscalar(ConsultaEnUso, new SqlParameter("@Id", id)) > 0;
    }

    public void Baja(int id)
    {
        DatosHelper.EjecutarComando($"DELETE FROM {Tabla} WHERE {ColumnaId} = @Id", new SqlParameter("@Id", id));
    }

    private List<T> Consultar(string query, int? id)
    {
        List<T> lista = new List<T>();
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
                lista.Add(new T { Id = reader.GetInt32(0), Nombre = reader.GetString(1) });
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

public class TipoEventoDb : CatalogoDb<TipoEvento>
{
    protected override string Tabla => "tipo_evento";
    protected override string ColumnaId => "id_tipo_evento";
    protected override string ConsultaEnUso =>
        "SELECT (SELECT COUNT(*) FROM solicitud WHERE id_tipo_evento = @Id) + " +
        "(SELECT COUNT(*) FROM tarifa WHERE id_tipo_evento = @Id)";
}

public class ModalidadDb : CatalogoDb<Modalidad>
{
    protected override string Tabla => "modalidad";
    protected override string ColumnaId => "id_modalidad";
    protected override string ConsultaEnUso =>
        "SELECT (SELECT COUNT(*) FROM entrega WHERE id_modalidad = @Id) + " +
        "(SELECT COUNT(*) FROM devolucion WHERE id_modalidad = @Id)";
}

public class TipoIncidenciaDb : CatalogoDb<TipoIncidencia>
{
    protected override string Tabla => "tipo_incidencia";
    protected override string ColumnaId => "id_tipo_incidencia";
    protected override string ConsultaEnUso => "SELECT COUNT(*) FROM incidencia WHERE id_tipo_incidencia = @Id";
}
