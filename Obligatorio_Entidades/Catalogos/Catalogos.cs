namespace Obligatorio_Entidades;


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
    
    public const int DANIO = 1;
    public const int FALTANTE = 2;
    public const int REQUIERE_MANTENIMIENTO = 3;
}
