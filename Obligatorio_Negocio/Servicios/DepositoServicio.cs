using Obligatorio_AccesoDatos;
using Obligatorio_Entidades;

namespace Obligatorio_Negocio;


public class DepositoServicio : IDepositoServicio
{
    private IDepositoRepositorio _repositorio;

    public DepositoServicio()
    {
        _repositorio = new DepositoDb();
    }

    public int Alta(Deposito deposito)
    {
        Validar(deposito);
        if (_repositorio.ExisteNombre(deposito.Nombre, null))
            throw new ReglaNegocioException("Ya existe un depósito con ese nombre.");
        deposito.Id = _repositorio.Alta(deposito);
        return deposito.Id;
    }

    public void Modificar(Deposito deposito)
    {
        Validar(deposito);
        if (_repositorio.ObtenerPorId(deposito.Id) == null)
            throw new EntidadNoEncontradaException("No se encontró el depósito.");
        if (_repositorio.ExisteNombre(deposito.Nombre, deposito.Id))
            throw new ReglaNegocioException("Ya existe otro depósito con ese nombre.");
        _repositorio.Modificar(deposito);
    }

    
    public void Baja(int id)
    {
        if (_repositorio.ObtenerPorId(id) == null)
            throw new EntidadNoEncontradaException("No se encontró el depósito.");

        if (_repositorio.TieneUnidadesOStock(id))
            throw new ReglaNegocioException(
                "No se puede dar de baja: el depósito tiene unidades o stock. Muévalos a otro depósito primero.");

        _repositorio.Desactivar(id);
    }

    public List<Deposito> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos();
    }

    private void Validar(Deposito deposito)
    {
        if (deposito == null)
            throw new ValidacionException("No se recibieron los datos del depósito.");
        if (string.IsNullOrWhiteSpace(deposito.Nombre))
            throw new ValidacionException("El nombre del depósito es obligatorio.");
        if (deposito.Nombre.Length > 30)
            throw new ValidacionException("El nombre del depósito no puede superar los 30 caracteres.");
        if (string.IsNullOrWhiteSpace(deposito.Direccion))
            throw new ValidacionException("La dirección del depósito es obligatoria.");
        if (deposito.Direccion.Length > 60)
            throw new ValidacionException("La dirección del depósito no puede superar los 60 caracteres.");
    }
}
