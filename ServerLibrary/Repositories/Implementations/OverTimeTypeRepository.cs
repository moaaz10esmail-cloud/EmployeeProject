
using BaseLibrary.Entites;
using BaseLibrary.Responses;
using Microsoft.EntityFrameworkCore;
using ServerLibrary.Data;
using ServerLibrary.Repositories.Contracts;

namespace ServerLibrary.Repositories.Implementations
{
    public class OverTimeTypeRepository(EmployeeDbContext appContext) : IGenericRepositoryInterface<OverTimeType>
    {
        public async Task<GeneralResponse> DeleteById(int id)
        {
            var item = await appContext.OverTimeTypes.FindAsync(id);
            if (item is null) return NotFound();

            appContext.OverTimeTypes.Remove(item);
            await Commit();
            return Success();
        }

        public async Task<List<OverTimeType>> GetAll() => await appContext.OverTimeTypes.AsNoTracking().ToListAsync();

        public async Task<OverTimeType> GetById(int id) => await appContext.OverTimeTypes.FindAsync(id);

        public async Task<GeneralResponse> Insert(OverTimeType item)
        {
            if (!await CheckName(item.Name!)) return new GeneralResponse(false, "Overtime Type already added");
            appContext.OverTimeTypes.Add(item);
            await Commit();
            return Success();
        }

        public async Task<GeneralResponse> Update(OverTimeType item)
        {
            var obj = await appContext.OverTimeTypes.FindAsync(item.Id);
            if (obj is null) return NotFound();
            obj.Name = item.Name;
            await Commit();
            return Success();
        }

        private static GeneralResponse NotFound() => new(false, "Sorry data not found");
        private static GeneralResponse Success() => new(true, "Process Completed");
        private async Task Commit() => await appContext.SaveChangesAsync();
        private async Task<bool> CheckName(string name)
        {
            var item = await appContext.OverTimeTypes.FirstOrDefaultAsync(x => x.Name!.ToLower().Equals(name.ToLower()));
            return item is null;
        }
    }
}
