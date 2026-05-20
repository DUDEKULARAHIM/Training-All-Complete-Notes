using System;
using EFInstituteLibrary.Models;
using EFInstituteLibrary.Repos;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InstituteMvcApp.Helpers;

public class InstituteHelper {
    public static async Task<List<SelectListItem>> GetCourseCodes() {
        ICourseRepository courseRepo = new EFCourseRepository();
        List<Course> courses = await courseRepo.GetAllCoursesAsync();
        List<SelectListItem> items = new List<SelectListItem>();
        foreach(Course course in courses) {
            SelectListItem item = new SelectListItem();
            item.Text = course.CourseTitle;
            item.Value = course.CourseId;
            items.Add(item);
        }
        return items;
    }
    public static async Task<List<SelectListItem>> GetBatchCodes() {
        IBatchRepository batchRepo = new EFBatchRepository();
        List<Batch> batches = await batchRepo.GetAllBatchesAsync();
        List<SelectListItem> items = new List<SelectListItem>();
        foreach(Batch batch in batches) {
            SelectListItem item = new SelectListItem();
            item.Text = batch.BatchId;
            item.Value = batch.BatchId;
            items.Add(item);
        }
        return items;
    }
}
