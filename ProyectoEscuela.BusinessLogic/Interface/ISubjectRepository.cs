using ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationCore.Interface
{
    public interface ISubjectRepository
    {
        Task<Subject?> GetSubjectById(int id);

    }
}
