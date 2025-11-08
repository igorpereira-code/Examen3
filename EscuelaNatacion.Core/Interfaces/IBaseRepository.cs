using EscuelaNatacion.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.Interfaces
{
    public interface IBaseRepository<T> where T : BaseEntity
    {
        Task<IEnumerable<T>> GetAll();

        Task<T> GetById(int id);
        Task Add(T entity);
        Task Update(T entity);

        Task Delete(int id);

        Task SaveAsync();

        public void Remove(T entity);
        
        public void RemoveRange(IEnumerable<T> entities);
    }

}
