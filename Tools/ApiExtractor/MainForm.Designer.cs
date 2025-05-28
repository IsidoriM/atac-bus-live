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
            this.label1 = new System.Windows.Forms.Label();
            this.txtBridgeRoot = new System.Windows.Forms.TextBox();
            this.txtReadFiles = new System.Windows.Forms.Button();
            this.txtDBConn = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.btnTagAdd = new System.Windows.Forms.Button();
            this.btnTagRename = new System.Windows.Forms.Button();
            this.btnTagDel = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lstTag = new System.Windows.Forms.ListBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.treeAPI = new System.Windows.Forms.TreeView();
            this.txtWebRoot = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lstWebFunctions = new System.Windows.Forms.ListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.button8 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.treeWebPages = new System.Windows.Forms.TreeView();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuWeb = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ADD = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.menuWeb.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(0, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Root controllers";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtBridgeRoot
            // 
            this.txtBridgeRoot.Location = new System.Drawing.Point(96, 8);
            this.txtBridgeRoot.Name = "txtBridgeRoot";
            this.txtBridgeRoot.Size = new System.Drawing.Size(168, 20);
            this.txtBridgeRoot.TabIndex = 1;
            this.txtBridgeRoot.Text = "..\\..\\..\\..\\Landscape_Bridge\\Landscape.Bridge\\Controllers";
            // 
            // txtReadFiles
            // 
            this.txtReadFiles.Location = new System.Drawing.Point(304, 776);
            this.txtReadFiles.Name = "txtReadFiles";
            this.txtReadFiles.Size = new System.Drawing.Size(160, 24);
            this.txtReadFiles.TabIndex = 2;
            this.txtReadFiles.Text = "ANALIZZA >>";
            this.txtReadFiles.UseVisualStyleBackColor = true;
            this.txtReadFiles.Click += new System.EventHandler(this.txtReadFiles_Click);
            // 
            // txtDBConn
            // 
            this.txtDBConn.Location = new System.Drawing.Point(640, 8);
            this.txtDBConn.Name = "txtDBConn";
            this.txtDBConn.Size = new System.Drawing.Size(192, 20);
            this.txtDBConn.TabIndex = 5;
            this.txtDBConn.Text = "Data Source=172.18.0.144,1433;Initial Catalog=Landscape_Enel;Persist Security Inf" +
    "o=True;User ID=enel;Encrypt=False;Password=Contr_24#Ass@";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(536, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "Connessione DB";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "cloud.png");
            this.imageList1.Images.SetKeyName(1, "web-programming.png");
            this.imageList1.Images.SetKeyName(2, "function.png");
            this.imageList1.Images.SetKeyName(3, "container.png");
            // 
            // btnTagAdd
            // 
            this.btnTagAdd.Location = new System.Drawing.Point(8, 184);
            this.btnTagAdd.Name = "btnTagAdd";
            this.btnTagAdd.Size = new System.Drawing.Size(72, 20);
            this.btnTagAdd.TabIndex = 8;
            this.btnTagAdd.Text = "NUOVO";
            this.btnTagAdd.UseVisualStyleBackColor = true;
            // 
            // btnTagRename
            // 
            this.btnTagRename.Location = new System.Drawing.Point(96, 184);
            this.btnTagRename.Name = "btnTagRename";
            this.btnTagRename.Size = new System.Drawing.Size(72, 20);
            this.btnTagRename.TabIndex = 9;
            this.btnTagRename.Text = "RINOMINA";
            this.btnTagRename.UseVisualStyleBackColor = true;
            // 
            // btnTagDel
            // 
            this.btnTagDel.Location = new System.Drawing.Point(184, 184);
            this.btnTagDel.Name = "btnTagDel";
            this.btnTagDel.Size = new System.Drawing.Size(72, 20);
            this.btnTagDel.TabIndex = 10;
            this.btnTagDel.Text = "ELIMINA";
            this.btnTagDel.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lstTag);
            this.groupBox1.Controls.Add(this.btnTagDel);
            this.groupBox1.Controls.Add(this.btnTagAdd);
            this.groupBox1.Controls.Add(this.btnTagRename);
            this.groupBox1.Location = new System.Drawing.Point(224, 56);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(264, 208);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "TAG";
            // 
            // lstTag
            // 
            this.lstTag.DisplayMember = "AuthTagName";
            this.lstTag.FormattingEnabled = true;
            this.lstTag.Location = new System.Drawing.Point(8, 16);
            this.lstTag.Name = "lstTag";
            this.lstTag.Size = new System.Drawing.Size(248, 160);
            this.lstTag.TabIndex = 12;
            this.lstTag.ValueMember = "AuthTagID";
            this.lstTag.SelectedIndexChanged += new System.EventHandler(this.lstTag_SelectedIndexChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button1);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.button3);
            this.groupBox2.Controls.Add(this.treeAPI);
            this.groupBox2.Location = new System.Drawing.Point(8, 304);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(328, 456);
            this.groupBox2.TabIndex = 12;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Controllers";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(248, 432);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(72, 20);
            this.button1.TabIndex = 13;
            this.button1.Text = "ELIMINA";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(8, 432);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(72, 20);
            this.button2.TabIndex = 11;
            this.button2.Text = "NUOVO";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(128, 432);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(72, 20);
            this.button3.TabIndex = 12;
            this.button3.Text = "RINOMINA";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // treeAPI
            // 
            this.treeAPI.ImageIndex = 0;
            this.treeAPI.ImageList = this.imageList1;
            this.treeAPI.Location = new System.Drawing.Point(8, 16);
            this.treeAPI.Name = "treeAPI";
            this.treeAPI.SelectedImageIndex = 0;
            this.treeAPI.Size = new System.Drawing.Size(312, 392);
            this.treeAPI.TabIndex = 4;
            // 
            // txtWebRoot
            // 
            this.txtWebRoot.Location = new System.Drawing.Point(352, 8);
            this.txtWebRoot.Name = "txtWebRoot";
            this.txtWebRoot.Size = new System.Drawing.Size(168, 20);
            this.txtWebRoot.TabIndex = 14;
            this.txtWebRoot.Text = "..\\..\\..\\..\\Landscape_Web";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(272, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 20);
            this.label3.TabIndex = 13;
            this.label3.Text = "Root WEB";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lstWebFunctions);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.button8);
            this.groupBox3.Controls.Add(this.button7);
            this.groupBox3.Controls.Add(this.button4);
            this.groupBox3.Controls.Add(this.button5);
            this.groupBox3.Controls.Add(this.button6);
            this.groupBox3.Controls.Add(this.treeWebPages);
            this.groupBox3.Location = new System.Drawing.Point(416, 304);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(424, 456);
            this.groupBox3.TabIndex = 14;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Pagine WEB";
            // 
            // lstWebFunctions
            // 
            this.lstWebFunctions.DisplayMember = "AuthTagName";
            this.lstWebFunctions.FormattingEnabled = true;
            this.lstWebFunctions.Items.AddRange(new object[] {
            "btnConfirm",
            "btnDelete",
            "btnNew",
            "VIEW_LINK"});
            this.lstWebFunctions.Location = new System.Drawing.Point(248, 32);
            this.lstWebFunctions.Name = "lstWebFunctions";
            this.lstWebFunctions.Size = new System.Drawing.Size(168, 82);
            this.lstWebFunctions.TabIndex = 13;
            this.lstWebFunctions.ValueMember = "AuthTagID";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(256, 8);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(152, 20);
            this.label4.TabIndex = 15;
            this.label4.Text = "Azioni predefinite";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(336, 120);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(72, 20);
            this.button8.TabIndex = 16;
            this.button8.Text = "ELIMINA";
            this.button8.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(256, 120);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(72, 20);
            this.button7.TabIndex = 15;
            this.button7.Text = "NUOVA";
            this.button7.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(168, 432);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(72, 20);
            this.button4.TabIndex = 13;
            this.button4.Text = "ELIMINA";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(8, 432);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(72, 20);
            this.button5.TabIndex = 11;
            this.button5.Text = "NUOVA";
            this.button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(88, 432);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(72, 20);
            this.button6.TabIndex = 12;
            this.button6.Text = "RINOMINA";
            this.button6.UseVisualStyleBackColor = true;
            // 
            // treeWebPages
            // 
            this.treeWebPages.ImageIndex = 0;
            this.treeWebPages.ImageList = this.imageList1;
            this.treeWebPages.Location = new System.Drawing.Point(8, 16);
            this.treeWebPages.Name = "treeWebPages";
            this.treeWebPages.SelectedImageIndex = 0;
            this.treeWebPages.Size = new System.Drawing.Size(232, 408);
            this.treeWebPages.TabIndex = 4;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::ApiExtractor.Properties.Resources.turn_right_;
            this.pictureBox2.Location = new System.Drawing.Point(408, 152);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(192, 152);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 16;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ApiExtractor.Properties.Resources.turn_left_5;
            this.pictureBox1.Location = new System.Drawing.Point(112, 152);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(192, 152);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 15;
            this.pictureBox1.TabStop = false;
            // 
            // menuWeb
            // 
            this.menuWeb.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ADD});
            this.menuWeb.Name = "menuWeb";
            this.menuWeb.Size = new System.Drawing.Size(197, 48);
            // 
            // ADD
            // 
            this.ADD.Name = "ADD";
            this.ADD.Size = new System.Drawing.Size(196, 22);
            this.ADD.Text = "Aggiungi nuova azione";
            this.ADD.Click += new System.EventHandler(this.ADD_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(851, 834);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.txtWebRoot);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.txtDBConn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtReadFiles);
            this.Controls.Add(this.txtBridgeRoot);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pictureBox2);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.menuWeb.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtBridgeRoot;
        private System.Windows.Forms.Button txtReadFiles;
        private System.Windows.Forms.TextBox txtDBConn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button btnTagAdd;
        private System.Windows.Forms.Button btnTagRename;
        private System.Windows.Forms.Button btnTagDel;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox lstTag;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TreeView treeAPI;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox txtWebRoot;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.TreeView treeWebPages;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ListBox lstWebFunctions;
        private System.Windows.Forms.ContextMenuStrip menuWeb;
        private System.Windows.Forms.ToolStripMenuItem ADD;
    }
}