# Historias de usuario

## 1. Registrar cliente
Como operador del sistema, quiero registrar clientes para guardar los datos del remitente o destinatario de un envío.

**Criterios de aceptación:**
- El sistema debe solicitar nombre, teléfono, dirección y NIT.
- El cliente debe guardarse correctamente.
- El sistema debe permitir listar los clientes registrados.

## 2. Registrar envío
Como operador del sistema, quiero registrar un envío para controlar el traslado del paquete desde la oficina origen hasta su destino.

**Criterios de aceptación:**
- El envío debe tener remitente, destinatario, peso, origen y destino.
- El sistema debe generar automáticamente la tarifa.
- El estado inicial debe ser Registrado.

## 3. Generar código de rastreo
Como sistema, quiero generar un código de rastreo automático para identificar cada envío de forma única.

**Criterios de aceptación:**
- El código debe usar el formato ENV-YYYYMMDD-XXXX.
- El código debe generarse al crear el envío.
- El código no debe repetirse.

## 4. Consultar envío por código
Como cliente, quiero consultar mi envío por código de rastreo para conocer el estado actual del paquete.

**Criterios de aceptación:**
- El sistema debe buscar por código de rastreo.
- El sistema debe mostrar estado, ubicación y datos principales del envío.
- Si no existe el código, debe mostrar un mensaje claro.

## 5. Actualizar estado del envío
Como operador, quiero actualizar el estado del envío para registrar el avance del paquete.

**Criterios de aceptación:**
- El sistema debe permitir cambiar de Registrado a EnTransito.
- El sistema debe permitir cambiar de EnTransito a EnReparto.
- El sistema debe guardar la ubicación donde se actualizó el estado.

## 6. Validar flujo de estados
Como administrador, quiero que los estados avancen solo en el orden permitido para evitar errores en el seguimiento.

**Criterios de aceptación:**
- El sistema no debe permitir saltos inválidos.
- El sistema debe rechazar cambios de estado no permitidos.
- El sistema debe devolver un mensaje explicando el error.

## 7. Registrar intento fallido
Como repartidor, quiero registrar intentos fallidos para controlar entregas no realizadas.

**Criterios de aceptación:**
- El sistema debe aumentar el contador de intentos.
- El intento debe registrar ubicación y notas.
- Solo se deben registrar intentos cuando el envío esté EnReparto.

## 8. Enviar a devolución automáticamente
Como sistema, quiero cambiar el envío a EnDevolucion al tercer intento fallido para cumplir la regla de entrega.

**Criterios de aceptación:**
- El sistema debe permitir máximo tres intentos.
- Al tercer intento fallido, el estado debe cambiar a EnDevolucion.
- El cambio debe quedar guardado en el historial.

## 9. Consultar historial de estados
Como administrador, quiero consultar el historial de cambios para auditar el movimiento del envío.

**Criterios de aceptación:**
- El historial debe mostrar estado anterior, nuevo estado, ubicación, fecha y notas.
- El historial debe ordenarse por fecha.
- Cada cambio de estado debe registrarse automáticamente.

## 10. Generar reporte de eficiencia
Como administrador, quiero generar un reporte de eficiencia para conocer cuántos envíos fueron entregados o devueltos.

**Criterios de aceptación:**
- El reporte debe mostrar total de envíos.
- El reporte debe mostrar entregados, devueltos y envíos en devolución.
- El reporte debe calcular porcentaje de entrega y promedio de intentos.
