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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using System.Runtime.InteropServices;
using System.Xml.Linq;
using System.Windows.Forms.VisualStyles;


namespace ApiExtractor
{
    public partial class MainForm: Form
    {
        [DllImport("user32.dll")]
        static extern int GetScrollPos(IntPtr hWnd, int nBar);

        [DllImport("user32.dll")]
        static extern int SetScrollPos(IntPtr hWnd, int nBar, int nPos, bool bRedraw);

        [DllImport("user32.dll")]
        static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        const int SB_VERT = 1;
        const int WM_VSCROLL = 0x0115;
        const int SB_THUMBPOSITION = 4;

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
        List<PageAction> pageActions = new List<PageAction>();
        bool checksUpdating = false;
        bool mouseOnTreeAPI = false;
        string filterController = "", filterPage = "";
        DbAuthTag srcItem, dstItem;
        bool copyTagAuthMode = false;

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

            btnReadFiles.FlatAppearance.BorderSize = 0;
            btnReadFiles.UseVisualStyleBackColor = false;

            pageActions.Add(new PageAction(1, "btnNew"));
            pageActions.Add(new PageAction(2, "btnConfirm"));
            pageActions.Add(new PageAction(3, "btnDelete"));
            pageActions.Add(new PageAction(4, "VIEW_LINK"));

            lstWebFunctions.DataSource = pageActions;
        }


        int GetTreeScrollPosition(TreeView tree)
        {
            return GetScrollPos(tree.Handle, SB_VERT);
        }

        void SetTreeScrollPosition(TreeView tree, int position)
        {
            SetScrollPos(tree.Handle, SB_VERT, position, true);
            SendMessage(tree.Handle, WM_VSCROLL, (IntPtr)(SB_THUMBPOSITION + 0x10000 * position), IntPtr.Zero);
        }

        private void TreeAPI_MouseDown(object sender, MouseEventArgs e)
        {
            TreeNode node = treeAPI.GetNodeAt(e.X, e.Y);

            if (node is null)
                return;

            if (e.Button != MouseButtons.Right)
            { 
                treeAPI.SelectedNode = node;
                DrawChecked(treeAPI, node, e);
                UpdateScrollMap(treeAPI);
                return;
            }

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

        void DrawChecked(TreeView tree, TreeNode node, MouseEventArgs e)
        {
            if (node.Level > 0)
            {
                int xOffset = node.Bounds.Left;

                if (node.Nodes.Count > 0)
                    xOffset += 13;

                if (tree.ImageList != null)
                    xOffset += tree.ImageList.ImageSize.Width + 4;

                Rectangle checkboxRect = new Rectangle(
                    xOffset,
                    node.Bounds.Top + (node.Bounds.Height - 16) / 2,
                    16,
                    16
                );

                if (checkboxRect.Contains(e.Location))
                {
                    node.Checked = !node.Checked;
                    return; // evita che il nodo venga espanso/collassato
                }
            }

            if (node.Nodes.Count > 0)
            {
                int expanderSize = 9;
                int expanderX = node.Bounds.Left - tree.Indent;
                int expanderY = node.Bounds.Top + (node.Bounds.Height - expanderSize) / 2;
                Rectangle expanderRect = new Rectangle(expanderX, expanderY, expanderSize, expanderSize);

                if (expanderRect.Contains(e.Location))
                {
                    node.Toggle();
                    tree.Invalidate();
                }
            }
        }

        private void TreeWebPages_MouseDown(object sender, MouseEventArgs e)
        {
            TreeNode node = treeWebPages.GetNodeAt(e.X, e.Y);

            if (node is null)
                return;

            if (e.Button != MouseButtons.Right)
            { 
                treeWebPages.SelectedNode = node;
                DrawChecked(treeWebPages, node, e);
                UpdateScrollMap(treeWebPages);
                return;
            }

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

            UpdateScrollMap(treeView);

            checksUpdating = false;
        }

        private void UpdateScrollMap(TreeView treeView)
        {
            Panel pnl = treeView.Name == "treeAPI" ? pnlAPI : pnlWebPages;
            Bitmap bmp = new Bitmap(pnl.Width, pnl.Height);

            bool hasChecked = false;

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Gray);

                var allNodes = GetAllNodes(treeView.Nodes).ToList();
                int totalNodes = allNodes.Count;

                for (int i = 0; i < totalNodes; i++)
                {
                    TreeNode node = allNodes[i];
                    if (node.Checked)
                    {
                        hasChecked = true;

                        float yRatio = (float)i / totalNodes;
                        int y = (int)(yRatio * pnl.Height);

                        g.DrawLine(Pens.Cyan, 2, y, pnl.Width - 3, y);
                    }
                }
            }

            pnl.BackgroundImage = bmp;
            pnl.Visible = hasChecked; // Nasconde il pannello se non ci sono nodi checked
        }

        private IEnumerable<TreeNode> GetAllNodes(TreeNodeCollection nodes)
        {
            foreach (TreeNode node in nodes)
            {
                yield return node;
                foreach (TreeNode child in GetAllNodes(node.Nodes))
                    yield return child;
            }
        }

        private void DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            var tree = sender as TreeView;
            tree.FullRowSelect = true;
    
            var item = e.Node.Tag;
            bool isSelected = (e.State & TreeNodeStates.Selected) != 0;
            bool isFocused = tree.Focused;

            // Area completa della riga
            Rectangle fullRowRect = new Rectangle(
                0, 
                e.Bounds.Y, 
                tree.ClientSize.Width, 
                e.Bounds.Height
            );

            // Disegna lo sfondo
            if (isSelected)
            {
                Color bgColor = isFocused ? SystemColors.Highlight : SystemColors.Control;
                using (Brush bgBrush = new SolidBrush(bgColor))
                {
                    e.Graphics.FillRectangle(bgBrush, fullRowRect);
                }
            }
            else
            {
                using (Brush bgBrush = new SolidBrush(tree.BackColor))
                {
                    e.Graphics.FillRectangle(bgBrush, fullRowRect);
                }
            }

            // Determina il colore del testo
            Color textColor = Color.Fuchsia;
            Color colorExists = Color.FromArgb(50, 50, 50);
            Color nullColor = Color.LightGray;
            Color colorAuthorized = Color.DarkCyan;

            if(e.Node.FullPath.Contains("AccessControlArea.aspx\\btnNew") && !e.Node.Checked)
                ;

            if (e.Node.Checked)
                textColor = colorAuthorized;
            else if (item is DbAuthFunction func)
                textColor = func.AuthFunctionID > 0 ? colorExists : nullColor;
            else if (item is DbAuthEntity ent)
                textColor = ent.AuthEntityID > 0 ? colorExists : nullColor;

            if (isSelected)
            {
                textColor = isFocused ? SystemColors.HighlightText : SystemColors.ControlText;
            }

            int xOffset = e.Bounds.X;

            // 1. DISEGNA IL SEGNO DI ESPANSIONE NATIVO
            int expanderOffset = 0;
            if (e.Node.Nodes.Count > 0)
            {
                // Calcola la posizione corretta per il segno di espansione
                int expanderSize = 9;
                int expanderY = e.Bounds.Y + (e.Bounds.Height - expanderSize) / 2;
                Rectangle expanderRect = new Rectangle(xOffset, expanderY, expanderSize, expanderSize);
        
                // Usa il renderer nativo di Windows
                if (Application.RenderWithVisualStyles)
                {
                    VisualStyleRenderer renderer = new VisualStyleRenderer(
                        e.Node.IsExpanded ? 
                            VisualStyleElement.TreeView.Glyph.Opened : 
                            VisualStyleElement.TreeView.Glyph.Closed);
            
                    renderer.DrawBackground(e.Graphics, expanderRect);
                }
                else
                {
                    // Fallback per quando gli stili visivi non sono abilitati
                   // ControlPaint.DrawPlusMinus(e.Graphics, expanderRect, !e.Node.IsExpanded, ButtonState.Normal);
                }
        
                expanderOffset = expanderSize + 4; // Spaziatura dopo il segno
            }
            xOffset += expanderOffset;

            // 2. DISEGNA L'IMMAGINE DEL NODO
            int imageOffset = 0;
            if (tree.ImageList != null)
            {
                int imageIndex = e.Node.ImageIndex;
                string imageKey = e.Node.ImageKey;
        
                Image nodeImage = null;
        
                if (!string.IsNullOrEmpty(imageKey))
                    nodeImage = tree.ImageList.Images[imageKey];
                else if (imageIndex >= 0 && imageIndex < tree.ImageList.Images.Count)
                    nodeImage = tree.ImageList.Images[imageIndex];
        
                if (nodeImage != null)
                {
                    int imageY = e.Bounds.Y + (e.Bounds.Height - nodeImage.Height) / 2;
                    e.Graphics.DrawImage(nodeImage, xOffset, imageY);
                    imageOffset = nodeImage.Width + 4; // Spaziatura dopo l'immagine
                }
            }
            xOffset += imageOffset;

            // 3. DISEGNA LA CHECKBOX (solo per nodi figli)
            if (e.Node.Level > 0)
            {
                int checkboxWidth = 16;
                int checkboxHeight = 16;
                Point checkboxLocation = new Point(
                    xOffset, 
                    e.Bounds.Y + (e.Bounds.Height - checkboxHeight) / 2
                );
        
                CheckBoxState state = e.Node.Checked 
                    ? CheckBoxState.CheckedNormal 
                    : CheckBoxState.UncheckedNormal;
            
                CheckBoxRenderer.DrawCheckBox(e.Graphics, checkboxLocation, state);
                xOffset += checkboxWidth + 4; // Spaziatura dopo la checkbox
            }

            // 4. DISEGNA IL TESTO
            Rectangle textRect = new Rectangle(
                xOffset,
                e.Bounds.Y,
                tree.ClientSize.Width - xOffset,
                e.Bounds.Height
            );

            TextRenderer.DrawText(
                e.Graphics,
                e.Node.Text,
                tree.Font,
                textRect,
                textColor,
                TextFormatFlags.Left | 
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPrefix
            );

            e.DrawDefault = false;
        }

        // Gestore per l'evento MouseDown
        private void treeView1_MouseDown(object sender, MouseEventArgs e)
        {
            TreeView tree = (TreeView)sender;
    
            // Ottieni il nodo cliccato
            TreeNode clickedNode = tree.GetNodeAt(e.Location);
    
            if (clickedNode != null && clickedNode.Nodes.Count > 0)
            {
                // Calcola l'area del segno di espansione
                int expanderSize = 9;
                int expanderX = clickedNode.Bounds.Left - tree.Indent;
                int expanderY = clickedNode.Bounds.Top + (clickedNode.Bounds.Height - expanderSize) / 2;
                Rectangle expanderRect = new Rectangle(expanderX, expanderY, expanderSize, expanderSize);
        
                // Controlla se il click è avvenuto sul segno di espansione
                if (expanderRect.Contains(e.Location))
                {
                    clickedNode.Toggle();
                    tree.Invalidate();
                }
            }
        }

        //versione senza il +
        //private void DrawNode(object sender, DrawTreeNodeEventArgs e)
        //{
        //    var tree = sender as TreeView;
        //    tree.FullRowSelect = true;
    
        //    var item = e.Node.Tag;
        //    bool isSelected = (e.State & TreeNodeStates.Selected) != 0;

        //    // Area completa della riga
        //    Rectangle fullRowRect = new Rectangle(
        //        0, 
        //        e.Bounds.Y, 
        //        tree.ClientSize.Width, 
        //        e.Bounds.Height
        //    );

        //    // Disegna lo sfondo
        //    if (isSelected)
        //    {
        //        Color bgColor = tree.Focused ? SystemColors.Highlight : SystemColors.Control;
        //        using (Brush bgBrush = new SolidBrush(bgColor))
        //        {
        //            e.Graphics.FillRectangle(bgBrush, fullRowRect);
        //        }
        //    }
        //    else
        //    {
        //        using (Brush bgBrush = new SolidBrush(tree.BackColor))
        //        {
        //            e.Graphics.FillRectangle(bgBrush, fullRowRect);
        //        }
        //    }

        //    // Determina il colore del testo
        //    Color textColor = Color.Fuchsia;
        //    Color colorExists = Color.FromArgb(50, 50, 50);
        //    Color nullColor = Color.LightGray;
        //    Color colorAuthorized = Color.DarkCyan;

        //    if (e.Node.Checked)
        //        textColor = colorAuthorized;
        //    else if (item is DbAuthFunction func)
        //        textColor = func.AuthFunctionID > 0 ? colorExists : nullColor;
        //    else if (item is DbAuthEntity ent)
        //        textColor = ent.AuthEntityID > 0 ? colorExists : nullColor;

        //    if (isSelected)
        //    {
        //        textColor = tree.Focused ? SystemColors.HighlightText : SystemColors.ControlText;
        //    }

        //    int xOffset = e.Bounds.X;

        //    // 1. DISEGNA L'IMMAGINE DEL NODO
        //    int imageOffset = 0;
        //    if (tree.ImageList != null)
        //    {
        //        int imageIndex = e.Node.ImageIndex;
        //        string imageKey = e.Node.ImageKey;
        
        //        Image nodeImage = null;
        
        //        if (!string.IsNullOrEmpty(imageKey))
        //            nodeImage = tree.ImageList.Images[imageKey];
        //        else if (imageIndex >= 0 && imageIndex < tree.ImageList.Images.Count)
        //            nodeImage = tree.ImageList.Images[imageIndex];
        
        //        if (nodeImage != null)
        //        {
        //            int imageY = e.Bounds.Y + (e.Bounds.Height - nodeImage.Height) / 2;
        //            e.Graphics.DrawImage(nodeImage, xOffset, imageY);
        //            imageOffset = nodeImage.Width + 4; // Spaziatura dopo l'immagine
        //        }
        //    }
        //    xOffset += imageOffset;

        //    // 2. DISEGNA LA CHECKBOX (solo per nodi figli)
        //    if (e.Node.Level > 0)
        //    {
        //        int checkboxWidth = 16;
        //        int checkboxHeight = 16;
        //        Point checkboxLocation = new Point(
        //            xOffset, 
        //            e.Bounds.Y + (e.Bounds.Height - checkboxHeight) / 2
        //        );
        
        //        CheckBoxState state = e.Node.Checked 
        //            ? CheckBoxState.CheckedNormal 
        //            : CheckBoxState.UncheckedNormal;
            
        //        CheckBoxRenderer.DrawCheckBox(e.Graphics, checkboxLocation, state);
        //        xOffset += checkboxWidth + 4; // Spaziatura dopo la checkbox
        //    }

        //    // 3. DISEGNA IL TESTO
        //    Rectangle textRect = new Rectangle(
        //        xOffset,
        //        e.Bounds.Y,
        //        tree.ClientSize.Width - xOffset,
        //        e.Bounds.Height
        //    );

        //    TextRenderer.DrawText(
        //        e.Graphics,
        //        e.Node.Text,
        //        tree.Font,
        //        textRect,
        //        textColor,
        //        TextFormatFlags.Left | 
        //        TextFormatFlags.VerticalCenter |
        //        TextFormatFlags.NoPrefix
        //    );

        //    e.DrawDefault = false;
        //}

        //private void DrawNode(object sender, DrawTreeNodeEventArgs e)
        //{
        //    var tree = sender as TreeView;
        //    var item = e.Node.Tag;

        //    Color textColor = Color.Fuchsia;
        //    Color colorExists = Color.FromArgb(50, 50, 50);
        //    Color nullColor = Color.LightGray;
        //    Color colorAuthorized = Color.DarkCyan;

        //    if (e.Node.Checked)
        //        textColor = colorAuthorized;
        //    else if (item is DbAuthFunction func)
        //        textColor = func.AuthFunctionID > 0 ? colorExists : nullColor;
        //    else if (item is DbAuthEntity ent)
        //        textColor = ent.AuthEntityID > 0 ? colorExists : nullColor;

        //    int checkboxWidth = 16;
        //    int spacing = 4;
        //    int xOffset = e.Bounds.X;

        //    if (e.Node.Level > 0)
        //    {
        //        Point checkboxLocation = new Point(xOffset, e.Bounds.Y + (e.Bounds.Height - checkboxWidth) / 2);
        //        CheckBoxState state = e.Node.Checked ? CheckBoxState.CheckedNormal : CheckBoxState.UncheckedNormal;
        //        CheckBoxRenderer.DrawCheckBox(e.Graphics, checkboxLocation, state);
        //        xOffset += checkboxWidth + spacing;
        //    }

        //    SizeF textSize = e.Graphics.MeasureString(e.Node.Text, tree.Font);
        //    Rectangle textBounds = new Rectangle(
        //     xOffset,
        //     e.Bounds.Y + (e.Bounds.Height - (int)textSize.Height) / 2,
        //     (int)textSize.Width,
        //     (int)textSize.Height
        //    );

        //    if ((e.State & TreeNodeStates.Selected) != 0)
        //    {
        //        textColor = SystemColors.HighlightText;
        //    }

        //    TextRenderer.DrawText(
        //        e.Graphics,
        //        e.Node.Text,
        //        tree.Font,
        //        textBounds,
        //        textColor,
        //        TextFormatFlags.Left | TextFormatFlags.VerticalCenter
        //    );

        //    e.DrawDefault = false;
        //}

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
            { 
                db = new DB(txtDBConn.Text);

                if(!db.Online)
                {
                    db = null;
                    MessageBox.Show($"Impossibile collegarsi al database.", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            tags = db.Get<DbAuthTag>("SELECT * FROM AuthTag ORDER BY AuthTagName");

            functions = db.Get<DbAuthFunction>(@"SELECT * FROM AuthFunction");

            entityFunctions = db.Get<DbAuthEntityFunction>(@"SELECT E.AuthEntityID, E.AuthEntityName, E.AuthEntityTypeID,
                                                                    A.AuthFunctionID, A.AuthFunctionName, A.AuthFunctionTypeID 
                                                            FROM	AuthEntity E LEFT JOIN AuthFunction A ON A.AuthEntityID = E.AuthEntityID");

            entities = db.Get<DbAuthEntity>("SELECT * FROM AuthEntity ORDER BY AuthEntityName");

            authGrantTags = db.Get<AuthGrantTag>("SELECT * FROM AuthGrantTag");
        }

        int AddEntity(DbAuthEntity entity)
        {
           return db.ExecAdd($@"INSERT INTO AuthEntity (AuthEntityName, AuthEntityTypeID)
                            VALUES  ('{entity.AuthEntityName}', {entity.AuthEntityTypeID})");
        }

        int AddTag(DbAuthTag tag)
        {
           return db.ExecAdd($@"INSERT INTO AuthTag (AuthTagName) VALUES ('{tag.AuthTagName}')");
        }

        void UpdTag(DbAuthTag Tag)
        {
           db.Exec($@"UPDATE AuthTag SET AuthTagName = '{Tag.AuthTagName}' WHERE AuthTagID={Tag.AuthTagID}");
        }

        int DelTag(DbAuthTag Tag)
        {
           return db.ExecDel($@"DELETE FROM AuthTag WHERE AuthTagID = {Tag.AuthTagID}", "AuthTagID");
        }

        void UpdEntity(DbAuthEntity entity)
        {
           db.Exec($@"UPDATE AuthEntity SET AuthEntityName = '{entity.AuthEntityName}' WHERE AuthEntityID={entity.AuthEntityID}");
        }

        void RenFunction(DbAuthFunction Function)
        {
           db.Exec($@"UPDATE AuthFunction SET AuthFunctionName = '{Function.AuthFunctionName}' WHERE AuthFunctionID={Function.AuthFunctionID}");
        }

        int AddFunction(DbAuthFunction function)
        {
           return db.ExecAdd($@"INSERT INTO AuthFunction (AuthFunctionName, AuthEntityID, AuthFunctionTypeID)
                            VALUES  ('{function.AuthFunctionName}', {function.AuthEntityID}, {function.AuthFunctionTypeID})");
        }

        int DelFunction(DbAuthFunction function)
        {
           return db.ExecDel($@"DELETE FROM AuthFunction WHERE AuthFunctionID = {function.AuthFunctionID}", "AuthFunctionID");
        }

        int DelTagGrant(DbAuthTag tag)
        {
           return db.ExecDel($@"DELETE FROM AuthGrantTag WHERE AuthTagID = {tag.AuthTagID}", "AuthTagGrantID");
        }

        int DelGrantEntity(DbAuthEntity entity)
        {
           return db.ExecDel($@"DELETE FROM AuthGrantTag WHERE AuthFunctionID IN
                                (SELECT AuthFunctionID FROM AuthFunction WHERE AuthEntityID = {entity.AuthEntityID})", "AuthFunctionID");
        }

        int DelFunctionsEntity(DbAuthEntity entity)
        {
           return db.ExecDel($@"DELETE FROM AuthFunction WHERE AuthEntityID = {entity.AuthEntityID}", "AuthFunctionID");
        }

        int DelEntity(DbAuthEntity entity)
        {
           return db.ExecDel($@"DELETE FROM AuthEntity WHERE AuthEntityID = {entity.AuthEntityID}", "AuthEntityID");
        }

        int DelFunctionGrants(DbAuthFunction function)
        {
           return db.ExecDel($@"DELETE FROM AuthGrantTag WHERE AuthFunctionID = {function.AuthFunctionID}", "AuthTagGrantID");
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

        void CopyGrantsTag(int SrcTagID, int DstTagID, int FunctionType1, int FunctionType2)
        {
            db.Exec($@" INSERT INTO AuthGrantTag(AuthFunctionID, AuthTagID)
                        SELECT	F.AuthFunctionID, {DstTagID}
                        FROM	AuthGrantTag T, AuthFunction F 
                        WHERE	T.AuthTagID = {SrcTagID}
                                AND F.AuthFunctionID = T.AuthFunctionID
		                        AND (({FunctionType1} = 0 OR F.AuthFunctionTypeID = {FunctionType1}) OR ({FunctionType2} = 0 OR F.AuthFunctionTypeID = {FunctionType2}))");
        }

        void RemoveGrantsTag(int TagID, int FunctionType1, int FunctionType2)
        {
            db.Exec($@" DELETE T
                        FROM AuthGrantTag T
                        JOIN AuthFunction F ON F.AuthFunctionID = T.AuthFunctionID
                        WHERE T.AuthTagID = {TagID}
                          AND (
                                ({FunctionType1} = 0 OR F.AuthFunctionTypeID = {FunctionType1})
                             OR ({FunctionType2} = 0 OR F.AuthFunctionTypeID = {FunctionType2})
                          );
                        ");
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
            treeAPI.Invalidate();
            treeWebPages.Invalidate();
        }

        void RenameFunction(DbAuthFunction function)
        {
            RenFunction(function);
            GetDbData();
            treeAPI.Invalidate();
            treeWebPages.Invalidate();
        }

        void UpdateEntity(DbAuthEntity entity)
        {
            int entityID;

            if(entity.AuthEntityID < 1)
            {
                entityID = AddEntity(entity);
            }
            else
            {
                entity.AuthEntityName = entity.AuthEntityName;
                UpdEntity(entity);
            }

            GetDbData();
            treeAPI.Invalidate();
            treeWebPages.Invalidate();
        }

        bool DeleteFunction(DbAuthFunction function)
        {
            bool ret = false;
            DelFunctionGrants(function);
            ret = DelFunction(function) > 0;

            GetDbData();
            treeAPI.Invalidate();
            treeWebPages.Invalidate();
            return ret;
        }

        bool DeleteEntity(DbAuthEntity entity)
        {
            bool ret = false;
            DelGrantEntity(entity);
            DelFunctionsEntity(entity);
            ret = DelEntity(entity) > 0;

            GetDbData();
            treeAPI.Invalidate();
            treeWebPages.Invalidate();
            return ret;
        }

        void AnalizeControllers()
        {
            string name;
            DbAuthEntity e;
            List<string> files ;
            List<string> functStr;
            List<string> apiStr;
            Controller controller, dbController;
            List<Controller> dbControllers = new List<Controller>();
            controllers = new List<Controller>();
            controllerEntities = new List<DbAuthEntity>();
            files = txtBridgeRoot.Text.GetControllerFiles();

            // aggiungo entità e funzioni presenti nel db (perché non è detto che siano presenti nel filesystem)
            foreach (var entityName in entityFunctions.Where(_ => _.AuthEntityType == EntityType.CONTROLLER).Select(_ => _.AuthEntityName).Distinct())
            {
                functStr = entityFunctions.Where(_ => _.AuthEntityName == entityName && _.AuthFunctionName != null).Select(_ => _.AuthFunctionName).ToList();
                dbController = new Controller(entityName, functStr, false);
                dbControllers.Add(dbController);
            }

            foreach (string f in files)
            {
                name = Path.GetFileName(f);
                apiStr = f.ApiList();
                dbController = dbControllers.FirstOrDefault(_ => _.Name == name);
                controller = new Controller(name, apiStr, true);

                if(dbController != null)
                    controller.Functions.AddRange(dbController.Functions.Where(_ => !controller.Functions.Contains(_)));

                controllers.Add(controller);
            }

            var mancanti = dbControllers.Where(c1 => !controllers.Any(c2 => c2.Name == c1.Name)).ToList();
            controllers.AddRange(mancanti);

            foreach(Controller c in controllers)
            {
                if(filterController.Length > 0 && !c.Name.ToUpper().Contains(filterController))
                    continue;

                controllerEntities.Add(new DbAuthEntity(c, entities, functions));
            }

            controllerEntities = controllerEntities.OrderBy(_ => _.AuthEntityName).ToList();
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
            List<string> objList = lstWebFunctions.Items.Cast<PageAction>().Select(_ => _.PageActionName).ToList();

            // aggiungo entità e funzioni presenti nel db (perché non è detto che siano presenti nel filesystem)
            foreach (var entityName in entityFunctions.Where(_ => _.AuthEntityType == EntityType.WEB_PAGE).Select(_ => _.AuthEntityName).Distinct())
            {
                functStr = entityFunctions.Where(_ => _.AuthEntityName == entityName && _.AuthFunctionName != null).Select(_ => _.AuthFunctionName).ToList();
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
                if(filterPage.Length > 0 && !p.Name.ToUpper().Contains(filterPage))
                    continue;

                webPagesEntities.Add(new DbAuthEntity(p, entities, functions));
            }

            webPagesEntities = webPagesEntities.OrderBy(_ => _.AuthEntityName).ToList();
            UpdWebTree();
        }

        private void txtReadFiles_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            GetDbData();

            if(db == null || !db.Online)
            {
                Cursor.Current = Cursors.Default;
                return;
            }

            AnalizeControllers();
            AnalizeWebPages();
            lstTag.DataSource = tags;
            Cursor.Current = Cursors.Default;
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
            int funcType1, funcType2;

            if(copyTagAuthMode)
            {
                copyTagAuthMode = false;
                dstItem = (DbAuthTag)lstTag.SelectedItem;
                var res = FunctionTypeSelector.Show("Seleziona le tipologie autorizzative da copiare");

                if (res.HasValue)
                { 
                    funcType1 = res.Value.controllers ? 1 : 0;
                    funcType2 = res.Value.webPages ? 2 : 0;

                    Console.WriteLine($"Controllers: {res.Value.controllers}, WebPages: {res.Value.webPages}");
                    CopyGrantsTag(srcItem.AuthTagID, dstItem.AuthTagID, funcType1, funcType2);

                    GetDbData();

                    if(res.Value.controllers)
                        RedrawTreeAfterUpdate(treeAPI);

                    if(res.Value.webPages)
                        RedrawTreeAfterUpdate(treeWebPages);

                    return;
                }
                else
                {
                    MessageBox.Show("Copia annullata.", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            else
            {
                srcItem = (DbAuthTag)lstTag.SelectedItem;
            }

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
                parent = mouseOnTreeAPI ? (DbAuthEntity)treeAPI.SelectedNode.Tag : (DbAuthEntity)treeWebPages.SelectedNode.Tag ;
                function = new DbAuthFunction();
                
                function.AuthFunctionName = functionName;
                function.AuthFunctionTypeID = mouseOnTreeAPI ? (int)FunctionType.API : (int)FunctionType.PAGE_OBJECT;

                UpdateFunction(parent, function, false);

                if(mouseOnTreeAPI)
                    RedrawTreeAfterUpdate(treeAPI);
                else
                    RedrawTreeAfterUpdate(treeWebPages);
            }
        }

        void RedrawTreeAfterUpdate(TreeView tree)
        {
            int scrollPos = GetTreeScrollPosition(tree);
            tree.Visible = false;

            if(tree.Name == "treeAPI")
                AnalizeControllers();
            else
                AnalizeWebPages();

            SetTreeScrollPosition(tree, scrollPos);
            tree.SelectedNode = null;
            tree.Visible = true;

            UpdateTreeChecks(tree);
            UpdateScrollMap(tree);
        }

        private void toolStripDelFunction_Click(object sender, EventArgs e)
        {
            DbAuthFunction function;
            ToolStripItem item = (ToolStripItem)sender;
            function = mouseOnTreeAPI ? (DbAuthFunction)treeAPI.SelectedNode.Tag : (DbAuthFunction)treeWebPages.SelectedNode.Tag;

            if(function.AuthEntityID < 1)
            {
                MessageBox.Show("ERRORE: AuthEntityID non valido", "Conferma", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           else if(function.AuthFunctionID < 1)
            {
                MessageBox.Show("L'elemento non sembra essere presente nel database.", "Conferma", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Con l'eliminazione dell'elemento dal database verranno rimossi anche tutti" +
                                                    "gli eventuali autorizzativi ad esso assegnati. Continuare?", "Conferma", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            if(!DeleteFunction(function))
                MessageBox.Show("ERRORE: Impossibile eliminare l'elemento", "Conferma", MessageBoxButtons.OK, MessageBoxIcon.Error);

            function.AuthFunctionID = -1;

            if(mouseOnTreeAPI)
                RedrawTreeAfterUpdate(treeAPI);
            else
                RedrawTreeAfterUpdate(treeWebPages);
        }

        private void treeAPI_MouseEnter(object sender, EventArgs e)
        {
            mouseOnTreeAPI = true;
        }

        private void treeWebPages_MouseEnter(object sender, EventArgs e)
        {
            mouseOnTreeAPI = false;
        }

        void AddEntity()
        {
            DbAuthEntity entity;
            string entityName = Interaction.InputBox("Inserisci il nome dell'entità da aggiungere", "", "");

            if (!string.IsNullOrWhiteSpace(entityName))
            {
                if(entities.FirstOrDefault(_ => _.AuthEntityName == entityName) != null)
                {
                    MessageBox.Show("Esiste già un'altra entità (controller o pagina web) con lo stesso nome.", "Conferma", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                entity = new DbAuthEntity();
                
                entity.AuthEntityName = entityName;
                entity.AuthEntityTypeID = mouseOnTreeAPI ? (int)EntityType.CONTROLLER : (int)EntityType.WEB_PAGE;

                UpdateEntity(entity);

                if(mouseOnTreeAPI)
                    RedrawTreeAfterUpdate(treeAPI);
                else
                    RedrawTreeAfterUpdate(treeWebPages);
            }
        }

        void UpdEntity()
        {
            DbAuthEntity entity;

            if(mouseOnTreeAPI)
                entity = (DbAuthEntity)treeAPI.SelectedNode.Tag;
            else
                entity = (DbAuthEntity)treeWebPages.SelectedNode.Tag;

            string entityName = Interaction.InputBox("Inserisci il nuovo nome", "", entity.AuthEntityName);

            if (!string.IsNullOrWhiteSpace(entityName))
            {
                if(entities.FirstOrDefault(_ => _.AuthEntityName == entityName) != null)
                {
                    MessageBox.Show("Esiste già un'altra entità (controller o pagina web) con lo stesso nome.", "Conferma", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                entity.AuthEntityName = entityName;
                entity.AuthEntityTypeID = mouseOnTreeAPI ? (int)EntityType.CONTROLLER : (int)EntityType.WEB_PAGE;

                UpdateEntity(entity);

                if(mouseOnTreeAPI)
                    RedrawTreeAfterUpdate(treeAPI);
                else
                    RedrawTreeAfterUpdate(treeWebPages);
            }
        }

        void UpdFunction()
        {
            DbAuthFunction entity;

            if(mouseOnTreeAPI)
                entity = (DbAuthFunction)treeAPI.SelectedNode.Tag;
            else
                entity = (DbAuthFunction)treeWebPages.SelectedNode.Tag;

            string functionName = Interaction.InputBox("Inserisci il nuovo nome", "", entity.AuthFunctionName);

            if (!string.IsNullOrWhiteSpace(functionName))
            {
                entity.AuthFunctionName = functionName;
                entity.AuthFunctionTypeID = mouseOnTreeAPI ? (int)FunctionType.API : (int)FunctionType.PAGE_OBJECT;

                RenameFunction(entity);

                if(mouseOnTreeAPI)
                    RedrawTreeAfterUpdate(treeAPI);
                else
                    RedrawTreeAfterUpdate(treeWebPages);
            }
        }

        void DelEntity()
        {
            DbAuthEntity entity;
            entity = mouseOnTreeAPI ? (DbAuthEntity)treeAPI.SelectedNode.Tag : (DbAuthEntity)treeWebPages.SelectedNode.Tag;

            if(entity.AuthEntityID < 1)
            {
                MessageBox.Show("L'elemento non sembra essere presente nel database.", "Conferma", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Con l'eliminazione dell'elemento dal database verranno rimossi anche tutti i figli e " +
                                                  "gli eventuali autorizzativi ad esso assegnati. Continuare?", "Conferma", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            if(!DeleteEntity(entity))
                MessageBox.Show("ERRORE: Impossibile eliminare l'elemento", "Conferma", MessageBoxButtons.OK, MessageBoxIcon.Error);

            entity.AuthEntityID = -1;

            if(mouseOnTreeAPI)
                RedrawTreeAfterUpdate(treeAPI);
            else
                RedrawTreeAfterUpdate(treeWebPages);
        }

        private void label1_Click(object sender, EventArgs e)
        {
           AddEntity();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            AddEntity();
        }

        private void eliminaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DelEntity();
        }

        private void rinominaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdEntity();
        }

        private void toolStripRename_Click(object sender, EventArgs e)
        {
            UpdFunction();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            DbAuthTag tag;
            string tagName = Interaction.InputBox("Inserisci il nome del tag da aggiungere", "", "");

            if (!string.IsNullOrWhiteSpace(tagName))
            {
                if(tags.FirstOrDefault(_ => _.AuthTagName == tagName) != null)
                {
                    MessageBox.Show("Esiste già un altro tag con lo stesso nome.", "Conferma", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                tag = new DbAuthTag();
                tag.AuthTagName = tagName;

                AddTag(tag);
                GetDbData();
                lstTag.DataSource = tags;
            }
        }

        private void toolStripTagDel_Click(object sender, EventArgs e)
        {
            DbAuthTag Tag = (DbAuthTag)lstTag.SelectedItem;

            if(Tag.AuthTagID < 1)
            {
                MessageBox.Show("L'elemento non sembra essere presente nel database.", "Conferma", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Con l'eliminazione dell'elemento dal database verranno rimossi anche tutti gli eventuali " + 
                                                "autorizzativi ad esso assegnati. Continuare?", "Conferma", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            DelTagGrant(Tag);

            if(DelTag(Tag) < 1)
                MessageBox.Show("ERRORE: Impossibile eliminare l'elemento", "Conferma", MessageBoxButtons.OK, MessageBoxIcon.Error);

            GetDbData();
            lstTag.DataSource = tags;
        }

        private void toolStripRenTag_Click(object sender, EventArgs e)
        {
            string tagName;
            DbAuthTag tag = new DbAuthTag();

            tag = (DbAuthTag)lstTag.SelectedItem;
            tagName = Interaction.InputBox("Inserisci il nuovo nome", "", tag.AuthTagName);

            if (!string.IsNullOrWhiteSpace(tagName))
            {
                if(tags.FirstOrDefault(_ => _.AuthTagName == tagName) != null)
                {
                    MessageBox.Show("Esiste già un tag con lo stesso nome.", "Conferma", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                tag.AuthTagName = tagName;

                UpdTag(tag);
                GetDbData();
                lstTag.DataSource = tags;
            }
        }

        private void lstTag_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
                return;

            if(lstTag.SelectedIndex >= 0)
            { 
                lstTag.Focus();
                menuTag.Show(lstTag, e.Location);
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            PageAction item;
            string name = Interaction.InputBox("Inserisci il nome dell'azione da aggiungere", "", "");

            if (!string.IsNullOrWhiteSpace(name))
            {
                if(pageActions.FirstOrDefault(_ => _.PageActionName == name) != null)
                {
                    MessageBox.Show("Esiste già un altro elemento con lo stesso nome.", "Conferma", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                item = new PageAction(pageActions.Max(_ => _.PageActionID) + 1, name);
                pageActions.Add(item);

                lstWebFunctions.DataSource = null;
                lstWebFunctions.DisplayMember = "PageActionName";
                lstWebFunctions.DataSource = pageActions;
            }
        }

        private void toolStripWebFunctDelete_Click(object sender, EventArgs e)
        {
            PageAction item;
            item = (PageAction)lstWebFunctions.SelectedItem;

            pageActions.Remove(item);

            lstWebFunctions.DataSource = null;
            lstWebFunctions.DisplayMember = "PageActionName";
            lstWebFunctions.DataSource = pageActions;
        }

        private void lstWebFunctions_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
                return;

            menuWebFunctions.Show(lstWebFunctions, e.Location);
        }

        private void picFindController_Click(object sender, EventArgs e)
        {
            filterController = Interaction.InputBox("Inserire il testo per filtrare i nomi dei controller", "", "").ToUpper();

            if(filterController.Length == 0)
                picFindController.Image = Properties.Resources.magnifier;
            else
                picFindController.Image = Properties.Resources.magnifier_RED;

            RedrawTreeAfterUpdate(treeAPI);
        }

        private void eliminaAutorizzazioniToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var res = FunctionTypeSelector.Show("Selezionare le tipologie di autorizzazioni da rimuovere");

            if (res.HasValue)
            { 
                DbAuthTag item = (DbAuthTag)lstTag.SelectedItem;
                int funcType1 = res.Value.controllers ? 1 : 0;
                int funcType2 = res.Value.webPages ? 2 : 0;

                RemoveGrantsTag(item.AuthTagID, funcType1, funcType2);

                GetDbData();

                if(res.Value.controllers)
                    RedrawTreeAfterUpdate(treeAPI);

                if(res.Value.webPages)
                    RedrawTreeAfterUpdate(treeWebPages);

                return;
            }
            else
            {
                MessageBox.Show("Eliminazione annullata.", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private void copiaAutorizzazioniToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Selezionare il tag di destinazione", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            copyTagAuthMode = true;
        }

        private void picFindPage_Click(object sender, EventArgs e)
        {
            filterPage = Interaction.InputBox("Inserire il testo per filtrare i nomi delle pagine web", "", "").ToUpper();

            if(filterPage.Length == 0)
                picFindPage.Image = Properties.Resources.magnifier;
            else
                picFindPage.Image = Properties.Resources.magnifier_RED;

            RedrawTreeAfterUpdate(treeWebPages);
        }
    }
}
