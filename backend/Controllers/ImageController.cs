using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ImageProcessorApi.Services;
using System;

namespace ImageProcessorApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ImageController : ControllerBase
{
    private readonly ILogger<ImageController> _logger;
    private readonly ImageProcessingService _imageProcessingService;

    public ImageController(ILogger<ImageController> logger, ImageProcessingService imageProcessingService)
    {
        _logger = logger;
        _imageProcessingService = imageProcessingService;
    }

    [HttpPost("upload")]
    public IActionResult UploadImage([FromForm] IFormFile image)
    {
        if (image == null || image.Length == 0)
        {
            return BadRequest("No image uploaded.");
        }

        try
        {
            using (var memoryStream = new System.IO.MemoryStream())
            {
                image.CopyTo(memoryStream);
                byte[] imageBytes = memoryStream.ToArray();

                // Process the image using the ImageProcessingService
                byte[] processedImageBytes = _imageProcessingService.ProcessImage(imageBytes);

                if (processedImageBytes == null)
                {
                    return StatusCode(500, "Image processing failed.");
                }

                // Return the processed image as a file
                return File(processedImageBytes, "image/jpeg"); // Adjust content type as needed
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing image upload.");
            return StatusCode(500, "Internal server error.");
        }
    }
}