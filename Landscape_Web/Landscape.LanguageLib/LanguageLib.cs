using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.Web
{
    [Serializable()]
    public class LangLabel
    {
        public string Name { get; set; }
        public string Text { get; set; }
        public LangLabel() { }
        public LangLabel(string Name, string Text) { this.Name = Name; this.Text = Text; }
    }

    [Serializable()]
    public class LangGroup
    {
        public string Name { get; set; }
        public List<LangLabel> Labels { get; set; }
        public LangGroup() { }
        public LangGroup(string Name, List<LangLabel> Labels) { this.Name = Name; this.Labels = Labels; }

    }

    [Serializable()]
    public class LangFile
    {
        public string FileName { get; set; }
        public List<LangGroup> Groups { get; set; }
        public LangFile() { }
        public LangFile(string FileName, List<LangGroup> Groups) { this.FileName = FileName; this.Groups = Groups; }

        public string Text(String GroupName, String LabelName)
        {
            try
            {
                return Groups.FirstOrDefault(_ => _.Name == GroupName).Labels.FirstOrDefault(_ => _.Name == LabelName).Text;
            }
            catch (Exception ex)
            {
                return "";
            }
        }
    }
}
