# 🍔 Burger Point — Totem de Autoatendimento

<p align="center">
  <strong>Sistema de autoatendimento para lanchonetes</strong>
</p>

---

## 📌 Objetivo

O **Burger Point** é um sistema desktop de autoatendimento para uma lanchonete, desenvolvido para simular um totem onde o cliente pode consultar o cardápio, selecionar produtos, escolher quantidades e finalizar pedidos sem precisar de um atendente.

O sistema permite visualizar os produtos disponíveis, montar pedidos, alterar quantidades, remover itens e calcular automaticamente o valor total da compra.

## 💻 Tecnologias utilizadas

- C#
- .NET
- Windows Forms
- MySQL
- MySQL Workbench
- Visual Studio
- Git e GitHub

## ⚙️ Funcionalidades

- Consulta de produtos cadastrados no banco de dados.
- Exibição dos produtos em cartões visuais.
- Seleção de quantidades.
- Adição de produtos ao pedido.
- Alteração da quantidade dos produtos.
- Remoção de produtos do pedido.
- Limpeza do pedido.
- Cálculo automático do valor total.
- Registro da venda e dos respectivos itens no banco de dados.
- Confirmação do pedido com identificação da venda.

## 📁 Organização do projeto

| Pasta/Arquivo | Descrição |
|---|---|
| `Models` | Classes Produto, ItemPedido e Pedido. |
| `Dados` | Conexão com o banco de dados e acesso aos dados. |
| `UserControls` | Cartões visuais dos produtos. |
| `Forms` | Formulário principal do sistema. |
| `Img` | Imagens utilizadas nos produtos. |
| `BancoDados` | Script SQL de criação das tabelas e dados iniciais. |

## 🗄️ Configuração do banco de dados

1. Instale e inicie o MySQL ou MariaDB.
2. Abra o MySQL Workbench.
3. Execute o script SQL disponibilizado no projeto.
4. Configure localmente os dados de conexão no arquivo `Conexao.cs`.
5. Utilize suas próprias credenciais para conectar ao banco de dados.

> **🔒 Segurança:** Senhas, credenciais e informações privadas de conexão não devem ser publicadas neste repositório. Cada usuário deverá configurar sua própria conexão localmente.

## ▶️ Como executar

1. Baixe ou clone este repositório.
2. Abra a solução do projeto no Visual Studio.
3. Confira a configuração local da conexão com o banco de dados.
4. Restaure os pacotes necessários do projeto.
5. Execute a aplicação.


## 🎓 Projeto acadêmico

Projeto desenvolvido como atividade prática do curso Técnico em Desenvolvimento de Sistemas, com o objetivo de aplicar conhecimentos de C#, Windows Forms, Programação Orientada a Objetos, eventos e banco de dados.

---

<p align="center">
  <strong>🍔 Burger Point — Totem de Autoatendimento</strong>
</p>
