
namespace Classroom.Application.Interfaces
{
    public interface IFileReader
    {
        Task<string> ReadFileAsync(string filePath);
    }
}
