using AlertaEnchente.Api.Domain;
using Xunit;

namespace AlertaEnchente.Tests;

/// <summary>Regras de domínio da atualização e da geração de identificador.</summary>
public class RegiaoAtualizacaoTests
{
    [Fact]
    public void Atualizar_ComDadosValidos_TrocaOsDadosELimpaEspacos()
    {
        var regiao = new Regiao("vila-itaim", "Vila Itaim", "Córrego Lajeado", 80, 120);

        regiao.Atualizar("  Vila Itaim Nova ", "Córrego Lajeado", 70, 100);

        Assert.Equal("Vila Itaim Nova", regiao.Nome);
        Assert.Equal(70, regiao.CotaAlertaCm);
        Assert.Equal(100, regiao.CotaEmergenciaCm);
    }

    [Fact]
    public void Atualizar_ComCotasInvertidas_LancaExcecaoENaoMudaNada()
    {
        var regiao = new Regiao("vila-itaim", "Vila Itaim", "Córrego Lajeado", 80, 120);

        Assert.Throws<ArgumentException>(() => regiao.Atualizar("Outro", "Outro córrego", 130, 90));

        Assert.Equal("Vila Itaim", regiao.Nome);   // a entidade nunca fica pela metade
        Assert.Equal(80, regiao.CotaAlertaCm);
    }

    [Theory]
    [InlineData("São Miguel Paulista", "sao-miguel-paulista")]
    [InlineData("  Jardim   Helena ", "jardim-helena")]
    [InlineData("Vila Curuçá (Norte)", "vila-curuca-norte")]
    public void GerarId_RemoveAcentosEspacosESimbolos(string nome, string esperado)
    {
        Assert.Equal(esperado, Regiao.GerarId(nome));
    }

    [Fact]
    public void Criar_SemId_UsaOIdGeradoPeloNome()
    {
        var regiao = Regiao.Criar("Jardim Romano", "Córrego Três Pontes", 70, 110);

        Assert.Equal("jardim-romano", regiao.Id);
    }

    [Fact]
    public void Criar_ComId_NormalizaParaMinusculas()
    {
        var regiao = Regiao.Criar("Jardim Romano", "Córrego Três Pontes", 70, 110, " Jardim-Romano ");

        Assert.Equal("jardim-romano", regiao.Id);
    }
}
