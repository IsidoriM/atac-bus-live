namespace ApiExtractor
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.txtBridgeRoot = new System.Windows.Forms.TextBox();
            this.btnReadFiles = new System.Windows.Forms.Button();
            this.txtDBConn = new System.Windows.Forms.TextBox();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lstTag = new System.Windows.Forms.ListBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.pnlAPI = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.treeAPI = new System.Windows.Forms.TreeView();
            this.picFindController = new System.Windows.Forms.PictureBox();
            this.txtWebRoot = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.picFindPage = new System.Windows.Forms.PictureBox();
            this.pnlWebPages = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lstWebFunctions = new System.Windows.Forms.ListBox();
            this.treeWebPages = new System.Windows.Forms.TreeView();
            this.label4 = new System.Windows.Forms.Label();
            this.menuEntity = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ADD = new System.Windows.Forms.ToolStripMenuItem();
            this.rinominaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eliminaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFunction = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripDelFunction = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripRename = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTag = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripTagDel = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripRenTag = new System.Windows.Forms.ToolStripMenuItem();
            this.copiaAutorizzazioniToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eliminaAutorizzazioniToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuWebFunctions = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripWebFunctDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFindController)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFindPage)).BeginInit();
            this.menuEntity.SuspendLayout();
            this.menuFunction.SuspendLayout();
            this.menuTag.SuspendLayout();
            this.menuWebFunctions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // txtBridgeRoot
            // 
            this.txtBridgeRoot.BackColor = System.Drawing.Color.DimGray;
            this.txtBridgeRoot.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBridgeRoot.ForeColor = System.Drawing.Color.White;
            this.txtBridgeRoot.Location = new System.Drawing.Point(8, 16);
            this.txtBridgeRoot.Name = "txtBridgeRoot";
            this.txtBridgeRoot.Size = new System.Drawing.Size(320, 13);
            this.txtBridgeRoot.TabIndex = 1;
            this.txtBridgeRoot.Text = "..\\..\\..\\..\\Landscape_Bridge\\Landscape.Bridge\\Controllers";
            // 
            // btnReadFiles
            // 
            this.btnReadFiles.BackColor = System.Drawing.Color.DimGray;
            this.btnReadFiles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReadFiles.ForeColor = System.Drawing.Color.White;
            this.btnReadFiles.Location = new System.Drawing.Point(264, 136);
            this.btnReadFiles.Name = "btnReadFiles";
            this.btnReadFiles.Size = new System.Drawing.Size(184, 24);
            this.btnReadFiles.TabIndex = 2;
            this.btnReadFiles.Text = "<< ANALIZZA >>";
            this.btnReadFiles.UseVisualStyleBackColor = false;
            this.btnReadFiles.Click += new System.EventHandler(this.txtReadFiles_Click);
            // 
            // txtDBConn
            // 
            this.txtDBConn.BackColor = System.Drawing.Color.DimGray;
            this.txtDBConn.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDBConn.ForeColor = System.Drawing.Color.White;
            this.txtDBConn.Location = new System.Drawing.Point(8, 16);
            this.txtDBConn.Name = "txtDBConn";
            this.txtDBConn.Size = new System.Drawing.Size(248, 13);
            this.txtDBConn.TabIndex = 5;
            this.txtDBConn.Text = "Data Source=172.18.0.144,1433;Initial Catalog=Landscape_Enel;Persist Security Inf" +
    "o=True;User ID=enel;Encrypt=False;Password=Contr_24#Ass@";
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.DimGray;
            this.imageList1.Images.SetKeyName(0, "cloud.png");
            this.imageList1.Images.SetKeyName(1, "web.png");
            this.imageList1.Images.SetKeyName(2, "function.png");
            this.imageList1.Images.SetKeyName(3, "container.png");
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.lstTag);
            this.groupBox1.Controls.Add(this.txtDBConn);
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(224, 1);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(264, 128);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "TAG";
            // 
            // label5
            // 
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label5.Location = new System.Drawing.Point(224, 103);
            this.label5.Margin = new System.Windows.Forms.Padding(0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(13, 16);
            this.label5.TabIndex = 19;
            this.label5.Text = "+";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // lstTag
            // 
            this.lstTag.BackColor = System.Drawing.Color.DimGray;
            this.lstTag.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstTag.DisplayMember = "AuthTagName";
            this.lstTag.ForeColor = System.Drawing.Color.White;
            this.lstTag.FormattingEnabled = true;
            this.lstTag.Location = new System.Drawing.Point(8, 40);
            this.lstTag.Name = "lstTag";
            this.lstTag.Size = new System.Drawing.Size(248, 78);
            this.lstTag.TabIndex = 12;
            this.lstTag.ValueMember = "AuthTagID";
            this.lstTag.SelectedIndexChanged += new System.EventHandler(this.lstTag_SelectedIndexChanged);
            this.lstTag.MouseDown += new System.Windows.Forms.MouseEventHandler(this.lstTag_MouseDown);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupBox2.Controls.Add(this.pnlAPI);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.treeAPI);
            this.groupBox2.Controls.Add(this.txtBridgeRoot);
            this.groupBox2.Controls.Add(this.picFindController);
            this.groupBox2.ForeColor = System.Drawing.Color.White;
            this.groupBox2.Location = new System.Drawing.Point(8, 168);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(352, 576);
            this.groupBox2.TabIndex = 12;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Controllers";
            // 
            // pnlAPI
            // 
            this.pnlAPI.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.pnlAPI.Location = new System.Drawing.Point(344, 48);
            this.pnlAPI.Name = "pnlAPI";
            this.pnlAPI.Size = new System.Drawing.Size(7, 504);
            this.pnlAPI.TabIndex = 17;
            // 
            // label1
            // 
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Location = new System.Drawing.Point(312, 552);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(13, 16);
            this.label1.TabIndex = 18;
            this.label1.Text = "+";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // treeAPI
            // 
            this.treeAPI.BackColor = System.Drawing.Color.DimGray;
            this.treeAPI.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.treeAPI.ForeColor = System.Drawing.Color.White;
            this.treeAPI.ImageIndex = 0;
            this.treeAPI.ImageList = this.imageList1;
            this.treeAPI.Location = new System.Drawing.Point(8, 32);
            this.treeAPI.Name = "treeAPI";
            this.treeAPI.SelectedImageIndex = 0;
            this.treeAPI.Size = new System.Drawing.Size(336, 536);
            this.treeAPI.TabIndex = 4;
            this.treeAPI.MouseEnter += new System.EventHandler(this.treeAPI_MouseEnter);
            // 
            // picFindController
            // 
            this.picFindController.Image = global::ApiExtractor.Properties.Resources.magnifier_gray;
            this.picFindController.Location = new System.Drawing.Point(328, 16);
            this.picFindController.Name = "picFindController";
            this.picFindController.Size = new System.Drawing.Size(16, 16);
            this.picFindController.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFindController.TabIndex = 17;
            this.picFindController.TabStop = false;
            this.picFindController.Click += new System.EventHandler(this.picFindController_Click);
            // 
            // txtWebRoot
            // 
            this.txtWebRoot.BackColor = System.Drawing.Color.DimGray;
            this.txtWebRoot.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtWebRoot.ForeColor = System.Drawing.Color.White;
            this.txtWebRoot.Location = new System.Drawing.Point(8, 16);
            this.txtWebRoot.Name = "txtWebRoot";
            this.txtWebRoot.Size = new System.Drawing.Size(296, 13);
            this.txtWebRoot.TabIndex = 14;
            this.txtWebRoot.Text = "..\\..\\..\\..\\Landscape_Web";
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupBox3.Controls.Add(this.picFindPage);
            this.groupBox3.Controls.Add(this.pnlWebPages);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.txtWebRoot);
            this.groupBox3.Controls.Add(this.lstWebFunctions);
            this.groupBox3.Controls.Add(this.treeWebPages);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.ForeColor = System.Drawing.Color.White;
            this.groupBox3.Location = new System.Drawing.Point(376, 168);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(328, 576);
            this.groupBox3.TabIndex = 14;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Pagine WEB";
            // 
            // picFindPage
            // 
            this.picFindPage.Image = global::ApiExtractor.Properties.Resources.magnifier_gray;
            this.picFindPage.Location = new System.Drawing.Point(304, 16);
            this.picFindPage.Name = "picFindPage";
            this.picFindPage.Size = new System.Drawing.Size(16, 16);
            this.picFindPage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFindPage.TabIndex = 18;
            this.picFindPage.TabStop = false;
            this.picFindPage.Click += new System.EventHandler(this.picFindPage_Click);
            // 
            // pnlWebPages
            // 
            this.pnlWebPages.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.pnlWebPages.Location = new System.Drawing.Point(320, 48);
            this.pnlWebPages.Name = "pnlWebPages";
            this.pnlWebPages.Size = new System.Drawing.Size(7, 392);
            this.pnlWebPages.TabIndex = 17;
            // 
            // label3
            // 
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Location = new System.Drawing.Point(288, 554);
            this.label3.Margin = new System.Windows.Forms.Padding(0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(13, 13);
            this.label3.TabIndex = 19;
            this.label3.Text = "+";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.Location = new System.Drawing.Point(290, 443);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(13, 13);
            this.label2.TabIndex = 19;
            this.label2.Text = "+";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // lstWebFunctions
            // 
            this.lstWebFunctions.BackColor = System.Drawing.Color.DimGray;
            this.lstWebFunctions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstWebFunctions.DisplayMember = "pageActionName";
            this.lstWebFunctions.ForeColor = System.Drawing.Color.White;
            this.lstWebFunctions.FormattingEnabled = true;
            this.lstWebFunctions.Location = new System.Drawing.Point(8, 488);
            this.lstWebFunctions.Name = "lstWebFunctions";
            this.lstWebFunctions.Size = new System.Drawing.Size(312, 78);
            this.lstWebFunctions.TabIndex = 13;
            this.lstWebFunctions.ValueMember = "pageActionID";
            this.lstWebFunctions.MouseDown += new System.Windows.Forms.MouseEventHandler(this.lstWebFunctions_MouseDown);
            // 
            // treeWebPages
            // 
            this.treeWebPages.BackColor = System.Drawing.Color.DimGray;
            this.treeWebPages.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.treeWebPages.CheckBoxes = true;
            this.treeWebPages.ForeColor = System.Drawing.Color.White;
            this.treeWebPages.ImageIndex = 0;
            this.treeWebPages.ImageList = this.imageList1;
            this.treeWebPages.Location = new System.Drawing.Point(8, 32);
            this.treeWebPages.Name = "treeWebPages";
            this.treeWebPages.SelectedImageIndex = 0;
            this.treeWebPages.Size = new System.Drawing.Size(312, 424);
            this.treeWebPages.TabIndex = 4;
            this.treeWebPages.MouseEnter += new System.EventHandler(this.treeWebPages_MouseEnter);
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(8, 464);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(312, 20);
            this.label4.TabIndex = 15;
            this.label4.Text = "Oggetti predefiniti";
            this.label4.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // menuEntity
            // 
            this.menuEntity.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ADD,
            this.rinominaToolStripMenuItem,
            this.eliminaToolStripMenuItem});
            this.menuEntity.Name = "menuWeb";
            this.menuEntity.Size = new System.Drawing.Size(126, 70);
            // 
            // ADD
            // 
            this.ADD.Name = "ADD";
            this.ADD.Size = new System.Drawing.Size(125, 22);
            this.ADD.Text = "Aggiungi";
            this.ADD.Click += new System.EventHandler(this.ADD_Click);
            // 
            // rinominaToolStripMenuItem
            // 
            this.rinominaToolStripMenuItem.Name = "rinominaToolStripMenuItem";
            this.rinominaToolStripMenuItem.Size = new System.Drawing.Size(125, 22);
            this.rinominaToolStripMenuItem.Text = "Rinomina";
            this.rinominaToolStripMenuItem.Click += new System.EventHandler(this.rinominaToolStripMenuItem_Click);
            // 
            // eliminaToolStripMenuItem
            // 
            this.eliminaToolStripMenuItem.Name = "eliminaToolStripMenuItem";
            this.eliminaToolStripMenuItem.Size = new System.Drawing.Size(125, 22);
            this.eliminaToolStripMenuItem.Text = "Elimina";
            this.eliminaToolStripMenuItem.Click += new System.EventHandler(this.eliminaToolStripMenuItem_Click);
            // 
            // menuFunction
            // 
            this.menuFunction.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripDelFunction,
            this.toolStripRename});
            this.menuFunction.Name = "menuWeb";
            this.menuFunction.Size = new System.Drawing.Size(126, 48);
            // 
            // toolStripDelFunction
            // 
            this.toolStripDelFunction.Name = "toolStripDelFunction";
            this.toolStripDelFunction.Size = new System.Drawing.Size(125, 22);
            this.toolStripDelFunction.Text = "Elimina";
            this.toolStripDelFunction.Click += new System.EventHandler(this.toolStripDelFunction_Click);
            // 
            // toolStripRename
            // 
            this.toolStripRename.Name = "toolStripRename";
            this.toolStripRename.Size = new System.Drawing.Size(125, 22);
            this.toolStripRename.Text = "Rinomina";
            this.toolStripRename.Click += new System.EventHandler(this.toolStripRename_Click);
            // 
            // menuTag
            // 
            this.menuTag.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripTagDel,
            this.toolStripRenTag,
            this.copiaAutorizzazioniToolStripMenuItem,
            this.eliminaAutorizzazioniToolStripMenuItem});
            this.menuTag.Name = "menuWeb";
            this.menuTag.Size = new System.Drawing.Size(189, 92);
            // 
            // toolStripTagDel
            // 
            this.toolStripTagDel.Name = "toolStripTagDel";
            this.toolStripTagDel.Size = new System.Drawing.Size(188, 22);
            this.toolStripTagDel.Text = "Elimina";
            this.toolStripTagDel.Click += new System.EventHandler(this.toolStripTagDel_Click);
            // 
            // toolStripRenTag
            // 
            this.toolStripRenTag.Name = "toolStripRenTag";
            this.toolStripRenTag.Size = new System.Drawing.Size(188, 22);
            this.toolStripRenTag.Text = "Rinomina";
            this.toolStripRenTag.Click += new System.EventHandler(this.toolStripRenTag_Click);
            // 
            // copiaAutorizzazioniToolStripMenuItem
            // 
            this.copiaAutorizzazioniToolStripMenuItem.Name = "copiaAutorizzazioniToolStripMenuItem";
            this.copiaAutorizzazioniToolStripMenuItem.Size = new System.Drawing.Size(188, 22);
            this.copiaAutorizzazioniToolStripMenuItem.Text = "Copia autorizzazioni";
            this.copiaAutorizzazioniToolStripMenuItem.Click += new System.EventHandler(this.copiaAutorizzazioniToolStripMenuItem_Click);
            // 
            // eliminaAutorizzazioniToolStripMenuItem
            // 
            this.eliminaAutorizzazioniToolStripMenuItem.Name = "eliminaAutorizzazioniToolStripMenuItem";
            this.eliminaAutorizzazioniToolStripMenuItem.Size = new System.Drawing.Size(188, 22);
            this.eliminaAutorizzazioniToolStripMenuItem.Text = "Elimina autorizzazioni";
            this.eliminaAutorizzazioniToolStripMenuItem.Click += new System.EventHandler(this.eliminaAutorizzazioniToolStripMenuItem_Click);
            // 
            // menuWebFunctions
            // 
            this.menuWebFunctions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripWebFunctDelete});
            this.menuWebFunctions.Name = "menuWeb";
            this.menuWebFunctions.Size = new System.Drawing.Size(114, 26);
            // 
            // toolStripWebFunctDelete
            // 
            this.toolStripWebFunctDelete.Name = "toolStripWebFunctDelete";
            this.toolStripWebFunctDelete.Size = new System.Drawing.Size(113, 22);
            this.toolStripWebFunctDelete.Text = "Elimina";
            this.toolStripWebFunctDelete.Click += new System.EventHandler(this.toolStripWebFunctDelete_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ApiExtractor.Properties.Resources.LEFT;
            this.pictureBox1.Location = new System.Drawing.Point(144, 72);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(104, 96);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 15;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::ApiExtractor.Properties.Resources.RIGHT;
            this.pictureBox2.Location = new System.Drawing.Point(464, 72);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(104, 96);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 16;
            this.pictureBox2.TabStop = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(711, 751);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnReadFiles);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pictureBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.Text = "ApiExtractor";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFindController)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFindPage)).EndInit();
            this.menuEntity.ResumeLayout(false);
            this.menuFunction.ResumeLayout(false);
            this.menuTag.ResumeLayout(false);
            this.menuWebFunctions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TextBox txtBridgeRoot;
        private System.Windows.Forms.Button btnReadFiles;
        private System.Windows.Forms.TextBox txtDBConn;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox lstTag;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TreeView treeAPI;
        private System.Windows.Forms.TextBox txtWebRoot;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TreeView treeWebPages;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ListBox lstWebFunctions;
        private System.Windows.Forms.ContextMenuStrip menuEntity;
        private System.Windows.Forms.ToolStripMenuItem ADD;
        private System.Windows.Forms.ContextMenuStrip menuFunction;
        private System.Windows.Forms.ToolStripMenuItem toolStripDelFunction;
        private System.Windows.Forms.ToolStripMenuItem toolStripRename;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ToolStripMenuItem eliminaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rinominaToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip menuTag;
        private System.Windows.Forms.ToolStripMenuItem toolStripTagDel;
        private System.Windows.Forms.ToolStripMenuItem toolStripRenTag;
        private System.Windows.Forms.ContextMenuStrip menuWebFunctions;
        private System.Windows.Forms.ToolStripMenuItem toolStripWebFunctDelete;
        private System.Windows.Forms.Panel pnlAPI;
        private System.Windows.Forms.Panel pnlWebPages;
        private System.Windows.Forms.PictureBox picFindController;
        private System.Windows.Forms.PictureBox picFindPage;
        private System.Windows.Forms.ToolStripMenuItem copiaAutorizzazioniToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem eliminaAutorizzazioniToolStripMenuItem;
    }
}