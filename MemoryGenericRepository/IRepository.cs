using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MemoryGenericRepository
{
    public interface IRepository<T>
    {
        public void Add(T entity);
        public List<T> GetAll();
        public bool Find(Func<T, bool> predicte);
    }
}
