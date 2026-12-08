using Obligatorio_AccesoDatos;
using Obligatorio_Entidades;

namespace Obligatorio_Negocio;

// CU28 - Las tarifas no se modifican ni se borran: se cierra su vigencia y se crea una nueva
public class TarifaServicio : ITarifaServicio
{
    private ITarifaRepositorio _repositorio;
    private ITipoEquipamientoRepositorio _tipoRepositorio;

    public TarifaServicio()
    {
        _repositorio = new TarifaDb();
        _tipoRepositorio = new TipoEquipamientoDb();
    }

    public int Alta(Tarifa tarifa)
    {
        if (tarifa == null)
            throw new ValidacionException("No se recibieron los datos de la tarifa.");
        List<string> errores = tarifa.Validar();
        if (errores.Count > 0)
            throw new ValidacionException(string.Join(Environment.NewLine, errores));

        TipoEquipamiento tipo = _tipoRepositorio.ObtenerPorId(tarifa.Tipo.Id);
        if (tipo == null || !tipo.Activo)
            throw new EntidadNoEncontradaException("El tipo de equipamiento no existe o está dado de baja.");

        tarifa.Id = _repositorio.Alta(tarifa);
        return tarifa.Id;
    }

    public void CerrarVigencia(int tarifaId, DateTime hasta)
    {
        Tarifa tarifa = _repositorio.ObtenerPorId(tarifaId);
        if (tarifa == null)
            throw new EntidadNoEncontradaException("No se encontró la tarifa.");
        if (tarifa.VigenteHasta.HasValue)
            throw new EstadoInvalidoException("La tarifa ya tiene la vigencia cerrada.");
        if (hasta.Date < tarifa.VigenteDesde.Date)
            throw new ValidacionException("La fecha de cierre no puede ser anterior al inicio de la vigencia.");

        _repositorio.CerrarVigencia(tarifaId, hasta);
    }

    public List<Tarifa> Buscar(int? tipoId)
    {
        return _repositorio.ObtenerPorTipo(tipoId);
    }

    // De las tarifas que aplican, se elige la más específica (la que tiene más condiciones).
    // Si empatan, la que empezó a regir más recientemente.
    public Tarifa ObtenerVigente(int tipoId, Cliente cliente, TipoEvento evento, int dias, DateTime fecha)
    {
        List<Tarifa> aplicables = _repositorio.ObtenerVigentes(tipoId, fecha)
            .Where(t => t.EsAplicable(cliente, evento, dias, fecha))
            .ToList();

        if (aplicables.Count == 0)
            return null;

        return aplicables
            .OrderByDescending(t => t.CantidadCondiciones())
            .ThenByDescending(t => t.VigenteDesde)
            .First();
    }
}
