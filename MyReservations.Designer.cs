namespace Library_Management_System__Final_project_
{
    partial class frm_myReservations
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
            this.dgv_reservations = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Book = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.due = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_reservations)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_reservations
            // 
            this.dgv_reservations.AllowUserToAddRows = false;
            this.dgv_reservations.AllowUserToDeleteRows = false;
            this.dgv_reservations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_reservations.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.dgv_reservations.BackgroundColor = System.Drawing.Color.White;
            this.dgv_reservations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_reservations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.Book,
            this.status,
            this.due});
            this.dgv_reservations.Location = new System.Drawing.Point(22, 45);
            this.dgv_reservations.MultiSelect = false;
            this.dgv_reservations.Name = "dgv_reservations";
            this.dgv_reservations.ReadOnly = true;
            this.dgv_reservations.RowHeadersWidth = 51;
            this.dgv_reservations.RowTemplate.Height = 24;
            this.dgv_reservations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_reservations.Size = new System.Drawing.Size(749, 381);
            this.dgv_reservations.TabIndex = 59;
            this.dgv_reservations.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_reservations_CellContentClick);
            this.dgv_reservations.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_reservations_CellContentDoubleClick);
            // 
            // Id
            // 
            this.Id.HeaderText = "Reservation Id";
            this.Id.MinimumWidth = 6;
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            // 
            // Book
            // 
            this.Book.HeaderText = "Book";
            this.Book.MinimumWidth = 6;
            this.Book.Name = "Book";
            this.Book.ReadOnly = true;
            // 
            // status
            // 
            this.status.HeaderText = "Status";
            this.status.MinimumWidth = 6;
            this.status.Name = "status";
            this.status.ReadOnly = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(403, 16);
            this.label1.TabIndex = 60;
            this.label1.Text = "Single click to request return and Double click to cancel reservation";
            // 
            // due
            // 
            this.due.HeaderText = "Due";
            this.due.MinimumWidth = 6;
            this.due.Name = "due";
            this.due.ReadOnly = true;
            // 
            // frm_myReservations
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgv_reservations);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.Name = "frm_myReservations";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My Reservations";
            this.Load += new System.EventHandler(this.frm_myReservations_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_reservations)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_reservations;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Book;
        private System.Windows.Forms.DataGridViewTextBoxColumn status;
        private System.Windows.Forms.DataGridViewTextBoxColumn due;
    }
}