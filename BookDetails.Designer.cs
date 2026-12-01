namespace Library_Management_System__Final_project_
{
    partial class frm_bookDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_bookDetails));
            this.pb_cover = new System.Windows.Forms.PictureBox();
            this.lbl_title = new System.Windows.Forms.Label();
            this.lbl_author = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_des = new System.Windows.Forms.Label();
            this.btn_reserve = new System.Windows.Forms.Button();
            this.lbl_quantity = new System.Windows.Forms.Label();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.lbl_cat = new System.Windows.Forms.Label();
            this.pb_author = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.pb_cover)).BeginInit();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_author)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pb_cover
            // 
            this.pb_cover.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_cover.Image = ((System.Drawing.Image)(resources.GetObject("pb_cover.Image")));
            this.pb_cover.Location = new System.Drawing.Point(12, 39);
            this.pb_cover.Name = "pb_cover";
            this.pb_cover.Size = new System.Drawing.Size(117, 152);
            this.pb_cover.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_cover.TabIndex = 0;
            this.pb_cover.TabStop = false;
            // 
            // lbl_title
            // 
            this.lbl_title.AutoSize = true;
            this.lbl_title.Font = new System.Drawing.Font("Gendy", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_title.Location = new System.Drawing.Point(140, 41);
            this.lbl_title.Name = "lbl_title";
            this.lbl_title.Size = new System.Drawing.Size(43, 22);
            this.lbl_title.TabIndex = 1;
            this.lbl_title.Text = "Title";
            // 
            // lbl_author
            // 
            this.lbl_author.AutoSize = true;
            this.lbl_author.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_author.ForeColor = System.Drawing.Color.Gray;
            this.lbl_author.Location = new System.Drawing.Point(56, 16);
            this.lbl_author.Name = "lbl_author";
            this.lbl_author.Size = new System.Drawing.Size(50, 18);
            this.lbl_author.TabIndex = 2;
            this.lbl_author.Text = "author";
            this.lbl_author.Click += new System.EventHandler(this.lbl_author_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Gendy", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 209);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Description";
            // 
            // lbl_des
            // 
            this.lbl_des.AutoSize = true;
            this.lbl_des.ForeColor = System.Drawing.Color.Gray;
            this.lbl_des.Location = new System.Drawing.Point(12, 232);
            this.lbl_des.MaximumSize = new System.Drawing.Size(550, 0);
            this.lbl_des.Name = "lbl_des";
            this.lbl_des.Size = new System.Drawing.Size(32, 16);
            this.lbl_des.TabIndex = 4;
            this.lbl_des.Text = "Des";
            // 
            // btn_reserve
            // 
            this.btn_reserve.BackColor = System.Drawing.Color.DodgerBlue;
            this.btn_reserve.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_reserve.FlatAppearance.BorderSize = 0;
            this.btn_reserve.Font = new System.Drawing.Font("Lucida Sans Unicode", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_reserve.ForeColor = System.Drawing.Color.White;
            this.btn_reserve.Location = new System.Drawing.Point(145, 168);
            this.btn_reserve.Margin = new System.Windows.Forms.Padding(0);
            this.btn_reserve.Name = "btn_reserve";
            this.btn_reserve.Size = new System.Drawing.Size(88, 31);
            this.btn_reserve.TabIndex = 5;
            this.btn_reserve.Text = "Reserve";
            this.btn_reserve.UseVisualStyleBackColor = false;
            this.btn_reserve.Click += new System.EventHandler(this.btn_reserve_Click);
            // 
            // lbl_quantity
            // 
            this.lbl_quantity.AutoSize = true;
            this.lbl_quantity.ForeColor = System.Drawing.Color.Gray;
            this.lbl_quantity.Location = new System.Drawing.Point(236, 175);
            this.lbl_quantity.Name = "lbl_quantity";
            this.lbl_quantity.Size = new System.Drawing.Size(53, 16);
            this.lbl_quantity.TabIndex = 6;
            this.lbl_quantity.Text = "quantity";
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.Azure;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(659, 27);
            this.toolStrip1.TabIndex = 7;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(124, 24);
            this.toolStripButton1.Text = "Back to home";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // lbl_cat
            // 
            this.lbl_cat.AutoSize = true;
            this.lbl_cat.Location = new System.Drawing.Point(142, 138);
            this.lbl_cat.Name = "lbl_cat";
            this.lbl_cat.Size = new System.Drawing.Size(62, 16);
            this.lbl_cat.TabIndex = 8;
            this.lbl_cat.Text = "Category";
            // 
            // pb_author
            // 
            this.pb_author.Location = new System.Drawing.Point(0, 0);
            this.pb_author.Name = "pb_author";
            this.pb_author.Size = new System.Drawing.Size(50, 50);
            this.pb_author.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_author.TabIndex = 9;
            this.pb_author.TabStop = false;
            this.pb_author.Click += new System.EventHandler(this.pb_author_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.pb_author);
            this.panel1.Controls.Add(this.lbl_author);
            this.panel1.Location = new System.Drawing.Point(144, 75);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 50);
            this.panel1.TabIndex = 10;
            this.panel1.Click += new System.EventHandler(this.panel1_Click);
            // 
            // frm_bookDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(659, 450);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lbl_cat);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.lbl_quantity);
            this.Controls.Add(this.btn_reserve);
            this.Controls.Add(this.lbl_des);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbl_title);
            this.Controls.Add(this.pb_cover);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frm_bookDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BookDetails";
            this.Load += new System.EventHandler(this.frm_bookDetails_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pb_cover)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_author)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pb_cover;
        private System.Windows.Forms.Label lbl_title;
        private System.Windows.Forms.Label lbl_author;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_des;
        private System.Windows.Forms.Button btn_reserve;
        private System.Windows.Forms.Label lbl_quantity;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.Label lbl_cat;
        private System.Windows.Forms.PictureBox pb_author;
        private System.Windows.Forms.Panel panel1;
    }
}