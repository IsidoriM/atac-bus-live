using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using TreeView = System.Windows.Forms.TreeView;
using Microsoft.VisualBasic;

namespace ApiExtractor
{
    public partial class MainForm: Form
    {
        DB db = null;
        List<DbAuthTag> tags;
        List<WebPage> webPages;
        List<Controller> controllers;
        List<DbAuthFunction>functions = new List<DbAuthFunction>();
        List<DbAuthEntity> entities = new List<DbAuthEntity>();
        List<DbAuthEntity> controllerEntities = new List<DbAuthEntity>();
        List<DbAuthEntity> webPagesEntities = new List<DbAuthEntity>();
        List<AuthGrantTag> authGrantTags = new List<AuthGrantTag>();
        List<DbAuthEntityFunction> entityFunctions = new List<DbAuthEntityFunction>();
        bool checksUpdating = false;

        public MainForm()
        {
            InitializeComponent();
            treeAPI.DrawMode = TreeViewDrawMode.OwnerDrawText;
            treeAPI.DrawNode += TreeAPI_DrawNode;
            treeAPI.AfterCheck += TreeAPI_AfterCheck;
            treeAPI.MouseDown += TreeAPI_MouseDown;

            treeWebPages.DrawMode = TreeViewDrawMode.OwnerDrawText;
            treeWebPages.DrawNode += TreeWebPages_DrawNode;
            treeWebPages.AfterCheck += TreeWebPages_AfterCheck;
            treeWebPages.MouseDown += TreeWebPages_MouseDown;
        }

        private void TreeAPI_MouseDown(object sender, MouseEventArgs e)
        {
            TreeNode node;

            if (e.Button != MouseButtons.Right)
                return;
            
            node = treeAPI.GetNodeAt(e.X, e.Y);

            if (node is null)
                return;

            if (node.Tag is DbAuthEntity)
            {
                treeAPI.SelectedNode = node;
                treeAPI.Focus();
                menuEntity.Show(treeAPI, e.Location);
            }
             else if (node.Tag is DbAuthFunction)
            {
                treeAPI.SelectedNode = node;
                menuFunction.Show(treeAPI, e.Location);
            }
        }

        private void TreeWebPages_MouseDown(object sender, MouseEventArgs e)
        {
            TreeNode node;

            if (e.Button != MouseButtons.Right)
                return;

            node = treeWebPages.GetNodeAt(e.X, e.Y);

            if (node is null)
                return;

            if (node.Tag is DbAuthEntity)
            {
                treeWebPages.SelectedNode = node;
                menuEntity.Show(treeWebPages, e.Location);
            }
            else if (node.Tag is DbAuthFunction)
            {
                treeWebPages.SelectedNode = node;
                menuFunction.Show(treeWebPages, e.Location);
            }
        }

        private void TreeWebPages_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if(checksUpdating)
                return;

            if(e.Node.Tag is DbAuthFunction)
                UpdateFunction((DbAuthEntity)e.Node.Parent.Tag, (DbAuthFunction)e.Node.Tag, e.Node.Checked);
        }

        private void TreeAPI_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if(checksUpdating)
                return;

            if(e.Node.Tag is DbAuthFunction)
                UpdateFunction((DbAuthEntity)e.Node.Parent.Tag, (DbAuthFunction)e.Node.Tag, e.Node.Checked);
        }

        bool FunctionEnabled(int authTagID, int authFunctionID)
        {
            return authGrantTags.Count(_ => _.AuthTagID == authTagID && _.AuthFunctionID == authFunctionID) > 0;
        }
       
        private void UpdateTreeChecks(TreeView treeView)
        {
            TreeNode node;
            var queue = new Queue<TreeNode>();
            checksUpdating = true;

            foreach (TreeNode n in treeView.Nodes)
            {
                queue.Enqueue(n);
            }

            while (queue.Count > 0)
            {
                node = queue.Dequeue();

                if (node.Tag is DbAuthFunction)
                {
                    node.Checked = FunctionEnabled((int)lstTag.SelectedValue, ((DbAuthFunction)node.Tag).AuthFunctionID);
                }

                foreach (TreeNode child in node.Nodes)
                {
                    queue.Enqueue(child);
                }
            }

            checksUpdating = false;
        }

        private void DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            var item = e.Node.Tag;
            var tree = sender as TreeView;
            
            Color textColor = Color.Fuchsia;
            Color colorExists = Color.FromArgb(50,50,50);
            Color nullColor = Color.LightGray;
            Color colorAuthorized = Color.DarkCyan;

            if(e.Node.Checked)
                textColor = colorAuthorized;
            else if (item is DbAuthFunction func)
                textColor = func.AuthFunctionID > 0 ? colorExists : nullColor;
            else if (item is DbAuthEntity ent)
                textColor = ent.AuthEntityID > 0 ? colorExists : nullColor;

            // Sfondo selezionato
            if ((e.State & TreeNodeStates.Selected) != 0)
            { 
                e.Graphics.FillRectangle(SystemBrushes.Highlight, e.Bounds);
                textColor = SystemColors.HighlightText;
            }
            else
            { 
                e.Graphics.FillRectangle(SystemBrushes.Window, e.Bounds);
            }

            TextRenderer.DrawText(
                e.Graphics,
                e.Node.Text,
                tree.Font,
                e.Bounds,
                textColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left
            );

            e.DrawDefault = false;
        }

        private void TreeWebPages_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            DrawNode(sender, e);
        }

        private void TreeAPI_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
           DrawNode(sender, e);
        }

        void GetDbData()
        {
            if(db == null)
                db = new DB(txtDBConn.Text);

            tags = db.Get<DbAuthTag>("SELECT * FROM AuthTag ORDER BY AuthTagName");

            functions = db.Get<DbAuthFunction>(@"SELECT * FROM	AuthFunction");

            entityFunctions = db.Get<DbAuthEntityFunction>(@"SELECT A.AuthFunctionID, A.AuthFunctionName, A.AuthFunctionTypeID ,
                                                                    E.AuthEntityID, E.AuthEntityName, E.AuthEntityTypeID
                                                            FROM	AuthFunction A, AuthEntity E
                                                            WHERE	E.AuthEntityID = A.AuthEntityID");

            entities = db.Get<DbAuthEntity>("SELECT * FROM AuthEntity ORDER BY AuthEntityName");

            authGrantTags = db.Get<AuthGrantTag>("SELECT * FROM AuthGrantTag");
        }

        int AddEntity(DbAuthEntity entity)
        {
           return db.ExecAdd($@"INSERT INTO AuthEntity (AuthEntityName, AuthEntityTypeID)
                                   VALUES  ('{entity.AuthEntityName}', {entity.AuthEntityTypeID})");
        }

        int AddFunction(DbAuthFunction function)
        {
           return db.ExecAdd($@"INSERT INTO AuthFunction (AuthFunctionName, AuthEntityID, AuthFunctionTypeID)
                                   VALUES  ('{function.AuthFunctionName}', {function.AuthEntityID}, {function.AuthFunctionTypeID})");
        }

        int SetGrant(DbAuthFunction function, bool enabled)
        {
           int AuthTagGrantID;

           if(!enabled)
               AuthTagGrantID = db.ExecDel($@"DELETE FROM AuthGrantTag WHERE AuthFunctionID = {function.AuthFunctionID} AND AuthTagID = {lstTag.SelectedValue}", "AuthTagGrantID");
           else 
               AuthTagGrantID = db.ExecAdd($@"INSERT INTO AuthGrantTag (AuthFunctionID, AuthTagID) VALUES ({function.AuthFunctionID}, {lstTag.SelectedValue})");

           return AuthTagGrantID;
        }

        void UpdateFunction(DbAuthEntity parentEntity, DbAuthFunction function, bool enabled)
        {
            int entityID, functID;

            if(parentEntity.AuthEntityID < 1)
            {
                entityID = AddEntity(parentEntity);
                parentEntity.AuthEntityID = entityID;
                function.AuthEntityID = entityID;
            }

            if(function.AuthEntityID < 1)
                function.AuthEntityID = parentEntity.AuthEntityID;

            if(function.AuthFunctionID < 1)
            {
                functID = AddFunction(function);
                function.AuthFunctionID = functID;
            }

            treeAPI.Invalidate();
            treeWebPages.Invalidate();
            SetGrant(function, enabled);
            GetDbData();
        }

        void AnalizeControllers()
        {
            string name;
            DbAuthEntity e;
            List<string> files ;
            List<string> functStr;
            List<string> apiStr;
            Controller controller;
            controllers = new List<Controller>();
            files = txtBridgeRoot.Text.GetControllerFiles();

            // aggiungo entità e funzioni presenti nel db (perché non è detto che siano presenti nel filesystem)
            foreach (var entityName in entityFunctions.Where(_ => _.AuthEntityType == EntityType.CONTROLLER).Select(_ => _.AuthEntityName).Distinct())
            {
                functStr = entityFunctions.Where(_ => _.AuthEntityName == entityName).Select(_ => _.AuthFunctionName).ToList();
                controller = new Controller(entityName, functStr, true);
                controllers.Add(controller);
            }

            foreach (string f in files)
            {
                name = Path.GetFileName(f);
                apiStr = f.ApiList();
                controller = controllers.FirstOrDefault(_ => _.Name == name);

                if(controller is null)
                    controllers.Add(new Controller(name, apiStr, true));
                else
                    controller.Functions.AddRange(apiStr.Where(_ => !controller.Functions.Contains(_)));
            }

            foreach(Controller c in controllers)
            {
                controllerEntities.Add(new DbAuthEntity(c, entities, functions));
            }

            UpdApiTree();
        }

        void AnalizeWebPages()
        {
            string name;
            DbAuthEntity e;
            WebPage page;
            List<string> files;
            List<string> functStr;
            webPages = new List<WebPage>();
            webPagesEntities = new List<DbAuthEntity>();
            files = txtWebRoot.Text.GetAspxFiles();
            List<string> objList = lstWebFunctions.Items.Cast<string>().ToList();

            // aggiungo entità e funzioni presenti nel db (perché non è detto che siano presenti nel filesystem)
            foreach (var entityName in entityFunctions.Where(_ => _.AuthEntityType == EntityType.WEB_PAGE).Select(_ => _.AuthEntityName).Distinct())
            {
                functStr = entityFunctions.Where(_ => _.AuthEntityName == entityName).Select(_ => _.AuthFunctionName).ToList();
                functStr.AddRange(objList.Where(_ => !functStr.Contains(_)));
                page = new WebPage(entityName, functStr);
                webPages.Add(page);
            }

            foreach (string f in files)
            {
                name = Path.GetFileName(f);

                if(webPages.Count(_ => _.Name == name) == 0)
                    webPages.Add(new WebPage(name, objList));
            }

            foreach(WebPage p in webPages)
            {
                webPagesEntities.Add(new DbAuthEntity(p, entities, functions));
            }

            UpdWebTree();
        }

        private void txtReadFiles_Click(object sender, EventArgs e)
        {
            GetDbData();
            AnalizeControllers();
            AnalizeWebPages();
            lstTag.DataSource = tags;
        }

        void UpdApiTree()
        {
            treeAPI.Fill(controllerEntities, imageList1);
        }

        void UpdWebTree()
        {
            treeWebPages.Fill(webPagesEntities, imageList1);
        }

        private void btnDbConn_Click(object sender, EventArgs e)
        {
           
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void lstTag_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTreeChecks(treeAPI);
            UpdateTreeChecks(treeWebPages);
        }

        private void ADD_Click(object sender, EventArgs e)
        {
            DbAuthEntity parent;
            DbAuthFunction function;
            string functionName = Interaction.InputBox("Inserisci il nome dell'azione", "", "");

            if (!string.IsNullOrWhiteSpace(functionName))
            {
                parent = sender == treeWebPages ? (DbAuthEntity)treeWebPages.SelectedNode.Tag : (DbAuthEntity)treeAPI.SelectedNode.Tag ;
                function = new DbAuthFunction();
                
                function.AuthFunctionName = functionName;
                function.AuthFunctionTypeID = sender == treeWebPages ? (int)FunctionType.WEB_OBJECT : (int)FunctionType.WEB_API;

                UpdateFunction(parent, function, false);

                if(sender == treeWebPages)
                    AnalizeWebPages();
                else
                    AnalizeControllers();
            }
        }

        private void toolStripRename_Click(object sender, EventArgs e)
        {

        }

        private void toolStripDelFunction_Click(object sender, EventArgs e)
        {

        }
    }
}
