using AlertaEnchente.Api.Dtos;
using AlertaEnchente.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AlertaEnchente.Api.Controllers;

/// <summary>Regiões monitoradas, níveis dos córregos e farol de risco.</summary>
[ApiController]
[Route("regioes")]
[Tags("Regiões")]
[Produces("application/json")]
public class RegioesController : ControllerBase
{
    private readonly IRegiaoService _servico;

    public RegioesController(IRegiaoService servico)
    {
        _servico = servico;
    }

    /// <summary>Lista as regiões com o nível atual e o farol de risco.</summary>
    /// <remarks>É o endpoint que o app mobile consome na tela inicial.</remarks>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RegiaoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RegiaoDto>>> Listar(CancellationToken ct)
        => Ok(await _servico.ListarAsync(ct));

    /// <summary>Quantas regiões estão em verde, amarelo e vermelho.</summary>
    [HttpGet("resumo")]
    [ProducesResponseType(typeof(ResumoRiscoDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ResumoRiscoDto>> Resumo(CancellationToken ct)
        => Ok(await _servico.ResumoAsync(ct));

    /// <summary>Detalhes de uma região.</summary>
    /// <param name="id">Identificador da região. Exemplo: itaim-paulista</param>
    /// <param name="ct">Cancelamento da requisição.</param>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(RegiaoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegiaoDto>> Obter(string id, CancellationToken ct)
    {
        var regiao = await _servico.ObterAsync(id, ct);
        return regiao is null ? NotFound(RegiaoNaoEncontrada(id)) : Ok(regiao);
    }

    /// <summary>Cadastra uma região monitorada.</summary>
    /// <remarks>A cota de emergência precisa ser maior que a de atenção (400). Id repetido devolve 409.</remarks>
    [HttpPost]
    [ProducesResponseType(typeof(RegiaoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegiaoDto>> Criar([FromBody] NovaRegiaoRequest pedido, CancellationToken ct)
    {
        var criada = await _servico.CriarAsync(pedido, ct);
        return CreatedAtAction(nameof(Obter), new { id = criada.Id }, criada);
    }

    /// <summary>Atualiza nome, córrego e cotas de uma região (o farol é recalculado).</summary>
    /// <param name="id">Identificador da região.</param>
    /// <param name="pedido">Novos dados da região.</param>
    /// <param name="ct">Cancelamento da requisição.</param>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(RegiaoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegiaoDto>> Atualizar(string id, [FromBody] AtualizarRegiaoRequest pedido, CancellationToken ct)
    {
        var regiao = await _servico.AtualizarAsync(id, pedido, ct);
        return regiao is null ? NotFound(RegiaoNaoEncontrada(id)) : Ok(regiao);
    }

    /// <summary>Apaga uma região, com as leituras e as ocorrências dela.</summary>
    /// <param name="id">Identificador da região.</param>
    /// <param name="ct">Cancelamento da requisição.</param>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(string id, CancellationToken ct)
        => await _servico.RemoverAsync(id, ct) ? NoContent() : NotFound(RegiaoNaoEncontrada(id));

    /// <summary>Últimas medições do nível do córrego (mais recentes primeiro).</summary>
    /// <param name="id">Identificador da região.</param>
    /// <param name="limite">Quantas medições devolver (1 a 200).</param>
    /// <param name="ct">Cancelamento da requisição.</param>
    [HttpGet("{id}/leituras")]
    [ProducesResponseType(typeof(IReadOnlyList<LeituraDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<LeituraDto>>> Leituras(string id, [FromQuery] int limite = 20, CancellationToken ct = default)
    {
        var leituras = await _servico.ListarLeiturasAsync(id, limite, ct);
        return leituras is null ? NotFound(RegiaoNaoEncontrada(id)) : Ok(leituras);
    }

    /// <summary>Registra uma medição do sensor do córrego e devolve a região com o risco recalculado.</summary>
    /// <param name="id">Identificador da região.</param>
    /// <param name="pedido">Nível medido, em cm.</param>
    /// <param name="ct">Cancelamento da requisição.</param>
    [HttpPost("{id}/leituras")]
    [ProducesResponseType(typeof(RegiaoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegiaoDto>> RegistrarLeitura(string id, [FromBody] NovaLeituraRequest pedido, CancellationToken ct)
    {
        var regiao = await _servico.RegistrarLeituraAsync(id, pedido.NivelCm, ct);
        if (regiao is null) return NotFound(RegiaoNaoEncontrada(id));
        return CreatedAtAction(nameof(Obter), new { id }, regiao);
    }

    private static ProblemDetails RegiaoNaoEncontrada(string id) =>
        new() { Status = StatusCodes.Status404NotFound, Title = "Região não encontrada", Detail = $"Não existe região com o id '{id}'." };
}
