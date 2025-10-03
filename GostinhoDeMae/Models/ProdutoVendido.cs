using System;

namespace GostinhoDeMae.Models
{
    public class ProdutoVendido
    {
        public int IdVenda { get; set; }          // Identificador único da venda
        public int IdProduto { get; set; }        // Relacionado ao produto
        public int Quantidade { get; set; }       // Quantidade vendida
        public DateTime DataVenda { get; set; }   // Quando a venda aconteceu
        public decimal PrecoUnitario { get; set; }
        public decimal Total => Quantidade * PrecoUnitario;

        // 🔹 Propriedade auxiliar (não obrigatória, mas útil para exibir no DataGrid)
        public string NomeProduto { get; set; }
    }
}
