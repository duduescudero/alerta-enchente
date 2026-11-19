using AlertaEnchente.Api.Dtos;

namespace AlertaEnchente.Api.Services;

public interface IRegiaoService
{
    Task<IReadOnlyList<RegiaoDto>> ListarAsync(CancellationToken ct = default);
    Task<RegiaoDto?> ObterAsync(string id, CancellationToken ct = default);

    /// <summary>Cadastra a região. Lança <see cref="ConflitoException"/> se o identificador já existir.</summary>
    Task<RegiaoDto> CriarAsync(NovaRegiaoRequest pedido, CancellationToken ct = default);

    /// <summary>Devolve null quando a região não existe.</summary>
    Task<RegiaoDto?> AtualizarAsync(string id, AtualizarRegiaoRequest pedido, CancellationToken ct = default);

    /// <summary>Apaga a região com as leituras e ocorrências dela. Devolve false quando não existe.</summary>
    Task<bool> RemoverAsync(string id, CancellationToken ct = default);

    /// <summary>Devolve null quando a região não existe.</summary>
    Task<IReadOnlyList<LeituraDto>?> ListarLeiturasAsync(string id, int limite, CancellationToken ct = default);

    /// <summary>Devolve null quando a região não existe.</summary>
    Task<RegiaoDto?> RegistrarLeituraAsync(string id, int nivelCm, CancellationToken ct = default);

    Task<ResumoRiscoDto> ResumoAsync(CancellationToken ct = default);
}
