# Migrações do Banco de Dados

Este documento descreve como criar e aplicar migrações do Entity Framework Core.

## Pré-requisitos

Certifique-se de ter o EF Core Tools instalado:

```bash
dotnet tool install --global dotnet-ef
```

## Criar uma Nova Migração

```bash
cd src/PaymentEngine.Infrastructure
dotnet ef migrations add NomeDaMigracao --startup-project ../PaymentEngine.Api --context PaymentEngineDbContext
```

## Aplicar Migrações

### Desenvolvimento

```bash
cd src/PaymentEngine.Api
dotnet ef database update --project ../PaymentEngine.Infrastructure
```

### Produção

As migrações devem ser aplicadas durante o deploy ou via script de inicialização.

## Reverter uma Migração

```bash
dotnet ef database update NomeDaMigracaoAnterior --project ../PaymentEngine.Infrastructure --startup-project ../PaymentEngine.Api
```

## Gerar Script SQL

Para gerar um script SQL das migrações:

```bash
dotnet ef migrations script --project ../PaymentEngine.Infrastructure --startup-project ../PaymentEngine.Api --output migrations.sql
```

## Notas

- O projeto usa `EnsureCreated()` no `Program.cs` para desenvolvimento rápido
- Para produção, remova o `EnsureCreated()` e use migrações adequadas
- Sempre revise as migrações antes de aplicar em produção

