namespace PhanLop.UI.StatisticUI
{
    partial class TourStatisticUC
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TourStatisticUC));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTourStatistic = new System.Windows.Forms.Label();
            this.dtgTour = new System.Windows.Forms.DataGridView();
            this.tourIdStringDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tourNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tourIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.numberGITOfTourDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.numberCustomerOfTourDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.revenueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bdsTour = new System.Windows.Forms.BindingSource(this.components);
            this.searchTourPanel = new System.Windows.Forms.Panel();
            this.txtSearchTour = new System.Windows.Forms.TextBox();
            this.lblSearchTour = new System.Windows.Forms.Label();
            this.dtgTGWithGIT = new System.Windows.Forms.DataGridView();
            this.bdsGITOfTour = new System.Windows.Forms.BindingSource(this.components);
            this.searchGITOfTourPanel = new System.Windows.Forms.Panel();
            this.txtSearchGITOfTour = new System.Windows.Forms.TextBox();
            this.lblSearchGITOfTourDetail = new System.Windows.Forms.Label();
            this.lblGITOfTour = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFrom = new System.Windows.Forms.Label();
            this.btnStatistic = new Bunifu.Framework.UI.BunifuThinButton2();
            this.gITNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GITIdString = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.numberCustomerOfGitDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.revenueDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTour)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsTour)).BeginInit();
            this.searchTourPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTGWithGIT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsGITOfTour)).BeginInit();
            this.searchGITOfTourPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTourStatistic
            // 
            this.lblTourStatistic.AutoSize = true;
            this.lblTourStatistic.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTourStatistic.Location = new System.Drawing.Point(3, 14);
            this.lblTourStatistic.Name = "lblTourStatistic";
            this.lblTourStatistic.Size = new System.Drawing.Size(158, 13);
            this.lblTourStatistic.TabIndex = 22;
            this.lblTourStatistic.Text = "Bảng thống kê tour du lịch";
            this.lblTourStatistic.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtgTour
            // 
            this.dtgTour.AllowUserToAddRows = false;
            this.dtgTour.AllowUserToDeleteRows = false;
            this.dtgTour.AllowUserToResizeRows = false;
            this.dtgTour.AutoGenerateColumns = false;
            this.dtgTour.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgTour.BackgroundColor = System.Drawing.Color.White;
            this.dtgTour.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dtgTour.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.NullValue = null;
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgTour.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgTour.ColumnHeadersHeight = 35;
            this.dtgTour.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tourIdStringDataGridViewTextBoxColumn,
            this.tourNameDataGridViewTextBoxColumn,
            this.tourIdDataGridViewTextBoxColumn,
            this.numberGITOfTourDataGridViewTextBoxColumn,
            this.numberCustomerOfTourDataGridViewTextBoxColumn,
            this.revenueDataGridViewTextBoxColumn});
            this.dtgTour.DataSource = this.bdsTour;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.NullValue = null;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgTour.DefaultCellStyle = dataGridViewCellStyle3;
            this.dtgTour.EnableHeadersVisualStyles = false;
            this.dtgTour.Location = new System.Drawing.Point(6, 41);
            this.dtgTour.Name = "dtgTour";
            this.dtgTour.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgTour.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dtgTour.RowHeadersVisible = false;
            this.dtgTour.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dtgTour.RowTemplate.Height = 25;
            this.dtgTour.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgTour.Size = new System.Drawing.Size(668, 302);
            this.dtgTour.TabIndex = 24;
            this.dtgTour.CurrentCellChanged += new System.EventHandler(this.dtgTour_CurrentCellChanged);
            // 
            // tourIdStringDataGridViewTextBoxColumn
            // 
            this.tourIdStringDataGridViewTextBoxColumn.DataPropertyName = "TourIdString";
            this.tourIdStringDataGridViewTextBoxColumn.HeaderText = "Mã tour";
            this.tourIdStringDataGridViewTextBoxColumn.Name = "tourIdStringDataGridViewTextBoxColumn";
            this.tourIdStringDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tourNameDataGridViewTextBoxColumn
            // 
            this.tourNameDataGridViewTextBoxColumn.DataPropertyName = "TourName";
            this.tourNameDataGridViewTextBoxColumn.HeaderText = "Tên đoàn";
            this.tourNameDataGridViewTextBoxColumn.Name = "tourNameDataGridViewTextBoxColumn";
            this.tourNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tourIdDataGridViewTextBoxColumn
            // 
            this.tourIdDataGridViewTextBoxColumn.DataPropertyName = "TourId";
            this.tourIdDataGridViewTextBoxColumn.HeaderText = "TourId";
            this.tourIdDataGridViewTextBoxColumn.Name = "tourIdDataGridViewTextBoxColumn";
            this.tourIdDataGridViewTextBoxColumn.ReadOnly = true;
            this.tourIdDataGridViewTextBoxColumn.Visible = false;
            // 
            // numberGITOfTourDataGridViewTextBoxColumn
            // 
            this.numberGITOfTourDataGridViewTextBoxColumn.DataPropertyName = "NumberGITOfTour";
            this.numberGITOfTourDataGridViewTextBoxColumn.HeaderText = "Số lượng đoàn";
            this.numberGITOfTourDataGridViewTextBoxColumn.Name = "numberGITOfTourDataGridViewTextBoxColumn";
            this.numberGITOfTourDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // numberCustomerOfTourDataGridViewTextBoxColumn
            // 
            this.numberCustomerOfTourDataGridViewTextBoxColumn.DataPropertyName = "NumberCustomerOfTour";
            this.numberCustomerOfTourDataGridViewTextBoxColumn.HeaderText = "Số lượng khách";
            this.numberCustomerOfTourDataGridViewTextBoxColumn.Name = "numberCustomerOfTourDataGridViewTextBoxColumn";
            this.numberCustomerOfTourDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // revenueDataGridViewTextBoxColumn
            // 
            this.revenueDataGridViewTextBoxColumn.DataPropertyName = "Revenue";
            dataGridViewCellStyle2.Format = "N2";
            this.revenueDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle2;
            this.revenueDataGridViewTextBoxColumn.HeaderText = "Doanh thu (đ)";
            this.revenueDataGridViewTextBoxColumn.Name = "revenueDataGridViewTextBoxColumn";
            this.revenueDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // bdsTour
            // 
            this.bdsTour.DataSource = typeof(DTO.Models.Statistical.TourStatisticalModel);
            // 
            // searchTourPanel
            // 
            this.searchTourPanel.Controls.Add(this.txtSearchTour);
            this.searchTourPanel.Controls.Add(this.lblSearchTour);
            this.searchTourPanel.Location = new System.Drawing.Point(0, 349);
            this.searchTourPanel.Name = "searchTourPanel";
            this.searchTourPanel.Size = new System.Drawing.Size(232, 37);
            this.searchTourPanel.TabIndex = 23;
            // 
            // txtSearchTour
            // 
            this.txtSearchTour.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchTour.Location = new System.Drawing.Point(66, 4);
            this.txtSearchTour.Name = "txtSearchTour";
            this.txtSearchTour.Size = new System.Drawing.Size(163, 24);
            this.txtSearchTour.TabIndex = 22;
            this.txtSearchTour.TextChanged += new System.EventHandler(this.txtSearchTour_TextChanged);
            // 
            // lblSearchTour
            // 
            this.lblSearchTour.AutoSize = true;
            this.lblSearchTour.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchTour.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblSearchTour.ForeColor = System.Drawing.Color.Black;
            this.lblSearchTour.Location = new System.Drawing.Point(3, 11);
            this.lblSearchTour.Name = "lblSearchTour";
            this.lblSearchTour.Size = new System.Drawing.Size(57, 13);
            this.lblSearchTour.TabIndex = 20;
            this.lblSearchTour.Text = "Tìm kiếm";
            this.lblSearchTour.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtgTGWithGIT
            // 
            this.dtgTGWithGIT.AllowUserToAddRows = false;
            this.dtgTGWithGIT.AllowUserToDeleteRows = false;
            this.dtgTGWithGIT.AllowUserToResizeRows = false;
            this.dtgTGWithGIT.AutoGenerateColumns = false;
            this.dtgTGWithGIT.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgTGWithGIT.BackgroundColor = System.Drawing.Color.White;
            this.dtgTGWithGIT.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dtgTGWithGIT.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Format = "N2";
            dataGridViewCellStyle5.NullValue = null;
            dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgTGWithGIT.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dtgTGWithGIT.ColumnHeadersHeight = 35;
            this.dtgTGWithGIT.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.gITNameDataGridViewTextBoxColumn,
            this.GITIdString,
            this.numberCustomerOfGitDataGridViewTextBoxColumn,
            this.revenueDataGridViewTextBoxColumn1});
            this.dtgTGWithGIT.DataSource = this.bdsGITOfTour;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.NullValue = null;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgTGWithGIT.DefaultCellStyle = dataGridViewCellStyle7;
            this.dtgTGWithGIT.EnableHeadersVisualStyles = false;
            this.dtgTGWithGIT.Location = new System.Drawing.Point(6, 423);
            this.dtgTGWithGIT.Name = "dtgTGWithGIT";
            this.dtgTGWithGIT.ReadOnly = true;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgTGWithGIT.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dtgTGWithGIT.RowHeadersVisible = false;
            this.dtgTGWithGIT.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dtgTGWithGIT.RowTemplate.Height = 25;
            this.dtgTGWithGIT.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgTGWithGIT.Size = new System.Drawing.Size(668, 185);
            this.dtgTGWithGIT.TabIndex = 26;
            // 
            // bdsGITOfTour
            // 
            this.bdsGITOfTour.DataSource = typeof(DTO.Models.Statistical.GITOfTourModel);
            // 
            // searchGITOfTourPanel
            // 
            this.searchGITOfTourPanel.Controls.Add(this.txtSearchGITOfTour);
            this.searchGITOfTourPanel.Controls.Add(this.lblSearchGITOfTourDetail);
            this.searchGITOfTourPanel.Location = new System.Drawing.Point(0, 614);
            this.searchGITOfTourPanel.Name = "searchGITOfTourPanel";
            this.searchGITOfTourPanel.Size = new System.Drawing.Size(235, 40);
            this.searchGITOfTourPanel.TabIndex = 25;
            // 
            // txtSearchGITOfTour
            // 
            this.txtSearchGITOfTour.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchGITOfTour.Location = new System.Drawing.Point(66, 4);
            this.txtSearchGITOfTour.Name = "txtSearchGITOfTour";
            this.txtSearchGITOfTour.Size = new System.Drawing.Size(163, 24);
            this.txtSearchGITOfTour.TabIndex = 22;
            this.txtSearchGITOfTour.TextChanged += new System.EventHandler(this.txtSearchGITOfTour_TextChanged);
            // 
            // lblSearchGITOfTourDetail
            // 
            this.lblSearchGITOfTourDetail.AutoSize = true;
            this.lblSearchGITOfTourDetail.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchGITOfTourDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblSearchGITOfTourDetail.ForeColor = System.Drawing.Color.Black;
            this.lblSearchGITOfTourDetail.Location = new System.Drawing.Point(3, 11);
            this.lblSearchGITOfTourDetail.Name = "lblSearchGITOfTourDetail";
            this.lblSearchGITOfTourDetail.Size = new System.Drawing.Size(57, 13);
            this.lblSearchGITOfTourDetail.TabIndex = 20;
            this.lblSearchGITOfTourDetail.Text = "Tìm kiếm";
            this.lblSearchGITOfTourDetail.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGITOfTour
            // 
            this.lblGITOfTour.AutoSize = true;
            this.lblGITOfTour.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblGITOfTour.Location = new System.Drawing.Point(3, 398);
            this.lblGITOfTour.Name = "lblGITOfTour";
            this.lblGITOfTour.Size = new System.Drawing.Size(220, 13);
            this.lblGITOfTour.TabIndex = 27;
            this.lblGITOfTour.Text = "Bảng thống kê đoàn du lịch theo tour";
            this.lblGITOfTour.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtpTo
            // 
            this.dtpTo.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTo.CustomFormat = "dd-MM-yyyy";
            this.dtpTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(557, 5);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(117, 24);
            this.dtpTo.TabIndex = 30;
            this.dtpTo.Value = new System.DateTime(2020, 11, 15, 0, 0, 0, 0);
            this.dtpTo.ValueChanged += new System.EventHandler(this.dtpTo_ValueChanged);
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.BackColor = System.Drawing.Color.Transparent;
            this.lblTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTo.ForeColor = System.Drawing.Color.Black;
            this.lblTo.Location = new System.Drawing.Point(521, 12);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(30, 13);
            this.lblTo.TabIndex = 29;
            this.lblTo.Text = "Đến";
            this.lblTo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtpFrom
            // 
            this.dtpFrom.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFrom.CustomFormat = "dd-MM-yyyy";
            this.dtpFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(398, 5);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(117, 24);
            this.dtpFrom.TabIndex = 31;
            this.dtpFrom.Value = new System.DateTime(2020, 11, 15, 0, 0, 0, 0);
            this.dtpFrom.ValueChanged += new System.EventHandler(this.dtpFrom_ValueChanged);
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.BackColor = System.Drawing.Color.Transparent;
            this.lblFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblFrom.ForeColor = System.Drawing.Color.Black;
            this.lblFrom.Location = new System.Drawing.Point(368, 12);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(22, 13);
            this.lblFrom.TabIndex = 28;
            this.lblFrom.Text = "Từ";
            this.lblFrom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnStatistic
            // 
            this.btnStatistic.ActiveBorderThickness = 1;
            this.btnStatistic.ActiveCornerRadius = 5;
            this.btnStatistic.ActiveFillColor = System.Drawing.Color.White;
            this.btnStatistic.ActiveForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnStatistic.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnStatistic.BackColor = System.Drawing.SystemColors.Control;
            this.btnStatistic.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnStatistic.BackgroundImage")));
            this.btnStatistic.ButtonText = "Thống kê";
            this.btnStatistic.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStatistic.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStatistic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnStatistic.IdleBorderThickness = 1;
            this.btnStatistic.IdleCornerRadius = 5;
            this.btnStatistic.IdleFillColor = System.Drawing.Color.White;
            this.btnStatistic.IdleForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnStatistic.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnStatistic.Location = new System.Drawing.Point(274, 0);
            this.btnStatistic.Margin = new System.Windows.Forms.Padding(4);
            this.btnStatistic.Name = "btnStatistic";
            this.btnStatistic.Size = new System.Drawing.Size(87, 34);
            this.btnStatistic.TabIndex = 34;
            this.btnStatistic.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnStatistic.Click += new System.EventHandler(this.btnStatistic_Click);
            // 
            // gITNameDataGridViewTextBoxColumn
            // 
            this.gITNameDataGridViewTextBoxColumn.DataPropertyName = "GITName";
            this.gITNameDataGridViewTextBoxColumn.HeaderText = "Tên đoàn";
            this.gITNameDataGridViewTextBoxColumn.Name = "gITNameDataGridViewTextBoxColumn";
            this.gITNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // GITIdString
            // 
            this.GITIdString.DataPropertyName = "GITIdString";
            this.GITIdString.HeaderText = "Mã đoàn";
            this.GITIdString.Name = "GITIdString";
            this.GITIdString.ReadOnly = true;
            // 
            // numberCustomerOfGitDataGridViewTextBoxColumn
            // 
            this.numberCustomerOfGitDataGridViewTextBoxColumn.DataPropertyName = "NumberCustomerOfGit";
            this.numberCustomerOfGitDataGridViewTextBoxColumn.HeaderText = "Số lượng khách trong đoàn";
            this.numberCustomerOfGitDataGridViewTextBoxColumn.Name = "numberCustomerOfGitDataGridViewTextBoxColumn";
            this.numberCustomerOfGitDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // revenueDataGridViewTextBoxColumn1
            // 
            this.revenueDataGridViewTextBoxColumn1.DataPropertyName = "Revenue";
            dataGridViewCellStyle6.Format = "N2";
            this.revenueDataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle6;
            this.revenueDataGridViewTextBoxColumn1.HeaderText = "Doanh thu (đ)";
            this.revenueDataGridViewTextBoxColumn1.Name = "revenueDataGridViewTextBoxColumn1";
            this.revenueDataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // TourStatisticUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnStatistic);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.lblGITOfTour);
            this.Controls.Add(this.dtgTGWithGIT);
            this.Controls.Add(this.searchGITOfTourPanel);
            this.Controls.Add(this.dtgTour);
            this.Controls.Add(this.searchTourPanel);
            this.Controls.Add(this.lblTourStatistic);
            this.Name = "TourStatisticUC";
            this.Size = new System.Drawing.Size(680, 688);
            this.Load += new System.EventHandler(this.TourStatisticUC_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgTour)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsTour)).EndInit();
            this.searchTourPanel.ResumeLayout(false);
            this.searchTourPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTGWithGIT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsGITOfTour)).EndInit();
            this.searchGITOfTourPanel.ResumeLayout(false);
            this.searchGITOfTourPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTourStatistic;
        private System.Windows.Forms.DataGridView dtgTour;
        private System.Windows.Forms.Panel searchTourPanel;
        private System.Windows.Forms.TextBox txtSearchTour;
        private System.Windows.Forms.Label lblSearchTour;
        private System.Windows.Forms.DataGridView dtgTGWithGIT;
        private System.Windows.Forms.Panel searchGITOfTourPanel;
        private System.Windows.Forms.TextBox txtSearchGITOfTour;
        private System.Windows.Forms.Label lblSearchGITOfTourDetail;
        private System.Windows.Forms.Label lblGITOfTour;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblFrom;
        private Bunifu.Framework.UI.BunifuThinButton2 btnStatistic;
        private System.Windows.Forms.BindingSource bdsGITOfTour;
        private System.Windows.Forms.BindingSource bdsTour;
        private System.Windows.Forms.DataGridViewTextBoxColumn tourIdStringDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tourNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tourIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn numberGITOfTourDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn numberCustomerOfTourDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn revenueDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn gITNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn GITIdString;
        private System.Windows.Forms.DataGridViewTextBoxColumn numberCustomerOfGitDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn revenueDataGridViewTextBoxColumn1;
    }
}
