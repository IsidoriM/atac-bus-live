using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

[AttributeUsage(AttributeTargets.Property)]
public class JsonAliasAttribute : Attribute
{
    public string Alias { get; }

    // classe che consente di aggiungere JsonAlias alle proprietà delle DML
    // senza aver bisogno di aggiungere un riferimento a Newtonsoft Json in Landscape.DB
    public JsonAliasAttribute(string alias)
    {
        Alias = alias;
    }
}
