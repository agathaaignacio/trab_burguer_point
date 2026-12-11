
using System;
using System.Collections.Generic;
using System.Linq;

namespace Burger_Point.Models
{
    internal class Pedido
    {
        public List<ItemPedido> Itens { get; } = new List<ItemPedido>();

        public decimal Total => Itens.Sum(item => item.Subtotal);

        public void AdicionarItem(Produto produto, int quantidade)
        {
            if (produto == null)
                throw new ArgumentNullException(nameof(produto));

            if (quantidade <= 0)
                throw new ArgumentException("A quantidade deve ser maior que zero.");

            if (!produto.Disponivel)
                throw new InvalidOperationException("Produto indisponível.");

            ItemPedido existente = Itens.FirstOrDefault(
                i => i.Produto.Id == produto.Id);

            if (existente != null)
            {
                existente.Quantidade += quantidade;
            }
            else
            {
                Itens.Add(new ItemPedido(produto, quantidade, produto.Preco));
            }
        }

        public void RemoverItem(int indice)
        {
            if (indice >= 0 && indice < Itens.Count)
            {
                Itens.RemoveAt(indice);
            }
        }

        public void Limpar()
        {
            Itens.Clear();
        }
    }
}
