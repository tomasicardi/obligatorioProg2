using Obligatorio_AccesoDatos;
using Obligatorio_Entidades;

namespace Obligatorio_Negocio;

// CU07, CU08, CU09 y CU30
public class EquipamientoServicio : IEquipamientoServicio
{
    private IUnidadRepositorio _unidadRepositorio;
    private IStockRepositorio _stockRepositorio;
    private ITipoEquipamientoRepositorio _tipoRepositorio;
    private IDepositoRepositorio _depositoRepositorio;
    private IMantenimientoRepositorio _mantenimientoRepositorio;

    public EquipamientoServicio()
    {
        _unidadRepositorio = new UnidadDb();
        _stockRepositorio = new StockDb();
        _tipoRepositorio = new TipoEquipamientoDb();
        _depositoRepositorio = new DepositoDb();
        _mantenimientoRepositorio = new MantenimientoDb();
    }

    // ---------------- Unidades (equipos individualizados) ----------------

    public int RegistrarUnidad(Unidad unidad)
    {
        ValidarUnidad(unidad);

        if (_unidadRepositorio.ExisteCodigoSerie(unidad.CodigoSerie, null))
            throw new ReglaNegocioException("Ya existe una unidad con ese código de serie.");

        unidad.Estado = EstadoUnidad.Disponible;
        unidad.Id = _unidadRepositorio.Alta(unidad);
        return unidad.Id;
    }

    public void ModificarUnidad(Unidad unidad)
    {
        ValidarUnidad(unidad);

        Unidad anterior = _unidadRepositorio.ObtenerPorId(unidad.Id);
        if (anterior == null)
            throw new EntidadNoEncontradaException("No se encontró la unidad.");
        if (_unidadRepositorio.ExisteCodigoSerie(unidad.CodigoSerie, unidad.Id))
            throw new ReglaNegocioException("Ya existe otra unidad con ese código de serie.");

        // Mientras está comprometida en un alquiler no se puede cambiar de tipo ni de depósito
        bool comprometida = anterior.Estado == EstadoUnidad.Reservado
            || anterior.Estado == EstadoUnidad.EnPreparacion
            || anterior.Estado == EstadoUnidad.Alquilado;
        if (comprometida && (anterior.Tipo.Id != unidad.Tipo.Id || anterior.Deposito.Id != unidad.Deposito.Id))
            throw new ReglaNegocioException("La unidad está comprometida en un alquiler: no se puede cambiar su tipo ni su depósito.");

        _unidadRepositorio.Modificar(unidad);
    }

    public Unidad ObtenerUnidad(int id)
    {
        Unidad unidad = _unidadRepositorio.ObtenerPorId(id);
        if (unidad == null)
            throw new EntidadNoEncontradaException("No se encontró la unidad.");
        return unidad;
    }

    public List<Unidad> BuscarUnidades(int? tipoId, int? depositoId, EstadoUnidad? estado)
    {
        return _unidadRepositorio.Buscar(tipoId, depositoId, estado);
    }

    // A mano solo se puede pasar a Disponible o Fuera de servicio.
    // Reservado, En preparación y Alquilado los asignan las contrataciones;
    // En mantenimiento se asigna registrando un mantenimiento.
    public void CambiarEstado(int unidadId, EstadoUnidad nuevo)
    {
        Unidad unidad = ObtenerUnidad(unidadId);

        if (nuevo == EstadoUnidad.EnMantenimiento)
            throw new EstadoInvalidoException("Para pasar una unidad a mantenimiento, registre el mantenimiento.");
        if (nuevo != EstadoUnidad.Disponible && nuevo != EstadoUnidad.FueraDeServicio)
            throw new EstadoInvalidoException("Ese estado lo asigna el sistema con las contrataciones. Elija Disponible o Fuera de servicio.");
        if (unidad.Estado == EstadoUnidad.Reservado
            || unidad.Estado == EstadoUnidad.EnPreparacion
            || unidad.Estado == EstadoUnidad.Alquilado)
            throw new EstadoInvalidoException($"La unidad está {unidad.Estado} por una contratación; no se puede cambiar manualmente.");
        if (unidad.Estado == nuevo)
            throw new EstadoInvalidoException($"La unidad ya está en estado {nuevo}.");
        if (_mantenimientoRepositorio.ObtenerAbiertoPorUnidad(unidadId) != null)
            throw new EstadoInvalidoException("La unidad tiene un mantenimiento abierto: finalícelo desde la pantalla de mantenimientos.");

        unidad.CambiarEstado(nuevo);
        _unidadRepositorio.CambiarEstado(unidadId, unidad.Estado);
    }

    // ---------------- Stock (elementos por cantidad) ----------------

    // Fija la cantidad total que hay de un tipo en un depósito
    public void AjustarStock(int depositoId, int tipoId, int cantidad)
    {
        if (cantidad < 0)
            throw new ValidacionException("La cantidad no puede ser negativa.");

        Deposito deposito = _depositoRepositorio.ObtenerPorId(depositoId);
        if (deposito == null || !deposito.Activo)
            throw new EntidadNoEncontradaException("Debe seleccionar un depósito válido.");

        TipoEquipamiento tipo = _tipoRepositorio.ObtenerPorId(tipoId);
        if (tipo == null || !tipo.Activo)
            throw new EntidadNoEncontradaException("Debe seleccionar un tipo de equipamiento válido.");
        if (tipo.Individualizable)
            throw new ReglaNegocioException("Ese tipo es individualizable: se registra por unidad (código de serie), no por cantidad.");

        _stockRepositorio.Guardar(new StockDeposito { Deposito = deposito, Tipo = tipo, Cantidad = cantidad });
    }

    public List<StockDeposito> ObtenerStock()
    {
        return _stockRepositorio.ObtenerTodos();
    }

    // ---------------- Mantenimiento (CU30) ----------------

    // La unidad pasa a En mantenimiento
    public int RegistrarMantenimiento(Mantenimiento mantenimiento)
    {
        if (mantenimiento == null || mantenimiento.Unidad == null)
            throw new ValidacionException("Debe seleccionar la unidad.");
        if (string.IsNullOrWhiteSpace(mantenimiento.Motivo))
            throw new ValidacionException("El motivo es obligatorio.");
        if (mantenimiento.Motivo.Length > 100)
            throw new ValidacionException("El motivo no puede superar los 100 caracteres.");
        if (mantenimiento.FechaInicio.Date > DateTime.Today)
            throw new ValidacionException("La fecha del mantenimiento no puede ser futura.");

        Unidad unidad = ObtenerUnidad(mantenimiento.Unidad.Id);
        if (unidad.Estado == EstadoUnidad.Reservado
            || unidad.Estado == EstadoUnidad.EnPreparacion
            || unidad.Estado == EstadoUnidad.Alquilado)
            throw new EstadoInvalidoException($"La unidad está {unidad.Estado} por una contratación. Si hay que repararla, sustitúyala primero.");
        if (_mantenimientoRepositorio.ObtenerAbiertoPorUnidad(unidad.Id) != null)
            throw new EstadoInvalidoException("La unidad ya tiene un mantenimiento abierto.");

        mantenimiento.Unidad = unidad;
        mantenimiento.Motivo = mantenimiento.Motivo.Trim();
        mantenimiento.Id = _mantenimientoRepositorio.Alta(mantenimiento);
        return mantenimiento.Id;
    }

    // La unidad vuelve a Disponible si quedó operativa; si no, queda Fuera de servicio
    public void FinalizarMantenimiento(int mantenimientoId, DateTime fin, string trabajo, string resultado,
                                       decimal costo, bool quedaOperativa)
    {
        Mantenimiento mantenimiento = _mantenimientoRepositorio.ObtenerPorId(mantenimientoId);
        if (mantenimiento == null)
            throw new EntidadNoEncontradaException("No se encontró el mantenimiento.");
        if (!mantenimiento.EstaAbierto)
            throw new EstadoInvalidoException("El mantenimiento ya fue finalizado.");
        if (fin.Date < mantenimiento.FechaInicio.Date)
            throw new ValidacionException("La fecha de fin no puede ser anterior a la de inicio.");
        if (fin.Date > DateTime.Today)
            throw new ValidacionException("La fecha de fin no puede ser futura.");
        if (string.IsNullOrWhiteSpace(trabajo))
            throw new ValidacionException("Debe indicar el trabajo realizado.");
        if (trabajo.Length > 200)
            throw new ValidacionException("El trabajo realizado no puede superar los 200 caracteres.");
        if (string.IsNullOrWhiteSpace(resultado))
            throw new ValidacionException("Debe indicar el resultado.");
        if (resultado.Length > 100)
            throw new ValidacionException("El resultado no puede superar los 100 caracteres.");
        if (costo < 0)
            throw new ValidacionException("El costo no puede ser negativo.");

        mantenimiento.FechaFin = fin.Date;
        mantenimiento.TrabajoRealizado = trabajo.Trim();
        mantenimiento.Resultado = resultado.Trim();
        mantenimiento.Costo = costo;
        _mantenimientoRepositorio.Finalizar(mantenimiento, quedaOperativa ? EstadoUnidad.Disponible : EstadoUnidad.FueraDeServicio);
    }

    public List<Mantenimiento> BuscarMantenimientos(int? unidadId, bool soloAbiertos)
    {
        return _mantenimientoRepositorio.Buscar(unidadId, soloAbiertos);
    }

    // ---------------- Validaciones ----------------

    private void ValidarUnidad(Unidad unidad)
    {
        if (unidad == null)
            throw new ValidacionException("No se recibieron los datos de la unidad.");
        if (string.IsNullOrWhiteSpace(unidad.CodigoSerie))
            throw new ValidacionException("El código de serie es obligatorio.");
        if (unidad.CodigoSerie.Length > 30)
            throw new ValidacionException("El código de serie no puede superar los 30 caracteres.");
        if ((unidad.Marca != null && unidad.Marca.Length > 30) || (unidad.Modelo != null && unidad.Modelo.Length > 30))
            throw new ValidacionException("La marca y el modelo no pueden superar los 30 caracteres.");
        if (unidad.Tipo == null)
            throw new ValidacionException("Debe seleccionar el tipo de equipamiento.");
        if (unidad.Deposito == null)
            throw new ValidacionException("Debe seleccionar el depósito.");

        TipoEquipamiento tipo = _tipoRepositorio.ObtenerPorId(unidad.Tipo.Id);
        if (tipo == null || !tipo.Activo)
            throw new EntidadNoEncontradaException("El tipo de equipamiento no existe o está dado de baja.");
        if (!tipo.Individualizable)
            throw new ReglaNegocioException("Ese tipo se administra por cantidad: cárguelo desde la pantalla de Stock.");

        Deposito deposito = _depositoRepositorio.ObtenerPorId(unidad.Deposito.Id);
        if (deposito == null || !deposito.Activo)
            throw new EntidadNoEncontradaException("El depósito no existe o está dado de baja.");

        ValidarValores(unidad);
    }

    // Los valores tienen que ser de características que el tipo tiene asignadas
    private void ValidarValores(Unidad unidad)
    {
        unidad.Valores = unidad.Valores.Where(v => !string.IsNullOrWhiteSpace(v.Valor)).ToList();
        if (unidad.Valores.Count == 0)
            return;

        List<Caracteristica> delTipo = _tipoRepositorio.ObtenerCaracteristicas(unidad.Tipo.Id);
        foreach (ValorCaracteristica valor in unidad.Valores)
        {
            if (valor.Caracteristica == null || !delTipo.Any(c => c.Id == valor.Caracteristica.Id))
                throw new ReglaNegocioException("Hay un valor de una característica que no corresponde a este tipo de equipamiento.");
            valor.Valor = valor.Valor.Trim();
            if (valor.Valor.Length > 30)
                throw new ValidacionException($"El valor de {valor.Caracteristica.Nombre} no puede superar los 30 caracteres.");
        }
        if (unidad.Valores.GroupBy(v => v.Caracteristica.Id).Any(g => g.Count() > 1))
            throw new ValidacionException("No se puede repetir una característica.");
    }
}
