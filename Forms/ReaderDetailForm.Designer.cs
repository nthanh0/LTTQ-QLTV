namespace LTTQ_QLTV.Forms
{
    partial class ReaderDetailForm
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
            txtFullName = new TextBox();
            txtNationalId = new TextBox();
            txtEmail = new TextBox();
            txtTelephone = new TextBox();
            txtAddress = new TextBox();
            dtpDateOfBirth = new DateTimePicker();
            cboGender = new ComboBox();
            cboReaderType = new ComboBox();
            cboDepartment = new ComboBox();
            chkIsActive = new CheckBox();
            btnSave = new Button();
            btnCancel = new Button();
            lblReaderCode = new Label();
            lblTitle = new Label();
            lblFullName = new Label();
            lblGender = new Label();
            lblDOB = new Label();
            lblNationalId = new Label();
            lblReaderType = new Label();
            lblDepartment = new Label();
            lblEmail = new Label();
            lblTelephone = new Label();
            lblAddress = new Label();
            SuspendLayout();
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(150, 57);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(300, 23);
            txtFullName.TabIndex = 0;
            // 
            // txtNationalId
            // 
            txtNationalId.Location = new Point(150, 177);
            txtNationalId.Name = "txtNationalId";
            txtNationalId.Size = new Size(200, 23);
            txtNationalId.TabIndex = 4;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(150, 297);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(300, 23);
            txtEmail.TabIndex = 7;
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(150, 337);
            txtTelephone.Name = "txtTelephone";
            txtTelephone.Size = new Size(200, 23);
            txtTelephone.TabIndex = 8;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(150, 377);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(400, 60);
            txtAddress.TabIndex = 9;
            // 
            // dtpDateOfBirth
            // 
            dtpDateOfBirth.Format = DateTimePickerFormat.Short;
            dtpDateOfBirth.Location = new Point(150, 137);
            dtpDateOfBirth.Name = "dtpDateOfBirth";
            dtpDateOfBirth.Size = new Size(200, 23);
            dtpDateOfBirth.TabIndex = 3;
            // 
            // cboGender
            // 
            cboGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGender.FormattingEnabled = true;
            cboGender.Items.AddRange(new object[] { "Nam", "Nữ" });
            cboGender.Location = new Point(150, 97);
            cboGender.Name = "cboGender";
            cboGender.Size = new Size(150, 23);
            cboGender.TabIndex = 1;
            // 
            // cboReaderType
            // 
            cboReaderType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReaderType.FormattingEnabled = true;
            cboReaderType.Location = new Point(150, 217);
            cboReaderType.Name = "cboReaderType";
            cboReaderType.Size = new Size(200, 23);
            cboReaderType.TabIndex = 5;
            // 
            // cboDepartment
            // 
            cboDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDepartment.FormattingEnabled = true;
            cboDepartment.Location = new Point(150, 257);
            cboDepartment.Name = "cboDepartment";
            cboDepartment.Size = new Size(300, 23);
            cboDepartment.TabIndex = 6;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Location = new Point(150, 450);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(83, 19);
            chkIsActive.TabIndex = 10;
            chkIsActive.Text = "Hoạt động";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(333, 490);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 35);
            btnSave.TabIndex = 11;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(450, 490);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 35);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblReaderCode
            // 
            lblReaderCode.AutoSize = true;
            lblReaderCode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblReaderCode.Location = new Point(150, 20);
            lblReaderCode.Name = "lblReaderCode";
            lblReaderCode.Size = new Size(40, 19);
            lblReaderCode.TabIndex = 13;
            lblReaderCode.Text = "(Mã)";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(79, 15);
            lblTitle.TabIndex = 14;
            lblTitle.Text = "MÃ ĐỘC GIẢ:";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(20, 60);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(62, 15);
            lblFullName.TabIndex = 15;
            lblFullName.Text = "Họ tên (*):";
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point(20, 100);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(55, 15);
            lblGender.TabIndex = 16;
            lblGender.Text = "Giới tính:";
            // 
            // lblDOB
            // 
            lblDOB.AutoSize = true;
            lblDOB.Location = new Point(20, 140);
            lblDOB.Name = "lblDOB";
            lblDOB.Size = new Size(63, 15);
            lblDOB.TabIndex = 17;
            lblDOB.Text = "Ngày sinh:";
            // 
            // lblNationalId
            // 
            lblNationalId.AutoSize = true;
            lblNationalId.Location = new Point(20, 180);
            lblNationalId.Name = "lblNationalId";
            lblNationalId.Size = new Size(83, 15);
            lblNationalId.TabIndex = 18;
            lblNationalId.Text = "CMND/CCCD:";
            // 
            // lblReaderType
            // 
            lblReaderType.AutoSize = true;
            lblReaderType.Location = new Point(20, 220);
            lblReaderType.Name = "lblReaderType";
            lblReaderType.Size = new Size(90, 15);
            lblReaderType.TabIndex = 19;
            lblReaderType.Text = "Loại độc giả (*):";
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Location = new Point(20, 260);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(77, 15);
            lblDepartment.TabIndex = 20;
            lblDepartment.Text = "Khoa/Phòng:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(20, 300);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(39, 15);
            lblEmail.TabIndex = 21;
            lblEmail.Text = "Email:";
            // 
            // lblTelephone
            // 
            lblTelephone.AutoSize = true;
            lblTelephone.Location = new Point(20, 340);
            lblTelephone.Name = "lblTelephone";
            lblTelephone.Size = new Size(64, 15);
            lblTelephone.TabIndex = 22;
            lblTelephone.Text = "Điện thoại:";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(20, 380);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(46, 15);
            lblAddress.TabIndex = 23;
            lblAddress.Text = "Địa chỉ:";
            // 
            // ReaderDetailForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 561);
            Controls.Add(lblAddress);
            Controls.Add(lblTelephone);
            Controls.Add(lblEmail);
            Controls.Add(lblDepartment);
            Controls.Add(lblReaderType);
            Controls.Add(lblNationalId);
            Controls.Add(lblDOB);
            Controls.Add(lblGender);
            Controls.Add(lblFullName);
            Controls.Add(lblTitle);
            Controls.Add(lblReaderCode);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(chkIsActive);
            Controls.Add(cboDepartment);
            Controls.Add(cboReaderType);
            Controls.Add(cboGender);
            Controls.Add(dtpDateOfBirth);
            Controls.Add(txtAddress);
            Controls.Add(txtTelephone);
            Controls.Add(txtEmail);
            Controls.Add(txtNationalId);
            Controls.Add(txtFullName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ReaderDetailForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chi tiết độc giả";
            Load += ReaderDetailForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFullName;
        private TextBox txtNationalId;
        private TextBox txtEmail;
        private TextBox txtTelephone;
        private TextBox txtAddress;
        private DateTimePicker dtpDateOfBirth;
        private ComboBox cboGender;
        private ComboBox cboReaderType;
        private ComboBox cboDepartment;
        private CheckBox chkIsActive;
        private Button btnSave;
        private Button btnCancel;
        private Label lblReaderCode;
        private Label lblTitle;
        private Label lblFullName;
        private Label lblGender;
        private Label lblDOB;
        private Label lblNationalId;
        private Label lblReaderType;
        private Label lblDepartment;
        private Label lblEmail;
        private Label lblTelephone;
        private Label lblAddress;
    }
}
