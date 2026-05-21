using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciadorShowsBD.Data
{
    public interface IRepository<T>
    {
        void Inserir(T entidade);
        void Editar(T entidade);
        void Deletar(int id);
        IEnumerable<T> ListarTodos();
    }
}
