using System;
using EFInstituteLibrary.Models;

namespace EFInstituteLibrary.Repos;

public interface ICourseRepository
{
    Task AddCourseAsync(Course course);
    Task UpdateCourseAsync(string ccode, Course course);
    Task DeleteCourseAsync(string ccode);
    Task<List<Course>> GetAllCoursesAsync();
    Task<Course> GetCourseAsync(string ccode);
}
