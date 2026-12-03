using Microsoft.Data.SqlClient;
using Obligatorio_Entidades;

namespace Obligatorio_AccesoDatos;

public class UsuarioDb : IUsuarioRepositorio
{
    public int Alta(Usuario usuario)
    {
        string query = "INSERT INTO usuario (nombre_usuario, contrasena, rol, id_cliente, activo) " +
                       "VALUES (@Usuario, @Contrasena, @Rol, @ClienteId, 1); " +
                       "SELECT CAST(SCOPE_IDENTITY() AS INT);";
        usuario.Id = DatosHelper.EjecutarEscalar(query,
            new SqlParameter("@Usuario", usuario.NombreUsuario),
            new SqlParameter("@Contrasena", usuario.PasswordHash),
            new SqlParameter("@Rol", DatosHelper.RolATexto(usuario.Rol)),
            new SqlParameter("@ClienteId", usuario.Cliente != null ? (object)usuario.Cliente.Id : DBNull.Value));
        return usuario.Id;
    }

    // Un cliente que se registra solo: se crean el cliente y su usuario en una sola transacción
    public int AltaConCliente(Usuario usuario, Cliente cliente)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        SqlTransaction transaccion = null;
        try
        {
            connection.Open();
            transaccion = connection.BeginTransaction();
            int clienteId = ClienteDb.Insertar(cliente, connection, transaccion);

            string query = "INSERT INTO usuario (nombre_usuario, contrasena, rol, id_cliente, activo) " +
                           "VALUES (@Usuario, @Contrasena, @Rol, @ClienteId, 1); " +
                           "SELECT CAST(SCOPE_IDENTITY() AS INT);";
            SqlCommand command = new SqlCommand(query, connection, transaccion);
            command.Parameters.AddWithValue("@Usuario", usuario.NombreUsuario);
            command.Parameters.AddWithValue("@Contrasena", usuario.PasswordHash);
            command.Parameters.AddWithValue("@Rol", DatosHelper.RolATexto(RolUsuario.Cliente));
            command.Parameters.AddWithValue("@ClienteId", clienteId);
            usuario.Id = (int)command.ExecuteScalar();

            transaccion.Commit();
            usuario.Cliente = cliente;
            return usuario.Id;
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

    public Usuario ObtenerPorNombreUsuario(string nombreUsuario)
    {
        return Consultar("WHERE nombre_usuario = @Valor", nombreUsuario);
    }

    public Usuario ObtenerPorCliente(int clienteId)
    {
        return Consultar("WHERE id_cliente = @Valor", clienteId);
    }

    public bool ExisteNombreUsuario(string nombreUsuario)
    {
        return DatosHelper.EjecutarEscalar("SELECT COUNT(*) FROM usuario WHERE nombre_usuario = @Usuario",
            new SqlParameter("@Usuario", nombreUsuario)) > 0;
    }

    private Usuario Consultar(string condicion, object valor)
    {
        Usuario usuario = null;
        int? clienteId = null;
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            SqlCommand command = new SqlCommand(
                "SELECT id_usuario, nombre_usuario, contrasena, rol, id_cliente, activo FROM usuario " + condicion, connection);
            command.Parameters.AddWithValue("@Valor", valor);
            SqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                usuario = new Usuario
                {
                    Id = reader.GetInt32(0),
                    NombreUsuario = reader.GetString(1),
                    PasswordHash = reader.GetString(2),
                    Rol = DatosHelper.TextoARol(reader.GetString(3)),
                    Activo = DatosHelper.LeerBool(reader, 5)
                };
                clienteId = DatosHelper.LeerEntero(reader, 4);
            }
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }

        if (usuario != null && clienteId.HasValue)
            usuario.Cliente = new ClienteDb().ObtenerPorId(clienteId.Value);
        return usuario;
    }
}
