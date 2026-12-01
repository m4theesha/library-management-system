namespace Library_Management_System__Final_project_
{
    partial class frm_addBook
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_addBook));
            this.pb_cover = new System.Windows.Forms.PictureBox();
            this.btn_pickImg = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_title = new System.Windows.Forms.TextBox();
            this.txt_des = new System.Windows.Forms.TextBox();
            this.lbl_des = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cb_category = new System.Windows.Forms.ComboBox();
            this.txt_quantity = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btn_addbook = new System.Windows.Forms.Button();
            this.pb_upload = new System.Windows.Forms.ProgressBar();
            this.lbl_prog = new System.Windows.Forms.Label();
            this.cb_author = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgv_authors = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.txt_search = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pb_cover)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_authors)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // pb_cover
            // 
            this.pb_cover.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_cover.Image = ((System.Drawing.Image)(resources.GetObject("pb_cover.Image")));
            this.pb_cover.Location = new System.Drawing.Point(23, 22);
            this.pb_cover.Name = "pb_cover";
            this.pb_cover.Size = new System.Drawing.Size(117, 152);
            this.pb_cover.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_cover.TabIndex = 1;
            this.pb_cover.TabStop = false;
            // 
            // btn_pickImg
            // 
            this.btn_pickImg.Location = new System.Drawing.Point(23, 190);
            this.btn_pickImg.Name = "btn_pickImg";
            this.btn_pickImg.Size = new System.Drawing.Size(117, 28);
            this.btn_pickImg.TabIndex = 2;
            this.btn_pickImg.Text = "Pick Image";
            this.btn_pickImg.UseVisualStyleBackColor = true;
            this.btn_pickImg.Click += new System.EventHandler(this.btn_pickImg_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(162, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Title";
            // 
            // txt_title
            // 
            this.txt_title.Location = new System.Drawing.Point(165, 41);
            this.txt_title.Name = "txt_title";
            this.txt_title.Size = new System.Drawing.Size(254, 22);
            this.txt_title.TabIndex = 4;
            // 
            // txt_des
            // 
            this.txt_des.Location = new System.Drawing.Point(23, 267);
            this.txt_des.MaxLength = 3000;
            this.txt_des.Multiline = true;
            this.txt_des.Name = "txt_des";
            this.txt_des.Size = new System.Drawing.Size(683, 174);
            this.txt_des.TabIndex = 6;
            this.txt_des.TextChanged += new System.EventHandler(this.txt_des_TextChanged);
            // 
            // lbl_des
            // 
            this.lbl_des.AutoSize = true;
            this.lbl_des.Location = new System.Drawing.Point(20, 248);
            this.lbl_des.Name = "lbl_des";
            this.lbl_des.Size = new System.Drawing.Size(125, 16);
            this.lbl_des.TabIndex = 5;
            this.lbl_des.Text = "Description (0/3000)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(162, 140);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Category";
            // 
            // cb_category
            // 
            this.cb_category.FormattingEnabled = true;
            this.cb_category.Items.AddRange(new object[] {
            "Fiction",
            "Non-Fiction",
            "Children\'s Books",
            "Reference",
            "Poetry",
            "Graphic Novels and Comics",
            "Classic Literature",
            "Religious/Spiritual",
            "Anthologies and Collections",
            "Drama/Plays",
            "Science Fiction",
            "Fantasy",
            "Historical Fiction",
            "Mystery/Thriller",
            "Romance",
            "Horror",
            "Adventure",
            "Self-Help",
            "Biography/Autobiography",
            "Health & Wellness",
            "Travel",
            "Cookbooks",
            "True Crime",
            "Business & Economics",
            "Politics & Current Affairs",
            "Science & Nature",
            "Parenting & Family",
            "Graphic Novels",
            "Humor",
            "Essays"});
            this.cb_category.Location = new System.Drawing.Point(165, 159);
            this.cb_category.Name = "cb_category";
            this.cb_category.Size = new System.Drawing.Size(195, 24);
            this.cb_category.TabIndex = 8;
            this.cb_category.Text = "Select Category";
            // 
            // txt_quantity
            // 
            this.txt_quantity.Location = new System.Drawing.Point(165, 218);
            this.txt_quantity.Name = "txt_quantity";
            this.txt_quantity.Size = new System.Drawing.Size(105, 22);
            this.txt_quantity.TabIndex = 10;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(162, 199);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 16);
            this.label4.TabIndex = 9;
            this.label4.Text = "Quanitity";
            // 
            // btn_addbook
            // 
            this.btn_addbook.BackColor = System.Drawing.Color.DodgerBlue;
            this.btn_addbook.ForeColor = System.Drawing.Color.White;
            this.btn_addbook.Location = new System.Drawing.Point(645, 476);
            this.btn_addbook.Name = "btn_addbook";
            this.btn_addbook.Size = new System.Drawing.Size(120, 31);
            this.btn_addbook.TabIndex = 11;
            this.btn_addbook.Text = "Add Book";
            this.btn_addbook.UseVisualStyleBackColor = false;
            this.btn_addbook.Click += new System.EventHandler(this.btn_addbook_Click);
            // 
            // pb_upload
            // 
            this.pb_upload.Location = new System.Drawing.Point(23, 488);
            this.pb_upload.Name = "pb_upload";
            this.pb_upload.Size = new System.Drawing.Size(605, 10);
            this.pb_upload.Step = 20;
            this.pb_upload.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.pb_upload.TabIndex = 12;
            this.pb_upload.Visible = false;
            // 
            // lbl_prog
            // 
            this.lbl_prog.AutoSize = true;
            this.lbl_prog.Location = new System.Drawing.Point(23, 466);
            this.lbl_prog.Name = "lbl_prog";
            this.lbl_prog.Size = new System.Drawing.Size(178, 16);
            this.lbl_prog.TabIndex = 13;
            this.lbl_prog.Text = "Uploading the cover image...";
            this.lbl_prog.Visible = false;
            // 
            // cb_author
            // 
            this.cb_author.FormattingEnabled = true;
            this.cb_author.Location = new System.Drawing.Point(165, 100);
            this.cb_author.Name = "cb_author";
            this.cb_author.Size = new System.Drawing.Size(195, 24);
            this.cb_author.TabIndex = 15;
            this.cb_author.Text = "Select Author";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(162, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 16);
            this.label2.TabIndex = 14;
            this.label2.Text = "Author";
            // 
            // dgv_authors
            // 
            this.dgv_authors.AllowUserToAddRows = false;
            this.dgv_authors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_authors.BackgroundColor = System.Drawing.Color.White;
            this.dgv_authors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_authors.Location = new System.Drawing.Point(449, 100);
            this.dgv_authors.Name = "dgv_authors";
            this.dgv_authors.ReadOnly = true;
            this.dgv_authors.RowHeadersWidth = 51;
            this.dgv_authors.RowTemplate.Height = 24;
            this.dgv_authors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_authors.Size = new System.Drawing.Size(316, 140);
            this.dgv_authors.TabIndex = 16;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.DimGray;
            this.label5.Location = new System.Drawing.Point(446, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(291, 32);
            this.label5.TabIndex = 17;
            this.label5.Text = "Author name with Id to select,\r\nIf the author is not in this list first add a new" +
    " author";
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // txt_search
            // 
            this.txt_search.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txt_search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_search.Location = new System.Drawing.Point(449, 74);
            this.txt_search.Name = "txt_search";
            this.txt_search.Size = new System.Drawing.Size(179, 22);
            this.txt_search.TabIndex = 18;
            this.txt_search.TextChanged += new System.EventHandler(this.txt_search_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(446, 55);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(127, 16);
            this.label6.TabIndex = 19;
            this.label6.Text = "Search authors here";
            // 
            // frm_addBook
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 536);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txt_search);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dgv_authors);
            this.Controls.Add(this.cb_author);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbl_prog);
            this.Controls.Add(this.pb_upload);
            this.Controls.Add(this.btn_addbook);
            this.Controls.Add(this.txt_quantity);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cb_category);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_des);
            this.Controls.Add(this.lbl_des);
            this.Controls.Add(this.txt_title);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_pickImg);
            this.Controls.Add(this.pb_cover);
            this.Name = "frm_addBook";
            this.Text = "AddBook";
            this.Load += new System.EventHandler(this.frm_addBook_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pb_cover)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_authors)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pb_cover;
        private System.Windows.Forms.Button btn_pickImg;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_title;
        private System.Windows.Forms.TextBox txt_des;
        private System.Windows.Forms.Label lbl_des;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cb_category;
        private System.Windows.Forms.TextBox txt_quantity;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btn_addbook;
        private System.Windows.Forms.ProgressBar pb_upload;
        private System.Windows.Forms.Label lbl_prog;
        private System.Windows.Forms.ComboBox cb_author;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgv_authors;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_search;
    }
}