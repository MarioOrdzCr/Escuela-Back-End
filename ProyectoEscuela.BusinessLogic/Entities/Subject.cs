using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationCore.Entities
{
    public class Subject
    {
        public int Id { get; set; }
        public required string Materia { get; set; }
        public short Creditos { get; set; }
    }
}
