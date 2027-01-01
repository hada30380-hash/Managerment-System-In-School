namespace Project_School.Repositories.Interfaces
{
    public interface IImageRepository
    {
        Task<string?> SaveImageAsync(IFormFile? imageFile, string folderName);
        void DeleteImage(string? imagePath);
    }
}
