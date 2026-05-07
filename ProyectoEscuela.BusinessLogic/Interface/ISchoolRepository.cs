using ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationCore.Interface
{
    public interface ISchoolRepository
    {
        Task<School?> GetSchoolById(int id);
        Task<int> CreateSchool(School school);
        Task<bool> UpdateSchool(School school);
        Task<IEnumerable<School>> GetAllSchools();
        Task<bool> DeleteSchool(int id);


    }
}
