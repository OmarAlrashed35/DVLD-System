namespace DVLD_MyProject
{
    partial class Frm_AddNewUser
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_AddNewUser));
            this.tc = new System.Windows.Forms.TabControl();
            this.tp_PersonInfo = new System.Windows.Forms.TabPage();
            this.ctrl_SearchPerson = new DVLD_MyProject.UserControls.ctrl_SearchPerson();
            this.btn_Next = new System.Windows.Forms.Button();
            this.tp_UserInfo = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbl_NewUserID = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.chb_IsActiveUser = new System.Windows.Forms.CheckBox();
            this.tb_Password2 = new System.Windows.Forms.TextBox();
            this.tb_Password1 = new System.Windows.Forms.TextBox();
            this.tb_UserName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_Save = new System.Windows.Forms.Button();
            this.btn_Cancle = new System.Windows.Forms.Button();
            this.lbl_Title = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.tc.SuspendLayout();
            this.tp_PersonInfo.SuspendLayout();
            this.tp_UserInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // tc
            // 
            this.tc.Controls.Add(this.tp_PersonInfo);
            this.tc.Controls.Add(this.tp_UserInfo);
            this.tc.Location = new System.Drawing.Point(22, 116);
            this.tc.Name = "tc";
            this.tc.SelectedIndex = 0;
            this.tc.Size = new System.Drawing.Size(801, 430);
            this.tc.TabIndex = 0;
            // 
            // tp_PersonInfo
            // 
            this.tp_PersonInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tp_PersonInfo.Controls.Add(this.ctrl_SearchPerson);
            this.tp_PersonInfo.Controls.Add(this.btn_Next);
            this.tp_PersonInfo.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tp_PersonInfo.Location = new System.Drawing.Point(4, 22);
            this.tp_PersonInfo.Name = "tp_PersonInfo";
            this.tp_PersonInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tp_PersonInfo.Size = new System.Drawing.Size(793, 404);
            this.tp_PersonInfo.TabIndex = 0;
            this.tp_PersonInfo.Text = "Personal Info";
            this.tp_PersonInfo.UseVisualStyleBackColor = true;
            // 
            // ctrl_SearchPerson
            // 
            this.ctrl_SearchPerson.Location = new System.Drawing.Point(-5, -4);
            this.ctrl_SearchPerson.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.ctrl_SearchPerson.Name = "ctrl_SearchPerson";
            this.ctrl_SearchPerson.Size = new System.Drawing.Size(786, 353);
            this.ctrl_SearchPerson.TabIndex = 2;
            // 
            // btn_Next
            // 
            this.btn_Next.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Next.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Next.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btn_Next.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Next.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Next.ForeColor = System.Drawing.Color.White;
            this.btn_Next.Location = new System.Drawing.Point(682, 355);
            this.btn_Next.Name = "btn_Next";
            this.btn_Next.Size = new System.Drawing.Size(99, 35);
            this.btn_Next.TabIndex = 1;
            this.btn_Next.Text = "Next ->";
            this.btn_Next.UseVisualStyleBackColor = false;
            this.btn_Next.Click += new System.EventHandler(this.btn_Next_Click);
            // 
            // tp_UserInfo
            // 
            this.tp_UserInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tp_UserInfo.Controls.Add(this.button1);
            this.tp_UserInfo.Controls.Add(this.pictureBox4);
            this.tp_UserInfo.Controls.Add(this.pictureBox3);
            this.tp_UserInfo.Controls.Add(this.pictureBox2);
            this.tp_UserInfo.Controls.Add(this.pictureBox1);
            this.tp_UserInfo.Controls.Add(this.lbl_NewUserID);
            this.tp_UserInfo.Controls.Add(this.label6);
            this.tp_UserInfo.Controls.Add(this.chb_IsActiveUser);
            this.tp_UserInfo.Controls.Add(this.tb_Password2);
            this.tp_UserInfo.Controls.Add(this.tb_Password1);
            this.tp_UserInfo.Controls.Add(this.tb_UserName);
            this.tp_UserInfo.Controls.Add(this.label5);
            this.tp_UserInfo.Controls.Add(this.label4);
            this.tp_UserInfo.Controls.Add(this.label3);
            this.tp_UserInfo.Controls.Add(this.label2);
            this.tp_UserInfo.Font = new System.Drawing.Font("SF Pro Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tp_UserInfo.Location = new System.Drawing.Point(4, 22);
            this.tp_UserInfo.Name = "tp_UserInfo";
            this.tp_UserInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tp_UserInfo.Size = new System.Drawing.Size(793, 404);
            this.tp_UserInfo.TabIndex = 1;
            this.tp_UserInfo.Text = "User Info";
            this.tp_UserInfo.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button1.BackgroundImage")));
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(414, 184);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(25, 25);
            this.button1.TabIndex = 14;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(194, 34);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(23, 23);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 13;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(198, 210);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(23, 23);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 12;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(198, 158);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(23, 23);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 11;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(198, 108);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(23, 23);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // lbl_NewUserID
            // 
            this.lbl_NewUserID.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_NewUserID.Location = new System.Drawing.Point(223, 34);
            this.lbl_NewUserID.Name = "lbl_NewUserID";
            this.lbl_NewUserID.Size = new System.Drawing.Size(110, 23);
            this.lbl_NewUserID.TabIndex = 9;
            this.lbl_NewUserID.Text = "-";
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(88, 34);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(110, 23);
            this.label6.TabIndex = 8;
            this.label6.Text = "User ID : ";
            this.label6.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // chb_IsActiveUser
            // 
            this.chb_IsActiveUser.Checked = true;
            this.chb_IsActiveUser.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chb_IsActiveUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chb_IsActiveUser.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chb_IsActiveUser.Location = new System.Drawing.Point(227, 260);
            this.chb_IsActiveUser.Name = "chb_IsActiveUser";
            this.chb_IsActiveUser.Size = new System.Drawing.Size(20, 23);
            this.chb_IsActiveUser.TabIndex = 7;
            this.chb_IsActiveUser.UseVisualStyleBackColor = true;
            // 
            // tb_Password2
            // 
            this.tb_Password2.Location = new System.Drawing.Point(227, 210);
            this.tb_Password2.Name = "tb_Password2";
            this.tb_Password2.Size = new System.Drawing.Size(181, 21);
            this.tb_Password2.TabIndex = 6;
            this.tb_Password2.UseSystemPasswordChar = true;
            this.tb_Password2.Validating += new System.ComponentModel.CancelEventHandler(this.tb_Validating);
            // 
            // tb_Password1
            // 
            this.tb_Password1.Location = new System.Drawing.Point(227, 160);
            this.tb_Password1.Name = "tb_Password1";
            this.tb_Password1.Size = new System.Drawing.Size(181, 21);
            this.tb_Password1.TabIndex = 5;
            this.tb_Password1.UseSystemPasswordChar = true;
            this.tb_Password1.Validating += new System.ComponentModel.CancelEventHandler(this.tb_Validating);
            // 
            // tb_UserName
            // 
            this.tb_UserName.Location = new System.Drawing.Point(227, 110);
            this.tb_UserName.Name = "tb_UserName";
            this.tb_UserName.Size = new System.Drawing.Size(181, 21);
            this.tb_UserName.TabIndex = 4;
            this.tb_UserName.Validating += new System.ComponentModel.CancelEventHandler(this.tb_Validating);
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(88, 260);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(110, 23);
            this.label5.TabIndex = 3;
            this.label5.Text = "Is Active  : ";
            this.label5.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(24, 210);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(174, 23);
            this.label4.TabIndex = 2;
            this.label4.Text = "Confirm Password : ";
            this.label4.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(88, 160);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 23);
            this.label3.TabIndex = 1;
            this.label3.Text = "Password : ";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(88, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 23);
            this.label2.TabIndex = 0;
            this.label2.Text = "User Name : ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Save.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Save.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Save.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Save.ForeColor = System.Drawing.Color.White;
            this.btn_Save.Location = new System.Drawing.Point(709, 563);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(99, 35);
            this.btn_Save.TabIndex = 1;
            this.btn_Save.Text = "Save";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // btn_Cancle
            // 
            this.btn_Cancle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Cancle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Cancle.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btn_Cancle.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btn_Cancle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Cancle.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Cancle.ForeColor = System.Drawing.Color.White;
            this.btn_Cancle.Location = new System.Drawing.Point(592, 563);
            this.btn_Cancle.Name = "btn_Cancle";
            this.btn_Cancle.Size = new System.Drawing.Size(99, 35);
            this.btn_Cancle.TabIndex = 2;
            this.btn_Cancle.Text = "Cancel";
            this.btn_Cancle.UseVisualStyleBackColor = false;
            this.btn_Cancle.Click += new System.EventHandler(this.button3_Click);
            // 
            // lbl_Title
            // 
            this.lbl_Title.Font = new System.Drawing.Font("SF Pro Text", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbl_Title.Location = new System.Drawing.Point(246, 49);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Size = new System.Drawing.Size(371, 43);
            this.lbl_Title.TabIndex = 3;
            this.lbl_Title.Text = "Add New User";
            this.lbl_Title.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // Frm_AddNewUser
            // 
            this.AcceptButton = this.btn_Save;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btn_Cancle;
            this.ClientSize = new System.Drawing.Size(842, 614);
            this.Controls.Add(this.lbl_Title);
            this.Controls.Add(this.btn_Cancle);
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.tc);
            this.Name = "Frm_AddNewUser";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frm_AddNewUser";
            this.Load += new System.EventHandler(this.Frm_AddNewUser_Load);
            this.tc.ResumeLayout(false);
            this.tp_PersonInfo.ResumeLayout(false);
            this.tp_UserInfo.ResumeLayout(false);
            this.tp_UserInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tc;
        private System.Windows.Forms.TabPage tp_PersonInfo;
        private System.Windows.Forms.Button btn_Next;
        private System.Windows.Forms.TabPage tp_UserInfo;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.Button btn_Cancle;
        private System.Windows.Forms.Label lbl_Title;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbl_NewUserID;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox chb_IsActiveUser;
        private System.Windows.Forms.TextBox tb_Password2;
        private System.Windows.Forms.TextBox tb_Password1;
        private System.Windows.Forms.TextBox tb_UserName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private UserControls.ctrl_SearchPerson ctrl_SearchPerson;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button button1;
    }
}