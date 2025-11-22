
using BaseLibrary.Entites;
using BaseLibrary.Responses;
using Microsoft.EntityFrameworkCore;
using ServerLibrary.Data;
using ServerLibrary.Repositories.Contracts;

namespace ServerLibrary.Repositories.Implementations
{
    public class DoctorRepository(EmployeeDbContext appContext) : IGenericRepositoryInterface<Doctor>
    {
        public async Task<GeneralResponse> DeleteById(int id)
        {
            var item = await appContext.Doctors.FindAsync(id);
            if (item is null) return NotFound();

            appContext.Doctors.Remove(item);
            await Commit();
            return Success();
        }

        public async Task<List<Doctor>> GetAll() => await appContext.Doctors.AsNoTracking().ToListAsync();

        public async Task<Doctor> GetById(int id) => await appContext.Doctors.FindAsync(id);

        public async Task<GeneralResponse> Insert(Doctor item)
        {
            appContext.Doctors.Add(item);
            await Commit();
            return Success();
        }

        public async Task<GeneralResponse> Update(Doctor item)
        {
            var obj = await appContext.Doctors.FindAsync(item.Id);
            if (obj is null) return NotFound();
            obj.MedicalDiagnoe = item.MedicalDiagnoe;
            obj.MedcialRecommendation = item.MedcialRecommendation;
            obj.Date = item.Date;
            await Commit();
            return Success();
        }

        private static GeneralResponse NotFound() => new(false, "Sorry data not found");
        private static GeneralResponse Success() => new(true, "Process Completed");
        private async Task Commit() => await appContext.SaveChangesAsync();
    }
}
