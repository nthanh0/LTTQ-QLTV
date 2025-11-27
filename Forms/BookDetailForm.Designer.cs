namespace LTTQ_QLTV.Forms
{
    partial class BookDetailForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblBookCodeLabel;
        private System.Windows.Forms.Label lblBookCode;
        private System.Windows.Forms.Label lblNameLabel;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCategoryLabel;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.Label lblPublisherLabel;
        private System.Windows.Forms.ComboBox cboPublisher;
        private System.Windows.Forms.Label lblYearLabel;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.Label lblPagesLabel;
        private System.Windows.Forms.TextBox txtPages;
        private System.Windows.Forms.Label lblCostLabel;
        private System.Windows.Forms.TextBox txtCost;
        private System.Windows.Forms.Label lblImageUrlLabel;
        private System.Windows.Forms.TextBox txtImageUrl;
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
            lblBookCodeLabel = new Label();
            lblBookCode = new Label();
            lblNameLabel = new Label();
            txtName = new TextBox();
            lblCategoryLabel = new Label();
            cboCategory = new ComboBox();
            lblPublisherLabel = new Label();
            cboPublisher = new ComboBox();
            lblYearLabel = new Label();
            txtYear = new TextBox();
            lblPagesLabel = new Label();
            txtPages = new TextBox();
            lblCostLabel = new Label();
            txtCost = new TextBox();
            lblImageUrlLabel = new Label();
            txtImageUrl = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblBookCodeLabel
            // 
            lblBookCodeLabel.AutoSize = true;
            lblBookCodeLabel.Location = new Point(20, 20);
            lblBookCodeLabel.Name = "lblBookCodeLabel";
            lblBookCodeLabel.Size = new Size(87, 15);
            lblBookCodeLabel.TabIndex = 0;
            lblBookCodeLabel.Text = "MÃ ĐẦU SÁCH:";
            // 
            // lblBookCode
            // 
            lblBookCode.AutoSize = true;
            lblBookCode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBookCode.Location = new Point(150, 19);
            lblBookCode.Name = "lblBookCode";
            lblBookCode.Size = new Size(72, 19);
            lblBookCode.TabIndex = 1;
            lblBookCode.Text = "(Tự động)";
            // 
            // lblNameLabel
            // 
            lblNameLabel.AutoSize = true;
            lblNameLabel.Location = new Point(20, 57);
            lblNameLabel.Name = "lblNameLabel";
            lblNameLabel.Size = new Size(68, 15);
            lblNameLabel.TabIndex = 2;
            lblNameLabel.Text = "Tên sách (*):";
            // 
            // txtName
            // 
            txtName.Location = new Point(150, 54);
            txtName.Name = "txtName";
            txtName.Size = new Size(500, 23);
            txtName.TabIndex = 0;
            // 
            // lblCategoryLabel
            // 
            lblCategoryLabel.AutoSize = true;
            lblCategoryLabel.Location = new Point(20, 97);
            lblCategoryLabel.Name = "lblCategoryLabel";
            lblCategoryLabel.Size = new Size(68, 15);
            lblCategoryLabel.TabIndex = 4;
            lblCategoryLabel.Text = "Thể loại (*):";
            // 
            // cboCategory
            // 
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(150, 94);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(200, 23);
            cboCategory.TabIndex = 1;
            // 
            // lblPublisherLabel
            // 
            lblPublisherLabel.AutoSize = true;
            lblPublisherLabel.Location = new Point(370, 97);
            lblPublisherLabel.Name = "lblPublisherLabel";
            lblPublisherLabel.Size = new Size(100, 15);
            lblPublisherLabel.TabIndex = 6;
            lblPublisherLabel.Text = "Nhà xuất bản (*):";
            // 
            // cboPublisher
            // 
            cboPublisher.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPublisher.FormattingEnabled = true;
            cboPublisher.Location = new Point(480, 94);
            cboPublisher.Name = "cboPublisher";
            cboPublisher.Size = new Size(170, 23);
            cboPublisher.TabIndex = 2;
            // 
            // lblYearLabel
            // 
            lblYearLabel.AutoSize = true;
            lblYearLabel.Location = new Point(20, 137);
            lblYearLabel.Name = "lblYearLabel";
            lblYearLabel.Size = new Size(89, 15);
            lblYearLabel.TabIndex = 8;
            lblYearLabel.Text = "Năm xuất bản:";
            // 
            // txtYear
            // 
            txtYear.Location = new Point(150, 134);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(100, 23);
            txtYear.TabIndex = 3;
            // 
            // lblPagesLabel
            // 
            lblPagesLabel.AutoSize = true;
            lblPagesLabel.Location = new Point(270, 137);
            lblPagesLabel.Name = "lblPagesLabel";
            lblPagesLabel.Size = new Size(54, 15);
            lblPagesLabel.TabIndex = 10;
            lblPagesLabel.Text = "Số trang:";
            // 
            // txtPages
            // 
            txtPages.Location = new Point(350, 134);
            txtPages.Name = "txtPages";
            txtPages.Size = new Size(100, 23);
            txtPages.TabIndex = 4;
            // 
            // lblCostLabel
            // 
            lblCostLabel.AutoSize = true;
            lblCostLabel.Location = new Point(470, 137);
            lblCostLabel.Name = "lblCostLabel";
            lblCostLabel.Size = new Size(28, 15);
            lblCostLabel.TabIndex = 12;
            lblCostLabel.Text = "Giá:";
            // 
            // txtCost
            // 
            txtCost.Location = new Point(510, 134);
            txtCost.Name = "txtCost";
            txtCost.Size = new Size(140, 23);
            txtCost.TabIndex = 5;
            // 
            // lblImageUrlLabel
            // 
            lblImageUrlLabel.AutoSize = true;
            lblImageUrlLabel.Location = new Point(20, 177);
            lblImageUrlLabel.Name = "lblImageUrlLabel";
            lblImageUrlLabel.Size = new Size(55, 15);
            lblImageUrlLabel.TabIndex = 14;
            lblImageUrlLabel.Text = "URL Ảnh:";
            // 
            // txtImageUrl
            // 
            txtImageUrl.Location = new Point(150, 174);
            txtImageUrl.Name = "txtImageUrl";
            txtImageUrl.Size = new Size(500, 23);
            txtImageUrl.TabIndex = 6;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(433, 220);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 35);
            btnSave.TabIndex = 7;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(550, 220);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 35);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // BookDetailForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 281);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtImageUrl);
            Controls.Add(lblImageUrlLabel);
            Controls.Add(txtCost);
            Controls.Add(lblCostLabel);
            Controls.Add(txtPages);
            Controls.Add(lblPagesLabel);
            Controls.Add(txtYear);
            Controls.Add(lblYearLabel);
            Controls.Add(cboPublisher);
            Controls.Add(lblPublisherLabel);
            Controls.Add(cboCategory);
            Controls.Add(lblCategoryLabel);
            Controls.Add(txtName);
            Controls.Add(lblNameLabel);
            Controls.Add(lblBookCode);
            Controls.Add(lblBookCodeLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BookDetailForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chi tiết đầu sách";
            Load += BookDetailForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
