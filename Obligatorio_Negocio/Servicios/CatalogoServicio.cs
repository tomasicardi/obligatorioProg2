using Obligatorio_AccesoDatos;
using Obligatorio_Entidades;

namespace Obligatorio_Negocio;

// Servicio genérico para los catálogos de id y nombre (CU31).
// Cada clase hija le pasa su repositorio y el nombre del catálogo para los mensajes.
public abstract class CatalogoServicio<T> : ICatalogoServicio<T> where T : ItemCatalogo
{
    private ICatalogoRepositorio<T> _repositorio;
    private string _nombreCatalogo;

    protected CatalogoServicio(ICatalogoRepositorio<T> repositorio, string nombreCatalogo)
    {
        _repositorio = repositorio;
        _nombreCatalogo = nombreCatalogo;
    }

    public int Alta(T item)
    {
        Validar(item);
        if (_repositorio.ExisteNombre(item.Nombre, null))
            throw new ReglaNegocioException($"Ese nombre ya existe en {_nombreCatalogo}.");
        item.Id = _repositorio.Alta(item);
        return item.Id;
    }

    public void Modificar(T item)
    {
        Validar(item);
        if (_repositorio.ObtenerPorId(item.Id) == null)
            throw new EntidadNoEncontradaException($"No se encontró el registro en {_nombreCatalogo}.");
        if (_repositorio.ExisteNombre(item.Nombre, item.Id))
            throw new ReglaNegocioException($"Ese nombre ya existe en {_nombreCatalogo}.");
        _repositorio.Modificar(item);
    }

    public virtual void Baja(int id)
    {
        if (_repositorio.EstaEnUso(id))
            throw new ReglaNegocioException("No se puede eliminar porque está en uso.");
        _repositorio.Baja(id);
    }

    public List<T> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos();
    }

    private void Validar(T item)
    {
        if (item == null || string.IsNullOrWhiteSpace(item.Nombre))
            throw new ValidacionException("El nombre es obligatorio.");
        item.Nombre = item.Nombre.Trim().ToUpper();
        if (item.Nombre.Length > 30)
            throw new ValidacionException("El nombre no puede superar los 30 caracteres.");
    }
}

public class TipoEventoServicio : CatalogoServicio<TipoEvento>
{
    public TipoEventoServicio() : base(new TipoEventoDb(), "tipos de evento")
    {
    }
}

public class ModalidadServicio : CatalogoServicio<Modalidad>
{
    public ModalidadServicio() : base(new ModalidadDb(), "modalidades")
    {
    }
}

public class TipoIncidenciaServicio : CatalogoServicio<TipoIncidencia>
{
    public TipoIncidenciaServicio() : base(new TipoIncidenciaDb(), "tipos de incidencia")
    {
    }

    // Daño, Faltante y Requiere mantenimiento los usa el sistema en las devoluciones
    public override void Baja(int id)
    {
        if (id == TipoIncidencia.DANIO || id == TipoIncidencia.FALTANTE || id == TipoIncidencia.REQUIERE_MANTENIMIENTO)
            throw new ReglaNegocioException("Los tipos de incidencia básicos (daño, faltante y requiere mantenimiento) no se pueden eliminar.");
        base.Baja(id);
    }
}
