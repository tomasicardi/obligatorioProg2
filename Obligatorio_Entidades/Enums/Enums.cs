namespace Obligatorio_Entidades;

// Los valores coinciden con los id de la tabla estado_equipo
public enum EstadoUnidad
{
    Disponible = 1,
    Reservado = 2,
    EnPreparacion = 3,
    Alquilado = 4,
    EnMantenimiento = 5,
    FueraDeServicio = 6
}

public enum TipoCliente
{
    Particular,
    Empresa,
    Organizacion
}

// Los valores coinciden con los id de la tabla estado_solicitud
public enum EstadoSolicitud
{
    Pendiente = 1,
    Aceptada = 2,
    Modificada = 3,
    Rechazada = 4,
    Cancelada = 5
}

public enum RolUsuario
{
    Administrador,
    Cliente
}

public enum TipoMantenimiento
{
    Preventivo,
    Correctivo
}

public enum EstadoContratacion
{
    PendienteDeEntrega,
    Entregada,
    Finalizada,
    Cancelada
}
