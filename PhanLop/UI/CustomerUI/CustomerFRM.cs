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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Utils;

namespace PhanLop.UI.CustomerUI
{
    public partial class CustomerFRM : Form
    {
        private CustomerServices customerServices = CustomerServices.getInstance();

        #region CUSTOM VARIABLES
        private string customerId;
        private string customerICNumber;
        private string customerFirstName;
        private string customerLastName;
        private string customerGender;
        private string customerPhoneNumber;
        private DateTime customerBirthday;
        #endregion

        public CustomerFRM()
        {
            InitializeComponent();
        }

        private void CustomerFRM_Load(object sender, EventArgs e)
        {
            bdsCustomer.DataSource = customerServices.GetAll();
            cbGender.SelectedIndex = 0;
        }

        private void dtgCustomer_CurrentCellChanged(object sender, EventArgs e)
        {
            Customer customer = bdsCustomer.Current as Customer;

            if (customer != null)
            {
                txtCustomerId.Text = customer.CustomerId;
                txtFirstName.Text = customer.FirstName;
                txtLastName.Text = customer.LastName;
                txtICNumber.Text = customer.ICNumber;
                txtPhoneNumber.Text = customer.PhoneNumber;
                cbGender.SelectedItem = customer.Gender;
                dtpBirthday.Value = customer.Birthday;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (validateInputForCustmer())
            {
                Customer customer = new Customer();

                customer.CustomerId = generateCustomerID(customerFirstName, 
                                                         customerLastName, 
                                                         customerICNumber,
                                                         customerBirthday);

                // get data from form
                customer.Birthday = dtpBirthday.Value;
                customer.FirstName = txtFirstName.Text;
                customer.LastName = txtLastName.Text;
                customer.Gender = cbGender.SelectedItem.ToString();
                customer.PhoneNumber = txtPhoneNumber.Text;
                customer.ICNumber = txtICNumber.Text;

                // check if ICNumber is existed before inserting
                if (customerServices.isICNumberExist(customerICNumber))
                {
                    MessageBox.Show("Số chứng minh nhân dân đã tồn tại.");
                    txtICNumber.Focus();
                    return;
                }

                customerServices.Insert(customer);

                // reset
                bdsCustomer.DataSource = customerServices.GetAll();
                dtgCustomer.Refresh();

                // set the datagridview to select the last row
                int totalRows = dtgCustomer.RowCount;
                int lastIndex = totalRows - 1;

                if (totalRows > 0 && lastIndex > 0)
                {
                    dtgCustomer.ClearSelection();
                    dtgCustomer.Rows[lastIndex].Selected = true;
                }

                MessageBox.Show("Thêm khách du lịch thành công!");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Customer customer = bdsCustomer.Current as Customer;

            // get data from form
            customerId = txtCustomerId.Text;
            customerICNumber = txtICNumber.Text;
            customerFirstName = txtFirstName.Text;
            customerLastName = txtLastName.Text;
            customerGender = cbGender.SelectedItem.ToString();
            customerBirthday = dtpBirthday.Value;
            customerPhoneNumber = txtPhoneNumber.Text;

            if (validateInputForCustmer())
            {
                if (customer.CustomerId.Equals(customerId))
                {
                    // map to customer
                    customer.FirstName = customerFirstName;
                    customer.LastName = customerLastName;
                    customer.Gender = customerGender;
                    customer.Birthday = customerBirthday;
                    customer.PhoneNumber = customerPhoneNumber;
                    
                    // identity card number is different from the old one
                    if (!customer.ICNumber.Equals(customerICNumber))
                    {
                        // check the new one is existed
                        if (customerServices.isICNumberExist(customerICNumber))
                        {
                            MessageBox.Show("Số chứng minh nhân dân đã tồn tại.");
                            txtICNumber.Focus();
                            return;
                        }
                    }

                    // get the new one
                    customer.ICNumber = customerICNumber;

                    // regenerate the customer id
                    customer.CustomerId = generateCustomerID(customerFirstName, 
                                                             customerLastName, 
                                                             customerICNumber, 
                                                             customerBirthday);

                    // update
                    customerServices.Update(customer);

                    // reset
                    bdsCustomer.DataSource = customerServices.GetAll();
                    dtgCustomer.Refresh();

                    MessageBox.Show("Sửa thông tin khách hàng thành công!");
                }
                else
                {
                    MessageBox.Show("Sai mã khách du lịch so với khách hàng được chọn");
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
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

        private void txtSearchCustomer_TextChanged(object sender, EventArgs e)
        {
            if (txtSearchCustomer.Text == "")
                bdsCustomer.DataSource = customerServices.GetAll();
            else
            {
                bdsCustomer.DataSource = customerServices.searchByName(txtSearchCustomer.Text);
            }
        }

        #region OTHER FUNCTIONS
        private bool validateInputForCustmer()
        {
            customerICNumber = txtICNumber.Text;
            customerFirstName = txtFirstName.Text;
            customerLastName = txtLastName.Text;
            customerPhoneNumber = txtPhoneNumber.Text;

            if (String.IsNullOrEmpty(customerFirstName) || String.IsNullOrEmpty(customerLastName)
                || String.IsNullOrEmpty(customerPhoneNumber) || String.IsNullOrEmpty(customerICNumber))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return false;
            }
            else if (!InputChecker.isICNumber(customerICNumber))
            {
                MessageBox.Show("Số chứng minh nhân dân phải từ 9 hoặc 12 số.");
                txtICNumber.Focus();
                return false;
            }
            else if (!InputChecker.isWord(customerFirstName))
            {
                MessageBox.Show("Họ không hợp lệ.");
                txtFirstName.Focus();
                return false;
            }
            else if (!InputChecker.isWord(customerLastName))
            {
                MessageBox.Show("Tên không hợp lệ.");
                txtLastName.Focus();
                return false;
            }
            else if (!InputChecker.isPhoneNumber(customerPhoneNumber))
            {
                MessageBox.Show("Số điện thoại không hợp lệ.");
                txtPhoneNumber.Focus();
                return false;
            }

            return true;
        }

        public string generateCustomerID(string customerFirstname, string customerLastName, string customerICNumber, DateTime customerBirthday)
        {
            string result;

            customerBirthday = dtpBirthday.Value;

            // to lower and remove spaces
            customerFirstName = customerFirstName.Trim().ToLower().Replace(" ", "");
            customerLastName = customerLastName.Trim().ToLower().Replace(" ", "");

            // remove vietnamese letter(s) in these strings
            customerFirstName = RemoveVietNameseLetter.remove(customerFirstName);
            customerLastName = RemoveVietNameseLetter.remove(customerLastName);

            result = customerFirstName.ToUpper() + "-" +
                     customerLastName.ToUpper() + "-" +
                     customerBirthday.Day.ToString("D2") + "/" +
                     customerBirthday.Month.ToString("D2") + "/" +
                     customerBirthday.Year.ToString("D2") + "-" +
                     customerICNumber.ToUpper();

            return result;
        }
        #endregion

    }
}