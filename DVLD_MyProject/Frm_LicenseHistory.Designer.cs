namespace DVLD_MyProject
{
    partial class Frm_LicenseHistory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_LicenseHistory));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Tab_International = new System.Windows.Forms.TabControl();
            this.Tab_Local = new System.Windows.Forms.TabPage();
            this.dgv_LocalLicenses = new System.Windows.Forms.DataGridView();
            this.lbl_Recordes = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btn_Close = new System.Windows.Forms.Button();
            this.ctrl_PersonCard1 = new DVLD_MyProject.UserControls.ctrl_PersonCard();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.Tab_International.SuspendLayout();
            this.Tab_Local.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_LocalLicenses)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 131);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(201, 211);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("SF Pro Text", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(335, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(306, 55);
            this.label1.TabIndex = 2;
            this.label1.Text = "License History";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.Tab_International);
            this.groupBox1.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 400);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(978, 265);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Driver Licenses";
            // 
            // Tab_International
            // 
            this.Tab_International.Controls.Add(this.Tab_Local);
            this.Tab_International.Controls.Add(this.tabPage2);
            this.Tab_International.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Tab_International.Location = new System.Drawing.Point(17, 22);
            this.Tab_International.Name = "Tab_International";
            this.Tab_International.SelectedIndex = 0;
            this.Tab_International.Size = new System.Drawing.Size(941, 237);
            this.Tab_International.TabIndex = 0;
            // 
            // Tab_Local
            // 
            this.Tab_Local.Controls.Add(this.dgv_LocalLicenses);
            this.Tab_Local.Controls.Add(this.lbl_Recordes);
            this.Tab_Local.Controls.Add(this.label3);
            this.Tab_Local.Controls.Add(this.label2);
            this.Tab_Local.Location = new System.Drawing.Point(4, 25);
            this.Tab_Local.Name = "Tab_Local";
            this.Tab_Local.Padding = new System.Windows.Forms.Padding(3);
            this.Tab_Local.Size = new System.Drawing.Size(933, 208);
            this.Tab_Local.TabIndex = 0;
            this.Tab_Local.Text = "Local";
            this.Tab_Local.UseVisualStyleBackColor = true;
            // 
            // dgv_LocalLicenses
            // 
            this.dgv_LocalLicenses.AllowUserToAddRows = false;
            this.dgv_LocalLicenses.AllowUserToDeleteRows = false;
            this.dgv_LocalLicenses.AllowUserToResizeColumns = false;
            this.dgv_LocalLicenses.AllowUserToResizeRows = false;
            this.dgv_LocalLicenses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_LocalLicenses.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DeepSkyBlue;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_LocalLicenses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_LocalLicenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_LocalLicenses.Cursor = System.Windows.Forms.Cursors.Default;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightSkyBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.SaddleBrown;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_LocalLicenses.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_LocalLicenses.Location = new System.Drawing.Point(10, 35);
            this.dgv_LocalLicenses.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dgv_LocalLicenses.MultiSelect = false;
            this.dgv_LocalLicenses.Name = "dgv_LocalLicenses";
            this.dgv_LocalLicenses.ReadOnly = true;
            this.dgv_LocalLicenses.RowHeadersVisible = false;
            this.dgv_LocalLicenses.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dgv_LocalLicenses.RowTemplate.Height = 30;
            this.dgv_LocalLicenses.RowTemplate.ReadOnly = true;
            this.dgv_LocalLicenses.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_LocalLicenses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_LocalLicenses.Size = new System.Drawing.Size(906, 140);
            this.dgv_LocalLicenses.TabIndex = 26;
            // 
            // lbl_Recordes
            // 
            this.lbl_Recordes.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Recordes.Location = new System.Drawing.Point(113, 179);
            this.lbl_Recordes.Name = "lbl_Recordes";
            this.lbl_Recordes.Size = new System.Drawing.Size(99, 27);
            this.lbl_Recordes.TabIndex = 25;
            this.lbl_Recordes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 178);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 27);
            this.label3.TabIndex = 24;
            this.label3.Text = "# Recordes : ";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(6, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(152, 29);
            this.label2.TabIndex = 3;
            this.label2.Text = "Local License History :";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(933, 208);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "International";
            this.tabPage2.UseVisualStyleBackColor = true;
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
            this.btn_Close.Location = new System.Drawing.Point(877, 671);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(113, 35);
            this.btn_Close.TabIndex = 4;
            this.btn_Close.Text = "Close";
            this.btn_Close.UseVisualStyleBackColor = false;
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // ctrl_PersonCard1
            // 
            this.ctrl_PersonCard1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ctrl_PersonCard1.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctrl_PersonCard1.Location = new System.Drawing.Point(221, 97);
            this.ctrl_PersonCard1.Margin = new System.Windows.Forms.Padding(4);
            this.ctrl_PersonCard1.Name = "ctrl_PersonCard1";
            this.ctrl_PersonCard1.Size = new System.Drawing.Size(769, 296);
            this.ctrl_PersonCard1.TabIndex = 0;
            // 
            // Frm_LicenseHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btn_Close;
            this.ClientSize = new System.Drawing.Size(998, 712);
            this.Controls.Add(this.ctrl_PersonCard1);
            this.Controls.Add(this.btn_Close);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Frm_LicenseHistory";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frm_LicenseHistory";
            this.Load += new System.EventHandler(this.Frm_LicenseHistory_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.Tab_International.ResumeLayout(false);
            this.Tab_Local.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_LocalLicenses)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private UserControls.ctrl_PersonCard ctrl_PersonCard1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_Close;
        private System.Windows.Forms.TabControl Tab_International;
        private System.Windows.Forms.TabPage Tab_Local;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_Recordes;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgv_LocalLicenses;
    }
}