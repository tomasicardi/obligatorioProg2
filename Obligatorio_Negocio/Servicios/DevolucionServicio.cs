using Obligatorio_AccesoDatos;
using Obligatorio_Entidades;

namespace Obligatorio_Negocio;

// CU19 y CU20
// Cada unidad devuelta sin problemas vuelve a Disponible. Según la incidencia:
//   Daño o Requiere mantenimiento -> En mantenimiento (y se abre un mantenimiento correctivo)
//   Faltante                      -> Fuera de servicio
// En los elementos por cantidad, los daños y faltantes se descuentan del stock.
// Si la incidencia tiene un cargo, queda asociado a la contratación.
public class DevolucionServicio : IDevolucionServicio
{
    private IDevolucionRepositorio _repositorio;
    private IContratacionRepositorio _contratacionRepositorio;
    private IStockRepositorio _stockRepositorio;

    public DevolucionServicio()
    {
        _repositorio = new DevolucionDb();
        _contratacionRepositorio = new ContratacionDb();
        _stockRepositorio = new StockDb();
    }

    public int Registrar(int contratacionId, Devolucion devolucion)
    {
        Contratacion contratacion = _contratacionRepositorio.ObtenerPorId(contratacionId);
        if (contratacion == null)
            throw new EntidadNoEncontradaException("No se encontró la contratación.");
        if (contratacion.Estado != EstadoContratacion.Entregada)
            throw new EstadoInvalidoException("Solo se puede registrar la devolución de una contratación entregada y todavía no devuelta.");

        ValidarDatos(contratacion, devolucion);

        Dictionary<int, EstadoUnidad> estados = new Dictionary<int, EstadoUnidad>();
        foreach (Asignacion asignacion in contratacion.AsignacionesVigentes())
        {
            estados[asignacion.Unidad.Id] = EstadoUnidad.Disponible;
        }

        Dictionary<int, int> cantidadPorTipo = new Dictionary<int, int>();
        List<StockDeposito> descuentos = new List<StockDeposito>();

        foreach (Incidencia incidencia in devolucion.Incidencias)
        {
            if (incidencia.TipoIncidencia == null)
                throw new ValidacionException("Cada incidencia debe tener un tipo.");
            if (incidencia.Descripcion != null && incidencia.Descripcion.Length > 200)
                throw new ValidacionException("La descripción de la incidencia no puede superar los 200 caracteres.");

            if (incidencia.Unidad != null)
                ProcesarIncidenciaDeUnidad(contratacion, devolucion, incidencia, estados);
            else
                ProcesarIncidenciaPorCantidad(contratacion, incidencia, cantidadPorTipo, descuentos);

            ValidarCargo(incidencia);
        }

        return _repositorio.Registrar(contratacionId, devolucion, estados, descuentos);
    }

    private void ValidarDatos(Contratacion contratacion, Devolucion devolucion)
    {
        if (devolucion == null)
            throw new ValidacionException("No se recibieron los datos de la devolución.");
        if (devolucion.Modalidad == null)
            throw new ValidacionException("Debe seleccionar la modalidad de devolución.");
        if (devolucion.Fecha < contratacion.Entrega.Fecha)
            throw new ValidacionException("La devolución no puede ser anterior a la entrega.");
        if (devolucion.Fecha > DateTime.Now.AddMinutes(5))
            throw new ValidacionException("La fecha de devolución no puede ser futura.");
        if (devolucion.Observaciones != null && devolucion.Observaciones.Length > 200)
            throw new ValidacionException("Las observaciones no pueden superar los 200 caracteres.");
    }

    private void ProcesarIncidenciaDeUnidad(Contratacion contratacion, Devolucion devolucion, Incidencia incidencia,
                                            Dictionary<int, EstadoUnidad> estados)
    {
        Asignacion asignacion = contratacion.AsignacionesVigentes().FirstOrDefault(a => a.Unidad.Id == incidencia.Unidad.Id);
        if (asignacion == null)
            throw new ReglaNegocioException("La unidad de la incidencia no pertenece a esta contratación.");
        if (devolucion.Incidencias.Count(i => i.Unidad != null && i.Unidad.Id == incidencia.Unidad.Id) > 1)
            throw new ReglaNegocioException($"La unidad {asignacion.Unidad.CodigoSerie} tiene más de una incidencia. Registre solo una por unidad.");

        incidencia.Unidad = asignacion.Unidad;
        incidencia.Tipo = asignacion.Unidad.Tipo;
        incidencia.Cantidad = 1;

        int tipoIncidencia = incidencia.TipoIncidencia.Id;
        if (tipoIncidencia == TipoIncidencia.DANIO || tipoIncidencia == TipoIncidencia.REQUIERE_MANTENIMIENTO)
        {
            estados[asignacion.Unidad.Id] = EstadoUnidad.EnMantenimiento;
            string motivo = $"{incidencia.TipoIncidencia.Nombre} en devolución";
            if (!string.IsNullOrWhiteSpace(incidencia.Descripcion))
                motivo += ": " + incidencia.Descripcion.Trim();
            incidencia.Mantenimiento = new Mantenimiento
            {
                Unidad = asignacion.Unidad,
                Tipo = TipoMantenimiento.Correctivo,
                FechaInicio = devolucion.Fecha.Date,
                Motivo = motivo.Length <= 100 ? motivo : motivo.Substring(0, 100)
            };
        }
        else if (tipoIncidencia == TipoIncidencia.FALTANTE)
        {
            estados[asignacion.Unidad.Id] = EstadoUnidad.FueraDeServicio;
        }
    }

    private void ProcesarIncidenciaPorCantidad(Contratacion contratacion, Incidencia incidencia,
                                               Dictionary<int, int> cantidadPorTipo, List<StockDeposito> descuentos)
    {
        if (incidencia.Tipo == null)
            throw new ValidacionException("Cada incidencia debe indicar la unidad o el tipo de equipamiento.");

        ItemContratacion item = contratacion.Items.FirstOrDefault(i => i.Tipo.Id == incidencia.Tipo.Id);
        if (item == null)
            throw new ReglaNegocioException($"{incidencia.Tipo.Nombre} no forma parte de la contratación.");
        if (item.Tipo.Individualizable)
            throw new ReglaNegocioException($"{item.Tipo.Nombre} es individualizable: la incidencia se registra sobre la unidad.");
        if (incidencia.TipoIncidencia.Id == TipoIncidencia.REQUIERE_MANTENIMIENTO)
            throw new ReglaNegocioException("'Requiere mantenimiento' solo se usa para equipos individualizados.");
        if (incidencia.Cantidad <= 0)
            throw new ValidacionException("La cantidad afectada debe ser mayor a cero.");

        int acumulado = (cantidadPorTipo.ContainsKey(item.Tipo.Id) ? cantidadPorTipo[item.Tipo.Id] : 0) + incidencia.Cantidad;
        if (acumulado > item.Cantidad)
            throw new ReglaNegocioException($"Las incidencias de {item.Tipo.Nombre} suman {acumulado} y solo se alquilaron {item.Cantidad}.");
        cantidadPorTipo[item.Tipo.Id] = acumulado;
        incidencia.Tipo = item.Tipo;

        int tipoIncidencia = incidencia.TipoIncidencia.Id;
        if (tipoIncidencia == TipoIncidencia.DANIO || tipoIncidencia == TipoIncidencia.FALTANTE)
            AgregarDescuentoDeStock(item.Tipo, incidencia.Cantidad, descuentos);
    }

    // Se descuenta primero del depósito que tiene más stock de ese tipo
    private void AgregarDescuentoDeStock(TipoEquipamiento tipo, int cantidad, List<StockDeposito> descuentos)
    {
        int restante = cantidad;
        foreach (StockDeposito stock in _stockRepositorio.ObtenerPorTipo(tipo.Id))
        {
            if (restante == 0)
                break;
            int yaDescontado = descuentos.Where(d => d.Deposito.Id == stock.Deposito.Id && d.Tipo.Id == tipo.Id).Sum(d => d.Cantidad);
            int disponible = stock.Cantidad - yaDescontado;
            if (disponible <= 0)
                continue;
            int descontar = Math.Min(disponible, restante);
            descuentos.Add(new StockDeposito { Deposito = stock.Deposito, Tipo = tipo, Cantidad = descontar });
            restante -= descontar;
        }
    }

    private void ValidarCargo(Incidencia incidencia)
    {
        if (incidencia.Cargo == null)
            return;
        if (incidencia.Cargo.Monto <= 0)
            throw new ValidacionException("El monto del cargo adicional debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(incidencia.Cargo.Concepto))
            incidencia.Cargo.Concepto = $"{incidencia.TipoIncidencia.Nombre} - {incidencia.Equipamiento}";
        if (incidencia.Cargo.Concepto.Length > 100)
            incidencia.Cargo.Concepto = incidencia.Cargo.Concepto.Substring(0, 100);
    }
}
