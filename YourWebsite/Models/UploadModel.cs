using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace YourWebsite.Models;

public class UploadModel : PageModel
{
    [BindProperty]
    public IFormFile ImageFile { get; set; }

    public string UploadedFileName { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (ImageFile == null || ImageFile.Length == 0)
        {
            ModelState.AddModelError("ImageFile", "Please select an image file.");
            return Page();
        }

        // Validate file type
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
        var extension = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
        {
            ModelState.AddModelError("ImageFile", "Only JPG, PNG, and GIF files are allowed.");
            return Page();
        }

        // Save file to wwwroot/images
        var fileName = Path.GetFileName(ImageFile.FileName);
        var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

        using (var stream = new FileStream(savePath, FileMode.Create))
        {
            await ImageFile.CopyToAsync(stream);
        }

        UploadedFileName = fileName;
        return Page();
    }
}