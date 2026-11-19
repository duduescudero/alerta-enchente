using AlertaEnchente.Api.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AlertaEnchente.Tests;

/// <summary>
/// Banco SQLite em memória, novo para cada teste (rápido e isolado).
/// O esquema é criado pelas MIGRAÇÕES do EF Core, as mesmas da aplicação: se uma migração quebrar, os testes quebram.
/// </summary>
public sealed class BancoEmMemoria : IDisposable
{
    private readonly SqliteConnection _conexao;

    public AppDbContext Contexto { get; }

    public BancoEmMemoria()
    {
        _conexao = new SqliteConnection("DataSource=:memory:");
        _conexao.Open();

        var opcoes = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_conexao).Options;
        Contexto = new AppDbContext(opcoes);
        Contexto.Database.Migrate();
    }

    public void Dispose()
    {
        Contexto.Dispose();
        _conexao.Dispose();
    }
}
