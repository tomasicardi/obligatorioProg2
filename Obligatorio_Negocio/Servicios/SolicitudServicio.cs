using Obligatorio_AccesoDatos;
using Obligatorio_Entidades;

namespace Obligatorio_Negocio;

// CU10, CU11, CU13, CU14, CU15 y CU16
public class SolicitudServicio : ISolicitudServicio
{
    private ISolicitudRepositorio _repositorio;
    private IClienteRepositorio _clienteRepositorio;
    private ITipoEquipamientoRepositorio _tipoRepositorio;
    private IContratacionRepositorio _contratacionRepositorio;
    private IDisponibilidadServicio _disponibilidadServicio;
    private ITarifaServicio _tarifaServicio;

    public SolicitudServicio()
    {
        _repositorio = new SolicitudDb();
        _clienteRepositorio = new ClienteDb();
        _tipoRepositorio = new TipoEquipamientoDb();
        _contratacionRepositorio = new ContratacionDb();
        _disponibilidadServicio = new DisponibilidadServicio();
        _tarifaServicio = new TarifaServicio();
    }

    public int Registrar(Solicitud solicitud)
    {
        if (solicitud == null)
            throw new ValidacionException("No se recibieron los datos de la solicitud.");
        solicitud.FechaSolicitud = DateTime.Today;
        solicitud.Estado = EstadoSolicitud.Pendiente;
        Validar(solicitud);

        solicitud.Id = _repositorio.Alta(solicitud);
        return solicitud.Id;
    }

    // Al modificarla pasa a estado Modificada y se vuelve a verificar la disponibilidad (solo informa)
    public ResultadoDisponibilidad Modificar(Solicitud solicitud)
    {
        Solicitud anterior = ObtenerPorId(solicitud.Id);
        if (!anterior.PuedeModificarse)
            throw new EstadoInvalidoException($"No se puede modificar una solicitud en estado {anterior.Estado}.");

        solicitud.FechaSolicitud = anterior.FechaSolicitud;
        solicitud.Estado = EstadoSolicitud.Modificada;
        Validar(solicitud);

        _repositorio.Modificar(solicitud);
        return _disponibilidadServicio.Verificar(solicitud.Items, solicitud.FechaEvento, solicitud.FechaEvento);
    }

    public Solicitud ObtenerPorId(int id)
    {
        Solicitud solicitud = _repositorio.ObtenerPorId(id);
        if (solicitud == null)
            throw new EntidadNoEncontradaException("No se encontró la solicitud.");
        return solicitud;
    }

    public List<Solicitud> Buscar(int? clienteId, EstadoSolicitud? estado)
    {
        return _repositorio.Buscar(clienteId, estado);
    }

    // Verifica disponibilidad, fija la tarifa vigente de cada ítem y genera la contratación
    public Contratacion Aceptar(int solicitudId, DateTime desde, DateTime hasta)
    {
        Solicitud solicitud = ObtenerPorId(solicitudId);
        if (!solicitud.PuedePasarA(EstadoSolicitud.Aceptada))
            throw new EstadoInvalidoException($"No se puede aceptar una solicitud en estado {solicitud.Estado}.");

        if (hasta.Date < desde.Date)
            throw new ValidacionException("La fecha hasta no puede ser anterior a la fecha desde.");
        if (desde.Date < DateTime.Today)
            throw new ValidacionException("El alquiler no puede empezar en una fecha pasada.");
        if (solicitud.FechaEvento.Date < desde.Date || solicitud.FechaEvento.Date > hasta.Date)
            throw new ValidacionException("El período del alquiler tiene que incluir la fecha del evento.");
        if (!solicitud.Cliente.Activo)
            throw new ReglaNegocioException("El cliente está desactivado.");

        ResultadoDisponibilidad disponibilidad = _disponibilidadServicio.Verificar(solicitud.Items, desde, hasta);
        if (!disponibilidad.Disponible)
            throw new DisponibilidadInsuficienteException(
                "No hay disponibilidad suficiente para esas fechas:" + Environment.NewLine + disponibilidad.ObtenerFaltantes());

        Contratacion contratacion = new Contratacion
        {
            Solicitud = solicitud,
            FechaContratacion = DateTime.Today,
            FechaDesde = desde.Date,
            FechaHasta = hasta.Date
        };

        foreach (ItemSolicitud item in solicitud.Items)
        {
            Tarifa tarifa = _tarifaServicio.ObtenerVigente(item.Tipo.Id, solicitud.Cliente, solicitud.TipoEvento,
                                                           contratacion.Dias, DateTime.Today);
            if (tarifa == null)
                throw new ReglaNegocioException($"No hay una tarifa vigente para {item.Tipo.Nombre} que se pueda aplicar a este alquiler.");

            contratacion.Items.Add(new ItemContratacion
            {
                Tipo = item.Tipo,
                Cantidad = item.Cantidad,
                Tarifa = tarifa
            });
        }

        int id = _contratacionRepositorio.Crear(contratacion);
        return _contratacionRepositorio.ObtenerPorId(id);
    }

    public void Rechazar(int solicitudId)
    {
        Solicitud solicitud = ObtenerPorId(solicitudId);
        if (!solicitud.PuedePasarA(EstadoSolicitud.Rechazada))
            throw new EstadoInvalidoException($"No se puede rechazar una solicitud en estado {solicitud.Estado}.");
        _repositorio.CambiarEstado(solicitudId, EstadoSolicitud.Rechazada);
    }

    // Si ya fue aceptada, también se cancela la contratación y se liberan las unidades reservadas
    public void Cancelar(int solicitudId)
    {
        Solicitud solicitud = ObtenerPorId(solicitudId);
        if (!solicitud.PuedePasarA(EstadoSolicitud.Cancelada))
            throw new EstadoInvalidoException($"No se puede cancelar una solicitud en estado {solicitud.Estado}.");

        if (solicitud.Estado == EstadoSolicitud.Aceptada)
        {
            Contratacion contratacion = _contratacionRepositorio.ObtenerPorSolicitud(solicitudId);
            if (contratacion != null)
            {
                if (contratacion.Entrega != null)
                    throw new ReglaNegocioException("No se puede cancelar: el equipamiento ya fue entregado.");
                _contratacionRepositorio.Cancelar(contratacion.Id);
                return;
            }
        }
        _repositorio.CambiarEstado(solicitudId, EstadoSolicitud.Cancelada);
    }

    private void Validar(Solicitud solicitud)
    {
        List<string> errores = solicitud.Validar();
        if (errores.Count > 0)
            throw new ValidacionException(string.Join(Environment.NewLine, errores));

        Cliente cliente = _clienteRepositorio.ObtenerPorId(solicitud.Cliente.Id);
        if (cliente == null || !cliente.Activo)
            throw new ReglaNegocioException("El cliente no existe o está desactivado.");

        foreach (ItemSolicitud item in solicitud.Items)
        {
            TipoEquipamiento tipo = _tipoRepositorio.ObtenerPorId(item.Tipo.Id);
            if (tipo == null || !tipo.Activo)
                throw new ReglaNegocioException($"El tipo de equipamiento {item.Tipo.Nombre} no existe o está dado de baja.");
        }
    }
}
