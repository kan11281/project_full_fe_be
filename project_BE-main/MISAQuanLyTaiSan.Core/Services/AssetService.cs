using MISAQuanLyTaiSan.Core.Dtos;
using MISAQuanLyTaiSan.Core.Entities;
using MISAQuanLyTaiSan.Core.Interface.Repository;
using MISAQuanLyTaiSan.Core.Interface.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Core.Services
{
    public class AssetService : BaseService<Asset, AssetDto, IAssetRepository>, IAssetService
    {
        // _repository ở đây là IAssetRepository
        public AssetService(IAssetRepository repository) : base(repository)
        {
            // Có thể thêm logic khởi tạo riêng cho AssetService
        }

        // Triển khai logic Validate riêng cho Asset
        protected override void ValidateBeforeInsert(AssetDto dto)
        {
            // Ví dụ: Kiểm tra tên tài sản không được rỗng
            if (string.IsNullOrWhiteSpace(dto.AssetName))
            {
                throw new Exception("Tên tài sản không được phép để trống.");
            }
            // Thêm các validation khác (trùng mã, ngày tháng,...)
        }

        protected override void ValidateBeforeUpdate(AssetDto dto)
        {
            // Ví dụ: Kiểm tra tên tài sản không được rỗng
            if (string.IsNullOrWhiteSpace(dto.AssetName))
            {
                throw new Exception("Tên tài sản không được phép để trống.");
            }
            // Thêm các validation khác
        }

        // Triển khai các phương thức đặc thù của IAssetService
        public object GetAssetPaging(int pageIndex, int pageSize, string searchText, Guid? departmentId, Guid? assetTypeId)
        {
            // Logic nghiệp vụ (nếu có)
            return _repository.GetAssetPaging(pageIndex, pageSize, searchText, departmentId, assetTypeId);
        }

        public string GetNewAssetCode(string currentAssetCode)
        {
            return _repository.GetNewAssetCode(currentAssetCode);
        }

        public int DeleteMultiple(List<Guid> assetIds)
        {
            // Thêm logic kiểm tra ràng buộc trước khi xóa hàng loạt
            return _repository.DeleteMultiple(assetIds);
        }
    }
}
