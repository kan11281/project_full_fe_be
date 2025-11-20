using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISAQuanLyTaiSan.Core.Dtos;
using MISAQuanLyTaiSan.Core.Entities;
using MISAQuanLyTaiSan.Core.Interface.Services;


namespace MISAQuanLyTaiSanBE.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetController : BaseController<Asset, AssetDto, IAssetService>
    {
        
        public AssetController(IAssetService service) : base(service)
        {
        }

       
        [HttpGet("paging")]
        public IActionResult GetAssetsPaging(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string searchText = null,
            [FromQuery] Guid? departmentId = null,
            [FromQuery] Guid? assetTypeId = null)
        {
            try
            {
                var result = _service.GetAssetPaging(pageIndex, pageSize, searchText, departmentId, assetTypeId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { devMsg = ex.Message, userMsg = "Lỗi khi lấy dữ liệu phân trang tài sản." });
            }
        }

       
        [HttpDelete("multiple")]
        public IActionResult DeleteMultipleAssets([FromBody] List<Guid> assetIds)
        {
            if (assetIds == null || assetIds.Count == 0)
            {
                return BadRequest("Vui lòng cung cấp danh sách ID tài sản cần xóa.");
            }
            try
            {
                var rowsAffected = _service.DeleteMultiple(assetIds);
                return Ok(new { RowsAffected = rowsAffected, Message = $"Đã xóa thành công {rowsAffected} tài sản." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { devMsg = ex.Message, userMsg = "Lỗi khi xóa hàng loạt tài sản." });
            }
        }

       
        [HttpGet("new-code")]
        public IActionResult GetNewAssetCode([FromQuery] string currentCode)
        {
            try
            {
                var newCode = _service.GetNewAssetCode(currentCode);
                return Ok(new { NewAssetCode = newCode });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { devMsg = ex.Message, userMsg = "Lỗi khi lấy mã tài sản mới." });
            }
        }
    }
}
