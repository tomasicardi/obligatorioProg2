using Microsoft.Data.SqlClient;
using Obligatorio_Entidades;

namespace Obligatorio_AccesoDatos;

public class PagoDb : IPagoRepositorio
{
    public int Alta(int contratacionId, Pago pago)
    {
        string query = "INSERT INTO pago (fecha, monto, id_contratacion) VALUES (@Fecha, @Monto, @ContratacionId); " +
                       "SELECT CAST(SCOPE_IDENTITY() AS INT);";
        pago.Id = DatosHelper.EjecutarEscalar(query,
            new SqlParameter("@Fecha", pago.Fecha.Date),
            new SqlParameter("@Monto", pago.Monto),
            new SqlParameter("@ContratacionId", contratacionId));
        return pago.Id;
    }

    public List<Pago> ObtenerPorContratacion(int contratacionId)
    {
        List<Pago> pagos = new List<Pago>();
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            SqlCommand command = new SqlCommand(
                "SELECT id_pago, fecha, monto FROM pago WHERE id_contratacion = @Id ORDER BY fecha, id_pago", connection);
            command.Parameters.AddWithValue("@Id", contratacionId);
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                pagos.Add(new Pago
                {
                    Id = reader.GetInt32(0),
                    Fecha = reader.GetDateTime(1),
                    Monto = reader.GetDecimal(2)
                });
            }
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
        return pagos;
    }

    public decimal ObtenerTotalPagado(int contratacionId)
    {
        return ObtenerPorContratacion(contratacionId).Sum(p => p.Monto);
    }
}
