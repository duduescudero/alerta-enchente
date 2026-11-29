# Registro de uso de IA · AlertaEnchente (C# Software Development)

> Global Solution 2026.2 · FIAP · Engenharia de Software (3º ano)
> Conforme os combinados da GS, a IA generativa foi usada como **copiloto**: para aprender, estruturar e revisar. As decisões, os testes e a validação final foram da equipe, e todos os integrantes sabem explicar cada parte do código.

## Visão geral

| Item | Detalhe |
|---|---|
| Ferramenta | IA generativa (assistente de chat) |
| Papel da IA | Apoio na estrutura da solução, na revisão contra a rubrica e na escrita de testes |
| Papel da equipe | Definir o problema e as regras de risco, desenhar o domínio, revisar cada trecho, rodar os testes e validar a API |
| Dados usados nas conversas | Só dados simulados (regiões, cotas e níveis de demonstração). Nenhum dado pessoal |
| IA dentro do produto | Não há: a API não chama nenhum modelo de IA |

Como ler as tabelas: a coluna **Prompt** traz um resumo fiel do que foi pedido, e a coluna **Resultado e validação** mostra o que a equipe fez com a resposta.

---

## Etapa 1 · Desenvolvimento da API

| # | Objetivo | Prompt (resumo fiel) | Resultado e validação pela equipe |
|---|---|---|---|
| 1 | Estruturar a solução | Apoio na organização inicial do projeto em C#, definindo a estrutura da solução, separação de camadas e responsabilidades de cada componente da API AlertaEnchente. | Estrutura inicial criada, com separação entre domínio, aplicação, infraestrutura e apresentação, seguindo uma organização adequada para manutenção do projeto. |
| 2 | Modelar o domínio | Orientação para criar as entidades e regras de negócio relacionadas a regiões, cotas de córregos e ocorrências de enchentes, utilizando conceitos de Programação Orientada a Objetos. | Entidades e regras de domínio implementadas, com validações para cadastro e atualização e utilização de encapsulamento para proteger os dados. |
| 3 | Desenvolver os endpoints | Apoio na criação dos primeiros endpoints da Web API, utilizando ASP.NET Core, DTOs e operações HTTP para cadastrar, consultar e gerenciar informações de regiões e ocorrências. | Endpoints iniciais implementados, com separação entre entidades e DTOs e testes das operações de consulta e cadastro. |
| 4 | Integrar banco de dados | Orientação para configurar o Entity Framework Core, criar o contexto do banco de dados e implementar consultas utilizando LINQ, relacionando regiões e ocorrências. | Integração com banco de dados implementada, com mapeamento das entidades, consultas LINQ e validação da persistência das informações. |
| 5 | Implementar operações assíncronas e testes | Revisão da utilização de métodos assíncronos na API e apoio na criação de testes automatizados para validar regras de negócio, operações HTTP e comportamento do banco de dados. | Operações assíncronas implementadas nos fluxos de acesso aos dados e testes automatizados criados para verificar o funcionamento dos principais recursos da API. |

---

## Etapa 2 · Revisão final antes da entrega (19/11/2026)

| # | Objetivo | Prompt (resumo fiel) | Resultado e validação pela equipe |
|---|---|---|---|
| 1 | Auditar a entrega | Avaliação do repositório contra a rubrica de C# (POO 3,0 · Web API 2,5 · EF Core + LINQ 1,5 · Async 1,0 · Qualidade 2,0). | Pontos encontrados: as imagens de evidência não apareciam no GitHub (Markdown com `!\[`), o comando de integração com o app estava quebrado, o Swagger estava sem descrição nos endpoints, faltava o CRUD de região e o banco era criado com `EnsureCreated`, sem migrações. |
| 2 | Documentar a API | Gerar o Swagger a partir dos comentários do código, com exemplos e todos os códigos de resposta. | `GenerateDocumentationFile` + `IncludeXmlComments`. Todos os 14 endpoints com resumo, os DTOs com exemplos e as respostas 400, 404 e 409 documentadas. Um teste garante que nenhum endpoint fica sem resumo. |
| 3 | Migrações do EF Core | Trocar `EnsureCreated` por migrações versionadas. | Migrações `CriacaoInicial` e `IndiceOcorrenciasPorRegiao`, aplicadas com `MigrateAsync`. O `dotnet-ef` ficou registrado no repositório. Os testes passaram a criar o banco pelas migrações. |
| 4 | Completar a Web API | CRUD completo de região, com as regras no domínio. | `POST`, `PUT` e `DELETE /regioes` e `GET /ocorrencias/{id}`. `Regiao.Atualizar` reaproveita as validações do cadastro sem deixar a entidade pela metade. Id repetido → 409 (`ConflitoException`). |
| 5 | Comprovar | Rodar tudo de verdade e gerar evidências novas. | **68 testes passando** (eram 42), incluindo testes de integração da API com `WebApplicationFactory`. Compilação sem avisos. Prints novos do Swagger, das migrações, da API e dos testes. |

---

## Compromissos da equipe

- Nenhum código foi aceito sem leitura e entendimento por parte da equipe.
- Toda mudança veio acompanhada de testes automatizados que a comprovam.
- Nenhum dado pessoal real foi usado nas conversas, nos testes ou nas evidências.
