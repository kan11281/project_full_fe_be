using Dapper;
using MISAQuanLyTaiSan.Core.Interface.Repository;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Infrastructure.Respository
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        // Chuỗi kết nối DB (Nên lấy từ Configuration/Appsettings)
        protected readonly string _connectionString = "Host=localhost;Port=3306;Database=asset_management;User Id=root;Password=112811;;";
        protected readonly string _tableName;
        protected readonly PropertyInfo _keyProperty;

        public BaseRepository()
        {
            // Lấy tên Entity làm tên bảng và chuyển thành chữ thường
            _tableName = typeof(T).Name.ToLower();

            // Tìm thuộc tính khóa chính (dựa trên convention TênEntityId hoặc có [Key] attribute)
            _keyProperty = typeof(T).GetProperties()
                .FirstOrDefault(p => p.GetCustomAttribute<KeyAttribute>() != null || p.Name == $"{typeof(T).Name}Id");
        }

        public List<T> GetAll()
        {
            using var connection = new MySqlConnection(_connectionString);
            var sql = $"SELECT * FROM {_tableName}";
            return connection.Query<T>(sql).ToList();
        }

        public T GetById(Guid entityId)
        {
            if (_keyProperty == null) throw new InvalidOperationException($"Không tìm thấy khóa chính cho {_tableName}.");

            using var connection = new MySqlConnection(_connectionString);
            var sql = $"SELECT * FROM {_tableName} WHERE {_keyProperty.Name} = @Id";
            return connection.QueryFirstOrDefault<T>(sql, new { Id = entityId });
        }

        public Guid Insert(T entity)
        {
            if (_keyProperty == null) throw new InvalidOperationException($"Không tìm thấy khóa chính cho {_tableName}.");

            using var connection = new MySqlConnection(_connectionString);

            var properties = typeof(T).GetProperties().Where(p => p.Name != _keyProperty.Name); // Bỏ qua khóa chính để DB tự sinh (nếu có)

            // Xây dựng câu lệnh INSERT
            var columns = string.Join(",", properties.Select(p => p.Name));
            var paramNames = string.Join(",", properties.Select(p => $"@{p.Name}"));

            // Bổ sung khóa chính vào câu lệnh
            columns = $"{_keyProperty.Name},{columns}";
            paramNames = $"@{_keyProperty.Name},{paramNames}";

            var sql = $"INSERT INTO {_tableName} ({columns}) VALUES ({paramNames})";

            var result = connection.Execute(sql, entity);
            if (result > 0)
            {
                return (Guid)_keyProperty.GetValue(entity);
            }
            return Guid.Empty;
        }

        public int Update(T entity)
        {
            if (_keyProperty == null) throw new InvalidOperationException($"Không tìm thấy khóa chính cho {_tableName}.");

            using var connection = new MySqlConnection(_connectionString);

            // Lấy các thuộc tính cần SET (Bỏ qua khóa chính)
            var setClause = string.Join(",", typeof(T).GetProperties()
                .Where(p => p.Name != _keyProperty.Name)
                .Select(p => $"{p.Name} = @{p.Name}"));

            var sql = $"UPDATE {_tableName} SET {setClause} WHERE {_keyProperty.Name} = @{_keyProperty.Name}";

            return connection.Execute(sql, entity);
        }

        public int Delete(Guid entityId)
        {
            if (_keyProperty == null) throw new InvalidOperationException($"Không tìm thấy khóa chính cho {_tableName}.");

            using var connection = new MySqlConnection(_connectionString);
            var sql = $"DELETE FROM {_tableName} WHERE {_keyProperty.Name} = @Id";
            return connection.Execute(sql, new { Id = entityId });
        }
    }
}
