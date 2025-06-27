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

        public List<AuthRoleTags> RoleGrantGet(int pageNumber, int pageSize)
        {
            AuthGrantRole _Item = default(AuthGrantRole);
            List<AuthGrantRole> Lista = new List<AuthGrantRole>();
            List<AuthRoleTags> ListaRoleTags = new List<AuthRoleTags>();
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

                if (Lista.Count > 0)
                {
                    var groupedRoles = Lista.GroupBy(r => r.RoleID).Select(g => new AuthRoleTags
                    {
                        RoleID = g.Key,
                        RoleName = g.First().RoleName,
                        Tags = g.GroupBy(x => x.AuthTagID.GetValueOrDefault())
                                .ToDictionary(x => x.Key, x => x.First().AuthTagName),
                        TotalCount = Lista.GroupBy(r => r.RoleID).Count(),
                        TotalPages = (int)Math.Ceiling((double)Lista.GroupBy(r => r.RoleID).Count() / pageSize)
                    }).ToList();
                    ListaRoleTags.AddRange(groupedRoles);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            if (ListaRoleTags.Count >= pageSize)
                return ListaRoleTags.Take(pageSize).ToList();
            else
                return ListaRoleTags;
        }

        public int RoleGrantUpd(AuthGrantRoleUpdt item)
        {
            return ItemDAL.RoleGrantUpd(item);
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

            item.AuthGrantRoleID = Util.NullNumberToZero(dr["AuthGrantRoleID"]);
            item.RoleID = Util.NullNumberToZero(dr["RoleID"]);
            item.RoleName = Util.NullStringToEmpty(dr["RoleName"]);
            item.RoleOrder = Util.NullNumberToZero(dr["RoleOrder"]);
            item.AuthTagID = Util.NullNumberToZero(dr["AuthTagID"]);
            item.AuthTagName = Util.NullStringToEmpty(dr["AuthTagName"]);
            item.AuthFunctionID = Util.NullNumberToZero(dr["AuthFunctionID"]);
            item.AuthFunctionName = Util.NullStringToEmpty(dr["AuthFunctionName"]);
            item.AuthFunctionTypeID = Util.NullNumberToZero(dr["AuthFunctionTypeID"]);
            item.AuthFunctionTypeName = Util.NullStringToEmpty(dr["AuthFunctionTypeName"]);
            item.TotalCount = Util.NullNumberToZero(dr["_TotalCount"]);
            item.TotalPages = Util.NullNumberToZero(dr["_TotalPages"]);

            return item;
        }
    }
}