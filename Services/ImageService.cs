using Project_School.Repositories.ImageRepository;
using Project_School.Repositories.Interfaces;

namespace Project_School.Services
{
    public class ImageService
    {
        private readonly IImageRepository _imageRepository;
        public ImageService(IImageRepository imageRepository)
        {
            _imageRepository = imageRepository;
        }
        public async Task<string?> SaveImageAsync(IFormFile? imageFile, string folderName)
        {
            return await _imageRepository.SaveImageAsync(imageFile, folderName);
        }
        public void DeleteImage(string? imagePath)
        {
            _imageRepository.DeleteImage(imagePath);
        }
    }
}
