# EnviosRapidosGT.Api

Enlace render: https://zero907-23-1166-analisisa2026final.onrender.com/swagger/index.html 

API REST en C# para el control de paquetes de **Envíos Rápidos GT**.

Esta versión queda solo como **API con Swagger**, sin frontend en `wwwroot`.

## Tecnologías usadas

- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Swagger

## Modelos principales

- Cliente
- Envio
- HistorialEstado

## Endpoints principales

| Método | Endpoint | Descripción |
|---|---|---|
| POST | `/api/clientes` | Registrar cliente |
| GET | `/api/clientes` | Listar clientes |
| POST | `/api/envios` | Registrar envío |
| GET | `/api/envios` | Listar envíos |
| GET | `/api/envios/{id}` | Buscar envío por id |
| GET | `/api/envios/rastreo/{codigo}` | Buscar envío por código de rastreo |
| PUT | `/api/envios/{id}/estado` | Actualizar estado del envío |
| POST | `/api/envios/{id}/intento-fallido` | Registrar intento fallido |
| GET | `/api/envios/{id}/historial` | Ver historial del envío |
| GET | `/api/reportes/eficiencia` | Reporte de eficiencia |

## Configuración de SQLite

El proyecto ya viene configurado para SQLite.

La cadena de conexión está en `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=enviosrapidos.db"
}
```

Cuando se ejecuta el proyecto por primera vez, se crea automáticamente el archivo:

```txt
enviosrapidos.db
```

Esto ocurre por esta línea en `Program.cs`:

```csharp
db.Database.EnsureCreated();
```

Por eso, para este prototipo no es obligatorio crear migraciones.

## Cómo ejecutar el proyecto

1. Instalar .NET 8 SDK.
2. Abrir una terminal dentro de la carpeta del proyecto.
3. Restaurar paquetes:

```bash
dotnet restore
```

4. Ejecutar el proyecto:

```bash
dotnet run
```

5. Abrir Swagger en el navegador:

```txt
http://localhost:5088/swagger
```

La raíz del sitio también redirige a Swagger:

```txt
http://localhost:5088
```

## Paquetes usados para SQLite

Estos paquetes ya están incluidos en el archivo `.csproj`:

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.8" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.8" />
```

Si se hiciera desde cero, se instalarían así:

```bash
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
```

## Reglas implementadas

### Tarifa por peso

| Peso | Tarifa |
|---|---:|
| Menor o igual a 1 kg | Q25.00 |
| 1.01 kg a 5 kg | Q45.00 |
| 5.01 kg a 10 kg | Q75.00 |
| Mayor a 10 kg | Q100.00 |

### Estados permitidos

```txt
Registrado -> EnTransito -> EnReparto -> Entregado
EnReparto -> EnDevolucion -> Devuelto
EnReparto -> Devuelto
```

### Intentos de entrega

- Se permiten máximo 3 intentos de entrega.
- Al tercer intento fallido, el envío cambia automáticamente a `EnDevolucion`.

### Código de rastreo

El código se genera automáticamente con el formato:

```txt
ENV-YYYYMMDD-XXXX
```

Ejemplo:

```txt
ENV-20260613-0001
```

### Descuento por NIT

Si el remitente o destinatario tiene NIT válido, se aplica 5% de descuento sobre la tarifa base.

## Ejemplos para probar en Swagger

### Crear cliente remitente

```json
{
  "nombre": "Carlos Perez",
  "telefono": "5555-1111",
  "direccion": "Jalapa",
  "nit": "1234567-9",
  "tipoCliente": "Remitente"
}
```

### Crear cliente destinatario

```json
{
  "nombre": "Ana Lopez",
  "telefono": "5555-2222",
  "direccion": "Guatemala",
  "nit": "CF",
  "tipoCliente": "Destinatario"
}
```

### Crear envío

```json
{
  "remitenteId": 1,
  "destinatarioId": 2,
  "pesoKg": 4.5,
  "ubicacionOrigen": "Oficina Jalapa",
  "ubicacionDestino": "Oficina Guatemala",
  "notas": "Paquete frágil"
}
```

### Actualizar estado

```json
{
  "nuevoEstado": "EnTransito",
  "ubicacion": "Centro de distribución Jalapa",
  "notas": "Salida de oficina origen"
}
```

### Registrar intento fallido

```json
{
  "ubicacion": "Zona 1 Guatemala",
  "notas": "Cliente no contestó llamada"
}
```

## Nota sobre Render

El proyecto incluye un `Dockerfile` para facilitar el despliegue en Render.

En Render se puede crear un servicio tipo **Web Service** conectado al repositorio de GitHub y seleccionar despliegue por Docker.

Para una evaluación académica, SQLite funciona bien como prototipo. En producción real se recomienda PostgreSQL o SQL Server porque el almacenamiento de Render puede ser temporal si se usa el plan gratuito.

---

## Insertar datos de prueba

Con la API ejecutandose en `http://localhost:5088`, correr:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\seed-data.ps1
```

Si la API esta en otro puerto:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\seed-data.ps1 -BaseUrl "http://localhost:5088"
```

El script crea clientes, envios, historial de estados, intentos fallidos y datos para el reporte de eficiencia.

## Prueba de carga con k6

Instalar k6 en Windows con:

```powershell
winget install k6 --source winget
```

Luego ejecutar la API:

```powershell
dotnet run
```

En otra terminal ejecutar:

```powershell
k6 run .\k6\load-test.js
```

Si la API usa otro puerto:

```powershell
$env:BASE_URL="http://localhost:5088"
k6 run .\k6\load-test.js
```

La prueba se encuentra en `k6/load-test.js` y la explicacion esta en `docs/PruebasCargaK6.md`.

## Pruebas unitarias con xUnit

El proyecto incluye pruebas unitarias en la carpeta:

```txt
tests/EnviosRapidosGT.Api.Tests
```

Para ejecutarlas desde la carpeta principal del proyecto:

```powershell
dotnet test .\tests\EnviosRapidosGT.Api.Tests\EnviosRapidosGT.Api.Tests.csproj
```

También se puede ejecutar con el script:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\run-tests.ps1
```

Para generar cobertura básica:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\run-tests.ps1 -Coverage
```

Las pruebas verifican reglas de negocio, controladores, historial, intentos fallidos y reporte de eficiencia.


## Corrección xUnit incluida

El proyecto principal excluye la carpeta `tests` para que `dotnet run` no intente compilar las pruebas como parte de la API. Las pruebas se ejecutan aparte con:

```powershell
dotnet test .\tests\EnviosRapidosGT.Api.Tests\EnviosRapidosGT.Api.Tests.csproj
```
