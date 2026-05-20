using System;
using EFPurchaseOrderLibrary.Models;

namespace EFPurchaseOrderLibrary.Repos;

public interface IPOMasterRepository
{
    Task AddPOMasterAsync(POMaster master);
    Task UpdatePOMasterAsync(string pono, POMaster master);
    Task DeletePOMasterAsync(string pono);
    Task<List<POMaster>> GetAllPOMastersAsync();
    Task<POMaster> GetPOMasterAsync(string pono);
    Task<List<POMaster>> GetPOMastersBySuplAsync(string sno);
}
