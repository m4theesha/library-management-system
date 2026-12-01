namespace Library_Management_System__Final_project_
{
    partial class frm_fines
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_fines));
            this.lbl_fine = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_online = new System.Windows.Forms.Button();
            this.btn_inPerson = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_fine
            // 
            this.lbl_fine.AutoSize = true;
            this.lbl_fine.BackColor = System.Drawing.Color.Transparent;
            this.lbl_fine.Font = new System.Drawing.Font("Leelawadee UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fine.Location = new System.Drawing.Point(36, 36);
            this.lbl_fine.Name = "lbl_fine";
            this.lbl_fine.Size = new System.Drawing.Size(110, 23);
            this.lbl_fine.TabIndex = 0;
            this.lbl_fine.Text = "Fine amount";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Gendy", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(37, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(257, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "How would you like to pay your fines?";
            // 
            // btn_online
            // 
            this.btn_online.Enabled = false;
            this.btn_online.Location = new System.Drawing.Point(40, 113);
            this.btn_online.Name = "btn_online";
            this.btn_online.Size = new System.Drawing.Size(106, 31);
            this.btn_online.TabIndex = 2;
            this.btn_online.Text = "Pay Online";
            this.btn_online.UseVisualStyleBackColor = true;
            this.btn_online.Visible = false;
            this.btn_online.Click += new System.EventHandler(this.btn_online_Click);
            // 
            // btn_inPerson
            // 
            this.btn_inPerson.Location = new System.Drawing.Point(108, 113);
            this.btn_inPerson.Name = "btn_inPerson";
            this.btn_inPerson.Size = new System.Drawing.Size(111, 31);
            this.btn_inPerson.TabIndex = 3;
            this.btn_inPerson.Text = "Pay in-person";
            this.btn_inPerson.UseVisualStyleBackColor = true;
            this.btn_inPerson.Click += new System.EventHandler(this.btn_inPerson_Click);
            // 
            // frm_fines
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(325, 176);
            this.Controls.Add(this.btn_inPerson);
            this.Controls.Add(this.btn_online);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbl_fine);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.Name = "frm_fines";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "              ";
            this.Load += new System.EventHandler(this.frm_fines_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_fine;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_online;
        private System.Windows.Forms.Button btn_inPerson;
    }
}