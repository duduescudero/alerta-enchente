using AlertaEnchente.Api.Domain;
using AlertaEnchente.Api.Dtos;
using AlertaEnchente.Api.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AlertaEnchente.Tests;

/// <summary>Cadastro, atualização e remoção de regiões (casos positivos e negativos).</summary>
public class CrudRegiaoTests : IDisposable
{
    private readonly BancoEmMemoria _banco = new();
    private readonly RegiaoService _servico;

    public CrudRegiaoTests()
    {
        _servico = new RegiaoService(_banco.Contexto, new CalculadoraPorCotas(), new OrientacaoPadrao());
    }

    public void Dispose() => _banco.Dispose();

    private static NovaRegiaoRequest Nova(string nome, int alerta = 70, int emergencia = 110, string? id = null) =>
        new() { Id = id, Nome = nome, Corrego = "Córrego Três Pontes", CotaAlertaCm = alerta, CotaEmergenciaCm = emergencia };

    private static AtualizarRegiaoRequest Atualizacao(int alerta, int emergencia) =>
        new() { Nome = "Jardim Romano", Corrego = "Córrego Três Pontes", CotaAlertaCm = alerta, CotaEmergenciaCm = emergencia };

    [Fact]
    public async Task CriarAsync_SemId_GeraOIdPeloNomeEComecaNoVerde()
    {
        var criada = await _servico.CriarAsync(Nova("Jardim São Romão"));

        Assert.Equal("jardim-sao-romao", criada.Id);
        Assert.Equal(NivelRisco.Verde, criada.Nivel);
        Assert.Equal(0, criada.NivelCm);
        Assert.NotNull(await _servico.ObterAsync("jardim-sao-romao"));
    }

    [Fact]
    public async Task CriarAsync_ComIdRepetido_LancaConflito()
    {
        await _servico.CriarAsync(Nova("Jardim Romano"));

        await Assert.ThrowsAsync<ConflitoException>(() => _servico.CriarAsync(Nova("Outro Nome", id: "jardim-romano")));
    }

    [Fact]
    public async Task CriarAsync_ComCotasInvertidas_LancaExcecaoDeDominioENaoGrava()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _servico.CriarAsync(Nova("Jardim Romano", alerta: 120, emergencia: 100)));

        Assert.Empty(await _servico.ListarAsync());
    }

    [Fact]
    public async Task AtualizarAsync_ComCotasNovas_RecalculaOFarol()
    {
        await _servico.CriarAsync(Nova("Jardim Romano"));
        await _servico.RegistrarLeituraAsync("jardim-romano", 80);   // 80 cm com cotas 70/110 = amarelo

        var atualizada = await _servico.AtualizarAsync("jardim-romano", Atualizacao(alerta: 50, emergencia: 75));

        Assert.NotNull(atualizada);
        Assert.Equal(75, atualizada!.CotaEmergenciaCm);
        Assert.Equal(NivelRisco.Vermelho, atualizada.Nivel);
    }

    [Fact]
    public async Task AtualizarAsync_ComRegiaoInexistente_DevolveNulo()
    {
        Assert.Null(await _servico.AtualizarAsync("nao-existe", Atualizacao(50, 90)));
    }

    [Fact]
    public async Task AtualizarAsync_ComCotasInvertidas_LancaExcecaoENaoAlteraOBanco()
    {
        await _servico.CriarAsync(Nova("Jardim Romano"));

        await Assert.ThrowsAsync<ArgumentException>(() => _servico.AtualizarAsync("jardim-romano", Atualizacao(100, 90)));

        _banco.Contexto.ChangeTracker.Clear();
        var noBanco = await _servico.ObterAsync("jardim-romano");
        Assert.Equal(70, noBanco!.CotaAlertaCm);
    }

    [Fact]
    public async Task RemoverAsync_ApagaARegiaoComLeiturasEOcorrenciasEmCascata()
    {
        await _servico.CriarAsync(Nova("Jardim Romano"));
        await _servico.RegistrarLeituraAsync("jardim-romano", 40);
        _banco.Contexto.Ocorrencias.Add(new Ocorrencia("jardim-romano", TipoOcorrencia.Entulho, "Rua A, 10", null));
        await _banco.Contexto.SaveChangesAsync();

        Assert.True(await _servico.RemoverAsync("jardim-romano"));

        Assert.Null(await _servico.ObterAsync("jardim-romano"));
        Assert.Equal(0, await _banco.Contexto.Leituras.CountAsync());
        Assert.Equal(0, await _banco.Contexto.Ocorrencias.CountAsync());
    }

    [Fact]
    public async Task RemoverAsync_ComRegiaoInexistente_DevolveFalso()
    {
        Assert.False(await _servico.RemoverAsync("nao-existe"));
    }
}
