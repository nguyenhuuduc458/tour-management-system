using Bunifu.Framework.UI;
using BUS.Services;
using DTO;
using DTO.Models;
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

namespace PhanLop.UI.TourGuideUI
{
    public partial class TourGuideFRM : Form
    {
        private TourGuideServices tourGuideServices= TourGuideServices.getInstance();
        private TourGuideWithGITServices tourGuideWithGITServices = TourGuideWithGITServices.getInstance();
        private GroupInclusiveTourServices groupInclusiveTourServices = GroupInclusiveTourServices.getInstance();

        #region CUSTOM VARIABLES
        private string tourGuideId;
        private string icNumber;
        private string firstName;
        private string lastName;
        private string phoneNumber;
        private string gender;
        private DateTime birthDay;
        #endregion

        public TourGuideFRM()
        {
            InitializeComponent();
        }

        private void TourGuideFRM_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private void loadData()
        {
            bdsGroupInclusiveTour.DataSource = groupInclusiveTourServices.getModel();
            bdsTourGuide.DataSource = tourGuideServices.GetAll();

            if (bdsTourGuide.Current != null)
            {
                TourGuide tg = bdsTourGuide.Current as TourGuide;
                bdsTourGuideWithGIT.DataSource = tourGuideWithGITServices.getByTourGuideId(tg.Id);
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

        #region TOUR GUIDE
        private void dtgTourGuide_CurrentCellChanged(object sender, EventArgs e)
        {
            TourGuide tourGuide = bdsTourGuide.Current as TourGuide;
            if (tourGuide != null)
            {
                txtTourGuideId.Text = tourGuide.TourGuideId;
                txtFirstName.Text = tourGuide.FirstName;
                txtICNumber.Text = tourGuide.ICNumber;
                txtLastName.Text = tourGuide.LastName;
                txtPhoneNumber.Text = tourGuide.PhoneNumber;
                cbGender.Text = tourGuide.Gender;
                dtpBirthday.Text = tourGuide.Birthday.ToString();

                bdsTourGuideWithGIT.DataSource = tourGuideWithGITServices.getByTourGuideId(tourGuide.Id);
                dtgTourGuideWithGIT.Refresh();
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (validInput())
            {
                TourGuide t = new TourGuide();

                t.TourGuideId = generateTourGuideId(firstName, 
                                                    lastName, 
                                                    icNumber, 
                                                    birthDay);
                // map to tour guide
                t.FirstName = txtFirstName.Text;
                t.LastName = txtLastName.Text;
                t.PhoneNumber = txtPhoneNumber.Text;
                t.Gender = cbGender.Text;
                t.ICNumber = txtICNumber.Text;
                t.Birthday = dtpBirthday.Value.Date;

                if (tourGuideServices.isICNumberExist(txtICNumber.Text))
                {
                    MessageBox.Show("Số chứng minh nhân dân đã tồn tại.");
                    txtICNumber.Focus();
                    return;
                }

                tourGuideServices.Insert(t);

                // reset
                bdsTourGuide.DataSource = tourGuideServices.GetAll();
                dtgTourGuide.Refresh();

                // set datagridview to select the last row
                int totalRows = dtgTourGuide.RowCount;
                int lastIndex = totalRows - 1;

                if (totalRows > 0 && lastIndex > 0)
                {
                    dtgTourGuide.ClearSelection();
                    dtgTourGuide.Rows[lastIndex].Selected = true;
                }

                MessageBox.Show("Thêm mới thành công!");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            TourGuide tourGuide = bdsTourGuide.Current as TourGuide;

            // get data from form
            tourGuideId = txtTourGuideId.Text;
            icNumber = txtICNumber.Text;
            firstName = txtFirstName.Text;
            lastName = txtLastName.Text;
            gender = cbGender.SelectedItem.ToString();
            birthDay = dtpBirthday.Value.Date;
            phoneNumber = txtPhoneNumber.Text;

            if (validInput())
            {
                if (tourGuide.TourGuideId.Equals(tourGuideId))
                {
                    // map to tour guide
                    tourGuide.FirstName = firstName;
                    tourGuide.LastName = lastName;
                    tourGuide.Gender = gender;
                    tourGuide.Birthday = birthDay;
                    tourGuide.PhoneNumber = phoneNumber;

                    // identity card number is different from the old one
                    if (!tourGuide.ICNumber.Equals(icNumber))
                    {
                        // check the new one is existed
                        if (tourGuideServices.isICNumberExist(icNumber))
                        {
                            MessageBox.Show("Số chứng minh nhân dân đã tồn tại.");
                            txtICNumber.Focus();
                            return;
                        }
                    }

                    // get the new one
                    tourGuide.ICNumber = tourGuide.ICNumber;

                    // regenerate the customer id
                    tourGuide.TourGuideId = generateTourGuideId(firstName,
                                                                lastName,
                                                                icNumber,
                                                                birthDay);

                    // update
                    tourGuideServices.Update(tourGuide);

                    // reset
                    bdsTourGuide.DataSource = tourGuideServices.GetAll();
                    dtgTourGuide.Refresh();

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
            txtTourGuideId.Text = "";
            txtFirstName.Text = "";
            txtICNumber.Text = "";
            txtLastName.Text = "";
            txtPhoneNumber.Text = "";
            cbGender.Text = "";
            dtpBirthday.Text = "";
        }

        private void cbShow_SelectedIndexChanged(object sender, EventArgs e)
        {
            bdsTourGuide.Filter.Take(Int32.Parse(cbShow.Text));
        }
        private void addTGWithGITtoDTG()
        {
            List<GroupInclusiveTour> list = new List<GroupInclusiveTour>();
            foreach (DataGridViewRow r in dtgGroupInclusiveTour.SelectedRows)
            {
                GroupInclusiveTour g = new GroupInclusiveTour();
                g.Id = Int32.Parse(r.Cells[0].Value.ToString());
                g.GITName = r.Cells[3].Value.ToString();
                list.Add(g);
            }

            foreach (GroupInclusiveTour g in list)
            {
                if (!isExistGIT(g.Id))
                {
                    TourGuide t = bdsTourGuide.Current as TourGuide;

                    int flag = tourGuideWithGITServices.checkValidateForTourGuideWithGIT(t.Id, g.Id);

                    if (flag != g.Id)
                    {
                        GroupInclusiveTour tmp = groupInclusiveTourServices.GetById(g.Id);
                        GroupInclusiveTour old = groupInclusiveTourServices.GetById(flag);
                        MessageBox.Show("Nhân viên " + txtFirstName.Text + " " + txtLastName.Text + " đã có nhiệm vụ trong đoàn " + tmp.GITName
                                        + " trong thời gian " + tmp.StartDate + "-" + tmp.EndDate + " nên không thể nhận phụ trách đoàn " +
                                        old.GITName + " do có thời gian trùng (" + old.StartDate + "-" + old.EndDate + ")");
                    }
                    else
                    {
                        //TourGuideWithGITModel t = new TourGuideWithGITModel();
                        //t.GITId = g.Id;
                        //t.GITName = g.GITName;
                        //t.TourGuideId = tg.Id;
                        //t.Duty = lbDuty.SelectedItem.ToString();

                        TourGuideWithGIT entity = new TourGuideWithGIT();
                        entity.GITId = g.Id;
                        entity.TourGuideId = t.Id;
                        entity.Duty = lbDuty.SelectedItem.ToString();

                        tourGuideWithGITServices.Insert(entity);
                        bdsTourGuideWithGIT.DataSource = tourGuideWithGITServices.getByTourGuideId(entity.TourGuideId);
                        dtgTourGuideWithGIT.Refresh();
                        MessageBox.Show("Thêm thành công");
                    }
                }
                else
                {
                    GroupInclusiveTour temp = bdsGroupInclusiveTour.Current as GroupInclusiveTour;
                    MessageBox.Show("Không thành công. Nhân viên đã có nhiệm vụ trong đoàn " + temp.GITName);
                }
            }
        }

        #endregion 


        #region TOUR GUIDE WITH GIT

        private void btnInsertTGWithGIT_Click(object sender, EventArgs e)
        {

            if (checkLbDuty())
                addTGWithGITtoDTG();
        }   

        private void btnDeleteTGWithGIT_Click(object sender, EventArgs e)
        {
            //foreach (DataGridViewRow r in dtgTourGuideWithGIT.SelectedRows)
            //    dtgTourGuideWithGIT.Rows.Remove(r);
            TourGuideWithGITModel model = bdsTourGuideWithGIT.Current as TourGuideWithGITModel;
            TourGuideWithGIT entity = new TourGuideWithGIT();

            entity.Duty = model.Duty;
            entity.Id = model.Id;
            entity.TourGuideId = model.TourGuideId;
            entity.GITId = model.GITId;
            tourGuideWithGITServices.Delete(entity);
            MessageBox.Show("Xóa thành công");
            dtgTourGuideWithGIT.DataSource = tourGuideWithGITServices.getByTourGuideId(entity.TourGuideId);
            dtgTourGuideWithGIT.Refresh();

        }

        private void btnSaveTGWithGIT_Click(object sender, EventArgs e)
        {
            //TourGuide tg = bdsTourGuide.Current as TourGuide;

            //List<TourGuideWithGITModel> old = tourGuideWithGITServices.getByTourGuideId(tg.Id);

            //foreach (TourGuideWithGITModel t in old)
            //{
            //    TourGuideWithGIT entity = new TourGuideWithGIT();
            //    entity.Id = t.Id;
            //    tourGuideWithGITServices.Delete(entity);
            //}

            //if (dtgTourGuideWithGIT.Rows != null)
            //{
            //    foreach (DataGridViewRow r in dtgTourGuideWithGIT.Rows)
            //    {
            //        TourGuideWithGIT t = new TourGuideWithGIT();

            //        t.GITId = Int32.Parse( r.Cells[3].Value.ToString());
            //        t.Duty = r.Cells[4].Value.ToString();
            //        t.TourGuideId = Int32.Parse(r.Cells[2].Value.ToString());

            //        tourGuideWithGITServices.Insert(t);
            //    }
            //    MessageBox.Show("Lưu thành công!");
            //}
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            bdsTourGuide.DataSource = tourGuideServices.search(txtSearch.Text);
        }

        private void txtSearchGIT_TextChanged(object sender, EventArgs e)
        {
            bdsGroupInclusiveTour.DataSource = groupInclusiveTourServices.SearchByName(txtSearchGIT.Text);
        }

        List<TourGuideWithGITModel> list = new List<TourGuideWithGITModel>();
        private void txtSearchTourGuideWithGIT_TextChanged(object sender, EventArgs e)
        {
            if(list.Count() == 0 )
            list = (List<TourGuideWithGITModel>)bdsTourGuideWithGIT.DataSource;

            bdsTourGuideWithGIT.DataSource = list.Where(x => x.Duty.ToUpper().Contains(txtSearchTourGuideWithGIT.Text.ToUpper()) ||
                                                        x.GITName.ToUpper().Contains(txtSearchTourGuideWithGIT.Text.ToUpper()) ).ToList();
            dtgTourGuideWithGIT.Refresh();
        }
        #endregion

        #region OTHER FUNCTIONS

        private bool validInput()
        {
            lastName = txtLastName.Text;
            firstName = txtFirstName.Text;
            icNumber = txtICNumber.Text;
            phoneNumber = txtPhoneNumber.Text;
            gender = cbGender.Text;
            birthDay = dtpBirthday.Value;

            if (String.IsNullOrEmpty(lastName) || String.IsNullOrEmpty(firstName)
                || String.IsNullOrEmpty(icNumber) || String.IsNullOrEmpty(phoneNumber) 
                || String.IsNullOrEmpty(gender))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return false;
            }
            else if (!InputChecker.isWord(firstName))
            {
                MessageBox.Show("Họ không hợp lệ.");
                txtFirstName.Focus();
                return false;
            }
            else if (!InputChecker.isWord(lastName))
            {
                MessageBox.Show("Tên không hợp lệ.");
                txtLastName.Focus();
                return false;
            }
            else if (!InputChecker.isPhoneNumber(phoneNumber))
            {
                MessageBox.Show("Số điện thoại không hợp lệ.");
                txtPhoneNumber.Focus();
                return false;
            }
            else if (!InputChecker.isICNumber(icNumber))
            {
                MessageBox.Show("Số chứng minh nhân dân phải 9 hoặc 12 số.");
                txtICNumber.Focus();
                return false;
            }

            return true;
        }

        private bool checkLbDuty()
        {
            if (lbDuty.SelectedItem != null)
                return true;
            else
            {
                MessageBox.Show("Vui lòng chọn nhiệm vụ.");
                return false;
            }
        }

        private string generateTourGuideId(string firstName, string lastName, string icNumber, DateTime birthDay)
        {
            string result;

            birthDay = dtpBirthday.Value;

            // to lower and remove spaces
            firstName = firstName.Trim().ToLower().Replace(" ", "");
            lastName = lastName.Trim().ToLower().Replace(" ", "");

            // remove vietnamese letter(s) in these strings
            firstName = RemoveVietNameseLetter.remove(firstName);
            lastName = RemoveVietNameseLetter.remove(lastName);

            result = firstName.ToUpper() + "-" +
                     lastName.ToUpper() + "-" +
                     birthDay.Day.ToString("D2") +"/" +
                     birthDay.Month.ToString("D2") + "/" +
                     birthDay.Year.ToString("D2") + "-" +
                     icNumber.ToUpper();

            return result;
        }

        private bool isExistGIT(int id)
        {
            TourGuide tg = bdsTourGuide.Current as TourGuide;
            foreach (TourGuideWithGIT t in tourGuideWithGITServices.getByTourGuideId(tg.Id))
                if (t.GITId == id)
                    return true;
            return false;
        }

        #endregion

    }
}