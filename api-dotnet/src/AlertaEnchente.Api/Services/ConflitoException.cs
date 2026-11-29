namespace AlertaEnchente.Api.Services;

/// <summary>A operação conflita com os dados existentes (a API responde 409 Conflict).</summary>
public class ConflitoException : Exception
{
    public ConflitoException(string mensagem) : base(mensagem) { }
}
