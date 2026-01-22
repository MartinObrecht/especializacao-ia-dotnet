# Especialização IA com .NET

Projeto de estudos de Inteligência Artificial utilizando C# e .NET.

## Estrutura do Projeto

```
especializacao-ia-dotnet/
├── src/
│   ├── EspecializacaoIA.Core/          # Biblioteca principal
│   │   ├── TextProcessing/             # Processamento de texto e NLP
│   │   │   ├── Tokenizer.cs           # Tokenização
│   │   │   └── TfidfVectorizer.cs     # TF-IDF
│   │   └── Search/                     # Algoritmos de busca
│   │       ├── BM25Ranker.cs          # Ranking BM25
│   │       └── SearchEngine.cs        # Engine de busca
│   └── EspecializacaoIA.App/           # Aplicação console
│       ├── Program.cs
│       └── Examples/                   # Exemplos práticos
│           ├── LlmExample.cs          # Integração com LLMs
│           └── TokenizationExample.cs # Exemplos de tokenização
└── tests/
    └── EspecializacaoIA.Tests/         # Testes unitários
```

## Requisitos

- .NET 10.0 SDK
- Ubuntu 22.04+

## Como Executar

```bash
# Restaurar dependências
dotnet restore

# Build da solução
dotnet build

# Executar aplicação
dotnet run --project src/EspecializacaoIA.App

# Executar testes
dotnet test
```

## Tópicos Estudados

- [ ] Tokenização de texto
- [ ] TF-IDF (Term Frequency-Inverse Document Frequency)
- [ ] BM25 Ranking
- [ ] Busca semântica
- [ ] Integração com LLMs
- [ ] Processamento de Linguagem Natural

## Repositório Python Equivalente

[especializacao-ia](https://github.com/MartinObrecht/especializacao-ia) - Versão em Python dos mesmos conceitos
