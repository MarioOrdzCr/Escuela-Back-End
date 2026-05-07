using ApplicationCore.Entities;
using ApplicationCore.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationCore.Services
{

        public class StudentServices : IStudentServices
        {
            private readonly IStudentRepository _studentrepository;

            public StudentServices(IStudentRepository StudentRepository)
            {
                _studentrepository = StudentRepository;
            }

            public async Task<Student?> GetStudentById(int id)
            {

                return await _studentrepository.GetStudentById(id);

            }
        }
}