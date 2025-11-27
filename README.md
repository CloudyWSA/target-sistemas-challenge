# Desafio Técnico Target

## Visão Geral

Sistema em C# com três funcionalidades: Comissões, Estoque e Juros.

## Funcionalidades

### 1. Comissões

Cálculo automático por faixa:

- < R$ 100 → 0%
- 100–499,99 → 1%
- ≥ R$ 500 → 5%

Dados lidos de `sales.json`, resultados agrupados por vendedor.

### 2. Estoque

- Lançamentos de Entrada e Saída
- Cada movimentação tem GUID e descrição
- Estoque inicial vem de `stock.json`
- Impede saldo negativo
- Mostra o estoque atualizado a cada operação

### 3. Juros

- Juros simples de 2,5% ao dia
- Data no formato DD/MM/AAAA
- Calcula apenas se houver atraso

## Arquitetura

Tentei seguir uma arquitetura que fosse limpa e simples, sem muitas camadas desnecessárias.

## Execução

**Pré-requisito**: .NET SDK 9.0+

```bash
dotnet run
```

A aplicação executa os três módulos em sequência.

