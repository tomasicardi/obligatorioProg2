using Microsoft.Data.SqlClient;
using Obligatorio_Entidades;

namespace Obligatorio_AccesoDatos;

public class TarifaDb : ITarifaRepositorio
{
    private const string SELECT_TARIFA =
        "SELECT ta.id_tarifa, ta.precio_diario, ta.vigente_desde, ta.vigente_hasta, ta.dias_desde, ta.dias_hasta, " +
        "ta.tipoClienteAplica, t.id_tipo_equipo, t.nombre, ev.id_tipo_evento, ev.nombre " +
        "FROM tarifa ta " +
        "JOIN tipo_equipo t ON t.id_tipo_equipo = ta.id_tipo_equipo " +
        "LEFT JOIN tipo_evento ev ON ev.id_tipo_evento = ta.id_tipo_evento ";

    public int Alta(Tarifa tarifa)
    {
        string query = "INSERT INTO tarifa (precio_diario, vigente_desde, vigente_hasta, dias_desde, dias_hasta, " +
                       "tipoClienteAplica, id_tipo_equipo, id_tipo_evento) " +
                       "VALUES (@Precio, @Desde, @Hasta, @DiasDesde, @DiasHasta, @TipoCliente, @TipoId, @EventoId); " +
                       "SELECT CAST(SCOPE_IDENTITY() AS INT);";
        tarifa.Id = DatosHelper.EjecutarEscalar(query, CrearParametros(tarifa));
        return tarifa.Id;
    }

    public void Modificar(Tarifa tarifa)
    {
        string query = "UPDATE tarifa SET precio_diario = @Precio, vigente_desde = @Desde, vigente_hasta = @Hasta, " +
                       "dias_desde = @DiasDesde, dias_hasta = @DiasHasta, tipoClienteAplica = @TipoCliente, " +
                       "id_tipo_equipo = @TipoId, id_tipo_evento = @EventoId WHERE id_tarifa = @Id";
        List<SqlParameter> parametros = CrearParametros(tarifa).ToList();
        parametros.Add(new SqlParameter("@Id", tarifa.Id));
        DatosHelper.EjecutarComando(query, parametros.ToArray());
    }

    public Tarifa ObtenerPorId(int id)
    {
        return Consultar(SELECT_TARIFA + "WHERE ta.id_tarifa = @Id", new SqlParameter("@Id", id)).FirstOrDefault();
    }

    public List<Tarifa> ObtenerTodos()
    {
        return ObtenerPorTipo(null);
    }

    public List<Tarifa> ObtenerPorTipo(int? tipoId)
    {
        return Consultar(SELECT_TARIFA + "WHERE (@TipoId IS NULL OR ta.id_tipo_equipo = @TipoId) " +
                         "ORDER BY t.nombre, ta.vigente_desde DESC",
            new SqlParameter("@TipoId", DatosHelper.ValorONulo(tipoId)));
    }

    public List<Tarifa> ObtenerVigentes(int tipoId, DateTime fecha)
    {
        return Consultar(SELECT_TARIFA +
                         "WHERE ta.id_tipo_equipo = @TipoId AND ta.vigente_desde <= @Fecha " +
                         "AND (ta.vigente_hasta IS NULL OR ta.vigente_hasta >= @Fecha)",
            new SqlParameter("@TipoId", tipoId),
            new SqlParameter("@Fecha", fecha.Date));
    }

    // Las tarifas no se borran: se les pone fecha de fin
    public void CerrarVigencia(int tarifaId, DateTime hasta)
    {
        DatosHelper.EjecutarComando("UPDATE tarifa SET vigente_hasta = @Hasta WHERE id_tarifa = @Id",
            new SqlParameter("@Hasta", hasta.Date),
            new SqlParameter("@Id", tarifaId));
    }

    private SqlParameter[] CrearParametros(Tarifa tarifa)
    {
        return new SqlParameter[]
        {
            new SqlParameter("@Precio", tarifa.PrecioDiario),
            new SqlParameter("@Desde", tarifa.VigenteDesde.Date),
            new SqlParameter("@Hasta", tarifa.VigenteHasta.HasValue ? (object)tarifa.VigenteHasta.Value.Date : DBNull.Value),
            new SqlParameter("@DiasDesde", tarifa.DiasDesde),
            new SqlParameter("@DiasHasta", DatosHelper.ValorONulo(tarifa.DiasHasta)),
            new SqlParameter("@TipoCliente", DatosHelper.ValorONulo(DatosHelper.TipoClienteATexto(tarifa.TipoClienteAplica))),
            new SqlParameter("@TipoId", tarifa.Tipo.Id),
            new SqlParameter("@EventoId", tarifa.TipoEvento != null ? (object)tarifa.TipoEvento.Id : DBNull.Value)
        };
    }

    private List<Tarifa> Consultar(string query, params SqlParameter[] parametros)
    {
        List<Tarifa> lista = new List<Tarifa>();
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddRange(parametros);
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                Tarifa tarifa = new Tarifa
                {
                    Id = reader.GetInt32(0),
                    PrecioDiario = reader.GetDecimal(1),
                    VigenteDesde = reader.GetDateTime(2),
                    VigenteHasta = DatosHelper.LeerFecha(reader, 3),
                    DiasDesde = reader.GetInt32(4),
                    DiasHasta = DatosHelper.LeerEntero(reader, 5),
                    TipoClienteAplica = DatosHelper.TextoATipoCliente(DatosHelper.LeerTexto(reader, 6)),
                    Tipo = new TipoEquipamiento { Id = reader.GetInt32(7), Nombre = reader.GetString(8) }
                };
                if (!reader.IsDBNull(9))
                    tarifa.TipoEvento = new TipoEvento { Id = reader.GetInt32(9), Nombre = reader.GetString(10) };
                lista.Add(tarifa);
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
