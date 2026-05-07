using ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationCore.Interface
{
    public interface ISchoolServices
    {
        Task<School?> GetSchoolById(int id);
        Task<School> CreateSchool(School school);
        Task<bool> UpdateSchool(School school);
        Task<IEnumerable<School>> GetAllSchools();
        Task<bool> DeleteSchool(int id);
    }

}
