using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Obligatorio_Entidades;

namespace Obligatorio_Negocio;

// Áreas del sistema, usadas para los permisos por rol
public enum Funcionalidad
{
    Clientes,
    Equipamiento,
    Solicitudes,
    Contrataciones,
    Pagos,
    Reportes,
    Configuracion
}

public class DetalleDisponibilidad
{
    public TipoEquipamiento Tipo { get; set; }
    public int Solicitada { get; set; }
    public int Disponible { get; set; }
    public bool Alcanza => Disponible >= Solicitada;
}

public class ResultadoDisponibilidad
{
    public List<DetalleDisponibilidad> Detalle { get; set; } = new();
    public bool Disponible => Detalle.All(d => d.Alcanza);

    public string ObtenerFaltantes()
    {
        var faltantes = Detalle.Where(d => !d.Alcanza)
            .Select(d => $"{d.Tipo.Nombre}: se piden {d.Solicitada} y hay {d.Disponible} disponibles");
        return string.Join(Environment.NewLine, faltantes);
    }
}
