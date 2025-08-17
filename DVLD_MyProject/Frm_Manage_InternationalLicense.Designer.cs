namespace DVLD_MyProject
{
    partial class Frm_Manage_InternationalLicense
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Manage_InternationalLicense));
            this.dgv_InternationalApplications = new System.Windows.Forms.DataGridView();
            this.cms_InternationalApplications = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmsi_showApplication = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsi_showLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsi_showPersonLicensesHistory = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_AddUser = new System.Windows.Forms.Button();
            this.lbl_Recordes = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_Close = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.cb_Status = new System.Windows.Forms.ComboBox();
            this.tb_FilterInput = new System.Windows.Forms.TextBox();
            this.cb_FilterBy = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_InternationalApplications)).BeginInit();
            this.cms_InternationalApplications.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_InternationalApplications
            // 
            this.dgv_InternationalApplications.AllowUserToAddRows = false;
            this.dgv_InternationalApplications.AllowUserToDeleteRows = false;
            this.dgv_InternationalApplications.AllowUserToResizeColumns = false;
            this.dgv_InternationalApplications.AllowUserToResizeRows = false;
            this.dgv_InternationalApplications.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_InternationalApplications.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DeepSkyBlue;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_InternationalApplications.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_InternationalApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_InternationalApplications.ContextMenuStrip = this.cms_InternationalApplications;
            this.dgv_InternationalApplications.Cursor = System.Windows.Forms.Cursors.Default;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightSkyBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.SaddleBrown;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_InternationalApplications.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_InternationalApplications.Location = new System.Drawing.Point(17, 237);
            this.dgv_InternationalApplications.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dgv_InternationalApplications.MultiSelect = false;
            this.dgv_InternationalApplications.Name = "dgv_InternationalApplications";
            this.dgv_InternationalApplications.ReadOnly = true;
            this.dgv_InternationalApplications.RowHeadersVisible = false;
            this.dgv_InternationalApplications.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dgv_InternationalApplications.RowTemplate.Height = 30;
            this.dgv_InternationalApplications.RowTemplate.ReadOnly = true;
            this.dgv_InternationalApplications.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_InternationalApplications.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_InternationalApplications.Size = new System.Drawing.Size(1127, 323);
            this.dgv_InternationalApplications.TabIndex = 22;
            // 
            // cms_InternationalApplications
            // 
            this.cms_InternationalApplications.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cms_InternationalApplications.ImageScalingSize = new System.Drawing.Size(30, 30);
            this.cms_InternationalApplications.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmsi_showApplication,
            this.cmsi_showLicense,
            this.cmsi_showPersonLicensesHistory});
            this.cms_InternationalApplications.Name = "cms_localApplications";
            this.cms_InternationalApplications.Size = new System.Drawing.Size(318, 134);
            // 
            // cmsi_showApplication
            // 
            this.cmsi_showApplication.Image = ((System.Drawing.Image)(resources.GetObject("cmsi_showApplication.Image")));
            this.cmsi_showApplication.Name = "cmsi_showApplication";
            this.cmsi_showApplication.Size = new System.Drawing.Size(317, 36);
            this.cmsi_showApplication.Text = "Show Person Detiles";
            this.cmsi_showApplication.Click += new System.EventHandler(this.cmsi_showApplication_Click);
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
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(601, 50);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(45, 38);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 33;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(475, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(158, 117);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 32;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("SF Pro Text", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(306, 132);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(502, 41);
            this.label1.TabIndex = 31;
            this.label1.Text = "International License Applications";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btn_AddUser
            // 
            this.btn_AddUser.BackColor = System.Drawing.Color.Transparent;
            this.btn_AddUser.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_AddUser.BackgroundImage")));
            this.btn_AddUser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_AddUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AddUser.Location = new System.Drawing.Point(1088, 189);
            this.btn_AddUser.Name = "btn_AddUser";
            this.btn_AddUser.Size = new System.Drawing.Size(56, 42);
            this.btn_AddUser.TabIndex = 34;
            this.btn_AddUser.UseVisualStyleBackColor = false;
            this.btn_AddUser.Click += new System.EventHandler(this.btn_AddUser_Click);
            // 
            // lbl_Recordes
            // 
            this.lbl_Recordes.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Recordes.Location = new System.Drawing.Point(120, 566);
            this.lbl_Recordes.Name = "lbl_Recordes";
            this.lbl_Recordes.Size = new System.Drawing.Size(99, 34);
            this.lbl_Recordes.TabIndex = 36;
            this.lbl_Recordes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(13, 565);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 34);
            this.label2.TabIndex = 35;
            this.label2.Text = "# Recordes : ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_Close
            // 
            this.btn_Close.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Close.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Close.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btn_Close.FlatAppearance.BorderSize = 0;
            this.btn_Close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Close.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Close.ForeColor = System.Drawing.Color.White;
            this.btn_Close.Location = new System.Drawing.Point(1047, 567);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(97, 34);
            this.btn_Close.TabIndex = 37;
            this.btn_Close.Text = "Close";
            this.btn_Close.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(13, 204);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 27);
            this.label3.TabIndex = 41;
            this.label3.Text = "Filtetr By :";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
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
            this.cb_Status.Location = new System.Drawing.Point(268, 205);
            this.cb_Status.Name = "cb_Status";
            this.cb_Status.Size = new System.Drawing.Size(116, 27);
            this.cb_Status.TabIndex = 40;
            this.cb_Status.Visible = false;
            // 
            // tb_FilterInput
            // 
            this.tb_FilterInput.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_FilterInput.Location = new System.Drawing.Point(268, 205);
            this.tb_FilterInput.Multiline = true;
            this.tb_FilterInput.Name = "tb_FilterInput";
            this.tb_FilterInput.Size = new System.Drawing.Size(174, 27);
            this.tb_FilterInput.TabIndex = 39;
            this.tb_FilterInput.Visible = false;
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
            this.cb_FilterBy.Location = new System.Drawing.Point(114, 205);
            this.cb_FilterBy.Name = "cb_FilterBy";
            this.cb_FilterBy.Size = new System.Drawing.Size(147, 27);
            this.cb_FilterBy.TabIndex = 38;
            // 
            // Frm_Manage_InternationalLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btn_Close;
            this.ClientSize = new System.Drawing.Size(1157, 608);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cb_Status);
            this.Controls.Add(this.tb_FilterInput);
            this.Controls.Add(this.cb_FilterBy);
            this.Controls.Add(this.btn_Close);
            this.Controls.Add(this.lbl_Recordes);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_AddUser);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgv_InternationalApplications);
            this.Name = "Frm_Manage_InternationalLicense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frm_Manage_InternationalLicense";
            this.Load += new System.EventHandler(this.Frm_Manage_InternationalLicense_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_InternationalApplications)).EndInit();
            this.cms_InternationalApplications.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_InternationalApplications;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_AddUser;
        private System.Windows.Forms.Label lbl_Recordes;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_Close;
        private System.Windows.Forms.ContextMenuStrip cms_InternationalApplications;
        private System.Windows.Forms.ToolStripMenuItem cmsi_showApplication;
        private System.Windows.Forms.ToolStripMenuItem cmsi_showLicense;
        private System.Windows.Forms.ToolStripMenuItem cmsi_showPersonLicensesHistory;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cb_Status;
        private System.Windows.Forms.TextBox tb_FilterInput;
        private System.Windows.Forms.ComboBox cb_FilterBy;
    }
}