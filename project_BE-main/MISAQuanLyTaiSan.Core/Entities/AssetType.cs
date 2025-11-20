using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Core.Entities
{
    [Table("asset_type")]
    public class AssetType
    {
        /// <summary>
        /// ID loại tài sản cố định (Khóa chính)
        /// </summary>
        [Key]
        public Guid AssetTypeId { get; set; }

        /// <summary>
        /// Mã loại tài sản cố định (Unique Index)
        /// </summary>
        [StringLength(20)]
        public string AssetTypeCode { get; set; }

        /// <summary>
        /// Tên loại tài sản cố định
        /// </summary>
        [Required(ErrorMessage = "Tên loại tài sản không được phép để trống.")]
        [StringLength(255)]
        public string AssetTypeName { get; set; }

        /// <summary>
        /// Tỉ lệ hao mòn (%)
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18, 4)")]
        public decimal DepreciationRate { get; set; }

        /// <summary>
        /// Số năm sử dụng
        /// </summary>
        public int? DepreciationYears { get; set; }
    }
}
