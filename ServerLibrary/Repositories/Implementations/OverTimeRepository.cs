
using BaseLibrary.Entites;
using BaseLibrary.Responses;
using Microsoft.EntityFrameworkCore;
using ServerLibrary.Data;
using ServerLibrary.Repositories.Contracts;

namespace ServerLibrary.Repositories.Implementations
{
    public class OverTimeRepository(EmployeeDbContext appContext) : IGenericRepositoryInterface<OverTime>
    {
        public async Task<GeneralResponse> DeleteById(int id)
        {
            var item = await appContext.OverTimes.FindAsync(id);
            if (item is null) return NotFound();

            appContext.OverTimes.Remove(item);
            await Commit();
            return Success();
        }

        public async Task<List<OverTime>> GetAll() => await appContext.OverTimes
            .AsNoTracking()
            .Include(t => t.OverTimeType)
            .ToListAsync();

        public async Task<OverTime> GetById(int id) => await appContext.OverTimes.FindAsync(id);

        public async Task<GeneralResponse> Insert(OverTime item)
        {
            appContext.OverTimes.Add(item);
            await Commit();
            return Success();
        }

        public async Task<GeneralResponse> Update(OverTime item)
        {
            var obj = await appContext.OverTimes.FindAsync(item.Id);
            if (obj is null) return NotFound();
            obj.StartDate = item.StartDate;
            obj.EndDate = item.EndDate;
            obj.OverTimeTypeId = item.OverTimeTypeId;
            await Commit();
            return Success();
        }

        private static GeneralResponse NotFound() => new(false, "Sorry data not found");
        private static GeneralResponse Success() => new(true, "Process Completed");
        private async Task Commit() => await appContext.SaveChangesAsync();
    }
}
