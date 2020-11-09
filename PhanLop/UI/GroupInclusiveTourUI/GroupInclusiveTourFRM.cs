using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhanLop.UI.GroupInclusiveTourUI
{
    public partial class GroupInclusiveTourFRM : Form
    {
        
        public GroupInclusiveTourFRM()
        {
            InitializeComponent();
        }

        private void GroupInclusiveTourFRM_Load(object sender, EventArgs e)
        {
            btnGITList_Click(sender, e);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btnGITList_Click(object sender, EventArgs e)
        {
            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(new GITUC());
        }

        private void btnGITTypeList_Click(object sender, EventArgs e)
        {
            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(new GITTypeUC());
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}