# AlertaEnchente · API em C# (CitizenTech)

Entrega de **C# Software Development** · FIAP · Engenharia de Software (3º ano) · Global Solution 2026.2

Backend em **C# / .NET 8**: Web API, Entity Framework Core com migrações e SQLite, LINQ, async/await e testes xUnit. Ele é o backend da CitizenTech **AlertaEnchente**:

- guarda as regiões monitoradas, as medições do nível dos córregos e as ocorrências registradas pelos moradores;
- calcula o farol de risco de cada região (verde, amarelo ou vermelho);
- serve esses dados ao app mobile.

## Equipe

| Integrante | RM |
|---|---|
| Arthur Silva | RM553320 |
| Eduardo Escudero | RM556527 |
| Leonardo Prado | RM556824 |
| Davi Vieira | RM556798 |
| Luca Monteiro | RM556906 |

**Nome do grupo:** AlertaEnchente

## Ficha da CitizenTech

| Campo | Preenchimento |
|---|---|
| Nome da CitizenTech | AlertaEnchente |
| Cidade e bairro | São Paulo, Jardim Helena (Zona Leste) |
| Cidadão beneficiado | Moradores e pequenos comerciantes de áreas alagáveis |
| Problema, em uma frase | Moradores de áreas alagáveis recebem os avisos de enchente tarde demais para proteger pessoas e bens. |
| Como funciona | A API recebe as medições do nível dos córregos, calcula o risco de cada região e entrega ao app o farol e a orientação do que fazer. O morador também registra problemas (rua alagada, bueiro entupido) pela API. |
| O que cada parte faz | **C# (este repositório):** backend e regras de risco. **Mobile:** app do cidadão. **Physical Computing:** sensor ESP32 do córrego. **Cybersecurity:** proteção de dados pessoais. **Operating Systems:** hospedagem e monitoramento em Linux. **IA/ML:** previsão de chuva intensa. **Testing:** qualidade. |
| Indicador de impacto | Tempo entre a medição do córrego e o aviso chegar ao morador; ocorrências registradas por região |
| ODS conectados | ODS 9, ODS 11 e ODS 13 |

## Como rodar

Pré-requisito: **.NET SDK 8** ou mais novo. Confira com `dotnet --version`.

```bash
git clone https://github.com/duduescudero/alerta-enchente-dotnet.git
cd alerta-enchente-dotnet
dotnet run --project src/AlertaEnchente.Api
```

A API sobe em **http://localhost:5080** e a documentação (Swagger) fica em **http://localhost:5080/swagger**.

Na primeira execução, a aplicação aplica as **migrações do EF Core** (cria o banco SQLite `alertaenchente.db`) e carrega 4 regiões e 3 ocorrências de demonstração.

### Testes

```bash
dotnet test
```

São **68 testes, todos passando**. Detalhes na seção [Testes](#testes-68-xunit).

### Migrações (EF Core)

O esquema do banco vem das migrações em `src/AlertaEnchente.Api/Data/Migrations`, e não de `EnsureCreated`. A ferramenta `dotnet-ef` fica registrada no repositório (`.config/dotnet-tools.json`):

```bash
dotnet tool restore                                              # instala o dotnet-ef da versão certa
dotnet ef migrations list --project src/AlertaEnchente.Api       # CriacaoInicial, IndiceOcorrenciasPorRegiao
dotnet ef database update --project src/AlertaEnchente.Api       # aplica sem subir a API (opcional)
```

| Migração | O que faz |
|---|---|
| `CriacaoInicial` | Cria as tabelas `Regioes`, `Leituras` e `Ocorrencias`, com chaves estrangeiras em cascata e o índice de leituras por região e data |
| `IndiceOcorrenciasPorRegiao` | Evolução do esquema: índice `(RegiaoId, CriadoEm)`, que acelera "ocorrências da região, mais recentes primeiro" |

## Endpoints

| Método | Rota | O que faz | Respostas |
|---|---|---|---|
| GET | `/regioes` | Lista as regiões com o nível atual, o farol e a orientação | 200 |
| GET | `/regioes/resumo` | Quantas regiões estão em verde, amarelo e vermelho | 200 |
| GET | `/regioes/{id}` | Detalhes de uma região | 200, 404 |
| POST | `/regioes` | Cadastra uma região (o id é gerado do nome se não vier) | 201, 400, 409 |
| PUT | `/regioes/{id}` | Atualiza nome, córrego e cotas; o farol é recalculado | 200, 400, 404 |
| DELETE | `/regioes/{id}` | Apaga a região, com as leituras e as ocorrências dela | 204, 404 |
| GET | `/regioes/{id}/leituras?limite=20` | Últimas medições do córrego | 200, 404 |
| POST | `/regioes/{id}/leituras` | Registra uma medição do sensor e recalcula o risco | 201, 400, 404 |
| GET | `/ocorrencias?regiaoId=&tipo=` | Lista ocorrências, com filtros opcionais | 200 |
| GET | `/ocorrencias/estatisticas` | Total de ocorrências por tipo | 200 |
| GET | `/ocorrencias/{id}` | Detalhes de uma ocorrência | 200, 404 |
| POST | `/ocorrencias` | Registra uma ocorrência | 201, 400, 404 |
| DELETE | `/ocorrencias/{id}` | Apaga uma ocorrência | 204, 404 |
| GET | `/health` | Verificação de saúde | 200 |

Os erros seguem o padrão **ProblemDetails**:

- **400:** dados inválidos (DataAnnotations) ou regra do domínio violada (por exemplo, cota de emergência menor que a de atenção);
- **404:** não encontrado;
- **409:** id de região repetido.

## Como a solução aplica os conteúdos da disciplina

| Conteúdo | Onde está |
|---|---|
| **POO** (herança, encapsulamento, polimorfismo) | `Domain/`: `EntidadeBase` é a classe base de `Regiao`, `LeituraNivel` e `Ocorrencia`. As entidades validam os próprios dados e só mudam por métodos com nome do negócio (`Regiao.Criar`, `Regiao.Atualizar`, `Regiao.RegistrarLeitura`); uma atualização inválida não deixa a entidade pela metade. `IRiscoCalculadora` tem duas implementações: `CalculadoraPorCotas` e `CalculadoraComTendencia`, esta no padrão **Decorator** |
| **Interfaces e injeção de dependência** | `IRegiaoService`, `IOcorrenciaService`, `IRiscoCalculadora` e `IOrientacaoProvider` são registradas em `Program.cs` e recebidas pelos construtores. A regra de risco muda por configuração (`Risco:UsarTendencia` em `appsettings.json`), sem alterar código |
| **Web API REST** | `Controllers/`: CRUD completo de regiões e de ocorrências, códigos HTTP corretos (200, 201 com `Location`, 204, 400, 404, 409), validação por DataAnnotations e tratamento global de erros (ProblemDetails) |
| **Documentação dos endpoints** | Swagger gerado a partir dos comentários `///` (`GenerateDocumentationFile`): cada endpoint tem resumo, exemplos nos DTOs e todos os códigos de resposta |
| **Entity Framework Core** | `Data/AppDbContext.cs`: mapeamento com Fluent API, chaves, índices e relacionamentos (Regiao 1:N LeituraNivel e Ocorrencia, em cascata). **Migrações** versionadas em `Data/Migrations`, aplicadas na subida com `MigrateAsync` |
| **LINQ** | `Services/`: `Where`, `OrderByDescending`, `ThenBy`, `Take`, `GroupBy`, `Select`, `ToDictionary` e `AnyAsync`, em consultas de filtro, ranking, estatísticas e resumo de risco |
| **Programação assíncrona** | Todos os serviços e controllers usam `async/await` com `CancellationToken` (`ToListAsync`, `SaveChangesAsync`, `AnyAsync`, `MigrateAsync`) |
| **Testes unitários** | `tests/AlertaEnchente.Tests` (xUnit). Detalhes na próxima seção |

### Testes (68, xUnit)

| Grupo | O que cobre |
|---|---|
| Domínio | Regras de risco e do Decorator, entidades, atualização e geração de id |
| Serviços | CRUD, filtros, estatísticas e cascata, com casos positivos e negativos. O banco SQLite em memória é criado **pelas migrações**, então uma migração quebrada derruba os testes |
| Integração da API (`WebApplicationFactory`) | A aplicação de verdade (DI, migrações, seed, controllers e tratamento de erros) testada por HTTP: 200, 201, 204, 400, 404 e 409. Também confere que todo endpoint tem resumo no Swagger |

## Integração com o app mobile

O app mobile ([alerta-enchente-mobile](https://github.com/duduescudero/alerta-enchente-mobile)) consome `GET /regioes` neste mesmo formato. Para o app usar esta API no lugar dos dados de demonstração:

```bash
EXPO_PUBLIC_API_URL=http://localhost:5080 npx expo start --web
```

No PowerShell:

```powershell
$env:EXPO_PUBLIC_API_URL="http://localhost:5080"; npx expo start --web
```

O CORS já está liberado.

## Evidências da aplicação

**Swagger com todos os endpoints documentados**

![Swagger](docs/swagger.png)

**Cadastro de região: exemplo de requisição e respostas 201, 400 e 409 documentadas**

![POST /regioes no Swagger](docs/swagger-post-regiao.png)

**Migrações aplicadas e a API respondendo (200 e 404)**

![Migrações e API](docs/migracoes-e-api.png)

**68 testes passando**

![Testes](docs/testes.png)

## Estrutura

```
src/AlertaEnchente.Api/
  Controllers/      RegioesController, OcorrenciasController
  Domain/           entidades, enums e regras de risco
  Data/             AppDbContext, DbSeeder e Migrations/
  Dtos/             contratos de entrada e saída (documentados no Swagger)
  Services/         regras de negócio (interfaces e implementações)
  Program.cs        configuração, injeção de dependência e pipeline
tests/AlertaEnchente.Tests/   testes de domínio, serviços e integração da API (xUnit)
.config/dotnet-tools.json     ferramenta dotnet-ef do repositório
```

## Uso de IA

O registro de como a equipe usou IA está em [`prompts.md`](prompts.md).
