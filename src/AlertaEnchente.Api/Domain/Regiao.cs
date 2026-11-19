using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace AlertaEnchente.Api.Domain;

/// <summary>Região monitorada (um córrego com cotas de atenção e de emergência).</summary>
public class Regiao : EntidadeBase
{
    public string Id { get; private set; } = string.Empty;
    public string Nome { get; private set; } = string.Empty;
    public string Corrego { get; private set; } = string.Empty;
    public int CotaAlertaCm { get; private set; }
    public int CotaEmergenciaCm { get; private set; }
    public ICollection<LeituraNivel> Leituras { get; private set; } = new List<LeituraNivel>();

    private Regiao() { } // usado pelo Entity Framework

    public Regiao(string id, string nome, string corrego, int cotaAlertaCm, int cotaEmergenciaCm)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("O identificador é obrigatório.", nameof(id));

        Id = id.Trim().ToLowerInvariant();
        DefinirDados(nome, corrego, cotaAlertaCm, cotaEmergenciaCm);
    }

    /// <summary>Cria a região gerando o identificador a partir do nome ("São Miguel" → "sao-miguel").</summary>
    public static Regiao Criar(string nome, string corrego, int cotaAlertaCm, int cotaEmergenciaCm, string? id = null)
        => new(string.IsNullOrWhiteSpace(id) ? GerarId(nome) : id, nome, corrego, cotaAlertaCm, cotaEmergenciaCm);

    /// <summary>Atualiza nome, córrego e cotas, com as mesmas regras do cadastro.</summary>
    public void Atualizar(string nome, string corrego, int cotaAlertaCm, int cotaEmergenciaCm)
        => DefinirDados(nome, corrego, cotaAlertaCm, cotaEmergenciaCm);

    /// <summary>Registra uma nova medição do nível do córrego.</summary>
    public LeituraNivel RegistrarLeitura(int nivelCm, DateTime? medidoEm = null)
    {
        var leitura = new LeituraNivel(Id, nivelCm, medidoEm ?? DateTime.UtcNow);
        Leituras.Add(leitura);
        return leitura;
    }

    /// <summary>Gera um identificador amigável para URL, sem acentos: "São Miguel Paulista" → "sao-miguel-paulista".</summary>
    public static string GerarId(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome é obrigatório.", nameof(nome));

        var semAcento = new StringBuilder();
        foreach (var c in nome.Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                semAcento.Append(c);

        return Regex.Replace(semAcento.ToString().ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
    }

    // Regras únicas do cadastro e da atualização: a entidade nunca fica em estado inválido.
    private void DefinirDados(string nome, string corrego, int cotaAlertaCm, int cotaEmergenciaCm)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome é obrigatório.", nameof(nome));
        if (string.IsNullOrWhiteSpace(corrego))
            throw new ArgumentException("O córrego é obrigatório.", nameof(corrego));
        if (cotaAlertaCm <= 0)
            throw new ArgumentException("A cota de atenção deve ser maior que zero.", nameof(cotaAlertaCm));
        if (cotaEmergenciaCm <= cotaAlertaCm)
            throw new ArgumentException("A cota de emergência deve ser maior que a de atenção.", nameof(cotaEmergenciaCm));

        Nome = nome.Trim();
        Corrego = corrego.Trim();
        CotaAlertaCm = cotaAlertaCm;
        CotaEmergenciaCm = cotaEmergenciaCm;
    }
}
