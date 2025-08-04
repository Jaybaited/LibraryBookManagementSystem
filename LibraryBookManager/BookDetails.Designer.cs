namespace LibraryBookManager
{
    partial class BookDetails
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtTitle = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewReturned = new System.Windows.Forms.DataGridView();
            this.dataGridViewIssued = new System.Windows.Forms.DataGridView();
            this.btnRefreshIB = new System.Windows.Forms.Button();
            this.btnRefeshRB = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReturned)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIssued)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(119)))), ((int)(((byte)(182)))));
            this.panel1.Controls.Add(this.btnRefreshIB);
            this.panel1.Controls.Add(this.txtTitle);
            this.panel1.Location = new System.Drawing.Point(-2, -2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1257, 47);
            this.panel1.TabIndex = 12;
            // 
            // txtTitle
            // 
            this.txtTitle.AutoSize = true;
            this.txtTitle.Font = new System.Drawing.Font("Calibri", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTitle.ForeColor = System.Drawing.Color.White;
            this.txtTitle.Location = new System.Drawing.Point(468, 5);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(195, 36);
            this.txtTitle.TabIndex = 2;
            this.txtTitle.Text = "ISSUED BOOKS";
            this.txtTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(119)))), ((int)(((byte)(182)))));
            this.panel2.Controls.Add(this.btnRefeshRB);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Location = new System.Drawing.Point(-2, 307);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1257, 47);
            this.panel2.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(468, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(238, 36);
            this.label1.TabIndex = 2;
            this.label1.Text = "RETURNED BOOKS";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dataGridViewReturned
            // 
            this.dataGridViewReturned.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewReturned.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridViewReturned.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewReturned.Location = new System.Drawing.Point(-2, 354);
            this.dataGridViewReturned.Name = "dataGridViewReturned";
            this.dataGridViewReturned.Size = new System.Drawing.Size(1257, 242);
            this.dataGridViewReturned.TabIndex = 14;
            // 
            // dataGridViewIssued
            // 
            this.dataGridViewIssued.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewIssued.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridViewIssued.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewIssued.Location = new System.Drawing.Point(-2, 42);
            this.dataGridViewIssued.Name = "dataGridViewIssued";
            this.dataGridViewIssued.Size = new System.Drawing.Size(1257, 242);
            this.dataGridViewIssued.TabIndex = 13;
            // 
            // btnRefreshIB
            // 
            this.btnRefreshIB.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnRefreshIB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshIB.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshIB.Location = new System.Drawing.Point(1163, 8);
            this.btnRefreshIB.Name = "btnRefreshIB";
            this.btnRefreshIB.Size = new System.Drawing.Size(75, 33);
            this.btnRefreshIB.TabIndex = 16;
            this.btnRefreshIB.Text = "LOAD";
            this.btnRefreshIB.UseVisualStyleBackColor = false;
            this.btnRefreshIB.Click += new System.EventHandler(this.btnRefreshIB_Click_1);
            // 
            // btnRefeshRB
            // 
            this.btnRefeshRB.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnRefeshRB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefeshRB.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefeshRB.Location = new System.Drawing.Point(1163, 8);
            this.btnRefeshRB.Name = "btnRefeshRB";
            this.btnRefeshRB.Size = new System.Drawing.Size(75, 33);
            this.btnRefeshRB.TabIndex = 17;
            this.btnRefeshRB.Text = "LOAD";
            this.btnRefeshRB.UseVisualStyleBackColor = false;
            this.btnRefeshRB.Click += new System.EventHandler(this.btnRefeshRB_Click);
            // 
            // BookDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(1247, 616);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dataGridViewReturned);
            this.Controls.Add(this.dataGridViewIssued);
            this.Name = "BookDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BookDetails";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReturned)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIssued)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label txtTitle;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridViewReturned;
        private System.Windows.Forms.DataGridView dataGridViewIssued;
        private System.Windows.Forms.Button btnRefreshIB;
        private System.Windows.Forms.Button btnRefeshRB;
    }
}