# Teste Prático - Arquitetura de Software (.NET 10)

Bem-vindo ao teste prático! Este mini-repositório reflete uma fatia da nossa arquitetura base usando .NET 10, Clean Architecture e MediatR.

Atualmente, existe um fluxo base para a entidade `Cliente`, mas que pode conter inconsistências.

## Como Executar o Projeto

Pré-requisito: .NET 10 SDK instalado.

**Via terminal** (VS Code, Antigravity, etc.):
```bash
dotnet restore
dotnet run --project src/TesteJunior.API
```

**Via Visual Studio 2026:**
1. Abra o arquivo `TesteJunior.slnx` na raiz do repositório.
2. Defina `TesteJunior.API` como projeto de inicialização (clique com o botão direito no projeto → "Definir como Projeto de Inicialização", caso não seja selecionado automaticamente).
3. Pressione `F5` (ou `Ctrl+F5` para rodar sem debugar) para compilar, rodar e debugar a aplicação normalmente, com breakpoints, watch, etc.

Em ambos os casos, a API vai expor o Swagger em `https://localhost:<porta>/swagger` (a porta exata aparece no console, ou no `launchSettings.json`/perfil do Visual Studio) — use-o para explorar e testar os endpoints.

O projeto usa **Entity Framework Core InMemory**: não é necessário instalar ou configurar nenhum banco de dados. Importante: o banco **começa vazio** (sem clientes pré-cadastrados) e os dados são perdidos a cada reinício da aplicação. Por isso, para testar o `POST /pedidos`, você precisará primeiro ter corrigido e usado o `POST /clientes` para obter um `ClienteId` válido.

## Sua Tarefa:

**1. Analise e Corrija o Fluxo Base**
- Analise o padrão arquitetural utilizado para a entidade `Cliente`.
- Garanta que o endpoint `POST /clientes` esteja funcionando corretamente, salvando dados na memória e retornando o `Id` gerado. (Dica: o código atual possui pequenos erros estruturais intencionais que impedem seu funcionamento. Você precisará investigá-los).

**2. Nova Funcionalidade: Registro de Pedido**
Para este teste, vamos usar um domínio que todos conhecem: um sistema de Delivery.
Sua tarefa é criar o fluxo completo para registrar um novo pedido no sistema:

- Crie a entidade `Pedido` contendo: `Id`, `CodigoRastreio`, `DescricaoItem` (ex: "Pizza de Calabresa", "Hambúrguer Artesanal") e `ClienteId`.
- **Regra de Negócio 1:** O `CodigoRastreio` não deve ser enviado no corpo da requisição; ele deve ser gerado automaticamente pela aplicação no momento da criação (use um padrão simples, ex: `PED-{numero aleatório}`).
- **Regra de Negócio 2:** Um pedido deve, obrigatoriamente, estar vinculado a um Cliente existente. O sistema deve validar isso.
- Implemente o fluxo completo (Repository, Command, Handler, Endpoint) seguindo estritamente o mesmo padrão de separação de responsabilidades já usado no fluxo de `Cliente` (Clean Architecture, Minimal API, MediatR).
- Disponibilize o endpoint `POST /pedidos`.

## Entrega
Faça um fork deste repositório, crie uma branch e abra um Pull Request quando finalizar. O uso de ferramentas de IA (Copilot, ChatGPT, etc.) é liberado, mas prepare-se para explicar suas decisões técnicas e a estrutura do código durante a nossa revisão.
