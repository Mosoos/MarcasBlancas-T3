using MarcasBlancas.Services;

namespace MarcasBlancas.Tests;

public class UnitTest1
{
    [Fact]
    public void Debe_Indicar_Que_Es_Mas_Economica()
    {
        var servicio = new MarcablancaService();

        Assert.True(servicio.EsMasEconomica());
    }
}