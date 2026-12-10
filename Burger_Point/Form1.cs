using Burger_Point.Models;
using Burger_Point.UserControls;
using System.Collections.Generic;
using System.Windows.Forms;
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

            CadastrarProdutos();

            CarregarProdutos();
        }

        private void CadastrarProdutos()
        {
            produtos.Add(new Produto(1, "Burger clássico", "Brioche, carne suculenta, alface, tomate e molho da casa.", 24.90m, "Hambúrguer", true));
            produtos.Add(new Produto(2, "Cheeseburger", "Brioche, carne suculenta, cheddar derretido.", 19.90m, "Hambúrguer", true));
            produtos.Add(new Produto(3, "Chicken crispy", "Frango empanado crocante, coleslaw, picles e molho da casa.", 26.50m, "Acompanhamento", true));
            produtos.Add(new Produto(4, "Batata frita", "Batatas rústicas douradas com casca, sal grosso e ervas.", 12.00m, "Acompanhamento", true));
            produtos.Add(new Produto(5, "Onion rings", "Anéis de cebola empanados crocantes com molho da casa.", 14.50m, "Acompanhamento", true));
            produtos.Add(new Produto(6, "Refrigerante", "Bebida gelada com gelo e rodela cítrica.", 6.00m, "Bebida", true));
            produtos.Add(new Produto(7, "Milk-shake", "Milk-shake de chocolate com chantilly, calda e waffle.", 16.00m, "Bebida", true));
            produtos.Add(new Produto(8, "Sorvete", "Baunilha e chocolate com calda, castanhas e waffle.", 9.90m, "Sobremesa", true));
            produtos.Add(new Produto(9, "Brownie", "Brownie de chocolate com nozes, calda e sorvete.", 11.00m, "Sobremesa", true));
        }

        private void CarregarProdutos()
        {
            flpProdutos.Controls.Clear();

            foreach (Produto produto in produtos)
            {
                UcProdutoCard card = new UcProdutoCard();

                card.CarregarProduto(produto);
                card.ProdutoAdicionado += AdicionarAoPedido;

                flpProdutos.Controls.Add(card);
            }
        }

        private void AdicionarAoPedido(Produto produto)
        {
            ItemPedido item = new ItemPedido(produto, 1, produto.Preco);

            pedido.AdicionarItem(item);

            AtualizarListaPedido();

            MessageBox.Show(produto.Nome + " adicionado ao pedido!");
        }

        private void AtualizarListaPedido()
        {
            lstPedido.Items.Clear();

            foreach(ItemPedido item in pedido.Itens)
            {
                lstPedido.Items.Add(item.Produto.Nome + " - R$ " + item.Subtotal.ToString("F2"));
            }

            lblTotal.Text = "Total: R$ " + pedido.Total.ToString("F2");
        }
        
    }
}
