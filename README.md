# Fundação Manager

Sistema web para cadastro e gerenciamento de Fundações de Apoio, desenvolvido como parte do desafio técnico do processo seletivo para a vaga de Estágio em TI do Conveniar.

## Sobre o projeto

O Fundação Manager permite gerenciar informações de Fundações de Apoio de maneira simples e organizada, disponibilizando uma interface web integrada a uma API desenvolvida em C#.

O projeto foi desenvolvido sem a utilização de frameworks web, seguindo os requisitos do desafio e aplicando conceitos de programação orientada a objetos, arquitetura em camadas e boas práticas de desenvolvimento de software.

## Funcionalidades

- Cadastro de fundações de apoio.
- Consulta de fundações pelo CNPJ.
- Listagem dos registros cadastrados.
- Alteração dos dados de uma fundação.
- Exclusão de registros com confirmação.
- Bloqueio de CNPJs duplicados.
- Validação dos campos obrigatórios.
- Validação e normalização de CNPJs numéricos e alfanuméricos.
- Validação de e-mail e telefone.
- Mensagens de sucesso e erro.
- Contador de fundações cadastradas.
- Interface responsiva.
- Persistência dos dados em banco de dados relacional.

## Tecnologias utilizadas

| Tecnologia | Finalidade |
|---|---|
| C# | Desenvolvimento do backend |
| .NET 10 | Plataforma de desenvolvimento e execução |
| HttpListener | Implementação do servidor HTTP |
| SQLite | Banco de dados relacional |
| Microsoft.Data.Sqlite | Comunicação com o banco de dados |
| NuGet | Gerenciamento de dependências |
| HTML5 | Estrutura da interface |
| CSS3 | Estilização e responsividade |
| JavaScript | Interação com o usuário e integração com a API |
| Git e GitHub | Controle de versão |

## Arquitetura

A aplicação possui uma arquitetura monolítica organizada em camadas, utilizando os padrões Repository Pattern e Service Layer.

A separação das responsabilidades foi adotada para facilitar a leitura, manutenção e evolução do código.

| Componente | Responsabilidade |
|---|---|
| Modelos | Representação das entidades do sistema |
| Controladores | Recebimento de requisições e envio de respostas HTTP |
| Serviços | Aplicação das regras de negócio |
| Repositórios | Acesso e manipulação dos dados |
| Validadores | Normalização e validação das informações |
| Infraestrutura | Configuração do banco e do servidor HTTP |
| wwwroot | Arquivos estáticos do frontend |
| Program.cs | Inicialização e configuração das dependências |

O fluxo de comunicação da aplicação ocorre da seguinte forma:

Frontend → Servidor HTTP → Controller → Service → Repository → SQLite

## Decisões técnicas

**Repository Pattern:** utilizado para separar as operações de acesso ao banco de dados da lógica de negócio, proporcionando maior organização e abstração.

**Service Layer:** responsável por centralizar as regras de negócio, incluindo validações e controle de duplicidade de CNPJ.

**Injeção de dependência:** realizada manualmente por meio dos construtores das classes, sem a utilização de frameworks.

**SQLite:** escolhido por ser um banco de dados relacional leve, persistente e que não necessita da instalação de um servidor separado.

**HttpListener:** utilizado para implementar o servidor HTTP e o roteamento das requisições sem depender de frameworks web.

## Banco de dados

O sistema utiliza uma tabela denominada `fundacoes`, responsável pelo armazenamento dos registros.

| Campo | Tipo | Restrição |
|---|---|---|
| id | INTEGER | PRIMARY KEY, AUTOINCREMENT |
| nome | TEXT | NOT NULL |
| cnpj | TEXT | NOT NULL, UNIQUE |
| email | TEXT | NOT NULL |
| telefone | TEXT | NOT NULL |
| instituicao | TEXT | NOT NULL |

O banco de dados é inicializado automaticamente na primeira execução da aplicação.

A unicidade do CNPJ é verificada na camada de serviços e garantida pela restrição UNIQUE no banco de dados.

## API

A comunicação entre frontend e backend é realizada por meio de requisições HTTP, utilizando JSON como formato de troca de dados.

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/fundacoes` | Listar fundações |
| GET | `/api/fundacoes/cnpj/{cnpj}` | Consultar uma fundação pelo CNPJ |
| POST | `/api/fundacoes` | Cadastrar uma fundação |
| PUT | `/api/fundacoes/{id}` | Atualizar uma fundação |
| DELETE | `/api/fundacoes/{id}` | Excluir uma fundação |

### Exemplo de corpo de requisição para cadastro

    {
        "nome": "Fundação Exemplo",
        "cnpj": "11222333000181",
        "email": "contato@example.org",
        "telefone": "3133334444",
        "instituicao": "Universidade Federal"
    }

### Códigos HTTP

| Código | Descrição |
|---|---|
| 200 | Operação realizada com sucesso |
| 201 | Registro criado |
| 400 | Dados inválidos |
| 404 | Registro ou rota não encontrada |
| 405 | Método não permitido |
| 409 | Conflito de CNPJ |
| 500 | Erro interno do servidor |

## Como executar o projeto

### Pré-requisitos

- .NET 10 SDK.
- Git, caso o projeto seja obtido por meio do repositório.

Não é necessária a instalação de um servidor de banco de dados.

### Instalação e execução

Clone o repositório ou extraia os arquivos compactados do projeto.

Abra um terminal na pasta raiz do projeto e execute:

    dotnet restore src/FundacaoManager

Em seguida, compile a aplicação:

    dotnet build src/FundacaoManager

Execute o servidor:

    dotnet run --project src/FundacaoManager

Após a inicialização, acesse o seguinte endereço pelo navegador:

http://localhost:8080/

Para encerrar a aplicação, utilize Ctrl + C no terminal.

## Boas práticas adotadas

- Separação de responsabilidades.
- Programação orientada a objetos.
- Encapsulamento e abstração.
- Utilização de interfaces.
- Injeção de dependência manual.
- Consultas SQL parametrizadas.
- Validação dos dados no backend.
- Tratamento de exceções.
- Utilização de códigos HTTP apropriados.
- Reutilização de métodos para evitar duplicação de código.
- Utilização de textContent na renderização dos dados, reduzindo riscos de XSS.
- Versionamento do código com Git.

## Testes

Durante o desenvolvimento, foram realizados testes manuais das operações da API utilizando PowerShell e navegador.

Os principais cenários verificados incluem:

- Cadastro de uma fundação.
- Consulta por CNPJ existente.
- Consulta por CNPJ inexistente.
- Tentativa de cadastro duplicado.
- Alteração de registros.
- Exclusão de registros.

A implementação de testes automatizados é uma possibilidade de evolução futura do projeto.

## Melhorias futuras

- Implementação de testes unitários e de integração automatizados.
- Aprimoramento do isolamento entre a lógica de negócio e a infraestrutura.
- Paginação da listagem de fundações.
- Aprimoramento do registro de logs.
- Suporte ao processamento concorrente de requisições, caso necessário.

## Demonstração da aplicação

### Interface principal

![Interface principal](imagens/interface.png)

### Cadastro de fundações

![Cadastro](imagens/cadastro.png)

### Consulta por CNPJ

![Consulta](imagens/consulta.png)

### Validação de duplicidade

![Validação](imagens/validacao.png)

## Demonstração online

A aplicação também está disponível para demonstração através do Render:

**Acessar aplicação:** [[link Render](https://fundacao-manager.onrender.com)]

A versão online utiliza o plano gratuito de hospedagem.

Os dados armazenados no SQLite da versão online podem ser reinicializados devido às limitações de armazenamento da hospedagem gratuita.

Para utilização com persistência de dados, recomenda-se a execução local conforme as instruções disponíveis neste documento.

A aplicação online possui finalidade demonstrativa e deve ser utilizada exclusivamente com dados fictícios.

## Considerações finais

O desenvolvimento deste projeto possibilitou a aplicação prática de conceitos de engenharia de software e o aprendizado de C#, desenvolvimento de APIs HTTP, integração entre frontend e backend e persistência de dados.

Busquei desenvolver uma solução funcional, organizada e de fácil execução, respeitando as restrições propostas no desafio técnico.
