
using System;

namespace Burger_Point.Models
{
    internal class ItemPedido
    {
        private Produto produto;
        private int quantidade;
        private decimal precoUnitario;

        public ItemPedido(Produto produto, int quantidade, decimal precoUnitario)
        {
            if (produto == null)
                throw new ArgumentNullException(nameof(produto));

            if (quantidade <= 0)
                throw new ArgumentException("Quantidade inválida.");

            if (precoUnitario < 0)
                throw new ArgumentException("Preço inválido.");

            this.Produto = produto;
            this.Quantidade = quantidade;
            this.PrecoUnitario = precoUnitario;
        }

        public int Quantidade
        {
            get => quantidade;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Quantidade inválida.");

                quantidade = value;
            }
        }

        public decimal PrecoUnitario
        {
            get => precoUnitario;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Preço inválido.");

                precoUnitario = value;
            }
        }

        internal Produto Produto
        {
            get => produto;
            set => produto = value;
        }

        public decimal Subtotal => Quantidade * PrecoUnitario;
    }
}
