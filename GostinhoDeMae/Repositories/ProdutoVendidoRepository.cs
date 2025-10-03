using GostinhoDeMae.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace GostinhoDeMae.Repositories
{
    public class ProdutoVendidoRepository : IProdutoVendidoRepository
    {
        private readonly string _connectionString;

        public ProdutoVendidoRepository(string connectionString)
        {
            _connectionString = connectionString;
            CriarTabelaSeNecessario();
        }

        public ProdutoVendidoRepository() : this("Data Source=GostinhoDeMae.db;Version=3;") { }

        private void CriarTabelaSeNecessario()
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var sql = @"
            CREATE TABLE IF NOT EXISTS ProdutosVendidos (
                IdVenda INTEGER PRIMARY KEY AUTOINCREMENT,
                IdProduto INTEGER NOT NULL,
                Quantidade INTEGER NOT NULL,
                DataVenda TEXT NOT NULL,
                FOREIGN KEY (IdProduto) REFERENCES Produtos(IdProduto)
            );";
                using (var cmd = new SQLiteCommand(sql, conn))
                    cmd.ExecuteNonQuery();
            }
        }

        public void Adicionar(ProdutoVendido venda)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand(
                    "INSERT INTO ProdutosVendidos (IdProduto, Quantidade, DataVenda) VALUES (@IdProduto, @Quantidade, @DataVenda)",
                    conn);

                cmd.Parameters.AddWithValue("@IdProduto", venda.IdProduto);
                cmd.Parameters.AddWithValue("@Quantidade", venda.Quantidade);
                cmd.Parameters.AddWithValue("@DataVenda", venda.DataVenda);

                cmd.ExecuteNonQuery();
            }
        }

        public void Atualizar(ProdutoVendido venda)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand(
                    "UPDATE ProdutosVendidos SET IdProduto = @IdProduto, Quantidade = @Quantidade, DataVenda = @DataVenda WHERE IdVenda = @IdVenda",
                    conn);

                cmd.Parameters.AddWithValue("@IdProduto", venda.IdProduto);
                cmd.Parameters.AddWithValue("@Quantidade", venda.Quantidade);
                cmd.Parameters.AddWithValue("@DataVenda", venda.DataVenda);
                cmd.Parameters.AddWithValue("@IdVenda", venda.IdVenda);

                cmd.ExecuteNonQuery();
            }
        }

        public void Remover(int idVenda)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand("DELETE FROM ProdutosVendidos WHERE IdVenda = @IdVenda", conn);
                cmd.Parameters.AddWithValue("@IdVenda", idVenda);
                cmd.ExecuteNonQuery();
            }
        }

        public ProdutoVendido ObterPorId(int idVenda)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand(
                    @"SELECT pv.IdVenda, pv.IdProduto, pv.Quantidade, pv.DataVenda, p.Nome, p.Preco 
                      FROM ProdutosVendidos pv 
                      INNER JOIN Produtos p ON pv.IdProduto = p.IdProduto 
                      WHERE pv.IdVenda = @IdVenda",
                    conn);

                cmd.Parameters.AddWithValue("@IdVenda", idVenda);
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new ProdutoVendido
                    {
                        IdVenda = reader.GetInt32(0),
                        IdProduto = reader.GetInt32(1),
                        Quantidade = reader.GetInt32(2),
                        DataVenda = reader.GetDateTime(3),
                        NomeProduto = reader.GetString(4),
                        PrecoUnitario = Convert.ToDecimal(reader.GetDouble(5))
                    };
                }
            }
            return null;
        }

        public List<ProdutoVendido> ObterTodos()
        {
            var vendas = new List<ProdutoVendido>();

            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SQLiteCommand(
                    @"SELECT pv.IdVenda, pv.IdProduto, pv.Quantidade, pv.DataVenda, p.Nome, p.Preco 
                      FROM ProdutosVendidos pv 
                      INNER JOIN Produtos p ON pv.IdProduto = p.IdProduto",
                    conn);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    vendas.Add(new ProdutoVendido
                    {
                        IdVenda = reader.GetInt32(0),
                        IdProduto = reader.GetInt32(1),
                        Quantidade = reader.GetInt32(2),
                        DataVenda = reader.GetDateTime(3),
                        NomeProduto = reader.GetString(4),
                        PrecoUnitario = Convert.ToDecimal(reader.GetDouble(5))
                    });
                }
            }
            return vendas;
        }
    }
}
