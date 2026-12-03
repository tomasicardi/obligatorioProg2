using Microsoft.Data.SqlClient;
using Obligatorio_Entidades;

namespace Obligatorio_AccesoDatos;

public class SolicitudDb : ISolicitudRepositorio
{
    // Guarda la solicitud con el equipamiento pedido, todo junto
    public int Alta(Solicitud solicitud)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        SqlTransaction transaccion = null;
        try
        {
            connection.Open();
            transaccion = connection.BeginTransaction();
            string query = "INSERT INTO solicitud (fecha_solicitud, fecha_evento, ubicacion, hora_inicio, hora_fin, " +
                           "cant_asistentes, id_cliente, id_tipo_evento, id_estado_solicitud) " +
                           "VALUES (@FechaSolicitud, @FechaEvento, @Ubicacion, @HoraInicio, @HoraFin, " +
                           "@Asistentes, @ClienteId, @EventoId, @Estado); " +
                           "SELECT CAST(SCOPE_IDENTITY() AS INT);";
            SqlCommand command = new SqlCommand(query, connection, transaccion);
            CargarParametros(command, solicitud);
            command.Parameters.AddWithValue("@FechaSolicitud", solicitud.FechaSolicitud.Date);
            solicitud.Id = (int)command.ExecuteScalar();

            GuardarItems(solicitud, connection, transaccion);
            transaccion.Commit();
            return solicitud.Id;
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

    public void Modificar(Solicitud solicitud)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        SqlTransaction transaccion = null;
        try
        {
            connection.Open();
            transaccion = connection.BeginTransaction();
            string query = "UPDATE solicitud SET fecha_evento = @FechaEvento, ubicacion = @Ubicacion, " +
                           "hora_inicio = @HoraInicio, hora_fin = @HoraFin, cant_asistentes = @Asistentes, " +
                           "id_cliente = @ClienteId, id_tipo_evento = @EventoId, id_estado_solicitud = @Estado " +
                           "WHERE id_solicitud = @Id";
            SqlCommand command = new SqlCommand(query, connection, transaccion);
            CargarParametros(command, solicitud);
            command.Parameters.AddWithValue("@Id", solicitud.Id);
            command.ExecuteNonQuery();

            GuardarItems(solicitud, connection, transaccion);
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

    public Solicitud ObtenerPorId(int id)
    {
        Solicitud solicitud = null;
        int clienteId = 0;
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            string query = "SELECT s.id_solicitud, s.fecha_solicitud, s.fecha_evento, s.ubicacion, s.hora_inicio, s.hora_fin, " +
                           "s.cant_asistentes, s.id_cliente, s.id_estado_solicitud, ev.id_tipo_evento, ev.nombre " +
                           "FROM solicitud s JOIN tipo_evento ev ON ev.id_tipo_evento = s.id_tipo_evento " +
                           "WHERE s.id_solicitud = @Id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            SqlDataReader reader = command.ExecuteReader();
            if (!reader.Read())
                return null;
            solicitud = new Solicitud
            {
                Id = reader.GetInt32(0),
                FechaSolicitud = reader.GetDateTime(1),
                FechaEvento = reader.GetDateTime(2),
                Ubicacion = reader.GetString(3),
                HoraInicio = reader.GetTimeSpan(4),
                HoraFin = reader.GetTimeSpan(5),
                AsistentesEstimados = DatosHelper.LeerEntero(reader, 6) ?? 0,
                Estado = (EstadoSolicitud)reader.GetInt32(8),
                TipoEvento = new TipoEvento { Id = reader.GetInt32(9), Nombre = reader.GetString(10) }
            };
            clienteId = reader.GetInt32(7);
            reader.Close();

            string queryItems = "SELECT t.id_tipo_equipo, t.nombre, t.individualizable, st.cantidad " +
                                "FROM solicitud_tipo_equipo st JOIN tipo_equipo t ON t.id_tipo_equipo = st.id_tipo_equipo " +
                                "WHERE st.id_solicitud = @Id ORDER BY t.nombre";
            SqlCommand comandoItems = new SqlCommand(queryItems, connection);
            comandoItems.Parameters.AddWithValue("@Id", id);
            SqlDataReader lectorItems = comandoItems.ExecuteReader();
            while (lectorItems.Read())
            {
                solicitud.Items.Add(new ItemSolicitud
                {
                    Tipo = new TipoEquipamiento
                    {
                        Id = lectorItems.GetInt32(0),
                        Nombre = lectorItems.GetString(1),
                        Individualizable = DatosHelper.LeerBool(lectorItems, 2)
                    },
                    Cantidad = lectorItems.GetInt32(3)
                });
            }
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }

        // El cliente completo (Particular, Empresa u Organizacion) se necesita para calcular la tarifa
        solicitud.Cliente = new ClienteDb().ObtenerPorId(clienteId);
        return solicitud;
    }

    public List<Solicitud> ObtenerTodos()
    {
        return Buscar(null, null);
    }

    public List<Solicitud> Buscar(int? clienteId, EstadoSolicitud? estado)
    {
        List<int> ids = new List<int>();
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            string query = "SELECT id_solicitud FROM solicitud " +
                           "WHERE (@ClienteId IS NULL OR id_cliente = @ClienteId) " +
                           "AND (@Estado IS NULL OR id_estado_solicitud = @Estado) " +
                           "ORDER BY fecha_evento DESC, id_solicitud DESC";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ClienteId", DatosHelper.ValorONulo(clienteId));
            command.Parameters.AddWithValue("@Estado", estado.HasValue ? (object)(int)estado.Value : DBNull.Value);
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                ids.Add(reader.GetInt32(0));
            }
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }

        List<Solicitud> solicitudes = new List<Solicitud>();
        foreach (int id in ids)
        {
            solicitudes.Add(ObtenerPorId(id));
        }
        return solicitudes;
    }

    public void CambiarEstado(int solicitudId, EstadoSolicitud nuevo)
    {
        DatosHelper.EjecutarComando("UPDATE solicitud SET id_estado_solicitud = @Estado WHERE id_solicitud = @Id",
            new SqlParameter("@Estado", (int)nuevo),
            new SqlParameter("@Id", solicitudId));
    }

    private void CargarParametros(SqlCommand command, Solicitud solicitud)
    {
        command.Parameters.AddWithValue("@FechaEvento", solicitud.FechaEvento.Date);
        command.Parameters.AddWithValue("@Ubicacion", solicitud.Ubicacion);
        command.Parameters.AddWithValue("@HoraInicio", solicitud.HoraInicio);
        command.Parameters.AddWithValue("@HoraFin", solicitud.HoraFin);
        command.Parameters.AddWithValue("@Asistentes", solicitud.AsistentesEstimados);
        command.Parameters.AddWithValue("@ClienteId", solicitud.Cliente.Id);
        command.Parameters.AddWithValue("@EventoId", solicitud.TipoEvento.Id);
        command.Parameters.AddWithValue("@Estado", (int)solicitud.Estado);
    }

    // Reemplaza el equipamiento pedido por el de la solicitud
    private void GuardarItems(Solicitud solicitud, SqlConnection connection, SqlTransaction transaccion)
    {
        SqlCommand borrar = new SqlCommand("DELETE FROM solicitud_tipo_equipo WHERE id_solicitud = @Id", connection, transaccion);
        borrar.Parameters.AddWithValue("@Id", solicitud.Id);
        borrar.ExecuteNonQuery();

        foreach (ItemSolicitud item in solicitud.Items)
        {
            SqlCommand insertar = new SqlCommand(
                "INSERT INTO solicitud_tipo_equipo (id_solicitud, id_tipo_equipo, cantidad) VALUES (@Id, @TipoId, @Cantidad)",
                connection, transaccion);
            insertar.Parameters.AddWithValue("@Id", solicitud.Id);
            insertar.Parameters.AddWithValue("@TipoId", item.Tipo.Id);
            insertar.Parameters.AddWithValue("@Cantidad", item.Cantidad);
            insertar.ExecuteNonQuery();
        }
    }
}
