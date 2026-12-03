using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Obligatorio_Entidades;

public class Deposito
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Direccion { get; set; }
    public bool Activo { get; set; } = true;

    public override string ToString() => Nombre;
}

public class TipoEquipamiento
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public bool Individualizable { get; set; }
    public bool Activo { get; set; } = true;
    public List<Caracteristica> Caracteristicas { get; set; } = new();

    public override string ToString() => Nombre;
}

public class ValorCaracteristica
{
    public Caracteristica Caracteristica { get; set; }
    public string Valor { get; set; }
}

public class Unidad
{
    public int Id { get; set; }
    public string CodigoSerie { get; set; }
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public TipoEquipamiento Tipo { get; set; }
    public Deposito Deposito { get; set; }
    public EstadoUnidad Estado { get; set; } = EstadoUnidad.Disponible;
    public List<ValorCaracteristica> Valores { get; set; } = new();

    public void CambiarEstado(EstadoUnidad nuevo)
    {
        Estado = nuevo;
    }

    public override string ToString() => $"{CodigoSerie} - {Tipo?.Nombre}";
}

public class StockDeposito
{
    public Deposito Deposito { get; set; }
    public TipoEquipamiento Tipo { get; set; }
    public int Cantidad { get; set; }
}

public class Mantenimiento
{
    public int Id { get; set; }
    public Unidad Unidad { get; set; }
    public TipoMantenimiento Tipo { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public string Motivo { get; set; }
    public string TrabajoRealizado { get; set; }
    public string Resultado { get; set; }
    public decimal? Costo { get; set; }
    public int? IncidenciaId { get; set; }

    public bool EstaAbierto => FechaFin == null;
}

public class Tarifa
{
    public int Id { get; set; }
    public TipoEquipamiento Tipo { get; set; }
    public decimal PrecioDiario { get; set; }
    public DateTime VigenteDesde { get; set; }
    public DateTime? VigenteHasta { get; set; }
    public int DiasDesde { get; set; } = 1;
    public int? DiasHasta { get; set; }
    public TipoCliente? TipoClienteAplica { get; set; }
    public TipoEvento TipoEvento { get; set; }

    public bool EsAplicable(Cliente cliente, TipoEvento evento, int dias, DateTime fecha)
    {
        if (fecha.Date < VigenteDesde.Date) return false;
        if (VigenteHasta.HasValue && fecha.Date > VigenteHasta.Value.Date) return false;
        if (dias < DiasDesde) return false;
        if (DiasHasta.HasValue && dias > DiasHasta.Value) return false;
        if (TipoClienteAplica.HasValue && cliente.ObtenerTipo() != TipoClienteAplica.Value) return false;
        if (TipoEvento != null && (evento == null || evento.Id != TipoEvento.Id)) return false;
        return true;
    }

    // Cuantas más condiciones tiene una tarifa, más específica es
    public int CantidadCondiciones()
    {
        int cantidad = 0;
        if (TipoClienteAplica.HasValue) cantidad++;
        if (TipoEvento != null) cantidad++;
        if (DiasDesde > 1 || DiasHasta.HasValue) cantidad++;
        return cantidad;
    }

    public List<string> Validar()
    {
        var errores = new List<string>();
        if (Tipo == null) errores.Add("Debe seleccionar el tipo de equipamiento.");
        if (PrecioDiario <= 0) errores.Add("El precio diario debe ser mayor a cero.");
        if (DiasDesde < 1) errores.Add("Los días desde deben ser 1 o más.");
        if (DiasHasta.HasValue && DiasHasta.Value < DiasDesde) errores.Add("Los días hasta no pueden ser menos que los días desde.");
        if (VigenteHasta.HasValue && VigenteHasta.Value.Date < VigenteDesde.Date) errores.Add("La vigencia hasta no puede ser anterior a la vigencia desde.");
        return errores;
    }
}
