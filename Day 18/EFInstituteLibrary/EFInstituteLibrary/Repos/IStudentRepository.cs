using System;
using EFInstituteLibrary.Models;

namespace EFInstituteLibrary.Repos;

public interface IStudentRepository
{
    Task AddStudentAsync(Student student);
    Task UpdateStudentAsync(int rno, Student student);
    Task DeleteStudentAsync(int rno);
    Task<List<Student>> GetAllStudentsAsync();
    Task<Student> GetStudentAsync(int rno);
    Task<List<Student>> GetStudentsByBatchAsync(string bid);
}
