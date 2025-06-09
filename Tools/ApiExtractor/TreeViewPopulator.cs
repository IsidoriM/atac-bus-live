
using ApiExtractor;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ApiExtractor
{ 
    public static class TreeViewPopulator
    {
        public static void Fill(this TreeView treeView, List<DbAuthEntity> entita, ImageList imageList)
        {
            treeView.BeginUpdate();
            treeView.Nodes.Clear();
           // treeView.CheckBoxes = false;
            treeView.ImageList = imageList;

            int idProgressivo = 0;

            foreach (var entity in entita)
            {
                TreeNode entityNode = new TreeNode(entity.AuthEntityName)
                {
                    Name = $"node_{idProgressivo++}",
                    Tag = entity,
                    Checked = false,
                    ImageIndex = GetEntityIconIndex(entity.AuthEntityType),
                    SelectedImageIndex = GetEntityIconIndex(entity.AuthEntityType)
                };

                foreach (var function in entity.Functions)
                {
                    TreeNode functionNode = new TreeNode(function.AuthFunctionName)
                    {
                        Name = $"node_{idProgressivo++}",
                        Tag = function,
                        Checked = false,
                        ImageIndex = GetFunctionIconIndex(function.AuthFunctionType),
                        SelectedImageIndex = GetFunctionIconIndex(function.AuthFunctionType)
                    };

                    entityNode.Nodes.Add(functionNode);
                }

                treeView.Nodes.Add(entityNode);
            }

            if(treeView.Nodes.Count > 0)
            { 
                treeView.ExpandAll();
                treeView.SelectedNode = treeView.Nodes[0];
                treeView.SelectedNode.EnsureVisible(); // porta in alto
            }

            treeView.EndUpdate();
        }

        
        private static int GetEntityIconIndex(EntityType type)
        {
            switch (type)
            {
                case EntityType.CONTROLLER:
                    return 0;
                case EntityType.WEB_PAGE:
                    return 1;
                default:
                    return 0;
            }
        }

        
        private static int GetFunctionIconIndex(FunctionType type)
        {
            switch (type)
            {
                case FunctionType.API:
                    return 2;
                case FunctionType.PAGE_OBJECT:
                    return 3;
                default:
                    return 2;
            }
        }
    }
}
