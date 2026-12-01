namespace Library_Management_System__Final_project_
{
    partial class frm_updateBook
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_updateBook));
            this.label6 = new System.Windows.Forms.Label();
            this.txt_searchBooks = new System.Windows.Forms.TextBox();
            this.dgv_books = new System.Windows.Forms.DataGridView();
            this.cb_author = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_quantity = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cb_category = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_des = new System.Windows.Forms.TextBox();
            this.lbl_des = new System.Windows.Forms.Label();
            this.txt_title = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_pickImg = new System.Windows.Forms.Button();
            this.pb_cover = new System.Windows.Forms.PictureBox();
            this.lbl_prog = new System.Windows.Forms.Label();
            this.pb_upload = new System.Windows.Forms.ProgressBar();
            this.btn_addbook = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.label7 = new System.Windows.Forms.Label();
            this.cb_book = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_searchAuthors = new System.Windows.Forms.TextBox();
            this.dgv_authors = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_books)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_cover)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_authors)).BeginInit();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(451, 154);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(121, 16);
            this.label6.TabIndex = 35;
            this.label6.Text = "Search books here";
            // 
            // txt_searchBooks
            // 
            this.txt_searchBooks.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txt_searchBooks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_searchBooks.Location = new System.Drawing.Point(454, 173);
            this.txt_searchBooks.Name = "txt_searchBooks";
            this.txt_searchBooks.Size = new System.Drawing.Size(179, 22);
            this.txt_searchBooks.TabIndex = 34;
            this.txt_searchBooks.TextChanged += new System.EventHandler(this.txt_search_TextChanged);
            // 
            // dgv_books
            // 
            this.dgv_books.AllowUserToAddRows = false;
            this.dgv_books.AllowUserToDeleteRows = false;
            this.dgv_books.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgv_books.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.dgv_books.BackgroundColor = System.Drawing.Color.White;
            this.dgv_books.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_books.Location = new System.Drawing.Point(454, 204);
            this.dgv_books.MultiSelect = false;
            this.dgv_books.Name = "dgv_books";
            this.dgv_books.ReadOnly = true;
            this.dgv_books.RowHeadersWidth = 51;
            this.dgv_books.RowTemplate.Height = 24;
            this.dgv_books.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_books.Size = new System.Drawing.Size(316, 100);
            this.dgv_books.TabIndex = 32;
            // 
            // cb_author
            // 
            this.cb_author.FormattingEnabled = true;
            this.cb_author.Location = new System.Drawing.Point(170, 164);
            this.cb_author.Name = "cb_author";
            this.cb_author.Size = new System.Drawing.Size(195, 24);
            this.cb_author.TabIndex = 31;
            this.cb_author.Text = "Select Author";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(167, 145);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 16);
            this.label2.TabIndex = 30;
            this.label2.Text = "Author";
            // 
            // txt_quantity
            // 
            this.txt_quantity.Location = new System.Drawing.Point(170, 282);
            this.txt_quantity.Name = "txt_quantity";
            this.txt_quantity.Size = new System.Drawing.Size(105, 22);
            this.txt_quantity.TabIndex = 29;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(167, 263);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 16);
            this.label4.TabIndex = 28;
            this.label4.Text = "Quanitity";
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
            this.cb_category.Location = new System.Drawing.Point(170, 223);
            this.cb_category.Name = "cb_category";
            this.cb_category.Size = new System.Drawing.Size(195, 24);
            this.cb_category.TabIndex = 27;
            this.cb_category.Text = "Select Category";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(167, 204);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 16);
            this.label3.TabIndex = 26;
            this.label3.Text = "Category";
            // 
            // txt_des
            // 
            this.txt_des.Location = new System.Drawing.Point(28, 332);
            this.txt_des.MaxLength = 3000;
            this.txt_des.Multiline = true;
            this.txt_des.Name = "txt_des";
            this.txt_des.Size = new System.Drawing.Size(683, 174);
            this.txt_des.TabIndex = 25;
            this.txt_des.TextChanged += new System.EventHandler(this.txt_des_TextChanged);
            // 
            // lbl_des
            // 
            this.lbl_des.AutoSize = true;
            this.lbl_des.Location = new System.Drawing.Point(25, 313);
            this.lbl_des.Name = "lbl_des";
            this.lbl_des.Size = new System.Drawing.Size(125, 16);
            this.lbl_des.TabIndex = 24;
            this.lbl_des.Text = "Description (0/3000)";
            // 
            // txt_title
            // 
            this.txt_title.Location = new System.Drawing.Point(170, 105);
            this.txt_title.Name = "txt_title";
            this.txt_title.Size = new System.Drawing.Size(254, 22);
            this.txt_title.TabIndex = 23;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(167, 86);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 16);
            this.label1.TabIndex = 22;
            this.label1.Text = "Title";
            // 
            // btn_pickImg
            // 
            this.btn_pickImg.Location = new System.Drawing.Point(28, 254);
            this.btn_pickImg.Name = "btn_pickImg";
            this.btn_pickImg.Size = new System.Drawing.Size(117, 28);
            this.btn_pickImg.TabIndex = 21;
            this.btn_pickImg.Text = "Pick Image";
            this.btn_pickImg.UseVisualStyleBackColor = true;
            this.btn_pickImg.Click += new System.EventHandler(this.btn_pickImg_Click);
            // 
            // pb_cover
            // 
            this.pb_cover.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_cover.Image = ((System.Drawing.Image)(resources.GetObject("pb_cover.Image")));
            this.pb_cover.Location = new System.Drawing.Point(28, 86);
            this.pb_cover.Name = "pb_cover";
            this.pb_cover.Size = new System.Drawing.Size(117, 152);
            this.pb_cover.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_cover.TabIndex = 20;
            this.pb_cover.TabStop = false;
            // 
            // lbl_prog
            // 
            this.lbl_prog.AutoSize = true;
            this.lbl_prog.Location = new System.Drawing.Point(28, 522);
            this.lbl_prog.Name = "lbl_prog";
            this.lbl_prog.Size = new System.Drawing.Size(178, 16);
            this.lbl_prog.TabIndex = 38;
            this.lbl_prog.Text = "Uploading the cover image...";
            this.lbl_prog.Visible = false;
            // 
            // pb_upload
            // 
            this.pb_upload.Location = new System.Drawing.Point(28, 544);
            this.pb_upload.Name = "pb_upload";
            this.pb_upload.Size = new System.Drawing.Size(605, 10);
            this.pb_upload.Step = 20;
            this.pb_upload.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.pb_upload.TabIndex = 37;
            this.pb_upload.Visible = false;
            // 
            // btn_addbook
            // 
            this.btn_addbook.BackColor = System.Drawing.Color.DodgerBlue;
            this.btn_addbook.ForeColor = System.Drawing.Color.White;
            this.btn_addbook.Location = new System.Drawing.Point(650, 532);
            this.btn_addbook.Name = "btn_addbook";
            this.btn_addbook.Size = new System.Drawing.Size(120, 31);
            this.btn_addbook.TabIndex = 36;
            this.btn_addbook.Text = "Update Book";
            this.btn_addbook.UseVisualStyleBackColor = false;
            this.btn_addbook.Click += new System.EventHandler(this.btn_addbook_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(25, 14);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(152, 16);
            this.label7.TabIndex = 39;
            this.label7.Text = "Select book id to update";
            // 
            // cb_book
            // 
            this.cb_book.FormattingEnabled = true;
            this.cb_book.Location = new System.Drawing.Point(28, 33);
            this.cb_book.Name = "cb_book";
            this.cb_book.Size = new System.Drawing.Size(152, 24);
            this.cb_book.TabIndex = 40;
            this.cb_book.SelectedIndexChanged += new System.EventHandler(this.cb_book_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(451, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(127, 16);
            this.label5.TabIndex = 43;
            this.label5.Text = "Search authors here";
            // 
            // txt_searchAuthors
            // 
            this.txt_searchAuthors.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txt_searchAuthors.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_searchAuthors.Location = new System.Drawing.Point(454, 28);
            this.txt_searchAuthors.Name = "txt_searchAuthors";
            this.txt_searchAuthors.Size = new System.Drawing.Size(179, 22);
            this.txt_searchAuthors.TabIndex = 42;
            this.txt_searchAuthors.TextChanged += new System.EventHandler(this.txt_authors_TextChanged);
            // 
            // dgv_authors
            // 
            this.dgv_authors.AllowUserToAddRows = false;
            this.dgv_authors.AllowUserToDeleteRows = false;
            this.dgv_authors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_authors.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.dgv_authors.BackgroundColor = System.Drawing.Color.White;
            this.dgv_authors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_authors.Location = new System.Drawing.Point(454, 56);
            this.dgv_authors.MultiSelect = false;
            this.dgv_authors.Name = "dgv_authors";
            this.dgv_authors.ReadOnly = true;
            this.dgv_authors.RowHeadersWidth = 51;
            this.dgv_authors.RowTemplate.Height = 24;
            this.dgv_authors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_authors.Size = new System.Drawing.Size(316, 90);
            this.dgv_authors.TabIndex = 41;
            // 
            // frm_updateBook
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 591);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_searchAuthors);
            this.Controls.Add(this.dgv_authors);
            this.Controls.Add(this.cb_book);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.lbl_prog);
            this.Controls.Add(this.pb_upload);
            this.Controls.Add(this.btn_addbook);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txt_searchBooks);
            this.Controls.Add(this.dgv_books);
            this.Controls.Add(this.cb_author);
            this.Controls.Add(this.label2);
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
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.Name = "frm_updateBook";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Update Book";
            this.Load += new System.EventHandler(this.frm_updateBook_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_books)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_cover)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_authors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_searchBooks;
        private System.Windows.Forms.DataGridView dgv_books;
        private System.Windows.Forms.ComboBox cb_author;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_quantity;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cb_category;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_des;
        private System.Windows.Forms.Label lbl_des;
        private System.Windows.Forms.TextBox txt_title;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_pickImg;
        private System.Windows.Forms.PictureBox pb_cover;
        private System.Windows.Forms.Label lbl_prog;
        private System.Windows.Forms.ProgressBar pb_upload;
        private System.Windows.Forms.Button btn_addbook;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.ComboBox cb_book;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_searchAuthors;
        private System.Windows.Forms.DataGridView dgv_authors;
    }
}