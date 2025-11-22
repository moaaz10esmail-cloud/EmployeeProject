
using BaseLibrary.Entites;
using BaseLibrary.Responses;
using Microsoft.EntityFrameworkCore;
using ServerLibrary.Data;
using ServerLibrary.Repositories.Contracts;

namespace ServerLibrary.Repositories.Implementations
{
    public class SanctionRepository(EmployeeDbContext appContext) : IGenericRepositoryInterface<Sanction>
    {
        public async Task<GeneralResponse> DeleteById(int id)
        {
            var item = await appContext.Sanctions.FindAsync(id);
            if (item is null) return NotFound();

            appContext.Sanctions.Remove(item);
            await Commit();
            return Success();
        }

        public async Task<List<Sanction>> GetAll() => await appContext.Sanctions
            .AsNoTracking()
            .Include(t => t.SanctionType)
            .ToListAsync();

        public async Task<Sanction> GetById(int id) => await appContext.Sanctions.FindAsync(id);

        public async Task<GeneralResponse> Insert(Sanction item)
        {
            appContext.Sanctions.Add(item);
            await Commit();
            return Success();
        }

        public async Task<GeneralResponse> Update(Sanction item)
        {
            var obj = await appContext.Sanctions.FindAsync(item.Id);
            if (obj is null) return NotFound();
            obj.PunishmentDate = item.PunishmentDate;
            obj.Punishment = item.Punishment;
            obj.Date = item.Date;
            obj.SanctionTypeId = item.SanctionTypeId;
            await Commit();
            return Success();
        }

        private static GeneralResponse NotFound() => new(false, "Sorry data not found");
        private static GeneralResponse Success() => new(true, "Process Completed");
        private async Task Commit() => await appContext.SaveChangesAsync();
    }
}
