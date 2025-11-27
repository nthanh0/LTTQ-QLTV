namespace LTTQ_QLTV.Forms
{
    partial class AuthorDetailForm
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
            tableLayoutPanel1 = new TableLayoutPanel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblAuthorId = new Label();
            txtAuthorName = new TextBox();
            txtWebsite = new TextBox();
            txtNote = new TextBox();
            panel1 = new Panel();
            btnCancel = new Button();
            btnSave = new Button();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(label2, 0, 1);
            tableLayoutPanel1.Controls.Add(label3, 0, 2);
            tableLayoutPanel1.Controls.Add(label4, 0, 3);
            tableLayoutPanel1.Controls.Add(lblAuthorId, 1, 0);
            tableLayoutPanel1.Controls.Add(txtAuthorName, 1, 1);
            tableLayoutPanel1.Controls.Add(txtWebsite, 1, 2);
            tableLayoutPanel1.Controls.Add(txtNote, 1, 3);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(10, 10);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.Size = new Size(464, 140);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(144, 35);
            label1.TabIndex = 0;
            label1.Text = "ID:";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Location = new Point(3, 35);
            label2.Name = "label2";
            label2.Size = new Size(144, 35);
            label2.TabIndex = 1;
            label2.Text = "Tên tác giả: (*)";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Location = new Point(3, 70);
            label3.Name = "label3";
            label3.Size = new Size(144, 35);
            label3.TabIndex = 2;
            label3.Text = "Website:";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Location = new Point(3, 105);
            label4.Name = "label4";
            label4.Size = new Size(144, 35);
            label4.TabIndex = 3;
            label4.Text = "Ghi chú:";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAuthorId
            // 
            lblAuthorId.AutoSize = true;
            lblAuthorId.Dock = DockStyle.Fill;
            lblAuthorId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAuthorId.Location = new Point(153, 0);
            lblAuthorId.Name = "lblAuthorId";
            lblAuthorId.Size = new Size(308, 35);
            lblAuthorId.TabIndex = 4;
            lblAuthorId.Text = "(Tự động)";
            lblAuthorId.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtAuthorName
            // 
            txtAuthorName.Dock = DockStyle.Fill;
            txtAuthorName.Location = new Point(153, 38);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.Size = new Size(308, 23);
            txtAuthorName.TabIndex = 5;
            // 
            // txtWebsite
            // 
            txtWebsite.Dock = DockStyle.Fill;
            txtWebsite.Location = new Point(153, 73);
            txtWebsite.Name = "txtWebsite";
            txtWebsite.Size = new Size(308, 23);
            txtWebsite.TabIndex = 6;
            // 
            // txtNote
            // 
            txtNote.Dock = DockStyle.Fill;
            txtNote.Location = new Point(153, 108);
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(308, 23);
            txtNote.TabIndex = 7;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnCancel);
            panel1.Controls.Add(btnSave);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(10, 150);
            panel1.Name = "panel1";
            panel1.Size = new Size(464, 50);
            panel1.TabIndex = 1;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.Location = new Point(358, 10);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 30);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.Location = new Point(252, 10);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 30);
            btnSave.TabIndex = 0;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // AuthorDetailForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 210);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AuthorDetailForm";
            Padding = new Padding(10);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chi tiết tác giả";
            Load += AuthorDetailForm_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblAuthorId;
        private TextBox txtAuthorName;
        private TextBox txtWebsite;
        private TextBox txtNote;
        private Panel panel1;
        private Button btnCancel;
        private Button btnSave;
    }
}
