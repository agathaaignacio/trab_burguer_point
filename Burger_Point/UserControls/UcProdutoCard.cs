using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Burger_Point.Models;

namespace Burger_Point.UserControls
{
    public partial class UcProdutoCard : UserControl
    {
        private Produto produto;

        internal event Action<Produto, int> ProdutoAdicionado;

        public UcProdutoCard()
        {
            InitializeComponent();

            nudQuantidade.Minimum = 1;
            nudQuantidade.Value = 1;
            nudQuantidade.Maximum = 99;

            btnAdicionar.Click += btnAdicionar_Click;
        }

        internal void CarregarProduto(Produto produto)
        {
            this.produto = produto;

            lblNome.Text = produto.Nome;
            lblDescricao.Text = produto.Descricao;
            lblPreco.Text = produto.Preco.ToString("C2");

            string nomeArquivo = ObterNomeImagem(produto.Nome);
            if (!string.IsNullOrEmpty(nomeArquivo))
            {
                string caminhoImagem = Path.Combine(Application.StartupPath, "Img", nomeArquivo);
                if (File.Exists(caminhoImagem))
                {
                    picProduto.Image = Image.FromFile(caminhoImagem);
                }
            }
        }

        private string ObterNomeImagem(string nomeProduto)
        {
            return nomeProduto.Trim().ToLower() switch
            {
                "burger clássico" => "burger_classico.png",
                "cheeseburger" => "cheeseburger.png",
                "chicken crispy" => "chicken_crispy.png",
                "batata frita" => "batata_frita.png",
                "onion rings" => "onion_rings.png",
                "refrigerante" => "refrigerante.png",
                "milk-shake" => "milkshake.png",
                "sorvete" => "sorvete.png",
                "brownie" => "brownie.png",
                _ => ""
            };
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (produto == null) return;

            int quantidade = (int)nudQuantidade.Value;
            if (quantidade <= 0)
            {
                MessageBox.Show("Informe uma quantidade maior que zero.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ProdutoAdicionado?.Invoke(produto, quantidade);
            nudQuantidade.Value = 1;
        }
    }
}