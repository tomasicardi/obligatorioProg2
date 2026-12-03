using Microsoft.Data.SqlClient;
using Obligatorio_Entidades;

namespace Obligatorio_AccesoDatos;

public class DevolucionDb : IDevolucionRepositorio
{
    // Guarda en una sola transacción la devolución, sus incidencias, los cargos, los mantenimientos,
    // el nuevo estado de cada unidad y los descuentos de stock por daños o faltantes.
    public int Registrar(int contratacionId, Devolucion devolucion, Dictionary<int, EstadoUnidad> estadosUnidades,
                         List<StockDeposito> descuentosStock)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        SqlTransaction transaccion = null;
        try
        {
            connection.Open();
            transaccion = connection.BeginTransaction();

            string query = "INSERT INTO devolucion (fecha_hora, observaciones, id_contratacion, id_modalidad) " +
                           "VALUES (@Fecha, @Observaciones, @ContratacionId, @ModalidadId); " +
                           "SELECT CAST(SCOPE_IDENTITY() AS INT);";
            SqlCommand command = new SqlCommand(query, connection, transaccion);
            command.Parameters.AddWithValue("@Fecha", devolucion.Fecha);
            command.Parameters.AddWithValue("@Observaciones", DatosHelper.ValorONulo(devolucion.Observaciones));
            command.Parameters.AddWithValue("@ContratacionId", contratacionId);
            command.Parameters.AddWithValue("@ModalidadId", devolucion.Modalidad.Id);
            devolucion.Id = (int)command.ExecuteScalar();

            foreach (Incidencia incidencia in devolucion.Incidencias)
            {
                InsertarIncidencia(contratacionId, devolucion, incidencia, connection, transaccion);
            }

            foreach (KeyValuePair<int, EstadoUnidad> estado in estadosUnidades)
            {
                SqlCommand cambio = new SqlCommand("UPDATE equipo SET id_estado = @Estado WHERE id_equipo = @Id", connection, transaccion);
                cambio.Parameters.AddWithValue("@Estado", (int)estado.Value);
                cambio.Parameters.AddWithValue("@Id", estado.Key);
                cambio.ExecuteNonQuery();
            }

            foreach (StockDeposito descuento in descuentosStock)
            {
                SqlCommand stock = new SqlCommand(
                    "UPDATE stock_deposito SET cantidad = cantidad - @Cantidad WHERE id_deposito = @DepositoId AND id_tipo_equipo = @TipoId",
                    connection, transaccion);
                stock.Parameters.AddWithValue("@Cantidad", descuento.Cantidad);
                stock.Parameters.AddWithValue("@DepositoId", descuento.Deposito.Id);
                stock.Parameters.AddWithValue("@TipoId", descuento.Tipo.Id);
                stock.ExecuteNonQuery();
            }

            transaccion.Commit();
            return devolucion.Id;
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

    public Devolucion ObtenerPorContratacion(int contratacionId)
    {
        Devolucion devolucion;
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            string query = "SELECT d.id_devolucion, d.fecha_hora, d.observaciones, m.id_modalidad, m.nombre " +
                           "FROM devolucion d JOIN modalidad m ON m.id_modalidad = d.id_modalidad " +
                           "WHERE d.id_contratacion = @Id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", contratacionId);
            SqlDataReader reader = command.ExecuteReader();
            if (!reader.Read())
                return null;
            devolucion = new Devolucion
            {
                Id = reader.GetInt32(0),
                Fecha = reader.GetDateTime(1),
                Observaciones = DatosHelper.LeerTexto(reader, 2),
                Modalidad = new Modalidad { Id = reader.GetInt32(3), Nombre = reader.GetString(4) }
            };
            reader.Close();

            string queryIncidencias =
                "SELECT i.id_incidencia, i.cantidad_afectada, i.descripcion, ti.id_tipo_incidencia, ti.nombre, " +
                "e.id_equipo, e.codigo_serie, t.id_tipo_equipo, t.nombre, ca.id_cargo, ca.concepto, ca.monto, ca.fecha " +
                "FROM incidencia i " +
                "JOIN tipo_incidencia ti ON ti.id_tipo_incidencia = i.id_tipo_incidencia " +
                "LEFT JOIN equipo e ON e.id_equipo = i.id_equipo " +
                "JOIN tipo_equipo t ON t.id_tipo_equipo = COALESCE(e.id_tipo_equipo, i.id_tipo_equipo) " +
                "LEFT JOIN cargo_adicional ca ON ca.id_incidencia = i.id_incidencia " +
                "WHERE i.id_devolucion = @DevolucionId ORDER BY i.id_incidencia";
            SqlCommand comandoIncidencias = new SqlCommand(queryIncidencias, connection);
            comandoIncidencias.Parameters.AddWithValue("@DevolucionId", devolucion.Id);
            SqlDataReader lector = comandoIncidencias.ExecuteReader();
            while (lector.Read())
            {
                TipoEquipamiento tipo = new TipoEquipamiento { Id = lector.GetInt32(7), Nombre = lector.GetString(8) };
                Incidencia incidencia = new Incidencia
                {
                    Id = lector.GetInt32(0),
                    Cantidad = lector.GetInt32(1),
                    Descripcion = DatosHelper.LeerTexto(lector, 2),
                    TipoIncidencia = new TipoIncidencia { Id = lector.GetInt32(3), Nombre = lector.GetString(4) },
                    Tipo = tipo
                };
                if (!lector.IsDBNull(5))
                    incidencia.Unidad = new Unidad { Id = lector.GetInt32(5), CodigoSerie = lector.GetString(6), Tipo = tipo };
                if (!lector.IsDBNull(9))
                    incidencia.Cargo = new CargoAdicional
                    {
                        Id = lector.GetInt32(9),
                        Concepto = lector.GetString(10),
                        Monto = lector.GetDecimal(11),
                        Fecha = lector.GetDateTime(12),
                        IncidenciaId = incidencia.Id
                    };
                devolucion.Incidencias.Add(incidencia);
            }
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
        return devolucion;
    }

    private void InsertarIncidencia(int contratacionId, Devolucion devolucion, Incidencia incidencia,
                                    SqlConnection connection, SqlTransaction transaccion)
    {
        string query = "INSERT INTO incidencia (cantidad_afectada, descripcion, id_devolucion, id_tipo_incidencia, id_equipo, id_tipo_equipo) " +
                       "VALUES (@Cantidad, @Descripcion, @DevolucionId, @TipoIncidenciaId, @EquipoId, @TipoId); " +
                       "SELECT CAST(SCOPE_IDENTITY() AS INT);";
        SqlCommand command = new SqlCommand(query, connection, transaccion);
        command.Parameters.AddWithValue("@Cantidad", incidencia.Cantidad);
        command.Parameters.AddWithValue("@Descripcion", DatosHelper.ValorONulo(incidencia.Descripcion));
        command.Parameters.AddWithValue("@DevolucionId", devolucion.Id);
        command.Parameters.AddWithValue("@TipoIncidenciaId", incidencia.TipoIncidencia.Id);
        // Equipo individualizado: se guarda la unidad. Por cantidad: se guarda el tipo.
        command.Parameters.AddWithValue("@EquipoId", incidencia.Unidad != null ? (object)incidencia.Unidad.Id : DBNull.Value);
        command.Parameters.AddWithValue("@TipoId", incidencia.Unidad == null ? (object)incidencia.Tipo.Id : DBNull.Value);
        incidencia.Id = (int)command.ExecuteScalar();

        if (incidencia.Cargo != null)
        {
            SqlCommand cargo = new SqlCommand(
                "INSERT INTO cargo_adicional (concepto, monto, fecha, id_contratacion, id_incidencia) " +
                "VALUES (@Concepto, @Monto, @Fecha, @ContratacionId, @IncidenciaId)", connection, transaccion);
            cargo.Parameters.AddWithValue("@Concepto", incidencia.Cargo.Concepto);
            cargo.Parameters.AddWithValue("@Monto", incidencia.Cargo.Monto);
            cargo.Parameters.AddWithValue("@Fecha", devolucion.Fecha.Date);
            cargo.Parameters.AddWithValue("@ContratacionId", contratacionId);
            cargo.Parameters.AddWithValue("@IncidenciaId", incidencia.Id);
            cargo.ExecuteNonQuery();
        }

        if (incidencia.Mantenimiento != null)
        {
            incidencia.Mantenimiento.IncidenciaId = incidencia.Id;
            incidencia.Mantenimiento.Id = MantenimientoDb.Insertar(incidencia.Mantenimiento, connection, transaccion);
        }
    }
}
