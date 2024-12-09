using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.ActiveDirectory.Lib.Services
{
    public class ObjectService
    {
        private readonly ActiveDirectoryConfigService configService;

        public ObjectService(ActiveDirectoryConfigService configService)
        {
            this.configService = configService ?? throw new ArgumentNullException(nameof(configService));
        }

        public void Rename(string server, string objectDn, string newName)
        {
            var child = this.configService.GetDirectoryEntry("LDAP://" + server + "/" +
                objectDn);
            child.Rename("CN=" + newName);
        }

        /// <summary>
        /// It should be noted that the string newLocation should NOT include the CN= value of the object. 
        /// The method will pull that from the objectLocation string for you. 
        /// So object CN=group,OU=GROUPS,DC=contoso,DC=com is sent in as the objectLocation but the newLocation is something like: OU=NewOUParent,DC=contoso,DC=com. The method will take care of the CN=group.
        /// </summary>
        /// <param name="objectLocation"></param>
        /// <param name="newLocation"></param>
        public void Move(string objectLocation, string newLocation)
        {
            //For brevity, removed existence checks

            var eLocation = this.configService.GetDirectoryEntry("LDAP://" + objectLocation);
            var nLocation = this.configService.GetDirectoryEntry("LDAP://" + newLocation);
            string newName = eLocation.Name;
            eLocation.MoveTo(nLocation, newName);
            nLocation.Close();
            eLocation.Close();
        }


        public string FriendlyDomainToLdapDomain(string friendlyDomainName)
        {
            string ldapPath = null;
            try
            {
                //var objContext = new DirectoryContext(
                //    DirectoryContextType.Domain, friendlyDomainName);
                var objContext = this.configService.GetDomainDirectoryContext(friendlyDomainName);

                var objDomain = Domain.GetDomain(objContext);
                ldapPath = objDomain.Name;
            }
            catch (DirectoryServicesCOMException e)
            {
                ldapPath = e.Message.ToString();
            }
            return ldapPath;
        }

        public List<string> AttributeValuesMultiString(string attributeName,
             string objectDn, List<string> valuesCollection, bool recursive)
        {
            DirectoryEntry ent = new DirectoryEntry(objectDn);
            PropertyValueCollection ValueCollection = ent.Properties[attributeName];
            var en = ValueCollection.GetEnumerator();

            while (en.MoveNext())
            {
                if (en.Current != null)
                {
                    if (!valuesCollection.Contains(en.Current.ToString()))
                    {
                        valuesCollection.Add(en.Current.ToString());
                        if (recursive)
                        {
                            AttributeValuesMultiString(attributeName, "LDAP://" +
                            en.Current.ToString(), valuesCollection, true);
                        }
                    }
                }
            }
            ent.Close();
            ent.Dispose();
            return valuesCollection;
        }

        public string AttributeValuesSingleString
            (string attributeName, string objectDn)
        {
            string strValue;
            DirectoryEntry ent = new DirectoryEntry(objectDn);
            strValue = ent.Properties[attributeName].Value.ToString();
            ent.Close();
            ent.Dispose();
            return strValue;
        }


        public string ConvertDNtoGUID(string objectDN)
        {
            //Removed logic to check existence first

            DirectoryEntry directoryObject = new DirectoryEntry(objectDN);
            return directoryObject.Guid.ToString();
        }

        public static string ConvertGuidToOctectString(string objectGuid)
        {
            System.Guid guid = new Guid(objectGuid);
            byte[] byteGuid = guid.ToByteArray();
            string queryGuid = "";
            foreach (byte b in byteGuid)
            {
                queryGuid += @"\" + b.ToString("x2");
            }
            return queryGuid;
        }

        public static string ConvertGuidToDn(string GUID)
        {
            DirectoryEntry ent = new DirectoryEntry();
            String ADGuid = ent.NativeGuid;
            DirectoryEntry x = new DirectoryEntry("LDAP://{GUID=" + ADGuid + ">");
            //change the { to <>

            return x.Path.Remove(0, 7); //remove the LDAP prefix from the path

        }

        /// <summary>
        /// myObjectReference.GetObjectDistinguishedName(objectClass.user, returnType.ObjectGUID, "john.q.public", "contoso.com")
        /// </summary>
        /// <param name="objectCls"></param>
        /// <param name="returnValue"></param>
        /// <param name="objectName"></param>
        /// <param name="LdapDomain"></param>
        /// <returns></returns>
        public string GetObjectDistinguishedName(objectClass objectCls,
            returnType returnValue, string objectName, string LdapDomain)
        {
            string distinguishedName = string.Empty;
            string connectionPrefix = "LDAP://" + LdapDomain;
            DirectoryEntry entry = new DirectoryEntry(connectionPrefix);
            DirectorySearcher mySearcher = new DirectorySearcher(entry);

            switch (objectCls)
            {
                case objectClass.user:
                    mySearcher.Filter = @"(&(objectClass=user)
                (| (cn = " + objectName + ")(sAMAccountName = " + objectName + ")))";
                    break;
                case objectClass.group:
                    mySearcher.Filter = @"(&(objectClass=group)
                (| (cn = " + objectName + ")(dn = " + objectName + ")))";
                    break;
                case objectClass.computer:
                    mySearcher.Filter = @"(&(objectClass=computer)
                    (| (cn = " + objectName + ")(dn = " + objectName + ")))";
                    break;
            }
            SearchResult result = mySearcher.FindOne();

            if (result == null)
            {
                throw new NullReferenceException
                ("unable to locate the distinguishedName for the object " +
                objectName + " in the " + LdapDomain + " domain");
            }
            DirectoryEntry directoryObject = result.GetDirectoryEntry();
            if (returnValue.Equals(returnType.distinguishedName))
            {
                distinguishedName = "LDAP://" + directoryObject.Properties
                    ["distinguishedName"].Value;
            }
            if (returnValue.Equals(returnType.ObjectGUID))
            {
                distinguishedName = directoryObject.Guid.ToString();
            }
            entry.Close();
            entry.Dispose();
            mySearcher.Dispose();
            return distinguishedName;
        }
    }

    public enum objectClass
    {
        user, group, computer
    }

    public enum returnType
    {
        distinguishedName, ObjectGUID
    }


}
