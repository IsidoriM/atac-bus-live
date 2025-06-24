using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ApiExtractor
{
    public enum EntityType
    {
        CONTROLLER = 1,
        WEB_PAGE = 2
    }

    public enum FunctionType
    {
        API = 1,
        PAGE_OBJECT  = 2
    }

    public class Controller
    {
        public string Name;
        public List<string> Functions;

        public Controller (string name, List<string> functions, bool addAndUpd)
        {
            Name = name;
            Functions = functions;
            string functAdd, functUpd; 

            if(addAndUpd)
            {
                foreach(string f in Functions.ToList())
                { 
                    if(f.ToUpper().ContainsAtEnd("UPD") ||
                        f.ToUpper().ContainsAtEnd("UPDASYNC") ||
                        f.ToUpper().ContainsAtEnd("UPDASYN"))
                    {
                        if(f.Contains("$"))
                            continue;

                        functAdd = $"{f}$ADD";
                        functUpd = $"{f}$UPD";

                        if(!Functions.Contains(functAdd))
                            Functions.Add(functAdd);

                        if(!Functions.Contains(functUpd))
                            Functions.Add(functUpd);
                    }
                }

                Functions = Functions.OrderBy(_ => _).ToList();
            }
        }
    }

    public class WebPage
    {
        public string Name;
        public List<string> Functions;

        public WebPage (string name, List<string> functions)
        {
            Name = name;
            Functions = functions;
        }
    }

    public class PageAction
    {
        public int PageActionID { get; set; }
        public string PageActionName { get; set; }

        public PageAction(int pageActionID, string pageActionName)
        {
            PageActionID = pageActionID;
            PageActionName = pageActionName;
        }

        public override string ToString()
        {
            return PageActionName;
        }
    }

    public class DbAuthTag
    {
        public int AuthTagID { get; set; }
        public string AuthTagName { get; set; }
    }

    public class AuthGrantTag
    {
        public int AuthTagGrantID { get; set; }
        public int AuthFunctionID { get; set; }
        public int AuthTagID { get; set; }
    }

    public class DbAuthEntity
    {
        public int AuthEntityID { get; set; }
        public string AuthEntityName { get; set; }
        public int AuthEntityTypeID { get; set; }
        public List<DbAuthFunction> Functions { get; set; }

        public DbAuthEntity()
        {
            
        }

        public DbAuthEntity(Controller controller, List<DbAuthEntity> entities, List<DbAuthFunction> functions)
        {
            DbAuthFunction f;
            DbAuthEntity existingEntity;

            AuthEntityName = controller.Name;
            AuthEntityTypeID = (int)EntityType.CONTROLLER;

            existingEntity = entities.FirstOrDefault(_ => _.AuthEntityType == AuthEntityType &&
                            Path.GetFileNameWithoutExtension(_.AuthEntityName) ==  Path.GetFileNameWithoutExtension(AuthEntityName));
            
            AuthEntityID = existingEntity != null ? existingEntity.AuthEntityID : -1;

            Functions = new List<DbAuthFunction>();

            foreach(var x in controller.Functions)
            {
                DbAuthFunction existingFunction;
                existingFunction = functions.FirstOrDefault(_ => _.AuthFunctionName == x && _.AuthEntityID == this.AuthEntityID  ) ;

                if(existingFunction == null)
                { 
                    Functions.Add(new DbAuthFunction()
                    {
                        AuthFunctionID = -1,
                        AuthFunctionName = x,
                        AuthEntityID = this.AuthEntityID,
                        AuthFunctionTypeID = (int)FunctionType.API
                    });
                }
                else
                {
                    Functions.Add(existingFunction);
                }
            }

            Functions = Functions.OrderBy(_ => _.AuthFunctionName ).ToList();
        }

        public DbAuthEntity(WebPage page, List<DbAuthEntity> entities, List<DbAuthFunction> functions)
        {
            DbAuthFunction f;
            DbAuthEntity existingEntity;

            AuthEntityName = page.Name;
            AuthEntityTypeID = (int)EntityType.WEB_PAGE;
            
            existingEntity = entities.FirstOrDefault(_ => _.AuthEntityType == AuthEntityType &&
                            Path.GetFileNameWithoutExtension(_.AuthEntityName) ==  Path.GetFileNameWithoutExtension(AuthEntityName));
            
            AuthEntityID = existingEntity != null ? existingEntity.AuthEntityID : -1;
            Functions = new List<DbAuthFunction>();

            foreach(var x in page.Functions)
            {
                DbAuthFunction existingFunction;
                existingFunction = functions.FirstOrDefault(_ => _.AuthFunctionName == x && _.AuthEntityID == this.AuthEntityID  ) ;

                if(existingFunction == null)
                { 
                    Functions.Add(new DbAuthFunction()
                    {
                        AuthFunctionID = -1,
                        AuthFunctionName = x,
                        AuthEntityID = this.AuthEntityID,
                        AuthFunctionTypeID = (int)FunctionType.PAGE_OBJECT
                    });
                }
                else
                {
                    Functions.Add(existingFunction);
                }
            }

            Functions = Functions.OrderBy(_ => _.AuthFunctionName).ToList();
        }

        public EntityType AuthEntityType
        { 
            get
            {
               return (EntityType)AuthEntityTypeID;
            }
        }
    }

    public class DbAuthFunction
    {
        public int AuthFunctionID { get; set; }
        public string AuthFunctionName { get; set; }
        public int AuthEntityID { get; set; }
        public int AuthFunctionTypeID { get; set; }

        public FunctionType AuthFunctionType
        { 
            get
            {
               return (FunctionType)AuthFunctionTypeID;
            }
        }
    }

    public class DbAuthEntityFunction
    {
        public int AuthFunctionID { get; set; }
        public string AuthFunctionName { get; set; }
        public int AuthFunctionTypeID { get; set; }

        public int AuthEntityID { get; set; }
        public string AuthEntityName { get; set; }
        public int AuthEntityTypeID { get; set; }

        public FunctionType AuthFunctionType
        { 
            get
            {
               return (FunctionType)AuthFunctionTypeID;
            }
        }

        public EntityType AuthEntityType
        { 
            get
            {
               return (EntityType)AuthEntityTypeID;
            }
        }
    }
}
