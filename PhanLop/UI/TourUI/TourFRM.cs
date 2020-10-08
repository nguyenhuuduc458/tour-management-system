using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhanLop.UI.TourUI
{
    public partial class TourFRM : Form
    {
        public TourFRM()
        {
            InitializeComponent();
        }

        private void btnTourList_Click(object sender, EventArgs e)
        {
            if (sender == btnTourList)
                btnTourList.Click += null;
            else
            {
                contentPanel.Controls.Clear();
                contentPanel.Controls.Add(new TourUC());
            }
        }

        private void TourFRM_Load(object sender, EventArgs e)
        {
            btnTourList_Click(sender, e);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }
    }
}