using ApplicationCore.Entities;
using ApplicationCore.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationCore.Services
{
    public class SubjectServices : ISubjectServices
    {
        private readonly ISubjectRepository _subjectrepository;

        public SubjectServices(ISubjectRepository SubjectRepository)
        {
            _subjectrepository = SubjectRepository;
        }
        
        public async Task<Subject?> GetSubjectById(int id)
        {
            return await _subjectrepository.GetSubjectById(id);
        }
    }
}
