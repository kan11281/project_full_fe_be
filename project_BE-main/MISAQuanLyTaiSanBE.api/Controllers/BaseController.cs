using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MISAQuanLyTaiSan.Core.Interface.Services;

namespace MISAQuanLyTaiSanBE.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public abstract class BaseController<TEntity, TDto, TService> : ControllerBase
        where TEntity : class
        where TDto : class
        where TService : IBaseService<TEntity, TDto>
    {
        protected readonly TService _service;

        public BaseController(TService service)
        {
            _service = service;
        }

       
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var data = _service.GetAll();
                return Ok(data);
            }
            catch (Exception ex)
            {
                // Xử lý lỗi
                return StatusCode(500, new { devMsg = ex.Message, userMsg = "Có lỗi xảy ra get all." });
            }
        }


        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            try
            {
                var data = _service.GetById(id);
                if (data == null)
                {
                    return NotFound();
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { devMsg = ex.Message, userMsg = "Có lỗi xảy ra, vui lòng liên hệ MISA." });
            }
        }

      
        [HttpPost]
        public IActionResult Insert([FromBody] TDto entityDto)
        {
            try
            {
                var newId = _service.Insert(entityDto);
                return StatusCode(201, newId); // 201 Created
            }
            catch (Exception ex)
            {
                // Xử lý lỗi validation hoặc nghiệp vụ
                return StatusCode(400, new { devMsg = ex.Message, userMsg = "Dữ liệu không hợp lệ." });
            }
        }

        
        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] TDto entityDto)
        {
            try
            {
                var rowsAffected = _service.Update(id, entityDto);
                if (rowsAffected == 0)
                {
                    return NotFound($"Không tìm thấy bản ghi với ID: {id} để cập nhật.");
                }
                return Ok(rowsAffected);
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { devMsg = ex.Message, userMsg = "Dữ liệu không hợp lệ." });
            }
        }

 
        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            try
            {
                var rowsAffected = _service.Delete(id);
                if (rowsAffected == 0)
                {
                    return NotFound($"Không tìm thấy bản ghi với ID: {id} để xóa.");
                }
                return Ok(rowsAffected);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { devMsg = ex.Message, userMsg = "Có lỗi xảy ra." });
            }
        }
    }
}
