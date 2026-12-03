using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Obligatorio_Entidades;

public class ItemSolicitud
{
    public TipoEquipamiento Tipo { get; set; }
    public int Cantidad { get; set; }
}

public class Solicitud
{
    public int Id { get; set; }
    public Cliente Cliente { get; set; }
    public TipoEvento TipoEvento { get; set; }
    public DateTime FechaSolicitud { get; set; } = DateTime.Today;
    public DateTime FechaEvento { get; set; }
    public string Ubicacion { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public int AsistentesEstimados { get; set; }
    public EstadoSolicitud Estado { get; set; } = EstadoSolicitud.Pendiente;
    public List<ItemSolicitud> Items { get; set; } = new();

    // Solo se pueden modificar las que todavía no fueron resueltas
    public bool PuedeModificarse => Estado == EstadoSolicitud.Pendiente || Estado == EstadoSolicitud.Modificada;

    public bool PuedePasarA(EstadoSolicitud nuevo)
    {
        switch (Estado)
        {
            case EstadoSolicitud.Pendiente:
            case EstadoSolicitud.Modificada:
                return nuevo == EstadoSolicitud.Aceptada
                    || nuevo == EstadoSolicitud.Modificada
                    || nuevo == EstadoSolicitud.Rechazada
                    || nuevo == EstadoSolicitud.Cancelada;
            case EstadoSolicitud.Aceptada:
                return nuevo == EstadoSolicitud.Cancelada;
            default:
                return false;
        }
    }

    public void CambiarEstado(EstadoSolicitud nuevo)
    {
        if (!PuedePasarA(nuevo))
            throw new InvalidOperationException($"No se puede pasar de {Estado} a {nuevo}.");
        Estado = nuevo;
    }

    public List<string> Validar()
    {
        var errores = new List<string>();
        if (Cliente == null) errores.Add("Debe seleccionar el cliente.");
        if (TipoEvento == null) errores.Add("Debe seleccionar el tipo de evento.");
        if (FechaEvento.Date < FechaSolicitud.Date) errores.Add("La fecha del evento no puede ser anterior a la fecha de la solicitud.");
        if (string.IsNullOrWhiteSpace(Ubicacion)) errores.Add("La ubicación es obligatoria.");
        else if (Ubicacion.Length > 60) errores.Add("La ubicación no puede superar los 60 caracteres.");
        if (HoraFin <= HoraInicio) errores.Add("La hora de fin debe ser posterior a la hora de inicio.");
        if (AsistentesEstimados <= 0) errores.Add("La cantidad de asistentes debe ser mayor a cero.");
        if (Items.Count == 0) errores.Add("Debe pedir al menos un tipo de equipamiento.");
        if (Items.Any(i => i.Tipo == null || i.Cantidad <= 0)) errores.Add("Cada equipamiento pedido debe tener tipo y una cantidad mayor a cero.");
        if (Items.Where(i => i.Tipo != null).GroupBy(i => i.Tipo.Id).Any(g => g.Count() > 1))
            errores.Add("No se puede repetir el mismo tipo de equipamiento.");
        return errores;
    }
}
