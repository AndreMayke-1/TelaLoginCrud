TelaLoginCrud

Sistema web desenvolvido em ASP.NET Core com autenticação de usuários e operações de CRUD (Create, Read, Update e Delete) para gerenciamento de vendas/produtos.

?? Sobre o projeto

O TelaLoginCrud é uma aplicação web que permite ao usuário realizar cadastro e login no sistema e, após a autenticação, acessar o gerenciamento de vendas.

O sistema possui uma interface simples e objetiva, permitindo cadastrar, visualizar, editar e excluir registros de vendas.

Funcionalidades
 Cadastro de novos usuários
 Login e autenticação
 Logout
 Recuperação de senha
 Reenvio de e-mail de confirmação
 Cadastro de novas vendas
 Listagem de vendas cadastradas
 Edição de registros
 Visualização dos detalhes de uma venda
 Exclusão de registros
 Controle de acesso para usuários autenticados
Telas

Login

Tela destinada à autenticação do usuário, com campos para e-mail e senha.

Também estão disponíveis as opções de:

Esqueci minha senha
Registrar novo usuário
Reenviar e-mail de confirmação
Lembrar acesso
Página inicial

Após realizar o login, o usuário é direcionado para a página inicial do sistema.

Gerenciamento de vendas

A aplicação apresenta uma tabela com os registros cadastrados, contendo informações como:

Campo	Descrição
Produto	Nome do produto vendido
Quantidade	Quantidade comercializada
Preço	Valor da venda
DataVenda	Data e horário da venda

Cada registro possui as opções de Edit, Details e Delete.

??? Tecnologias utilizadas
C#
ASP.NET Core
ASP.NET Core Identity
Entity Framework Core
HTML5
CSS3
Bootstrap
Razor Views
Banco de dados relacional
?? Estrutura do projeto

Uma possível estrutura da aplicação:

TelaLoginCrud/
?
??? Controllers/
?   ??? HomeController.cs
?   ??? VendasController.cs
?
??? Data/
?   ??? ApplicationDbContext.cs
?
??? Models/
?   ??? Venda.cs
?   ??? ErrorViewModel.cs
?
??? Views/
?   ??? Home/
?   ??? Vendas/
?   ?   ??? Index.cshtml
?   ?   ??? Create.cshtml
?   ?   ??? Edit.cshtml
?   ?   ??? Details.cshtml
?   ?   ??? Delete.cshtml
?   ?
?   ??? Shared/
?
??? Areas/
?   ??? Identity/
?
??? wwwroot/
?   ??? css/
?   ??? js/
?   ??? lib/
?
??? appsettings.json
??? Program.cs
??? TelaLoginCrud.csproj


A estrutura acima pode variar de acordo com a organização atual do projeto.

?? Como executar o projeto
Pré-requisitos

Antes de executar a aplicação, certifique-se de ter instalado:

.NET SDK compatível com a versão do projeto
Visual Studio 2022 ou Visual Studio Code
Banco de dados utilizado pela aplicação
1. Clone o repositório
git clone URL_DO_SEU_REPOSITORIO


Entre na pasta:

cd TelaLoginCrud

2. Configure o banco de dados

Verifique a connection string no arquivo:

appsettings.json


Exemplo:

{
  "ConnectionStrings": {
    "DefaultConnection": "SUA_CONNECTION_STRING"
  }
}


Substitua pela conexão correspondente ao seu banco de dados.

3. Execute as migrations

Caso o projeto utilize Entity Framework Core:

dotnet ef database update

4. Execute a aplicação
dotnet run


Ou abra o projeto no Visual Studio e execute utilizando Ctrl + F5 ou F5.

?? Autenticação

A aplicação utiliza o sistema de autenticação do ASP.NET Core Identity.

O usuário pode:

Criar uma conta;
Realizar login;
Acessar as funcionalidades protegidas;
Gerenciar os registros de vendas;
Encerrar a sessão através do Logout.

As funcionalidades de gerenciamento ficam disponíveis para usuários autenticados.

?? Exemplo de registro

Um exemplo de venda cadastrada no sistema:

Produto:     Prateleira
Quantidade:  3
Preço:       200,00
DataVenda:   13/08/2026 10:12:00

## ??? Telas do sistema

### ?? Login

![Tela de Login](imagens/Login.png)

### ?? Página inicial

![Página inicial](imagens/Tela-inicial.png)

### ?? Gerenciamento de vendas

![Lista de vendas](imagens/Vendas.png)


?? Objetivo

O projeto foi desenvolvido com o objetivo de praticar e demonstrar conceitos importantes do desenvolvimento web com ASP.NET Core, incluindo:

Desenvolvimento MVC;
Autenticação e autorização;
ASP.NET Core Identity;
Entity Framework Core;
Operações CRUD;
Integração com banco de dados;
Desenvolvimento de interfaces web;
Organização de projetos em C#.
?? Melhorias futuras

Algumas funcionalidades que podem ser adicionadas futuramente:

 Dashboard com indicadores de vendas
 Pesquisa e filtros de produtos
 Paginação da tabela
 Validações mais completas nos formulários
 Controle de permissões por perfil
 Relatórios de vendas
 Gráficos de vendas
 Melhorias no layout e responsividade
 Testes automatizados
????? Autor

André Mayke Lima Santana

Projeto desenvolvido para fins de estudo e prática com ASP.NET Core e C#.

? Se este projeto foi útil para você, considere deixar uma estrela no repositório!