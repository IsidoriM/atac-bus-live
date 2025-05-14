using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DML
{
    public class LookupServiceDTO
    {
        public List<GenderDto> Genders { get; set; }
        public List<AcsUserTypeDto> AcsUserType { get; set; }
    }

    public class GenderDto
    {
        public int Id { get; set; }
        public string Name { get; set; } // "Maschio", "Femmina"
    }

    public class AcsUserTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } // "Dipendente", "Esterno"
    }
}
