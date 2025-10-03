using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GostinhoDeMae.Models
{
    public class Produto
    {
        public int IdProduto { get; set; }
        public string Nome { get; set; } = "";
        public string Descricao { get; set; }
        public decimal Preco { get; set; }
        public int IdCategoria { get; set; }
        public string Imagem { get; set; }

        
    }
}
