using System.Collections.Generic;

namespace Landscape.DB.DML
{
    public class RoleGrant
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; }

        public List<RolePermission> Permissions { get; set; } = new List<RolePermission>();
    }

    public class RolePermission
    {
        public int AuthFunctionID { get; set; }
        public string AuthFunctionName { get; set; }

        public int AuthFunctionTypeID { get; set; }
        public string AuthFunctionTypeName { get; set; }

        public int AuthEntityID { get; set; }
        public string AuthEntityName { get; set; }

        public int AuthEntityTypeID { get; set; }
        public string AuthEntityType { get; set; }

        public int AuthTagID { get; set; }
        public string AuthTagName { get; set; }
    }
}