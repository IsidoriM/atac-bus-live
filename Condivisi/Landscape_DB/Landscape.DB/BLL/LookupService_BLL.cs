using System;
using System.Collections.Generic;
using Landscape.DB.DAL;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Landscape.DB.DML;
using System.Data.SqlClient;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class LookupService_BLL : BLLBase
    {
        private LookupService ItemDAL;

        public void CloseConnection() { ItemDAL.CloseConnection(); }
        public LookupService_BLL()
        {
            ItemDAL = new LookupService();
        }
        public LookupServiceDTO LookupServiceGet()
        {
            LookupServiceDTO result = new LookupServiceDTO
            {
                Genders = new List<GenderDto>(),
                AcsUserType = new List<AcsUserTypeDto>(),
                Regions = new List<RegionDTO>(),
                Provinces = new List<ProvinceDTO>()
            };

            SqlDataReader reader = null;

            try
            {
                reader = ItemDAL.LookupServiceGet();

                while (reader.Read())
                {
                    var item = new GenderDto
                    {
                        Id = Util.NullNumberToZero(reader["Id"]),
                        Name = Util.NullStringToEmpty(reader["Name"])
                    };
                    result.Genders.Add(item);
                }

                // Secondo result set: EmployeeType
                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        var item = new AcsUserTypeDto
                        {
                            Id = Util.NullNumberToZero(reader["Id"]),
                            Name = Util.NullStringToEmpty(reader["Name"])
                        };
                        result.AcsUserType.Add(item);
                    }
                }

                if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        var item = new ProvinceDTO
                        {
                            Id = Util.NullNumberToZero(reader["Id"]),
                            Name = Util.NullStringToEmpty(reader["Name"]),
                            ProvinceRegion = Util.NullNumberToZero(reader["ProvinceRegion"]),
                        };
                        result.Provinces.Add(item);
                    }
                }

                 if (reader.NextResult())
                {
                    while (reader.Read())
                    {
                        var item = new RegionDTO
                        {
                            Id = Util.NullNumberToZero(reader["Id"]),
                            Name = Util.NullStringToEmpty(reader["Name"]),
                            TenantID = Util.NullNumberToZero(reader["TenantID"])
                        };
                        result.Regions.Add(item);
                    }
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante la lettura dei dati di lookup: " + ex.Message, ex);
            }

            return result;
        }
    }
}
