using Obligatorio_AccesoDatos;
using Obligatorio_Entidades;

namespace Obligatorio_Negocio;

// CU23 a CU27 - Solo lectura
public class ReporteServicio : IReporteServicio
{
    private IReporteRepositorio _repositorio;

    public ReporteServicio()
    {
        _repositorio = new ReporteDb();
    }

    public List<ReporteMasAlquilado> MasAlquilado(DateTime desde, DateTime hasta)
    {
        ValidarPeriodo(desde, hasta);
        return _repositorio.MasAlquilado(desde, hasta);
    }

    public List<ReporteDisponibilidad> Disponibilidad(DateTime desde, DateTime hasta)
    {
        ValidarPeriodo(desde, hasta);
        return _repositorio.Disponibilidad(desde, hasta);
    }

    public List<ReporteCliente> ContratacionesPorCliente(DateTime desde, DateTime hasta)
    {
        ValidarPeriodo(desde, hasta);
        return _repositorio.ContratacionesPorCliente(desde, hasta);
    }

    public List<ReporteCuenta> CuentasPorCobrar(bool soloConSaldo)
    {
        return _repositorio.CuentasPorCobrar(soloConSaldo);
    }

    public List<ReporteIncidencia> IncidenciasDevoluciones(DateTime desde, DateTime hasta)
    {
        ValidarPeriodo(desde, hasta);
        return _repositorio.IncidenciasDevoluciones(desde, hasta);
    }

    private void ValidarPeriodo(DateTime desde, DateTime hasta)
    {
        if (hasta.Date < desde.Date)
            throw new ValidacionException("La fecha hasta no puede ser anterior a la fecha desde.");
    }
}
