using Obligatorio_AccesoDatos;
using Obligatorio_Entidades;

namespace Obligatorio_Negocio;

// CU21 y CU22 - Saldo = importe de los ítems + cargos adicionales - pagos
public class PagoServicio : IPagoServicio
{
    private IPagoRepositorio _repositorio;
    private IContratacionRepositorio _contratacionRepositorio;

    public PagoServicio()
    {
        _repositorio = new PagoDb();
        _contratacionRepositorio = new ContratacionDb();
    }

    public int Registrar(int contratacionId, Pago pago)
    {
        Contratacion contratacion = ObtenerContratacion(contratacionId);
        if (contratacion.Estado == EstadoContratacion.Cancelada)
            throw new EstadoInvalidoException("No se pueden registrar pagos de una contratación cancelada.");
        if (pago == null || pago.Monto <= 0)
            throw new ValidacionException("El monto del pago debe ser mayor a cero.");
        if (pago.Fecha.Date > DateTime.Today)
            throw new ValidacionException("La fecha del pago no puede ser futura.");

        decimal saldo = contratacion.CalcularSaldo();
        if (saldo <= 0)
            throw new ReglaNegocioException("La contratación no tiene saldo pendiente.");
        if (pago.Monto > saldo)
            throw new ReglaNegocioException($"El pago supera el saldo pendiente ({saldo:N2}).");

        pago.Id = _repositorio.Alta(contratacionId, pago);
        return pago.Id;
    }

    public decimal ConsultarSaldo(int contratacionId)
    {
        return ObtenerContratacion(contratacionId).CalcularSaldo();
    }

    public List<Pago> ObtenerPagos(int contratacionId)
    {
        return _repositorio.ObtenerPorContratacion(contratacionId);
    }

    private Contratacion ObtenerContratacion(int contratacionId)
    {
        Contratacion contratacion = _contratacionRepositorio.ObtenerPorId(contratacionId);
        if (contratacion == null)
            throw new EntidadNoEncontradaException("No se encontró la contratación.");
        return contratacion;
    }
}
