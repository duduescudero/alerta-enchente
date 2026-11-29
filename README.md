# AlertaEnchente

**Do sensor ao celular do morador.** Sistema de alerta de enchentes feito em equipe na Global Solution 2026.2 da FIAP (tema CitizenTech, 3º ano de Engenharia de Software).

## O problema

Moradores de áreas alagáveis recebem os avisos de enchente tarde demais para proteger pessoas e bens. O foco é o **Jardim Helena, Zona Leste de São Paulo**, para moradores e pequenos comerciantes. Ligado aos ODS 9, 11 e 13.

## Como funciona

Um sensor (ESP32) mede o nível do córrego e envia para a API. A API classifica o risco por região com um **farol verde, amarelo ou vermelho**, conforme as cotas de alerta e emergência. O app mostra o farol e o que fazer. O morador registra problemas (rua alagada, bueiro entupido), com ciclo aberta, em atendimento e resolvida. O modelo de machine learning dá antecedência ao farol.

## O que tem em cada pasta

| Pasta | Disciplina | Tecnologias |
| --- | --- | --- |
| [`api-python/`](api-python) | SOA e Web Services | Python, FastAPI, PostgreSQL, Alembic, Swagger, pytest |
| [`api-dotnet/`](api-dotnet) | C# Software Development | .NET 8, EF Core, SQLite, LINQ, xUnit (68 testes) |
| [`ml/`](ml) | IA e Machine Learning | scikit-learn (Random Forest), dados reais do INMET 2022–2025 |
| [`mobile/`](mobile) | Mobile Development e IoT | Expo, React Native, TypeScript, SQLite, fallback offline |

Cada pasta tem o próprio README com as instruções de execução. O histórico de commits dos quatro repositórios originais foi preservado.

## Resultado do modelo de ML

Pergunta: vai chover 20 mm ou mais nas próximas 24 h? No teste, ROC-AUC de 0,830, F1 de 0,241 e recall de 0,549, acima das regras simples de referência. O modelo é a camada de "prepare-se"; a ordem de sair de casa vem do sensor ou da Defesa Civil. Vídeo: https://youtu.be/SU0VIFzwkMw

## Limites

Os dados das regiões são simulados para a demonstração. O modelo é uma camada de antecedência, não uma ordem de evacuação.

## Equipe

Arthur Silva, Eduardo Escudero, Leonardo Prado, Davi Vieira e Luca Monteiro (turma 3ESPW, FIAP).

## Licença

MIT. Veja [LICENSE](LICENSE).
