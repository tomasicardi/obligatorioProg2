using Microsoft.Data.SqlClient;
using Obligatorio_Entidades;

namespace Obligatorio_AccesoDatos;

// Métodos comunes para leer columnas que pueden venir en NULL
// y para convertir los textos de la base en enum.
internal static class DatosHelper
{
    // Ejecuta un INSERT, UPDATE o DELETE de una sola consulta
    public static int EjecutarComando(string query, params SqlParameter[] parametros)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddRange(parametros);
            return command.ExecuteNonQuery();
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
    }

    // Ejecuta una consulta que devuelve un solo valor (COUNT, SUM, el Id nuevo, etc.)
    public static int EjecutarEscalar(string query, params SqlParameter[] parametros)
    {
        SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
        try
        {
            connection.Open();
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddRange(parametros);
            object resultado = command.ExecuteScalar();
            return resultado == null || resultado == DBNull.Value ? 0 : Convert.ToInt32(resultado);
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
    }

    public static string LeerTexto(SqlDataReader reader, int columna)
    {
        return reader.IsDBNull(columna) ? null : reader.GetString(columna);
    }

    public static int? LeerEntero(SqlDataReader reader, int columna)
    {
        return reader.IsDBNull(columna) ? null : reader.GetInt32(columna);
    }

    public static DateTime? LeerFecha(SqlDataReader reader, int columna)
    {
        return reader.IsDBNull(columna) ? null : reader.GetDateTime(columna);
    }

    public static decimal? LeerDecimal(SqlDataReader reader, int columna)
    {
        return reader.IsDBNull(columna) ? null : reader.GetDecimal(columna);
    }

    // En la base los booleanos se guardan como integer (0 o 1)
    public static bool LeerBool(SqlDataReader reader, int columna)
    {
        return reader.GetInt32(columna) == 1;
    }

    public static object ValorONulo(object valor)
    {
        return valor ?? DBNull.Value;
    }

    public static string TipoClienteATexto(TipoCliente? tipo)
    {
        if (tipo == null) return null;
        return tipo.Value.ToString().ToUpper();
    }

    public static TipoCliente? TextoATipoCliente(string texto)
    {
        switch (texto)
        {
            case "PARTICULAR": return TipoCliente.Particular;
            case "EMPRESA": return TipoCliente.Empresa;
            case "ORGANIZACION": return TipoCliente.Organizacion;
            default: return null;
        }
    }

    public static string RolATexto(RolUsuario rol)
    {
        return rol == RolUsuario.Administrador ? "ADMINISTRADOR" : "CLIENTE";
    }

    public static RolUsuario TextoARol(string texto)
    {
        return texto == "ADMINISTRADOR" ? RolUsuario.Administrador : RolUsuario.Cliente;
    }

    public static string TipoMantenimientoATexto(TipoMantenimiento tipo)
    {
        return tipo == TipoMantenimiento.Preventivo ? "PREVENTIVO" : "CORRECTIVO";
    }

    public static TipoMantenimiento TextoATipoMantenimiento(string texto)
    {
        return texto == "PREVENTIVO" ? TipoMantenimiento.Preventivo : TipoMantenimiento.Correctivo;
    }
}
