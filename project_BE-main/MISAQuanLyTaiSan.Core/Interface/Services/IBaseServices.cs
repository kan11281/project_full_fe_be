using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Core.Interface.Services
{
    public interface IBaseService<TEntity, TDto>
    {
   
        List<TDto> GetAll();

      
        TDto GetById(Guid entityId);

      
        Guid Insert(TDto entityDto);

       
        int Update(Guid entityId, TDto entityDto);

        
        int Delete(Guid entityId);
    }
}
