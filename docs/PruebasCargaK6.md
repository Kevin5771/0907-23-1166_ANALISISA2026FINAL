# Prueba de carga con k6

## Objetivo

Validar que la API de Envios Rapidos GT responda correctamente bajo carga moderada usando endpoints principales de consulta.

## Endpoints evaluados

- GET /api/clientes
- GET /api/envios
- GET /api/envios/{id}
- GET /api/envios/rastreo/{codigo}
- GET /api/envios/{id}/historial
- GET /api/reportes/eficiencia

## Datos de prueba

Antes de ejecutar la prueba se puede insertar informacion inicial con el script:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\seed-data.ps1
```

El script crea clientes, envios, movimientos de estado, intentos fallidos e historial.

## Ejecucion de k6

Con la API encendida en http://localhost:5088, ejecutar:

```powershell
k6 run .\k6\load-test.js
```

Si la API usa otro puerto:

```powershell
$env:BASE_URL="http://localhost:5088"
k6 run .\k6\load-test.js
```

## Configuracion de carga

La prueba usa tres etapas:

1. 15 segundos subiendo hasta 5 usuarios virtuales.
2. 30 segundos subiendo hasta 15 usuarios virtuales.
3. 15 segundos bajando a 0 usuarios virtuales.

## Criterios de aceptacion

- La tasa de errores HTTP debe ser menor al 5%.
- El percentil 95 del tiempo de respuesta debe ser menor a 800 ms.
- Los endpoints deben responder con estado HTTP 200 en consultas principales.

## Evidencia esperada

Al finalizar, k6 muestra metricas como:

- http_reqs
- http_req_duration
- http_req_failed
- checks
- vus
- iterations

Estas metricas pueden copiarse al informe final como evidencia de ejecucion de pruebas de carga.
