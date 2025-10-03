using System;
using System.Collections.Generic;
using System.Data.SQLite;
using GostinhoDeMae.Models;

namespace GostinhoDeMae.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {

        private readonly string _connectionString;

        public ProdutoRepository(string connectionString)
        {
            _connectionString = connectionString;
            CriarTabelaSeNecessario();
        }

        public ProdutoRepository() : this("Data Source=GostinhoDeMae.db;Version=3;") { }

       private void CriarTabelaSeNecessario()
{
    using (var conn = new SQLiteConnection(_connectionString))
    {
        conn.Open();

        var create = @"
        CREATE TABLE IF NOT EXISTS Produtos (
            IdProduto INTEGER PRIMARY KEY AUTOINCREMENT,
            Nome TEXT NOT NULL,
            Descricao TEXT,
            Preco REAL NOT NULL,
            IdCategoria INTEGER NOT NULL,
            Imagem TEXT,
            FOREIGN KEY (IdCategoria) REFERENCES Categorias(IdCategoria)
        );";

        using (var cmd = new SQLiteCommand(create, conn))
            cmd.ExecuteNonQuery();
    }
}



        public void Adicionar(Produto produto)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(
                    "INSERT INTO Produtos (Nome, Descricao, Preco, IdCategoria, Imagem) VALUES (@Nome, @Desc, @Preco, @IdCat, @Img)"
, conn))
                {

                    cmd.Parameters.AddWithValue("@Nome", produto.Nome);
                    cmd.Parameters.AddWithValue("@Desc", (object)produto.Descricao ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Preco", produto.Preco);
                    cmd.Parameters.AddWithValue("@IdCat", produto.IdCategoria);
                    cmd.Parameters.AddWithValue("@Img", (object)produto.Imagem ?? DBNull.Value);


                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Produto> ObterTodos()
        {
            var list = new List<Produto>();
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT IdProduto, Nome, Descricao, Preco, IdCategoria, Imagem FROM Produtos", conn))

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Produto
                        {
                            IdProduto = reader.GetInt32(0),
                            Nome = reader.GetString(1),
                            Descricao = reader.IsDBNull(2) ? null : reader.GetString(2),
                            Preco = reader.IsDBNull(3) ? 0m : Convert.ToDecimal(reader.GetDouble(3)),
                            IdCategoria = reader.IsDBNull(4) ? 0 : reader.GetInt32(4),
                            Imagem = reader.IsDBNull(5) ? null : reader.GetString(5)


                        });
                    }
                }
            }
            return list;
        }

        public Produto ObterPorId(int id)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();

                string sql = "SELECT IdProduto, Nome, Descricao, Preco, IdCategoria, Imagem " +
                             "FROM Produtos WHERE IdProduto=@Id";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Produto
                            {
                                IdProduto = reader.GetInt32(0),
                                Nome = reader.GetString(1),
                                Descricao = reader.IsDBNull(2) ? null : reader.GetString(2),
                                Preco = reader.IsDBNull(3) ? 0m : Convert.ToDecimal(reader.GetDouble(3)),
                                IdCategoria = reader.IsDBNull(4) ? 0 : reader.GetInt32(4),
                                Imagem = reader.IsDBNull(5) ? null : reader.GetString(5)
                            };
                        }
                    }
                }
            }

            return null;
        }



        public void Atualizar(Produto produto)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(
                    "UPDATE Produtos SET Nome=@Nome, Descricao=@Desc, Preco=@Preco, IdCategoria=@IdCat, Imagem=@Img WHERE IdProduto=@Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", produto.Nome);
                    cmd.Parameters.AddWithValue("@Desc", (object)produto.Descricao ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Preco", produto.Preco);
                    cmd.Parameters.AddWithValue("@IdCat", produto.IdCategoria);
                    cmd.Parameters.AddWithValue("@Img", (object)produto.Imagem ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Id", produto.IdProduto);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Remover(int id)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("DELETE FROM Produtos WHERE IdProduto=@Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
