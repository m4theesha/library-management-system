namespace Library_Management_System__Final_project_
{
    partial class frm_updateAuthor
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
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_update = new System.Windows.Forms.Button();
            this.txt_name = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_image = new System.Windows.Forms.Button();
            this.pb_img = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cb_author = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_searchAuthors = new System.Windows.Forms.TextBox();
            this.dgv_authors = new System.Windows.Forms.DataGridView();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pb_img)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_authors)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Leelawadee UI", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(27, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(288, 15);
            this.label3.TabIndex = 13;
            this.label3.Text = "Always crop images to 1:1 to prevent display issues";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Console", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(39, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 13);
            this.label2.TabIndex = 12;
            this.label2.Text = "1:1 Image";
            // 
            // btn_update
            // 
            this.btn_update.BackColor = System.Drawing.Color.DodgerBlue;
            this.btn_update.ForeColor = System.Drawing.Color.White;
            this.btn_update.Location = new System.Drawing.Point(576, 308);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(115, 28);
            this.btn_update.TabIndex = 11;
            this.btn_update.Text = "Update Author";
            this.btn_update.UseVisualStyleBackColor = false;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // txt_name
            // 
            this.txt_name.Location = new System.Drawing.Point(151, 158);
            this.txt_name.Name = "txt_name";
            this.txt_name.Size = new System.Drawing.Size(160, 22);
            this.txt_name.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(148, 139);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 9;
            this.label1.Text = "Name";
            // 
            // btn_image
            // 
            this.btn_image.Location = new System.Drawing.Point(30, 254);
            this.btn_image.Name = "btn_image";
            this.btn_image.Size = new System.Drawing.Size(100, 27);
            this.btn_image.TabIndex = 8;
            this.btn_image.Text = "Pick Image";
            this.btn_image.UseVisualStyleBackColor = true;
            // 
            // pb_img
            // 
            this.pb_img.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pb_img.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pb_img.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_img.Location = new System.Drawing.Point(30, 139);
            this.pb_img.Name = "pb_img";
            this.pb_img.Size = new System.Drawing.Size(100, 100);
            this.pb_img.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_img.TabIndex = 7;
            this.pb_img.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(27, 23);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(167, 16);
            this.label4.TabIndex = 14;
            this.label4.Text = "Select author to edit details";
            // 
            // cb_author
            // 
            this.cb_author.FormattingEnabled = true;
            this.cb_author.Location = new System.Drawing.Point(30, 43);
            this.cb_author.Name = "cb_author";
            this.cb_author.Size = new System.Drawing.Size(159, 24);
            this.cb_author.TabIndex = 15;
            this.cb_author.SelectedIndexChanged += new System.EventHandler(this.cb_author_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(372, 18);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(127, 16);
            this.label5.TabIndex = 46;
            this.label5.Text = "Search authors here";
            // 
            // txt_searchAuthors
            // 
            this.txt_searchAuthors.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txt_searchAuthors.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_searchAuthors.Location = new System.Drawing.Point(375, 37);
            this.txt_searchAuthors.Name = "txt_searchAuthors";
            this.txt_searchAuthors.Size = new System.Drawing.Size(179, 22);
            this.txt_searchAuthors.TabIndex = 45;
            this.txt_searchAuthors.TextChanged += new System.EventHandler(this.txt_searchAuthors_TextChanged);
            // 
            // dgv_authors
            // 
            this.dgv_authors.AllowUserToAddRows = false;
            this.dgv_authors.AllowUserToDeleteRows = false;
            this.dgv_authors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_authors.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.dgv_authors.BackgroundColor = System.Drawing.Color.White;
            this.dgv_authors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_authors.Location = new System.Drawing.Point(375, 65);
            this.dgv_authors.MultiSelect = false;
            this.dgv_authors.Name = "dgv_authors";
            this.dgv_authors.ReadOnly = true;
            this.dgv_authors.RowHeadersWidth = 51;
            this.dgv_authors.RowTemplate.Height = 24;
            this.dgv_authors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_authors.Size = new System.Drawing.Size(316, 217);
            this.dgv_authors.TabIndex = 44;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(294, 304);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(260, 32);
            this.label6.TabIndex = 47;
            this.label6.Text = "It may take some time to upload the image,\r\nonce done it will notify you";
            // 
            // frm_updateAuthor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(718, 358);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_searchAuthors);
            this.Controls.Add(this.dgv_authors);
            this.Controls.Add(this.cb_author);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_update);
            this.Controls.Add(this.txt_name);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_image);
            this.Controls.Add(this.pb_img);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.Name = "frm_updateAuthor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Update Author";
            this.Load += new System.EventHandler(this.frm_updateAuthor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pb_img)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_authors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.TextBox txt_name;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_image;
        private System.Windows.Forms.PictureBox pb_img;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cb_author;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_searchAuthors;
        private System.Windows.Forms.DataGridView dgv_authors;
        private System.Windows.Forms.Label label6;
    }
}