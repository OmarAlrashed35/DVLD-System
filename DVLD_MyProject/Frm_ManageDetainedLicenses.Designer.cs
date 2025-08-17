namespace DVLD_MyProject
{
    partial class Frm_ManageDetainedLicenses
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_ManageDetainedLicenses));
            this.label3 = new System.Windows.Forms.Label();
            this.btn_Close = new System.Windows.Forms.Button();
            this.lbl_Recordes = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgv_DetainedLicenses = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pb_Detain = new System.Windows.Forms.PictureBox();
            this.pb_Release = new System.Windows.Forms.PictureBox();
            this.cms_DetainedLicenses = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmsi_showApplication = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsi_showLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsi_showPersonLicensesHistory = new System.Windows.Forms.ToolStripMenuItem();
            this.cms_Item_Release = new System.Windows.Forms.ToolStripMenuItem();
            this.cb_Filter = new System.Windows.Forms.ComboBox();
            this.tb_Search = new System.Windows.Forms.TextBox();
            this.cb_ReleaseStatus = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_DetainedLicenses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Detain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Release)).BeginInit();
            this.cms_DetainedLicenses.SuspendLayout();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(13, 202);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 27);
            this.label3.TabIndex = 53;
            this.label3.Text = "Filtetr By :";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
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
            this.btn_Close.Location = new System.Drawing.Point(1047, 565);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(97, 34);
            this.btn_Close.TabIndex = 49;
            this.btn_Close.Text = "Close";
            this.btn_Close.UseVisualStyleBackColor = false;
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // lbl_Recordes
            // 
            this.lbl_Recordes.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Recordes.Location = new System.Drawing.Point(120, 564);
            this.lbl_Recordes.Name = "lbl_Recordes";
            this.lbl_Recordes.Size = new System.Drawing.Size(99, 34);
            this.lbl_Recordes.TabIndex = 48;
            this.lbl_Recordes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(13, 563);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 34);
            this.label2.TabIndex = 47;
            this.label2.Text = "# Recordes : ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("SF Pro Text", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(306, 130);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(502, 41);
            this.label1.TabIndex = 43;
            this.label1.Text = "List Detained Licenses";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // dgv_DetainedLicenses
            // 
            this.dgv_DetainedLicenses.AllowUserToAddRows = false;
            this.dgv_DetainedLicenses.AllowUserToDeleteRows = false;
            this.dgv_DetainedLicenses.AllowUserToResizeColumns = false;
            this.dgv_DetainedLicenses.AllowUserToResizeRows = false;
            this.dgv_DetainedLicenses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_DetainedLicenses.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DeepSkyBlue;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_DetainedLicenses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_DetainedLicenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_DetainedLicenses.ContextMenuStrip = this.cms_DetainedLicenses;
            this.dgv_DetainedLicenses.Cursor = System.Windows.Forms.Cursors.Default;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightSkyBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.SaddleBrown;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_DetainedLicenses.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_DetainedLicenses.Location = new System.Drawing.Point(17, 235);
            this.dgv_DetainedLicenses.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dgv_DetainedLicenses.MultiSelect = false;
            this.dgv_DetainedLicenses.Name = "dgv_DetainedLicenses";
            this.dgv_DetainedLicenses.ReadOnly = true;
            this.dgv_DetainedLicenses.RowHeadersVisible = false;
            this.dgv_DetainedLicenses.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dgv_DetainedLicenses.RowTemplate.Height = 30;
            this.dgv_DetainedLicenses.RowTemplate.ReadOnly = true;
            this.dgv_DetainedLicenses.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_DetainedLicenses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_DetainedLicenses.Size = new System.Drawing.Size(1127, 323);
            this.dgv_DetainedLicenses.TabIndex = 42;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(475, 10);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(158, 117);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 44;
            this.pictureBox1.TabStop = false;
            // 
            // pb_Detain
            // 
            this.pb_Detain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_Detain.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pb_Detain.Image = ((System.Drawing.Image)(resources.GetObject("pb_Detain.Image")));
            this.pb_Detain.Location = new System.Drawing.Point(1091, 177);
            this.pb_Detain.Name = "pb_Detain";
            this.pb_Detain.Size = new System.Drawing.Size(53, 53);
            this.pb_Detain.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_Detain.TabIndex = 54;
            this.pb_Detain.TabStop = false;
            this.pb_Detain.Click += new System.EventHandler(this.pb_Detain_Click);
            // 
            // pb_Release
            // 
            this.pb_Release.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_Release.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pb_Release.Image = ((System.Drawing.Image)(resources.GetObject("pb_Release.Image")));
            this.pb_Release.Location = new System.Drawing.Point(1019, 176);
            this.pb_Release.Name = "pb_Release";
            this.pb_Release.Size = new System.Drawing.Size(53, 53);
            this.pb_Release.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_Release.TabIndex = 55;
            this.pb_Release.TabStop = false;
            this.pb_Release.Click += new System.EventHandler(this.pb_Release_Click);
            // 
            // cms_DetainedLicenses
            // 
            this.cms_DetainedLicenses.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cms_DetainedLicenses.ImageScalingSize = new System.Drawing.Size(30, 30);
            this.cms_DetainedLicenses.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmsi_showApplication,
            this.cmsi_showLicense,
            this.cmsi_showPersonLicensesHistory,
            this.cms_Item_Release});
            this.cms_DetainedLicenses.Name = "cms_localApplications";
            this.cms_DetainedLicenses.Size = new System.Drawing.Size(318, 148);
            this.cms_DetainedLicenses.Opening += new System.ComponentModel.CancelEventHandler(this.cms_DetainedLicenses_Opening);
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
            // cms_Item_Release
            // 
            this.cms_Item_Release.Image = ((System.Drawing.Image)(resources.GetObject("cms_Item_Release.Image")));
            this.cms_Item_Release.Name = "cms_Item_Release";
            this.cms_Item_Release.Size = new System.Drawing.Size(317, 36);
            this.cms_Item_Release.Text = "Release Detained License";
            this.cms_Item_Release.Click += new System.EventHandler(this.releaseDetainedLicenseToolStripMenuItem_Click);
            // 
            // cb_Filter
            // 
            this.cb_Filter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_Filter.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_Filter.FormattingEnabled = true;
            this.cb_Filter.Items.AddRange(new object[] {
            "None",
            "Detain ID",
            "Is Released",
            "National No",
            "Full Name"});
            this.cb_Filter.Location = new System.Drawing.Point(114, 203);
            this.cb_Filter.Name = "cb_Filter";
            this.cb_Filter.Size = new System.Drawing.Size(188, 24);
            this.cb_Filter.TabIndex = 57;
            this.cb_Filter.SelectedIndexChanged += new System.EventHandler(this.cb_Filter_SelectedIndexChanged);
            // 
            // tb_Search
            // 
            this.tb_Search.Location = new System.Drawing.Point(312, 203);
            this.tb_Search.Multiline = true;
            this.tb_Search.Name = "tb_Search";
            this.tb_Search.Size = new System.Drawing.Size(188, 24);
            this.tb_Search.TabIndex = 58;
            this.tb_Search.Visible = false;
            this.tb_Search.TextChanged += new System.EventHandler(this.tb_Search_TextChanged);
            // 
            // cb_ReleaseStatus
            // 
            this.cb_ReleaseStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_ReleaseStatus.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_ReleaseStatus.FormattingEnabled = true;
            this.cb_ReleaseStatus.Items.AddRange(new object[] {
            "No",
            "Yes"});
            this.cb_ReleaseStatus.Location = new System.Drawing.Point(312, 203);
            this.cb_ReleaseStatus.Name = "cb_ReleaseStatus";
            this.cb_ReleaseStatus.Size = new System.Drawing.Size(82, 24);
            this.cb_ReleaseStatus.TabIndex = 59;
            this.cb_ReleaseStatus.Visible = false;
            this.cb_ReleaseStatus.SelectedIndexChanged += new System.EventHandler(this.cb_ReleaseStatus_SelectedIndexChanged);
            // 
            // Frm_ManageDetainedLicenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btn_Close;
            this.ClientSize = new System.Drawing.Size(1157, 608);
            this.Controls.Add(this.cb_ReleaseStatus);
            this.Controls.Add(this.tb_Search);
            this.Controls.Add(this.cb_Filter);
            this.Controls.Add(this.pb_Release);
            this.Controls.Add(this.pb_Detain);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btn_Close);
            this.Controls.Add(this.lbl_Recordes);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgv_DetainedLicenses);
            this.Name = "Frm_ManageDetainedLicenses";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frm_ManageDetainedLicenses";
            this.Load += new System.EventHandler(this.Frm_ManageDetainedLicenses_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_DetainedLicenses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Detain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Release)).EndInit();
            this.cms_DetainedLicenses.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_Close;
        private System.Windows.Forms.Label lbl_Recordes;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgv_DetainedLicenses;
        private System.Windows.Forms.PictureBox pb_Detain;
        private System.Windows.Forms.PictureBox pb_Release;
        private System.Windows.Forms.ContextMenuStrip cms_DetainedLicenses;
        private System.Windows.Forms.ToolStripMenuItem cmsi_showApplication;
        private System.Windows.Forms.ToolStripMenuItem cmsi_showLicense;
        private System.Windows.Forms.ToolStripMenuItem cmsi_showPersonLicensesHistory;
        private System.Windows.Forms.ToolStripMenuItem cms_Item_Release;
        private System.Windows.Forms.ComboBox cb_Filter;
        private System.Windows.Forms.TextBox tb_Search;
        private System.Windows.Forms.ComboBox cb_ReleaseStatus;
    }
}