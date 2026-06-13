param(
    [string]$BaseUrl = "http://localhost:5088"
)

$ErrorActionPreference = "Stop"

function Post-Json {
    param(
        [string]$Url,
        [object]$Body
    )

    $json = $Body | ConvertTo-Json -Depth 10
    return Invoke-RestMethod -Method Post -Uri $Url -ContentType "application/json" -Body $json
}

function Put-Json {
    param(
        [string]$Url,
        [object]$Body
    )

    $json = $Body | ConvertTo-Json -Depth 10
    return Invoke-RestMethod -Method Put -Uri $Url -ContentType "application/json" -Body $json
}

Write-Host "==============================================="
Write-Host "  Seed de datos - Envios Rapidos GT"
Write-Host "  API: $BaseUrl"
Write-Host "==============================================="

try {
    Invoke-RestMethod -Method Get -Uri "$BaseUrl/api/clientes" | Out-Null
} catch {
    Write-Host "No se pudo conectar con la API. Verifica que este corriendo con: dotnet run" -ForegroundColor Red
    throw
}

$clientesPayload = @(
    @{ nombre = "Kevin Gutierrez"; telefono = "5555-0001"; direccion = "Jalapa, Jalapa"; nit = "1234567-8"; tipoCliente = "Remitente" },
    @{ nombre = "Juan Lechuga"; telefono = "5555-0002"; direccion = "Guatemala, Guatemala"; nit = "CF"; tipoCliente = "Destinatario" },
    @{ nombre = "Maria Lopez"; telefono = "5555-0003"; direccion = "Asuncion Mita, Jutiapa"; nit = "9876543-2"; tipoCliente = "Remitente" },
    @{ nombre = "Carlos Perez"; telefono = "5555-0004"; direccion = "Chiquimula"; nit = "CF"; tipoCliente = "Destinatario" },
    @{ nombre = "Lucia Ramirez"; telefono = "5555-0005"; direccion = "Zacapa"; nit = "4567890-1"; tipoCliente = "Remitente" },
    @{ nombre = "Pedro Morales"; telefono = "5555-0006"; direccion = "Peten"; nit = "CF"; tipoCliente = "Destinatario" },
    @{ nombre = "Ana Castillo"; telefono = "5555-0007"; direccion = "Jutiapa"; nit = "3216549-0"; tipoCliente = "Remitente" },
    @{ nombre = "Diego Hernandez"; telefono = "5555-0008"; direccion = "Escuintla"; nit = "CF"; tipoCliente = "Destinatario" },
    @{ nombre = "Sofia Garcia"; telefono = "5555-0009"; direccion = "Santa Rosa"; nit = "7891234-5"; tipoCliente = "Remitente" },
    @{ nombre = "Mario Gonzalez"; telefono = "5555-0010"; direccion = "Quetzaltenango"; nit = "CF"; tipoCliente = "Destinatario" }
)

$clientes = @()
foreach ($c in $clientesPayload) {
    $creado = Post-Json "$BaseUrl/api/clientes" $c
    $clientes += $creado
    Write-Host "Cliente creado: ID $($creado.id) - $($creado.nombre)"
}

$enviosPayload = @(
    @{ remitenteIndex = 0; destinatarioIndex = 1; pesoKg = 0.75; origen = "Oficina Jalapa"; destino = "Oficina Guatemala"; notas = "Documento urgente" },
    @{ remitenteIndex = 2; destinatarioIndex = 3; pesoKg = 3.20; origen = "Oficina Jutiapa"; destino = "Oficina Chiquimula"; notas = "Paquete mediano" },
    @{ remitenteIndex = 4; destinatarioIndex = 5; pesoKg = 8.50; origen = "Oficina Zacapa"; destino = "Oficina Peten"; notas = "Caja fragil" },
    @{ remitenteIndex = 6; destinatarioIndex = 7; pesoKg = 12.00; origen = "Oficina Jutiapa"; destino = "Oficina Escuintla"; notas = "Paquete pesado" },
    @{ remitenteIndex = 8; destinatarioIndex = 9; pesoKg = 1.00; origen = "Oficina Santa Rosa"; destino = "Oficina Xela"; notas = "Sobre pequeno" },
    @{ remitenteIndex = 0; destinatarioIndex = 3; pesoKg = 5.01; origen = "Oficina Jalapa"; destino = "Oficina Chiquimula"; notas = "Prueba tarifa 75" },
    @{ remitenteIndex = 2; destinatarioIndex = 5; pesoKg = 10.01; origen = "Oficina Jutiapa"; destino = "Oficina Peten"; notas = "Prueba tarifa 100" },
    @{ remitenteIndex = 4; destinatarioIndex = 7; pesoKg = 4.99; origen = "Oficina Zacapa"; destino = "Oficina Escuintla"; notas = "Prueba descuento NIT" }
)

$envios = @()
foreach ($e in $enviosPayload) {
    $body = @{
        remitenteId = $clientes[$e.remitenteIndex].id
        destinatarioId = $clientes[$e.destinatarioIndex].id
        pesoKg = $e.pesoKg
        ubicacionOrigen = $e.origen
        ubicacionDestino = $e.destino
        notas = $e.notas
    }
    $creado = Post-Json "$BaseUrl/api/envios" $body
    $envios += $creado
    Write-Host "Envio creado: ID $($creado.id) - $($creado.codigoRastreo) - Total Q$($creado.totalPagar)"
}

# Movimientos para dejar datos variados en el historial y en el reporte de eficiencia.
Put-Json "$BaseUrl/api/envios/$($envios[0].id)/estado" @{ nuevoEstado = "EnTransito"; ubicacion = "Centro de distribucion Jalapa"; notas = "Salio de oficina origen" } | Out-Null
Put-Json "$BaseUrl/api/envios/$($envios[0].id)/estado" @{ nuevoEstado = "EnReparto"; ubicacion = "Ruta Guatemala"; notas = "Asignado a repartidor" } | Out-Null
Put-Json "$BaseUrl/api/envios/$($envios[0].id)/estado" @{ nuevoEstado = "Entregado"; ubicacion = "Oficina Guatemala"; notas = "Entregado correctamente" } | Out-Null

Put-Json "$BaseUrl/api/envios/$($envios[1].id)/estado" @{ nuevoEstado = "EnTransito"; ubicacion = "Centro de distribucion Jutiapa"; notas = "En ruta" } | Out-Null
Put-Json "$BaseUrl/api/envios/$($envios[1].id)/estado" @{ nuevoEstado = "EnReparto"; ubicacion = "Ruta Chiquimula"; notas = "Asignado a entrega" } | Out-Null
Post-Json "$BaseUrl/api/envios/$($envios[1].id)/intento-fallido" @{ ubicacion = "Chiquimula zona 1"; notas = "Cliente no atendio llamada" } | Out-Null

Put-Json "$BaseUrl/api/envios/$($envios[2].id)/estado" @{ nuevoEstado = "EnTransito"; ubicacion = "Centro Zacapa"; notas = "En transito" } | Out-Null
Put-Json "$BaseUrl/api/envios/$($envios[2].id)/estado" @{ nuevoEstado = "EnReparto"; ubicacion = "Ruta Peten"; notas = "En reparto" } | Out-Null
Post-Json "$BaseUrl/api/envios/$($envios[2].id)/intento-fallido" @{ ubicacion = "Peten"; notas = "Direccion incorrecta" } | Out-Null
Post-Json "$BaseUrl/api/envios/$($envios[2].id)/intento-fallido" @{ ubicacion = "Peten"; notas = "No respondieron" } | Out-Null
Post-Json "$BaseUrl/api/envios/$($envios[2].id)/intento-fallido" @{ ubicacion = "Peten"; notas = "Tercer intento fallido" } | Out-Null
Put-Json "$BaseUrl/api/envios/$($envios[2].id)/estado" @{ nuevoEstado = "Devuelto"; ubicacion = "Oficina Zacapa"; notas = "Devuelto a oficina origen" } | Out-Null

Write-Host ""
Write-Host "Datos insertados correctamente." -ForegroundColor Green
Write-Host "Clientes creados: $($clientes.Count)"
Write-Host "Envios creados: $($envios.Count)"
Write-Host "Swagger: $BaseUrl/swagger"
Write-Host "Reporte eficiencia: $BaseUrl/api/reportes/eficiencia"
Write-Host "Codigo para rastreo de prueba: $($envios[0].codigoRastreo)"
