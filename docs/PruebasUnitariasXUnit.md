# Pruebas unitarias con xUnit

Este proyecto incluye pruebas unitarias con xUnit para validar las reglas principales del sistema Envíos Rápidos GT.

## Proyecto de pruebas

Ruta:

```txt
/tests/EnviosRapidosGT.Api.Tests
```

## Comando para ejecutar las pruebas

Desde la carpeta principal del proyecto:

```powershell
dotnet test .\tests\EnviosRapidosGT.Api.Tests\EnviosRapidosGT.Api.Tests.csproj
```

También se puede usar el script incluido:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\run-tests.ps1
```

## Ejecutar con cobertura

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\run-tests.ps1 -Coverage
```

## Qué validan las pruebas

Las pruebas cubren:

1. Cálculo de tarifa por peso.
2. Validación de peso inválido.
3. Aplicación de descuento del 5% por NIT válido.
4. Generación del código de rastreo con formato `ENV-YYYYMMDD-XXXX`.
5. Validación de NIT.
6. Flujo correcto de estados.
7. Registro de clientes.
8. Creación de envíos.
9. Cálculo de tarifa, descuento y total del envío.
10. Registro automático del historial inicial.
11. Actualización de estado válida.
12. Bloqueo de actualización de estado inválida.
13. Registro de intento fallido.
14. Cambio automático a `EnDevolucion` al tercer intento fallido.
15. Consulta del historial de estados.
16. Cálculo del reporte de eficiencia.

## Evidencia sugerida para el informe

Después de ejecutar las pruebas, tomar captura de pantalla donde aparezca:

```txt
Passed!
```

o una salida similar indicando que las pruebas fueron exitosas.
