using GostinhoDeMae.Models;
using System.Collections.Generic;

namespace GostinhoDeMae.Repositories
{
    public interface IProdutoVendidoRepository
    {
        void Adicionar(ProdutoVendido venda);
        void Atualizar(ProdutoVendido venda);
        void Remover(int idVenda);
        ProdutoVendido ObterPorId(int idVenda);
        List<ProdutoVendido> ObterTodos();
    }
}
