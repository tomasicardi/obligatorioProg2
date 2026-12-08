using Microsoft.Data.SqlClient;
using Obligatorio_Entidades;

namespace Obligatorio_AccesoDatos;

public class ReporteDb : IReporteRepositorio
{
    // Días de una contratación: fecha_fin - fecha_inicio + 1
    private const string DIAS = "(DATEDIFF(day, c.fecha_inicio, c.fecha_fin) + 1)";

    // CU23: tipo, unidades alquiladas y cantidad de contrataciones en el período
    public List<ReporteMasAlquilado> MasAlquilado(DateTime desde, DateTime hasta)
    {
        string query = "SELECT t.nombre, SUM(i.cantidad), COUNT(DISTINCT c.id_contratacion) " +
                       "FROM item_contratacion i " +
                       "JOIN contratacion c ON c.id_contratacion = i.id_contratacion " +
                       "JOIN solicitud s ON s.id_solicitud = c.id_solicitud " +
                       "JOIN tipo_equipo t ON t.id_tipo_equipo = i.id_tipo_equipo " +
                       "WHERE s.id_estado_solicitud = 2 AND c.fecha_inicio <= @Hasta AND c.fecha_fin >= @Desde " +
                       "GROUP BY t.nombre ORDER BY SUM(i.cantidad) DESC, t.nombre";
        List<ReporteMasAlquilado> lista = new List<ReporteMasAlquilado>();
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            SqlCommand command = CrearComandoPeriodo(query, connection, desde, hasta);
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new ReporteMasAlquilado
                {
                    Tipo = reader.GetString(0),
                    UnidadesAlquiladas = reader.GetInt32(1),
                    CantidadContrataciones = reader.GetInt32(2)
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

    // CU24: por depósito y tipo, cuánto hay, cuánto está comprometido y cuánto queda disponible.
    // Lo comprometido por depósito son las unidades ya asignadas que salen de ese depósito.
    // La fila "TOTAL" de cada tipo suma todo lo comprometido, aunque todavía no tenga unidades asignadas.
    public List<ReporteDisponibilidad> Disponibilidad(DateTime desde, DateTime hasta)
    {
        List<ReporteDisponibilidad> filas = new List<ReporteDisponibilidad>();
        Dictionary<string, int> comprometidoPorTipo = new Dictionary<string, int>();
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();

            string queryUnidades =
                "SELECT x.deposito, x.tipo, COUNT(*), SUM(x.asignada) FROM " +
                "(SELECT d.nombre AS deposito, t.nombre AS tipo, " +
                "CASE WHEN " + UnidadDb.CONDICION_ASIGNADA_EN_PERIODO + " THEN 1 ELSE 0 END AS asignada " +
                "FROM equipo e " +
                "JOIN deposito d ON d.id_deposito = e.id_deposito " +
                "JOIN tipo_equipo t ON t.id_tipo_equipo = e.id_tipo_equipo " +
                "WHERE e.id_estado NOT IN (5, 6) AND t.activo = 1 AND d.activo = 1) x " +
                "GROUP BY x.deposito, x.tipo";
            SqlDataReader reader = CrearComandoPeriodo(queryUnidades, connection, desde, hasta).ExecuteReader();
            while (reader.Read())
            {
                int total = reader.GetInt32(2);
                int comprometido = reader.GetInt32(3);
                filas.Add(new ReporteDisponibilidad
                {
                    Deposito = reader.GetString(0),
                    Tipo = reader.GetString(1),
                    Total = total,
                    Comprometido = comprometido,
                    Disponible = total - comprometido
                });
            }
            reader.Close();

            string queryStock =
                "SELECT d.nombre, t.nombre, s.cantidad FROM stock_deposito s " +
                "JOIN deposito d ON d.id_deposito = s.id_deposito " +
                "JOIN tipo_equipo t ON t.id_tipo_equipo = s.id_tipo_equipo " +
                "WHERE t.activo = 1 AND d.activo = 1";
            SqlDataReader lectorStock = new SqlCommand(queryStock, connection).ExecuteReader();
            while (lectorStock.Read())
            {
                int total = lectorStock.GetInt32(2);
                filas.Add(new ReporteDisponibilidad
                {
                    Deposito = lectorStock.GetString(0),
                    Tipo = lectorStock.GetString(1),
                    Total = total,
                    Comprometido = 0,
                    Disponible = total
                });
            }
            lectorStock.Close();

            string queryComprometido =
                "SELECT t.nombre, SUM(i.cantidad) FROM item_contratacion i " +
                "JOIN contratacion c ON c.id_contratacion = i.id_contratacion " +
                "JOIN solicitud s ON s.id_solicitud = c.id_solicitud " +
                "JOIN tipo_equipo t ON t.id_tipo_equipo = i.id_tipo_equipo " +
                "WHERE s.id_estado_solicitud = 2 AND c.fecha_inicio <= @Hasta AND c.fecha_fin >= @Desde " +
                "AND NOT EXISTS (SELECT 1 FROM devolucion dv WHERE dv.id_contratacion = c.id_contratacion) " +
                "GROUP BY t.nombre";
            SqlDataReader lectorComprometido = CrearComandoPeriodo(queryComprometido, connection, desde, hasta).ExecuteReader();
            while (lectorComprometido.Read())
            {
                comprometidoPorTipo[lectorComprometido.GetString(0)] = lectorComprometido.GetInt32(1);
            }
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }

        List<ReporteDisponibilidad> resultado = new List<ReporteDisponibilidad>();
        foreach (var grupo in filas.GroupBy(f => f.Tipo).OrderBy(g => g.Key))
        {
            resultado.AddRange(grupo.OrderBy(f => f.Deposito));
            int total = grupo.Sum(f => f.Total);
            int comprometido = comprometidoPorTipo.ContainsKey(grupo.Key) ? comprometidoPorTipo[grupo.Key] : 0;
            resultado.Add(new ReporteDisponibilidad
            {
                Deposito = "TOTAL",
                Tipo = grupo.Key,
                Total = total,
                Comprometido = comprometido,
                Disponible = total - comprometido
            });
        }
        return resultado;
    }

    // CU25: cliente, cantidad de contrataciones e importe contratado en el período
    public List<ReporteCliente> ContratacionesPorCliente(DateTime desde, DateTime hasta)
    {
        string query = "SELECT cl.nombre, COUNT(DISTINCT c.id_contratacion), " +
                       "SUM(i.cantidad * ta.precio_diario * " + DIAS + ") " +
                       "FROM contratacion c " +
                       "JOIN solicitud s ON s.id_solicitud = c.id_solicitud " +
                       "JOIN cliente cl ON cl.id_cliente = s.id_cliente " +
                       "JOIN item_contratacion i ON i.id_contratacion = c.id_contratacion " +
                       "JOIN tarifa ta ON ta.id_tarifa = i.id_tarifa " +
                       "WHERE s.id_estado_solicitud = 2 AND c.fecha_inicio BETWEEN @Desde AND @Hasta " +
                       "GROUP BY cl.nombre ORDER BY 3 DESC";
        List<ReporteCliente> lista = new List<ReporteCliente>();
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            SqlDataReader reader = CrearComandoPeriodo(query, connection, desde, hasta).ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new ReporteCliente
                {
                    Cliente = reader.GetString(0),
                    CantidadContrataciones = reader.GetInt32(1),
                    ImporteTotal = reader.GetDecimal(2),
                    Desde = desde.Date,
                    Hasta = hasta.Date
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

    // CU26: por contratación, importe total (ítems + cargos), pagos y saldo
    public List<ReporteCuenta> CuentasPorCobrar(bool soloConSaldo)
    {
        string query = "SELECT c.id_contratacion, cl.nombre, " +
                       "(SELECT ISNULL(SUM(i.cantidad * ta.precio_diario), 0) FROM item_contratacion i " +
                       " JOIN tarifa ta ON ta.id_tarifa = i.id_tarifa WHERE i.id_contratacion = c.id_contratacion) * " + DIAS + ", " +
                       "(SELECT ISNULL(SUM(ca.monto), 0) FROM cargo_adicional ca WHERE ca.id_contratacion = c.id_contratacion), " +
                       "(SELECT ISNULL(SUM(p.monto), 0) FROM pago p WHERE p.id_contratacion = c.id_contratacion) " +
                       "FROM contratacion c " +
                       "JOIN solicitud s ON s.id_solicitud = c.id_solicitud " +
                       "JOIN cliente cl ON cl.id_cliente = s.id_cliente " +
                       "WHERE s.id_estado_solicitud = 2 " +
                       "ORDER BY c.id_contratacion";
        List<ReporteCuenta> lista = new List<ReporteCuenta>();
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            SqlDataReader reader = new SqlCommand(query, connection).ExecuteReader();
            while (reader.Read())
            {
                decimal total = reader.GetDecimal(2) + reader.GetDecimal(3);
                decimal pagos = reader.GetDecimal(4);
                ReporteCuenta cuenta = new ReporteCuenta
                {
                    ContratacionId = reader.GetInt32(0),
                    Cliente = reader.GetString(1),
                    Total = total,
                    Pagos = pagos,
                    Saldo = total - pagos
                };
                if (!soloConSaldo || cuenta.Saldo > 0)
                    lista.Add(cuenta);
            }
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
        return lista;
    }

    // CU27: por equipamiento y tipo de incidencia, devoluciones afectadas y cargos generados
    public List<ReporteIncidencia> IncidenciasDevoluciones(DateTime desde, DateTime hasta)
    {
        string query = "SELECT t.nombre, ti.nombre, COUNT(DISTINCT i.id_devolucion), ISNULL(SUM(ca.monto), 0) " +
                       "FROM incidencia i " +
                       "JOIN devolucion d ON d.id_devolucion = i.id_devolucion " +
                       "JOIN tipo_incidencia ti ON ti.id_tipo_incidencia = i.id_tipo_incidencia " +
                       "LEFT JOIN equipo e ON e.id_equipo = i.id_equipo " +
                       "JOIN tipo_equipo t ON t.id_tipo_equipo = COALESCE(e.id_tipo_equipo, i.id_tipo_equipo) " +
                       "LEFT JOIN cargo_adicional ca ON ca.id_incidencia = i.id_incidencia " +
                       "WHERE d.fecha_hora >= @Desde AND d.fecha_hora < DATEADD(day, 1, @Hasta) " +
                       "GROUP BY t.nombre, ti.nombre ORDER BY t.nombre, ti.nombre";
        List<ReporteIncidencia> lista = new List<ReporteIncidencia>();
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            SqlDataReader reader = CrearComandoPeriodo(query, connection, desde, hasta).ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new ReporteIncidencia
                {
                    Equipamiento = reader.GetString(0),
                    TipoIncidencia = reader.GetString(1),
                    CantidadDevolucionesConIncidencias = reader.GetInt32(2),
                    CargosAdicionales = reader.GetDecimal(3)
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

    private SqlCommand CrearComandoPeriodo(string query, SqlConnection connection, DateTime desde, DateTime hasta)
    {
        SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Desde", desde.Date);
        command.Parameters.AddWithValue("@Hasta", hasta.Date);
        return command;
    }
}
