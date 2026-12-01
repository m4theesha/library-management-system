namespace Library_Management_System__Final_project_
{
    partial class frm_reservations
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_reservations));
            this.label2 = new System.Windows.Forms.Label();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.ts_txt_query = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.dgv_reservations = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BookId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.User = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.For = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.cb_status = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.lbl_resId = new System.Windows.Forms.Label();
            this.rb_email = new System.Windows.Forms.RadioButton();
            this.rb_bookId = new System.Windows.Forms.RadioButton();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_reservations)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Sans Unicode", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(26, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(315, 16);
            this.label2.TabIndex = 60;
            this.label2.Text = "Click on a reservation to select for editing status";
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.Azure;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel1,
            this.ts_txt_query,
            this.toolStripButton1,
            this.toolStripSeparator1,
            this.toolStripLabel2});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(744, 27);
            this.toolStrip1.TabIndex = 59;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(136, 24);
            this.toolStripLabel1.Text = "Search reservations";
            // 
            // ts_txt_query
            // 
            this.ts_txt_query.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ts_txt_query.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ts_txt_query.Name = "ts_txt_query";
            this.ts_txt_query.Size = new System.Drawing.Size(200, 27);
            this.ts_txt_query.TextChanged += new System.EventHandler(this.ts_txt_query_TextChanged);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(29, 24);
            this.toolStripButton1.Text = "toolStripButton1";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 27);
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.Name = "toolStripLabel2";
            this.toolStripLabel2.Size = new System.Drawing.Size(73, 24);
            this.toolStripLabel2.Text = "Search by";
            // 
            // dgv_reservations
            // 
            this.dgv_reservations.AllowUserToAddRows = false;
            this.dgv_reservations.AllowUserToDeleteRows = false;
            this.dgv_reservations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgv_reservations.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.dgv_reservations.BackgroundColor = System.Drawing.Color.White;
            this.dgv_reservations.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_reservations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_reservations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.BookId,
            this.User,
            this.Status,
            this.Date,
            this.For});
            this.dgv_reservations.Location = new System.Drawing.Point(29, 71);
            this.dgv_reservations.MultiSelect = false;
            this.dgv_reservations.Name = "dgv_reservations";
            this.dgv_reservations.ReadOnly = true;
            this.dgv_reservations.RowHeadersWidth = 51;
            this.dgv_reservations.RowTemplate.Height = 24;
            this.dgv_reservations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_reservations.Size = new System.Drawing.Size(483, 217);
            this.dgv_reservations.TabIndex = 57;
            this.dgv_reservations.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_reservations_CellContentClick);
            // 
            // Id
            // 
            this.Id.HeaderText = "Id";
            this.Id.MinimumWidth = 6;
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            this.Id.Width = 47;
            // 
            // BookId
            // 
            this.BookId.HeaderText = "Book Id";
            this.BookId.MinimumWidth = 6;
            this.BookId.Name = "BookId";
            this.BookId.ReadOnly = true;
            this.BookId.Width = 82;
            // 
            // User
            // 
            this.User.HeaderText = "User Email";
            this.User.MinimumWidth = 6;
            this.User.Name = "User";
            this.User.ReadOnly = true;
            this.User.Width = 102;
            // 
            // Status
            // 
            this.Status.HeaderText = "Status";
            this.Status.MinimumWidth = 6;
            this.Status.Name = "Status";
            this.Status.ReadOnly = true;
            this.Status.Width = 73;
            // 
            // Date
            // 
            this.Date.HeaderText = "Date";
            this.Date.MinimumWidth = 6;
            this.Date.Name = "Date";
            this.Date.ReadOnly = true;
            this.Date.Width = 65;
            // 
            // For
            // 
            this.For.HeaderText = "For";
            this.For.MinimumWidth = 6;
            this.For.Name = "For";
            this.For.ReadOnly = true;
            this.For.Width = 56;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(532, 98);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 16);
            this.label1.TabIndex = 61;
            this.label1.Text = "Change status";
            // 
            // cb_status
            // 
            this.cb_status.FormattingEnabled = true;
            this.cb_status.Items.AddRange(new object[] {
            "onHold",
            "canceled",
            "pickedUp",
            "returnRequested",
            "returned"});
            this.cb_status.Location = new System.Drawing.Point(533, 118);
            this.cb_status.Name = "cb_status";
            this.cb_status.Size = new System.Drawing.Size(188, 24);
            this.cb_status.TabIndex = 62;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.DodgerBlue;
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(580, 169);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 29);
            this.button1.TabIndex = 63;
            this.button1.Text = "Save Status";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lbl_resId
            // 
            this.lbl_resId.AutoSize = true;
            this.lbl_resId.Location = new System.Drawing.Point(530, 71);
            this.lbl_resId.Name = "lbl_resId";
            this.lbl_resId.Size = new System.Drawing.Size(148, 16);
            this.lbl_resId.TabIndex = 64;
            this.lbl_resId.Text = "Selected reservation Id:";
            // 
            // rb_email
            // 
            this.rb_email.AutoSize = true;
            this.rb_email.BackColor = System.Drawing.Color.Azure;
            this.rb_email.Checked = true;
            this.rb_email.Location = new System.Drawing.Point(472, 4);
            this.rb_email.Name = "rb_email";
            this.rb_email.Size = new System.Drawing.Size(62, 20);
            this.rb_email.TabIndex = 65;
            this.rb_email.TabStop = true;
            this.rb_email.Text = "Email";
            this.rb_email.UseVisualStyleBackColor = false;
            // 
            // rb_bookId
            // 
            this.rb_bookId.AutoSize = true;
            this.rb_bookId.BackColor = System.Drawing.Color.Azure;
            this.rb_bookId.Location = new System.Drawing.Point(540, 4);
            this.rb_bookId.Name = "rb_bookId";
            this.rb_bookId.Size = new System.Drawing.Size(74, 20);
            this.rb_bookId.TabIndex = 66;
            this.rb_bookId.Text = "Book Id";
            this.rb_bookId.UseVisualStyleBackColor = false;
            // 
            // frm_reservations
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(744, 314);
            this.Controls.Add(this.rb_bookId);
            this.Controls.Add(this.rb_email);
            this.Controls.Add(this.lbl_resId);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cb_status);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.dgv_reservations);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frm_reservations";
            this.Text = "Reservations";
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_reservations)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripTextBox ts_txt_query;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.DataGridView dgv_reservations;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cb_status;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn BookId;
        private System.Windows.Forms.DataGridViewTextBoxColumn User;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn Date;
        private System.Windows.Forms.DataGridViewTextBoxColumn For;
        private System.Windows.Forms.Label lbl_resId;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private System.Windows.Forms.RadioButton rb_email;
        private System.Windows.Forms.RadioButton rb_bookId;
    }
}