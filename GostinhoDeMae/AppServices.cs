using GostinhoDeMae.Repositories;

namespace GostinhoDeMae
{
    internal static class AppServices
    {
        private static readonly string connectionString = "Data Source=GostinhoDeMae.db;Version=3;";

        public static IProdutoRepository ProdutoRepo { get; } = new ProdutoRepository(connectionString);
        public static ICategoriaRepository CategoriaRepo { get; } = new CategoriaRepository(connectionString);
        public static IProdutoVendidoRepository ProdutoVendidoRepo { get; } = new ProdutoVendidoRepository(connectionString); 
    }
}
