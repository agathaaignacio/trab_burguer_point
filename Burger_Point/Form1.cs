
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Burger_Point.Dados;
using Burger_Point.Models;
using Burger_Point.UserControls;

namespace Burger_Point
{
    public partial class FrmPrincipal : Form
    {
        private List<Produto> produtos = new List<Produto>();
        private Pedido pedido = new Pedido();

        public FrmPrincipal()
        {
            InitializeComponent();

            produtos = ProdutoRepository.ListarProdutos();

            CarregarProdutos();

            AtualizarListaPedido();
        }

        // Carrega os produtos no cardápio
        private void CarregarProdutos()
        {
            flpProdutos.Controls.Clear();

            foreach (Produto produto in produtos)
            {
                if (!produto.Disponivel)
                    continue;

                UcProdutoCard card = new UcProdutoCard();

                card.CarregarProduto(produto);
                card.ProdutoAdicionado += AdicionarAoPedido;

                flpProdutos.Controls.Add(card);
            }
        }

        // Adiciona o produto ao pedido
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

        // Atualiza a lista e o valor total
        private void AtualizarListaPedido()
        {
            lstPedido.Items.Clear();

            foreach (ItemPedido item in pedido.Itens)
            {
                lstPedido.Items.Add(
                    item.Produto.Nome + " - " +
                    item.Quantidade + "x " +
                    item.PrecoUnitario.ToString("C2")
                );
            }

            lblTotal.Text = "TOTAL: " + pedido.Total.ToString("C2");
        }

        // Carrega a quantidade do produto selecionado
        private void lstPedido_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstPedido.SelectedIndex == -1)
                return;

            ItemPedido item = pedido.Itens[lstPedido.SelectedIndex];

            nudAlterarQuantidade.Value = item.Quantidade;
        }

        // Altera a quantidade do produto selecionado
        private void btnAlterarQuantidade_Click(object sender, EventArgs e)
        {
            if (lstPedido.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione um produto do pedido.");
                return;
            }

            int indice = lstPedido.SelectedIndex;

            int quantidade = (int)nudAlterarQuantidade.Value;

            pedido.Itens[indice].Quantidade = quantidade;

            AtualizarListaPedido();

            lstPedido.SelectedIndex = indice;
        }

        // Remove o produto selecionado
        private void btnCancelarPedido_Click(object sender, EventArgs e)
        {
            if (lstPedido.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Selecione um produto do pedido para cancelar.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            pedido.RemoverItem(lstPedido.SelectedIndex);

            AtualizarListaPedido();

            nudAlterarQuantidade.Value = 1;
        }

        // Limpa todos os produtos do pedido
        private void btnLimparPedido_Click(object sender, EventArgs e)
        {
            if (pedido.Itens.Count == 0)
            {
                MessageBox.Show(
                    "Não existem itens no pedido.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult resultado = MessageBox.Show(
                "Deseja realmente limpar todo o pedido?",
                "Confirmar limpeza",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado == DialogResult.Yes)
            {
                pedido.Limpar();

                AtualizarListaPedido();

                nudAlterarQuantidade.Value = 1;
            }
        }

        // Confirma e registra o pedido no banco de dados
        private void btnConfirmarPedido_Click(object sender, EventArgs e)
        {
            if (pedido.Itens.Count == 0)
            {
                MessageBox.Show(
                    "Adicione produtos antes de confirmar o pedido.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult resultado = MessageBox.Show(
                "Deseja confirmar o pedido no valor de " +
                pedido.Total.ToString("C2") + "?",
                "Confirmação do pedido",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    int idPedido = PedidoRepository.SalvarPedido(pedido);

                    MessageBox.Show(
                        "Pedido registrado com sucesso!\n\nNúmero da venda: " + idPedido,
                        "Burger Point",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    pedido.Limpar();

                    AtualizarListaPedido();

                    nudAlterarQuantidade.Value = 1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Não foi possível registrar o pedido.\n\nErro: " + ex.Message,
                        "Erro",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }
    }
}
