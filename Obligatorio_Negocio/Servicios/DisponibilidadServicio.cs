using Obligatorio_AccesoDatos;
using Obligatorio_Entidades;

namespace Obligatorio_Negocio;

// CU12 - Solo consulta, no modifica nada.
// Disponible = lo que existe (unidades que se pueden alquilar o stock) - lo comprometido en
// contrataciones aceptadas, todavía sin devolver, que se superponen con las fechas.
public class DisponibilidadServicio : IDisponibilidadServicio
{
    private IUnidadRepositorio _unidadRepositorio;
    private IStockRepositorio _stockRepositorio;
    private IContratacionRepositorio _contratacionRepositorio;
    private ITipoEquipamientoRepositorio _tipoRepositorio;

    public DisponibilidadServicio()
    {
        _unidadRepositorio = new UnidadDb();
        _stockRepositorio = new StockDb();
        _contratacionRepositorio = new ContratacionDb();
        _tipoRepositorio = new TipoEquipamientoDb();
    }

    public int ObtenerDisponible(int tipoId, DateTime desde, DateTime hasta)
    {
        ValidarPeriodo(desde, hasta);
        TipoEquipamiento tipo = _tipoRepositorio.ObtenerPorId(tipoId);
        if (tipo == null)
            throw new EntidadNoEncontradaException("No se encontró el tipo de equipamiento.");

        int total = tipo.Individualizable
            ? _unidadRepositorio.ContarOperativas(tipoId)
            : _stockRepositorio.ObtenerTotal(tipoId);
        int comprometido = _contratacionRepositorio.ObtenerCantidadComprometida(tipoId, desde, hasta);

        return Math.Max(0, total - comprometido);
    }

    public ResultadoDisponibilidad Verificar(List<ItemSolicitud> items, DateTime desde, DateTime hasta)
    {
        ResultadoDisponibilidad resultado = new ResultadoDisponibilidad();
        foreach (ItemSolicitud item in items)
        {
            resultado.Detalle.Add(new DetalleDisponibilidad
            {
                Tipo = item.Tipo,
                Solicitada = item.Cantidad,
                Disponible = ObtenerDisponible(item.Tipo.Id, desde, hasta)
            });
        }
        return resultado;
    }

    public List<Unidad> ObtenerUnidadesLibres(int tipoId, DateTime desde, DateTime hasta)
    {
        ValidarPeriodo(desde, hasta);
        return _unidadRepositorio.ObtenerLibresEnPeriodo(tipoId, desde, hasta);
    }

    private void ValidarPeriodo(DateTime desde, DateTime hasta)
    {
        if (hasta.Date < desde.Date)
            throw new ValidacionException("La fecha hasta no puede ser anterior a la fecha desde.");
    }
}
