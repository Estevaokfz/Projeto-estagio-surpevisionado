using System;
using System.Data.SQLite;

namespace GostinhoDeMae.Data
{
    public static class DatabaseHelper
    {
        private static string dbFile = "GostinhoDeMae.db";
        private static string connectionString = $"Data Source={dbFile};Version=3;";

        public static void InitializeDatabase()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string createCategorias = @"
                    CREATE TABLE IF NOT EXISTS Categorias (
                        IdCategoria INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nome TEXT NOT NULL,
                        Descricao TEXT
                    );";

                    string createProdutos = @"
                    CREATE TABLE IF NOT EXISTS Produtos (
                        IdProduto INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nome TEXT NOT NULL,
                        Descricao TEXT,
                        Preco REAL NOT NULL,
                        IdCategoria INTEGER,
                        Imagem TEXT,
                        FOREIGN KEY (IdCategoria) REFERENCES Categorias(IdCategoria)
                    );";

                    using (var cmd = new SQLiteCommand(createCategorias, connection))
                        cmd.ExecuteNonQuery();

                    using (var cmd = new SQLiteCommand(createProdutos, connection))
                        cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Erro ao inicializar o banco de dados: " + ex.Message);
            }
        }

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }
    }
}
