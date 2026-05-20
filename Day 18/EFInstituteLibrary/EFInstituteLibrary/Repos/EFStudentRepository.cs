using System;
using EFInstituteLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace EFInstituteLibrary.Repos;

public class EFStudentRepository : IStudentRepository {
    InstituteDBContext context = new InstituteDBContext();
    public async Task AddStudentAsync(Student student) {
        try {
            await context.Students.AddAsync(student);
            await context.SaveChangesAsync();
        }
        catch(Exception ex) {
            throw new InstituteException(ex.Message);
        }
    }
    public async Task DeleteStudentAsync(int rno) {
        Student stud2del = await GetStudentAsync(rno);
        try {
            context.Students.Remove(stud2del);
            await context.SaveChangesAsync();
        }
        catch(Exception ex) {
            throw new InstituteException(ex.Message);
        }
    }
    public async Task<List<Student>> GetAllStudentsAsync() {
        List<Student> students = await context.Students.ToListAsync();
        return students;
    }
    public async Task<Student> GetStudentAsync(int rno) {
        try {
            Student student = await (from stud in context.Students where stud.RollNo == rno select stud).FirstAsync();
            return student;
        }
        catch {
            throw new InstituteException("No such roll no.");
        }
    }
    public async Task<List<Student>> GetStudentsByBatchAsync(string bid) {
        List<Student> students = await (from stud in context.Students where stud.BatchId == bid select stud).ToListAsync();
        if (students.Count != 0)
            return students;
        else
            throw new InstituteException("No students in this batch");
    }
    public async Task UpdateStudentAsync(int rno, Student student) {
        Student stud2edit = await GetStudentAsync(rno);
        try {
            stud2edit.BatchId = student.BatchId;
            stud2edit.StudentName = student.StudentName;
            stud2edit.TotalFee = student.TotalFee;
            await context.SaveChangesAsync();
        }
        catch(Exception ex) {
            throw new InstituteException(ex.Message);
        }
    }
}
