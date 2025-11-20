using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Core.Interface.Repository
{
    public interface IBaseRepository<T>
    {
        List<T> GetAll();

        T GetById(Guid entityId);

        Guid Insert(T entity);

        int Update(T entity);

        int Delete(Guid entityId);
    }
}
