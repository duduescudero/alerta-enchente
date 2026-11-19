using AlertaEnchente.Api.Domain;
using AlertaEnchente.Api.Dtos;
using AlertaEnchente.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AlertaEnchente.Api.Controllers;

/// <summary>Problemas registrados pelos moradores.</summary>
[ApiController]
[Route("ocorrencias")]
[Tags("Ocorrências")]
[Produces("application/json")]
public class OcorrenciasController : ControllerBase
{
    private readonly IOcorrenciaService _servico;

    public OcorrenciasController(IOcorrenciaService servico)
    {
        _servico = servico;
    }

    /// <summary>Lista as ocorrências (mais recentes primeiro), com filtros opcionais por região e por tipo.</summary>
    /// <param name="regiaoId">Filtra por região. Exemplo: jardim-helena</param>
    /// <param name="tipo">Filtra por tipo de problema.</param>
    /// <param name="ct">Cancelamento da requisição.</param>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<OcorrenciaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<OcorrenciaDto>>> Listar([FromQuery] string? regiaoId, [FromQuery] TipoOcorrencia? tipo, CancellationToken ct)
        => Ok(await _servico.ListarAsync(regiaoId, tipo, ct));

    /// <summary>Total de ocorrências por tipo, do mais frequente para o menos frequente.</summary>
    [HttpGet("estatisticas")]
    [ProducesResponseType(typeof(IReadOnlyList<EstatisticaOcorrenciaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EstatisticaOcorrenciaDto>>> Estatisticas(CancellationToken ct)
        => Ok(await _servico.EstatisticasAsync(ct));

    /// <summary>Detalhes de uma ocorrência.</summary>
    /// <param name="id">Número da ocorrência.</param>
    /// <param name="ct">Cancelamento da requisição.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OcorrenciaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OcorrenciaDto>> Obter(int id, CancellationToken ct)
    {
        var ocorrencia = await _servico.ObterAsync(id, ct);
        return ocorrencia is null ? NotFound(NaoEncontrada(id)) : Ok(ocorrencia);
    }

    /// <summary>Registra uma nova ocorrência (aviso do morador).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(OcorrenciaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OcorrenciaDto>> Criar([FromBody] NovaOcorrenciaRequest pedido, CancellationToken ct)
    {
        var criada = await _servico.CriarAsync(pedido, ct);
        if (criada is null)
            return NotFound(new ProblemDetails { Status = 404, Title = "Região não encontrada", Detail = $"Não existe região com o id '{pedido.RegiaoId}'." });
        return CreatedAtAction(nameof(Obter), new { id = criada.Id }, criada);
    }

    /// <summary>Apaga uma ocorrência.</summary>
    /// <param name="id">Número da ocorrência.</param>
    /// <param name="ct">Cancelamento da requisição.</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id, CancellationToken ct)
        => await _servico.RemoverAsync(id, ct) ? NoContent() : NotFound(NaoEncontrada(id));

    private static ProblemDetails NaoEncontrada(int id) =>
        new() { Status = StatusCodes.Status404NotFound, Title = "Ocorrência não encontrada", Detail = $"Não existe ocorrência com o número {id}." };
}
