using System;
using System.Collections.Generic;
using System.Text;

namespace Burger_Point.Models
{
    internal class Produto
    {
        private int id;
        private string nome;
        private string descricao;
        private decimal preco;
        private string categoria;
        private bool disponivel;

        public Produto(int id, string nome, string descricao, decimal preco, string categoria, bool disponivel)
        {
            this.Id = id;
            this.Nome = nome;
            this.Descricao = descricao;
            this.Preco = preco;
            this.Categoria = categoria;
            this.Disponivel = disponivel;
        }

        public int Id { get => id; set => id = value; }
        public string Nome { get => nome; set => nome = value; }
        public string Descricao { get => descricao; set => descricao = value; }
        public decimal Preco { get => preco; set => preco = value; }
        public string Categoria { get => categoria; set => categoria = value; }
        public bool Disponivel { get => disponivel; set => disponivel = value; }
    }
}
