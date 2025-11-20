using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Infrastructure.TypeHandlers
{
    public class GuidTypeHandler : SqlMapper.TypeHandler<Guid>
    {
        // 1. Chỉ định cách Dapper Đọc dữ liệu từ DB (khi chạy Query)
        public override Guid Parse(object value)
        {
            // Giá trị từ MySQL (VARCHAR(36)) được đọc là chuỗi
            if (value is string stringValue && Guid.TryParse(stringValue, out var result))
            {
                return result;
            }
            // Xử lý trường hợp NULL
            if (value == null || value == DBNull.Value)
            {
                return Guid.Empty;
            }

            // Nếu không phải chuỗi, thử chuyển đổi trực tiếp
            return (Guid)value;
        }

        // 2. Chỉ định cách Dapper Ghi dữ liệu vào DB (khi chạy Insert/Update)
        public override void SetValue(IDbDataParameter parameter, Guid value)
        {
            // Ghi giá trị Guid dưới dạng chuỗi 36 ký tự
            parameter.Value = value.ToString();
        }
    }
}
