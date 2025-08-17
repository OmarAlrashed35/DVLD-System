namespace DVLD_MyProject
{
    partial class Frm_ShowLDL_Detilse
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
            this.button1 = new System.Windows.Forms.Button();
            this.ctrl_ShowLocalApplicationDetilse2 = new DVLD_MyProject.UserControls.ctrl_ShowLocalApplicationDetilse();
            this.ctrl_ShowApplicationDetilse1 = new DVLD_MyProject.UserControls.ctrl_ShowApplicationDetilse();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button1.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(725, 437);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(110, 36);
            this.button1.TabIndex = 2;
            this.button1.Text = "Close";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // ctrl_ShowLocalApplicationDetilse2
            // 
            this.ctrl_ShowLocalApplicationDetilse2.BackColor = System.Drawing.Color.White;
            this.ctrl_ShowLocalApplicationDetilse2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ctrl_ShowLocalApplicationDetilse2.Location = new System.Drawing.Point(12, 12);
            this.ctrl_ShowLocalApplicationDetilse2.Name = "ctrl_ShowLocalApplicationDetilse2";
            this.ctrl_ShowLocalApplicationDetilse2.Size = new System.Drawing.Size(823, 128);
            this.ctrl_ShowLocalApplicationDetilse2.TabIndex = 3;
            // 
            // ctrl_ShowApplicationDetilse1
            // 
            this.ctrl_ShowApplicationDetilse1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ctrl_ShowApplicationDetilse1.Location = new System.Drawing.Point(12, 146);
            this.ctrl_ShowApplicationDetilse1.Name = "ctrl_ShowApplicationDetilse1";
            this.ctrl_ShowApplicationDetilse1.Size = new System.Drawing.Size(823, 285);
            this.ctrl_ShowApplicationDetilse1.TabIndex = 1;
            // 
            // Frm_ShowLDL_Detilse
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.button1;
            this.ClientSize = new System.Drawing.Size(847, 485);
            this.Controls.Add(this.ctrl_ShowLocalApplicationDetilse2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.ctrl_ShowApplicationDetilse1);
            this.Name = "Frm_ShowLDL_Detilse";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frm_ShowLDL_Detilse";
            this.Load += new System.EventHandler(this.Frm_ShowLDL_Detilse_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private UserControls.ctrl_ShowApplicationDetilse ctrl_ShowApplicationDetilse1;
        private System.Windows.Forms.Button button1;
        private UserControls.ctrl_ShowLocalApplicationDetilse ctrl_ShowLocalApplicationDetilse2;
    }
}