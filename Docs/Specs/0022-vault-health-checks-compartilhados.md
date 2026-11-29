# Especificação técnica 0022: Health checks no pacote `AspNetCore` compartilhado (Vault)

- Data: 2026-11-29
- Status: **aprovada para implementação (2026-11-29)**, a aplicar depois da publicação dos pacotes 0.33.0
- Origem: spec 0007 do Flashcard (`Docs/spec/0007-flashcard-foundation-health-checks-compartilhados.md`) e ADR 0002 da LumiaFoundation. O contrato de health checks passa a existir **uma única vez**, no pacote `Lumia.Foundation.AspNetCore`; o `AspNetCore.Api` 0.33.0 **remove** os seus tipos de saúde (mudança incompatível) e passa a depender dele.
- Repositório afetado: **Vault** (`Service`, `Service.Test`, documentação). Sem schema, sem migration, sem alteração de comportamento da Api, sem alteração no `Presentation` (decisão D2).
- Pré-requisito: os três pacotes **`Lumia.Foundation.AspNetCore`, `Lumia.Foundation.AspNetCore.Api` e `Lumia.Foundation.AspNetCore.Web` em 0.33.0 publicados** (NuGet e/ou `~/NuGetPackages`). Sem isso, **não começar**.

> Especificação para outro dev implementar. Descreve o que mudar em cada arquivo (os trechos de código são só as linhas de `using` e a versão do pacote), a ordem, os testes e a documentação.
> Todo código, comentário, commit e documentação em português.

---

## 1. Resumo

O `Vault.Service` usa três itens de saúde que **mudam de namespace** na 0.33.0 do `AspNetCore.Api`:

| Item | Antes | Depois |
|---|---|---|
| `LumiaHealthCheckTags` e `LumiaHealthCheckPaths` | `LumiaFoundation.AspNetCore.Api.HealthChecks` | `LumiaFoundation.AspNetCore.HealthChecks` |
| `MapLumiaHealthChecks()` | `LumiaFoundation.AspNetCore.Api.Commons.Extensions` | `LumiaFoundation.AspNetCore.Commons.Extensions` |
| Pacote | `Lumia.Foundation.AspNetCore.Api` 0.32.1 | `Lumia.Foundation.AspNetCore.Api` **0.33.0** (traz o `AspNetCore` de forma transitiva) |

O comportamento das rotas **não muda**: `/health/live` (sem verificações) e `/health/ready` (verificações com a tag `ready`: `banco-dominio` e `banco-identidade`), anônimas, texto `Healthy`/`Unhealthy` e 503 quando `Unhealthy`. O `ConfigureHealthChecks()` **continua sendo método local** do `Service` (não é da Foundation). `Dockerfile`, `docker/healthcheck.sh` e `compose.yaml` **não mudam**: usam o caminho como texto, e o valor é o mesmo.

## 2. Decisões

| Item | Decisão | Situação |
|---|---|---|
| D1 | `Service.csproj`: `Lumia.Foundation.AspNetCore.Api` de 0.32.1 para **0.33.0**. **Sem** `PackageReference` direta ao `Lumia.Foundation.AspNetCore` (chega pelo `Api`) | decidida |
| D2 | **`Presentation` fica no `Web` 0.32.1** (ele não usa saúde; atualizar só traria um pacote transitivo sem uso). Atualizar quando for preciso outro recurso da 0.33.0 | decidida pelo usuário (2026-11-29): `Presentation` fica no `Web` 0.32.1 |
| D3 | Sem alteração de comportamento, de rota, de tag ou de nome de verificação. Sem tipo novo no Vault | decidida |
| D4 | Registrar a mudança no ADR 0004 (nota de atualização) e no Guia de Integração | decidida |

## 3. Atenção antes de começar

1. **Aplicar só depois** de os três pacotes 0.33.0 aparecerem no NuGet (ou na pasta local). Um `restore` antes disso falha.
2. **Não** misturar esta mudança com outra: um commit só para a atualização do pacote e dos `using`, outro para a documentação.
3. O teste de dependências entre camadas (`DependenciasEntreCamadasTests`) lê só as `PackageReference` diretas dos `.csproj`. **Não** deve precisar de mudança: o `Persistence` continua sem referenciar `Lumia.Foundation.AspNetCore*` (a regra de prefixo proibido vale para as referências diretas, e o `AspNetCore` entra no `Service` só de forma transitiva). Se o teste falhar, **parar e perguntar**.
4. **Não** acrescentar o `using ...AspNetCore.Commons.Extensions` onde não há chamada a `MapLumiaHealthChecks()`.

## 4. Ordem de implementação

| # | Passo |
|---|---|
| 0 | Conferência e linha de base |
| 1 | Pacote do `Service` |
| 2 | `using` no código de produção |
| 3 | `using` nos testes |
| 4 | Documentação |
| 5 | Validação |

---

## Passo 0: Conferência e linha de base

**Não alterar nada.**

1. `dotnet build` e `dotnet test` da solution: verdes. Anotar o número de testes.
2. Buscar os usos (esperado: exatamente estes arquivos, fora a documentação):
   `grep -rn "LumiaHealthCheck\|MapLumiaHealthChecks\|Api.HealthChecks" --include=*.cs .`
   - `Service/Extensions/ServiceExtensions.cs` (`using ...Api.HealthChecks;` e `LumiaHealthCheckTags.Ready` nas duas verificações);
   - `Service/Program.cs` (`app.MapLumiaHealthChecks();` e `builder.Services.ConfigureHealthChecks();`);
   - `Service.Test/Extensions/ServiceExtensionsTests.cs` (`using ...Api.HealthChecks;` e `LumiaHealthCheckTags.Ready`).
   Se aparecer outro arquivo, **parar e perguntar**.
3. Confirmar que os três pacotes 0.33.0 existem: `dotnet package search Lumia.Foundation.AspNetCore --source ~/NuGetPackages` (e/ou no NuGet).

**Critério de pronto:** linha de base verde e lista de arquivos conferida.

---

## Passo 1: Pacote do `Service`

- **`Service/Service.csproj`:** `PackageReference` de `Lumia.Foundation.AspNetCore.Api` de `0.32.1` para `0.33.0` (D1). **Nenhuma outra** `PackageReference` muda.
- `dotnet restore`. Conferir `dotnet list Service package --include-transitive`: aparece `Lumia.Foundation.AspNetCore` 0.33.0.
- **Neste ponto o build quebra** (os `using` antigos não existem mais): é o esperado, e o Passo 2 corrige. Não fazer commit entre o Passo 1 e o 3; um commit só para os três.

---

## Passo 2: `using` no código de produção

- **`Service/Extensions/ServiceExtensions.cs`:** trocar
  `using LumiaFoundation.AspNetCore.Api.HealthChecks;`
  por
  `using LumiaFoundation.AspNetCore.HealthChecks;`.
  O resto do arquivo (`ConfigureHealthChecks`, nomes `banco-dominio` e `banco-identidade`, `tags: [LumiaHealthCheckTags.Ready]`) **não muda**.
- **`Service/Program.cs`:** **acrescentar**
  `using LumiaFoundation.AspNetCore.Commons.Extensions;`
  para o `MapLumiaHealthChecks()`. O `using LumiaFoundation.AspNetCore.Api.Commons.Extensions;` **continua** (o arquivo usa `AddExceptionHandlers` e `ConfigureOpenApi`, que seguem no `Api`).

**Critério de pronto:** o `Service` compila.

---

## Passo 3: `using` nos testes

- **`Service.Test/Extensions/ServiceExtensionsTests.cs`:** trocar `using LumiaFoundation.AspNetCore.Api.HealthChecks;` por `using LumiaFoundation.AspNetCore.HealthChecks;`. Nenhuma asserção muda.

**Critério de pronto:** `dotnet build` e `dotnet test` da solution verdes, com o **mesmo número de testes** da linha de base.

Commit sugerido (um só para os Passos 1 a 3): `Migra os health checks para o pacote AspNetCore compartilhado (Lumia.Foundation 0.33.0)`.

---

## Passo 4: Documentação

- **`Docs/adr/0004-health-checks-e-ordem-de-subida.md`:** acrescentar, no fim, uma seção **"Atualização (2026-11-29)"** com uma linha: "O `MapLumiaHealthChecks` e as constantes `LumiaHealthCheckPaths` e `LumiaHealthCheckTags` passaram a vir do pacote `Lumia.Foundation.AspNetCore` (0.33.0), compartilhado entre Api e Web; o comportamento e as rotas não mudaram." **Não** reescrever a decisão original.
- **`Docs/GUIA-INTEGRACAO-COM-LUMIA.md`:**
  - seção "Verificação de saúde do banco" (por volta das linhas 405 a 414): a frase "As rotas são constantes da Foundation (`LumiaHealthCheckPaths.Live` e `.Ready`)" passa a citar o namespace `LumiaFoundation.AspNetCore.HealthChecks` e o pacote `AspNetCore`; e `tags: [LumiaHealthCheckTags.Ready]` idem;
  - a tabela de referências (por volta da linha 511): o link de `HealthCheckEndpointExtensions` passa a apontar para `LumiaFoundation.AspNetCore/Commons/Extensions/HealthCheckEndpointExtensions.cs` no repositório da Foundation;
  - onde o guia cita o `Api` **0.32.1** (por volta das linhas 169 e 295), atualizar para **0.33.0**; e, na seção que trata o pacote legado (por volta da linha 169), registrar que o `Lumia.Foundation.AspNetCore` agora é o pacote **compartilhado** (0.33.0), e que o Vault o recebe só de forma transitiva.
- **`Docs/Docker.md`:** nada a alterar (o `healthcheck.sh` e o `/health/ready` continuam iguais).

---

## Passo 5: Validação

1. `dotnet build` e `dotnet test` da solution: verdes, **sem aviso novo**, mesmo número de testes.
2. `dotnet list Service package --include-transitive`: `Lumia.Foundation.AspNetCore.Api` 0.33.0 e `Lumia.Foundation.AspNetCore` 0.33.0. `dotnet list Persistence package --include-transitive` **não** lista nenhum `Lumia.Foundation.AspNetCore*`.
3. `docker compose up --build` (o fluxo de `Docs/Docker.md`):
   - `docker compose ps -a`: `db` e `api` `healthy`, `migrations` com `Exited (0)`, `web` `Up`;
   - `curl -i` na `/health/live` da Api (de dentro da rede, como o `healthcheck.sh` faz) → `200`, corpo `Healthy`; `/health/ready` → `200`, `Healthy`.
4. Readiness acompanha o banco (como em `Docs/Docker.md`, item de validação): `docker compose stop db`; em cerca de 1 minuto a `api` fica `unhealthy` (o `/health/ready` passa a `503`, corpo `Unhealthy`, sem nome de verificação); `docker compose start db` e ela volta a `healthy`.
5. `git diff`: só os arquivos da seção 4, o `Service.csproj`, `Service/Program.cs`, `Service/Extensions/ServiceExtensions.cs` e `Service.Test/Extensions/ServiceExtensionsTests.cs`.

**Reversão:** voltar o `Service.csproj` para o `Api` 0.32.1 e desfazer os `using`. A 0.32.1 continua publicada.

## 5. Riscos

- **Janela de indexação do NuGet.** Logo depois da publicação, o `AspNetCore` 0.33.0 pode demorar a aparecer, e o `restore` do Vault falha até lá. Esperar e repetir.
- **`using` esquecido no `Program.cs`.** Sem `LumiaFoundation.AspNetCore.Commons.Extensions`, o erro é "`MapLumiaHealthChecks` não existe para `WebApplication`" (e não de pacote). O Passo 2 cobre.
- **Caminho em texto no `Dockerfile` e no `healthcheck.sh`.** Não importa a constante: se um dia o valor do contrato mudar, esses dois lugares precisam acompanhar. O teste de constantes da Foundation é o que protege o contrato.

## 6. Fora de escopo

- Atualizar o `Presentation` para o `Web` 0.33.0 (D2).
- Mudar rotas, tags, nomes de verificação ou o comportamento de `Degraded`.
- Qualquer outra atualização de pacote da Foundation (`EFRepository`, `Auth`, `Logger`, `Http.Client`).
