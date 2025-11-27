namespace LTTQ_QLTV.Forms
{
    partial class BookCopyDetailForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblCopyIdLabel;
        private System.Windows.Forms.Label lblCopyId;
        private System.Windows.Forms.Label lblBarcodeLabel;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Label lblTitleLabel;
        private System.Windows.Forms.ComboBox cboTitle;
        private System.Windows.Forms.Label lblStatusLabel;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblConditionLabel;
        private System.Windows.Forms.ComboBox cboCondition;
        private System.Windows.Forms.Label lblPositionLabel;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.Label lblAcquiredLabel;
        private System.Windows.Forms.DateTimePicker dtpAcquired;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblCopyIdLabel = new Label();
            lblCopyId = new Label();
            lblBarcodeLabel = new Label();
            txtBarcode = new TextBox();
            lblTitleLabel = new Label();
            cboTitle = new ComboBox();
            lblStatusLabel = new Label();
            cboStatus = new ComboBox();
            lblConditionLabel = new Label();
            cboCondition = new ComboBox();
            lblPositionLabel = new Label();
            txtPosition = new TextBox();
            lblAcquiredLabel = new Label();
            dtpAcquired = new DateTimePicker();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblCopyIdLabel
            // 
            lblCopyIdLabel.AutoSize = true;
            lblCopyIdLabel.Location = new Point(20, 20);
            lblCopyIdLabel.Name = "lblCopyIdLabel";
            lblCopyIdLabel.Size = new Size(82, 15);
            lblCopyIdLabel.TabIndex = 0;
            lblCopyIdLabel.Text = "ID BẢN SAO:";
            // 
            // lblCopyId
            // 
            lblCopyId.AutoSize = true;
            lblCopyId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCopyId.Location = new Point(150, 19);
            lblCopyId.Name = "lblCopyId";
            lblCopyId.Size = new Size(43, 19);
            lblCopyId.TabIndex = 1;
            lblCopyId.Text = "(Mới)";
            // 
            // lblBarcodeLabel
            // 
            lblBarcodeLabel.AutoSize = true;
            lblBarcodeLabel.Location = new Point(20, 57);
            lblBarcodeLabel.Name = "lblBarcodeLabel";
            lblBarcodeLabel.Size = new Size(73, 15);
            lblBarcodeLabel.TabIndex = 2;
            lblBarcodeLabel.Text = "Mã vạch (*):";
            // 
            // txtBarcode
            // 
            txtBarcode.Location = new Point(150, 54);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(500, 23);
            txtBarcode.TabIndex = 0;
            // 
            // lblTitleLabel
            // 
            lblTitleLabel.AutoSize = true;
            lblTitleLabel.Location = new Point(20, 97);
            lblTitleLabel.Name = "lblTitleLabel";
            lblTitleLabel.Size = new Size(75, 15);
            lblTitleLabel.TabIndex = 4;
            lblTitleLabel.Text = "Đầu sách (*):";
            // 
            // cboTitle
            // 
            cboTitle.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTitle.FormattingEnabled = true;
            cboTitle.Location = new Point(150, 94);
            cboTitle.Name = "cboTitle";
            cboTitle.Size = new Size(500, 23);
            cboTitle.TabIndex = 1;
            // 
            // lblStatusLabel
            // 
            lblStatusLabel.AutoSize = true;
            lblStatusLabel.Location = new Point(20, 137);
            lblStatusLabel.Name = "lblStatusLabel";
            lblStatusLabel.Size = new Size(79, 15);
            lblStatusLabel.TabIndex = 6;
            lblStatusLabel.Text = "Trạng thái (*):";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(150, 134);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(200, 23);
            cboStatus.TabIndex = 2;
            // 
            // lblConditionLabel
            // 
            lblConditionLabel.AutoSize = true;
            lblConditionLabel.Location = new Point(370, 137);
            lblConditionLabel.Name = "lblConditionLabel";
            lblConditionLabel.Size = new Size(83, 15);
            lblConditionLabel.TabIndex = 8;
            lblConditionLabel.Text = "Tình trạng (*):";
            // 
            // cboCondition
            // 
            cboCondition.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCondition.FormattingEnabled = true;
            cboCondition.Location = new Point(460, 134);
            cboCondition.Name = "cboCondition";
            cboCondition.Size = new Size(190, 23);
            cboCondition.TabIndex = 3;
            // 
            // lblPositionLabel
            // 
            lblPositionLabel.AutoSize = true;
            lblPositionLabel.Location = new Point(20, 177);
            lblPositionLabel.Name = "lblPositionLabel";
            lblPositionLabel.Size = new Size(48, 15);
            lblPositionLabel.TabIndex = 10;
            lblPositionLabel.Text = "Vị trí kệ:";
            // 
            // txtPosition
            // 
            txtPosition.Location = new Point(150, 174);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new Size(200, 23);
            txtPosition.TabIndex = 4;
            // 
            // lblAcquiredLabel
            // 
            lblAcquiredLabel.AutoSize = true;
            lblAcquiredLabel.Location = new Point(370, 177);
            lblAcquiredLabel.Name = "lblAcquiredLabel";
            lblAcquiredLabel.Size = new Size(73, 15);
            lblAcquiredLabel.TabIndex = 12;
            lblAcquiredLabel.Text = "Ngày nhập:";
            // 
            // dtpAcquired
            // 
            dtpAcquired.Format = DateTimePickerFormat.Short;
            dtpAcquired.Location = new Point(460, 174);
            dtpAcquired.Name = "dtpAcquired";
            dtpAcquired.Size = new Size(190, 23);
            dtpAcquired.TabIndex = 5;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(433, 220);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 35);
            btnSave.TabIndex = 6;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(550, 220);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 35);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // BookCopyDetailForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 281);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(dtpAcquired);
            Controls.Add(lblAcquiredLabel);
            Controls.Add(txtPosition);
            Controls.Add(lblPositionLabel);
            Controls.Add(cboCondition);
            Controls.Add(lblConditionLabel);
            Controls.Add(cboStatus);
            Controls.Add(lblStatusLabel);
            Controls.Add(cboTitle);
            Controls.Add(lblTitleLabel);
            Controls.Add(txtBarcode);
            Controls.Add(lblBarcodeLabel);
            Controls.Add(lblCopyId);
            Controls.Add(lblCopyIdLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BookCopyDetailForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chi tiết bản sao sách";
            Load += BookCopyDetailForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
