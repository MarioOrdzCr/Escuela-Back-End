using ApplicationCore.Entities;
using ApplicationCore.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ApplicationCore.Services
{
    public class SchoolServices: ISchoolServices
    {
        private readonly ISchoolRepository _schoolrepository;

        public SchoolServices(ISchoolRepository SchoolRepository)
        {
            _schoolrepository = SchoolRepository;
        }

        public async Task<School?> GetSchoolById(int id) {
            
            return await _schoolrepository.GetSchoolById(id);
        
        }

        public async Task<School> CreateSchool(School school)
        {
            var newId = await _schoolrepository.CreateSchool(school);

            return new School
            {
                Id = newId,
                Nombre = school.Nombre,
                CapacidadMaxima = school.CapacidadMaxima,
                Activa = school.Activa
            };
        }

        public async Task<bool> UpdateSchool(School school)
        {
            if (school.Id <= 0)
                throw new ArgumentException("Id inválido");

            return await _schoolrepository.UpdateSchool(school);
        }

        public async Task<IEnumerable<School>> GetAllSchools()
        {
            return await _schoolrepository.GetAllSchools();
        }

        public async Task<bool> DeleteSchool(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El id debe ser mayor que 0.");

            return await _schoolrepository.DeleteSchool(id);
        }
    }


}
