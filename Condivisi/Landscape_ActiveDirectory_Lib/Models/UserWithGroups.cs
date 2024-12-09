using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.ActiveDirectory.Lib.Models
{
    public class UserWithGroups
    {
        public string UserName { get; set; }
        public IList<string> Groups { get; set; }

        public UserWithGroups() {
            Groups = new List<string>();
        }
    }
}
