using Microsoft.Data.SqlClient;
using Obligatorio_Entidades;

namespace Obligatorio_AccesoDatos;

public class ContratacionDb : IContratacionRepositorio
{
    // Crea la contratación con sus ítems y deja la solicitud ACEPTADA, todo en una transacción
    public int Crear(Contratacion contratacion)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        SqlTransaction transaccion = null;
        try
        {
            connection.Open();
            transaccion = connection.BeginTransaction();
            string query = "INSERT INTO contratacion (fecha_contratacion, fecha_inicio, fecha_fin, id_solicitud) " +
                           "VALUES (@Fecha, @Desde, @Hasta, @SolicitudId); " +
                           "SELECT CAST(SCOPE_IDENTITY() AS INT);";
            SqlCommand command = new SqlCommand(query, connection, transaccion);
            command.Parameters.AddWithValue("@Fecha", contratacion.FechaContratacion.Date);
            command.Parameters.AddWithValue("@Desde", contratacion.FechaDesde.Date);
            command.Parameters.AddWithValue("@Hasta", contratacion.FechaHasta.Date);
            command.Parameters.AddWithValue("@SolicitudId", contratacion.Solicitud.Id);
            contratacion.Id = (int)command.ExecuteScalar();

            foreach (ItemContratacion item in contratacion.Items)
            {
                SqlCommand insertar = new SqlCommand(
                    "INSERT INTO item_contratacion (id_contratacion, id_tipo_equipo, cantidad, id_tarifa) " +
                    "VALUES (@Id, @TipoId, @Cantidad, @TarifaId)", connection, transaccion);
                insertar.Parameters.AddWithValue("@Id", contratacion.Id);
                insertar.Parameters.AddWithValue("@TipoId", item.Tipo.Id);
                insertar.Parameters.AddWithValue("@Cantidad", item.Cantidad);
                insertar.Parameters.AddWithValue("@TarifaId", item.Tarifa.Id);
                insertar.ExecuteNonQuery();
            }

            SqlCommand aceptar = new SqlCommand(
                "UPDATE solicitud SET id_estado_solicitud = @Estado WHERE id_solicitud = @SolicitudId", connection, transaccion);
            aceptar.Parameters.AddWithValue("@Estado", (int)EstadoSolicitud.Aceptada);
            aceptar.Parameters.AddWithValue("@SolicitudId", contratacion.Solicitud.Id);
            aceptar.ExecuteNonQuery();

            transaccion.Commit();
            return contratacion.Id;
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

    public Contratacion ObtenerPorId(int id)
    {
        Contratacion contratacion;
        int solicitudId;
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();

            SqlCommand command = new SqlCommand(
                "SELECT id_contratacion, fecha_contratacion, fecha_inicio, fecha_fin, id_solicitud " +
                "FROM contratacion WHERE id_contratacion = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            SqlDataReader reader = command.ExecuteReader();
            if (!reader.Read())
                return null;
            contratacion = new Contratacion
            {
                Id = reader.GetInt32(0),
                FechaContratacion = reader.GetDateTime(1),
                FechaDesde = reader.GetDateTime(2),
                FechaHasta = reader.GetDateTime(3)
            };
            solicitudId = reader.GetInt32(4);
            reader.Close();

            CargarItems(contratacion, connection);
            CargarAsignaciones(contratacion, connection);
            CargarEntrega(contratacion, connection);
            CargarCargos(contratacion, connection);
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }

        contratacion.Solicitud = new SolicitudDb().ObtenerPorId(solicitudId);
        contratacion.Pagos = new PagoDb().ObtenerPorContratacion(id);
        contratacion.Devolucion = new DevolucionDb().ObtenerPorContratacion(id);
        return contratacion;
    }

    public Contratacion ObtenerPorSolicitud(int solicitudId)
    {
        int id = DatosHelper.EjecutarEscalar("SELECT id_contratacion FROM contratacion WHERE id_solicitud = @SolicitudId",
            new SqlParameter("@SolicitudId", solicitudId));
        return id == 0 ? null : ObtenerPorId(id);
    }

    public List<Contratacion> Buscar(int? clienteId)
    {
        List<int> ids = new List<int>();
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            string query = "SELECT c.id_contratacion FROM contratacion c " +
                           "JOIN solicitud s ON s.id_solicitud = c.id_solicitud " +
                           "WHERE (@ClienteId IS NULL OR s.id_cliente = @ClienteId) " +
                           "ORDER BY c.fecha_inicio DESC, c.id_contratacion DESC";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ClienteId", DatosHelper.ValorONulo(clienteId));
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

        List<Contratacion> lista = new List<Contratacion>();
        foreach (int id in ids)
        {
            lista.Add(ObtenerPorId(id));
        }
        return lista;
    }

    // Cantidad de un tipo comprometida en contrataciones aceptadas, sin devolver, que se superponen con el período
    public int ObtenerCantidadComprometida(int tipoId, DateTime desde, DateTime hasta)
    {
        string query = "SELECT ISNULL(SUM(i.cantidad), 0) FROM item_contratacion i " +
                       "JOIN contratacion c ON c.id_contratacion = i.id_contratacion " +
                       "JOIN solicitud s ON s.id_solicitud = c.id_solicitud " +
                       "WHERE i.id_tipo_equipo = @TipoId AND s.id_estado_solicitud = 2 " +
                       "AND c.fecha_inicio <= @Hasta AND c.fecha_fin >= @Desde " +
                       "AND NOT EXISTS (SELECT 1 FROM devolucion d WHERE d.id_contratacion = c.id_contratacion)";
        return DatosHelper.EjecutarEscalar(query,
            new SqlParameter("@TipoId", tipoId),
            new SqlParameter("@Desde", desde.Date),
            new SqlParameter("@Hasta", hasta.Date));
    }

    public bool ClienteTieneContratacionesSinDevolver(int clienteId)
    {
        string query = "SELECT COUNT(*) FROM contratacion c " +
                       "JOIN solicitud s ON s.id_solicitud = c.id_solicitud " +
                       "WHERE s.id_cliente = @ClienteId AND s.id_estado_solicitud = 2 " +
                       "AND NOT EXISTS (SELECT 1 FROM devolucion d WHERE d.id_contratacion = c.id_contratacion)";
        return DatosHelper.EjecutarEscalar(query, new SqlParameter("@ClienteId", clienteId)) > 0;
    }

    // Guarda las asignaciones y pasa las unidades a Reservado, todo junto
    public void AsignarUnidades(int contratacionId, List<int> unidadIds, DateTime fecha)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        SqlTransaction transaccion = null;
        try
        {
            connection.Open();
            transaccion = connection.BeginTransaction();
            foreach (int unidadId in unidadIds)
            {
                InsertarAsignacion(contratacionId, unidadId, fecha, connection, transaccion);
                CambiarEstadoUnidad(unidadId, EstadoUnidad.Reservado, connection, transaccion);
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

    // La asignación anterior queda no vigente con el motivo, y la unidad nueva toma su lugar y su estado
    public void SustituirUnidad(int contratacionId, int unidadAnteriorId, int unidadNuevaId, string motivo,
                                EstadoUnidad estadoUnidadAnterior, DateTime fecha)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        SqlTransaction transaccion = null;
        try
        {
            connection.Open();
            transaccion = connection.BeginTransaction();

            SqlCommand leerEstado = new SqlCommand("SELECT id_estado FROM equipo WHERE id_equipo = @Id", connection, transaccion);
            leerEstado.Parameters.AddWithValue("@Id", unidadAnteriorId);
            EstadoUnidad estadoActual = (EstadoUnidad)(int)leerEstado.ExecuteScalar();

            SqlCommand baja = new SqlCommand(
                "UPDATE asignacion SET vigente = 0, motivo_sustitucion = @Motivo " +
                "WHERE id_contratacion = @ContratacionId AND id_equipo = @EquipoId AND vigente = 1",
                connection, transaccion);
            baja.Parameters.AddWithValue("@Motivo", motivo);
            baja.Parameters.AddWithValue("@ContratacionId", contratacionId);
            baja.Parameters.AddWithValue("@EquipoId", unidadAnteriorId);
            baja.ExecuteNonQuery();

            CambiarEstadoUnidad(unidadAnteriorId, estadoUnidadAnterior, connection, transaccion);
            InsertarAsignacion(contratacionId, unidadNuevaId, fecha, connection, transaccion);
            CambiarEstadoUnidad(unidadNuevaId, estadoActual, connection, transaccion);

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

    public void CambiarEstadoUnidadesAsignadas(int contratacionId, EstadoUnidad nuevo)
    {
        DatosHelper.EjecutarComando(
            "UPDATE equipo SET id_estado = @Estado WHERE id_equipo IN " +
            "(SELECT id_equipo FROM asignacion WHERE id_contratacion = @Id AND vigente = 1)",
            new SqlParameter("@Estado", (int)nuevo),
            new SqlParameter("@Id", contratacionId));
    }

    // Guarda la entrega y pasa las unidades asignadas a Alquilado, todo junto
    public void RegistrarEntrega(int contratacionId, Entrega entrega)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        SqlTransaction transaccion = null;
        try
        {
            connection.Open();
            transaccion = connection.BeginTransaction();
            string query = "INSERT INTO entrega (fecha_hora, observaciones, id_contratacion, id_modalidad) " +
                           "VALUES (@Fecha, @Observaciones, @Id, @ModalidadId); " +
                           "SELECT CAST(SCOPE_IDENTITY() AS INT);";
            SqlCommand command = new SqlCommand(query, connection, transaccion);
            command.Parameters.AddWithValue("@Fecha", entrega.Fecha);
            command.Parameters.AddWithValue("@Observaciones", DatosHelper.ValorONulo(entrega.Observaciones));
            command.Parameters.AddWithValue("@Id", contratacionId);
            command.Parameters.AddWithValue("@ModalidadId", entrega.Modalidad.Id);
            entrega.Id = (int)command.ExecuteScalar();

            SqlCommand estados = new SqlCommand(
                "UPDATE equipo SET id_estado = @Estado WHERE id_equipo IN " +
                "(SELECT id_equipo FROM asignacion WHERE id_contratacion = @Id AND vigente = 1)",
                connection, transaccion);
            estados.Parameters.AddWithValue("@Estado", (int)EstadoUnidad.Alquilado);
            estados.Parameters.AddWithValue("@Id", contratacionId);
            estados.ExecuteNonQuery();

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

    // Cancela la solicitud de la contratación y libera las unidades asignadas, todo junto
    public void Cancelar(int contratacionId)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        SqlTransaction transaccion = null;
        try
        {
            connection.Open();
            transaccion = connection.BeginTransaction();
            SqlCommand cancelar = new SqlCommand(
                "UPDATE solicitud SET id_estado_solicitud = @Estado WHERE id_solicitud = " +
                "(SELECT id_solicitud FROM contratacion WHERE id_contratacion = @Id)", connection, transaccion);
            cancelar.Parameters.AddWithValue("@Estado", (int)EstadoSolicitud.Cancelada);
            cancelar.Parameters.AddWithValue("@Id", contratacionId);
            cancelar.ExecuteNonQuery();

            SqlCommand liberar = new SqlCommand(
                "UPDATE equipo SET id_estado = @Estado WHERE id_equipo IN " +
                "(SELECT id_equipo FROM asignacion WHERE id_contratacion = @Id AND vigente = 1)",
                connection, transaccion);
            liberar.Parameters.AddWithValue("@Estado", (int)EstadoUnidad.Disponible);
            liberar.Parameters.AddWithValue("@Id", contratacionId);
            liberar.ExecuteNonQuery();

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

    // ---------------- Métodos auxiliares ----------------

    private void InsertarAsignacion(int contratacionId, int unidadId, DateTime fecha, SqlConnection connection, SqlTransaction transaccion)
    {
        SqlCommand command = new SqlCommand(
            "INSERT INTO asignacion (id_contratacion, id_equipo, fecha_asignacion, vigente) VALUES (@ContratacionId, @EquipoId, @Fecha, 1)",
            connection, transaccion);
        command.Parameters.AddWithValue("@ContratacionId", contratacionId);
        command.Parameters.AddWithValue("@EquipoId", unidadId);
        command.Parameters.AddWithValue("@Fecha", fecha.Date);
        command.ExecuteNonQuery();
    }

    private void CambiarEstadoUnidad(int unidadId, EstadoUnidad estado, SqlConnection connection, SqlTransaction transaccion)
    {
        SqlCommand command = new SqlCommand("UPDATE equipo SET id_estado = @Estado WHERE id_equipo = @Id", connection, transaccion);
        command.Parameters.AddWithValue("@Estado", (int)estado);
        command.Parameters.AddWithValue("@Id", unidadId);
        command.ExecuteNonQuery();
    }

    private void CargarItems(Contratacion contratacion, SqlConnection connection)
    {
        string query = "SELECT t.id_tipo_equipo, t.nombre, t.individualizable, i.cantidad, ta.id_tarifa, ta.precio_diario " +
                       "FROM item_contratacion i " +
                       "JOIN tipo_equipo t ON t.id_tipo_equipo = i.id_tipo_equipo " +
                       "JOIN tarifa ta ON ta.id_tarifa = i.id_tarifa " +
                       "WHERE i.id_contratacion = @Id ORDER BY t.nombre";
        SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", contratacion.Id);
        SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            TipoEquipamiento tipo = new TipoEquipamiento
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Individualizable = DatosHelper.LeerBool(reader, 2)
            };
            contratacion.Items.Add(new ItemContratacion
            {
                Tipo = tipo,
                Cantidad = reader.GetInt32(3),
                Tarifa = new Tarifa { Id = reader.GetInt32(4), PrecioDiario = reader.GetDecimal(5), Tipo = tipo }
            });
        }
        reader.Close();
    }

    // Cada asignación se agrega al ítem del mismo tipo de equipo
    private void CargarAsignaciones(Contratacion contratacion, SqlConnection connection)
    {
        string query = "SELECT e.id_equipo, e.codigo_serie, e.marca, e.modelo, e.id_estado, " +
                       "t.id_tipo_equipo, t.nombre, t.individualizable, d.id_deposito, d.nombre, " +
                       "a.fecha_asignacion, a.vigente, a.motivo_sustitucion " +
                       "FROM asignacion a " +
                       "JOIN equipo e ON e.id_equipo = a.id_equipo " +
                       "JOIN tipo_equipo t ON t.id_tipo_equipo = e.id_tipo_equipo " +
                       "JOIN deposito d ON d.id_deposito = e.id_deposito " +
                       "WHERE a.id_contratacion = @Id ORDER BY a.fecha_asignacion, e.codigo_serie";
        SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", contratacion.Id);
        SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            Asignacion asignacion = new Asignacion
            {
                Unidad = UnidadDb.LeerUnidad(reader),
                Fecha = reader.GetDateTime(10),
                Vigente = DatosHelper.LeerBool(reader, 11),
                MotivoSustitucion = DatosHelper.LeerTexto(reader, 12)
            };
            ItemContratacion item = contratacion.Items.FirstOrDefault(i => i.Tipo.Id == asignacion.Unidad.Tipo.Id);
            if (item != null)
                item.Asignaciones.Add(asignacion);
        }
        reader.Close();
    }

    private void CargarEntrega(Contratacion contratacion, SqlConnection connection)
    {
        string query = "SELECT en.id_entrega, en.fecha_hora, en.observaciones, m.id_modalidad, m.nombre " +
                       "FROM entrega en JOIN modalidad m ON m.id_modalidad = en.id_modalidad " +
                       "WHERE en.id_contratacion = @Id";
        SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", contratacion.Id);
        SqlDataReader reader = command.ExecuteReader();
        if (reader.Read())
        {
            contratacion.Entrega = new Entrega
            {
                Id = reader.GetInt32(0),
                Fecha = reader.GetDateTime(1),
                Observaciones = DatosHelper.LeerTexto(reader, 2),
                Modalidad = new Modalidad { Id = reader.GetInt32(3), Nombre = reader.GetString(4) }
            };
        }
        reader.Close();
    }

    private void CargarCargos(Contratacion contratacion, SqlConnection connection)
    {
        SqlCommand command = new SqlCommand(
            "SELECT id_cargo, concepto, monto, fecha, id_incidencia FROM cargo_adicional WHERE id_contratacion = @Id ORDER BY fecha",
            connection);
        command.Parameters.AddWithValue("@Id", contratacion.Id);
        SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            contratacion.Cargos.Add(new CargoAdicional
            {
                Id = reader.GetInt32(0),
                Concepto = reader.GetString(1),
                Monto = reader.GetDecimal(2),
                Fecha = reader.GetDateTime(3),
                IncidenciaId = DatosHelper.LeerEntero(reader, 4)
            });
        }
        reader.Close();
    }
}
