using ProductManagement.Models;

namespace ProductManagement.Repositories;

public interface IStudentRepository
{
    Task<IEnumerable<StudentViewModel>> GetAllStudentsAsync();

    Task<int> CreateStudentAsync(StudentViewModel student);

    Task<int> UpdateStudentAsync(StudentViewModel student);

    Task<int> DeleteStudentAsync(int studentId);
}