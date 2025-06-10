using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Role_BLL : BLLBase
    {
        private Role_DAL ItemDAL;

        public SqlTransaction BeginTran()
        {
            return ItemDAL.BeginTran();
        }

        public SqlTransaction GetTran()
        {
            return ItemDAL.GetTran();
        }

        public bool SetTran(SqlTransaction tran)
        {
            return ItemDAL.SetTran(tran);
        }

        public bool CommitTran()
        {
            return ItemDAL.CommitTran();
        }

        public bool RollbackTran()
        {
            return ItemDAL.RollbackTran();
        }

        public void CloseConnection()
        {
            ItemDAL.CloseConnection();
        }

        public Role_BLL()
        {
            ItemDAL = new Role_DAL();
        }

        public List<Role> RoleGet(int RoleID)
        {
            Role _Item = default(Role);
            List<Role> Lista = new List<Role>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.RoleGet(RoleID);
                while (oReader.Read())
                {
                    _Item = new Role();
                    _Item = PopulateFromReader(oReader);
                    Lista.Add(_Item);
                }

                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Lista;
        }

        public List<RoleGrant> RoleGetByUserId(int userId)
        {
            List<RoleGrant> Lista = new List<RoleGrant>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.RoleGetByUserId(userId);

                var roleDict = new Dictionary<int, RoleGrant>();

                while (oReader.Read())
                {
                    int roleId = Convert.ToInt32(oReader["RoleID"]);
                    string roleName = oReader["RoleName"].ToString();

                    if (!roleDict.TryGetValue(roleId, out RoleGrant currentRole))
                    {
                        currentRole = new RoleGrant()
                        {
                            RoleID = roleId,
                            RoleName = roleName
                        };
                        roleDict[roleId] = currentRole;
                    }

                    if (oReader["AuthFunctionID"] != DBNull.Value)
                    {
                        RolePermission perm = new RolePermission
                        {
                            AuthFunctionID = Convert.ToInt32(oReader["AuthFunctionID"]),
                            AuthFunctionName = oReader["AuthFunctionName"]?.ToString(),

                            AuthFunctionTypeID = Convert.ToInt32(oReader["AuthFunctionTypeID"]),
                            AuthFunctionTypeName = oReader["AuthFunctionTypeName"]?.ToString(),

                            AuthEntityID = Convert.ToInt32(oReader["AuthEntityID"]),
                            AuthEntityName = oReader["AuthEntityName"]?.ToString(),

                            AuthEntityTypeID = Convert.ToInt32(oReader["AuthEntityTypeID"]),
                            AuthEntityType = oReader["AuthEntityType"]?.ToString(),

                            AuthTagID = Convert.ToInt32(oReader["AuthTagID"]),
                            AuthTagName = oReader["AuthTagName"]?.ToString()
                        };

                        currentRole.Permissions.Add(perm);
                    }
                }

                oReader.Close();

                Lista = roleDict.Values.ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Lista;
        }

        public int RoleUpd(Role Item)
        {
            return ItemDAL.RoleUpd(Item);
        }

        public int RoleDel(int RoleID)
        {
            return ItemDAL.RoleDel(RoleID);
        }

        Role PopulateFromReader(SqlDataReader dr)
        {
            Role Item = new Role();
            Item.RoleID = Util.NullNumberToZero(dr["RoleID"]);
            Item.RoleName = Util.NullStringToEmpty(dr["RoleName"]);
            Item.RoleDescr = Util.NullStringToEmpty(dr["RoleDescr"]);
            return Item;
        }
    }
}