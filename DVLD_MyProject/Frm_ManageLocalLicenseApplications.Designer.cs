namespace DVLD_MyProject
{
    partial class Frm_ManageLocalLicenseApplications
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_ManageLocalLicenseApplications));
            this.cb_Status = new System.Windows.Forms.ComboBox();
            this.tb_FilterInput = new System.Windows.Forms.TextBox();
            this.cb_FilterBy = new System.Windows.Forms.ComboBox();
            this.btn_Close = new System.Windows.Forms.Button();
            this.lbl_Recordes = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgv_LocalApplications = new System.Windows.Forms.DataGridView();
            this.cms_localApplications = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmsi_showApplication = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.cmsi_Edite = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsi_Delete = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsi_Cancel = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.cmsi_Tests = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsi_VisionTest = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsi_WrittenTest = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsi_StreetTest = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsi_issueLicenseFirstTime = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsi_showLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsi_showPersonLicensesHistory = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btn_AddUser = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_LocalApplications)).BeginInit();
            this.cms_localApplications.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // cb_Status
            // 
            this.cb_Status.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_Status.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_Status.FormattingEnabled = true;
            this.cb_Status.Items.AddRange(new object[] {
            "All",
            "new",
            "canceled",
            "completed"});
            this.cb_Status.Location = new System.Drawing.Point(266, 204);
            this.cb_Status.Name = "cb_Status";
            this.cb_Status.Size = new System.Drawing.Size(116, 27);
            this.cb_Status.TabIndex = 29;
            this.cb_Status.Visible = false;
            this.cb_Status.SelectedIndexChanged += new System.EventHandler(this.cb_Status_SelectedIndexChanged);
            // 
            // tb_FilterInput
            // 
            this.tb_FilterInput.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_FilterInput.Location = new System.Drawing.Point(266, 204);
            this.tb_FilterInput.Multiline = true;
            this.tb_FilterInput.Name = "tb_FilterInput";
            this.tb_FilterInput.Size = new System.Drawing.Size(174, 27);
            this.tb_FilterInput.TabIndex = 27;
            this.tb_FilterInput.Visible = false;
            this.tb_FilterInput.TextChanged += new System.EventHandler(this.tb_FilterInput_TextChanged);
            this.tb_FilterInput.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_FilterInput_KeyPress);
            // 
            // cb_FilterBy
            // 
            this.cb_FilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_FilterBy.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_FilterBy.FormattingEnabled = true;
            this.cb_FilterBy.Items.AddRange(new object[] {
            "Non",
            "LDL_AppID",
            "ClassName",
            "NationalNo",
            "FullName",
            "Status"});
            this.cb_FilterBy.Location = new System.Drawing.Point(112, 204);
            this.cb_FilterBy.Name = "cb_FilterBy";
            this.cb_FilterBy.Size = new System.Drawing.Size(147, 27);
            this.cb_FilterBy.TabIndex = 26;
            this.cb_FilterBy.SelectedIndexChanged += new System.EventHandler(this.cb_FilterBy_SelectedIndexChanged);
            // 
            // btn_Close
            // 
            this.btn_Close.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Close.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Close.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Close.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btn_Close.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btn_Close.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btn_Close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Close.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Close.ForeColor = System.Drawing.Color.White;
            this.btn_Close.Location = new System.Drawing.Point(1053, 566);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(91, 34);
            this.btn_Close.TabIndex = 24;
            this.btn_Close.Text = "Close";
            this.btn_Close.UseVisualStyleBackColor = false;
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // lbl_Recordes
            // 
            this.lbl_Recordes.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Recordes.Location = new System.Drawing.Point(120, 565);
            this.lbl_Recordes.Name = "lbl_Recordes";
            this.lbl_Recordes.Size = new System.Drawing.Size(99, 34);
            this.lbl_Recordes.TabIndex = 23;
            this.lbl_Recordes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(13, 564);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 34);
            this.label2.TabIndex = 22;
            this.label2.Text = "# Recordes : ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgv_LocalApplications
            // 
            this.dgv_LocalApplications.AllowUserToAddRows = false;
            this.dgv_LocalApplications.AllowUserToDeleteRows = false;
            this.dgv_LocalApplications.AllowUserToResizeColumns = false;
            this.dgv_LocalApplications.AllowUserToResizeRows = false;
            this.dgv_LocalApplications.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_LocalApplications.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DeepSkyBlue;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_LocalApplications.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_LocalApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_LocalApplications.ContextMenuStrip = this.cms_localApplications;
            this.dgv_LocalApplications.Cursor = System.Windows.Forms.Cursors.Default;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightSkyBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.SaddleBrown;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_LocalApplications.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_LocalApplications.Location = new System.Drawing.Point(17, 237);
            this.dgv_LocalApplications.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dgv_LocalApplications.MultiSelect = false;
            this.dgv_LocalApplications.Name = "dgv_LocalApplications";
            this.dgv_LocalApplications.ReadOnly = true;
            this.dgv_LocalApplications.RowHeadersVisible = false;
            this.dgv_LocalApplications.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dgv_LocalApplications.RowTemplate.Height = 30;
            this.dgv_LocalApplications.RowTemplate.ReadOnly = true;
            this.dgv_LocalApplications.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_LocalApplications.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_LocalApplications.Size = new System.Drawing.Size(1127, 323);
            this.dgv_LocalApplications.TabIndex = 21;
            // 
            // cms_localApplications
            // 
            this.cms_localApplications.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cms_localApplications.ImageScalingSize = new System.Drawing.Size(30, 30);
            this.cms_localApplications.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmsi_showApplication,
            this.toolStripMenuItem1,
            this.cmsi_Edite,
            this.cmsi_Delete,
            this.cmsi_Cancel,
            this.toolStripMenuItem2,
            this.cmsi_Tests,
            this.cmsi_issueLicenseFirstTime,
            this.cmsi_showLicense,
            this.cmsi_showPersonLicensesHistory});
            this.cms_localApplications.Name = "cms_localApplications";
            this.cms_localApplications.Size = new System.Drawing.Size(318, 304);
            this.cms_localApplications.Opening += new System.ComponentModel.CancelEventHandler(this.cms_localApplications_Opening);
            // 
            // cmsi_showApplication
            // 
            this.cmsi_showApplication.Image = ((System.Drawing.Image)(resources.GetObject("cmsi_showApplication.Image")));
            this.cmsi_showApplication.Name = "cmsi_showApplication";
            this.cmsi_showApplication.Size = new System.Drawing.Size(317, 36);
            this.cmsi_showApplication.Text = "Show Application Detiles";
            this.cmsi_showApplication.Click += new System.EventHandler(this.showApplicationDetilesToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(314, 6);
            // 
            // cmsi_Edite
            // 
            this.cmsi_Edite.Image = ((System.Drawing.Image)(resources.GetObject("cmsi_Edite.Image")));
            this.cmsi_Edite.Name = "cmsi_Edite";
            this.cmsi_Edite.Size = new System.Drawing.Size(317, 36);
            this.cmsi_Edite.Text = "Edit Application";
            this.cmsi_Edite.Click += new System.EventHandler(this.editApplicationToolStripMenuItem_Click);
            // 
            // cmsi_Delete
            // 
            this.cmsi_Delete.Image = ((System.Drawing.Image)(resources.GetObject("cmsi_Delete.Image")));
            this.cmsi_Delete.Name = "cmsi_Delete";
            this.cmsi_Delete.Size = new System.Drawing.Size(317, 36);
            this.cmsi_Delete.Text = "Delete Application";
            // 
            // cmsi_Cancel
            // 
            this.cmsi_Cancel.Image = ((System.Drawing.Image)(resources.GetObject("cmsi_Cancel.Image")));
            this.cmsi_Cancel.Name = "cmsi_Cancel";
            this.cmsi_Cancel.Size = new System.Drawing.Size(317, 36);
            this.cmsi_Cancel.Text = "Cancel Application";
            this.cmsi_Cancel.Click += new System.EventHandler(this.cancelApplicationToolStripMenuItem_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(314, 6);
            // 
            // cmsi_Tests
            // 
            this.cmsi_Tests.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmsi_VisionTest,
            this.cmsi_WrittenTest,
            this.cmsi_StreetTest});
            this.cmsi_Tests.Image = ((System.Drawing.Image)(resources.GetObject("cmsi_Tests.Image")));
            this.cmsi_Tests.Name = "cmsi_Tests";
            this.cmsi_Tests.Size = new System.Drawing.Size(317, 36);
            this.cmsi_Tests.Text = "sechdule Tests";
            // 
            // cmsi_VisionTest
            // 
            this.cmsi_VisionTest.Image = ((System.Drawing.Image)(resources.GetObject("cmsi_VisionTest.Image")));
            this.cmsi_VisionTest.Name = "cmsi_VisionTest";
            this.cmsi_VisionTest.Size = new System.Drawing.Size(255, 36);
            this.cmsi_VisionTest.Text = "sechdule Vision Test";
            this.cmsi_VisionTest.Click += new System.EventHandler(this.cmsi_VisionTest_Click);
            // 
            // cmsi_WrittenTest
            // 
            this.cmsi_WrittenTest.Enabled = false;
            this.cmsi_WrittenTest.Image = ((System.Drawing.Image)(resources.GetObject("cmsi_WrittenTest.Image")));
            this.cmsi_WrittenTest.Name = "cmsi_WrittenTest";
            this.cmsi_WrittenTest.Size = new System.Drawing.Size(255, 36);
            this.cmsi_WrittenTest.Text = "sechdule Written Test";
            this.cmsi_WrittenTest.Click += new System.EventHandler(this.cmsi_WrittenTest_Click);
            // 
            // cmsi_StreetTest
            // 
            this.cmsi_StreetTest.Enabled = false;
            this.cmsi_StreetTest.Image = ((System.Drawing.Image)(resources.GetObject("cmsi_StreetTest.Image")));
            this.cmsi_StreetTest.Name = "cmsi_StreetTest";
            this.cmsi_StreetTest.Size = new System.Drawing.Size(255, 36);
            this.cmsi_StreetTest.Text = "sechdule Street Test";
            this.cmsi_StreetTest.Click += new System.EventHandler(this.cmsi_StreetTest_Click);
            // 
            // cmsi_issueLicenseFirstTime
            // 
            this.cmsi_issueLicenseFirstTime.Enabled = false;
            this.cmsi_issueLicenseFirstTime.Image = ((System.Drawing.Image)(resources.GetObject("cmsi_issueLicenseFirstTime.Image")));
            this.cmsi_issueLicenseFirstTime.Name = "cmsi_issueLicenseFirstTime";
            this.cmsi_issueLicenseFirstTime.Size = new System.Drawing.Size(317, 36);
            this.cmsi_issueLicenseFirstTime.Text = "Issue License (First Time)";
            this.cmsi_issueLicenseFirstTime.Click += new System.EventHandler(this.cmsi_issueLicenseFirstTime_Click);
            // 
            // cmsi_showLicense
            // 
            this.cmsi_showLicense.Image = ((System.Drawing.Image)(resources.GetObject("cmsi_showLicense.Image")));
            this.cmsi_showLicense.Name = "cmsi_showLicense";
            this.cmsi_showLicense.Size = new System.Drawing.Size(317, 36);
            this.cmsi_showLicense.Text = "Show License";
            this.cmsi_showLicense.Click += new System.EventHandler(this.cmsi_showLicense_Click);
            // 
            // cmsi_showPersonLicensesHistory
            // 
            this.cmsi_showPersonLicensesHistory.Image = ((System.Drawing.Image)(resources.GetObject("cmsi_showPersonLicensesHistory.Image")));
            this.cmsi_showPersonLicensesHistory.Name = "cmsi_showPersonLicensesHistory";
            this.cmsi_showPersonLicensesHistory.Size = new System.Drawing.Size(317, 36);
            this.cmsi_showPersonLicensesHistory.Text = "Show Person Licenses History";
            this.cmsi_showPersonLicensesHistory.Click += new System.EventHandler(this.cmsi_showPersonLicensesHistory_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("SF Pro Text", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(306, 132);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(502, 41);
            this.label1.TabIndex = 19;
            this.label1.Text = "Local Driving License Applications";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(11, 203);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 27);
            this.label3.TabIndex = 31;
            this.label3.Text = "Filtetr By :";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(601, 50);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(45, 38);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 30;
            this.pictureBox2.TabStop = false;
            // 
            // btn_AddUser
            // 
            this.btn_AddUser.BackColor = System.Drawing.Color.Transparent;
            this.btn_AddUser.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_AddUser.BackgroundImage")));
            this.btn_AddUser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_AddUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AddUser.Location = new System.Drawing.Point(1088, 188);
            this.btn_AddUser.Name = "btn_AddUser";
            this.btn_AddUser.Size = new System.Drawing.Size(56, 42);
            this.btn_AddUser.TabIndex = 25;
            this.btn_AddUser.UseVisualStyleBackColor = false;
            this.btn_AddUser.Click += new System.EventHandler(this.btn_AddUser_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(475, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(158, 117);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 20;
            this.pictureBox1.TabStop = false;
            // 
            // Frm_ManageLocalLicenseApplications
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btn_Close;
            this.ClientSize = new System.Drawing.Size(1157, 608);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.cb_Status);
            this.Controls.Add(this.tb_FilterInput);
            this.Controls.Add(this.cb_FilterBy);
            this.Controls.Add(this.btn_AddUser);
            this.Controls.Add(this.btn_Close);
            this.Controls.Add(this.lbl_Recordes);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgv_LocalApplications);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Name = "Frm_ManageLocalLicenseApplications";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frm_ManageLocalLicenseApplications";
            this.Load += new System.EventHandler(this.Frm_ManageLocalLicenseApplications_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_LocalApplications)).EndInit();
            this.cms_localApplications.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cb_Status;
        private System.Windows.Forms.TextBox tb_FilterInput;
        private System.Windows.Forms.ComboBox cb_FilterBy;
        private System.Windows.Forms.Button btn_AddUser;
        private System.Windows.Forms.Button btn_Close;
        private System.Windows.Forms.Label lbl_Recordes;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgv_LocalApplications;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ContextMenuStrip cms_localApplications;
        private System.Windows.Forms.ToolStripMenuItem cmsi_showApplication;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem cmsi_Edite;
        private System.Windows.Forms.ToolStripMenuItem cmsi_Delete;
        private System.Windows.Forms.ToolStripMenuItem cmsi_Cancel;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem cmsi_Tests;
        private System.Windows.Forms.ToolStripMenuItem cmsi_VisionTest;
        private System.Windows.Forms.ToolStripMenuItem cmsi_WrittenTest;
        private System.Windows.Forms.ToolStripMenuItem cmsi_StreetTest;
        private System.Windows.Forms.ToolStripMenuItem cmsi_issueLicenseFirstTime;
        private System.Windows.Forms.ToolStripMenuItem cmsi_showLicense;
        private System.Windows.Forms.ToolStripMenuItem cmsi_showPersonLicensesHistory;
    }
}