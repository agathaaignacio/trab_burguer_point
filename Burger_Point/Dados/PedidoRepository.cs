
using System;
using MySqlConnector;
using Burger_Point.Models;

namespace Burger_Point.Dados
{
    internal class PedidoRepository
    {
        public static int SalvarPedido(Pedido pedido)
        {
            int idPedido;

            using (var conexao = Conexao.ObterConexao())
            {
                conexao.Open();

                using (var transacao = conexao.BeginTransaction())
                {
                    try
                    {
                        string sqlPedido =
                            "INSERT INTO Pedidos (ValorTotal, Status) " +
                            "VALUES (@total, 'Finalizado')";

                        using (var comando = new MySqlCommand(sqlPedido, conexao, transacao))
                        {
                            comando.Parameters.AddWithValue("@total", pedido.Total);
                            comando.ExecuteNonQuery();

                            idPedido = Convert.ToInt32(comando.LastInsertedId);
                        }

                        foreach (ItemPedido item in pedido.Itens)
                        {
                            string sqlItem =
                                "INSERT INTO ItensPedido " +
                                "(PedidoId, ProdutoId, Quantidade, PrecoUnitario, Subtotal) " +
                                "VALUES (@pedidoId, @produtoId, @quantidade, @preco, @subtotal)";

                            using (var comandoItem = new MySqlCommand(sqlItem, conexao, transacao))
                            {
                                comandoItem.Parameters.AddWithValue("@pedidoId", idPedido);
                                comandoItem.Parameters.AddWithValue("@produtoId", item.Produto.Id);
                                comandoItem.Parameters.AddWithValue("@quantidade", item.Quantidade);
                                comandoItem.Parameters.AddWithValue("@preco", item.PrecoUnitario);
                                comandoItem.Parameters.AddWithValue("@subtotal", item.Subtotal);

                                comandoItem.ExecuteNonQuery();
                            }
                        }

                        transacao.Commit();
                    }
                    catch
                    {
                        transacao.Rollback();
                        throw;
                    }
                }
            }

            return idPedido;
        }
    }
}
