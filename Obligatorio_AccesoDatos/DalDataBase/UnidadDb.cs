using Microsoft.Data.SqlClient;
using Obligatorio_Entidades;

namespace Obligatorio_AccesoDatos;

public class UnidadDb : IUnidadRepositorio
{
    private const string SELECT_UNIDAD =
        "SELECT e.id_equipo, e.codigo_serie, e.marca, e.modelo, e.id_estado, " +
        "t.id_tipo_equipo, t.nombre, t.individualizable, d.id_deposito, d.nombre " +
        "FROM equipo e " +
        "JOIN tipo_equipo t ON t.id_tipo_equipo = e.id_tipo_equipo " +
        "JOIN deposito d ON d.id_deposito = e.id_deposito ";

    // Una unidad está ocupada si tiene una asignación vigente en una contratación aceptada,
    // todavía sin devolver y que se superpone con el período
    internal const string CONDICION_ASIGNADA_EN_PERIODO =
        "EXISTS (SELECT 1 FROM asignacion a " +
        "JOIN contratacion c ON c.id_contratacion = a.id_contratacion " +
        "JOIN solicitud s ON s.id_solicitud = c.id_solicitud " +
        "WHERE a.id_equipo = e.id_equipo AND a.vigente = 1 AND s.id_estado_solicitud = 2 " +
        "AND c.fecha_inicio <= @Hasta AND c.fecha_fin >= @Desde " +
        "AND NOT EXISTS (SELECT 1 FROM devolucion dv WHERE dv.id_contratacion = c.id_contratacion))";

    public int Alta(Unidad unidad)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        SqlTransaction transaccion = null;
        try
        {
            connection.Open();
            transaccion = connection.BeginTransaction();
            string query = "INSERT INTO equipo (codigo_serie, marca, modelo, id_tipo_equipo, id_deposito, id_estado) " +
                           "VALUES (@Codigo, @Marca, @Modelo, @TipoId, @DepositoId, @Estado); " +
                           "SELECT CAST(SCOPE_IDENTITY() AS INT);";
            SqlCommand command = new SqlCommand(query, connection, transaccion);
            command.Parameters.AddWithValue("@Codigo", unidad.CodigoSerie);
            command.Parameters.AddWithValue("@Marca", DatosHelper.ValorONulo(unidad.Marca));
            command.Parameters.AddWithValue("@Modelo", DatosHelper.ValorONulo(unidad.Modelo));
            command.Parameters.AddWithValue("@TipoId", unidad.Tipo.Id);
            command.Parameters.AddWithValue("@DepositoId", unidad.Deposito.Id);
            command.Parameters.AddWithValue("@Estado", (int)unidad.Estado);
            unidad.Id = (int)command.ExecuteScalar();

            GuardarValores(unidad, connection, transaccion);
            transaccion.Commit();
            return unidad.Id;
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

    // El estado no se cambia acá, se cambia con CambiarEstado
    public void Modificar(Unidad unidad)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        SqlTransaction transaccion = null;
        try
        {
            connection.Open();
            transaccion = connection.BeginTransaction();
            string query = "UPDATE equipo SET codigo_serie = @Codigo, marca = @Marca, modelo = @Modelo, " +
                           "id_tipo_equipo = @TipoId, id_deposito = @DepositoId WHERE id_equipo = @Id";
            SqlCommand command = new SqlCommand(query, connection, transaccion);
            command.Parameters.AddWithValue("@Codigo", unidad.CodigoSerie);
            command.Parameters.AddWithValue("@Marca", DatosHelper.ValorONulo(unidad.Marca));
            command.Parameters.AddWithValue("@Modelo", DatosHelper.ValorONulo(unidad.Modelo));
            command.Parameters.AddWithValue("@TipoId", unidad.Tipo.Id);
            command.Parameters.AddWithValue("@DepositoId", unidad.Deposito.Id);
            command.Parameters.AddWithValue("@Id", unidad.Id);
            command.ExecuteNonQuery();

            GuardarValores(unidad, connection, transaccion);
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

    public Unidad ObtenerPorId(int id)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            SqlCommand command = new SqlCommand(SELECT_UNIDAD + "WHERE e.id_equipo = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            SqlDataReader reader = command.ExecuteReader();
            if (!reader.Read())
                return null;
            Unidad unidad = LeerUnidad(reader);
            reader.Close();

            string queryValores = "SELECT c.id_caracteristica, c.nombre, c.unidad, ec.valor " +
                                  "FROM equipo_caracteristica ec " +
                                  "JOIN caracteristica c ON c.id_caracteristica = ec.id_caracteristica " +
                                  "WHERE ec.id_equipo = @Id ORDER BY c.nombre";
            SqlCommand comandoValores = new SqlCommand(queryValores, connection);
            comandoValores.Parameters.AddWithValue("@Id", id);
            SqlDataReader lectorValores = comandoValores.ExecuteReader();
            while (lectorValores.Read())
            {
                unidad.Valores.Add(new ValorCaracteristica
                {
                    Caracteristica = new Caracteristica
                    {
                        Id = lectorValores.GetInt32(0),
                        Nombre = lectorValores.GetString(1),
                        Unidad = DatosHelper.LeerTexto(lectorValores, 2)
                    },
                    Valor = lectorValores.GetString(3)
                });
            }
            return unidad;
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
    }

    public List<Unidad> ObtenerTodos()
    {
        return Buscar(null, null, null);
    }

    // Los filtros que vienen en null no se aplican
    public List<Unidad> Buscar(int? tipoId, int? depositoId, EstadoUnidad? estado)
    {
        string query = SELECT_UNIDAD +
                       "WHERE (@TipoId IS NULL OR e.id_tipo_equipo = @TipoId) " +
                       "AND (@DepositoId IS NULL OR e.id_deposito = @DepositoId) " +
                       "AND (@Estado IS NULL OR e.id_estado = @Estado) " +
                       "ORDER BY t.nombre, e.codigo_serie";
        return Consultar(query,
            new SqlParameter("@TipoId", DatosHelper.ValorONulo(tipoId)),
            new SqlParameter("@DepositoId", DatosHelper.ValorONulo(depositoId)),
            new SqlParameter("@Estado", estado.HasValue ? (object)(int)estado.Value : DBNull.Value));
    }

    // Unidades disponibles que no están asignadas a otra contratación en ese período
    public List<Unidad> ObtenerLibresEnPeriodo(int tipoId, DateTime desde, DateTime hasta)
    {
        string query = SELECT_UNIDAD +
                       "WHERE e.id_tipo_equipo = @TipoId AND e.id_estado = 1 " +
                       "AND NOT " + CONDICION_ASIGNADA_EN_PERIODO + " " +
                       "ORDER BY d.nombre, e.codigo_serie";
        return Consultar(query,
            new SqlParameter("@TipoId", tipoId),
            new SqlParameter("@Desde", desde.Date),
            new SqlParameter("@Hasta", hasta.Date));
    }

    // Unidades que se pueden alquilar: todas menos las que están en mantenimiento o fuera de servicio
    public int ContarOperativas(int tipoId)
    {
        return DatosHelper.EjecutarEscalar(
            "SELECT COUNT(*) FROM equipo WHERE id_tipo_equipo = @TipoId AND id_estado NOT IN (5, 6)",
            new SqlParameter("@TipoId", tipoId));
    }

    public bool ExisteCodigoSerie(string codigoSerie, int? excluirId)
    {
        return DatosHelper.EjecutarEscalar(
            "SELECT COUNT(*) FROM equipo WHERE codigo_serie = @Codigo AND id_equipo <> @Id",
            new SqlParameter("@Codigo", codigoSerie),
            new SqlParameter("@Id", excluirId ?? 0)) > 0;
    }

    public void CambiarEstado(int unidadId, EstadoUnidad nuevo)
    {
        DatosHelper.EjecutarComando("UPDATE equipo SET id_estado = @Estado WHERE id_equipo = @Id",
            new SqlParameter("@Estado", (int)nuevo),
            new SqlParameter("@Id", unidadId));
    }

    // ---------------- Métodos auxiliares ----------------

    private void GuardarValores(Unidad unidad, SqlConnection connection, SqlTransaction transaccion)
    {
        SqlCommand borrar = new SqlCommand("DELETE FROM equipo_caracteristica WHERE id_equipo = @Id", connection, transaccion);
        borrar.Parameters.AddWithValue("@Id", unidad.Id);
        borrar.ExecuteNonQuery();

        foreach (ValorCaracteristica valor in unidad.Valores)
        {
            SqlCommand insertar = new SqlCommand(
                "INSERT INTO equipo_caracteristica (id_equipo, id_caracteristica, valor) VALUES (@Id, @CarId, @Valor)",
                connection, transaccion);
            insertar.Parameters.AddWithValue("@Id", unidad.Id);
            insertar.Parameters.AddWithValue("@CarId", valor.Caracteristica.Id);
            insertar.Parameters.AddWithValue("@Valor", valor.Valor);
            insertar.ExecuteNonQuery();
        }
    }

    private List<Unidad> Consultar(string query, params SqlParameter[] parametros)
    {
        List<Unidad> unidades = new List<Unidad>();
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddRange(parametros);
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                unidades.Add(LeerUnidad(reader));
            }
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
        return unidades;
    }

    internal static Unidad LeerUnidad(SqlDataReader reader)
    {
        return new Unidad
        {
            Id = reader.GetInt32(0),
            CodigoSerie = reader.GetString(1),
            Marca = DatosHelper.LeerTexto(reader, 2),
            Modelo = DatosHelper.LeerTexto(reader, 3),
            Estado = (EstadoUnidad)reader.GetInt32(4),
            Tipo = new TipoEquipamiento
            {
                Id = reader.GetInt32(5),
                Nombre = reader.GetString(6),
                Individualizable = DatosHelper.LeerBool(reader, 7)
            },
            Deposito = new Deposito
            {
                Id = reader.GetInt32(8),
                Nombre = reader.GetString(9)
            }
        };
    }
}
