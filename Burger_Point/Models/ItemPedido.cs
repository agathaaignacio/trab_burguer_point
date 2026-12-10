using System;
using System.Collections.Generic;
using System.Text;

namespace Burger_Point.Models
{
    internal class ItemPedido
    {
        private Produto produto;
        private int quantidade;
        private decimal precoUnitario;

        public ItemPedido(Produto produto, int quantidade, decimal precoUnitario)
        {
            this.Produto = produto;
            this.Quantidade = quantidade;
            this.PrecoUnitario = precoUnitario;
        }

        public int Quantidade { get => quantidade; set => quantidade = value; }
        public decimal PrecoUnitario { get => precoUnitario; set => precoUnitario = value; }
        internal Produto Produto { get => produto; set => produto = value; }

        public decimal Subtotal => Quantidade * PrecoUnitario;

    }
}
