using EnviosRapidosGT.Api.Models;

namespace EnviosRapidosGT.Api.Services;

public class EnvioRulesService
{
    public decimal CalcularTarifa(decimal pesoKg)
    {
        if (pesoKg <= 0)
        {
            throw new ArgumentException("El peso debe ser mayor a cero.");
        }

        if (pesoKg <= 1)
        {
            return 25.00m;
        }

        if (pesoKg <= 5)
        {
            return 45.00m;
        }

        if (pesoKg <= 10)
        {
            return 75.00m;
        }

        return 100.00m;
    }

    public decimal CalcularDescuento(decimal tarifaBase, bool tieneNitValido)
    {
        return tieneNitValido ? Math.Round(tarifaBase * 0.05m, 2) : 0.00m;
    }

    public string GenerarCodigoRastreo(DateTime fecha, int correlativoDelDia)
    {
        return $"ENV-{fecha:yyyyMMdd}-{correlativoDelDia:0000}";
    }

    public bool TransicionPermitida(EstadoEnvio actual, EstadoEnvio nuevo)
    {
        return (actual, nuevo) switch
        {
            (EstadoEnvio.Registrado, EstadoEnvio.EnTransito) => true,
            (EstadoEnvio.EnTransito, EstadoEnvio.EnReparto) => true,
            (EstadoEnvio.EnReparto, EstadoEnvio.Entregado) => true,
            (EstadoEnvio.EnReparto, EstadoEnvio.EnDevolucion) => true,
            (EstadoEnvio.EnReparto, EstadoEnvio.Devuelto) => true,
            (EstadoEnvio.EnDevolucion, EstadoEnvio.Devuelto) => true,
            _ => false
        };
    }

    public bool NitValido(string? nit)
    {
        if (string.IsNullOrWhiteSpace(nit))
        {
            return false;
        }

        var limpio = nit.Trim().ToUpperInvariant().Replace("-", "").Replace(" ", "");

        if (limpio == "CF" || limpio.Length < 2)
        {
            return false;
        }

        var verificador = limpio[^1];
        var cuerpo = limpio[..^1];

        if (!cuerpo.All(char.IsDigit) || !(char.IsDigit(verificador) || verificador == 'K'))
        {
            return false;
        }

        var factor = cuerpo.Length + 1;
        var suma = 0;

        foreach (var caracter in cuerpo)
        {
            suma += (caracter - '0') * factor;
            factor--;
        }

        var valor = 11 - (suma % 11);
        var esperado = valor switch
        {
            10 => "K",
            11 => "0",
            _ => valor.ToString()
        };

        return esperado == verificador.ToString();
    }
}
