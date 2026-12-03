using Microsoft.Data.SqlClient;
using Obligatorio_Entidades;

namespace Obligatorio_AccesoDatos;

public class StockDb : IStockRepositorio
{
    private const string SELECT_STOCK =
        "SELECT s.cantidad, d.id_deposito, d.nombre, t.id_tipo_equipo, t.nombre " +
        "FROM stock_deposito s " +
        "JOIN deposito d ON d.id_deposito = s.id_deposito " +
        "JOIN tipo_equipo t ON t.id_tipo_equipo = s.id_tipo_equipo ";

    // Si ya hay stock de ese tipo en el depósito lo actualiza; si no, lo crea
    public void Guardar(StockDeposito stock)
    {
        string query = "IF EXISTS (SELECT 1 FROM stock_deposito WHERE id_deposito = @DepositoId AND id_tipo_equipo = @TipoId) " +
                       "UPDATE stock_deposito SET cantidad = @Cantidad WHERE id_deposito = @DepositoId AND id_tipo_equipo = @TipoId " +
                       "ELSE " +
                       "INSERT INTO stock_deposito (id_deposito, id_tipo_equipo, cantidad) VALUES (@DepositoId, @TipoId, @Cantidad)";
        DatosHelper.EjecutarComando(query,
            new SqlParameter("@DepositoId", stock.Deposito.Id),
            new SqlParameter("@TipoId", stock.Tipo.Id),
            new SqlParameter("@Cantidad", stock.Cantidad));
    }

    public StockDeposito Obtener(int depositoId, int tipoId)
    {
        return Consultar(SELECT_STOCK + "WHERE s.id_deposito = @DepositoId AND s.id_tipo_equipo = @TipoId",
            new SqlParameter("@DepositoId", depositoId),
            new SqlParameter("@TipoId", tipoId)).FirstOrDefault();
    }

    public List<StockDeposito> ObtenerTodos()
    {
        return Consultar(SELECT_STOCK + "WHERE d.activo = 1 ORDER BY d.nombre, t.nombre");
    }

    // Ordenado de mayor a menor cantidad (se usa para descontar faltantes)
    public List<StockDeposito> ObtenerPorTipo(int tipoId)
    {
        return Consultar(SELECT_STOCK + "WHERE s.id_tipo_equipo = @TipoId ORDER BY s.cantidad DESC",
            new SqlParameter("@TipoId", tipoId));
    }

    public int ObtenerTotal(int tipoId)
    {
        return DatosHelper.EjecutarEscalar(
            "SELECT ISNULL(SUM(cantidad), 0) FROM stock_deposito WHERE id_tipo_equipo = @TipoId",
            new SqlParameter("@TipoId", tipoId));
    }

    private List<StockDeposito> Consultar(string query, params SqlParameter[] parametros)
    {
        List<StockDeposito> lista = new List<StockDeposito>();
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddRange(parametros);
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new StockDeposito
                {
                    Cantidad = reader.GetInt32(0),
                    Deposito = new Deposito { Id = reader.GetInt32(1), Nombre = reader.GetString(2) },
                    Tipo = new TipoEquipamiento { Id = reader.GetInt32(3), Nombre = reader.GetString(4) }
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
