using Dapper;
using ProductManagement.Data;
using ProductManagement.Models;

namespace ProductManagement.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public StudentRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<StudentViewModel>> GetAllStudentsAsync()
    {
        using var connection = _connectionFactory.CreateConnection();

        string query = "SELECT * FROM Students";

        var students = await connection.QueryAsync<StudentViewModel>(query);

        return students;
    }

    public async Task<int> CreateStudentAsync(StudentViewModel student)
    {
        using var connection = _connectionFactory.CreateConnection();

        string query = @"
            INSERT INTO Students
            (StudentName, ClassName, DateOfBirth, Fees, IsActive)
            VALUES
            (@StudentName, @ClassName, @DateOfBirth, @Fees, @IsActive)";

        return await connection.ExecuteAsync(query, student);
    }

    public async Task<int> UpdateStudentAsync(StudentViewModel student)
    {
        using var connection = _connectionFactory.CreateConnection();

        string query = @"
            UPDATE Students
            SET
                StudentName = @StudentName,
                ClassName = @ClassName,
                DateOfBirth = @DateOfBirth,
                Fees = @Fees,
                IsActive = @IsActive
            WHERE StudentID = @StudentID";

        return await connection.ExecuteAsync(query, student);
    }

    public async Task<int> DeleteStudentAsync(int studentId)
    {
        using var connection = _connectionFactory.CreateConnection();

        string query = "DELETE FROM Students WHERE StudentID = @StudentID";

        return await connection.ExecuteAsync(
            query,
            new { StudentID = studentId }
        );
    }
}