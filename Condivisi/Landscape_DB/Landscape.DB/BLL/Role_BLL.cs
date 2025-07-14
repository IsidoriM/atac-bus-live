using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;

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

        public List<AdRole> GetAdRoles()
        {
            AdRole _Item = default(AdRole);
            List<AdRole> roles = new List<AdRole>();

            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AdRolesGet();
                while (oReader.Read())
                {
                    _Item = new AdRole();
                    _Item = PopulateAdRolesFromReader(oReader);
                    roles.Add(_Item);
                }

                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return roles;
        }

        public int[] GetRoleTenants(int adRoleId)
        {
            List<int> tenants = new List<int>();
            try
            {
                using (SqlDataReader dr = ItemDAL.AdRoleTenantsGet(adRoleId))
                {
                    while (dr.Read())
                    {
                        if (dr["TenantID"] != DBNull.Value)
                            tenants.Add(Convert.ToInt32(dr["TenantID"]));
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return tenants.ToArray();
        }

        public int RoleDel(int RoleID)
        {
            return ItemDAL.RoleDel(RoleID);
        }

        public List<AuthTag> RoleGetTags()
        {
            AuthTag _Item = default(AuthTag);
            List<AuthTag> Lista = new List<AuthTag>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.RoleGetTags();
                while (oReader.Read())
                {
                    _Item = new AuthTag();
                    _Item = PopulateRoleTagsFromReader(oReader);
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

        public List<AuthGrantRole> RoleGrantGet(int pageNumber, int pageSize)
        {
            AuthGrantRole _Item = default(AuthGrantRole);
            List<AuthGrantRole> Lista = new List<AuthGrantRole>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.RoleGrantGet(pageNumber, pageSize);
                while (oReader.Read())
                {
                    _Item = new AuthGrantRole();
                    _Item = PopulateAuthGrantRoleFromReader(oReader);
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

        public List<AuthUserFunction> AuthUserFunctionsGet(int userId, int authEntityTypeId)
        {
            List<AuthUserFunction> list = new List<AuthUserFunction>();
            AuthUserFunction item;
            SqlDataReader oReader = null;

            try
            {
                oReader = ItemDAL.AuthUserFunctionsGet(userId, authEntityTypeId);

                while (oReader.Read())
                {
                    item = new AuthUserFunction();

                    item.RoleID = oReader.IsDBNull(oReader.GetOrdinal("RoleID")) ? 0 : Util.NullNumberToZero(oReader["RoleID"]);
                    item.AuthTagID = oReader.IsDBNull(oReader.GetOrdinal("AuthTagID")) ? 0 : Util.NullNumberToZero(oReader["AuthTagID"]);
                    item.AuthTagName = oReader["AuthTagName"].ToString();

                    item.AuthEntityID = oReader.IsDBNull(oReader.GetOrdinal("AuthEntityID")) ? 0 : Util.NullNumberToZero(oReader["AuthEntityID"]);
                    item.AuthEntityName = oReader["AuthEntityName"].ToString();
                    item.AuthEntityTypeID = oReader.IsDBNull(oReader.GetOrdinal("AuthEntityTypeID")) ? 0 : Util.NullNumberToZero(oReader["AuthEntityTypeID"]);
                    item.AuthEntityType = oReader["AuthEntityType"].ToString();

                    item.AuthFunctionID = oReader.IsDBNull(oReader.GetOrdinal("AuthFunctionID")) ? 0 : Util.NullNumberToZero(oReader["AuthFunctionID"]);
                    item.AuthFunctionName = oReader["AuthFunctionName"].ToString();
                    item.AuthFunctionTypeID = oReader.IsDBNull(oReader.GetOrdinal("AuthFunctionTypeID")) ? 0 : Util.NullNumberToZero(oReader["AuthFunctionTypeID"]);

                    list.Add(item);
                }

                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return list;
        }

        public int RoleUpd(AuthGrantRoleUpdt item)
        {
            return ItemDAL.RoleUpd(item);
        }

        public List<AuthFunctionEntity> GetAuthFunctionsByRole(int roleId)
        {
            List<AuthFunctionEntity> list = new List<AuthFunctionEntity>();
            AuthFunctionEntity item;
            SqlDataReader oReader = null;

            try
            {
                oReader = ItemDAL.AuthFunctionsByRoleGet(roleId);

                while (oReader.Read())
                {
                    item = new AuthFunctionEntity();
                    item.AuthFunctionName = oReader["AuthFunctionName"].ToString();
                    item.AuthEntityName = oReader["AuthEntityName"].ToString();
                    list.Add(item);
                }

                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return list;
        }

        Role PopulateFromReader(SqlDataReader dr)
        {
            Role Item = new Role();
            Item.RoleID = Util.NullNumberToZero(dr["RoleID"]);
            Item.RoleName = Util.NullStringToEmpty(dr["RoleName"]);
            Item.RoleDescr = Util.NullStringToEmpty(dr["RoleDescr"]);
            return Item;
        }

        AuthTag PopulateRoleTagsFromReader(SqlDataReader dr)
        {
            AuthTag Item = new AuthTag();
            Item.AuthTagID = Util.NullNumberToZero(dr["AuthTagID"]);
            Item.AuthTagName = Util.NullStringToEmpty(dr["AuthTagName"]);
            return Item;
        }

        AuthGrantRole PopulateAuthGrantRoleFromReader(SqlDataReader dr)
        {
            AuthGrantRole item = new AuthGrantRole();

            item.RoleID = Util.NullNumberToZero(dr["RoleID"]);
            item.RoleName = Util.NullStringToEmpty(dr["RoleName"]);
            item.RoleOrder = Util.NullNumberToZero(dr["RoleOrder"]);
            item.AuthTagID = Util.NullStringToEmpty(dr["AuthTagID"]);
            item.TotalCount = Util.NullNumberToZero(dr["_TotalCount"]);
            item.TotalPages = Util.NullNumberToZero(dr["_TotalPages"]);

            return item;
        }

        private AdRole PopulateAdRolesFromReader(SqlDataReader oReader)
        {
            AdRole item = new AdRole();
            item.AdRoleID = Util.NullNumberToZero(oReader["AdRoleID"]);
            item.RoleID = Util.NullNumberToZero(oReader["RoleID"]);
            item.RoleName = Util.NullStringToEmpty(oReader["RoleName"]);
            item.AdRoleName = Util.NullStringToEmpty(oReader["AdRoleName"]);
            item.AdRoleDescr = Util.NullStringToEmpty(oReader["AdRoleDescr"]);

            return item;
        }
    }
}