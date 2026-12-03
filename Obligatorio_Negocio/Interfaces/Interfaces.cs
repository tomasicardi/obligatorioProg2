using System;
using System.Collections.Generic;
using System.Text;
using Obligatorio_Entidades;

namespace Obligatorio_Negocio;

// Inicio de sesión, registro de clientes y permisos por rol
public interface IAutenticacionServicio
{
    Usuario IniciarSesion(string usuario, string contrasena);
    int RegistrarCliente(Cliente cliente, string usuario, string contrasena);
    int CrearAccesoCliente(int clienteId, string usuario, string contrasena);
    bool TieneAcceso(int clienteId);
    bool TienePermiso(RolUsuario rol, Funcionalidad funcionalidad);
}

// CU01 a CU04
public interface IClienteServicio
{
    int Registrar(Cliente cliente);
    Cliente ObtenerPorId(int id);
    List<Cliente> Buscar(string criterio);
    void Modificar(Cliente cliente);
    void Desactivar(int id);
}

// CU05
public interface IDepositoServicio
{
    int Alta(Deposito deposito);
    void Modificar(Deposito deposito);
    void Baja(int id);
    List<Deposito> ObtenerTodos();
}

// CU06
public interface ITipoEquipamientoServicio
{
    int Alta(TipoEquipamiento tipo, List<int> caracteristicaIds);
    void Modificar(TipoEquipamiento tipo, List<int> caracteristicaIds);
    void Baja(int id);
    List<TipoEquipamiento> ObtenerTodos();
}

// CU31: características, tipos de evento, tipos de incidencia y modalidades
public interface ICatalogoServicio<T>
{
    int Alta(T item);
    void Modificar(T item);
    void Baja(int id);
    List<T> ObtenerTodos();
}

// CU28
public interface ITarifaServicio
{
    int Alta(Tarifa tarifa);
    void CerrarVigencia(int tarifaId, DateTime hasta);
    List<Tarifa> Buscar(int? tipoId);
    Tarifa ObtenerVigente(int tipoId, Cliente cliente, TipoEvento evento, int dias, DateTime fecha);
}

// CU07, CU08, CU09 y CU30
public interface IEquipamientoServicio
{
    int RegistrarUnidad(Unidad unidad);
    void ModificarUnidad(Unidad unidad);
    Unidad ObtenerUnidad(int id);
    List<Unidad> BuscarUnidades(int? tipoId, int? depositoId, EstadoUnidad? estado);
    void CambiarEstado(int unidadId, EstadoUnidad nuevo);
    void AjustarStock(int depositoId, int tipoId, int cantidad);
    List<StockDeposito> ObtenerStock();
    int RegistrarMantenimiento(Mantenimiento mantenimiento);
    void FinalizarMantenimiento(int mantenimientoId, DateTime fin, string trabajo, string resultado, decimal costo, bool quedaOperativa);
    List<Mantenimiento> BuscarMantenimientos(int? unidadId, bool soloAbiertos);
}

// CU12 (solo consulta)
public interface IDisponibilidadServicio
{
    int ObtenerDisponible(int tipoId, DateTime desde, DateTime hasta);
    ResultadoDisponibilidad Verificar(List<ItemSolicitud> items, DateTime desde, DateTime hasta);
    List<Unidad> ObtenerUnidadesLibres(int tipoId, DateTime desde, DateTime hasta);
}

// CU10, CU11, CU13, CU14, CU15 y CU16
public interface ISolicitudServicio
{
    int Registrar(Solicitud solicitud);
    ResultadoDisponibilidad Modificar(Solicitud solicitud);
    Solicitud ObtenerPorId(int id);
    List<Solicitud> Buscar(int? clienteId, EstadoSolicitud? estado);
    Contratacion Aceptar(int solicitudId, DateTime desde, DateTime hasta);
    void Rechazar(int solicitudId);
    void Cancelar(int solicitudId);
}

// CU17, CU18 y CU29
public interface IContratacionServicio
{
    Contratacion ObtenerPorId(int id);
    List<Contratacion> Buscar(int? clienteId);
    List<Unidad> ObtenerUnidadesLibres(int contratacionId, int tipoId);
    void AsignarUnidades(int contratacionId, int tipoId, List<int> unidadIds);
    void IniciarPreparacion(int contratacionId);
    void SustituirUnidad(int contratacionId, int unidadAnteriorId, int unidadNuevaId, string motivo, EstadoUnidad estadoUnidadAnterior);
    void RegistrarEntrega(int contratacionId, Entrega entrega);
}

// CU19 y CU20
public interface IDevolucionServicio
{
    int Registrar(int contratacionId, Devolucion devolucion);
}

// CU21 y CU22
public interface IPagoServicio
{
    int Registrar(int contratacionId, Pago pago);
    decimal ConsultarSaldo(int contratacionId);
    List<Pago> ObtenerPagos(int contratacionId);
}

// CU23 a CU27 (solo lectura)
public interface IReporteServicio
{
    List<ReporteMasAlquilado> MasAlquilado(DateTime desde, DateTime hasta);
    List<ReporteDisponibilidad> Disponibilidad(DateTime desde, DateTime hasta);
    List<ReporteCliente> ContratacionesPorCliente(DateTime desde, DateTime hasta);
    List<ReporteCuenta> CuentasPorCobrar(bool soloConSaldo);
    List<ReporteIncidencia> IncidenciasDevoluciones(DateTime desde, DateTime hasta);
}
