namespace LTTQ_QLTV.Forms
{
    partial class ReaderPickerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        
        private DataGridView dgvReaders;
        private TextBox txtQuickFilter;
        private Button btnSelect;
        private Button btnCancel;
        private TableLayoutPanel root;
        private FlowLayoutPanel pnlSearch;
        private Label lblFilter;
        private FlowLayoutPanel pnlActions;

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
            this.root = new TableLayoutPanel();
            this.pnlSearch = new FlowLayoutPanel();
            this.lblFilter = new Label();
            this.txtQuickFilter = new TextBox();
            this.dgvReaders = new DataGridView();
            this.pnlActions = new FlowLayoutPanel();
            this.btnSelect = new Button();
            this.btnCancel = new Button();
            
            this.root.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.pnlActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReaders)).BeginInit();
            this.SuspendLayout();
            
            // root
            this.root.ColumnCount = 1;
            this.root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.root.Controls.Add(this.pnlSearch, 0, 0);
            this.root.Controls.Add(this.dgvReaders, 0, 1);
            this.root.Controls.Add(this.pnlActions, 0, 2);
            this.root.Dock = DockStyle.Fill;
            this.root.Location = new Point(0, 0);
            this.root.Name = "root";
            this.root.Padding = new Padding(10);
            this.root.RowCount = 3;
            this.root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.root.Size = new Size(800, 500);
            this.root.TabIndex = 0;
            
            // pnlSearch
            this.pnlSearch.AutoSize = true;
            this.pnlSearch.Controls.Add(this.lblFilter);
            this.pnlSearch.Controls.Add(this.txtQuickFilter);
            this.pnlSearch.Dock = DockStyle.Fill;
            this.pnlSearch.FlowDirection = FlowDirection.LeftToRight;
            this.pnlSearch.Location = new Point(13, 13);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new Size(774, 29);
            this.pnlSearch.TabIndex = 0;
            
            // lblFilter
            this.lblFilter.AutoSize = true;
            this.lblFilter.Location = new Point(0, 6);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Padding = new Padding(0, 6, 6, 0);
            this.lblFilter.Size = new Size(70, 21);
            this.lblFilter.TabIndex = 0;
            this.lblFilter.Text = "Lọc nhanh:";
            
            // txtQuickFilter
            this.txtQuickFilter.Location = new Point(76, 3);
            this.txtQuickFilter.Name = "txtQuickFilter";
            this.txtQuickFilter.PlaceholderText = "Nhập mã hoặc tên...";
            this.txtQuickFilter.Size = new Size(300, 23);
            this.txtQuickFilter.TabIndex = 1;
            this.txtQuickFilter.TextChanged += new EventHandler(this.txtQuickFilter_TextChanged);
            
            // dgvReaders
            this.dgvReaders.AllowUserToAddRows = false;
            this.dgvReaders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReaders.Dock = DockStyle.Fill;
            this.dgvReaders.Location = new Point(13, 48);
            this.dgvReaders.MultiSelect = false;
            this.dgvReaders.Name = "dgvReaders";
            this.dgvReaders.ReadOnly = true;
            this.dgvReaders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvReaders.Size = new Size(774, 395);
            this.dgvReaders.TabIndex = 1;
            this.dgvReaders.DoubleClick += new EventHandler(this.dgvReaders_DoubleClick);
            this.dgvReaders.KeyDown += new KeyEventHandler(this.dgvReaders_KeyDown);
            
            // pnlActions
            this.pnlActions.AutoSize = true;
            this.pnlActions.Controls.Add(this.btnSelect);
            this.pnlActions.Controls.Add(this.btnCancel);
            this.pnlActions.Dock = DockStyle.Fill;
            this.pnlActions.FlowDirection = FlowDirection.RightToLeft;
            this.pnlActions.Location = new Point(13, 449);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Padding = new Padding(0, 10, 0, 0);
            this.pnlActions.Size = new Size(774, 38);
            this.pnlActions.TabIndex = 2;
            
            // btnSelect
            this.btnSelect.BackColor = Color.FromArgb(46, 204, 113);
            this.btnSelect.FlatStyle = FlatStyle.Flat;
            this.btnSelect.ForeColor = Color.White;
            this.btnSelect.Location = new Point(664, 13);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new Size(100, 36);
            this.btnSelect.TabIndex = 0;
            this.btnSelect.Text = "Chọn";
            this.btnSelect.UseVisualStyleBackColor = false;
            this.btnSelect.Click += new EventHandler(this.btnSelect_Click);
            
            // btnCancel
            this.btnCancel.Location = new Point(558, 13);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(100, 36);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
            
            // ReaderPickerForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 500);
            this.Controls.Add(this.root);
            this.Name = "ReaderPickerForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Chọn độc giả";
            
            this.root.ResumeLayout(false);
            this.root.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReaders)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
        
        private void txtQuickFilter_TextChanged(object? sender, EventArgs e)
        {
            ApplyFilter(txtQuickFilter.Text);
        }
        
        private void dgvReaders_DoubleClick(object? sender, EventArgs e)
        {
            SelectCurrent();
        }
        
        private void dgvReaders_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                SelectCurrent();
            }
        }
        
        private void btnSelect_Click(object? sender, EventArgs e)
        {
            SelectCurrent();
        }
        
        private void btnCancel_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
