# Historias de Usuario — Envíos Rápidos GT

## HU-01: Registro de clientes

**Como** operador del sistema,
**quiero** registrar clientes con sus datos personales,
**para** poder asociarlos como remitentes o destinatarios en los envíos.

**Criterios de aceptación:**

* El sistema debe permitir registrar nombre, teléfono, dirección, NIT y tipo de cliente.
* El cliente debe guardarse correctamente en la base de datos.
* El sistema debe permitir consultar la lista de clientes registrados.

---

## HU-02: Consulta de clientes

**Como** operador del sistema,
**quiero** consultar todos los clientes registrados,
**para** verificar la información antes de crear un envío.

**Criterios de aceptación:**

* El sistema debe mostrar todos los clientes existentes.
* Cada cliente debe mostrar su identificador, nombre, teléfono, dirección, NIT y tipo de cliente.
* Si no existen clientes, el sistema debe devolver una lista vacía.

---

## HU-03: Registro de envíos

**Como** operador del sistema,
**quiero** registrar un nuevo envío,
**para** controlar el traslado de paquetes entre un remitente y un destinatario.

**Criterios de aceptación:**

* El sistema debe solicitar remitente, destinatario, peso, origen y destino.
* El envío debe iniciar con el estado “Registrado”.
* El sistema debe guardar la información del envío en la base de datos.

---

## HU-04: Generación automática de código de rastreo

**Como** cliente,
**quiero** que cada envío tenga un código de rastreo único,
**para** poder consultar el estado de mi paquete.

**Criterios de aceptación:**

* El sistema debe generar un código con el formato `ENV-YYYYMMDD-XXXX`.
* El código de rastreo no debe repetirse.
* El código debe guardarse junto con la información del envío.

---

## HU-05: Cálculo automático de tarifa

**Como** operador del sistema,
**quiero** que la tarifa del envío se calcule automáticamente según el peso,
**para** evitar errores en el cobro del servicio.

**Criterios de aceptación:**

* Si el peso es menor o igual a 1 kg, la tarifa debe ser Q25.00.
* Si el peso está entre 1.01 kg y 5 kg, la tarifa debe ser Q45.00.
* Si el peso está entre 5.01 kg y 10 kg, la tarifa debe ser Q75.00.
* Si el peso es mayor a 10 kg, la tarifa debe ser Q100.00.

---

## HU-06: Aplicación de descuento por NIT válido

**Como** cliente con NIT válido,
**quiero** recibir un descuento en el costo del envío,
**para** obtener un beneficio por registrar mis datos correctamente.

**Criterios de aceptación:**

* Si el cliente tiene un NIT válido, el sistema debe aplicar un 5% de descuento.
* Si el NIT es “CF” o está vacío, no se debe aplicar descuento.
* El sistema debe mostrar tarifa base, descuento y total a pagar.

---

## HU-07: Consulta de envío por código de rastreo

**Como** cliente,
**quiero** consultar mi envío usando el código de rastreo,
**para** conocer el estado actual de mi paquete.

**Criterios de aceptación:**

* El sistema debe permitir buscar un envío por código de rastreo.
* Si el código existe, debe mostrar la información del envío.
* Si el código no existe, debe mostrar un mensaje indicando que no fue encontrado.

---

## HU-08: Actualización de estado del envío

**Como** operador del sistema,
**quiero** actualizar el estado de un envío,
**para** reflejar el avance del paquete durante el proceso de entrega.

**Criterios de aceptación:**

* El sistema debe permitir cambiar el estado del envío.
* El cambio de estado debe respetar el flujo permitido.
* Los estados válidos son: Registrado, EnTransito, EnReparto, Entregado, EnDevolucion y Devuelto.

---

## HU-09: Registro de intentos fallidos de entrega

**Como** repartidor,
**quiero** registrar intentos fallidos de entrega,
**para** controlar los casos en los que no se pudo entregar el paquete.

**Criterios de aceptación:**

* El sistema debe aumentar el contador de intentos fallidos.
* El máximo permitido debe ser de 3 intentos.
* Al llegar al tercer intento fallido, el envío debe cambiar automáticamente a “EnDevolucion”.

---

## HU-10: Consulta del historial del envío y reporte de eficiencia

**Como** administrador,
**quiero** consultar el historial de estados y el reporte de eficiencia,
**para** auditar el proceso de entrega y evaluar el rendimiento del sistema.

**Criterios de aceptación:**

* El sistema debe guardar cada cambio de estado en el historial.
* El historial debe mostrar estado anterior, estado nuevo, ubicación, fecha y notas.
* El sistema debe generar un reporte con datos generales de eficiencia, como total de envíos, entregados, devueltos y porcentaje de entregas exitosas.
