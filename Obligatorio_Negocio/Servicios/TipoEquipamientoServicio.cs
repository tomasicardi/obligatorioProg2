using Obligatorio_AccesoDatos;
using Obligatorio_Entidades;

namespace Obligatorio_Negocio;


public class TipoEquipamientoServicio : ITipoEquipamientoServicio
{
    private ITipoEquipamientoRepositorio _repositorio;

    public TipoEquipamientoServicio()
    {
        _repositorio = new TipoEquipamientoDb();
    }

    public int Alta(TipoEquipamiento tipo, List<int> caracteristicaIds)
    {
        Validar(tipo);
        if (_repositorio.ExisteNombre(tipo.Nombre, null))
            throw new ReglaNegocioException("Ya existe un tipo de equipamiento con ese nombre.");
        tipo.Id = _repositorio.Alta(tipo);
        _repositorio.GuardarCaracteristicas(tipo.Id, caracteristicaIds ?? new List<int>());
        return tipo.Id;
    }

    public void Modificar(TipoEquipamiento tipo, List<int> caracteristicaIds)
    {
        Validar(tipo);

        TipoEquipamiento anterior = _repositorio.ObtenerPorId(tipo.Id);
        if (anterior == null)
            throw new EntidadNoEncontradaException("No se encontró el tipo de equipamiento.");
        if (_repositorio.ExisteNombre(tipo.Nombre, tipo.Id))
            throw new ReglaNegocioException("Ya existe otro tipo de equipamiento con ese nombre.");

        if (anterior.Individualizable != tipo.Individualizable && _repositorio.EstaEnUso(tipo.Id))
            throw new ReglaNegocioException(
                "No se puede cambiar 'Individualizable' porque el tipo ya tiene unidades o stock cargado.");

        _repositorio.Modificar(tipo);
        _repositorio.GuardarCaracteristicas(tipo.Id, caracteristicaIds ?? new List<int>());
    }

    public void Baja(int id)
    {
        if (_repositorio.ObtenerPorId(id) == null)
            throw new EntidadNoEncontradaException("No se encontró el tipo de equipamiento.");

        if (_repositorio.EstaEnUso(id))
            throw new ReglaNegocioException("No se puede dar de baja: existen unidades, stock o solicitudes de este tipo.");

        _repositorio.Desactivar(id);
    }

   
    public List<TipoEquipamiento> ObtenerTodos()
    {
        List<TipoEquipamiento> tipos = _repositorio.ObtenerTodos();
        foreach (TipoEquipamiento tipo in tipos)
        {
            tipo.Caracteristicas = _repositorio.ObtenerCaracteristicas(tipo.Id);
        }
        return tipos;
    }

    private void Validar(TipoEquipamiento tipo)
    {
        if (tipo == null)
            throw new ValidacionException("No se recibieron los datos del tipo de equipamiento.");
        if (string.IsNullOrWhiteSpace(tipo.Nombre))
            throw new ValidacionException("El nombre del tipo de equipamiento es obligatorio.");
        if (tipo.Nombre.Length > 30)
            throw new ValidacionException("El nombre no puede superar los 30 caracteres.");
        if (tipo.Descripcion != null && tipo.Descripcion.Length > 100)
            throw new ValidacionException("La descripción no puede superar los 100 caracteres.");
    }
}
