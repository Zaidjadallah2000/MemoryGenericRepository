using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MemoryGenericRepository
{
    public class Repository<T> : IRepository<T>
    {
         List<T> _list = new List<T>();
      

        public void Add(T entity)
        {
            List<T> newLis = new List<T>(_list);

            newLis.Add(entity);
            _list = newLis;
        }

        public bool Find(Func<T,bool> predicte)
        {
            return _list.Any(predicte);
        }



        public List<T> GetAll()
        {
           return new List<T>(_list);
        }

     
    }
}
