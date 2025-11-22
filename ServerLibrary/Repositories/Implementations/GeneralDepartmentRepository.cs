
using BaseLibrary.Responses;
using ServerLibrary.Repositories.Contracts;

using BaseLibrary.Entites;
using EmployeeDbContext = ServerLibrary.Data.EmployeeDbContext;
using Microsoft.EntityFrameworkCore;

namespace ServerLibrary.Repositories.Implementations // Corrected 'Implementaions' to 'Implementations'
{
    public class GeneralDepartmentRepository : IGenericRepositoryInterface<GeneralDepartment>
    {
        private readonly EmployeeDbContext appContext;

        // Corrected constructor
        public GeneralDepartmentRepository(EmployeeDbContext appContext)
        {
            this.appContext = appContext;
        }

        public async Task<GeneralResponse> DeleteById(int id)
        {
            var dep = await appContext.GeneralDepartments.FindAsync(id);
            if (dep is null) return NotFound();

            appContext.GeneralDepartments.Remove(dep);
            await Commit();
            return Success();  
        }

        public async Task<List<GeneralDepartment>> GetAll() => await appContext.GeneralDepartments.ToListAsync();


        public async Task<GeneralDepartment> GetById(int id) => await appContext.GeneralDepartments.FindAsync(id);
     

        public async Task<GeneralResponse> Insert(GeneralDepartment item)
        {
            if (!await CheckName(item.Name!)) return new GeneralResponse(false, "Department already added");
            appContext.GeneralDepartments.Add(item);
            await Commit();
            return Success();
        }

        public async Task<GeneralResponse> Update(GeneralDepartment item)
        {
            var dep= await appContext.GeneralDepartments.FindAsync(item.Id);
            if (dep is null) return NotFound();
            dep.Name= item.Name;
            await Commit();
            return Success();   
        }

        private static GeneralResponse NotFound() => new(false, "Sorry department not found");
        private static GeneralResponse Success() => new(true, "Process Completed");
        private async Task Commit() => await appContext.SaveChangesAsync();
        private async Task<bool> CheckName(string name)
        {
            var item= await appContext.GeneralDepartments.FirstOrDefaultAsync(x => x.Name!.ToLower().Equals(name.ToLower()));
            return item is null;
        }
    }
}
