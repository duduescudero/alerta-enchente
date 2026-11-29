using System.Reflection;
using System.Text.Json.Serialization;
using AlertaEnchente.Api.Data;
using AlertaEnchente.Api.Domain;
using AlertaEnchente.Api.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Banco SQLite (arquivo alertaenchente.db na pasta do projeto). O esquema vem das migrações (pasta Migrations/).
var connectionString = builder.Configuration.GetConnectionString("Default") ?? "Data Source=alertaenchente.db";
builder.Services.AddDbContext<AppDbContext>(opcoes => opcoes.UseSqlite(connectionString));

// Injeção de dependência
builder.Services.AddScoped<IRegiaoService, RegiaoService>();
builder.Services.AddScoped<IOcorrenciaService, OcorrenciaService>();
builder.Services.AddSingleton<IOrientacaoProvider, OrientacaoPadrao>();
builder.Services.AddSingleton<IRiscoCalculadora>(_ =>
{
    IRiscoCalculadora regra = new CalculadoraPorCotas();
    if (builder.Configuration.GetValue<bool>("Risco:UsarTendencia"))
        regra = new CalculadoraComTendencia(regra);
    return regra;
});

builder.Services
    .AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Documentação automática: os comentários /// dos controllers e DTOs aparecem no Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opcoes =>
{
    opcoes.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AlertaEnchente API (C#)",
        Version = "v1",
        Description = "Backend da CitizenTech AlertaEnchente: regiões monitoradas, nível dos córregos, farol de risco " +
                      "(verde, amarelo, vermelho) e ocorrências dos moradores do Jardim Helena (Zona Leste de São Paulo). " +
                      "Erros seguem o padrão ProblemDetails: 400 dados inválidos, 404 não encontrado, 409 conflito."
    });
    var xml = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    opcoes.IncludeXmlComments(xml);
});

// Libera o app mobile (rodando no navegador) a chamar a API
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// Aplica as migrações pendentes (cria o banco na primeira execução) e carrega os dados de demonstração
using (var escopo = app.Services.CreateScope())
{
    var db = escopo.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db);
}

// Exceções viram respostas JSON padronizadas (ProblemDetails)
app.UseExceptionHandler(erroApp => erroApp.Run(async contexto =>
{
    var erro = contexto.Features.Get<IExceptionHandlerFeature>()?.Error;
    var (status, titulo) = erro switch
    {
        ArgumentException => (StatusCodes.Status400BadRequest, "Requisição inválida"),
        ConflitoException => (StatusCodes.Status409Conflict, "Conflito"),
        _ => (StatusCodes.Status500InternalServerError, "Erro interno")
    };
    contexto.Response.StatusCode = status;
    await contexto.Response.WriteAsJsonAsync(new ProblemDetails
    {
        Status = status,
        Title = titulo,
        Detail = status == StatusCodes.Status500InternalServerError ? "Ocorreu um erro inesperado." : erro?.Message
    });
}));

app.UseSwagger();
app.UseSwaggerUI(o =>
{
    o.DocumentTitle = "AlertaEnchente API (C#)";
    o.EnableDeepLinking();   // permite abrir um endpoint direto pelo link (/swagger#/Regiões/...)
});
app.UseCors();

app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
   .WithTags("Sistema").WithSummary("Verificação de saúde da API");

app.Run();

/// <summary>Exposto para os testes de integração (WebApplicationFactory).</summary>
public partial class Program { }
