using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Xml;
using System.Xml.Serialization;

namespace ONE.Client
{
    public class ListaPunti
    {
        #region attributes
        private List<Point> listaDiPunti;
        #endregion

        #region properties
        [XmlArrayAttribute("PointList")]
        public List<Point> ListaDiPunti
        {
            get { return listaDiPunti; }
            set { listaDiPunti = value; }
        }
        #endregion
    }
}
