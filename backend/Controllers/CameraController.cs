using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace BaslerCameraApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CameraController : ControllerBase
    {
        [HttpGet("stream")]
        public IActionResult Stream()
        {
            // Placeholder for live stream
            return Ok("Live stream endpoint");
        }

        [HttpPost("upload")]
        public IActionResult Upload([FromForm] IFormFile image)
        {
            if (image == null || image.Length == 0)
                return BadRequest("No image uploaded.");

            var filePath = Path.Combine("Uploads", image.FileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                image.CopyTo(stream);
            }

            // Return dummy response for now
            return Ok(new { result = "pass", diameter = 25.3, ellipticity = 0.05 });
        }
    }
}