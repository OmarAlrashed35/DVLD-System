namespace DVLD_MyProject
{
    partial class frm_AddPerson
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_AddPerson));
            this.lbl_Title = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tb_Phone = new System.Windows.Forms.TextBox();
            this.btn_RemoveImage = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.dtp_DataOfBirth = new System.Windows.Forms.DateTimePicker();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.btn_Set_Img = new System.Windows.Forms.Button();
            this.pb_person_Image = new System.Windows.Forms.PictureBox();
            this.cb_Countrys = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.tb_thiName = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.tb_lName = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tb_sName = new System.Windows.Forms.TextBox();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.label6 = new System.Windows.Forms.Label();
            this.tb_Address = new System.Windows.Forms.TextBox();
            this.tb_Email = new System.Windows.Forms.TextBox();
            this.tb_NationalNo = new System.Windows.Forms.TextBox();
            this.tb_fName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.lbl_PID = new System.Windows.Forms.Label();
            this.lbl_PersonID = new System.Windows.Forms.Label();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_person_Image)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_Title
            // 
            this.lbl_Title.Font = new System.Drawing.Font("SF Pro Text", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Title.ForeColor = System.Drawing.Color.Red;
            this.lbl_Title.Location = new System.Drawing.Point(231, 9);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Size = new System.Drawing.Size(344, 80);
            this.lbl_Title.TabIndex = 1;
            this.lbl_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.tb_Phone);
            this.panel1.Controls.Add(this.btn_RemoveImage);
            this.panel1.Controls.Add(this.btn_cancel);
            this.panel1.Controls.Add(this.btn_save);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.dtp_DataOfBirth);
            this.panel1.Controls.Add(this.label11);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.btn_Set_Img);
            this.panel1.Controls.Add(this.pb_person_Image);
            this.panel1.Controls.Add(this.cb_Countrys);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.tb_thiName);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.tb_lName);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.tb_sName);
            this.panel1.Controls.Add(this.radioButton2);
            this.panel1.Controls.Add(this.radioButton1);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.tb_Address);
            this.panel1.Controls.Add(this.tb_Email);
            this.panel1.Controls.Add(this.tb_NationalNo);
            this.panel1.Controls.Add(this.tb_fName);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Location = new System.Drawing.Point(12, 106);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(794, 366);
            this.panel1.TabIndex = 2;
            // 
            // tb_Phone
            // 
            this.tb_Phone.Location = new System.Drawing.Point(473, 137);
            this.tb_Phone.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Phone.MaxLength = 11;
            this.tb_Phone.Name = "tb_Phone";
            this.tb_Phone.Size = new System.Drawing.Size(140, 20);
            this.tb_Phone.TabIndex = 87;
            this.tb_Phone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_Phone_KeyPress);
            this.tb_Phone.Validating += new System.ComponentModel.CancelEventHandler(this.tb_Validating);
            // 
            // btn_RemoveImage
            // 
            this.btn_RemoveImage.BackColor = System.Drawing.Color.LightCoral;
            this.btn_RemoveImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_RemoveImage.ForeColor = System.Drawing.Color.White;
            this.btn_RemoveImage.Location = new System.Drawing.Point(653, 287);
            this.btn_RemoveImage.Name = "btn_RemoveImage";
            this.btn_RemoveImage.Size = new System.Drawing.Size(115, 25);
            this.btn_RemoveImage.TabIndex = 86;
            this.btn_RemoveImage.Text = "Remove Image";
            this.btn_RemoveImage.UseVisualStyleBackColor = false;
            this.btn_RemoveImage.Visible = false;
            this.btn_RemoveImage.Click += new System.EventHandler(this.btn_RemoveImage_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_cancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_cancel.FlatAppearance.BorderSize = 0;
            this.btn_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cancel.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cancel.ForeColor = System.Drawing.Color.White;
            this.btn_cancel.Location = new System.Drawing.Point(244, 328);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(115, 30);
            this.btn_cancel.TabIndex = 85;
            this.btn_cancel.Text = "Cancel";
            this.btn_cancel.UseVisualStyleBackColor = false;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_save.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_save.FlatAppearance.BorderSize = 0;
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_save.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.ForeColor = System.Drawing.Color.White;
            this.btn_save.Location = new System.Drawing.Point(388, 328);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(115, 30);
            this.btn_save.TabIndex = 84;
            this.btn_save.Text = "Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label12.Location = new System.Drawing.Point(343, 93);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(100, 23);
            this.label12.TabIndex = 83;
            this.label12.Text = "Date Of Birth : ";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtp_DataOfBirth
            // 
            this.dtp_DataOfBirth.CustomFormat = "yyyy / MM / dd";
            this.dtp_DataOfBirth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_DataOfBirth.Location = new System.Drawing.Point(473, 93);
            this.dtp_DataOfBirth.Name = "dtp_DataOfBirth";
            this.dtp_DataOfBirth.Size = new System.Drawing.Size(140, 20);
            this.dtp_DataOfBirth.TabIndex = 82;
            // 
            // label11
            // 
            this.label11.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label11.Location = new System.Drawing.Point(374, 186);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(77, 23);
            this.label11.TabIndex = 81;
            this.label11.Text = "Country : ";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label10.Location = new System.Drawing.Point(385, 141);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(58, 23);
            this.label10.TabIndex = 80;
            this.label10.Text = "Phone : ";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_Set_Img
            // 
            this.btn_Set_Img.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Set_Img.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Set_Img.ForeColor = System.Drawing.Color.White;
            this.btn_Set_Img.Location = new System.Drawing.Point(653, 245);
            this.btn_Set_Img.Name = "btn_Set_Img";
            this.btn_Set_Img.Size = new System.Drawing.Size(115, 25);
            this.btn_Set_Img.TabIndex = 79;
            this.btn_Set_Img.Text = "Set Image";
            this.btn_Set_Img.UseVisualStyleBackColor = false;
            this.btn_Set_Img.Click += new System.EventHandler(this.btn_Set_Img_Click);
            // 
            // pb_person_Image
            // 
            this.pb_person_Image.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pb_person_Image.Image = global::DVLD_MyProject.Properties.Resources.boy;
            this.pb_person_Image.Location = new System.Drawing.Point(641, 92);
            this.pb_person_Image.Name = "pb_person_Image";
            this.pb_person_Image.Size = new System.Drawing.Size(138, 138);
            this.pb_person_Image.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_person_Image.TabIndex = 78;
            this.pb_person_Image.TabStop = false;
            // 
            // cb_Countrys
            // 
            this.cb_Countrys.FormattingEnabled = true;
            this.cb_Countrys.Location = new System.Drawing.Point(473, 183);
            this.cb_Countrys.Name = "cb_Countrys";
            this.cb_Countrys.Size = new System.Drawing.Size(140, 21);
            this.cb_Countrys.TabIndex = 77;
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label9.Location = new System.Drawing.Point(690, 7);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(40, 32);
            this.label9.TabIndex = 75;
            this.label9.Text = "Last";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tb_thiName
            // 
            this.tb_thiName.Location = new System.Drawing.Point(473, 43);
            this.tb_thiName.Margin = new System.Windows.Forms.Padding(4);
            this.tb_thiName.MaxLength = 20;
            this.tb_thiName.Name = "tb_thiName";
            this.tb_thiName.Size = new System.Drawing.Size(140, 20);
            this.tb_thiName.TabIndex = 74;
            this.tb_thiName.Validating += new System.ComponentModel.CancelEventHandler(this.tb_Validating);
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label8.Location = new System.Drawing.Point(524, 9);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(40, 32);
            this.label8.TabIndex = 73;
            this.label8.Text = "Third";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tb_lName
            // 
            this.tb_lName.Location = new System.Drawing.Point(641, 43);
            this.tb_lName.Margin = new System.Windows.Forms.Padding(4);
            this.tb_lName.MaxLength = 20;
            this.tb_lName.Name = "tb_lName";
            this.tb_lName.Size = new System.Drawing.Size(140, 20);
            this.tb_lName.TabIndex = 72;
            this.tb_lName.Validating += new System.ComponentModel.CancelEventHandler(this.tb_Validating);
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label7.Location = new System.Drawing.Point(354, 9);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(56, 32);
            this.label7.TabIndex = 71;
            this.label7.Text = "Second";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tb_sName
            // 
            this.tb_sName.Location = new System.Drawing.Point(305, 43);
            this.tb_sName.Margin = new System.Windows.Forms.Padding(4);
            this.tb_sName.MaxLength = 20;
            this.tb_sName.Name = "tb_sName";
            this.tb_sName.Size = new System.Drawing.Size(140, 20);
            this.tb_sName.TabIndex = 70;
            this.tb_sName.Tag = "2";
            this.tb_sName.Validating += new System.ComponentModel.CancelEventHandler(this.tb_Validating);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioButton2.Location = new System.Drawing.Point(231, 138);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(55, 17);
            this.radioButton2.TabIndex = 69;
            this.radioButton2.Text = "Femail";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radio_CheckedChanged);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Checked = true;
            this.radioButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioButton1.Location = new System.Drawing.Point(137, 139);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(43, 17);
            this.radioButton1.TabIndex = 68;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Mail";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radio_CheckedChanged);
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label6.Location = new System.Drawing.Point(187, 9);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(40, 32);
            this.label6.TabIndex = 67;
            this.label6.Text = "First";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tb_Address
            // 
            this.tb_Address.Location = new System.Drawing.Point(137, 232);
            this.tb_Address.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Address.Multiline = true;
            this.tb_Address.Name = "tb_Address";
            this.tb_Address.Size = new System.Drawing.Size(476, 80);
            this.tb_Address.TabIndex = 66;
            this.tb_Address.Validating += new System.ComponentModel.CancelEventHandler(this.tb_Validating);
            // 
            // tb_Email
            // 
            this.tb_Email.Location = new System.Drawing.Point(137, 184);
            this.tb_Email.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Email.Name = "tb_Email";
            this.tb_Email.Size = new System.Drawing.Size(157, 20);
            this.tb_Email.TabIndex = 65;
            this.tb_Email.Validating += new System.ComponentModel.CancelEventHandler(this.tb_Validating);
            // 
            // tb_NationalNo
            // 
            this.tb_NationalNo.Location = new System.Drawing.Point(137, 91);
            this.tb_NationalNo.Margin = new System.Windows.Forms.Padding(4);
            this.tb_NationalNo.MaxLength = 1000;
            this.tb_NationalNo.Name = "tb_NationalNo";
            this.tb_NationalNo.Size = new System.Drawing.Size(123, 20);
            this.tb_NationalNo.TabIndex = 64;
            this.tb_NationalNo.Validating += new System.ComponentModel.CancelEventHandler(this.tb_NationalNo_Validating);
            // 
            // tb_fName
            // 
            this.tb_fName.Location = new System.Drawing.Point(137, 43);
            this.tb_fName.Margin = new System.Windows.Forms.Padding(4);
            this.tb_fName.MaxLength = 20;
            this.tb_fName.Name = "tb_fName";
            this.tb_fName.Size = new System.Drawing.Size(140, 20);
            this.tb_fName.TabIndex = 63;
            this.tb_fName.Tag = "1";
            this.tb_fName.Validating += new System.ComponentModel.CancelEventHandler(this.tb_Validating);
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label5.Location = new System.Drawing.Point(11, 228);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(93, 32);
            this.label5.TabIndex = 62;
            this.label5.Text = "Address :";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label4.Location = new System.Drawing.Point(11, 180);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 32);
            this.label4.TabIndex = 61;
            this.label4.Text = "Email :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label3.Location = new System.Drawing.Point(11, 132);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 32);
            this.label3.TabIndex = 60;
            this.label3.Text = "Gendor :";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label2.Location = new System.Drawing.Point(11, 84);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 32);
            this.label2.TabIndex = 59;
            this.label2.Text = "National No : ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label13
            // 
            this.label13.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label13.Location = new System.Drawing.Point(11, 36);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(73, 32);
            this.label13.TabIndex = 58;
            this.label13.Text = "Name : ";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // lbl_PID
            // 
            this.lbl_PID.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_PID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_PID.Location = new System.Drawing.Point(24, 57);
            this.lbl_PID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_PID.Name = "lbl_PID";
            this.lbl_PID.Size = new System.Drawing.Size(34, 32);
            this.lbl_PID.TabIndex = 59;
            this.lbl_PID.Text = "ID : ";
            this.lbl_PID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_PersonID
            // 
            this.lbl_PersonID.Font = new System.Drawing.Font("SF Pro Text", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_PersonID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_PersonID.Location = new System.Drawing.Point(49, 57);
            this.lbl_PersonID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_PersonID.Name = "lbl_PersonID";
            this.lbl_PersonID.Size = new System.Drawing.Size(96, 32);
            this.lbl_PersonID.TabIndex = 60;
            this.lbl_PersonID.Text = "?";
            this.lbl_PersonID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "boy.png");
            this.imageList1.Images.SetKeyName(1, "girl.png");
            // 
            // frm_AddPerson
            // 
            this.AcceptButton = this.btn_save;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.CancelButton = this.btn_cancel;
            this.ClientSize = new System.Drawing.Size(819, 484);
            this.Controls.Add(this.lbl_PersonID);
            this.Controls.Add(this.lbl_PID);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lbl_Title);
            this.Name = "frm_AddPerson";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_AddPerson";
            this.Load += new System.EventHandler(this.frm_AddPerson_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_person_Image)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lbl_Title;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker dtp_DataOfBirth;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btn_Set_Img;
        private System.Windows.Forms.PictureBox pb_person_Image;
        private System.Windows.Forms.ComboBox cb_Countrys;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tb_thiName;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tb_lName;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tb_sName;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tb_Address;
        private System.Windows.Forms.TextBox tb_Email;
        private System.Windows.Forms.TextBox tb_NationalNo;
        private System.Windows.Forms.TextBox tb_fName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label lbl_PersonID;
        private System.Windows.Forms.Label lbl_PID;
        private System.Windows.Forms.Button btn_RemoveImage;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.TextBox tb_Phone;
    }
}