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

        #region CUSTOM VARIABLE
        string tourGuideId;
        string icNumber;
        string firstName;
        string lastName;
        string phoneNumber;
        string gender;
        string birthDate;
        #endregion

        #region VALID INPUT
        private bool validInput()
        {
            lastName = txtLastName.Text;
            firstName = txtFirstName.Text;
            icNumber = txtICNumber.Text;
            tourGuideId = txtTourGuideId.Text;
            phoneNumber = txtPhoneNumber.Text;
            gender = cbGender.Text;
            birthDate = dtpBirthday.Text;

            if (String.IsNullOrEmpty(lastName) || String.IsNullOrEmpty(firstName) || String.IsNullOrEmpty(icNumber) || String.IsNullOrEmpty(tourGuideId)
                || String.IsNullOrEmpty(phoneNumber) || String.IsNullOrEmpty(gender) || String.IsNullOrEmpty(birthDate))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return false;
            }
            else if (!InputChecker.isPhoneNumber(phoneNumber))
            {
                MessageBox.Show("Số điện thoại không hợp lệ");
                txtPhoneNumber.Focus();
                return false;
            }
            else if (!InputChecker.isICNumber(icNumber))
            {
                MessageBox.Show("CMND không hợp lệ");
                txtICNumber.Focus();
                return false;
            }

            return true;
        }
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

            if(bdsTourGuide.Current != null)
            {
                TourGuide tg = bdsTourGuide.Current as TourGuide;
                bdsTourGuideWithGIT.DataSource = tourGuideWithGITServices.getByTourGuideId(tg.Id);
            }
        }

        private void dtgTourGuide_CurrentCellChanged(object sender, EventArgs e)
        {
            TourGuide tourGuide = bdsTourGuide.Current as TourGuide;
            if(tourGuide != null)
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        //private bool checkTextBoxForTourGuide()
        //{
        //    if (String.IsNullOrEmpty(txtFirstName.Text))
        //    {
        //        MessageBox.Show("Vui lòng nhập họ");
        //        return false;
        //    }
        //    else if (String.IsNullOrEmpty(txtICNumber.Text))
        //    {
        //        MessageBox.Show("Vui lòng nhập chứng minh nhân dân");
        //        return false;

        //    }
        //    else if (String.IsNullOrEmpty(txtLastName.Text))
        //    {
        //        MessageBox.Show("Vui lòng nhập tên");
        //        return false;

        //    }
        //    else if (String.IsNullOrEmpty(cbGender.Text))
        //    {
        //        MessageBox.Show("Vui lòng nhập giới tính");
        //        return false;
        //    }
        //    else if (String.IsNullOrEmpty(dtpBirthday.Text))
        //    {
        //        MessageBox.Show("Vui lòng chọn ngày sinh");
        //        return false;
        //    }
        //    return true;

        //}

        //public static string RemoveVietnameseTone(string text)
        //{
        //    string result = text.ToLower();
        //    result = Regex.Replace(result, "à|á|ạ|ả|ã|â|ầ|ấ|ậ|ẩ|ẫ|ă|ằ|ắ|ặ|ẳ|ẵ|/g", "a");
        //    result = Regex.Replace(result, "è|é|ẹ|ẻ|ẽ|ê|ề|ế|ệ|ể|ễ|/g", "e");
        //    result = Regex.Replace(result, "ì|í|ị|ỉ|ĩ|/g", "i");
        //    result = Regex.Replace(result, "ò|ó|ọ|ỏ|õ|ô|ồ|ố|ộ|ổ|ỗ|ơ|ờ|ớ|ợ|ở|ỡ|/g", "o");
        //    result = Regex.Replace(result, "ù|ú|ụ|ủ|ũ|ư|ừ|ứ|ự|ử|ữ|/g", "u");
        //    result = Regex.Replace(result, "ỳ|ý|ỵ|ỷ|ỹ|/g", "y");
        //    result = Regex.Replace(result, "đ", "d");
        //    return result;
        //}

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if(validInput() && !isExistsICNumber(txtICNumber.Text))
            {
                TourGuide t = new TourGuide();
                string tourGuideId = "TG-" + RemoveVietNameseLetter.remove(txtFirstName.Text.ToLower().Replace(" ", "")) + RemoveVietNameseLetter.remove(txtLastName.Text.ToLower().Replace(" ", "")) + "-" + dtpBirthday.Text.Replace("-", "");
                t.TourGuideId = tourGuideId;
                t.FirstName = txtFirstName.Text;
                t.LastName = txtLastName.Text;
                t.PhoneNumber = txtPhoneNumber.Text;
                t.Gender = cbGender.Text;
                t.ICNumber = txtICNumber.Text;

                String bday = dtpBirthday.Text;
                t.Birthday =  DateTime.ParseExact(bday,"dd-MM-yyyy", null);

                tourGuideServices.Insert(t);

                MessageBox.Show("Thêm mới thành công");
                bdsTourGuide.DataSource = tourGuideServices.GetAll();

                dtgTourGuide.Refresh();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (validInput())
            {
                TourGuide tourGuide = bdsTourGuide.Current as TourGuide;

                if (!tourGuide.ICNumber.Equals(txtICNumber.Text))
                {
                    if (tourGuideServices.isICNumberExists(txtICNumber.Text))
                    {
                        MessageBox.Show("CMND đã tồn tại, vui lòng nhập lại");
                    }
                }
                else
                {
                    TourGuide t = tourGuideServices.GetById(tourGuide.Id);
                    t.TourGuideId = txtTourGuideId.Text;
                    t.FirstName = txtFirstName.Text;
                    t.LastName = txtLastName.Text;
                    t.PhoneNumber = txtPhoneNumber.Text;
                    t.Gender = cbGender.Text;
                    t.ICNumber = txtICNumber.Text;

                    String bday = dtpBirthday.Text;
                    t.Birthday = DateTime.ParseExact(bday, "dd-MM-yyyy", null);
                    string tourGuideId = "TG-" + RemoveVietNameseLetter.remove(txtFirstName.Text.ToLower().Replace(" ", "")) + RemoveVietNameseLetter.remove(txtLastName.Text.ToLower().Replace(" ", "")) + "-" + dtpBirthday.Text.Replace("-", "");
                    t.TourGuideId = tourGuideId;

                    tourGuideServices.Update(t);

                    MessageBox.Show("Sửa thành công");
                    bdsTourGuide.DataSource = tourGuideServices.GetAll();
                    dtgTourGuide.Refresh();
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

            txtFirstName.Focus();
        }
        
        private bool isExistGIT(int id)
        {
            foreach(TourGuideWithGIT t in bdsTourGuideWithGIT)
                if (t.GITId == id)
                    return true;
            return false;
        }

        private bool isExistsICNumber(String icNumber)
        {
            if (tourGuideServices.isICNumberExists(icNumber))
            {
                MessageBox.Show("CMND đã tồn tại, vui lòng nhập lại");
                return true;
            }
            return false;
                
        }

        private void addTGWithGITtoDTG()
        {
            List<GroupInclusiveTour> list = new List<GroupInclusiveTour>();
            foreach(DataGridViewRow r in dtgGroupInclusiveTour.SelectedRows)
            {
                GroupInclusiveTour g = new GroupInclusiveTour();
                g.Id = Int32.Parse(r.Cells[0].Value.ToString());
                list.Add(g);
            }

            foreach (GroupInclusiveTour g in list)
            {
                if(!isExistGIT(g.Id))
                {
                    TourGuideWithGIT t = new TourGuideWithGIT();
                    t.GITId = g.Id;

                    TourGuide tg = bdsTourGuide.Current as TourGuide;
                    t.TourGuideId = tg.Id;

                    t.Duty = lbDuty.SelectedItem.ToString();
                    bdsTourGuideWithGIT.Add(t);
                    dtgTourGuideWithGIT.Refresh();
                }
            }
        }

        private bool checkLbDuty()
        {
            if (lbDuty.SelectedItem != null)
                return true;
            MessageBox.Show("Vui lòng chọn nhiệm vụ");
            return false;
        }

        private void btnInsertTGWithGIT_Click(object sender, EventArgs e)
        {
            if (checkLbDuty())
                addTGWithGITtoDTG();
        }   

        private void btnDeleteTGWithGIT_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow r in dtgTourGuideWithGIT.SelectedRows)
                dtgTourGuideWithGIT.Rows.Remove(r);
        }

        private void btnSaveTGWithGIT_Click(object sender, EventArgs e)
        {
            TourGuide tg = bdsTourGuide.Current as TourGuide;
            List<TourGuideWithGITModel> old = tourGuideWithGITServices.getByTourGuideId(tg.Id);
            foreach(TourGuideWithGITModel t in old)
            {
                tourGuideWithGITServices.Delete(t);
            }
            if(dtgGroupInclusiveTour.Rows != null)
            {
                foreach (DataGridViewRow r in dtgTourGuideWithGIT.Rows)
                {
                    TourGuideWithGIT t = new TourGuideWithGIT();
                    t.GITId = Int32.Parse( r.Cells[3].Value.ToString());
                    t.Duty = r.Cells[4].Value.ToString();

                    t.TourGuideId = Int32.Parse(r.Cells[2].Value.ToString());

                    tourGuideWithGITServices.Insert(t);
                }
                MessageBox.Show("Lưu thành công");
            }
        }

        private void txtSearch_OnValueChanged(object sender, EventArgs e)
        {
            bdsTourGuide.DataSource = tourGuideServices.search(txtSearch.Text);
        }

        private void txtSearchGIT_OnValueChanged(object sender, EventArgs e)
        {
            bdsGroupInclusiveTour.DataSource = groupInclusiveTourServices.SearchByName(txtSearchGIT.Text);
        }

        private void txtSearchTourGuideWithGIT_OnValueChanged(object sender, EventArgs e)
        {

        }
    }
}