using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Obligatorio_Entidades;

public class Asignacion
{
    public Unidad Unidad { get; set; }
    public DateTime Fecha { get; set; }
    public bool Vigente { get; set; } = true;
    public string MotivoSustitucion { get; set; }
}

public class ItemContratacion
{
    public TipoEquipamiento Tipo { get; set; }
    public int Cantidad { get; set; }
    public Tarifa Tarifa { get; set; }
    public List<Asignacion> Asignaciones { get; set; } = new();

    public decimal PrecioDiario => Tarifa != null ? Tarifa.PrecioDiario : 0;
    public int CantidadAsignada => Asignaciones.Count(a => a.Vigente);

    // Unidades que faltan asignar (solo para equipos individualizados)
    public int CantidadPendiente => Tipo != null && Tipo.Individualizable ? Cantidad - CantidadAsignada : 0;

    public decimal CalcularImporte(int dias) => Cantidad * PrecioDiario * dias;
}

public class Pago
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public decimal Monto { get; set; }
}

public class Entrega
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public Modalidad Modalidad { get; set; }
    public string Observaciones { get; set; }
}

public class CargoAdicional
{
    public int Id { get; set; }
    public string Concepto { get; set; }
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; }
    public int? IncidenciaId { get; set; }
}

public class Incidencia
{
    public int Id { get; set; }
    public TipoIncidencia TipoIncidencia { get; set; }
    // Para equipos individualizados se indica la unidad; para los de cantidad, el tipo
    public Unidad Unidad { get; set; }
    public TipoEquipamiento Tipo { get; set; }
    public string Descripcion { get; set; }
    public int Cantidad { get; set; } = 1;
    public CargoAdicional Cargo { get; set; }
    public Mantenimiento Mantenimiento { get; set; }

    public string Equipamiento => Unidad != null ? Unidad.ToString() : Tipo?.Nombre;
}

public class Devolucion
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public Modalidad Modalidad { get; set; }
    public string Observaciones { get; set; }
    public List<Incidencia> Incidencias { get; set; } = new();

    public bool TieneIncidencias() => Incidencias.Count > 0;
}

public class Contratacion
{
    public int Id { get; set; }
    public Solicitud Solicitud { get; set; }
    public DateTime FechaContratacion { get; set; } = DateTime.Today;
    public DateTime FechaDesde { get; set; }
    public DateTime FechaHasta { get; set; }
    public List<ItemContratacion> Items { get; set; } = new();
    public List<Pago> Pagos { get; set; } = new();
    public List<CargoAdicional> Cargos { get; set; } = new();
    public Entrega Entrega { get; set; }
    public Devolucion Devolucion { get; set; }

    public int Dias => (FechaHasta.Date - FechaDesde.Date).Days + 1;
    public string Cliente => Solicitud?.Cliente?.Nombre;

    public EstadoContratacion Estado
    {
        get
        {
            if (Solicitud != null && Solicitud.Estado == EstadoSolicitud.Cancelada) return EstadoContratacion.Cancelada;
            if (Devolucion != null) return EstadoContratacion.Finalizada;
            if (Entrega != null) return EstadoContratacion.Entregada;
            return EstadoContratacion.PendienteDeEntrega;
        }
    }

    public decimal CalcularImporteItems() => Items.Sum(i => i.CalcularImporte(Dias));
    public decimal CalcularTotalCargos() => Cargos.Sum(c => c.Monto);
    public decimal CalcularTotalPagos() => Pagos.Sum(p => p.Monto);
    public decimal CalcularTotal() => CalcularImporteItems() + CalcularTotalCargos();
    public decimal CalcularSaldo() => CalcularTotal() - CalcularTotalPagos();

    public List<Asignacion> AsignacionesVigentes()
    {
        return Items.SelectMany(i => i.Asignaciones).Where(a => a.Vigente).ToList();
    }

    public bool FaltanAsignarUnidades() => Items.Any(i => i.CantidadPendiente > 0);
}
