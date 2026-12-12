
using System;
using System.Collections.Generic;
using MySqlConnector;
using Burger_Point.Models;

namespace Burger_Point.Dados
{
    internal class ProdutoRepository
    {
        public static List<Produto> ListarProdutos()
        {
            List<Produto> lista = new List<Produto>();

            using (var conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                string sql = "SELECT * FROM Produtos WHERE Disponivel = TRUE";

                using (var comando = new MySqlCommand(sql, conexao))
                using (var leitor = comando.ExecuteReader())
                {
                    while (leitor.Read())
                    {
                        Produto produto = new Produto(
                            Convert.ToInt32(leitor["Id"]),
                            leitor["Nome"].ToString(),
                            leitor["Descricao"].ToString(),
                            Convert.ToDecimal(leitor["Preco"]),
                            leitor["Categoria"].ToString(),
                            Convert.ToBoolean(leitor["Disponivel"])
                        );

                        lista.Add(produto);
                    }
                }
            }

            return lista;
        }
    }
}
