namespace Activity5Reports
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbTransactionType;
        private System.Windows.Forms.Button btnLoadData;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.DataGridView dataGridViewRecords;
        private System.Windows.Forms.Label lblPreparedBy;
        private System.Windows.Forms.TextBox txtPreparedBy;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            cmbTransactionType = new ComboBox();
            btnLoadData = new Button();
            btnExportExcel = new Button();
            dataGridViewRecords = new DataGridView();
            lblPreparedBy = new Label();
            txtPreparedBy = new TextBox();
            lblStatus = new Label();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRecords).BeginInit();
            SuspendLayout();
            // 
            // cmbTransactionType
            // 
            cmbTransactionType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTransactionType.FormattingEnabled = true;
            cmbTransactionType.Location = new Point(24, 86);
            cmbTransactionType.Name = "cmbTransactionType";
            cmbTransactionType.Size = new Size(235, 28);
            cmbTransactionType.TabIndex = 0;
            // 
            // btnLoadData
            // 
            btnLoadData.Location = new Point(274, 85);
            btnLoadData.Name = "btnLoadData";
            btnLoadData.Size = new Size(130, 30);
            btnLoadData.TabIndex = 1;
            btnLoadData.Text = "Load Records";
            btnLoadData.UseVisualStyleBackColor = true;
            btnLoadData.Click += btnLoadData_Click;
            // 
            // btnExportExcel
            // 
            btnExportExcel.Location = new Point(420, 85);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(168, 30);
            btnExportExcel.TabIndex = 2;
            btnExportExcel.Text = "Export to Excel";
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // dataGridViewRecords
            // 
            dataGridViewRecords.AllowUserToAddRows = false;
            dataGridViewRecords.AllowUserToDeleteRows = false;
            dataGridViewRecords.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRecords.Location = new Point(24, 175);
            dataGridViewRecords.MultiSelect = false;
            dataGridViewRecords.Name = "dataGridViewRecords";
            dataGridViewRecords.ReadOnly = true;
            dataGridViewRecords.RowHeadersVisible = false;
            dataGridViewRecords.RowHeadersWidth = 51;
            dataGridViewRecords.Size = new Size(934, 390);
            dataGridViewRecords.TabIndex = 3;
            // 
            // lblPreparedBy
            // 
            lblPreparedBy.AutoSize = true;
            lblPreparedBy.Location = new Point(24, 124);
            lblPreparedBy.Name = "lblPreparedBy";
            lblPreparedBy.Size = new Size(92, 20);
            lblPreparedBy.TabIndex = 4;
            lblPreparedBy.Text = "Prepared by:";
            // 
            // txtPreparedBy
            // 
            txtPreparedBy.Location = new Point(124, 121);
            txtPreparedBy.Name = "txtPreparedBy";
            txtPreparedBy.Size = new Size(258, 27);
            txtPreparedBy.TabIndex = 5;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(24, 579);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(105, 20);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Ready to load.";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(24, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(282, 37);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "GamerCreds Reports";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 620);
            Controls.Add(lblTitle);
            Controls.Add(lblStatus);
            Controls.Add(txtPreparedBy);
            Controls.Add(lblPreparedBy);
            Controls.Add(dataGridViewRecords);
            Controls.Add(btnExportExcel);
            Controls.Add(btnLoadData);
            Controls.Add(cmbTransactionType);
            MinimumSize = new Size(1000, 660);
            Name = "Form1";
            Text = "Activity 5 Report Generator";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewRecords).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
