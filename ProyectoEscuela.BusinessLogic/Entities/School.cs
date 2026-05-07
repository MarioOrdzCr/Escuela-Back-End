using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationCore.Entities
{
    public sealed class School
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string CapacidadMaxima { get; set; }
        public required bool Activa { get; set; }
    }

    

}

    
