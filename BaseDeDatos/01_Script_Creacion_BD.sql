create database alquiler_audiovisual;


use alquiler_audiovisual;


create table cliente(
id_cliente integer identity(1,1) primary key,
nombre varchar(50) not null,
telefono varchar(15) not null,
email varchar(50) unique not null,
direccion varchar(60),
activo integer default 1 check(activo=0 or activo=1) not null
);

create table particular(
id_cliente integer primary key,
nroDocumento varchar(8) unique not null,

foreign key(id_cliente) references cliente(id_cliente)
);

create table empresa(
id_cliente integer primary key,
nroRut varchar(12) unique not null,

foreign key(id_cliente) references cliente(id_cliente)
);

create table organizacion(
id_cliente integer primary key,
nroRut varchar(12) unique not null,
tipoOrganizacion varchar(30) not null,

foreign key(id_cliente) references cliente(id_cliente)
);

create table tipo_evento(
id_tipo_evento integer identity(1,1) primary key,
nombre varchar(30) unique not null
);

create table estado_solicitud(
id_estado_solicitud integer primary key,
nombre varchar(20) unique not null check(nombre in('PENDIENTE','ACEPTADA','MODIFICADA','RECHAZADA','CANCELADA'))
);

create table solicitud(
id_solicitud integer identity(1,1) primary key,
fecha_solicitud date default getdate() not null,
fecha_evento date not null,
ubicacion varchar(60) not null,
hora_inicio time not null,
hora_fin time not null,
cant_asistentes integer check(cant_asistentes>0),
id_cliente integer not null,
id_tipo_evento integer not null,
id_estado_solicitud integer not null,

check(fecha_evento>=fecha_solicitud),
check(hora_fin>hora_inicio),
foreign key(id_cliente) references cliente(id_cliente),
foreign key(id_tipo_evento) references tipo_evento(id_tipo_evento),
foreign key(id_estado_solicitud) references estado_solicitud(id_estado_solicitud)
);

create table tipo_equipo(
id_tipo_equipo integer identity(1,1) primary key,
nombre varchar(30) unique not null,
descripcion varchar(100),
individualizable integer check(individualizable=0 or individualizable=1) not null,
activo integer default 1 check(activo=0 or activo=1) not null
);

create table solicitud_tipo_equipo(
id_solicitud integer not null,
id_tipo_equipo integer not null,
cantidad integer check(cantidad>0) not null,

primary key(id_solicitud,id_tipo_equipo),
foreign key(id_solicitud) references solicitud(id_solicitud),
foreign key(id_tipo_equipo) references tipo_equipo(id_tipo_equipo)
);

create table contratacion(
id_contratacion integer identity(1,1) primary key,
fecha_contratacion date default getdate() not null,
fecha_inicio date not null,
fecha_fin date not null,
id_solicitud integer unique not null,

check(fecha_fin>=fecha_inicio),
foreign key(id_solicitud) references solicitud(id_solicitud)
);

create table tarifa(
id_tarifa integer identity(1,1) primary key,
precio_diario money check(precio_diario>0) not null,
vigente_desde date not null,
vigente_hasta date,
dias_desde integer default 1 check(dias_desde>=1) not null,
dias_hasta integer,
tipoClienteAplica varchar(15) check(tipoClienteAplica in('PARTICULAR','EMPRESA','ORGANIZACION')),
id_tipo_equipo integer not null,
id_tipo_evento integer,

check(vigente_hasta>=vigente_desde),
check(dias_hasta>=dias_desde),
foreign key(id_tipo_equipo) references tipo_equipo(id_tipo_equipo),
foreign key(id_tipo_evento) references tipo_evento(id_tipo_evento)
);

create table item_contratacion(
id_contratacion integer not null,
id_tipo_equipo integer not null,
cantidad integer check(cantidad>0) not null,
id_tarifa integer not null,

primary key(id_contratacion,id_tipo_equipo),
foreign key(id_contratacion) references contratacion(id_contratacion),
foreign key(id_tipo_equipo) references tipo_equipo(id_tipo_equipo),
foreign key(id_tarifa) references tarifa(id_tarifa)
);

create table deposito(
id_deposito integer identity(1,1) primary key,
nombre varchar(30) unique not null,
direccion varchar(60) not null,
activo integer default 1 check(activo=0 or activo=1) not null
);

create table estado_equipo(
id_estado integer primary key,
nombre varchar(20) unique not null check(nombre in('DISPONIBLE','RESERVADO','EN PREPARACION','ALQUILADO','EN MANTENIMIENTO','FUERA DE SERVICIO'))
);

create table proveedor(
id_proveedor integer identity(1,1) primary key,
nombre varchar(50) not null,
contacto varchar(50),
telefono varchar(15)
);

create table adquisicion(
id_adquisicion integer identity(1,1) primary key,
fecha date not null,
id_proveedor integer not null,

foreign key(id_proveedor) references proveedor(id_proveedor)
);

create table item_adquisicion(
id_item_adq integer identity(1,1) primary key,
descripcion_repuesto varchar(100),
cantidad integer check(cantidad>0) not null,
costo_unitario money check(costo_unitario>0) not null,
id_adquisicion integer not null,
id_tipo_equipo integer,

foreign key(id_adquisicion) references adquisicion(id_adquisicion),
foreign key(id_tipo_equipo) references tipo_equipo(id_tipo_equipo)
);

create table equipo(
id_equipo integer identity(1,1) primary key,
codigo_serie varchar(30) unique not null,
marca varchar(30),
modelo varchar(30),
id_tipo_equipo integer not null,
id_deposito integer not null,
id_estado integer not null,
id_item_adq integer,

foreign key(id_tipo_equipo) references tipo_equipo(id_tipo_equipo),
foreign key(id_deposito) references deposito(id_deposito),
foreign key(id_estado) references estado_equipo(id_estado),
foreign key(id_item_adq) references item_adquisicion(id_item_adq)
);

create table traslado_temporal(
id_equipo integer not null,
id_deposito integer not null,
fecha_desde date not null,
fecha_hasta date,

primary key(id_equipo,id_deposito,fecha_desde),
check(fecha_hasta>=fecha_desde),
foreign key(id_equipo) references equipo(id_equipo),
foreign key(id_deposito) references deposito(id_deposito)
);

create table stock_deposito(
id_deposito integer not null,
id_tipo_equipo integer not null,
cantidad integer check(cantidad>=0) not null,

primary key(id_deposito,id_tipo_equipo),
foreign key(id_deposito) references deposito(id_deposito),
foreign key(id_tipo_equipo) references tipo_equipo(id_tipo_equipo)
);

create table caracteristica(
id_caracteristica integer identity(1,1) primary key,
nombre varchar(30) unique not null,
unidad varchar(15)
);

create table tipo_equipo_caracteristica(
id_tipo_equipo integer not null,
id_caracteristica integer not null,

primary key(id_tipo_equipo,id_caracteristica),
foreign key(id_tipo_equipo) references tipo_equipo(id_tipo_equipo),
foreign key(id_caracteristica) references caracteristica(id_caracteristica)
);

create table equipo_caracteristica(
id_equipo integer not null,
id_caracteristica integer not null,
valor varchar(30) not null,

primary key(id_equipo,id_caracteristica),
foreign key(id_equipo) references equipo(id_equipo),
foreign key(id_caracteristica) references caracteristica(id_caracteristica)
);

create table modalidad(
id_modalidad integer identity(1,1) primary key,
nombre varchar(30) unique not null
);

create table entrega(
id_entrega integer identity(1,1) primary key,
fecha_hora datetime not null,
observaciones varchar(200),
id_contratacion integer not null,
id_modalidad integer not null,

foreign key(id_contratacion) references contratacion(id_contratacion),
foreign key(id_modalidad) references modalidad(id_modalidad)
);

create table devolucion(
id_devolucion integer identity(1,1) primary key,
fecha_hora datetime not null,
observaciones varchar(200),
id_contratacion integer not null,
id_modalidad integer not null,

foreign key(id_contratacion) references contratacion(id_contratacion),
foreign key(id_modalidad) references modalidad(id_modalidad)
);

create table asignacion(
id_contratacion integer not null,
id_equipo integer not null,
fecha_asignacion date not null,
vigente integer default 1 check(vigente=0 or vigente=1) not null,
motivo_sustitucion varchar(100),

primary key(id_contratacion,id_equipo,fecha_asignacion),
foreign key(id_contratacion) references contratacion(id_contratacion),
foreign key(id_equipo) references equipo(id_equipo)
);

create table tipo_incidencia(
id_tipo_incidencia integer identity(1,1) primary key,
nombre varchar(30) unique not null
);

create table incidencia(
id_incidencia integer identity(1,1) primary key,
cantidad_afectada integer default 1 check(cantidad_afectada>0) not null,
descripcion varchar(200),
id_devolucion integer not null,
id_tipo_incidencia integer not null,
id_equipo integer,
id_tipo_equipo integer,

check(id_equipo is not null or id_tipo_equipo is not null),
foreign key(id_devolucion) references devolucion(id_devolucion),
foreign key(id_tipo_incidencia) references tipo_incidencia(id_tipo_incidencia),
foreign key(id_equipo) references equipo(id_equipo),
foreign key(id_tipo_equipo) references tipo_equipo(id_tipo_equipo)
);

create table mantenimiento(
id_mantenimiento integer identity(1,1) primary key,
fecha date not null,
fecha_fin date,
motivo varchar(100) not null,
trabajo_realizado varchar(200),
resultado varchar(100),
costo money check(costo>=0),
tipo varchar(12) check(tipo in('PREVENTIVO','CORRECTIVO')) not null,
id_equipo integer not null,
id_incidencia integer,

check(fecha_fin>=fecha),
foreign key(id_equipo) references equipo(id_equipo),
foreign key(id_incidencia) references incidencia(id_incidencia)
);

create table pago(
id_pago integer identity(1,1) primary key,
fecha date not null,
monto money check(monto>0) not null,
id_contratacion integer not null,

foreign key(id_contratacion) references contratacion(id_contratacion)
);

create table cargo_adicional(
id_cargo integer identity(1,1) primary key,
concepto varchar(100) not null,
monto money check(monto>0) not null,
fecha date not null,
id_contratacion integer not null,
id_incidencia integer,

foreign key(id_contratacion) references contratacion(id_contratacion),
foreign key(id_incidencia) references incidencia(id_incidencia)
);

create table aspecto_valoracion(
id_aspecto integer primary key,
nombre varchar(30) unique not null
);

create table valoracion(
id_valoracion integer identity(1,1) primary key,
fecha date not null,
puntuacion integer check(puntuacion between 1 and 5) not null,
comentario varchar(200),
id_contratacion integer not null,
id_aspecto integer not null,

unique(id_contratacion,id_aspecto),
foreign key(id_contratacion) references contratacion(id_contratacion),
foreign key(id_aspecto) references aspecto_valoracion(id_aspecto)
);

create table usuario(
id_usuario integer identity(1,1) primary key,
nombre_usuario varchar(30) unique not null,
contrasena varchar(64) not null,
rol varchar(15) check(rol in('ADMINISTRADOR','CLIENTE')) not null,
id_cliente integer,
activo integer default 1 check(activo=0 or activo=1) not null,

check((rol='ADMINISTRADOR' and id_cliente is null) or (rol='CLIENTE' and id_cliente is not null)),
foreign key(id_cliente) references cliente(id_cliente)
);
go

/* Datos fijos que usa la aplicación.
   Los id de estado_solicitud, estado_equipo y tipo_incidencia coinciden con los enum de C#. */

insert into estado_solicitud(id_estado_solicitud, nombre) values
(1,'PENDIENTE'),
(2,'ACEPTADA'),
(3,'MODIFICADA'),
(4,'RECHAZADA'),
(5,'CANCELADA');

insert into estado_equipo(id_estado, nombre) values
(1,'DISPONIBLE'),
(2,'RESERVADO'),
(3,'EN PREPARACION'),
(4,'ALQUILADO'),
(5,'EN MANTENIMIENTO'),
(6,'FUERA DE SERVICIO');

set identity_insert tipo_incidencia on;
insert into tipo_incidencia(id_tipo_incidencia, nombre) values
(1,'DAÑO'),
(2,'FALTANTE'),
(3,'REQUIERE MANTENIMIENTO');
set identity_insert tipo_incidencia off;

insert into modalidad(nombre) values
('EN DEPOSITO'),
('EN EL EVENTO'),
('MEDIANTE TRANSPORTE');

insert into tipo_evento(nombre) values
('CASAMIENTO'),
('CONGRESO'),
('FIESTA'),
('CONFERENCIA'),
('RECITAL');

insert into aspecto_valoracion(id_aspecto, nombre) values
(1,'ALQUILER EN GENERAL'),
(2,'ESTADO DEL EQUIPO');

/* Usuario administrador inicial: admin / Admin123
   La contraseña se guarda con hash SHA-256 (nunca en texto plano). */
insert into usuario(nombre_usuario, contrasena, rol, id_cliente) values
('admin','3B612C75A7B5048A435FB6EC81E52FF92D6D795A8B5A9C17070F6A63C97A53B2','ADMINISTRADOR',null);
go
