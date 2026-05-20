using System;
using EFInstituteLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace EFInstituteLibrary.Repos;

public class EFBatchRepository : IBatchRepository {
    InstituteDBContext context = new InstituteDBContext();
    public async Task AddBatchAsync(Batch batch) {
        try {
            await context.Batches.AddAsync(batch);
            await context.SaveChangesAsync();
        }
        catch(Exception ex) {
            throw new InstituteException(ex.Message);
        }
    }
    public async Task DeleteBatchAsync(string bid) {
        Batch batch2del = await GetBatchAsync(bid);
        try {
            context.Batches.Remove(batch2del);
            await context.SaveChangesAsync();
        }
        catch(Exception ex) {
            throw new InstituteException(ex.Message);
        }
    }
    public async Task<List<Batch>> GetAllBatchesAsync() {
        List<Batch> batches = await context.Batches.ToListAsync();
        return batches;
    }
    public async Task<Batch> GetBatchAsync(string bid) {
        try {
            Batch batch = await (from bth in context.Batches where bth.BatchId == bid select bth).FirstAsync();
            return batch;
        }
        catch {
            throw new InstituteException("No such batch id");
        }
    }
    public async Task<List<Batch>> GetBatchesByCourseAsync(string cid) {
        List<Batch> batches = await (from bth in context.Batches where bth.CourseId == cid select bth).ToListAsync();
        if (batches.Count != 0)
            return batches;
        else
            throw new InstituteException("No batches for this course");
    }
    public async Task UpdateBatchAsync(string bid, Batch batch) {
        Batch batch2edit = await GetBatchAsync(bid);
        try {
            batch2edit.CourseId = batch.CourseId;
            batch2edit.StartDate = batch.StartDate;
            batch2edit.EndDate = batch.EndDate;
            await context.SaveChangesAsync();
        }
        catch(Exception ex) {
            throw new InstituteException(ex.Message);
        }
    }
}
