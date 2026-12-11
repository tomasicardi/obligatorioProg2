/*
  Datos de prueba para la demostración.
  Ejecutar DESPUÉS de 01_Script_Creacion_BD.sql.
  Las fechas se calculan a partir del día en que se ejecuta el script.

  Usuarios para probar (además de admin / Admin123):
    juan    / Cliente123  (cliente Juan Pérez)
    eventos / Cliente123  (cliente Eventos del Sur SA)
*/

use alquiler_audiovisual;
go

declare @hoy date = cast(getdate() as date);

/* ---------- Depósitos ---------- */
insert into deposito(nombre, direccion) values
('Depósito Central','Av. Millán 3000'),
('Depósito Este','Camino Carrasco 4500'),
('Depósito Colonia','Gral. Flores 250');

declare @depCentral integer = (select id_deposito from deposito where nombre='Depósito Central');
declare @depEste integer = (select id_deposito from deposito where nombre='Depósito Este');
declare @depColonia integer = (select id_deposito from deposito where nombre='Depósito Colonia');

/* ---------- Características ---------- */
insert into caracteristica(nombre, unidad) values
('Potencia','W'),
('Luminosidad','lm'),
('Resolución',null),
('Largo','m'),
('Alcance','m');

declare @carPotencia integer = (select id_caracteristica from caracteristica where nombre='Potencia');
declare @carLuz integer = (select id_caracteristica from caracteristica where nombre='Luminosidad');
declare @carResol integer = (select id_caracteristica from caracteristica where nombre='Resolución');
declare @carLargo integer = (select id_caracteristica from caracteristica where nombre='Largo');
declare @carAlcance integer = (select id_caracteristica from caracteristica where nombre='Alcance');

/* ---------- Tipos de equipo ---------- */
insert into tipo_equipo(nombre, descripcion, individualizable) values
('Proyector','Proyector multimedia para eventos',1),
('Parlante activo','Parlante con amplificador incorporado',1),
('Micrófono inalámbrico','Micrófono de mano inalámbrico',1),
('Consola de sonido','Mezcladora digital',1),
('Cable XLR','Cable de audio balanceado',0),
('Silla plegable','Silla para asistentes',0),
('Tarima modular','Módulo de escenario de 1 x 2 m',0);

declare @tProyector integer = (select id_tipo_equipo from tipo_equipo where nombre='Proyector');
declare @tParlante integer = (select id_tipo_equipo from tipo_equipo where nombre='Parlante activo');
declare @tMicrofono integer = (select id_tipo_equipo from tipo_equipo where nombre='Micrófono inalámbrico');
declare @tConsola integer = (select id_tipo_equipo from tipo_equipo where nombre='Consola de sonido');
declare @tCable integer = (select id_tipo_equipo from tipo_equipo where nombre='Cable XLR');
declare @tSilla integer = (select id_tipo_equipo from tipo_equipo where nombre='Silla plegable');
declare @tTarima integer = (select id_tipo_equipo from tipo_equipo where nombre='Tarima modular');

insert into tipo_equipo_caracteristica(id_tipo_equipo, id_caracteristica) values
(@tProyector,@carLuz),
(@tProyector,@carResol),
(@tParlante,@carPotencia),
(@tMicrofono,@carAlcance),
(@tConsola,@carPotencia),
(@tCable,@carLargo);

/* ---------- Equipos individualizados ---------- */
insert into equipo(codigo_serie, marca, modelo, id_tipo_equipo, id_deposito, id_estado) values
('PRY-0001','Epson','EB-X51',@tProyector,@depCentral,4),
('PRY-0002','Epson','EB-X51',@tProyector,@depCentral,1),
('PRY-0003','BenQ','MS560',@tProyector,@depEste,2),
('PRY-0004','BenQ','MS560',@tProyector,@depEste,2),
('PAR-0001','JBL','EON715',@tParlante,@depCentral,1),
('PAR-0002','JBL','EON715',@tParlante,@depCentral,5),
('PAR-0003','JBL','EON715',@tParlante,@depCentral,4),
('PAR-0004','Yamaha','DBR10',@tParlante,@depEste,6),
('PAR-0005','Yamaha','DBR10',@tParlante,@depEste,1),
('MIC-0001','Shure','BLX24',@tMicrofono,@depCentral,1),
('MIC-0002','Shure','BLX24',@tMicrofono,@depCentral,1),
('MIC-0003','Shure','BLX24',@tMicrofono,@depEste,2),
('MIC-0004','Shure','BLX24',@tMicrofono,@depEste,2),
('MIC-0005','Sennheiser','XSW1',@tMicrofono,@depEste,2),
('MIC-0006','Sennheiser','XSW1',@tMicrofono,@depEste,2),
('MIC-0007','Sennheiser','XSW1',@tMicrofono,@depColonia,1),
('CON-0001','Behringer','X32',@tConsola,@depCentral,1),
('CON-0002','Yamaha','MG16',@tConsola,@depColonia,5);

insert into equipo_caracteristica(id_equipo, id_caracteristica, valor)
select id_equipo, @carLuz, '3600' from equipo where codigo_serie in ('PRY-0001','PRY-0002')
union all
select id_equipo, @carLuz, '3800' from equipo where codigo_serie in ('PRY-0003','PRY-0004')
union all
select id_equipo, @carResol, '1024x768' from equipo where codigo_serie like 'PRY-%'
union all
select id_equipo, @carPotencia, '1300' from equipo where codigo_serie in ('PAR-0001','PAR-0002','PAR-0003')
union all
select id_equipo, @carPotencia, '650' from equipo where codigo_serie in ('PAR-0004','PAR-0005')
union all
select id_equipo, @carAlcance, '100' from equipo where codigo_serie like 'MIC-%';

/* ---------- Stock de elementos por cantidad ---------- */
insert into stock_deposito(id_deposito, id_tipo_equipo, cantidad) values
(@depCentral,@tCable,40),
(@depEste,@tCable,15),
(@depCentral,@tSilla,200),
(@depEste,@tSilla,100),
(@depColonia,@tSilla,50),
(@depCentral,@tTarima,20);

/* ---------- Clientes ---------- */
insert into cliente(nombre, telefono, email, direccion) values ('Juan Pérez','099123456','juan.perez@mail.com','Av. Italia 1234');
insert into particular(id_cliente, nroDocumento) values (scope_identity(),'12345678');
declare @cliJuan integer = (select id_cliente from cliente where email='juan.perez@mail.com');

insert into cliente(nombre, telefono, email, direccion) values ('Eventos del Sur SA','24001122','contacto@eventossur.uy','Rambla 5678');
insert into empresa(id_cliente, nroRut) values (scope_identity(),'210000000011');
declare @cliEventos integer = (select id_cliente from cliente where email='contacto@eventossur.uy');

insert into cliente(nombre, telefono, email, direccion) values ('Fundación Música Viva','24005566','info@musicaviva.org','Colonia 910');
insert into organizacion(id_cliente, nroRut, tipoOrganizacion) values (scope_identity(),'210000000022','ONG');
declare @cliFundacion integer = (select id_cliente from cliente where email='info@musicaviva.org');

insert into cliente(nombre, telefono, email, direccion) values ('María González','098765432','maria.gonzalez@mail.com','Bvar. Artigas 456');
insert into particular(id_cliente, nroDocumento) values (scope_identity(),'23456789');
declare @cliMaria integer = (select id_cliente from cliente where email='maria.gonzalez@mail.com');

insert into cliente(nombre, telefono, email, direccion) values ('Congresos Uruguay SRL','26001234','info@congresosuy.com','Plaza Independencia 800');
insert into empresa(id_cliente, nroRut) values (scope_identity(),'210000000033');
declare @cliCongresos integer = (select id_cliente from cliente where email='info@congresosuy.com');

insert into usuario(nombre_usuario, contrasena, rol, id_cliente) values
('juan','Cliente123','CLIENTE',@cliJuan),
('eventos','Cliente123','CLIENTE',@cliEventos);

/* ---------- Tarifas ---------- */
declare @desde date = dateadd(day,-60,@hoy);
declare @evCasamiento integer = (select id_tipo_evento from tipo_evento where nombre='CASAMIENTO');

-- Tarifa vieja del proyector, ya cerrada (queda como historial)
insert into tarifa(precio_diario, vigente_desde, vigente_hasta, dias_desde, dias_hasta, tipoClienteAplica, id_tipo_equipo, id_tipo_evento)
values (1400, dateadd(day,-365,@hoy), dateadd(day,-61,@hoy), 1, null, null, @tProyector, null);

-- Tarifas generales vigentes
insert into tarifa(precio_diario, vigente_desde, dias_desde, id_tipo_equipo) values
(1500,@desde,1,@tProyector),
(1200,@desde,1,@tParlante),
(400,@desde,1,@tMicrofono),
(2500,@desde,1,@tConsola),
(50,@desde,1,@tCable),
(30,@desde,1,@tSilla),
(300,@desde,1,@tTarima);

-- Tarifas especiales
insert into tarifa(precio_diario, vigente_desde, dias_desde, dias_hasta, tipoClienteAplica, id_tipo_equipo, id_tipo_evento) values
(1300,@desde,1,null,'EMPRESA',@tProyector,null),
(1200,@desde,3,null,null,@tProyector,null),
(1000,@desde,1,null,null,@tParlante,@evCasamiento);

declare @tarProyector integer = (select id_tarifa from tarifa where id_tipo_equipo=@tProyector and vigente_hasta is null and tipoClienteAplica is null and dias_desde=1 and id_tipo_evento is null);
declare @tarProyectorEmpresa integer = (select id_tarifa from tarifa where id_tipo_equipo=@tProyector and tipoClienteAplica='EMPRESA');
declare @tarParlante integer = (select id_tarifa from tarifa where id_tipo_equipo=@tParlante and id_tipo_evento is null);
declare @tarMicrofono integer = (select id_tarifa from tarifa where id_tipo_equipo=@tMicrofono);
declare @tarCable integer = (select id_tarifa from tarifa where id_tipo_equipo=@tCable);
declare @tarSilla integer = (select id_tarifa from tarifa where id_tipo_equipo=@tSilla);
declare @tarTarima integer = (select id_tarifa from tarifa where id_tipo_equipo=@tTarima);

declare @evCongreso integer = (select id_tipo_evento from tipo_evento where nombre='CONGRESO');
declare @evFiesta integer = (select id_tipo_evento from tipo_evento where nombre='FIESTA');
declare @evConferencia integer = (select id_tipo_evento from tipo_evento where nombre='CONFERENCIA');
declare @evRecital integer = (select id_tipo_evento from tipo_evento where nombre='RECITAL');
declare @modDeposito integer = (select id_modalidad from modalidad where nombre='EN DEPOSITO');
declare @modEvento integer = (select id_modalidad from modalidad where nombre='EN EL EVENTO');
declare @modTransporte integer = (select id_modalidad from modalidad where nombre='MEDIANTE TRANSPORTE');

declare @sol integer;
declare @con integer;
declare @dev integer;
declare @inc integer;

/* ---------- Solicitud PENDIENTE (Juan, casamiento) ---------- */
insert into solicitud(fecha_solicitud, fecha_evento, ubicacion, hora_inicio, hora_fin, cant_asistentes, id_cliente, id_tipo_evento, id_estado_solicitud)
values (@hoy, dateadd(day,20,@hoy), 'Salón Las Acacias, Colonia', '20:00', '23:59', 120, @cliJuan, @evCasamiento, 1);
set @sol = scope_identity();
insert into solicitud_tipo_equipo(id_solicitud, id_tipo_equipo, cantidad) values (@sol,@tProyector,1),(@sol,@tParlante,2),(@sol,@tSilla,80);

/* ---------- Solicitud MODIFICADA (Eventos del Sur, congreso) ---------- */
insert into solicitud(fecha_solicitud, fecha_evento, ubicacion, hora_inicio, hora_fin, cant_asistentes, id_cliente, id_tipo_evento, id_estado_solicitud)
values (dateadd(day,-3,@hoy), dateadd(day,10,@hoy), 'Hotel Radisson, Montevideo', '09:00', '18:00', 250, @cliEventos, @evCongreso, 3);
set @sol = scope_identity();
insert into solicitud_tipo_equipo(id_solicitud, id_tipo_equipo, cantidad) values (@sol,@tProyector,2),(@sol,@tMicrofono,4),(@sol,@tCable,10);

/* ---------- Solicitud RECHAZADA y CANCELADA ---------- */
insert into solicitud(fecha_solicitud, fecha_evento, ubicacion, hora_inicio, hora_fin, cant_asistentes, id_cliente, id_tipo_evento, id_estado_solicitud)
values (dateadd(day,-5,@hoy), dateadd(day,30,@hoy), 'Club Social, Carmelo', '21:00', '23:00', 60, @cliJuan, @evFiesta, 4);
set @sol = scope_identity();
insert into solicitud_tipo_equipo(id_solicitud, id_tipo_equipo, cantidad) values (@sol,@tParlante,4);

insert into solicitud(fecha_solicitud, fecha_evento, ubicacion, hora_inicio, hora_fin, cant_asistentes, id_cliente, id_tipo_evento, id_estado_solicitud)
values (dateadd(day,-2,@hoy), dateadd(day,40,@hoy), 'Quinta El Ombú, Nueva Helvecia', '19:00', '23:30', 90, @cliMaria, @evCasamiento, 5);
set @sol = scope_identity();
insert into solicitud_tipo_equipo(id_solicitud, id_tipo_equipo, cantidad) values (@sol,@tSilla,90);

/* ---------- Contratación FINALIZADA con devolución e incidencias (Fundación, recital) ---------- */
insert into solicitud(fecha_solicitud, fecha_evento, ubicacion, hora_inicio, hora_fin, cant_asistentes, id_cliente, id_tipo_evento, id_estado_solicitud)
values (dateadd(day,-40,@hoy), dateadd(day,-20,@hoy), 'Teatro Bastión del Carmen', '20:00', '23:00', 300, @cliFundacion, @evRecital, 2);
set @sol = scope_identity();
insert into solicitud_tipo_equipo(id_solicitud, id_tipo_equipo, cantidad) values (@sol,@tParlante,2),(@sol,@tMicrofono,2),(@sol,@tCable,10);

insert into contratacion(fecha_contratacion, fecha_inicio, fecha_fin, id_solicitud)
values (dateadd(day,-35,@hoy), dateadd(day,-21,@hoy), dateadd(day,-19,@hoy), @sol);
set @con = scope_identity();
insert into item_contratacion(id_contratacion, id_tipo_equipo, cantidad, id_tarifa) values
(@con,@tParlante,2,@tarParlante),(@con,@tMicrofono,2,@tarMicrofono),(@con,@tCable,10,@tarCable);
insert into asignacion(id_contratacion, id_equipo, fecha_asignacion, vigente)
select @con, id_equipo, dateadd(day,-22,@hoy), 1 from equipo where codigo_serie in ('PAR-0001','PAR-0002','MIC-0001','MIC-0002');
insert into entrega(fecha_hora, observaciones, id_contratacion, id_modalidad)
values (dateadd(hour,10,cast(dateadd(day,-21,@hoy) as datetime)), 'Se entregó en el teatro', @con, @modTransporte);
insert into devolucion(fecha_hora, observaciones, id_contratacion, id_modalidad)
values (dateadd(hour,12,cast(dateadd(day,-19,@hoy) as datetime)), 'Un parlante golpeado y faltan dos cables', @con, @modDeposito);
set @dev = scope_identity();

insert into incidencia(cantidad_afectada, descripcion, id_devolucion, id_tipo_incidencia, id_equipo, id_tipo_equipo)
values (1, 'Gabinete roto', @dev, 1, (select id_equipo from equipo where codigo_serie='PAR-0002'), null);
set @inc = scope_identity();
insert into cargo_adicional(concepto, monto, fecha, id_contratacion, id_incidencia) values ('Reparación de parlante', 3000, dateadd(day,-19,@hoy), @con, @inc);
insert into mantenimiento(fecha, motivo, tipo, id_equipo, id_incidencia)
values (dateadd(day,-19,@hoy), 'Gabinete roto en devolución', 'CORRECTIVO', (select id_equipo from equipo where codigo_serie='PAR-0002'), @inc);

insert into incidencia(cantidad_afectada, descripcion, id_devolucion, id_tipo_incidencia, id_equipo, id_tipo_equipo)
values (2, 'No se devolvieron 2 cables', @dev, 2, null, @tCable);
set @inc = scope_identity();
insert into cargo_adicional(concepto, monto, fecha, id_contratacion, id_incidencia) values ('Reposición de cables', 200, dateadd(day,-19,@hoy), @con, @inc);

insert into incidencia(cantidad_afectada, descripcion, id_devolucion, id_tipo_incidencia, id_equipo, id_tipo_equipo)
values (1, 'Ruido en la señal', @dev, 3, (select id_equipo from equipo where codigo_serie='MIC-0002'), null);
set @inc = scope_identity();
insert into mantenimiento(fecha, fecha_fin, motivo, trabajo_realizado, resultado, costo, tipo, id_equipo, id_incidencia)
values (dateadd(day,-19,@hoy), dateadd(day,-10,@hoy), 'Ruido en la señal', 'Cambio de antena', 'Reparado', 800, 'CORRECTIVO', (select id_equipo from equipo where codigo_serie='MIC-0002'), @inc);

insert into pago(fecha, monto, id_contratacion) values (dateadd(day,-21,@hoy),5000,@con),(dateadd(day,-15,@hoy),2000,@con);

/* ---------- Contratación ENTREGADA, en curso (María, fiesta) ---------- */
insert into solicitud(fecha_solicitud, fecha_evento, ubicacion, hora_inicio, hora_fin, cant_asistentes, id_cliente, id_tipo_evento, id_estado_solicitud)
values (dateadd(day,-10,@hoy), @hoy, 'Casa de fiestas Arcoíris', '21:00', '23:59', 80, @cliMaria, @evFiesta, 2);
set @sol = scope_identity();
insert into solicitud_tipo_equipo(id_solicitud, id_tipo_equipo, cantidad) values (@sol,@tProyector,1),(@sol,@tParlante,1),(@sol,@tTarima,4);

insert into contratacion(fecha_contratacion, fecha_inicio, fecha_fin, id_solicitud)
values (dateadd(day,-8,@hoy), dateadd(day,-1,@hoy), dateadd(day,1,@hoy), @sol);
set @con = scope_identity();
insert into item_contratacion(id_contratacion, id_tipo_equipo, cantidad, id_tarifa) values
(@con,@tProyector,1,@tarProyector),(@con,@tParlante,1,@tarParlante),(@con,@tTarima,4,@tarTarima);
insert into asignacion(id_contratacion, id_equipo, fecha_asignacion, vigente)
select @con, id_equipo, dateadd(day,-2,@hoy), 1 from equipo where codigo_serie in ('PRY-0001','PAR-0003');
insert into entrega(fecha_hora, observaciones, id_contratacion, id_modalidad)
values (dateadd(hour,15,cast(dateadd(day,-1,@hoy) as datetime)), null, @con, @modEvento);
insert into pago(fecha, monto, id_contratacion) values (dateadd(day,-8,@hoy),3000,@con);

/* ---------- Contratación con unidades RESERVADAS, todavía sin entregar (Congresos Uruguay) ---------- */
insert into solicitud(fecha_solicitud, fecha_evento, ubicacion, hora_inicio, hora_fin, cant_asistentes, id_cliente, id_tipo_evento, id_estado_solicitud)
values (dateadd(day,-6,@hoy), dateadd(day,2,@hoy), 'Torre Ejecutiva, Montevideo', '08:30', '17:30', 150, @cliCongresos, @evConferencia, 2);
set @sol = scope_identity();
insert into solicitud_tipo_equipo(id_solicitud, id_tipo_equipo, cantidad) values (@sol,@tProyector,2),(@sol,@tMicrofono,4),(@sol,@tSilla,100);

insert into contratacion(fecha_contratacion, fecha_inicio, fecha_fin, id_solicitud)
values (dateadd(day,-5,@hoy), dateadd(day,1,@hoy), dateadd(day,3,@hoy), @sol);
set @con = scope_identity();
insert into item_contratacion(id_contratacion, id_tipo_equipo, cantidad, id_tarifa) values
(@con,@tProyector,2,@tarProyectorEmpresa),(@con,@tMicrofono,4,@tarMicrofono),(@con,@tSilla,100,@tarSilla);
insert into asignacion(id_contratacion, id_equipo, fecha_asignacion, vigente)
select @con, id_equipo, dateadd(day,-1,@hoy), 1 from equipo where codigo_serie in ('PRY-0003','PRY-0004','MIC-0003','MIC-0004','MIC-0005','MIC-0006');

/* ---------- Mantenimiento preventivo abierto ---------- */
insert into mantenimiento(fecha, motivo, tipo, id_equipo)
values (dateadd(day,-3,@hoy), 'Revisión anual', 'PREVENTIVO', (select id_equipo from equipo where codigo_serie='CON-0002'));
go
