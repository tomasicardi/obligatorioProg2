using Obligatorio_AccesoDatos;
using Obligatorio_Entidades;

namespace Obligatorio_Negocio;

// CU17, CU18 y CU29
public class ContratacionServicio : IContratacionServicio
{
    private IContratacionRepositorio _repositorio;
    private IMantenimientoRepositorio _mantenimientoRepositorio;
    private IDisponibilidadServicio _disponibilidadServicio;

    public ContratacionServicio()
    {
        _repositorio = new ContratacionDb();
        _mantenimientoRepositorio = new MantenimientoDb();
        _disponibilidadServicio = new DisponibilidadServicio();
    }

    public Contratacion ObtenerPorId(int id)
    {
        Contratacion contratacion = _repositorio.ObtenerPorId(id);
        if (contratacion == null)
            throw new EntidadNoEncontradaException("No se encontró la contratación.");
        return contratacion;
    }

    public List<Contratacion> Buscar(int? clienteId)
    {
        return _repositorio.Buscar(clienteId);
    }

    public List<Unidad> ObtenerUnidadesLibres(int contratacionId, int tipoId)
    {
        Contratacion contratacion = ObtenerPorId(contratacionId);
        return _disponibilidadServicio.ObtenerUnidadesLibres(tipoId, contratacion.FechaDesde, contratacion.FechaHasta);
    }

    // CU17: se eligen las unidades concretas de un tipo individualizable
    public void AsignarUnidades(int contratacionId, int tipoId, List<int> unidadIds)
    {
        Contratacion contratacion = ObtenerPorId(contratacionId);
        ValidarQueSePuedePreparar(contratacion);

        ItemContratacion item = contratacion.Items.FirstOrDefault(i => i.Tipo.Id == tipoId);
        if (item == null)
            throw new ReglaNegocioException("Ese tipo de equipamiento no forma parte de la contratación.");
        if (!item.Tipo.Individualizable)
            throw new ReglaNegocioException("Ese tipo se maneja por cantidad: no se asignan unidades.");
        if (unidadIds == null || unidadIds.Count == 0)
            throw new ValidacionException("Debe seleccionar al menos una unidad.");

        List<int> ids = unidadIds.Distinct().ToList();
        if (ids.Count > item.CantidadPendiente)
            throw new ReglaNegocioException($"Solo faltan asignar {item.CantidadPendiente} unidades de {item.Tipo.Nombre}.");

        List<Unidad> libres = _disponibilidadServicio.ObtenerUnidadesLibres(tipoId, contratacion.FechaDesde, contratacion.FechaHasta);
        foreach (int id in ids)
        {
            if (!libres.Any(u => u.Id == id))
                throw new ReglaNegocioException("Una de las unidades elegidas ya no está libre para esas fechas.");
            ValidarQueNoSeAsignoHoy(contratacion, id);
        }

        _repositorio.AsignarUnidades(contratacionId, ids, DateTime.Today);
    }

    // Las unidades asignadas pasan de Reservado a En preparación
    public void IniciarPreparacion(int contratacionId)
    {
        Contratacion contratacion = ObtenerPorId(contratacionId);
        ValidarQueSePuedePreparar(contratacion);

        List<Asignacion> asignaciones = contratacion.AsignacionesVigentes();
        if (asignaciones.Count == 0)
            throw new ReglaNegocioException("La contratación todavía no tiene unidades asignadas.");
        if (asignaciones.All(a => a.Unidad.Estado == EstadoUnidad.EnPreparacion))
            throw new EstadoInvalidoException("Las unidades ya están en preparación.");

        _repositorio.CambiarEstadoUnidadesAsignadas(contratacionId, EstadoUnidad.EnPreparacion);
    }

    // CU18: la unidad con problemas se reemplaza por otra libre del mismo tipo
    public void SustituirUnidad(int contratacionId, int unidadAnteriorId, int unidadNuevaId, string motivo,
                                EstadoUnidad estadoUnidadAnterior)
    {
        Contratacion contratacion = ObtenerPorId(contratacionId);
        ValidarQueSePuedePreparar(contratacion);

        Asignacion anterior = contratacion.AsignacionesVigentes().FirstOrDefault(a => a.Unidad.Id == unidadAnteriorId);
        if (anterior == null)
            throw new ReglaNegocioException("La unidad a sustituir no está asignada a esta contratación.");
        if (string.IsNullOrWhiteSpace(motivo))
            throw new ValidacionException("El motivo de la sustitución es obligatorio.");
        if (motivo.Length > 100)
            throw new ValidacionException("El motivo no puede superar los 100 caracteres.");
        if (estadoUnidadAnterior != EstadoUnidad.Disponible
            && estadoUnidadAnterior != EstadoUnidad.EnMantenimiento
            && estadoUnidadAnterior != EstadoUnidad.FueraDeServicio)
            throw new ValidacionException("La unidad que se saca solo puede quedar Disponible, En mantenimiento o Fuera de servicio.");
        if (unidadNuevaId == unidadAnteriorId)
            throw new ValidacionException("La unidad nueva tiene que ser distinta de la anterior.");

        List<Unidad> libres = _disponibilidadServicio.ObtenerUnidadesLibres(anterior.Unidad.Tipo.Id,
                                                                            contratacion.FechaDesde, contratacion.FechaHasta);
        Unidad nueva = libres.FirstOrDefault(u => u.Id == unidadNuevaId);
        if (nueva == null)
            throw new ReglaNegocioException("La unidad nueva no está libre para esas fechas o no es del mismo tipo.");
        ValidarQueNoSeAsignoHoy(contratacion, unidadNuevaId);

        _repositorio.SustituirUnidad(contratacionId, unidadAnteriorId, unidadNuevaId, motivo.Trim(),
                                     estadoUnidadAnterior, DateTime.Today);

        // Si la unidad que se sacó queda en mantenimiento, se le abre un mantenimiento correctivo
        if (estadoUnidadAnterior == EstadoUnidad.EnMantenimiento)
        {
            _mantenimientoRepositorio.Alta(new Mantenimiento
            {
                Unidad = anterior.Unidad,
                Tipo = TipoMantenimiento.Correctivo,
                FechaInicio = DateTime.Today,
                Motivo = Recortar("Sustituida en preparación: " + motivo.Trim(), 100)
            });
        }
    }

    // CU29: solo se entrega si todas las unidades individualizadas ya están asignadas
    public void RegistrarEntrega(int contratacionId, Entrega entrega)
    {
        Contratacion contratacion = ObtenerPorId(contratacionId);
        ValidarQueSePuedePreparar(contratacion);

        if (entrega == null || entrega.Modalidad == null)
            throw new ValidacionException("Debe seleccionar la modalidad de entrega.");
        if (entrega.Observaciones != null && entrega.Observaciones.Length > 200)
            throw new ValidacionException("Las observaciones no pueden superar los 200 caracteres.");

        List<ItemContratacion> pendientes = contratacion.Items.Where(i => i.CantidadPendiente > 0).ToList();
        if (pendientes.Count > 0)
        {
            string detalle = string.Join(", ", pendientes.Select(i => $"{i.Tipo.Nombre} ({i.CantidadPendiente})"));
            throw new ReglaNegocioException("Faltan asignar unidades antes de entregar: " + detalle + ".");
        }

        _repositorio.RegistrarEntrega(contratacionId, entrega);
    }

    private void ValidarQueSePuedePreparar(Contratacion contratacion)
    {
        if (contratacion.Estado == EstadoContratacion.Cancelada)
            throw new EstadoInvalidoException("La contratación está cancelada.");
        if (contratacion.Entrega != null)
            throw new EstadoInvalidoException("El equipamiento de esta contratación ya fue entregado.");
    }

    // La tabla asignacion no permite asignar la misma unidad dos veces el mismo día a la misma contratación
    private void ValidarQueNoSeAsignoHoy(Contratacion contratacion, int unidadId)
    {
        bool yaAsignadaHoy = contratacion.Items.SelectMany(i => i.Asignaciones)
            .Any(a => a.Unidad.Id == unidadId && a.Fecha.Date == DateTime.Today);
        if (yaAsignadaHoy)
            throw new ReglaNegocioException("Esa unidad ya fue asignada hoy a esta contratación. Elija otra.");
    }

    private static string Recortar(string texto, int largo)
    {
        return texto.Length <= largo ? texto : texto.Substring(0, largo);
    }
}
