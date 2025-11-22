
using BaseLibrary.Responses;
using ServerLibrary.Repositories.Contracts;

using BaseLibrary.Entites;
using EmployeeDbContext = ServerLibrary.Data.EmployeeDbContext;
using Microsoft.EntityFrameworkCore;

namespace ServerLibrary.Repositories.Implementations // Corrected 'Implementaions' to 'Implementations'
{
    public class TownRepository : IGenericRepositoryInterface<Town>
    {
        private readonly EmployeeDbContext appContext;

        // Corrected constructor
        public TownRepository(EmployeeDbContext appContext)
        {
            this.appContext = appContext;
        }

        public async Task<GeneralResponse> DeleteById(int id)
        {
            var dep = await appContext.Towns.FindAsync(id);
            if (dep is null) return NotFound();

            appContext.Towns.Remove(dep);
            await Commit();
            return Success();
        }

        public async Task<List<Town>> GetAll() => await appContext.Towns.ToListAsync();


        public async Task<Town> GetById(int id) => await appContext.Towns.FindAsync(id);


        public async Task<GeneralResponse> Insert(Town item)
        {
            if (!await CheckName(item.Name!)) return new GeneralResponse(false, "Department already added");
            appContext.Towns.Add(item);
            await Commit();
            return Success();
        }

        public async Task<GeneralResponse> Update(Town item)
        {
            var dep = await appContext.Towns.FindAsync(item.Id);
            if (dep is null) return NotFound();
            dep.Name = item.Name;
            await Commit();
            return Success();
        }

        private static GeneralResponse NotFound() => new(false, "Sorry department not found");
        private static GeneralResponse Success() => new(true, "Process Completed");
        private async Task Commit() => await appContext.SaveChangesAsync();
        private async Task<bool> CheckName(string name)
        {
            var item = await appContext.Towns.FirstOrDefaultAsync(x => x.Name!.ToLower().Equals(name.ToLower()));
            return item is null;
        }



    }
}
