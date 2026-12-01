namespace Library_Management_System__Final_project_
{
    partial class frm_admin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_admin));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.ts_lbl_acc = new System.Windows.Forms.ToolStripDropDownButton();
            this.myAccountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.switchToUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripDropDownButton();
            this.ts_addAcc = new System.Windows.Forms.ToolStripMenuItem();
            this.bOOKToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aUTHORToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripDropDownButton();
            this.ts_updateAcc = new System.Windows.Forms.ToolStripMenuItem();
            this.bOOKToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.aUTHORToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripDropDownButton();
            this.ts_deleteAcc = new System.Windows.Forms.ToolStripMenuItem();
            this.bOOKToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.aUTHORToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton5 = new System.Windows.Forms.ToolStripButton();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.Azure;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ts_lbl_acc,
            this.toolStripButton1,
            this.toolStripButton2,
            this.toolStripButton3,
            this.toolStripSeparator1,
            this.toolStripButton4,
            this.toolStripButton5});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 27);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // ts_lbl_acc
            // 
            this.ts_lbl_acc.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.ts_lbl_acc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.myAccountToolStripMenuItem,
            this.switchToUserToolStripMenuItem,
            this.logoutToolStripMenuItem});
            this.ts_lbl_acc.Image = ((System.Drawing.Image)(resources.GetObject("ts_lbl_acc.Image")));
            this.ts_lbl_acc.Name = "ts_lbl_acc";
            this.ts_lbl_acc.Size = new System.Drawing.Size(34, 24);
            // 
            // myAccountToolStripMenuItem
            // 
            this.myAccountToolStripMenuItem.Name = "myAccountToolStripMenuItem";
            this.myAccountToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.myAccountToolStripMenuItem.Text = "My Account";
            this.myAccountToolStripMenuItem.Click += new System.EventHandler(this.myAccountToolStripMenuItem_Click);
            // 
            // switchToUserToolStripMenuItem
            // 
            this.switchToUserToolStripMenuItem.Name = "switchToUserToolStripMenuItem";
            this.switchToUserToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.switchToUserToolStripMenuItem.Text = "Switch to user";
            this.switchToUserToolStripMenuItem.Click += new System.EventHandler(this.switchToUserToolStripMenuItem_Click);
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ts_addAcc,
            this.bOOKToolStripMenuItem,
            this.aUTHORToolStripMenuItem});
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(75, 24);
            this.toolStripButton1.Text = "ADD";
            // 
            // ts_addAcc
            // 
            this.ts_addAcc.Image = ((System.Drawing.Image)(resources.GetObject("ts_addAcc.Image")));
            this.ts_addAcc.Name = "ts_addAcc";
            this.ts_addAcc.Size = new System.Drawing.Size(160, 26);
            this.ts_addAcc.Text = "ACCOUNT";
            this.ts_addAcc.Click += new System.EventHandler(this.aCCOUNTToolStripMenuItem_Click);
            // 
            // bOOKToolStripMenuItem
            // 
            this.bOOKToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("bOOKToolStripMenuItem.Image")));
            this.bOOKToolStripMenuItem.Name = "bOOKToolStripMenuItem";
            this.bOOKToolStripMenuItem.Size = new System.Drawing.Size(160, 26);
            this.bOOKToolStripMenuItem.Text = "BOOK";
            this.bOOKToolStripMenuItem.Click += new System.EventHandler(this.bOOKToolStripMenuItem_Click);
            // 
            // aUTHORToolStripMenuItem
            // 
            this.aUTHORToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("aUTHORToolStripMenuItem.Image")));
            this.aUTHORToolStripMenuItem.Name = "aUTHORToolStripMenuItem";
            this.aUTHORToolStripMenuItem.Size = new System.Drawing.Size(160, 26);
            this.aUTHORToolStripMenuItem.Text = "AUTHOR";
            this.aUTHORToolStripMenuItem.Click += new System.EventHandler(this.aUTHORToolStripMenuItem_Click);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ts_updateAcc,
            this.bOOKToolStripMenuItem1,
            this.aUTHORToolStripMenuItem1});
            this.toolStripButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton2.Image")));
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(97, 24);
            this.toolStripButton2.Text = "UPDATE";
            // 
            // ts_updateAcc
            // 
            this.ts_updateAcc.Image = ((System.Drawing.Image)(resources.GetObject("ts_updateAcc.Image")));
            this.ts_updateAcc.Name = "ts_updateAcc";
            this.ts_updateAcc.Size = new System.Drawing.Size(160, 26);
            this.ts_updateAcc.Text = "ACCOUNT";
            this.ts_updateAcc.Click += new System.EventHandler(this.ts_updateAcc_Click);
            // 
            // bOOKToolStripMenuItem1
            // 
            this.bOOKToolStripMenuItem1.Image = ((System.Drawing.Image)(resources.GetObject("bOOKToolStripMenuItem1.Image")));
            this.bOOKToolStripMenuItem1.Name = "bOOKToolStripMenuItem1";
            this.bOOKToolStripMenuItem1.Size = new System.Drawing.Size(160, 26);
            this.bOOKToolStripMenuItem1.Text = "BOOK";
            this.bOOKToolStripMenuItem1.Click += new System.EventHandler(this.bOOKToolStripMenuItem1_Click);
            // 
            // aUTHORToolStripMenuItem1
            // 
            this.aUTHORToolStripMenuItem1.Image = ((System.Drawing.Image)(resources.GetObject("aUTHORToolStripMenuItem1.Image")));
            this.aUTHORToolStripMenuItem1.Name = "aUTHORToolStripMenuItem1";
            this.aUTHORToolStripMenuItem1.Size = new System.Drawing.Size(160, 26);
            this.aUTHORToolStripMenuItem1.Text = "AUTHOR";
            this.aUTHORToolStripMenuItem1.Click += new System.EventHandler(this.aUTHORToolStripMenuItem1_Click);
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ts_deleteAcc,
            this.bOOKToolStripMenuItem2,
            this.aUTHORToolStripMenuItem2});
            this.toolStripButton3.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton3.Image")));
            this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Size = new System.Drawing.Size(93, 24);
            this.toolStripButton3.Text = "DELETE";
            // 
            // ts_deleteAcc
            // 
            this.ts_deleteAcc.Image = ((System.Drawing.Image)(resources.GetObject("ts_deleteAcc.Image")));
            this.ts_deleteAcc.Name = "ts_deleteAcc";
            this.ts_deleteAcc.Size = new System.Drawing.Size(224, 26);
            this.ts_deleteAcc.Text = "ACCOUNT";
            this.ts_deleteAcc.Click += new System.EventHandler(this.ts_deleteAcc_Click);
            // 
            // bOOKToolStripMenuItem2
            // 
            this.bOOKToolStripMenuItem2.Image = ((System.Drawing.Image)(resources.GetObject("bOOKToolStripMenuItem2.Image")));
            this.bOOKToolStripMenuItem2.Name = "bOOKToolStripMenuItem2";
            this.bOOKToolStripMenuItem2.Size = new System.Drawing.Size(224, 26);
            this.bOOKToolStripMenuItem2.Text = "BOOK";
            this.bOOKToolStripMenuItem2.Click += new System.EventHandler(this.bOOKToolStripMenuItem2_Click);
            // 
            // aUTHORToolStripMenuItem2
            // 
            this.aUTHORToolStripMenuItem2.Image = ((System.Drawing.Image)(resources.GetObject("aUTHORToolStripMenuItem2.Image")));
            this.aUTHORToolStripMenuItem2.Name = "aUTHORToolStripMenuItem2";
            this.aUTHORToolStripMenuItem2.Size = new System.Drawing.Size(224, 26);
            this.aUTHORToolStripMenuItem2.Text = "AUTHOR";
            this.aUTHORToolStripMenuItem2.Click += new System.EventHandler(this.aUTHORToolStripMenuItem2_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 27);
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton4.Image")));
            this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Size = new System.Drawing.Size(116, 24);
            this.toolStripButton4.Text = "Reservations";
            this.toolStripButton4.Click += new System.EventHandler(this.toolStripButton4_Click);
            // 
            // toolStripButton5
            // 
            this.toolStripButton5.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton5.Image")));
            this.toolStripButton5.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton5.Name = "toolStripButton5";
            this.toolStripButton5.Size = new System.Drawing.Size(94, 24);
            this.toolStripButton5.Text = "Inventory";
            this.toolStripButton5.Click += new System.EventHandler(this.toolStripButton5_Click);
            // 
            // frm_admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.toolStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frm_admin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Panel";
            this.Load += new System.EventHandler(this.frm_admin_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripDropDownButton ts_lbl_acc;
        private System.Windows.Forms.ToolStripMenuItem myAccountToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem switchToUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripDropDownButton toolStripButton1;
        private System.Windows.Forms.ToolStripMenuItem ts_addAcc;
        private System.Windows.Forms.ToolStripMenuItem bOOKToolStripMenuItem;
        private System.Windows.Forms.ToolStripDropDownButton toolStripButton2;
        private System.Windows.Forms.ToolStripMenuItem ts_updateAcc;
        private System.Windows.Forms.ToolStripMenuItem bOOKToolStripMenuItem1;
        private System.Windows.Forms.ToolStripDropDownButton toolStripButton3;
        private System.Windows.Forms.ToolStripMenuItem ts_deleteAcc;
        private System.Windows.Forms.ToolStripMenuItem bOOKToolStripMenuItem2;
        private System.Windows.Forms.ToolStripButton toolStripButton4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem aUTHORToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aUTHORToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem aUTHORToolStripMenuItem2;
        private System.Windows.Forms.ToolStripButton toolStripButton5;
    }
}