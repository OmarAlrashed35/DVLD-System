namespace DVLD_MyProject
{
    partial class Frm_Detain_Release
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Detain_Release));
            this.lbl_Title = new System.Windows.Forms.Label();
            this.ctrl_LicenseCard_WithFilter1 = new DVLD_MyProject.UserControls.Ctrl_LicenseCard_WithFilter();
            this.gb_Detain = new System.Windows.Forms.GroupBox();
            this.tb_FineFees = new System.Windows.Forms.TextBox();
            this.pictureBox9 = new System.Windows.Forms.PictureBox();
            this.label11 = new System.Windows.Forms.Label();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox8 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbl_CreatedBy = new System.Windows.Forms.Label();
            this.lbl_LicenseID = new System.Windows.Forms.Label();
            this.lbl_DetainDate = new System.Windows.Forms.Label();
            this.lbl_Detain_ID = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.btn_Close = new System.Windows.Forms.Button();
            this.btn_Detain = new System.Windows.Forms.Button();
            this.btn_ShowInfo = new System.Windows.Forms.Button();
            this.btn_ShowHistory = new System.Windows.Forms.Button();
            this.pictureBox12 = new System.Windows.Forms.PictureBox();
            this.lbl_TotalFess = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.gb_Release = new System.Windows.Forms.GroupBox();
            this.pictureBox11 = new System.Windows.Forms.PictureBox();
            this.lbl_ApplicationFees = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.lbl_FineFees_Release = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.pictureBox10 = new System.Windows.Forms.PictureBox();
            this.lbl_CreatedByID_R_Info = new System.Windows.Forms.Label();
            this.lbl_LicenseID_R_Info = new System.Windows.Forms.Label();
            this.lbl_DetainDate_R_Info = new System.Windows.Forms.Label();
            this.lbl_DetainID_R_Info = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.pictureBox13 = new System.Windows.Forms.PictureBox();
            this.lbl_ReleaseApp_ID = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.gb_Detain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox12)).BeginInit();
            this.gb_Release.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox13)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_Title
            // 
            this.lbl_Title.Font = new System.Drawing.Font("SF Pro Text", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbl_Title.Location = new System.Drawing.Point(95, 19);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Size = new System.Drawing.Size(593, 40);
            this.lbl_Title.TabIndex = 11;
            this.lbl_Title.Text = "Detain License";
            this.lbl_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ctrl_LicenseCard_WithFilter1
            // 
            this.ctrl_LicenseCard_WithFilter1.BackColor = System.Drawing.Color.White;
            this.ctrl_LicenseCard_WithFilter1.Location = new System.Drawing.Point(7, 75);
            this.ctrl_LicenseCard_WithFilter1.Name = "ctrl_LicenseCard_WithFilter1";
            this.ctrl_LicenseCard_WithFilter1.Size = new System.Drawing.Size(746, 419);
            this.ctrl_LicenseCard_WithFilter1.TabIndex = 12;
            this.ctrl_LicenseCard_WithFilter1.OnLicenseFound += new System.Action<int>(this.ctrl_LicenseCard_WithFilter1_OnLicenseFound);
            // 
            // gb_Detain
            // 
            this.gb_Detain.Controls.Add(this.tb_FineFees);
            this.gb_Detain.Controls.Add(this.pictureBox9);
            this.gb_Detain.Controls.Add(this.label11);
            this.gb_Detain.Controls.Add(this.pictureBox5);
            this.gb_Detain.Controls.Add(this.pictureBox8);
            this.gb_Detain.Controls.Add(this.pictureBox2);
            this.gb_Detain.Controls.Add(this.pictureBox1);
            this.gb_Detain.Controls.Add(this.lbl_CreatedBy);
            this.gb_Detain.Controls.Add(this.lbl_LicenseID);
            this.gb_Detain.Controls.Add(this.lbl_DetainDate);
            this.gb_Detain.Controls.Add(this.lbl_Detain_ID);
            this.gb_Detain.Controls.Add(this.label5);
            this.gb_Detain.Controls.Add(this.label8);
            this.gb_Detain.Controls.Add(this.label2);
            this.gb_Detain.Controls.Add(this.label9);
            this.gb_Detain.Location = new System.Drawing.Point(11, 490);
            this.gb_Detain.Name = "gb_Detain";
            this.gb_Detain.Size = new System.Drawing.Size(739, 171);
            this.gb_Detain.TabIndex = 13;
            this.gb_Detain.TabStop = false;
            this.gb_Detain.Text = "Detain Info";
            // 
            // tb_FineFees
            // 
            this.tb_FineFees.Enabled = false;
            this.tb_FineFees.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_FineFees.Location = new System.Drawing.Point(198, 131);
            this.tb_FineFees.Multiline = true;
            this.tb_FineFees.Name = "tb_FineFees";
            this.tb_FineFees.Size = new System.Drawing.Size(157, 27);
            this.tb_FineFees.TabIndex = 75;
            this.tb_FineFees.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_FineFees_KeyPress);
            // 
            // pictureBox9
            // 
            this.pictureBox9.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox9.Image")));
            this.pictureBox9.Location = new System.Drawing.Point(161, 133);
            this.pictureBox9.Name = "pictureBox9";
            this.pictureBox9.Size = new System.Drawing.Size(25, 25);
            this.pictureBox9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox9.TabIndex = 74;
            this.pictureBox9.TabStop = false;
            // 
            // label11
            // 
            this.label11.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label11.Location = new System.Drawing.Point(6, 131);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(157, 27);
            this.label11.TabIndex = 72;
            this.label11.Text = "Fine Fees :";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(539, 82);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(25, 25);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 71;
            this.pictureBox5.TabStop = false;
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
            this.lbl_CreatedBy.Location = new System.Drawing.Point(570, 80);
            this.lbl_CreatedBy.Name = "lbl_CreatedBy";
            this.lbl_CreatedBy.Size = new System.Drawing.Size(157, 27);
            this.lbl_CreatedBy.TabIndex = 63;
            this.lbl_CreatedBy.Text = "-";
            this.lbl_CreatedBy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_LicenseID
            // 
            this.lbl_LicenseID.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_LicenseID.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_LicenseID.Location = new System.Drawing.Point(570, 31);
            this.lbl_LicenseID.Name = "lbl_LicenseID";
            this.lbl_LicenseID.Size = new System.Drawing.Size(153, 27);
            this.lbl_LicenseID.TabIndex = 60;
            this.lbl_LicenseID.Text = "-";
            this.lbl_LicenseID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_DetainDate
            // 
            this.lbl_DetainDate.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_DetainDate.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_DetainDate.Location = new System.Drawing.Point(198, 80);
            this.lbl_DetainDate.Name = "lbl_DetainDate";
            this.lbl_DetainDate.Size = new System.Drawing.Size(157, 27);
            this.lbl_DetainDate.TabIndex = 57;
            this.lbl_DetainDate.Text = "-";
            this.lbl_DetainDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Detain_ID
            // 
            this.lbl_Detain_ID.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Detain_ID.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_Detain_ID.Location = new System.Drawing.Point(198, 31);
            this.lbl_Detain_ID.Name = "lbl_Detain_ID";
            this.lbl_Detain_ID.Size = new System.Drawing.Size(157, 27);
            this.lbl_Detain_ID.TabIndex = 56;
            this.lbl_Detain_ID.Text = "-";
            this.lbl_Detain_ID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label5.Location = new System.Drawing.Point(361, 80);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(157, 27);
            this.label5.TabIndex = 55;
            this.label5.Text = "Created By :";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label8.Location = new System.Drawing.Point(361, 31);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(189, 27);
            this.label8.TabIndex = 52;
            this.label8.Text = "License_ID :";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label2.Location = new System.Drawing.Point(6, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(157, 27);
            this.label2.TabIndex = 49;
            this.label2.Text = "Detain Date :";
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
            this.label9.Text = "Detain_ID :";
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
            this.btn_Close.Location = new System.Drawing.Point(531, 692);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(101, 35);
            this.btn_Close.TabIndex = 17;
            this.btn_Close.Text = "Close";
            this.btn_Close.UseVisualStyleBackColor = false;
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // btn_Detain
            // 
            this.btn_Detain.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Detain.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Detain.Enabled = false;
            this.btn_Detain.FlatAppearance.BorderSize = 0;
            this.btn_Detain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Detain.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Detain.ForeColor = System.Drawing.Color.White;
            this.btn_Detain.Image = ((System.Drawing.Image)(resources.GetObject("btn_Detain.Image")));
            this.btn_Detain.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Detain.Location = new System.Drawing.Point(648, 692);
            this.btn_Detain.Name = "btn_Detain";
            this.btn_Detain.Size = new System.Drawing.Size(101, 35);
            this.btn_Detain.TabIndex = 16;
            this.btn_Detain.Text = "Detain";
            this.btn_Detain.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_Detain.UseVisualStyleBackColor = false;
            this.btn_Detain.Click += new System.EventHandler(this.btn_Detain_Click);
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
            this.btn_ShowInfo.Location = new System.Drawing.Point(166, 702);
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
            this.btn_ShowHistory.Location = new System.Drawing.Point(11, 702);
            this.btn_ShowHistory.Name = "btn_ShowHistory";
            this.btn_ShowHistory.Size = new System.Drawing.Size(149, 22);
            this.btn_ShowHistory.TabIndex = 14;
            this.btn_ShowHistory.Text = "Show License History";
            this.btn_ShowHistory.UseVisualStyleBackColor = false;
            this.btn_ShowHistory.Click += new System.EventHandler(this.btn_ShowHistory_Click);
            // 
            // pictureBox12
            // 
            this.pictureBox12.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox12.Image")));
            this.pictureBox12.Location = new System.Drawing.Point(162, 156);
            this.pictureBox12.Name = "pictureBox12";
            this.pictureBox12.Size = new System.Drawing.Size(25, 25);
            this.pictureBox12.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox12.TabIndex = 81;
            this.pictureBox12.TabStop = false;
            // 
            // lbl_TotalFess
            // 
            this.lbl_TotalFess.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_TotalFess.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_TotalFess.Location = new System.Drawing.Point(199, 154);
            this.lbl_TotalFess.Name = "lbl_TotalFess";
            this.lbl_TotalFess.Size = new System.Drawing.Size(157, 27);
            this.lbl_TotalFess.TabIndex = 80;
            this.lbl_TotalFess.Text = "-";
            this.lbl_TotalFess.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label18
            // 
            this.label18.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label18.Location = new System.Drawing.Point(7, 154);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(149, 27);
            this.label18.TabIndex = 79;
            this.label18.Text = "Total Fees :";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gb_Release
            // 
            this.gb_Release.Controls.Add(this.pictureBox13);
            this.gb_Release.Controls.Add(this.lbl_ReleaseApp_ID);
            this.gb_Release.Controls.Add(this.label4);
            this.gb_Release.Controls.Add(this.pictureBox11);
            this.gb_Release.Controls.Add(this.pictureBox12);
            this.gb_Release.Controls.Add(this.lbl_ApplicationFees);
            this.gb_Release.Controls.Add(this.label16);
            this.gb_Release.Controls.Add(this.lbl_TotalFess);
            this.gb_Release.Controls.Add(this.lbl_FineFees_Release);
            this.gb_Release.Controls.Add(this.pictureBox3);
            this.gb_Release.Controls.Add(this.label18);
            this.gb_Release.Controls.Add(this.label1);
            this.gb_Release.Controls.Add(this.pictureBox4);
            this.gb_Release.Controls.Add(this.pictureBox6);
            this.gb_Release.Controls.Add(this.pictureBox7);
            this.gb_Release.Controls.Add(this.pictureBox10);
            this.gb_Release.Controls.Add(this.lbl_CreatedByID_R_Info);
            this.gb_Release.Controls.Add(this.lbl_LicenseID_R_Info);
            this.gb_Release.Controls.Add(this.lbl_DetainDate_R_Info);
            this.gb_Release.Controls.Add(this.lbl_DetainID_R_Info);
            this.gb_Release.Controls.Add(this.label10);
            this.gb_Release.Controls.Add(this.label12);
            this.gb_Release.Controls.Add(this.label13);
            this.gb_Release.Controls.Add(this.label14);
            this.gb_Release.Location = new System.Drawing.Point(12, 490);
            this.gb_Release.Name = "gb_Release";
            this.gb_Release.Size = new System.Drawing.Size(739, 194);
            this.gb_Release.TabIndex = 82;
            this.gb_Release.TabStop = false;
            this.gb_Release.Text = "Release Info";
            this.gb_Release.Visible = false;
            // 
            // pictureBox11
            // 
            this.pictureBox11.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox11.Image")));
            this.pictureBox11.Location = new System.Drawing.Point(162, 115);
            this.pictureBox11.Name = "pictureBox11";
            this.pictureBox11.Size = new System.Drawing.Size(25, 25);
            this.pictureBox11.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox11.TabIndex = 78;
            this.pictureBox11.TabStop = false;
            // 
            // lbl_ApplicationFees
            // 
            this.lbl_ApplicationFees.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ApplicationFees.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_ApplicationFees.Location = new System.Drawing.Point(199, 113);
            this.lbl_ApplicationFees.Name = "lbl_ApplicationFees";
            this.lbl_ApplicationFees.Size = new System.Drawing.Size(157, 27);
            this.lbl_ApplicationFees.TabIndex = 77;
            this.lbl_ApplicationFees.Text = "-";
            this.lbl_ApplicationFees.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label16
            // 
            this.label16.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label16.Location = new System.Drawing.Point(7, 113);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(149, 27);
            this.label16.TabIndex = 76;
            this.label16.Text = "Application Fees :";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_FineFees_Release
            // 
            this.lbl_FineFees_Release.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_FineFees_Release.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_FineFees_Release.Location = new System.Drawing.Point(560, 113);
            this.lbl_FineFees_Release.Name = "lbl_FineFees_Release";
            this.lbl_FineFees_Release.Size = new System.Drawing.Size(167, 27);
            this.lbl_FineFees_Release.TabIndex = 75;
            this.lbl_FineFees_Release.Text = "-";
            this.lbl_FineFees_Release.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(517, 114);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(25, 25);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 74;
            this.pictureBox3.TabStop = false;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label1.Location = new System.Drawing.Point(362, 113);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(149, 27);
            this.label1.TabIndex = 72;
            this.label1.Text = "Fine Fees :";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(517, 80);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(25, 25);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 71;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox6
            // 
            this.pictureBox6.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox6.Image")));
            this.pictureBox6.Location = new System.Drawing.Point(517, 32);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(25, 25);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox6.TabIndex = 68;
            this.pictureBox6.TabStop = false;
            // 
            // pictureBox7
            // 
            this.pictureBox7.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox7.Image")));
            this.pictureBox7.Location = new System.Drawing.Point(161, 74);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(25, 25);
            this.pictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox7.TabIndex = 65;
            this.pictureBox7.TabStop = false;
            // 
            // pictureBox10
            // 
            this.pictureBox10.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox10.Image")));
            this.pictureBox10.Location = new System.Drawing.Point(161, 33);
            this.pictureBox10.Name = "pictureBox10";
            this.pictureBox10.Size = new System.Drawing.Size(25, 25);
            this.pictureBox10.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox10.TabIndex = 64;
            this.pictureBox10.TabStop = false;
            // 
            // lbl_CreatedByID_R_Info
            // 
            this.lbl_CreatedByID_R_Info.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_CreatedByID_R_Info.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_CreatedByID_R_Info.Location = new System.Drawing.Point(560, 72);
            this.lbl_CreatedByID_R_Info.Name = "lbl_CreatedByID_R_Info";
            this.lbl_CreatedByID_R_Info.Size = new System.Drawing.Size(167, 27);
            this.lbl_CreatedByID_R_Info.TabIndex = 63;
            this.lbl_CreatedByID_R_Info.Text = "-";
            this.lbl_CreatedByID_R_Info.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_LicenseID_R_Info
            // 
            this.lbl_LicenseID_R_Info.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_LicenseID_R_Info.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_LicenseID_R_Info.Location = new System.Drawing.Point(560, 31);
            this.lbl_LicenseID_R_Info.Name = "lbl_LicenseID_R_Info";
            this.lbl_LicenseID_R_Info.Size = new System.Drawing.Size(167, 27);
            this.lbl_LicenseID_R_Info.TabIndex = 60;
            this.lbl_LicenseID_R_Info.Text = "-";
            this.lbl_LicenseID_R_Info.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_DetainDate_R_Info
            // 
            this.lbl_DetainDate_R_Info.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_DetainDate_R_Info.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_DetainDate_R_Info.Location = new System.Drawing.Point(198, 72);
            this.lbl_DetainDate_R_Info.Name = "lbl_DetainDate_R_Info";
            this.lbl_DetainDate_R_Info.Size = new System.Drawing.Size(157, 27);
            this.lbl_DetainDate_R_Info.TabIndex = 57;
            this.lbl_DetainDate_R_Info.Text = "-";
            this.lbl_DetainDate_R_Info.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_DetainID_R_Info
            // 
            this.lbl_DetainID_R_Info.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_DetainID_R_Info.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_DetainID_R_Info.Location = new System.Drawing.Point(198, 31);
            this.lbl_DetainID_R_Info.Name = "lbl_DetainID_R_Info";
            this.lbl_DetainID_R_Info.Size = new System.Drawing.Size(157, 27);
            this.lbl_DetainID_R_Info.TabIndex = 56;
            this.lbl_DetainID_R_Info.Text = "-";
            this.lbl_DetainID_R_Info.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label10.Location = new System.Drawing.Point(361, 72);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(150, 27);
            this.label10.TabIndex = 55;
            this.label10.Text = "Created By :";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label12.Location = new System.Drawing.Point(361, 31);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(150, 27);
            this.label12.TabIndex = 52;
            this.label12.Text = "License_ID :";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label13
            // 
            this.label13.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label13.Location = new System.Drawing.Point(7, 72);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(149, 27);
            this.label13.TabIndex = 49;
            this.label13.Text = "Detain Date :";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label14
            // 
            this.label14.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label14.Location = new System.Drawing.Point(7, 31);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(149, 27);
            this.label14.TabIndex = 48;
            this.label14.Text = "Detain_ID :";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pictureBox13
            // 
            this.pictureBox13.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox13.Image")));
            this.pictureBox13.Location = new System.Drawing.Point(515, 158);
            this.pictureBox13.Name = "pictureBox13";
            this.pictureBox13.Size = new System.Drawing.Size(25, 25);
            this.pictureBox13.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox13.TabIndex = 84;
            this.pictureBox13.TabStop = false;
            // 
            // lbl_ReleaseApp_ID
            // 
            this.lbl_ReleaseApp_ID.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ReleaseApp_ID.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_ReleaseApp_ID.Location = new System.Drawing.Point(552, 156);
            this.lbl_ReleaseApp_ID.Name = "lbl_ReleaseApp_ID";
            this.lbl_ReleaseApp_ID.Size = new System.Drawing.Size(157, 27);
            this.lbl_ReleaseApp_ID.TabIndex = 83;
            this.lbl_ReleaseApp_ID.Text = "-";
            this.lbl_ReleaseApp_ID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label4.Location = new System.Drawing.Point(361, 156);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(149, 27);
            this.label4.TabIndex = 82;
            this.label4.Text = "ReleaseApp_ID :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Frm_Detain_Release
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btn_Close;
            this.ClientSize = new System.Drawing.Size(762, 736);
            this.Controls.Add(this.gb_Release);
            this.Controls.Add(this.btn_Close);
            this.Controls.Add(this.btn_Detain);
            this.Controls.Add(this.btn_ShowInfo);
            this.Controls.Add(this.btn_ShowHistory);
            this.Controls.Add(this.gb_Detain);
            this.Controls.Add(this.ctrl_LicenseCard_WithFilter1);
            this.Controls.Add(this.lbl_Title);
            this.Name = "Frm_Detain_Release";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frm_Detain_Release";
            this.Load += new System.EventHandler(this.Frm_Detain_Release_Load);
            this.gb_Detain.ResumeLayout(false);
            this.gb_Detain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox12)).EndInit();
            this.gb_Release.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox13)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbl_Title;
        private UserControls.Ctrl_LicenseCard_WithFilter ctrl_LicenseCard_WithFilter1;
        private System.Windows.Forms.GroupBox gb_Detain;
        private System.Windows.Forms.PictureBox pictureBox9;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox8;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbl_CreatedBy;
        private System.Windows.Forms.Label lbl_LicenseID;
        private System.Windows.Forms.Label lbl_DetainDate;
        private System.Windows.Forms.Label lbl_Detain_ID;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tb_FineFees;
        private System.Windows.Forms.Button btn_Close;
        private System.Windows.Forms.Button btn_Detain;
        private System.Windows.Forms.Button btn_ShowInfo;
        private System.Windows.Forms.Button btn_ShowHistory;
        private System.Windows.Forms.PictureBox pictureBox12;
        private System.Windows.Forms.Label lbl_TotalFess;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.GroupBox gb_Release;
        private System.Windows.Forms.PictureBox pictureBox11;
        private System.Windows.Forms.Label lbl_ApplicationFees;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label lbl_FineFees_Release;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.PictureBox pictureBox10;
        private System.Windows.Forms.Label lbl_CreatedByID_R_Info;
        private System.Windows.Forms.Label lbl_LicenseID_R_Info;
        private System.Windows.Forms.Label lbl_DetainDate_R_Info;
        private System.Windows.Forms.Label lbl_DetainID_R_Info;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.PictureBox pictureBox13;
        private System.Windows.Forms.Label lbl_ReleaseApp_ID;
        private System.Windows.Forms.Label label4;
    }
}