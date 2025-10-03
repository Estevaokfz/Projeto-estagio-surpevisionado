using GostinhoDeMae.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GostinhoDeMae.Repositories
{
    public interface IProdutoRepository
    {

        List<Produto> ObterTodos();
        Produto ObterPorId(int id);
        void Adicionar(Produto produto);
        void Atualizar(Produto produto);
        void Remover(int id);
    }
}
