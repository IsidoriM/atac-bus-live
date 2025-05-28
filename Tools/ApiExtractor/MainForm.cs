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
        bool checksUpdating = false;

        public MainForm()
        {
            InitializeComponent();
            treeAPI.DrawMode = TreeViewDrawMode.OwnerDrawText;
            treeAPI.DrawNode += TreeAPI_DrawNode;
            treeAPI.AfterCheck += TreeAPI_AfterCheck;

            treeWebPages.DrawMode = TreeViewDrawMode.OwnerDrawText;
            treeWebPages.DrawNode += TreeWebPages_DrawNode;
            treeWebPages.AfterCheck += TreeWebPages_AfterCheck;
            treeWebPages.MouseUp += TreeWebPages_MouseUp;
        }

        private void TreeWebPages_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                TreeNode node = treeWebPages.GetNodeAt(e.X, e.Y);

                if (node != null && node.Tag is DbAuthEntity)
                {
                    treeWebPages.SelectedNode = node;
                    menuWeb.Show(treeWebPages, e.Location);
                }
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

            var idem = e.Node;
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
            var tree = sender as TreeView;
            var item = e.Node.Tag;

            // Determina il colore del testo
            Color textColor = Color.Black;

            if (item is DbAuthFunction func)
                textColor = func.AuthFunctionID > 0 ? Color.Black : Color.LightGray;
            else if (item is DbAuthEntity ent)
                textColor = ent.AuthEntityID > 0 ? Color.Black : Color.LightGray;

            // Sfondo selezionato
            if ((e.State & TreeNodeStates.Selected) != 0)
            { 
                e.Graphics.FillRectangle(SystemBrushes.Highlight, e.Bounds);
                textColor = SystemColors.HighlightText;
            }
            else
                e.Graphics.FillRectangle(SystemBrushes.Window, e.Bounds);

            // Usa TextRenderer per disegnare correttamente il testo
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

            functions = db.Get<AuthFunctionData>(@"SELECT A.AuthFunctionID, A.AuthFunctionName, E.AuthEntityID, E.AuthEntityName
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

            SetGrant(function, enabled);
            GetDbData();
        }

        void AnalizeControllers()
        {
            DbAuthEntity e;
            List<string> files ;
            controllers = new List<Controller>();

            files = txtBridgeRoot.Text.GetControllerFiles();

            foreach (string f in files)
            {
                controllers.Add(new Controller(Path.GetFileName(f), f.ApiList(), true));
            }

            foreach(Controller c in controllers)
            {
                controllerEntities.Add(new DbAuthEntity(c, entities, functions));
            }

            UpdApiTree();
        }

        void AnalizeWebPages()
        {
            DbAuthEntity e;
            List<string> files ;
            webPages = new List<WebPage>();

            files = txtWebRoot.Text.GetAspxFiles();

            List<string> objList = lstWebFunctions.Items.Cast<string>().ToList();

            foreach (string f in files)
            {
                webPages.Add(new WebPage(Path.GetFileName(f), objList));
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
            string functionName = Interaction.InputBox("Inserisci il nome dell'azione", "", "");

            if (!string.IsNullOrWhiteSpace(functionName))
            {
                DbAuthEntity parent = (DbAuthEntity)treeWebPages.SelectedNode.Tag;
                DbAuthFunction function = new DbAuthFunction();
                
                function.AuthFunctionName = functionName;
                function.AuthFunctionTypeID = (int)FunctionType.WEB_OBJECT;

                UpdateFunction(parent, function, false);
            }
        }
    }
}
