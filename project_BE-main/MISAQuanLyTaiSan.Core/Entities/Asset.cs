using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISAQuanLyTaiSan.Core.Entities
{
    [Table("asset")]
    public class Asset
    {
        /// <summary>
        /// ID tài sản (Khóa chính)
        /// </summary>
        [Key]
        public Guid AssetId { get; set; }

        /// <summary>
        /// Mã tài sản (Unique Index)
        /// </summary>
        [Required(ErrorMessage = "Mã tài sản không được phép để trống.")]
        [StringLength(20)]
        public string AssetCode { get; set; }

        /// <summary>
        /// Tên tài sản
        /// </summary>
        [Required(ErrorMessage = "Tên tài sản không được phép để trống.")]
        [StringLength(255)]
        public string AssetName { get; set; }

        /// <summary>
        /// Ngày mua
        /// </summary>
        [Required]
        [Column(TypeName = "date")]
        public DateTime AssetPurchaseDate { get; set; }

        /// <summary>
        /// Ngày bắt đầu sử dụng (Cột mới)
        /// </summary>
        // Ta dùng DateTime? (Nullable DateTime) vì cột trong DB (asset_start_date) đã cho phép NULL để xử lý dữ liệu cũ.
        [Column(TypeName = "date")]
        public DateTime? AssetStartDate { get; set; }

        /// <summary>
        /// Năm sử dụng (Năm theo dõi)
        /// </summary>
        [Required]
        public int AssetUsageYear { get; set; }

        /// <summary>
        /// Năm bắt đầu theo dõi
        /// </summary>
        [Required]
        public int AssetTrackingStartYear { get; set; }

        /// <summary>
        /// Số lượng
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18, 4)")]
        public decimal AssetQuantity { get; set; }

        /// <summary>
        /// Nguyên giá
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(22, 4)")]
        public decimal AssetOriginalCost { get; set; }

        /// <summary>
        /// Giá trị hao mòn năm
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(22, 4)")]
        public decimal AssetAnnualDepreciation { get; set; }

        /// <summary>
        /// ID Bộ phận sử dụng (Khóa ngoại)
        /// </summary>
        [Required]
        public Guid DepartmentId { get; set; }

        /// <summary>
        /// ID Loại tài sản (Khóa ngoại)
        /// </summary>
        [Required]
        public Guid AssetTypeId { get; set; }

        // Mối quan hệ Navigation Properties (Được sử dụng bởi ORM như EF Core)
        [NotMapped]
        public Department Department { get; set; }
        [NotMapped]
        public AssetType AssetType { get; set; }
    }
}
