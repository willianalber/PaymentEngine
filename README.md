# PaymentEngine

Sistema de processamento de transações financeiras desenvolvido com .NET 9, seguindo os princípios de Clean Architecture e Domain-Driven Design (DDD).

## 🏗️ Arquitetura

O projeto está organizado em camadas seguindo o padrão Clean Architecture:

```
PaymentEngine/
├── src/
│   ├── PaymentEngine.Domain/          # Camada de Domínio
│   │   ├── Entities/                   # Entidades de negócio
│   │   ├── ValueObjects/               # Objetos de valor
│   │   ├── Repositories/               # Interfaces de repositórios
│   │   └── Events/                     # Eventos de domínio
│   │
│   ├── PaymentEngine.Application/      # Camada de Aplicação
│   │   ├── Transactions/                # Casos de uso de transações
│   │   │   ├── Commands/               # Comandos CQRS
│   │   │   ├── Handlers/               # Handlers dos comandos
│   │   │   └── Validators/             # Validações FluentValidation
│   │   ├── Accounts/                   # Casos de uso de contas
│   │   ├── Common/                     # Interfaces e modelos comuns
│   │   └── DependencyInjection.cs      # Configuração de DI
│   │
│   ├── PaymentEngine.Infrastructure/   # Camada de Infraestrutura
│   │   ├── Persistence/                # EF Core e DbContext
│   │   ├── Repositories/               # Implementações de repositórios
│   │   └── Services/                   # Serviços de infraestrutura
│   │
│   └── PaymentEngine.Api/              # Camada de Apresentação
│       ├── Controllers/                # Controllers REST
│       ├── Middleware/                 # Middlewares customizados
│       └── Program.cs                  # Configuração da aplicação
│
└── tests/
    ├── PaymentEngine.Unit.Tests/       # Testes unitários
    └── PaymentEngine.Integration.Tests/ # Testes de integração
```

## 🎯 Funcionalidades

O sistema suporta as seguintes operações de transação:

- **Credit**: Creditar valor em uma conta
- **Debit**: Debitar valor de uma conta
- **Reserve**: Reservar valor de uma conta
- **Capture**: Capturar valor previamente reservado
- **Reversal**: Reverter uma transação anterior
- **Transfer**: Transferir valor entre contas

### Características Principais

- ✅ Múltiplas contas
- ✅ Saldo disponível, reservado e limite de crédito
- ✅ Idempotência por `reference_id`
- ✅ Locks para controle de concorrência
- ✅ Eventos assíncronos de domínio
- ✅ Testes unitários e de integração
- ✅ API REST com documentação Swagger
- ✅ Validações com FluentValidation
- ✅ Tratamento de exceções centralizado
- ✅ Logging de requisições

## 🚀 Como Rodar

### Pré-requisitos

- .NET 9 SDK
- SQL Server (LocalDB ou SQL Server Express)
- Visual Studio 2022 ou VS Code

### Configuração

1. **Clone o repositório**
   ```bash
   git clone <repository-url>
   cd PaymentEngine
   ```

2. **Configure a connection string**

   Edite o arquivo `src/PaymentEngine.Api/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PaymentEngineDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
     }
   }
   ```

3. **Restaure as dependências**
   ```bash
   dotnet restore
   ```

4. **Execute as migrações** (quando implementadas)
   ```bash
   cd src/PaymentEngine.Api
   dotnet ef database update
   ```

5. **Execute a aplicação**
   ```bash
   dotnet run --project src/PaymentEngine.Api
   ```

6. **Acesse a documentação Swagger**
   ```
   https://localhost:5001
   ```

## 🧪 Como Testar

### Executar Testes Unitários

```bash
dotnet test tests/PaymentEngine.Unit.Tests
```

### Executar Testes de Integração

```bash
dotnet test tests/PaymentEngine.Integration.Tests
```

### Executar Todos os Testes

```bash
dotnet test
```

## 📋 Estrutura de Domínio

### Entidades

- **Account**: Representa uma conta financeira com saldo disponível, reservado e limite de crédito
- **Client**: Representa um cliente do sistema
- **Transaction**: Representa uma transação financeira

### Value Objects

- **Money**: Representa valores monetários com suporte a diferentes moedas

### Eventos de Domínio

- `TransactionCreatedEvent`
- `TransactionCompletedEvent`
- `TransactionFailedEvent`
- `AccountBalanceChangedEvent`

## 🔧 Decisões Técnicas

### Arquitetura

- **Clean Architecture**: Separação clara de responsabilidades entre camadas
- **DDD**: Modelagem orientada ao domínio com entidades, value objects e eventos
- **CQRS**: Separação entre comandos (write) e queries (read) usando MediatR

### Padrões e Bibliotecas

- **MediatR**: Para implementação do padrão CQRS
- **FluentValidation**: Para validação de comandos
- **Entity Framework Core**: Para persistência de dados
- **Polly**: Para implementação de retry com backoff exponencial
- **Swagger/OpenAPI**: Para documentação da API

### Concorrência

- **Locks Pessimistas**: Implementados via `SemaphoreSlim` para controle de concorrência em memória
- **Row Versioning**: Suporte a controle de concorrência otimista via `RowVersion` no EF Core

### Idempotência

- Implementada através de `reference_id` único por transação
- Verificação no repositório antes de processar novas transações

### Eventos

- Sistema de eventos de domínio preparado para publicação assíncrona
- EventPublisher stub implementado (pronto para integração com message broker)

## 📝 Próximos Passos

O projeto está com a estrutura base completa. Para implementar as regras de negócio completas:

1. Implementar a lógica completa nos handlers de cada operação
2. Adicionar testes de integração para cada cenário
3. Configurar migrações do EF Core
4. Implementar publicação real de eventos (RabbitMQ, Azure Service Bus, etc.)
5. Adicionar autenticação e autorização
6. Implementar rate limiting
7. Adicionar métricas e monitoramento

## 📚 Endpoints da API

### Accounts

- `GET /api/accounts/{accountId}` - Obter informações de uma conta

### Transactions

- `POST /api/transactions/credit` - Realizar crédito
- `POST /api/transactions/debit` - Realizar débito
- `POST /api/transactions/reserve` - Reservar valor
- `POST /api/transactions/capture` - Capturar valor reservado
- `POST /api/transactions/reversal` - Reverter transação
- `POST /api/transactions/transfer` - Transferir entre contas

## 🔒 Segurança

⚠️ **Nota**: O projeto atual não possui autenticação/autorização implementada. Isso deve ser adicionado antes de ir para produção.

## 📄 Licença

Este projeto foi desenvolvido como parte de um desafio técnico.

## 👥 Contribuindo

Este é um projeto de desafio técnico. Para desenvolvimento interno, siga os padrões estabelecidos e mantenha a arquitetura limpa.

---

**Desenvolvido com ❤️ usando .NET 9 e Clean Architecture**

