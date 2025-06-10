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
        public List<ProvinceDTO> Provinces { get; set; } 
        public List<RegionDTO> Regions { get; set; } 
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

    public class ProvinceDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }  //Nome Provincia
        public int ProvinceRegion { get; set; }  //Id Region
    }

    public class RegionDTO
    {
        public int Id { get; set; } //Id Regione
        public string Name { get; set; } //Nome Regione
        public int TenantID { get; set; } //Id Tenant
    }
}