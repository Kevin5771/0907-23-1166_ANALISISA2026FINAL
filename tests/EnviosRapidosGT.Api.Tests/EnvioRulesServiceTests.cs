using EnviosRapidosGT.Api.Models;
using EnviosRapidosGT.Api.Services;

namespace EnviosRapidosGT.Api.Tests;

public class EnvioRulesServiceTests
{
    private readonly EnvioRulesService _service = new();

    [Theory]
    [InlineData(0.50, 25.00)]
    [InlineData(1.00, 25.00)]
    [InlineData(1.01, 45.00)]
    [InlineData(5.00, 45.00)]
    [InlineData(5.01, 75.00)]
    [InlineData(10.00, 75.00)]
    [InlineData(10.01, 100.00)]
    public void CalcularTarifa_AplicaTarifaCorrectaSegunPeso(decimal pesoKg, decimal tarifaEsperada)
    {
        var tarifa = _service.CalcularTarifa(pesoKg);

        Assert.Equal(tarifaEsperada, tarifa);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CalcularTarifa_CuandoPesoNoEsValido_LanzaExcepcion(decimal pesoKg)
    {
        Assert.Throws<ArgumentException>(() => _service.CalcularTarifa(pesoKg));
    }

    [Theory]
    [InlineData(100.00, true, 5.00)]
    [InlineData(75.00, true, 3.75)]
    [InlineData(75.00, false, 0.00)]
    public void CalcularDescuento_AplicaCincoPorCientoSoloConNitValido(
        decimal tarifaBase,
        bool tieneNitValido,
        decimal descuentoEsperado)
    {
        var descuento = _service.CalcularDescuento(tarifaBase, tieneNitValido);

        Assert.Equal(descuentoEsperado, descuento);
    }

    [Fact]
    public void GenerarCodigoRastreo_UsaFormatoSolicitado()
    {
        var codigo = _service.GenerarCodigoRastreo(new DateTime(2026, 06, 13), 7);

        Assert.Equal("ENV-20260613-0007", codigo);
    }

    [Theory]
    [InlineData(EstadoEnvio.Registrado, EstadoEnvio.EnTransito, true)]
    [InlineData(EstadoEnvio.EnTransito, EstadoEnvio.EnReparto, true)]
    [InlineData(EstadoEnvio.EnReparto, EstadoEnvio.Entregado, true)]
    [InlineData(EstadoEnvio.EnReparto, EstadoEnvio.EnDevolucion, true)]
    [InlineData(EstadoEnvio.EnReparto, EstadoEnvio.Devuelto, true)]
    [InlineData(EstadoEnvio.EnDevolucion, EstadoEnvio.Devuelto, true)]
    [InlineData(EstadoEnvio.Registrado, EstadoEnvio.Entregado, false)]
    [InlineData(EstadoEnvio.Entregado, EstadoEnvio.EnReparto, false)]
    [InlineData(EstadoEnvio.Devuelto, EstadoEnvio.EnTransito, false)]
    public void TransicionPermitida_RespetaFlujoDeEstados(
        EstadoEnvio actual,
        EstadoEnvio nuevo,
        bool esperado)
    {
        var resultado = _service.TransicionPermitida(actual, nuevo);

        Assert.Equal(esperado, resultado);
    }

    [Theory]
    [InlineData("1234567-9", true)]
    [InlineData("12345679", true)]
    [InlineData("CF", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    [InlineData("1234567-8", false)]
    public void NitValido_ValidaNitGuatemalteco(string? nit, bool esperado)
    {
        var resultado = _service.NitValido(nit);

        Assert.Equal(esperado, resultado);
    }
}
