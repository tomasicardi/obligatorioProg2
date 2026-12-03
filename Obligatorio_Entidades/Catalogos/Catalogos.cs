namespace Obligatorio_Entidades;

// Clase base de los catálogos simples (un Id y un nombre)
public abstract class ItemCatalogo
{
    public int Id { get; set; }
    public string Nombre { get; set; }

    public override string ToString() => Nombre;
}

public class Caracteristica : ItemCatalogo
{
    public string Unidad { get; set; }

    public override string ToString()
    {
        if (string.IsNullOrWhiteSpace(Unidad))
            return Nombre;
        return $"{Nombre} ({Unidad})";
    }
}

public class Modalidad : ItemCatalogo
{
}

public class TipoEvento : ItemCatalogo
{
}

public class TipoIncidencia : ItemCatalogo
{
    // Id fijos de la tabla tipo_incidencia (los carga el script de creación)
    public const int DANIO = 1;
    public const int FALTANTE = 2;
    public const int REQUIERE_MANTENIMIENTO = 3;
}
