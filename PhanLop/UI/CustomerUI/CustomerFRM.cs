using Bunifu.Framework.UI;
using BUS.Services;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhanLop.UI.CustomerUI
{
    public partial class CustomerFRM : Form
    {
        CustomerServices customerServices = CustomerServices.getInstance();
        public CustomerFRM()
        {
            InitializeComponent();
        }

        private void CustomerFRM_Load(object sender, EventArgs e)
        {
            bdsCustomer.DataSource = customerServices.GetAll();
        }

        private void dtgCustomer_CurrentCellChanged(object sender, EventArgs e)
        {
            Customer customer = bdsCustomer.Current as Customer;
            txtCustomerId.Text = customer.CustomerId;
            txtFirstName.Text = customer.FirstName;
            txtLastName.Text = customer.LastName;
            txtICNumber.Text = customer.ICNumber;
            txtPhoneNumber.Text = customer.PhoneNumber;
            cbGender.SelectedItem = customer.Gender;
            dtpBirthday.Value = customer.Birthday;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (customerServices.isCustomerIdExist(txtCustomerId.Text))
            {
                MessageBox.Show("Mã khách đã tồn tại.");
            }
            else
            {
                Customer customer = new Customer();
                customer.CustomerId = txtCustomerId.Text;
                customer.Birthday = dtpBirthday.Value;
                customer.FirstName = txtFirstName.Text;
                customer.LastName = txtLastName.Text;
                customer.Gender = cbGender.SelectedItem.ToString();
                customer.PhoneNumber = txtPhoneNumber.Text;
                customer.ICNumber = txtICNumber.Text;
                customerServices.Insert(customer);
                bdsCustomer.DataSource = customerServices.GetAll();
                MessageBox.Show("Thêm khách du lịch thành công.");
            }    
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //Check ICNumber is exist in database
            if (customerServices.isCustomerIdExist(txtCustomerId.Text))
            {
                Customer customer = bdsCustomer.Current as Customer;
                if (customer.CustomerId.Equals(txtCustomerId.Text))
                {
                    //customer.CustomerId = txtCustomerId.Text;
                    customer.Birthday = dtpBirthday.Value;
                    customer.FirstName = txtFirstName.Text;
                    customer.LastName = txtLastName.Text;
                    customer.Gender = cbGender.SelectedItem.ToString();
                    customer.PhoneNumber = txtPhoneNumber.Text;
                    customer.ICNumber = txtICNumber.Text;
                    customerServices.Update(customer);
                    MessageBox.Show("Sửa thông tin khách du lịch thành công.");
                    dtgCustomer.Refresh();
                }
                else
                {
                    MessageBox.Show("Sai mã khách du lịch so với hàng được chọn.");
                }
            }
            else
            {
                MessageBox.Show("Mã khách du lịch không tồn tại.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCustomerId.Text = "";
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtICNumber.Text = "";
            txtPhoneNumber.Text = "";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Customer customer = bdsCustomer.Current as Customer;
            DialogResult dialogResult = MessageBox.Show("Bạn có thật sự muốn xóa khách du lịch này?", "Xóa", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                customerServices.Delete(customer);
                bdsCustomer.DataSource = customerServices.GetAll();
                MessageBox.Show("Xóa khách du lịch thành công.");
            }
        }
    }
}