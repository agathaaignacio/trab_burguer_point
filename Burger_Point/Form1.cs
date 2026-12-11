using Burger_Point.Dados;
using Burger_Point.Models;
using Burger_Point.UserControls;
using System.Collections.Generic;
using System.Windows.Forms;
using MySqlConnector;

namespace Burger_Point
{
    public partial class FrmPrincipal : Form
    {
        private List<Produto> produtos = new List<Produto>();
        private Pedido pedido = new Pedido();

        public FrmPrincipal()
        {
            InitializeComponent();

            using (var conexao = Conexao.ObterConexao())
            {
                conexao.Open();
                MessageBox.Show("Conexão com o banco realizada com sucesso!");
            }

            CadastrarProdutos();

            CarregarProdutos();
        }

        private void CadastrarProdutos()
        {
            produtos.Add(new Produto(1, "Burger Clássico", "Brioche, carne suculenta, alface, tomate e molho da casa.", 24.90m, "Hambúrguer", true));
            produtos.Add(new Produto(2, "Cheeseburger", "Brioche, carne suculenta, cheddar derretido.", 19.90m, "Hambúrguer", true));
            produtos.Add(new Produto(3, "Chicken Crispy", "Frango empanado crocante, coleslaw, picles e molho da casa.", 26.50m, "Acompanhamento", true));
            produtos.Add(new Produto(4, "Batata Frita", "Batatas rústicas douradas com casca, sal grosso e ervas.", 12.00m, "Acompanhamento", true));
            produtos.Add(new Produto(5, "Onion Rings", "Anéis de cebola empanados crocantes com molho da casa.", 14.50m, "Acompanhamento", true));
            produtos.Add(new Produto(6, "Refrigerante", "Bebida gelada com gelo e rodela cítrica.", 6.00m, "Bebida", true));
            produtos.Add(new Produto(7, "Milk-Shake", "Milk-shake de chocolate com chantilly, calda e waffle.", 16.00m, "Bebida", true));
            produtos.Add(new Produto(8, "Sorvete", "Baunilha e chocolate com calda, castanhas e waffle.", 9.90m, "Sobremesa", true));
            produtos.Add(new Produto(9, "Brownie", "Brownie de chocolate com nozes, calda e sorvete.", 11.00m, "Sobremesa", true));
        }

        private void CarregarProdutos()
        {
            flpProdutos.Controls.Clear();

            foreach (Produto produto in produtos)
            {
                if (!produto.Disponivel) continue;

                UcProdutoCard card = new UcProdutoCard();
                card.CarregarProduto(produto);
                card.ProdutoAdicionado += AdicionarAoPedido;

                flpProdutos.Controls.Add(card);
            }
        }

        private void AdicionarAoPedido(Produto produto, int quantidade)
        {
            if (produto == null)
            {
                MessageBox.Show("Produto inválido.");
                return;
            }

            if (!produto.Disponivel)
            {
                MessageBox.Show("Este produto está indisponível.");
                return;
            }

            if (quantidade <= 0)
            {
                MessageBox.Show("Informe uma quantidade válida.");
                return;
            }

            pedido.AdicionarItem(produto, quantidade);

            AtualizarListaPedido();
        }

        private void AtualizarListaPedido()
        {
            lstPedido.Items.Clear();

            foreach (ItemPedido item in pedido.Itens)
            {
                lstPedido.Items.Add(
                    $"{item.Quantidade}x {item.Produto.Nome} ({item.PrecoUnitario:C2})");
            }

            lblTotal.Text = $"TOTAL: {pedido.Total:C2}";
        }

        private void ExcluirItemPedido()
        {
            if (lstPedido.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione um produto para excluir.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            pedido.RemoverItem(lstPedido.SelectedIndex);

            AtualizarListaPedido();
        }

        private void btnExcluirItem_Click(object sender, EventArgs e)
        {
            ExcluirItemPedido();
        }

        private void btnLimparPedido_Click(object sender, EventArgs e)
        {
            if (pedido.Itens.Count == 0)
            {
                MessageBox.Show("Não existem itens no pedido.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            DialogResult resultado = MessageBox.Show(
                "Deseja realmente limpar todo o pedido?",
                "Confirmar limpeza",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                pedido.Limpar();
                AtualizarListaPedido();
            }
        }

        private void btnConfirmarPedido_Click(object sender, EventArgs e)
        {
            if (pedido.Itens.Count == 0)
            {
                MessageBox.Show("Adicione produtos antes de confirmar o pedido.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            DialogResult resultado = MessageBox.Show(
                $"Deseja confirmar o pedido no valor de {pedido.Total:C2}?",
                "Confirmação do pedido",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                MessageBox.Show("Pedido confirmado com sucesso!",
                    "Burger Point",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                pedido.Limpar();
                AtualizarListaPedido();
            }
        }
    }
}
