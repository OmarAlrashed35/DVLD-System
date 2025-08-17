namespace DVLD_MyProject
{
    partial class Frm_AddNewLocalApplication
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_AddNewLocalApplication));
            this.lbl_FormTitle = new System.Windows.Forms.Label();
            this.btn_Save = new System.Windows.Forms.Button();
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.btn_Next = new System.Windows.Forms.Button();
            this.pnl_PersonInfo = new System.Windows.Forms.Panel();
            this.btn_Back = new System.Windows.Forms.Button();
            this.ctrl_SearchPerson1 = new DVLD_MyProject.UserControls.ctrl_SearchPerson();
            this.pnl_ApplicationInfo = new System.Windows.Forms.Panel();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.cb_LicenseClasses = new System.Windows.Forms.ComboBox();
            this.lbl_CreatedByUser = new System.Windows.Forms.Label();
            this.lbl_AppFee = new System.Windows.Forms.Label();
            this.lbl_ApplicationDate = new System.Windows.Forms.Label();
            this.lbl_NewLDL_AppID = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnl_PersonInfo.SuspendLayout();
            this.pnl_ApplicationInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_FormTitle
            // 
            this.lbl_FormTitle.Font = new System.Drawing.Font("SF Pro Text", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_FormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbl_FormTitle.Location = new System.Drawing.Point(143, 22);
            this.lbl_FormTitle.Name = "lbl_FormTitle";
            this.lbl_FormTitle.Size = new System.Drawing.Size(564, 62);
            this.lbl_FormTitle.TabIndex = 1;
            this.lbl_FormTitle.Text = "New Local License Application";
            this.lbl_FormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Save.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Save.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btn_Save.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Save.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Save.ForeColor = System.Drawing.Color.White;
            this.btn_Save.Location = new System.Drawing.Point(693, 371);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(88, 32);
            this.btn_Save.TabIndex = 2;
            this.btn_Save.Text = "Save";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Visible = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Cancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btn_Cancel.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btn_Cancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btn_Cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Cancel.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Cancel.ForeColor = System.Drawing.Color.White;
            this.btn_Cancel.Location = new System.Drawing.Point(589, 371);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(88, 32);
            this.btn_Cancel.TabIndex = 3;
            this.btn_Cancel.Text = "Close";
            this.btn_Cancel.UseVisualStyleBackColor = false;
            this.btn_Cancel.Visible = false;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // btn_Next
            // 
            this.btn_Next.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Next.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Next.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btn_Next.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btn_Next.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Next.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Next.ForeColor = System.Drawing.Color.White;
            this.btn_Next.Location = new System.Drawing.Point(693, 371);
            this.btn_Next.Name = "btn_Next";
            this.btn_Next.Size = new System.Drawing.Size(88, 32);
            this.btn_Next.TabIndex = 3;
            this.btn_Next.Text = "Next ->";
            this.btn_Next.UseVisualStyleBackColor = false;
            this.btn_Next.Click += new System.EventHandler(this.btn_Next_Click);
            // 
            // pnl_PersonInfo
            // 
            this.pnl_PersonInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_PersonInfo.Controls.Add(this.btn_Back);
            this.pnl_PersonInfo.Controls.Add(this.btn_Next);
            this.pnl_PersonInfo.Controls.Add(this.ctrl_SearchPerson1);
            this.pnl_PersonInfo.Controls.Add(this.btn_Save);
            this.pnl_PersonInfo.Controls.Add(this.btn_Cancel);
            this.pnl_PersonInfo.Location = new System.Drawing.Point(25, 109);
            this.pnl_PersonInfo.Name = "pnl_PersonInfo";
            this.pnl_PersonInfo.Size = new System.Drawing.Size(801, 416);
            this.pnl_PersonInfo.TabIndex = 4;
            // 
            // btn_Back
            // 
            this.btn_Back.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Back.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Back.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btn_Back.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btn_Back.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Back.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Back.ForeColor = System.Drawing.Color.White;
            this.btn_Back.Location = new System.Drawing.Point(12, 371);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(88, 32);
            this.btn_Back.TabIndex = 30;
            this.btn_Back.Text = "<- Back";
            this.btn_Back.UseVisualStyleBackColor = false;
            this.btn_Back.Visible = false;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click);
            // 
            // ctrl_SearchPerson1
            // 
            this.ctrl_SearchPerson1.Location = new System.Drawing.Point(3, 3);
            this.ctrl_SearchPerson1.Name = "ctrl_SearchPerson1";
            this.ctrl_SearchPerson1.Size = new System.Drawing.Size(788, 362);
            this.ctrl_SearchPerson1.TabIndex = 0;
            // 
            // pnl_ApplicationInfo
            // 
            this.pnl_ApplicationInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_ApplicationInfo.Controls.Add(this.pictureBox5);
            this.pnl_ApplicationInfo.Controls.Add(this.pictureBox4);
            this.pnl_ApplicationInfo.Controls.Add(this.pictureBox3);
            this.pnl_ApplicationInfo.Controls.Add(this.pictureBox2);
            this.pnl_ApplicationInfo.Controls.Add(this.pictureBox1);
            this.pnl_ApplicationInfo.Controls.Add(this.cb_LicenseClasses);
            this.pnl_ApplicationInfo.Controls.Add(this.lbl_CreatedByUser);
            this.pnl_ApplicationInfo.Controls.Add(this.lbl_AppFee);
            this.pnl_ApplicationInfo.Controls.Add(this.lbl_ApplicationDate);
            this.pnl_ApplicationInfo.Controls.Add(this.lbl_NewLDL_AppID);
            this.pnl_ApplicationInfo.Controls.Add(this.label5);
            this.pnl_ApplicationInfo.Controls.Add(this.label4);
            this.pnl_ApplicationInfo.Controls.Add(this.label3);
            this.pnl_ApplicationInfo.Controls.Add(this.label2);
            this.pnl_ApplicationInfo.Controls.Add(this.label1);
            this.pnl_ApplicationInfo.Location = new System.Drawing.Point(25, 109);
            this.pnl_ApplicationInfo.Name = "pnl_ApplicationInfo";
            this.pnl_ApplicationInfo.Size = new System.Drawing.Size(801, 360);
            this.pnl_ApplicationInfo.TabIndex = 5;
            this.pnl_ApplicationInfo.Visible = false;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(304, 266);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(30, 30);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 29;
            this.pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(304, 214);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(30, 30);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 28;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(304, 159);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(30, 30);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 27;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(304, 104);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(30, 30);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 26;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(304, 49);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(30, 30);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 25;
            this.pictureBox1.TabStop = false;
            // 
            // cb_LicenseClasses
            // 
            this.cb_LicenseClasses.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_LicenseClasses.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_LicenseClasses.FormattingEnabled = true;
            this.cb_LicenseClasses.Location = new System.Drawing.Point(351, 164);
            this.cb_LicenseClasses.Name = "cb_LicenseClasses";
            this.cb_LicenseClasses.Size = new System.Drawing.Size(266, 27);
            this.cb_LicenseClasses.TabIndex = 24;
            // 
            // lbl_CreatedByUser
            // 
            this.lbl_CreatedByUser.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_CreatedByUser.Location = new System.Drawing.Point(348, 266);
            this.lbl_CreatedByUser.Name = "lbl_CreatedByUser";
            this.lbl_CreatedByUser.Size = new System.Drawing.Size(120, 33);
            this.lbl_CreatedByUser.TabIndex = 23;
            this.lbl_CreatedByUser.Text = "-";
            this.lbl_CreatedByUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_AppFee
            // 
            this.lbl_AppFee.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_AppFee.Location = new System.Drawing.Point(348, 211);
            this.lbl_AppFee.Name = "lbl_AppFee";
            this.lbl_AppFee.Size = new System.Drawing.Size(120, 33);
            this.lbl_AppFee.TabIndex = 22;
            this.lbl_AppFee.Text = "-";
            this.lbl_AppFee.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_ApplicationDate
            // 
            this.lbl_ApplicationDate.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ApplicationDate.Location = new System.Drawing.Point(348, 101);
            this.lbl_ApplicationDate.Name = "lbl_ApplicationDate";
            this.lbl_ApplicationDate.Size = new System.Drawing.Size(120, 33);
            this.lbl_ApplicationDate.TabIndex = 21;
            this.lbl_ApplicationDate.Text = "-";
            this.lbl_ApplicationDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_NewLDL_AppID
            // 
            this.lbl_NewLDL_AppID.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_NewLDL_AppID.Location = new System.Drawing.Point(348, 46);
            this.lbl_NewLDL_AppID.Name = "lbl_NewLDL_AppID";
            this.lbl_NewLDL_AppID.Size = new System.Drawing.Size(120, 33);
            this.lbl_NewLDL_AppID.TabIndex = 20;
            this.lbl_NewLDL_AppID.Text = "-";
            this.lbl_NewLDL_AppID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(178, 266);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(120, 33);
            this.label5.TabIndex = 19;
            this.label5.Text = "Created By :";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(178, 211);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 33);
            this.label4.TabIndex = 18;
            this.label4.Text = "App Fee :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(159, 156);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(139, 33);
            this.label3.TabIndex = 17;
            this.label3.Text = "License Class :";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(135, 101);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(163, 33);
            this.label2.TabIndex = 16;
            this.label2.Text = "Application Date :";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(178, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 33);
            this.label1.TabIndex = 15;
            this.label1.Text = "LDL_AppID :";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Frm_AddNewLocalApplication
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btn_Cancel;
            this.ClientSize = new System.Drawing.Size(847, 544);
            this.Controls.Add(this.pnl_ApplicationInfo);
            this.Controls.Add(this.pnl_PersonInfo);
            this.Controls.Add(this.lbl_FormTitle);
            this.Name = "Frm_AddNewLocalApplication";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frm_AddNewLocalApplication";
            this.Load += new System.EventHandler(this.Frm_AddNewLocalApplication_Load);
            this.pnl_PersonInfo.ResumeLayout(false);
            this.pnl_ApplicationInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_Next;
        private System.Windows.Forms.Label lbl_FormTitle;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.Button btn_Cancel;
        private System.Windows.Forms.Panel pnl_PersonInfo;
        private UserControls.ctrl_SearchPerson ctrl_SearchPerson1;
        private System.Windows.Forms.Panel pnl_ApplicationInfo;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ComboBox cb_LicenseClasses;
        private System.Windows.Forms.Label lbl_CreatedByUser;
        private System.Windows.Forms.Label lbl_AppFee;
        private System.Windows.Forms.Label lbl_ApplicationDate;
        private System.Windows.Forms.Label lbl_NewLDL_AppID;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_Back;
    }
}