# Gestão de Serviços

Sistema web para cadastro de clientes, abertura de ordens de serviço e geração de orçamentos imprimíveis. O técnico registra o defeito relatado, lança as peças com seus valores e imprime (ou salva em PDF) o orçamento para enviar ao cliente.

Projeto de estudo desenvolvido com metodologia ativa, migrando a experiência com C# e Windows Forms (banco ACCDB) para uma arquitetura web com API.

## Funcionalidades

- Cadastro e listagem de clientes
- Abertura de ordem de serviço (OS) com o defeito relatado
- Lançamento e remoção de peças/serviços com quantidade e valor unitário
- Cálculo automático do total do orçamento (feito na API)
- Página de orçamento pronta para impressão ou PDF

## Arquitetura

```
 Site (HTML + Bootstrap + JavaScript) ──┐
                                        ├──► API ASP.NET Core ──► PostgreSQL (Supabase)
 Windows Forms (planejado) ─────────────┘     (regras de negócio)
```

A API é o único ponto de acesso ao banco. Os clientes (site e, futuramente, o desktop) apenas enviam e recebem JSON por HTTP. Assim, as regras de negócio ficam em um só lugar e o orçamento tem o mesmo resultado em qualquer interface.

Decisões principais:

- **Total calculado na API:** o valor do orçamento nunca é somado no navegador, evitando divergência entre telas.
- **DTOs:** o cliente da API envia apenas os campos necessários; `Id`, `Status` e `Total` são controlados pelo servidor.
- **Validações no servidor:** quantidade e valor maiores que zero, cliente existente e defeito obrigatório.
- **Segredos fora do código:** a connection string fica em User Secrets, e não no repositório.

## Tecnologias

| Camada | Tecnologia |
|---|---|
| API | C#, ASP.NET Core Web API (.NET 9) |
| Acesso a dados | Entity Framework Core (migrations) + Npgsql |
| Banco de dados | PostgreSQL hospedado no Supabase |
| Front-end | HTML, CSS, JavaScript (`fetch`) e Bootstrap 5 |
| Documentação da API | Swagger (OpenAPI) |
| Controle de versão | Git e GitHub |

## Endpoints

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/clientes` | Lista os clientes |
| POST | `/api/clientes` | Cadastra um cliente |
| GET | `/api/ordens` | Lista as ordens de serviço |
| POST | `/api/ordens` | Abre uma ordem de serviço |
| GET | `/api/ordens/{id}` | Retorna a OS com cliente, itens e total |
| POST | `/api/ordens/{id}/itens` | Adiciona uma peça/serviço à OS |
| DELETE | `/api/ordens/{id}/itens/{itemId}` | Remove um item da OS |

Exemplo de abertura de OS:

```json
POST /api/ordens
{ "clienteId": 1, "defeito": "Tela quebrada" }
```

Exemplo de item:

```json
POST /api/ordens/1/itens
{ "descricao": "Tela", "quantidade": 1, "valorUnitario": 350 }
```

## Modelo de dados

- **Cliente:** Id, Nome, Telefone, Email
- **OrdemServico:** Id, ClienteId, Defeito, Status, DataAbertura
- **ItemOrcamento:** Id, OrdemServicoId, Descricao, Quantidade, ValorUnitario

`Total` (da OS) e `Subtotal` (do item) são propriedades calculadas e não são gravadas no banco.

## Como executar

### Requisitos

- Visual Studio 2022 com a carga de trabalho **ASP.NET e desenvolvimento para a Web**
- .NET 9 SDK
- Um banco PostgreSQL (este projeto usa um projeto gratuito do [Supabase](https://supabase.com))

### Passos

1. Clone o repositório e abra a solução no Visual Studio.

2. Configure a connection string nos **User Secrets** (clique com o botão direito no projeto `GestaoServicos.Api` > *Gerenciar Segredos do Usuário*):

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=SEU_HOST;Port=5432;Database=postgres;Username=SEU_USUARIO;Password=SUA_SENHA;SSL Mode=Require;Trust Server Certificate=true"
     }
   }
   ```

3. Crie as tabelas, no Console do Gerenciador de Pacotes (projeto padrão `GestaoServicos.Api`):

   ```
   Update-Database
   ```

4. Execute com **F5**. O site abre em `https://localhost:7042/` (a porta pode variar) e o Swagger em `/swagger`.

> A senha do banco nunca deve ser colocada no `appsettings.json`. Em ambiente de hospedagem, use variáveis de ambiente.

## Estrutura do projeto

```
GestaoServicos.Api/
├── Controllers/   → ClientesController, OrdensController
├── Models/        → Cliente, OrdemServico, ItemOrcamento
├── Dtos/          → objetos de entrada da API
├── Data/          → AppDbContext (Entity Framework)
├── Migrations/    → histórico de criação do banco
└── wwwroot/       → site (index, ordens e orcamento em HTML + Bootstrap)
```

## Próximos passos

- [ ] Cliente Windows Forms consumindo a API (`HttpClient`)
- [ ] Edição e exclusão de clientes
- [ ] Atualização do status da OS (aberta, orçada, aprovada, concluída)
- [ ] Autenticação de usuários
- [ ] Versão do front-end em React
- [ ] Publicação da API em um servidor

## O que este projeto me ensinou

- Separar interface, regras de negócio e banco de dados em camadas
- Criar uma API REST e consumi-la com `fetch`
- Modelar um banco relacional com Entity Framework e migrations
- Proteger credenciais com User Secrets
- Usar Git e GitHub para versionar o projeto

## Autor

Preencha com seu nome, LinkedIn e e-mail.
