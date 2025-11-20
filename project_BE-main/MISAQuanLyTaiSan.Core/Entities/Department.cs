using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Core.Entities
{
    [Table("department")]
    public class Department
    {
        /// <summary>
        /// ID bộ phận sử dụng (Khóa chính)
        /// </summary>
        [Key]
        public Guid DepartmentId { get; set; }

        /// <summary>
        /// Mã bộ phận sử dụng (Unique Index)
        /// </summary>
        [StringLength(20)]
        public string DepartmentCode { get; set; }

        /// <summary>
        /// Tên bộ phận sử dụng
        /// </summary>
        [Required(ErrorMessage = "Tên bộ phận không được phép để trống.")]
        [StringLength(255)]
        public string DepartmentName { get; set; }
    }
}
