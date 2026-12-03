using Microsoft.Data.SqlClient;
using Obligatorio_Entidades;

namespace Obligatorio_AccesoDatos;

public class MantenimientoDb : IMantenimientoRepositorio
{
    private const string SELECT_MANTENIMIENTO =
        "SELECT m.id_mantenimiento, m.fecha, m.fecha_fin, m.motivo, m.trabajo_realizado, m.resultado, m.costo, " +
        "m.tipo, m.id_incidencia, e.id_equipo, e.codigo_serie, t.id_tipo_equipo, t.nombre " +
        "FROM mantenimiento m " +
        "JOIN equipo e ON e.id_equipo = m.id_equipo " +
        "JOIN tipo_equipo t ON t.id_tipo_equipo = e.id_tipo_equipo ";

    // Registra el mantenimiento y pasa la unidad a En mantenimiento, todo junto
    public int Alta(Mantenimiento mantenimiento)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        SqlTransaction transaccion = null;
        try
        {
            connection.Open();
            transaccion = connection.BeginTransaction();
            mantenimiento.Id = Insertar(mantenimiento, connection, transaccion);

            SqlCommand estado = new SqlCommand("UPDATE equipo SET id_estado = @Estado WHERE id_equipo = @EquipoId", connection, transaccion);
            estado.Parameters.AddWithValue("@Estado", (int)EstadoUnidad.EnMantenimiento);
            estado.Parameters.AddWithValue("@EquipoId", mantenimiento.Unidad.Id);
            estado.ExecuteNonQuery();

            transaccion.Commit();
            return mantenimiento.Id;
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

    // También la usa DevolucionDb cuando una incidencia genera un mantenimiento
    internal static int Insertar(Mantenimiento mantenimiento, SqlConnection connection, SqlTransaction transaccion)
    {
        string query = "INSERT INTO mantenimiento (fecha, motivo, tipo, id_equipo, id_incidencia) " +
                       "VALUES (@Fecha, @Motivo, @Tipo, @EquipoId, @IncidenciaId); " +
                       "SELECT CAST(SCOPE_IDENTITY() AS INT);";
        SqlCommand command = new SqlCommand(query, connection, transaccion);
        command.Parameters.AddWithValue("@Fecha", mantenimiento.FechaInicio.Date);
        command.Parameters.AddWithValue("@Motivo", mantenimiento.Motivo);
        command.Parameters.AddWithValue("@Tipo", DatosHelper.TipoMantenimientoATexto(mantenimiento.Tipo));
        command.Parameters.AddWithValue("@EquipoId", mantenimiento.Unidad.Id);
        command.Parameters.AddWithValue("@IncidenciaId", DatosHelper.ValorONulo(mantenimiento.IncidenciaId));
        return (int)command.ExecuteScalar();
    }

    public void Modificar(Mantenimiento mantenimiento)
    {
        DatosHelper.EjecutarComando(
            "UPDATE mantenimiento SET fecha = @Fecha, motivo = @Motivo, tipo = @Tipo WHERE id_mantenimiento = @Id",
            new SqlParameter("@Fecha", mantenimiento.FechaInicio.Date),
            new SqlParameter("@Motivo", mantenimiento.Motivo),
            new SqlParameter("@Tipo", DatosHelper.TipoMantenimientoATexto(mantenimiento.Tipo)),
            new SqlParameter("@Id", mantenimiento.Id));
    }

    // Cierra el mantenimiento y deja la unidad en el estado final, todo junto
    public void Finalizar(Mantenimiento mantenimiento, EstadoUnidad estadoFinal)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        SqlTransaction transaccion = null;
        try
        {
            connection.Open();
            transaccion = connection.BeginTransaction();
            string query = "UPDATE mantenimiento SET fecha_fin = @FechaFin, trabajo_realizado = @Trabajo, " +
                           "resultado = @Resultado, costo = @Costo WHERE id_mantenimiento = @Id";
            SqlCommand command = new SqlCommand(query, connection, transaccion);
            command.Parameters.AddWithValue("@FechaFin", mantenimiento.FechaFin.Value.Date);
            command.Parameters.AddWithValue("@Trabajo", DatosHelper.ValorONulo(mantenimiento.TrabajoRealizado));
            command.Parameters.AddWithValue("@Resultado", DatosHelper.ValorONulo(mantenimiento.Resultado));
            command.Parameters.AddWithValue("@Costo", DatosHelper.ValorONulo(mantenimiento.Costo));
            command.Parameters.AddWithValue("@Id", mantenimiento.Id);
            command.ExecuteNonQuery();

            SqlCommand estado = new SqlCommand("UPDATE equipo SET id_estado = @Estado WHERE id_equipo = @EquipoId", connection, transaccion);
            estado.Parameters.AddWithValue("@Estado", (int)estadoFinal);
            estado.Parameters.AddWithValue("@EquipoId", mantenimiento.Unidad.Id);
            estado.ExecuteNonQuery();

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

    public Mantenimiento ObtenerPorId(int id)
    {
        return Consultar(SELECT_MANTENIMIENTO + "WHERE m.id_mantenimiento = @Id", new SqlParameter("@Id", id)).FirstOrDefault();
    }

    public List<Mantenimiento> ObtenerTodos()
    {
        return Buscar(null, false);
    }

    public List<Mantenimiento> Buscar(int? unidadId, bool soloAbiertos)
    {
        string query = SELECT_MANTENIMIENTO +
                       "WHERE (@EquipoId IS NULL OR m.id_equipo = @EquipoId) " +
                       "AND (@SoloAbiertos = 0 OR m.fecha_fin IS NULL) " +
                       "ORDER BY m.fecha DESC, m.id_mantenimiento DESC";
        return Consultar(query,
            new SqlParameter("@EquipoId", DatosHelper.ValorONulo(unidadId)),
            new SqlParameter("@SoloAbiertos", soloAbiertos ? 1 : 0));
    }

    public Mantenimiento ObtenerAbiertoPorUnidad(int unidadId)
    {
        return Consultar(SELECT_MANTENIMIENTO + "WHERE m.id_equipo = @EquipoId AND m.fecha_fin IS NULL",
            new SqlParameter("@EquipoId", unidadId)).FirstOrDefault();
    }

    private List<Mantenimiento> Consultar(string query, params SqlParameter[] parametros)
    {
        List<Mantenimiento> lista = new List<Mantenimiento>();
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddRange(parametros);
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Mantenimiento
                {
                    Id = reader.GetInt32(0),
                    FechaInicio = reader.GetDateTime(1),
                    FechaFin = DatosHelper.LeerFecha(reader, 2),
                    Motivo = reader.GetString(3),
                    TrabajoRealizado = DatosHelper.LeerTexto(reader, 4),
                    Resultado = DatosHelper.LeerTexto(reader, 5),
                    Costo = DatosHelper.LeerDecimal(reader, 6),
                    Tipo = DatosHelper.TextoATipoMantenimiento(reader.GetString(7)),
                    IncidenciaId = DatosHelper.LeerEntero(reader, 8),
                    Unidad = new Unidad
                    {
                        Id = reader.GetInt32(9),
                        CodigoSerie = reader.GetString(10),
                        Tipo = new TipoEquipamiento { Id = reader.GetInt32(11), Nombre = reader.GetString(12) }
                    }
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
