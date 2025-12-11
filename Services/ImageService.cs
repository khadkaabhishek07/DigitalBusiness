using System.Net.Http.Headers;
using System.Text.Json;

namespace DigitalBusiness.Services;

public interface IImageService
{
    Task<ImageUploadResponse> UploadImageAsync(IFormFile file);
    Task<bool> DeleteImageAsync(string imageUrl);
}

public class ImgbbImageService : IImageService
{
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;
    private readonly ILogger<ImgbbImageService> _logger;
    private readonly string _apiKey;

    public ImgbbImageService(IConfiguration configuration, HttpClient httpClient, ILogger<ImgbbImageService> logger)
    {
        _configuration = configuration;
        _httpClient = httpClient;
        _logger = logger;
        _apiKey = _configuration["ImgbbSettings:ApiKey"] ?? "0243c3e33d80257e55665b4642334aad";
    }

    public async Task<ImageUploadResponse> UploadImageAsync(IFormFile file)
    {
        try
        {
            // Validate file
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty");

            // Validate file size (max 32MB for imgbb)
            if (file.Length > 32 * 1024 * 1024)
                throw new ArgumentException("File size exceeds 32MB limit");

            // Validate file type
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
            var fileExtension = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(fileExtension))
                throw new ArgumentException("File type not allowed");

            // Convert file to byte array
            using (var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                var fileBytes = memoryStream.ToArray();
                var base64String = Convert.ToBase64String(fileBytes);

                // Create form content
                var content = new MultipartFormDataContent();
                content.Add(new StringContent(base64String), "image");
                content.Add(new StringContent(_apiKey), "key");

                // Upload to ImgBB
                var response = await _httpClient.PostAsync("https://api.imgbb.com/1/upload", content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"ImgBB upload failed: {response.StatusCode} - {errorContent}");
                    throw new Exception($"Image upload failed: {response.StatusCode}");
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                using (var doc = JsonDocument.Parse(responseContent))
                {
                    var root = doc.RootElement;
                    
                    if (!root.GetProperty("success").GetBoolean())
                        throw new Exception("ImgBB upload unsuccessful");

                    var data = root.GetProperty("data");
                    var displayUrl = data.GetProperty("display_url").GetString() ?? "";
                    var url = data.GetProperty("url").GetString() ?? "";
                    var deleteUrl = data.GetProperty("delete_url").GetString() ?? "";

                    _logger.LogInformation($"Image uploaded successfully: {displayUrl}");

                    return new ImageUploadResponse
                    {
                        Success = true,
                        ImageUrl = displayUrl,
                        ThumbUrl = data.GetProperty("thumb").GetProperty("url").GetString() ?? "",
                        DeleteUrl = deleteUrl,
                        FileName = file.FileName
                    };
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading image to ImgBB");
            throw;
        }
    }

    public async Task<bool> DeleteImageAsync(string imageUrl)
    {
        try
        {
            // Note: ImgBB delete requires the delete URL, not the image URL
            // For now, we'll just log the deletion request
            _logger.LogInformation($"Image deletion requested: {imageUrl}");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting image from ImgBB");
            return false;
        }
    }
}

public class ImageUploadResponse
{
    public bool Success { get; set; }
    public string ImageUrl { get; set; } = "";
    public string ThumbUrl { get; set; } = "";
    public string DeleteUrl { get; set; } = "";
    public string FileName { get; set; } = "";
}
