using EY.Items.Application.DTOs;
using EY.Items.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EY.Items.Api.Controllers
{
    [ApiController]
    [Route("items")]
    public class ItemsController : ControllerBase
    {
        private readonly IItemService _service;
        private readonly IWebHostEnvironment _env;

        public ItemsController(IItemService service, IWebHostEnvironment env)
        {
            _service = service;
            _env = env;
        }

        // GET /items
        [HttpGet]
        public async Task<ActionResult<List<ItemDto>>> GetAll()
            => Ok(await _service.GetAllAsync());

        // GET /items/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ItemDto>> GetById(Guid id)
        {
            var item = await _service.GetByIdAsync(id);
            return item is null ? NotFound() : Ok(item);
        }

        // POST /items
        [HttpPost]
        [RequestSizeLimit(10_000_000)] // 10 MB
        public async Task<ActionResult<ItemDto>> Create([FromForm] ItemCreateDto dto, IFormFile? file)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var publicUrl = file != null ? await SaveImage(file, null) : null;
            var created = await _service.CreateAsync(dto, publicUrl);


            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT /items/{id}
        [HttpPut("{id:guid}")]
        [RequestSizeLimit(10_000_000)]
        public async Task<IActionResult> Update(Guid id, [FromForm] ItemUpdateDto dto, IFormFile? file)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var existing = await _service.GetByIdAsync(id);
            if (existing is null)
                return NotFound();

            string? publicUrl = null;
            if (file is not null && file.Length > 0)
            {
                publicUrl = await SaveImage(file, existing.ImagenUrl);
            }

            var updated = await _service.UpdateAsync(id, dto, publicUrl);
            return Ok(updated);
        }


        // DELETE /items/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var ok = await _service.DeleteAsync(id);
            return ok ? NoContent() : NotFound();
        }

        // POST /images/classify
        [HttpPost("/images/classify")]
        [RequestSizeLimit(10_000_000)]
        public async Task<IActionResult> ClassifyImage(IFormFile file, [FromServices] IImageClassifierService classifier)
        {
            if (file is null || file.Length == 0)
                return BadRequest("No se envió ningún archivo.");

            var tempPath = Path.GetTempFileName();
            using (var stream = new FileStream(tempPath, FileMode.Create))
                await file.CopyToAsync(stream);

            var (categoria, confianza) = await classifier.ClassifyImageAsync(tempPath);

            System.IO.File.Delete(tempPath);

            return Ok(new { Categoria = categoria, Confianza = confianza });
        }


        private async Task<string> SaveImage(IFormFile file, string? oldUrl)
        {
            var permitted = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || !permitted.Contains(ext))
                throw new InvalidOperationException("Tipo de archivo no permitido.");

            var imagesPath = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(imagesPath);

            if (!string.IsNullOrWhiteSpace(oldUrl))
            {
                var oldPath = Path.Combine(_env.WebRootPath, oldUrl.TrimStart('/'));
                if (System.IO.File.Exists(oldPath))
                {
                    System.IO.File.Delete(oldPath);
                }
            }

            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(imagesPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await file.CopyToAsync(stream);

            return $"/images/{fileName}";
        }
    }
}
