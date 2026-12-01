# Receitas da Vovó

Aplicativo mobile para guardar e organizar receitas de família. Projeto final da disciplina de Desenvolvimento Mobile, Ciência da Computação, URI Erechim.

**Integrantes:** Gabriel David Ribeiro da Silva, Laís Antunes dos Santos e Lucas Bogo dos Santos.

## O que o app faz

- Cadastro e login de usuários (senha guardada com hash PBKDF2 e salt).
- Cadastro, edição e exclusão de receitas, com foto, categoria, dificuldade, tempo e porções.
- Busca por nome ou ingrediente e filtro por categoria.
- Favoritas.
- Lista de compras gerada a partir dos ingredientes da receita, separada por seção.
- Gerenciamento de categorias.
- Perfil com foto, exportação das receitas e saída da conta.
- Painel do administrador, que mostra as tabelas do banco (somente leitura).

## Tecnologias

- .NET 10 e .NET MAUI (Android)
- SQLite com sqlite-net-pcl (padrão DAO em `Services/DatabaseService.cs`)
- CommunityToolkit.Mvvm (padrão MVVM)

## Como executar

1. Instale o Visual Studio com a carga de trabalho de desenvolvimento .NET MAUI e o SDK do .NET 10.
2. Abra `ReceitasDaVovo.slnx`.
3. Escolha um emulador Android (ou um aparelho) e execute o projeto.

Os pacotes NuGet são restaurados automaticamente na primeira compilação.

## Estrutura

```
ReceitasDaVovo/
  Models/       entidades do banco (Categoria, Receita, ItemListaCompras, Usuario)
  Services/     DAO, autenticação, fotos e utilitários
  ViewModels/   lógica de cada tela
  Views/        telas em XAML
  Resources/    imagens, fontes, ícone e estilos
  Platforms/    arquivos específicos do Android e do Windows
```

## Banco de dados

Arquivo local `receitasdavovo.db3`, com as tabelas `Categoria`, `Receita`, `ItemListaCompras` e `Usuario`.
Uma categoria tem várias receitas e uma receita pode originar vários itens da lista de compras.
O diagrama entidade-relacionamento está na pasta `docs`.

## Conta de administrador

A conta do administrador é criada automaticamente na primeira execução. O e-mail e a senha ficam em `Services/ContaAdmin.cs`.
