using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LTTQ_QLTV.Models;

namespace LTTQ_QLTV.Forms
{
    public partial class ReaderPickerForm : Form
    {
        private BindingSource bindingSource = new BindingSource();
        private List<Reader> originalReaders;

        public Reader? SelectedReader { get; private set; }

        public ReaderPickerForm(List<Reader> readers)
        {
            originalReaders = readers;
            InitializeComponent();
            LoadData(readers);
        }

        private void LoadData(List<Reader> readers)
        {
            bindingSource.DataSource = readers;
            dgvReaders.DataSource = bindingSource;
            // Wait for columns to be generated before configuring
            dgvReaders.DataBindingComplete += (s, e) => ConfigureGridColumns();
        }

        private void ConfigureGridColumns()
        {
            // Check if columns exist before trying to configure them
            if (dgvReaders.Columns.Count == 0) return;
            
            try
            {
                if (dgvReaders.Columns["ReaderId"] != null) dgvReaders.Columns["ReaderId"].Visible = false;
                if (dgvReaders.Columns["ReaderTypeId"] != null) dgvReaders.Columns["ReaderTypeId"].Visible = false;
                if (dgvReaders.Columns["DepartmentId"] != null) dgvReaders.Columns["DepartmentId"].Visible = false;
                if (dgvReaders.Columns["Gender"] != null) dgvReaders.Columns["Gender"].Visible = false;
                if (dgvReaders.Columns["DateOfBirth"] != null) dgvReaders.Columns["DateOfBirth"].Visible = false;
                if (dgvReaders.Columns["Telephone"] != null) dgvReaders.Columns["Telephone"].Visible = false;
                if (dgvReaders.Columns["Address"] != null) dgvReaders.Columns["Address"].Visible = false;
                if (dgvReaders.Columns["IsActive"] != null) dgvReaders.Columns["IsActive"].Visible = false;
                
                if (dgvReaders.Columns["ReaderCode"] != null)
                {
                    dgvReaders.Columns["ReaderCode"].HeaderText = "Mã độc giả";
                    dgvReaders.Columns["ReaderCode"].Width = 120;
                }
                if (dgvReaders.Columns["FullName"] != null)
                {
                    dgvReaders.Columns["FullName"].HeaderText = "Họ tên";
                    dgvReaders.Columns["FullName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                if (dgvReaders.Columns["GenderDisplay"] != null)
                {
                    dgvReaders.Columns["GenderDisplay"].HeaderText = "Giới tính";
                    dgvReaders.Columns["GenderDisplay"].Width = 80;
                }
                if (dgvReaders.Columns["NationalId"] != null)
                {
                    dgvReaders.Columns["NationalId"].HeaderText = "CCCD";
                    dgvReaders.Columns["NationalId"].Width = 120;
                }
                if (dgvReaders.Columns["ReaderTypeName"] != null)
                {
                    dgvReaders.Columns["ReaderTypeName"].HeaderText = "Loại";
                    dgvReaders.Columns["ReaderTypeName"].Width = 130;
                }
                if (dgvReaders.Columns["DepartmentName"] != null)
                {
                    dgvReaders.Columns["DepartmentName"].HeaderText = "Khoa/Phòng";
                    dgvReaders.Columns["DepartmentName"].Width = 160;
                }
                if (dgvReaders.Columns["Email"] != null)
                {
                    dgvReaders.Columns["Email"].HeaderText = "Email";
                    dgvReaders.Columns["Email"].Width = 180;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error configuring columns: {ex.Message}");
            }
        }

        private void ApplyFilter(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                bindingSource.DataSource = originalReaders;
                return;
            }

            text = text.Trim().ToLowerInvariant();
            var filtered = originalReaders.Where(r =>
                (r.ReaderCode ?? string.Empty).ToLowerInvariant().Contains(text) ||
                (r.FullName ?? string.Empty).ToLowerInvariant().Contains(text) ||
                (r.NationalId ?? string.Empty).ToLowerInvariant().Contains(text) ||
                (r.Email ?? string.Empty).ToLowerInvariant().Contains(text)).ToList();
            bindingSource.DataSource = filtered;
        }

        private void SelectCurrent()
        {
            if (dgvReaders.CurrentRow == null)
                return;

            if (dgvReaders.CurrentRow.DataBoundItem is Reader reader)
            {
                SelectedReader = reader;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
