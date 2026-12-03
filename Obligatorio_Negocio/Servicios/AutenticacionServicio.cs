using System.Security.Cryptography;
using System.Text;
using Obligatorio_AccesoDatos;
using Obligatorio_Entidades;

namespace Obligatorio_Negocio;

public class AutenticacionServicio : IAutenticacionServicio
{
    private IUsuarioRepositorio _usuarioRepositorio;
    private IClienteRepositorio _clienteRepositorio;

    public AutenticacionServicio()
    {
        _usuarioRepositorio = new UsuarioDb();
        _clienteRepositorio = new ClienteDb();
    }

    public Usuario IniciarSesion(string usuario, string contrasena)
    {
        if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasena))
            throw new ValidacionException("Debe ingresar el usuario y la contraseña.");

        Usuario encontrado = _usuarioRepositorio.ObtenerPorNombreUsuario(usuario.Trim());

        // Mismo mensaje si no existe el usuario o si la contraseña está mal
        if (encontrado == null || encontrado.PasswordHash != Hashear(contrasena))
            throw new CredencialesInvalidasException("Usuario o contraseña incorrectos.");
        if (!encontrado.Activo)
            throw new CredencialesInvalidasException("El usuario está desactivado.");
        if (encontrado.Rol == RolUsuario.Cliente && (encontrado.Cliente == null || !encontrado.Cliente.Activo))
            throw new CredencialesInvalidasException("El cliente asociado a este usuario está desactivado.");

        return encontrado;
    }

    // El cliente se registra solo desde la pantalla de inicio: se crean el cliente y su usuario
    public int RegistrarCliente(Cliente cliente, string usuario, string contrasena)
    {
        if (cliente == null)
            throw new ValidacionException("No se recibieron los datos del cliente.");
        List<string> errores = cliente.Validar();
        if (errores.Count > 0)
            throw new ValidacionException(string.Join(Environment.NewLine, errores));
        if (_clienteRepositorio.ExisteDocumento(cliente.Identificacion, null))
            throw new ReglaNegocioException("Ya existe un cliente con ese documento/RUT.");
        if (_clienteRepositorio.ExisteEmail(cliente.Email, null))
            throw new ReglaNegocioException("Ya existe un cliente con ese email.");

        ValidarDatosDeAcceso(usuario, contrasena);

        Usuario nuevo = new Usuario
        {
            NombreUsuario = usuario.Trim(),
            PasswordHash = Hashear(contrasena),
            Rol = RolUsuario.Cliente
        };
        return _usuarioRepositorio.AltaConCliente(nuevo, cliente);
    }

    // El administrador le crea el acceso a un cliente que ya existe
    public int CrearAccesoCliente(int clienteId, string usuario, string contrasena)
    {
        Cliente cliente = _clienteRepositorio.ObtenerPorId(clienteId);
        if (cliente == null)
            throw new EntidadNoEncontradaException("No se encontró el cliente.");
        if (!cliente.Activo)
            throw new ReglaNegocioException("El cliente está desactivado.");
        if (TieneAcceso(clienteId))
            throw new ReglaNegocioException("Ese cliente ya tiene un usuario.");

        ValidarDatosDeAcceso(usuario, contrasena);

        Usuario nuevo = new Usuario
        {
            NombreUsuario = usuario.Trim(),
            PasswordHash = Hashear(contrasena),
            Rol = RolUsuario.Cliente,
            Cliente = cliente
        };
        return _usuarioRepositorio.Alta(nuevo);
    }

    public bool TieneAcceso(int clienteId)
    {
        return _usuarioRepositorio.ObtenerPorCliente(clienteId) != null;
    }

    // El administrador puede todo. El cliente solo sus solicitudes, sus contrataciones y sus pagos.
    public bool TienePermiso(RolUsuario rol, Funcionalidad funcionalidad)
    {
        if (rol == RolUsuario.Administrador)
            return true;
        return funcionalidad == Funcionalidad.Solicitudes
            || funcionalidad == Funcionalidad.Contrataciones
            || funcionalidad == Funcionalidad.Pagos;
    }

    private void ValidarDatosDeAcceso(string usuario, string contrasena)
    {
        if (string.IsNullOrWhiteSpace(usuario))
            throw new ValidacionException("El nombre de usuario es obligatorio.");
        if (usuario.Trim().Length < 4 || usuario.Trim().Length > 30)
            throw new ValidacionException("El nombre de usuario debe tener entre 4 y 30 caracteres.");
        if (string.IsNullOrEmpty(contrasena) || contrasena.Length < 6)
            throw new ValidacionException("La contraseña debe tener al menos 6 caracteres.");
        if (!contrasena.Any(char.IsDigit) || !contrasena.Any(char.IsLetter))
            throw new ValidacionException("La contraseña debe tener letras y números.");
        if (_usuarioRepositorio.ExisteNombreUsuario(usuario.Trim()))
            throw new ReglaNegocioException("Ese nombre de usuario ya está en uso.");
    }

    // La contraseña nunca se guarda: se guarda su hash SHA-256
    public static string Hashear(string texto)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
            return BitConverter.ToString(bytes).Replace("-", "");
        }
    }
}
