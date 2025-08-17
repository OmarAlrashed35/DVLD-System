namespace DVLD_MyProject.UserControls
{
    partial class Ctrl_LicenseCard_WithFilter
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Ctrl_LicenseCard_WithFilter));
            this.gb_Filter = new System.Windows.Forms.GroupBox();
            this.pb_Search = new System.Windows.Forms.PictureBox();
            this.tb_LicenseID_Input = new System.Windows.Forms.TextBox();
            this.lbl = new System.Windows.Forms.Label();
            this.ctrl_LicenseInfoCard1 = new DVLD_MyProject.UserControls.ctrl_LicenseInfoCard();
            this.gb_Filter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Search)).BeginInit();
            this.SuspendLayout();
            // 
            // gb_Filter
            // 
            this.gb_Filter.Controls.Add(this.pb_Search);
            this.gb_Filter.Controls.Add(this.tb_LicenseID_Input);
            this.gb_Filter.Controls.Add(this.lbl);
            this.gb_Filter.Location = new System.Drawing.Point(3, 3);
            this.gb_Filter.Name = "gb_Filter";
            this.gb_Filter.Size = new System.Drawing.Size(739, 67);
            this.gb_Filter.TabIndex = 0;
            this.gb_Filter.TabStop = false;
            this.gb_Filter.Text = "Filter";
            // 
            // pb_Search
            // 
            this.pb_Search.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pb_Search.Image = ((System.Drawing.Image)(resources.GetObject("pb_Search.Image")));
            this.pb_Search.Location = new System.Drawing.Point(419, 22);
            this.pb_Search.Name = "pb_Search";
            this.pb_Search.Size = new System.Drawing.Size(30, 30);
            this.pb_Search.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_Search.TabIndex = 2;
            this.pb_Search.TabStop = false;
            this.pb_Search.Click += new System.EventHandler(this.pb_Search_Click);
            // 
            // tb_LicenseID_Input
            // 
            this.tb_LicenseID_Input.Location = new System.Drawing.Point(124, 26);
            this.tb_LicenseID_Input.Multiline = true;
            this.tb_LicenseID_Input.Name = "tb_LicenseID_Input";
            this.tb_LicenseID_Input.Size = new System.Drawing.Size(280, 23);
            this.tb_LicenseID_Input.TabIndex = 1;
            this.tb_LicenseID_Input.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_LicenseID_Input_KeyPress);
            // 
            // lbl
            // 
            this.lbl.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl.Location = new System.Drawing.Point(15, 25);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(99, 24);
            this.lbl.TabIndex = 0;
            this.lbl.Text = "License ID :";
            this.lbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ctrl_LicenseInfoCard1
            // 
            this.ctrl_LicenseInfoCard1.Location = new System.Drawing.Point(3, 76);
            this.ctrl_LicenseInfoCard1.Name = "ctrl_LicenseInfoCard1";
            this.ctrl_LicenseInfoCard1.Padding = new System.Windows.Forms.Padding(2);
            this.ctrl_LicenseInfoCard1.Size = new System.Drawing.Size(739, 338);
            this.ctrl_LicenseInfoCard1.TabIndex = 1;
            // 
            // Ctrl_LicenseCard_WithFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.ctrl_LicenseInfoCard1);
            this.Controls.Add(this.gb_Filter);
            this.Name = "Ctrl_LicenseCard_WithFilter";
            this.Size = new System.Drawing.Size(746, 418);
            this.gb_Filter.ResumeLayout(false);
            this.gb_Filter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Search)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Filter;
        private ctrl_LicenseInfoCard ctrl_LicenseInfoCard1;
        private System.Windows.Forms.PictureBox pb_Search;
        private System.Windows.Forms.TextBox tb_LicenseID_Input;
        private System.Windows.Forms.Label lbl;
    }
}
