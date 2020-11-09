using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using BUS.Services;
using DTO.Models;
using System.Text.RegularExpressions;
using System.Globalization;
using Utils;

namespace PhanLop.UI.GroupInclusiveTourUI
{
    public partial class GITTypeUC : UserControl
    {
        // services
        private GITTypeServices gitTypeServices = GITTypeServices.getInstance();

        #region CUSTOM VARIABLES
        private string gitTypeId;
        private string gitTypeName;
        #endregion

        public GITTypeUC()
        {
            InitializeComponent();
        }

        public void loadData()
        {
            bdsGITType.DataSource = gitTypeServices.GetAll();
        }

        private void TourTypeUC_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private void dtgGITType_CurrentCellChanged(object sender, EventArgs e)
        {
            GITType gitType = bdsGITType.Current as GITType;
            if (gitType != null)
            {
                txtGITTypeId.Text = gitType.GITTypeId;
                txtGITTypeName.Text = gitType.GITTypeName;
            }
        }

        private void btnInsertGITType_Click(object sender, EventArgs e)
        {
            if (validateInput())
            {
                GITType gitType = new GITType();
                gitType.GITTypeId = txtGITTypeId.Text;
                gitType.GITTypeName = txtGITTypeName.Text;

                gitTypeServices.Insert(gitType);

                // reset
                bdsGITType.DataSource = gitTypeServices.GetAll();
                dtgGITType.Refresh();

                // set the datagridview to select the last row
                int totalRows = dtgGITType.RowCount;
                int lastIndex = totalRows - 1;

                if (totalRows > 0 && lastIndex > 0)
                {
                    dtgGITType.ClearSelection();
                    dtgGITType.Rows[lastIndex].Selected = true;
                }

                MessageBox.Show("Thêm thành công!");
            }
        }

        private void btnUpdateGITType_Click(object sender, EventArgs e)
        {
            if (validateInput())
            {
                GITType gitType = bdsGITType.Current as GITType;
                gitType.GITTypeId = txtGITTypeId.Text;
                gitType.GITTypeName = txtGITTypeName.Text;

                gitTypeServices.Update(gitType);

                // reset
                bdsGITType.DataSource = gitTypeServices.GetAll();
                dtgGITType.Refresh();

                MessageBox.Show("Sửa thành công!");
            }
        }

        private void btnClearGITType_Click(object sender, EventArgs e)
        {
            txtGITTypeId.Text = "";
            txtGITTypeName.Text = "";
            txtGITTypeId.Focus();
        }

        private void txtSearchGITType_TextChanged(object sender, EventArgs e)
        {
            bdsGITType.DataSource = gitTypeServices.searchName(txtSearchGITType.Text);
            dtgGITType.Refresh();
        }

        private void cbGITTypeShow_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbGITTypeShow.SelectedIndex.ToString() != null)
            {
                int index = cbGITTypeShow.SelectedIndex;
                int rows = Int32.Parse(cbGITTypeShow.Items[index].ToString());

                bdsGITType.DataSource = gitTypeServices.GetAll().Take(rows);
                dtgGITType.DataSource = bdsGITType;
            }
        }

        private bool validateInput()
        {
            gitTypeId = txtGITTypeId.Text;
            gitTypeName = txtGITTypeName.Text;

            if (String.IsNullOrEmpty(gitTypeId) || String.IsNullOrEmpty(gitTypeName))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return false;
            }
            else if (!InputChecker.isWord(gitTypeName))
            {
                MessageBox.Show("Tên kiểu đoàn không hợp lệ.");
                txtGITTypeId.Focus();
                return false;
            }

            return true;
        }
    }
}
