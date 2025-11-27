namespace LTTQ_QLTV.Forms
{
    partial class InventoryReportForm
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
            dgvInventory = new DataGridView();
            lblTitle = new Label();
            panelSummary = new Panel();
            btnClose = new Button();
            root = new TableLayoutPanel();
            panelButtons = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).BeginInit();
            root.SuspendLayout();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // dgvInventory
            // 
            dgvInventory.AllowUserToAddRows = false;
            dgvInventory.AllowUserToDeleteRows = false;
            dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventory.Dock = DockStyle.Fill;
            dgvInventory.Location = new Point(3, 133);
            dgvInventory.Name = "dgvInventory";
            dgvInventory.ReadOnly = true;
            dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventory.Size = new Size(1194, 551);
            dgvInventory.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(18, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(15);
            lblTitle.Size = new Size(377, 60);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "BÁO CÁO TÌNH TRẠNG KHO";
            // 
            // panelSummary
            // 
            panelSummary.BorderStyle = BorderStyle.FixedSingle;
            panelSummary.Dock = DockStyle.Fill;
            panelSummary.Location = new Point(3, 78);
            panelSummary.Name = "panelSummary";
            panelSummary.Padding = new Padding(10);
            panelSummary.Size = new Size(1194, 49);
            panelSummary.TabIndex = 2;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(1094, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 28);
            btnClose.TabIndex = 3;
            btnClose.Text = "Đóng";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // root
            // 
            root.ColumnCount = 1;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.Controls.Add(lblTitle, 0, 0);
            root.Controls.Add(panelSummary, 0, 1);
            root.Controls.Add(dgvInventory, 0, 2);
            root.Controls.Add(panelButtons, 0, 3);
            root.Dock = DockStyle.Fill;
            root.Location = new Point(0, 0);
            root.Name = "root";
            root.RowCount = 4;
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.Size = new Size(1200, 730);
            root.TabIndex = 4;
            // 
            // panelButtons
            // 
            panelButtons.AutoSize = true;
            panelButtons.Controls.Add(btnClose);
            panelButtons.Dock = DockStyle.Fill;
            panelButtons.FlowDirection = FlowDirection.RightToLeft;
            panelButtons.Location = new Point(3, 690);
            panelButtons.Name = "panelButtons";
            panelButtons.Padding = new Padding(10);
            panelButtons.Size = new Size(1194, 37);
            panelButtons.TabIndex = 5;
            // 
            // InventoryReportForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 730);
            Controls.Add(root);
            MinimumSize = new Size(900, 600);
            Name = "InventoryReportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Báo cáo Tình trạng Kho";
            Load += InventoryReportForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvInventory).EndInit();
            root.ResumeLayout(false);
            root.PerformLayout();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvInventory;
        private Label lblTitle;
        private Panel panelSummary;
        private Button btnClose;
        private TableLayoutPanel root;
        private FlowLayoutPanel panelButtons;
    }
}
