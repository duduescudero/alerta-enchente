using System.ComponentModel.DataAnnotations;
using AlertaEnchente.Api.Domain;

namespace AlertaEnchente.Api.Dtos;

/// <summary>Região com o nível atual do córrego e o risco calculado (mesmo formato usado pelo app mobile).</summary>
/// <param name="Id">Identificador da região. Exemplo: itaim-paulista</param>
/// <param name="Nome">Nome do bairro.</param>
/// <param name="Corrego">Córrego ou rio monitorado.</param>
/// <param name="NivelCm">Última medição do nível, em cm.</param>
/// <param name="CotaAlertaCm">A partir deste nível o farol fica amarelo.</param>
/// <param name="CotaEmergenciaCm">A partir deste nível o farol fica vermelho.</param>
/// <param name="AtualizadoEm">Momento da última medição (UTC).</param>
/// <param name="Nivel">Farol de risco: Verde, Amarelo ou Vermelho.</param>
/// <param name="Orientacao">O que o morador deve fazer agora.</param>
public record RegiaoDto(
    string Id,
    string Nome,
    string Corrego,
    int NivelCm,
    int CotaAlertaCm,
    int CotaEmergenciaCm,
    DateTime AtualizadoEm,
    NivelRisco Nivel,
    string Orientacao);

/// <summary>Uma medição do nível do córrego.</summary>
public record LeituraDto(int Id, int NivelCm, DateTime MedidoEm);

/// <summary>Problema registrado por um morador.</summary>
public record OcorrenciaDto(int Id, string RegiaoId, TipoOcorrencia Tipo, string Local, string Descricao, DateTime CriadoEm);

/// <summary>Total de ocorrências de um tipo.</summary>
public record EstatisticaOcorrenciaDto(TipoOcorrencia Tipo, int Total);

/// <summary>Quantas regiões estão em cada cor do farol.</summary>
public record ResumoRiscoDto(int Verde, int Amarelo, int Vermelho, int TotalRegioes);

/// <summary>Nova medição enviada pelo sensor do córrego.</summary>
public class NovaLeituraRequest
{
    /// <summary>Nível do córrego em centímetros (0 a 1000).</summary>
    /// <example>134</example>
    [Range(0, 1000)]
    public int NivelCm { get; init; }
}

/// <summary>Dados para cadastrar uma região monitorada.</summary>
public class NovaRegiaoRequest
{
    /// <summary>Opcional: se não for informado, é gerado a partir do nome ("Jardim Romano" vira "jardim-romano").</summary>
    /// <example>jardim-romano</example>
    [StringLength(60)]
    public string? Id { get; init; }

    /// <summary>Nome do bairro.</summary>
    /// <example>Jardim Romano</example>
    [Required, StringLength(100, MinimumLength = 3)]
    public string Nome { get; init; } = string.Empty;

    /// <summary>Córrego ou rio monitorado.</summary>
    /// <example>Córrego Três Pontes</example>
    [Required, StringLength(100, MinimumLength = 3)]
    public string Corrego { get; init; } = string.Empty;

    /// <summary>Cota de atenção em cm (o farol fica amarelo a partir dela).</summary>
    /// <example>70</example>
    [Range(1, 1000)]
    public int CotaAlertaCm { get; init; }

    /// <summary>Cota de emergência em cm. Precisa ser maior que a de atenção.</summary>
    /// <example>110</example>
    [Range(1, 1000)]
    public int CotaEmergenciaCm { get; init; }
}

/// <summary>Dados para atualizar uma região (o identificador não muda).</summary>
public class AtualizarRegiaoRequest
{
    /// <summary>Nome do bairro.</summary>
    /// <example>Jardim Helena</example>
    [Required, StringLength(100, MinimumLength = 3)]
    public string Nome { get; init; } = string.Empty;

    /// <summary>Córrego ou rio monitorado.</summary>
    /// <example>Córrego Itaim</example>
    [Required, StringLength(100, MinimumLength = 3)]
    public string Corrego { get; init; } = string.Empty;

    /// <summary>Cota de atenção em cm.</summary>
    /// <example>75</example>
    [Range(1, 1000)]
    public int CotaAlertaCm { get; init; }

    /// <summary>Cota de emergência em cm. Precisa ser maior que a de atenção.</summary>
    /// <example>115</example>
    [Range(1, 1000)]
    public int CotaEmergenciaCm { get; init; }
}

/// <summary>Dados para registrar uma ocorrência.</summary>
public class NovaOcorrenciaRequest
{
    /// <summary>Região onde está o problema.</summary>
    /// <example>jardim-helena</example>
    [Required]
    public string RegiaoId { get; init; } = string.Empty;

    /// <summary>Tipo do problema: RuaAlagada, CorregoSubindo, BueiroEntupido ou Entulho.</summary>
    /// <example>BueiroEntupido</example>
    [Required]
    public TipoOcorrencia Tipo { get; init; }

    /// <summary>Rua ou ponto de referência.</summary>
    /// <example>Rua Três Pontes, perto da escola</example>
    [Required]
    [StringLength(120, MinimumLength = 3)]
    public string Local { get; init; } = string.Empty;

    /// <summary>Detalhes opcionais.</summary>
    /// <example>Água subindo na calçada desde as 17h</example>
    [StringLength(500)]
    public string? Descricao { get; init; }
}
