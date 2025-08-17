namespace DVLD_MyProject
{
    partial class Frm_IssueLicense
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_IssueLicense));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tb_Notes = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_Issue = new System.Windows.Forms.Button();
            this.btn_Close = new System.Windows.Forms.Button();
            this.ctrl_ShowApplicationDetilse1 = new DVLD_MyProject.UserControls.ctrl_ShowApplicationDetilse();
            this.ctrl_ShowLocalApplicationDetilse1 = new DVLD_MyProject.UserControls.ctrl_ShowLocalApplicationDetilse();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.ctrl_ShowLocalApplicationDetilse1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(824, 152);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ctrl_ShowApplicationDetilse1);
            this.groupBox2.Location = new System.Drawing.Point(12, 155);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(824, 310);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "groupBox2";
            // 
            // tb_Notes
            // 
            this.tb_Notes.Location = new System.Drawing.Point(117, 481);
            this.tb_Notes.Multiline = true;
            this.tb_Notes.Name = "tb_Notes";
            this.tb_Notes.Size = new System.Drawing.Size(710, 102);
            this.tb_Notes.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 481);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 19);
            this.label1.TabIndex = 3;
            this.label1.Text = "Notes :";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(81, 481);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(30, 30);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // btn_Issue
            // 
            this.btn_Issue.BackColor = System.Drawing.Color.White;
            this.btn_Issue.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Issue.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Issue.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Issue.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Issue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Issue.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Issue.ForeColor = System.Drawing.Color.Black;
            this.btn_Issue.Image = ((System.Drawing.Image)(resources.GetObject("btn_Issue.Image")));
            this.btn_Issue.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Issue.Location = new System.Drawing.Point(697, 597);
            this.btn_Issue.Name = "btn_Issue";
            this.btn_Issue.Size = new System.Drawing.Size(130, 39);
            this.btn_Issue.TabIndex = 5;
            this.btn_Issue.Text = "Issue";
            this.btn_Issue.UseVisualStyleBackColor = false;
            this.btn_Issue.Click += new System.EventHandler(this.btn_Issue_Click);
            // 
            // btn_Close
            // 
            this.btn_Close.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Close.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btn_Close.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Close.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_Close.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btn_Close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Close.Font = new System.Drawing.Font("SF Pro Text", 12F);
            this.btn_Close.Image = ((System.Drawing.Image)(resources.GetObject("btn_Close.Image")));
            this.btn_Close.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Close.Location = new System.Drawing.Point(561, 597);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(130, 39);
            this.btn_Close.TabIndex = 6;
            this.btn_Close.Text = "close";
            this.btn_Close.UseVisualStyleBackColor = true;
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // ctrl_ShowApplicationDetilse1
            // 
            this.ctrl_ShowApplicationDetilse1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ctrl_ShowApplicationDetilse1.Location = new System.Drawing.Point(6, 19);
            this.ctrl_ShowApplicationDetilse1.Name = "ctrl_ShowApplicationDetilse1";
            this.ctrl_ShowApplicationDetilse1.Size = new System.Drawing.Size(810, 286);
            this.ctrl_ShowApplicationDetilse1.TabIndex = 0;
            // 
            // ctrl_ShowLocalApplicationDetilse1
            // 
            this.ctrl_ShowLocalApplicationDetilse1.BackColor = System.Drawing.Color.White;
            this.ctrl_ShowLocalApplicationDetilse1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ctrl_ShowLocalApplicationDetilse1.Location = new System.Drawing.Point(6, 19);
            this.ctrl_ShowLocalApplicationDetilse1.Name = "ctrl_ShowLocalApplicationDetilse1";
            this.ctrl_ShowLocalApplicationDetilse1.Size = new System.Drawing.Size(810, 122);
            this.ctrl_ShowLocalApplicationDetilse1.TabIndex = 0;
            // 
            // Frm_IssueLicense
            // 
            this.AcceptButton = this.btn_Issue;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btn_Close;
            this.ClientSize = new System.Drawing.Size(846, 652);
            this.Controls.Add(this.btn_Close);
            this.Controls.Add(this.btn_Issue);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tb_Notes);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Frm_IssueLicense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IssueLicense";
            this.Load += new System.EventHandler(this.Frm_IssueLicense_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private UserControls.ctrl_ShowLocalApplicationDetilse ctrl_ShowLocalApplicationDetilse1;
        private System.Windows.Forms.GroupBox groupBox2;
        private UserControls.ctrl_ShowApplicationDetilse ctrl_ShowApplicationDetilse1;
        private System.Windows.Forms.TextBox tb_Notes;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btn_Issue;
        private System.Windows.Forms.Button btn_Close;
    }
}