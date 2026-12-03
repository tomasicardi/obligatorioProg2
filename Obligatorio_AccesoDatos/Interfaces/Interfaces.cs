using System;
using System.Collections.Generic;
using System.Text;
using Obligatorio_Entidades;

namespace Obligatorio_AccesoDatos;

public interface IRepositorio<T> where T : class
{
    int Alta(T entidad);
    void Modificar(T entidad);
    T ObtenerPorId(int id);
    List<T> ObtenerTodos();
}

public interface IClienteRepositorio : IRepositorio<Cliente>
{
    Cliente BuscarPorDocumento(string documentoORut);
    List<Cliente> BuscarPorNombre(string nombre);
    bool ExisteDocumento(string documentoORut, int? excluirId);
    bool ExisteEmail(string email, int? excluirId);
    void Desactivar(int id);
}

public interface IDepositoRepositorio : IRepositorio<Deposito>
{
    bool ExisteNombre(string nombre, int? excluirId);
    bool TieneUnidadesOStock(int id);
    void Desactivar(int id);
}

public interface ITipoEquipamientoRepositorio : IRepositorio<TipoEquipamiento>
{
    bool ExisteNombre(string nombre, int? excluirId);
    List<Caracteristica> ObtenerCaracteristicas(int tipoId);
    void GuardarCaracteristicas(int tipoId, List<int> caracteristicaIds);
    bool EstaEnUso(int tipoId);
    void Desactivar(int id);
}

public interface ICatalogoRepositorio<T> : IRepositorio<T> where T : class
{
    bool ExisteNombre(string nombre, int? excluirId);
    bool EstaEnUso(int id);
    void Baja(int id);
}

public interface IUnidadRepositorio : IRepositorio<Unidad>
{
    bool ExisteCodigoSerie(string codigoSerie, int? excluirId);
    List<Unidad> Buscar(int? tipoId, int? depositoId, EstadoUnidad? estado);
    List<Unidad> ObtenerLibresEnPeriodo(int tipoId, DateTime desde, DateTime hasta);
    int ContarOperativas(int tipoId);
    void CambiarEstado(int unidadId, EstadoUnidad nuevo);
}

public interface IStockRepositorio
{
    void Guardar(StockDeposito stock);
    StockDeposito Obtener(int depositoId, int tipoId);
    List<StockDeposito> ObtenerTodos();
    List<StockDeposito> ObtenerPorTipo(int tipoId);
    int ObtenerTotal(int tipoId);
}

public interface IMantenimientoRepositorio : IRepositorio<Mantenimiento>
{
    List<Mantenimiento> Buscar(int? unidadId, bool soloAbiertos);
    Mantenimiento ObtenerAbiertoPorUnidad(int unidadId);
    void Finalizar(Mantenimiento mantenimiento, EstadoUnidad estadoFinal);
}

public interface ITarifaRepositorio : IRepositorio<Tarifa>
{
    List<Tarifa> ObtenerPorTipo(int? tipoId);
    List<Tarifa> ObtenerVigentes(int tipoId, DateTime fecha);
    void CerrarVigencia(int tarifaId, DateTime hasta);
}

public interface ISolicitudRepositorio : IRepositorio<Solicitud>
{
    List<Solicitud> Buscar(int? clienteId, EstadoSolicitud? estado);
    void CambiarEstado(int solicitudId, EstadoSolicitud nuevo);
}

public interface IContratacionRepositorio
{
    int Crear(Contratacion contratacion);
    Contratacion ObtenerPorId(int id);
    Contratacion ObtenerPorSolicitud(int solicitudId);
    List<Contratacion> Buscar(int? clienteId);
    int ObtenerCantidadComprometida(int tipoId, DateTime desde, DateTime hasta);
    bool ClienteTieneContratacionesSinDevolver(int clienteId);
    void AsignarUnidades(int contratacionId, List<int> unidadIds, DateTime fecha);
    void SustituirUnidad(int contratacionId, int unidadAnteriorId, int unidadNuevaId, string motivo, EstadoUnidad estadoUnidadAnterior, DateTime fecha);
    void CambiarEstadoUnidadesAsignadas(int contratacionId, EstadoUnidad nuevo);
    void RegistrarEntrega(int contratacionId, Entrega entrega);
    void Cancelar(int contratacionId);
}

public interface IDevolucionRepositorio
{
    int Registrar(int contratacionId, Devolucion devolucion, Dictionary<int, EstadoUnidad> estadosUnidades, List<StockDeposito> descuentosStock);
    Devolucion ObtenerPorContratacion(int contratacionId);
}

public interface IPagoRepositorio
{
    int Alta(int contratacionId, Pago pago);
    List<Pago> ObtenerPorContratacion(int contratacionId);
    decimal ObtenerTotalPagado(int contratacionId);
}

public interface IUsuarioRepositorio
{
    int Alta(Usuario usuario);
    int AltaConCliente(Usuario usuario, Cliente cliente);
    Usuario ObtenerPorNombreUsuario(string nombreUsuario);
    Usuario ObtenerPorCliente(int clienteId);
    bool ExisteNombreUsuario(string nombreUsuario);
}

public interface IReporteRepositorio
{
    List<ReporteMasAlquilado> MasAlquilado(DateTime desde, DateTime hasta);
    List<ReporteDisponibilidad> Disponibilidad(DateTime desde, DateTime hasta);
    List<ReporteCliente> ContratacionesPorCliente(DateTime desde, DateTime hasta);
    List<ReporteCuenta> CuentasPorCobrar(bool soloConSaldo);
    List<ReporteIncidencia> IncidenciasDevoluciones(DateTime desde, DateTime hasta);
}
