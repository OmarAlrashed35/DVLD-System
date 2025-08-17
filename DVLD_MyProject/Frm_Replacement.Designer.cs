namespace DVLD_MyProject
{
    partial class Frm_Replacement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Replacement));
            this.lbl_Title = new System.Windows.Forms.Label();
            this.ctrl_LicenseCard_WithFilter1 = new DVLD_MyProject.UserControls.Ctrl_LicenseCard_WithFilter();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.pictureBox8 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbl_CreatedBy = new System.Windows.Forms.Label();
            this.lbl_OldLicenseID = new System.Windows.Forms.Label();
            this.lbl_ٌReplaced_LicenseID = new System.Windows.Forms.Label();
            this.lbl_ApplicationFess = new System.Windows.Forms.Label();
            this.lbl_AppDate = new System.Windows.Forms.Label();
            this.lbl_R_AppID = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.btn_Close = new System.Windows.Forms.Button();
            this.btn_IssueReplacement = new System.Windows.Forms.Button();
            this.btn_ShowInfo = new System.Windows.Forms.Button();
            this.btn_ShowHistory = new System.Windows.Forms.Button();
            this.gb_ReplacementFor = new System.Windows.Forms.GroupBox();
            this.rb_LostLicense = new System.Windows.Forms.RadioButton();
            this.rb_DamagedLicense = new System.Windows.Forms.RadioButton();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.gb_ReplacementFor.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_Title
            // 
            this.lbl_Title.Font = new System.Drawing.Font("SF Pro Text", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbl_Title.Location = new System.Drawing.Point(74, 20);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Size = new System.Drawing.Size(593, 40);
            this.lbl_Title.TabIndex = 11;
            this.lbl_Title.Text = "Replacement For Damaged License";
            this.lbl_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ctrl_LicenseCard_WithFilter1
            // 
            this.ctrl_LicenseCard_WithFilter1.BackColor = System.Drawing.Color.White;
            this.ctrl_LicenseCard_WithFilter1.Location = new System.Drawing.Point(9, 74);
            this.ctrl_LicenseCard_WithFilter1.Name = "ctrl_LicenseCard_WithFilter1";
            this.ctrl_LicenseCard_WithFilter1.Size = new System.Drawing.Size(747, 417);
            this.ctrl_LicenseCard_WithFilter1.TabIndex = 12;
            this.ctrl_LicenseCard_WithFilter1.OnLicenseFound += new System.Action<int>(this.ctrl_LicenseCard_WithFilter1_OnLicenseFound);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.pictureBox5);
            this.groupBox1.Controls.Add(this.pictureBox7);
            this.groupBox1.Controls.Add(this.pictureBox8);
            this.groupBox1.Controls.Add(this.pictureBox4);
            this.groupBox1.Controls.Add(this.pictureBox2);
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.lbl_CreatedBy);
            this.groupBox1.Controls.Add(this.lbl_OldLicenseID);
            this.groupBox1.Controls.Add(this.lbl_ٌReplaced_LicenseID);
            this.groupBox1.Controls.Add(this.lbl_ApplicationFess);
            this.groupBox1.Controls.Add(this.lbl_AppDate);
            this.groupBox1.Controls.Add(this.lbl_R_AppID);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Location = new System.Drawing.Point(12, 492);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(739, 170);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Application New License Info";
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(539, 124);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(25, 25);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 71;
            this.pictureBox5.TabStop = false;
            // 
            // pictureBox7
            // 
            this.pictureBox7.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox7.Image")));
            this.pictureBox7.Location = new System.Drawing.Point(539, 80);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(25, 25);
            this.pictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox7.TabIndex = 69;
            this.pictureBox7.TabStop = false;
            // 
            // pictureBox8
            // 
            this.pictureBox8.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox8.Image")));
            this.pictureBox8.Location = new System.Drawing.Point(539, 33);
            this.pictureBox8.Name = "pictureBox8";
            this.pictureBox8.Size = new System.Drawing.Size(25, 25);
            this.pictureBox8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox8.TabIndex = 68;
            this.pictureBox8.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(161, 124);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(25, 25);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 67;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(161, 82);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(25, 25);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 65;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(161, 33);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(25, 25);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 64;
            this.pictureBox1.TabStop = false;
            // 
            // lbl_CreatedBy
            // 
            this.lbl_CreatedBy.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_CreatedBy.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_CreatedBy.Location = new System.Drawing.Point(570, 122);
            this.lbl_CreatedBy.Name = "lbl_CreatedBy";
            this.lbl_CreatedBy.Size = new System.Drawing.Size(157, 27);
            this.lbl_CreatedBy.TabIndex = 63;
            this.lbl_CreatedBy.Text = "-";
            this.lbl_CreatedBy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_OldLicenseID
            // 
            this.lbl_OldLicenseID.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_OldLicenseID.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_OldLicenseID.Location = new System.Drawing.Point(570, 78);
            this.lbl_OldLicenseID.Name = "lbl_OldLicenseID";
            this.lbl_OldLicenseID.Size = new System.Drawing.Size(157, 27);
            this.lbl_OldLicenseID.TabIndex = 61;
            this.lbl_OldLicenseID.Text = "-";
            this.lbl_OldLicenseID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_ٌReplaced_LicenseID
            // 
            this.lbl_ٌReplaced_LicenseID.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ٌReplaced_LicenseID.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_ٌReplaced_LicenseID.Location = new System.Drawing.Point(570, 31);
            this.lbl_ٌReplaced_LicenseID.Name = "lbl_ٌReplaced_LicenseID";
            this.lbl_ٌReplaced_LicenseID.Size = new System.Drawing.Size(153, 27);
            this.lbl_ٌReplaced_LicenseID.TabIndex = 60;
            this.lbl_ٌReplaced_LicenseID.Text = "-";
            this.lbl_ٌReplaced_LicenseID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_ApplicationFess
            // 
            this.lbl_ApplicationFess.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ApplicationFess.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_ApplicationFess.Location = new System.Drawing.Point(198, 122);
            this.lbl_ApplicationFess.Name = "lbl_ApplicationFess";
            this.lbl_ApplicationFess.Size = new System.Drawing.Size(157, 27);
            this.lbl_ApplicationFess.TabIndex = 59;
            this.lbl_ApplicationFess.Text = "-";
            this.lbl_ApplicationFess.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_AppDate
            // 
            this.lbl_AppDate.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_AppDate.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_AppDate.Location = new System.Drawing.Point(198, 80);
            this.lbl_AppDate.Name = "lbl_AppDate";
            this.lbl_AppDate.Size = new System.Drawing.Size(157, 27);
            this.lbl_AppDate.TabIndex = 57;
            this.lbl_AppDate.Text = "-";
            this.lbl_AppDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_R_AppID
            // 
            this.lbl_R_AppID.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_R_AppID.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_R_AppID.Location = new System.Drawing.Point(198, 31);
            this.lbl_R_AppID.Name = "lbl_R_AppID";
            this.lbl_R_AppID.Size = new System.Drawing.Size(157, 27);
            this.lbl_R_AppID.TabIndex = 56;
            this.lbl_R_AppID.Text = "-";
            this.lbl_R_AppID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label5.Location = new System.Drawing.Point(361, 122);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(157, 27);
            this.label5.TabIndex = 55;
            this.label5.Text = "Created By :";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label7.Location = new System.Drawing.Point(361, 80);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(157, 27);
            this.label7.TabIndex = 53;
            this.label7.Text = "Old License_ID :";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label8.Location = new System.Drawing.Point(361, 31);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(189, 27);
            this.label8.TabIndex = 52;
            this.label8.Text = "Replaced License_ID :";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label4.Location = new System.Drawing.Point(6, 122);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(157, 27);
            this.label4.TabIndex = 51;
            this.label4.Text = "Application Fees :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label2.Location = new System.Drawing.Point(6, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(157, 27);
            this.label2.TabIndex = 49;
            this.label2.Text = "Application Date :";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label9.Location = new System.Drawing.Point(6, 31);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(157, 27);
            this.label9.TabIndex = 48;
            this.label9.Text = "R.Application_ID :";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.btn_Close.Location = new System.Drawing.Point(471, 670);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(79, 35);
            this.btn_Close.TabIndex = 17;
            this.btn_Close.Text = "Close";
            this.btn_Close.UseVisualStyleBackColor = false;
            // 
            // btn_IssueReplacement
            // 
            this.btn_IssueReplacement.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_IssueReplacement.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_IssueReplacement.Enabled = false;
            this.btn_IssueReplacement.FlatAppearance.BorderSize = 0;
            this.btn_IssueReplacement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_IssueReplacement.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_IssueReplacement.ForeColor = System.Drawing.Color.White;
            this.btn_IssueReplacement.Image = ((System.Drawing.Image)(resources.GetObject("btn_IssueReplacement.Image")));
            this.btn_IssueReplacement.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_IssueReplacement.Location = new System.Drawing.Point(556, 670);
            this.btn_IssueReplacement.Name = "btn_IssueReplacement";
            this.btn_IssueReplacement.Size = new System.Drawing.Size(194, 35);
            this.btn_IssueReplacement.TabIndex = 16;
            this.btn_IssueReplacement.Text = "Issue Replacement";
            this.btn_IssueReplacement.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_IssueReplacement.UseVisualStyleBackColor = false;
            this.btn_IssueReplacement.Click += new System.EventHandler(this.btn_IssueReplacement_Click);
            // 
            // btn_ShowInfo
            // 
            this.btn_ShowInfo.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_ShowInfo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_ShowInfo.Enabled = false;
            this.btn_ShowInfo.FlatAppearance.BorderSize = 0;
            this.btn_ShowInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ShowInfo.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ShowInfo.ForeColor = System.Drawing.Color.White;
            this.btn_ShowInfo.Location = new System.Drawing.Point(167, 680);
            this.btn_ShowInfo.Name = "btn_ShowInfo";
            this.btn_ShowInfo.Size = new System.Drawing.Size(149, 22);
            this.btn_ShowInfo.TabIndex = 15;
            this.btn_ShowInfo.Text = "Show License Info";
            this.btn_ShowInfo.UseVisualStyleBackColor = false;
            this.btn_ShowInfo.Click += new System.EventHandler(this.btn_ShowInfo_Click);
            // 
            // btn_ShowHistory
            // 
            this.btn_ShowHistory.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_ShowHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_ShowHistory.Enabled = false;
            this.btn_ShowHistory.FlatAppearance.BorderSize = 0;
            this.btn_ShowHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ShowHistory.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ShowHistory.ForeColor = System.Drawing.Color.White;
            this.btn_ShowHistory.Location = new System.Drawing.Point(12, 680);
            this.btn_ShowHistory.Name = "btn_ShowHistory";
            this.btn_ShowHistory.Size = new System.Drawing.Size(149, 22);
            this.btn_ShowHistory.TabIndex = 14;
            this.btn_ShowHistory.Text = "Show License History";
            this.btn_ShowHistory.UseVisualStyleBackColor = false;
            this.btn_ShowHistory.Click += new System.EventHandler(this.btn_ShowHistory_Click);
            // 
            // gb_ReplacementFor
            // 
            this.gb_ReplacementFor.Controls.Add(this.rb_LostLicense);
            this.gb_ReplacementFor.Controls.Add(this.rb_DamagedLicense);
            this.gb_ReplacementFor.Location = new System.Drawing.Point(494, 86);
            this.gb_ReplacementFor.Name = "gb_ReplacementFor";
            this.gb_ReplacementFor.Size = new System.Drawing.Size(245, 50);
            this.gb_ReplacementFor.TabIndex = 18;
            this.gb_ReplacementFor.TabStop = false;
            this.gb_ReplacementFor.Text = "Replacement For";
            // 
            // rb_LostLicense
            // 
            this.rb_LostLicense.AutoSize = true;
            this.rb_LostLicense.Location = new System.Drawing.Point(150, 19);
            this.rb_LostLicense.Name = "rb_LostLicense";
            this.rb_LostLicense.Size = new System.Drawing.Size(83, 17);
            this.rb_LostLicense.TabIndex = 1;
            this.rb_LostLicense.Text = "Lost License";
            this.rb_LostLicense.UseVisualStyleBackColor = true;
            // 
            // rb_DamagedLicense
            // 
            this.rb_DamagedLicense.AutoSize = true;
            this.rb_DamagedLicense.Checked = true;
            this.rb_DamagedLicense.Location = new System.Drawing.Point(6, 19);
            this.rb_DamagedLicense.Name = "rb_DamagedLicense";
            this.rb_DamagedLicense.Size = new System.Drawing.Size(108, 17);
            this.rb_DamagedLicense.TabIndex = 0;
            this.rb_DamagedLicense.TabStop = true;
            this.rb_DamagedLicense.Text = "Damaged License";
            this.rb_DamagedLicense.UseVisualStyleBackColor = true;
            this.rb_DamagedLicense.CheckedChanged += new System.EventHandler(this.rb_DamagedLicense_CheckedChanged);
            // 
            // Frm_Replacement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(762, 714);
            this.Controls.Add(this.gb_ReplacementFor);
            this.Controls.Add(this.btn_Close);
            this.Controls.Add(this.btn_IssueReplacement);
            this.Controls.Add(this.btn_ShowInfo);
            this.Controls.Add(this.btn_ShowHistory);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.ctrl_LicenseCard_WithFilter1);
            this.Controls.Add(this.lbl_Title);
            this.Name = "Frm_Replacement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frm_Replacement";
            this.Load += new System.EventHandler(this.Frm_Replacement_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.gb_ReplacementFor.ResumeLayout(false);
            this.gb_ReplacementFor.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbl_Title;
        private UserControls.Ctrl_LicenseCard_WithFilter ctrl_LicenseCard_WithFilter1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.PictureBox pictureBox8;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbl_CreatedBy;
        private System.Windows.Forms.Label lbl_OldLicenseID;
        private System.Windows.Forms.Label lbl_ٌReplaced_LicenseID;
        private System.Windows.Forms.Label lbl_ApplicationFess;
        private System.Windows.Forms.Label lbl_AppDate;
        private System.Windows.Forms.Label lbl_R_AppID;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btn_Close;
        private System.Windows.Forms.Button btn_IssueReplacement;
        private System.Windows.Forms.Button btn_ShowInfo;
        private System.Windows.Forms.Button btn_ShowHistory;
        private System.Windows.Forms.GroupBox gb_ReplacementFor;
        private System.Windows.Forms.RadioButton rb_LostLicense;
        private System.Windows.Forms.RadioButton rb_DamagedLicense;
    }
}