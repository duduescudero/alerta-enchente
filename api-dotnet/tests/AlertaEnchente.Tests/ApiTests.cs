using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AlertaEnchente.Api.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AlertaEnchente.Tests;

/// <summary>
/// Testes de integração da Web API: sobem a aplicação de verdade (Program.cs, injeção de dependência,
/// migrações, seed, controllers e tratamento de erros) com um banco SQLite temporário e chamam por HTTP.
/// </summary>
public class ApiTests : IClassFixture<ApiTests.Fabrica>
{
    public sealed class Fabrica : WebApplicationFactory<Program>
    {
        private readonly string _arquivo = Path.Combine(Path.GetTempPath(), $"alertaenchente-testes-{Guid.NewGuid():N}.db");

        protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
            => builder.UseSetting("ConnectionStrings:Default", $"Data Source={_arquivo};Pooling=False");

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            try { File.Delete(_arquivo); } catch (IOException) { }
        }
    }

    private readonly Fabrica _fabrica;
    private readonly HttpClient _http;

    public ApiTests(Fabrica fabrica)
    {
        _fabrica = fabrica;
        _http = fabrica.CreateClient();
    }

    private static async Task<JsonElement> Json(HttpResponseMessage r) =>
        JsonDocument.Parse(await r.Content.ReadAsStringAsync()).RootElement;

    [Fact]
    public async Task Banco_EhCriadoPelasMigracoesNaSubidaDaAplicacao()
    {
        using var escopo = _fabrica.Services.CreateScope();
        var db = escopo.ServiceProvider.GetRequiredService<AppDbContext>();

        var aplicadas = (await db.Database.GetAppliedMigrationsAsync()).ToList();

        Assert.Contains(aplicadas, m => m.EndsWith("_CriacaoInicial"));
        Assert.Contains(aplicadas, m => m.EndsWith("_IndiceOcorrenciasPorRegiao"));
        Assert.Empty(await db.Database.GetPendingMigrationsAsync());
    }

    [Fact]
    public async Task GetRegioes_Devolve200ComAsRegioesDoSeedNoFormatoDoApp()
    {
        var resposta = await _http.GetAsync("/regioes");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var itaim = (await Json(resposta)).EnumerateArray().First(r => r.GetProperty("id").GetString() == "itaim-paulista");
        Assert.Equal(134, itaim.GetProperty("nivelCm").GetInt32());
        Assert.Equal("Vermelho", itaim.GetProperty("nivel").GetString());
        Assert.Contains("199", itaim.GetProperty("orientacao").GetString());
    }

    [Fact]
    public async Task GetRegiao_Inexistente_Devolve404ComProblemDetails()
    {
        var resposta = await _http.GetAsync("/regioes/nao-existe");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        Assert.Equal("Região não encontrada", (await Json(resposta)).GetProperty("title").GetString());
    }

    [Fact]
    public async Task CrudDeRegiao_PostPutDelete_PeloHttp()
    {
        var criar = await _http.PostAsJsonAsync("/regioes",
            new { nome = "Jardim Romano", corrego = "Córrego Três Pontes", cotaAlertaCm = 70, cotaEmergenciaCm = 110 });
        Assert.Equal(HttpStatusCode.Created, criar.StatusCode);
        Assert.EndsWith("/regioes/jardim-romano", criar.Headers.Location!.ToString());

        var repetida = await _http.PostAsJsonAsync("/regioes",
            new { id = "jardim-romano", nome = "Outro", corrego = "Outro córrego", cotaAlertaCm = 70, cotaEmergenciaCm = 110 });
        Assert.Equal(HttpStatusCode.Conflict, repetida.StatusCode);

        var atualizar = await _http.PutAsJsonAsync("/regioes/jardim-romano",
            new { nome = "Jardim Romano", corrego = "Córrego Três Pontes", cotaAlertaCm = 60, cotaEmergenciaCm = 100 });
        Assert.Equal(HttpStatusCode.OK, atualizar.StatusCode);
        Assert.Equal(60, (await Json(atualizar)).GetProperty("cotaAlertaCm").GetInt32());

        Assert.Equal(HttpStatusCode.NoContent, (await _http.DeleteAsync("/regioes/jardim-romano")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _http.GetAsync("/regioes/jardim-romano")).StatusCode);
    }

    [Fact]
    public async Task PostRegiao_ComCotasInvertidas_Devolve400DaRegraDeDominio()
    {
        var resposta = await _http.PostAsJsonAsync("/regioes",
            new { nome = "Vila Curuçá", corrego = "Córrego X", cotaAlertaCm = 120, cotaEmergenciaCm = 100 });

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Contains("emergência", (await Json(resposta)).GetProperty("detail").GetString());
    }

    [Fact]
    public async Task PostRegiao_SemCamposObrigatorios_Devolve400DeValidacao()
    {
        var resposta = await _http.PostAsJsonAsync("/regioes", new { nome = "Ab" });

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.True((await Json(resposta)).GetProperty("errors").TryGetProperty("Corrego", out _));
    }

    [Fact]
    public async Task PostLeitura_RecalculaOFarolEDevolve201()
    {
        var resposta = await _http.PostAsJsonAsync("/regioes/vila-itaim/leituras", new { nivelCm = 125 });

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        Assert.Equal("Vermelho", (await Json(resposta)).GetProperty("nivel").GetString());
    }

    [Fact]
    public async Task Ocorrencia_CriarEConsultarPorId()
    {
        var criar = await _http.PostAsJsonAsync("/ocorrencias",
            new { regiaoId = "jardim-helena", tipo = "BueiroEntupido", local = "Rua Três Pontes, 50" });
        Assert.Equal(HttpStatusCode.Created, criar.StatusCode);
        var id = (await Json(criar)).GetProperty("id").GetInt32();

        var obter = await _http.GetAsync($"/ocorrencias/{id}");
        Assert.Equal(HttpStatusCode.OK, obter.StatusCode);
        Assert.Equal("BueiroEntupido", (await Json(obter)).GetProperty("tipo").GetString());
        Assert.Equal(HttpStatusCode.NotFound, (await _http.GetAsync("/ocorrencias/999999")).StatusCode);
    }

    [Fact]
    public async Task Swagger_DocumentaOsEndpointsComResumoEErros()
    {
        var spec = await Json(await _http.GetAsync("/swagger/v1/swagger.json"));
        var caminhos = spec.GetProperty("paths");

        var post = caminhos.GetProperty("/regioes").GetProperty("post");
        Assert.Equal("Cadastra uma região monitorada.", post.GetProperty("summary").GetString());
        var respostas = post.GetProperty("responses");
        Assert.True(respostas.TryGetProperty("201", out _));
        Assert.True(respostas.TryGetProperty("400", out _));
        Assert.True(respostas.TryGetProperty("409", out _));

        foreach (var caminho in caminhos.EnumerateObject())
            foreach (var operacao in caminho.Value.EnumerateObject())
                Assert.False(string.IsNullOrWhiteSpace(operacao.Value.GetProperty("summary").GetString()),
                    $"{operacao.Name.ToUpper()} {caminho.Name} sem resumo no Swagger");
    }
}
