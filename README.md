# AgendaClientes API

API REST desenvolvida em **C# / .NET 6** para gestão de clientes, telefones e agendamentos, estruturada em camadas para separação de responsabilidades, autenticação baseada em papéis (`Admin` e `Usuário`), prevenção de conflito de horários e registro de auditoria.

## Funcionalidades principais

- **Gestão de Clientes e Telefones:** operações CRUD, validação de dados e consulta de endereço via CEP (ViaCEP).
- **Agendamentos:** criação, consulta e cancelamento com verificação de conflito de horários e regras de acesso por perfil (`Admin` / `Usuário`).
- **Autenticação e Autorização:** controle de acesso baseado em papéis e estado de ativação de usuário.
- **Auditoria:** registro automático de operações relevantes no sistema.

## Arquitetura do projeto

A solução está dividida em projetos independentes para facilitar a manutenção e os testes:

- `AgendaClientes` — API Web ASP.NET Core (`net6.0`), Controllers, DTOs e configuração da aplicação.
- `AgendaClientes.Domain` — Entidades de domínio e regras/contratos centrais.
- `AgendaClientes.Data` — Contexto do Entity Framework Core e mapeamentos de dados.
- `AgendaClientes.Repository` — Implementação de acesso a dados.
- `AgendaClientes.Services` — Regras de negócio, validações e serviços da aplicação.

## Tecnologias utilizadas

- **Linguagem e Framework:** C#, .NET 6 (ASP.NET Core Web API)
- **Acesso a dados:** Entity Framework Core, SQL Server
- **Documentação da API:** Swagger / OpenAPI
- **Conteinerização:** Docker

## Como executar localmente

1. Clone o repositório e entre na pasta da solução:
   ```bash
   git clone [https://github.com/gustavogregorio1986/AgendaClientes.git](https://github.com/gustavogregorio1986/AgendaClientes.git)
   cd AgendaClientes
   ```
2. Ajuste a `ConnectionStrings` no `appsettings.json` (ou variáveis de ambiente) para o seu SQL Server.
3. Restaure os pacotes e compile a solução:
   ```bash
   dotnet restore
   dotnet build
   ```
4. Execute a API:
   ```bash
   dotnet run --project AgendaClientes/AgendaClientes.csproj
   ```

## Como executar com Docker

Certifique-se de ter o **Docker Desktop** em execução na sua máquina.

1. Na pasta raiz da solução (`AgendaClientes`), gere a imagem da API apontando para o `Dockerfile` dentro da pasta do projeto Web:
   ```bash
   docker build -f .\AgendaClientes\Dockerfile -t agendaclientes-api .
   ```
2. Suba o container mapeando a porta `5000` da máquina para a porta `80` do container:
   ```bash
   docker run -d -p 5000:80 --name agendaclientes-api agendaclientes-api
   ```
3. Acompanhe os logs para verificar se a aplicação [.NET](https://dotnet.microsoft.com/) iniciou corretamente:
   ```bash
   docker logs -f agendaclientes-api
   ```
4. Acesse a documentação interativa no navegador em `http://localhost:5000/swagger` (ajustando a porta se necessário).

Para parar e remover o container quando terminar os testes:

```bash
docker stop agendaclientes-api
docker rm agendaclientes-api
```

## Autor

Desenvolvido por **Gustavo Gregório**.
