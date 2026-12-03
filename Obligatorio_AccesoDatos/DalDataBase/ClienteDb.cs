using Microsoft.Data.SqlClient;
using Obligatorio_Entidades;

namespace Obligatorio_AccesoDatos;

public class ClienteDb : IClienteRepositorio
{
    // Cada cliente está en la tabla cliente y en UNA de las tablas particular, empresa u organizacion
    private const string SELECT_CLIENTE =
        "SELECT c.id_cliente, c.nombre, c.telefono, c.email, c.direccion, c.activo, " +
        "p.nroDocumento, e.nroRut, o.nroRut, o.tipoOrganizacion " +
        "FROM cliente c " +
        "LEFT JOIN particular p ON p.id_cliente = c.id_cliente " +
        "LEFT JOIN empresa e ON e.id_cliente = c.id_cliente " +
        "LEFT JOIN organizacion o ON o.id_cliente = c.id_cliente ";

    public int Alta(Cliente cliente)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        SqlTransaction transaccion = null;
        try
        {
            connection.Open();
            transaccion = connection.BeginTransaction();
            int id = Insertar(cliente, connection, transaccion);
            transaccion.Commit();
            return id;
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

    // También la usa UsuarioDb cuando un cliente se registra solo
    internal static int Insertar(Cliente cliente, SqlConnection connection, SqlTransaction transaccion)
    {
        string query = "INSERT INTO cliente (nombre, telefono, email, direccion, activo) " +
                       "VALUES (@Nombre, @Telefono, @Email, @Direccion, 1); " +
                       "SELECT CAST(SCOPE_IDENTITY() AS INT);";
        SqlCommand command = new SqlCommand(query, connection, transaccion);
        command.Parameters.AddWithValue("@Nombre", cliente.Nombre);
        command.Parameters.AddWithValue("@Telefono", cliente.Telefono);
        command.Parameters.AddWithValue("@Email", cliente.Email);
        command.Parameters.AddWithValue("@Direccion", DatosHelper.ValorONulo(cliente.Direccion));
        int id = (int)command.ExecuteScalar();

        SqlCommand subtipo = CrearComandoSubtipo(cliente, id, false, connection, transaccion);
        subtipo.ExecuteNonQuery();

        cliente.Id = id;
        cliente.Activo = true;
        return id;
    }

    public void Modificar(Cliente cliente)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        SqlTransaction transaccion = null;
        try
        {
            connection.Open();
            transaccion = connection.BeginTransaction();
            string query = "UPDATE cliente SET nombre = @Nombre, telefono = @Telefono, email = @Email, " +
                           "direccion = @Direccion, activo = @Activo WHERE id_cliente = @Id";
            SqlCommand command = new SqlCommand(query, connection, transaccion);
            command.Parameters.AddWithValue("@Nombre", cliente.Nombre);
            command.Parameters.AddWithValue("@Telefono", cliente.Telefono);
            command.Parameters.AddWithValue("@Email", cliente.Email);
            command.Parameters.AddWithValue("@Direccion", DatosHelper.ValorONulo(cliente.Direccion));
            command.Parameters.AddWithValue("@Activo", cliente.Activo ? 1 : 0);
            command.Parameters.AddWithValue("@Id", cliente.Id);
            command.ExecuteNonQuery();

            SqlCommand subtipo = CrearComandoSubtipo(cliente, cliente.Id, true, connection, transaccion);
            subtipo.ExecuteNonQuery();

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

    public Cliente ObtenerPorId(int id)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            SqlCommand command = new SqlCommand(SELECT_CLIENTE + "WHERE c.id_cliente = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            SqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
                return LeerCliente(reader);
            return null;
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
    }

    public List<Cliente> ObtenerTodos()
    {
        return Consultar(SELECT_CLIENTE + "ORDER BY c.nombre", null);
    }

    public Cliente BuscarPorDocumento(string documentoORut)
    {
        List<Cliente> clientes = Consultar(
            SELECT_CLIENTE + "WHERE p.nroDocumento = @Texto OR e.nroRut = @Texto OR o.nroRut = @Texto",
            documentoORut);
        return clientes.FirstOrDefault();
    }

    public List<Cliente> BuscarPorNombre(string nombre)
    {
        return Consultar(
            SELECT_CLIENTE +
            "WHERE c.nombre LIKE @Texto OR p.nroDocumento LIKE @Texto OR e.nroRut LIKE @Texto OR o.nroRut LIKE @Texto " +
            "ORDER BY c.nombre",
            "%" + nombre + "%");
    }

    public bool ExisteDocumento(string documentoORut, int? excluirId)
    {
        string query = "SELECT (SELECT COUNT(*) FROM particular WHERE nroDocumento = @Doc AND id_cliente <> @Id) + " +
                       "(SELECT COUNT(*) FROM empresa WHERE nroRut = @Doc AND id_cliente <> @Id) + " +
                       "(SELECT COUNT(*) FROM organizacion WHERE nroRut = @Doc AND id_cliente <> @Id)";
        return Contar(query, "@Doc", documentoORut, excluirId) > 0;
    }

    public bool ExisteEmail(string email, int? excluirId)
    {
        string query = "SELECT COUNT(*) FROM cliente WHERE email = @Email AND id_cliente <> @Id";
        return Contar(query, "@Email", email, excluirId) > 0;
    }

    public void Desactivar(int id)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            SqlCommand command = new SqlCommand("UPDATE cliente SET activo = 0 WHERE id_cliente = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            command.ExecuteNonQuery();
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
    }

    // ---------------- Métodos auxiliares ----------------

    private static SqlCommand CrearComandoSubtipo(Cliente cliente, int id, bool esModificacion,
                                                  SqlConnection connection, SqlTransaction transaccion)
    {
        string query;
        SqlCommand command = new SqlCommand();
        command.Connection = connection;
        command.Transaction = transaccion;
        command.Parameters.AddWithValue("@Id", id);

        if (cliente is Particular particular)
        {
            query = esModificacion
                ? "UPDATE particular SET nroDocumento = @Doc WHERE id_cliente = @Id"
                : "INSERT INTO particular (id_cliente, nroDocumento) VALUES (@Id, @Doc)";
            command.Parameters.AddWithValue("@Doc", particular.Documento);
        }
        else if (cliente is Empresa empresa)
        {
            query = esModificacion
                ? "UPDATE empresa SET nroRut = @Rut WHERE id_cliente = @Id"
                : "INSERT INTO empresa (id_cliente, nroRut) VALUES (@Id, @Rut)";
            command.Parameters.AddWithValue("@Rut", empresa.Rut);
        }
        else
        {
            Organizacion organizacion = (Organizacion)cliente;
            query = esModificacion
                ? "UPDATE organizacion SET nroRut = @Rut, tipoOrganizacion = @TipoOrg WHERE id_cliente = @Id"
                : "INSERT INTO organizacion (id_cliente, nroRut, tipoOrganizacion) VALUES (@Id, @Rut, @TipoOrg)";
            command.Parameters.AddWithValue("@Rut", organizacion.Rut);
            command.Parameters.AddWithValue("@TipoOrg", organizacion.TipoOrganizacion);
        }
        command.CommandText = query;
        return command;
    }

    private List<Cliente> Consultar(string query, string texto)
    {
        List<Cliente> clientes = new List<Cliente>();
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            SqlCommand command = new SqlCommand(query, connection);
            if (texto != null)
                command.Parameters.AddWithValue("@Texto", texto);
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                clientes.Add(LeerCliente(reader));
            }
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
        return clientes;
    }

    private int Contar(string query, string nombreParametro, string valor, int? excluirId)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue(nombreParametro, valor);
            command.Parameters.AddWithValue("@Id", excluirId ?? 0);
            return (int)command.ExecuteScalar();
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
    }

    // Crea Particular, Empresa u Organizacion según en qué tabla está el cliente
    private static Cliente LeerCliente(SqlDataReader reader)
    {
        Cliente cliente;
        if (!reader.IsDBNull(6))
            cliente = new Particular { Documento = reader.GetString(6) };
        else if (!reader.IsDBNull(7))
            cliente = new Empresa { Rut = reader.GetString(7) };
        else
            cliente = new Organizacion
            {
                Rut = DatosHelper.LeerTexto(reader, 8),
                TipoOrganizacion = DatosHelper.LeerTexto(reader, 9)
            };

        cliente.Id = reader.GetInt32(0);
        cliente.Nombre = reader.GetString(1);
        cliente.Telefono = reader.GetString(2);
        cliente.Email = reader.GetString(3);
        cliente.Direccion = DatosHelper.LeerTexto(reader, 4);
        cliente.Activo = DatosHelper.LeerBool(reader, 5);
        return cliente;
    }
}
