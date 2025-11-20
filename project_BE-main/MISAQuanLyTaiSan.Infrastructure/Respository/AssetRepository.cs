using Dapper;
using MISAQuanLyTaiSan.Core.Dtos;
using MISAQuanLyTaiSan.Core.Entities;
using MISAQuanLyTaiSan.Core.Interface.Repository;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Infrastructure.Respository
{
    public class AssetRepository : BaseRepository<Asset>, IAssetRepository
    {
        // Constructor gọi BaseRepository để thiết lập tên bảng và khóa chính
        public AssetRepository() : base()
        {
        }

        public object GetAssetPaging(int pageIndex, int pageSize, string searchText, Guid? departmentId, Guid? assetTypeId)
        {
            using var connection = new MySqlConnection(_connectionString);

            // Khởi tạo mệnh đề WHERE và DynamicParameters
            var whereClause = "WHERE 1=1 ";
            var parameters = new DynamicParameters();

            // 1. Xử lý Tìm kiếm (theo Mã hoặc Tên tài sản)
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                // Sử dụng LIKE và @SearchText để chống SQL Injection
                whereClause += "AND (a.AssetCode LIKE @SearchText OR a.AssetName LIKE @SearchText) ";
                parameters.Add("@SearchText", $"%{searchText}%");
            }

            // 2. Xử lý Lọc theo Bộ phận (Department)
            if (departmentId.HasValue && departmentId != Guid.Empty)
            {
                whereClause += "AND a.DepartmentId = @DepartmentId ";
                parameters.Add("@DepartmentId", departmentId.Value);
            }

            // 3. Xử lý Lọc theo Loại tài sản (AssetType)
            if (assetTypeId.HasValue && assetTypeId != Guid.Empty)
            {
                whereClause += "AND a.AssetTypeId = @AssetTypeId ";
                parameters.Add("@AssetTypeId", assetTypeId.Value);
            }

            // 4. Xây dựng Câu lệnh SQL chính (SELECT + JOIN + PAGING)
            var sqlSelect = $@"
                SELECT 
                    a.*, 
                    d.DepartmentName, 
                    at.AssetTypeName 
                FROM asset a
                LEFT JOIN department d ON a.DepartmentId = d.DepartmentId
                LEFT JOIN asset_type at ON a.AssetTypeId = at.AssetTypeId
                {whereClause}
                ORDER BY a.AssetCode
                LIMIT @PageSize OFFSET @Offset;
            ";

            // 5. Xây dựng Câu lệnh SQL đếm tổng số bản ghi
            // Cần cùng mệnh đề WHERE với câu SELECT để đếm đúng số bản ghi đã được lọc/tìm kiếm
            var sqlCount = $"SELECT COUNT(*) FROM asset a {whereClause};";

            // 6. Xử lý Phân trang (OFFSET/LIMIT)
            parameters.Add("@PageSize", pageSize);
            parameters.Add("@Offset", (pageIndex - 1) * pageSize); // Trang 1 -> OFFSET 0

            // 7. Thực thi truy vấn
            // Truy vấn lấy dữ liệu (Assets)
            var assets = connection.Query<AssetDto>(sqlSelect, parameters).ToList();

            // Truy vấn lấy tổng số bản ghi
            var totalCount = connection.ExecuteScalar<int>(sqlCount, parameters);

            // 8. Trả về đối tượng ẩn danh chứa dữ liệu và tổng số
            return new { TotalCount = totalCount, Data = assets };
        }

        // ... (Các hàm khác trong IAssetRepository như GetNewAssetCode, DeleteMultiple cần được triển khai tại đây)

        // --- Phần triển khai cho các hàm còn lại của IAssetRepository ---

        public string GetNewAssetCode(string currentAssetCode)
        {
            // Logic tự động tăng mã (ví dụ: TS0001 -> TS0002)
            if (string.IsNullOrEmpty(currentAssetCode)) return "TS0001";

            var match = Regex.Match(currentAssetCode, @"(\D+)(\d+)");
            if (match.Success)
            {
                string prefix = match.Groups[1].Value;
                int number = int.Parse(match.Groups[2].Value);
                int newNumber = number + 1;
                int padding = match.Groups[2].Length;
                return $"{prefix}{newNumber.ToString($"D{padding}")}";
            }
            return currentAssetCode + "_Copy";
        }

        public int DeleteMultiple(List<Guid> assetIds)
        {
            if (assetIds == null || assetIds.Count == 0) return 0;

            using var connection = new MySqlConnection(_connectionString);

            // Sử dụng cú pháp IN để xóa nhiều
            var sql = $"DELETE FROM {_tableName} WHERE {_keyProperty.Name} IN @Ids";

            // Dapper sẽ tự động xử lý list Guid
            return connection.Execute(sql, new { Ids = assetIds });
        }
    
}

}
