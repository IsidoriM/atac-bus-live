using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Landscape.ConfiguringAttributes
{
    public class DualKey : IEquatable<DualKey>
    {
        public int? Key1 { get; set; }
        public int? Key2 { get; set; }

        public DualKey(int? Key1, int? Key2)
        {
            this.Key1 = Key1;
            this.Key2 = Key2;
        }

        public override int GetHashCode()
        {
            return Key1.GetHashCode() ^ Key2.GetHashCode();
        }

        public bool Equals(DualKey obj)
        {
            return (this.Key1.Equals(obj.Key1) && this.Key2.Equals(obj.Key2))
                || (this.Key1.Equals(obj.Key2) && this.Key1.Equals(obj.Key1));
        }
    }
}