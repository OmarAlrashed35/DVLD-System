namespace DVLD_MyProject.UserControls
{
    partial class ctrl_SearchPerson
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ctrl_SearchPerson));
            this.pnl_Filter = new System.Windows.Forms.Panel();
            this.btn_AddNewPerson = new System.Windows.Forms.Button();
            this.btn_Search = new System.Windows.Forms.Button();
            this.tb_SearchInput = new System.Windows.Forms.TextBox();
            this.cb_FilterBy = new System.Windows.Forms.ComboBox();
            this.ctrl_PersonCard = new DVLD_MyProject.UserControls.ctrl_PersonCard();
            this.pnl_Filter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Filter
            // 
            this.pnl_Filter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_Filter.Controls.Add(this.btn_AddNewPerson);
            this.pnl_Filter.Controls.Add(this.btn_Search);
            this.pnl_Filter.Controls.Add(this.tb_SearchInput);
            this.pnl_Filter.Controls.Add(this.cb_FilterBy);
            this.pnl_Filter.Location = new System.Drawing.Point(7, 7);
            this.pnl_Filter.Name = "pnl_Filter";
            this.pnl_Filter.Size = new System.Drawing.Size(774, 62);
            this.pnl_Filter.TabIndex = 1;
            // 
            // btn_AddNewPerson
            // 
            this.btn_AddNewPerson.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_AddNewPerson.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_AddNewPerson.BackgroundImage")));
            this.btn_AddNewPerson.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_AddNewPerson.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AddNewPerson.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_AddNewPerson.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AddNewPerson.ForeColor = System.Drawing.Color.White;
            this.btn_AddNewPerson.Location = new System.Drawing.Point(447, 16);
            this.btn_AddNewPerson.Name = "btn_AddNewPerson";
            this.btn_AddNewPerson.Padding = new System.Windows.Forms.Padding(3);
            this.btn_AddNewPerson.Size = new System.Drawing.Size(46, 27);
            this.btn_AddNewPerson.TabIndex = 3;
            this.btn_AddNewPerson.UseVisualStyleBackColor = false;
            this.btn_AddNewPerson.Click += new System.EventHandler(this.btn_AddNewPerson_Click);
            // 
            // btn_Search
            // 
            this.btn_Search.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_Search.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_Search.BackgroundImage")));
            this.btn_Search.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_Search.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Search.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Search.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Search.ForeColor = System.Drawing.Color.White;
            this.btn_Search.Location = new System.Drawing.Point(395, 16);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Padding = new System.Windows.Forms.Padding(3);
            this.btn_Search.Size = new System.Drawing.Size(46, 27);
            this.btn_Search.TabIndex = 2;
            this.btn_Search.UseVisualStyleBackColor = false;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // tb_SearchInput
            // 
            this.tb_SearchInput.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_SearchInput.Location = new System.Drawing.Point(197, 16);
            this.tb_SearchInput.Multiline = true;
            this.tb_SearchInput.Name = "tb_SearchInput";
            this.tb_SearchInput.Size = new System.Drawing.Size(179, 27);
            this.tb_SearchInput.TabIndex = 1;
            // 
            // cb_FilterBy
            // 
            this.cb_FilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_FilterBy.Font = new System.Drawing.Font("SF Pro Text", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_FilterBy.FormattingEnabled = true;
            this.cb_FilterBy.Items.AddRange(new object[] {
            "National No",
            "ID"});
            this.cb_FilterBy.Location = new System.Drawing.Point(12, 16);
            this.cb_FilterBy.Name = "cb_FilterBy";
            this.cb_FilterBy.Size = new System.Drawing.Size(179, 27);
            this.cb_FilterBy.TabIndex = 0;
            // 
            // ctrl_PersonCard
            // 
            this.ctrl_PersonCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ctrl_PersonCard.Font = new System.Drawing.Font("SF Pro Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctrl_PersonCard.Location = new System.Drawing.Point(7, 77);
            this.ctrl_PersonCard.Margin = new System.Windows.Forms.Padding(4);
            this.ctrl_PersonCard.Name = "ctrl_PersonCard";
            this.ctrl_PersonCard.Size = new System.Drawing.Size(774, 271);
            this.ctrl_PersonCard.TabIndex = 0;
            // 
            // ctrl_SearchPerson
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnl_Filter);
            this.Controls.Add(this.ctrl_PersonCard);
            this.Name = "ctrl_SearchPerson";
            this.Size = new System.Drawing.Size(787, 358);
            this.Load += new System.EventHandler(this.ctrl_SearchPerson_Load);
            this.pnl_Filter.ResumeLayout(false);
            this.pnl_Filter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnl_Filter;
        private System.Windows.Forms.Button btn_AddNewPerson;
        private System.Windows.Forms.Button btn_Search;
        private System.Windows.Forms.TextBox tb_SearchInput;
        private System.Windows.Forms.ComboBox cb_FilterBy;
        private ctrl_PersonCard ctrl_PersonCard;
    }
}
