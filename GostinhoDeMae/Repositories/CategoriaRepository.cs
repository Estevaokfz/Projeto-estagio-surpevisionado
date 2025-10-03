using GostinhoDeMae.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace GostinhoDeMae.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly string _connectionString;

        public CategoriaRepository(string connectionString)
        {
            _connectionString = connectionString;
            CriarTabelaSeNecessario();
        }

        private void CriarTabelaSeNecessario()
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var sql = @"
                CREATE TABLE IF NOT EXISTS Categorias (
                    IdCategoria INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nome TEXT NOT NULL,
                    Descricao TEXT
                );";
                using (var cmd = new SQLiteCommand(sql, conn))
                    cmd.ExecuteNonQuery();
            }
        }

        public void Adicionar(Categoria categoria)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var sql = "INSERT INTO Categorias (Nome, Descricao) VALUES (@Nome, @Descricao)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", categoria.Nome);
                    cmd.Parameters.AddWithValue("@Descricao", (object)categoria.Descricao ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Atualizar(Categoria categoria)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var sql = "UPDATE Categorias SET Nome=@Nome, Descricao=@Descricao WHERE IdCategoria=@Id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", categoria.Nome);
                    cmd.Parameters.AddWithValue("@Descricao", (object)categoria.Descricao ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Id", categoria.IdCategoria);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Remover(int idCategoria)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var sql = "DELETE FROM Categorias WHERE IdCategoria=@Id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", idCategoria);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public Categoria ObterPorId(int idCategoria)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var sql = "SELECT IdCategoria, Nome, Descricao FROM Categorias WHERE IdCategoria=@Id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", idCategoria);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Categoria
                            {
                                IdCategoria = reader.GetInt32(0),
                                Nome = reader.GetString(1),
                                Descricao = reader.IsDBNull(2) ? null : reader.GetString(2)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<Categoria> ObterTodos()
        {
            var list = new List<Categoria>();
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var sql = "SELECT IdCategoria, Nome, Descricao FROM Categorias";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Categoria
                        {
                            IdCategoria = reader.GetInt32(0),
                            Nome = reader.GetString(1),
                            Descricao = reader.IsDBNull(2) ? null : reader.GetString(2)
                        });
                    }
                }
            }
            return list;
        }
    }
}
