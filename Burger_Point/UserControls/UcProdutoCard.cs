
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Burger_Point.Models;
using System.IO;

namespace Burger_Point.UserControls
{
    public partial class UcProdutoCard : UserControl
    {
        private Produto produto;

        internal event Action<Produto> ProdutoAdicionado;

        public int QuantidadeSelecionada { get; private set; }

        public UcProdutoCard()
        {
            InitializeComponent();

            btnAdicionar.Click += btnAdicionar_Click;
        }

        internal void CarregarProduto(Produto produto)
        {
            this.produto = produto;

            lblNome.Text = produto.Nome;
            lblDescricao.Text = produto.Descricao;
            lblPreco.Text = "R$ " + produto.Preco.ToString("F2");

            string caminho = "";

            switch (produto.Nome)
            {
                case "Burger clássico":
                    caminho = "burger_classico.png";
                    break;

                case "Cheeseburger":
                    caminho = "cheeseburger.png";
                    break;

                case "Chicken crispy":
                    caminho = "chicken_crispy.png";
                    break;

                case "Batata frita":
                    caminho = "batata_frita.png";
                    break;

                case "Onion rings":
                    caminho = "onion_rings.png";
                    break;

                case "Refrigerante":
                    caminho = "refrigerante.png";
                    break;

                case "Milk-shake":
                    caminho = "milkshake.png";
                    break;

                case "Sorvete":
                    caminho = "sorvete.png";
                    break;

                case "Brownie":
                    caminho = "brownie.png";
                    break;
            }

            string pasta = Path.Combine(Application.StartupPath, "Img");
            string arquivo = Path.Combine(pasta, caminho);

            if (File.Exists(arquivo))
            {
                picProduto.Image = Image.FromFile(arquivo);
            }
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            QuantidadeSelecionada = Quantidade();

            ProdutoAdicionado?.Invoke(produto);

            nudQuantidade.Value = 1;
        }

        public int Quantidade()
        {
            return (int)nudQuantidade.Value;
        }
    }
}
