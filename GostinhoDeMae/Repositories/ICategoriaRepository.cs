using GostinhoDeMae.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GostinhoDeMae.Repositories
{
   public interface ICategoriaRepository
    {
      
        List<Categoria> ObterTodos();

        Categoria ObterPorId(int id);

        void Adicionar(Categoria categoria);

        void Atualizar(Categoria categoria);

        void Remover(int id);
    }
}
