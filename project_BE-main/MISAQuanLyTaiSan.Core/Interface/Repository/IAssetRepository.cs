using MISAQuanLyTaiSan.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Core.Interface.Repository
{
    public interface IAssetRepository : IBaseRepository<Asset>
    {
        object GetAssetPaging(int pageIndex, int pageSize, string searchText, Guid? departmentId, Guid? assetTypeId);

       

        string GetNewAssetCode(string currentAssetCode);

        int DeleteMultiple(List<Guid> assetIds);
    }
}
