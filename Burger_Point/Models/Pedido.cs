using System;
using System.Collections.Generic;
using System.Text;

namespace Burger_Point.Models
{
    internal class Pedido
    {
        public List<ItemPedido> Itens = new List<ItemPedido>();
        public decimal Total = 0;

        public void AdicionarItem(ItemPedido item)
        {
            Itens.Add(item);
            Total = Total + item.Subtotal;
        }
    }
}
