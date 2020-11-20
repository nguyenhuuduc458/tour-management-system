namespace PhanLop.UI.StatisticUI
{
    partial class TourGuideStatisticUC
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TourGuideStatisticUC));
            this.lblTourGuideStatistic = new System.Windows.Forms.Label();
            this.dtgTourGuide = new System.Windows.Forms.DataGridView();
            this.bdsTourGuide = new System.Windows.Forms.BindingSource(this.components);
            this.searchTourGuidePanel = new System.Windows.Forms.Panel();
            this.txtSearchTourGuide = new System.Windows.Forms.TextBox();
            this.lblSearchTourGuide = new System.Windows.Forms.Label();
            this.dtgTGWithGIT = new System.Windows.Forms.DataGridView();
            this.bdsTourGuideDetail = new System.Windows.Forms.BindingSource(this.components);
            this.searchTGWithGITDetailPanel = new System.Windows.Forms.Panel();
            this.txtTGWithGITDetail = new System.Windows.Forms.TextBox();
            this.lblSearchTGWithGITDetail = new System.Windows.Forms.Label();
            this.lblTGWithGITDetail = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFrom = new System.Windows.Forms.Label();
            this.btnStatistic = new Bunifu.Framework.UI.BunifuThinButton2();
            this.tourGuideIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TourGuideIdString = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.firstNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lastNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.numberOfGITDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gITNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gITIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GITIdString = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dutyDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTourGuide)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsTourGuide)).BeginInit();
            this.searchTourGuidePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTGWithGIT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsTourGuideDetail)).BeginInit();
            this.searchTGWithGITDetailPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTourGuideStatistic
            // 
            this.lblTourGuideStatistic.AutoSize = true;
            this.lblTourGuideStatistic.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTourGuideStatistic.Location = new System.Drawing.Point(4, 17);
            this.lblTourGuideStatistic.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTourGuideStatistic.Name = "lblTourGuideStatistic";
            this.lblTourGuideStatistic.Size = new System.Drawing.Size(260, 17);
            this.lblTourGuideStatistic.TabIndex = 22;
            this.lblTourGuideStatistic.Text = "Danh sách số lượng đoàn tham gia";
            this.lblTourGuideStatistic.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtgTourGuide
            // 
            this.dtgTourGuide.AllowUserToAddRows = false;
            this.dtgTourGuide.AllowUserToDeleteRows = false;
            this.dtgTourGuide.AllowUserToResizeRows = false;
            this.dtgTourGuide.AutoGenerateColumns = false;
            this.dtgTourGuide.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgTourGuide.BackgroundColor = System.Drawing.Color.White;
            this.dtgTourGuide.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dtgTourGuide.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.NullValue = null;
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgTourGuide.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgTourGuide.ColumnHeadersHeight = 35;
            this.dtgTourGuide.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tourGuideIdDataGridViewTextBoxColumn,
            this.TourGuideIdString,
            this.firstNameDataGridViewTextBoxColumn,
            this.lastNameDataGridViewTextBoxColumn,
            this.numberOfGITDataGridViewTextBoxColumn});
            this.dtgTourGuide.DataSource = this.bdsTourGuide;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.Format = "N2";
            dataGridViewCellStyle2.NullValue = null;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgTourGuide.DefaultCellStyle = dataGridViewCellStyle2;
            this.dtgTourGuide.EnableHeadersVisualStyles = false;
            this.dtgTourGuide.Location = new System.Drawing.Point(8, 50);
            this.dtgTourGuide.Margin = new System.Windows.Forms.Padding(4);
            this.dtgTourGuide.Name = "dtgTourGuide";
            this.dtgTourGuide.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgTourGuide.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dtgTourGuide.RowHeadersVisible = false;
            this.dtgTourGuide.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dtgTourGuide.RowTemplate.Height = 25;
            this.dtgTourGuide.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgTourGuide.Size = new System.Drawing.Size(891, 372);
            this.dtgTourGuide.TabIndex = 24;
            this.dtgTourGuide.CurrentCellChanged += new System.EventHandler(this.dtgTourGuide_CurrentCellChanged);
            // 
            // bdsTourGuide
            // 
            this.bdsTourGuide.DataSource = typeof(DTO.Models.Statistical.TourGuideStatistical);
            // 
            // searchTourGuidePanel
            // 
            this.searchTourGuidePanel.Controls.Add(this.txtSearchTourGuide);
            this.searchTourGuidePanel.Controls.Add(this.lblSearchTourGuide);
            this.searchTourGuidePanel.Location = new System.Drawing.Point(0, 430);
            this.searchTourGuidePanel.Margin = new System.Windows.Forms.Padding(4);
            this.searchTourGuidePanel.Name = "searchTourGuidePanel";
            this.searchTourGuidePanel.Size = new System.Drawing.Size(309, 46);
            this.searchTourGuidePanel.TabIndex = 23;
            // 
            // txtSearchTourGuide
            // 
            this.txtSearchTourGuide.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchTourGuide.Location = new System.Drawing.Point(88, 5);
            this.txtSearchTourGuide.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearchTourGuide.Name = "txtSearchTourGuide";
            this.txtSearchTourGuide.Size = new System.Drawing.Size(216, 29);
            this.txtSearchTourGuide.TabIndex = 22;
            this.txtSearchTourGuide.TextChanged += new System.EventHandler(this.txtSearchTourGuide_TextChanged);
            // 
            // lblSearchTourGuide
            // 
            this.lblSearchTourGuide.AutoSize = true;
            this.lblSearchTourGuide.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchTourGuide.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblSearchTourGuide.ForeColor = System.Drawing.Color.Black;
            this.lblSearchTourGuide.Location = new System.Drawing.Point(4, 14);
            this.lblSearchTourGuide.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSearchTourGuide.Name = "lblSearchTourGuide";
            this.lblSearchTourGuide.Size = new System.Drawing.Size(72, 17);
            this.lblSearchTourGuide.TabIndex = 20;
            this.lblSearchTourGuide.Text = "Tìm kiếm";
            this.lblSearchTourGuide.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Format = "N2";
            dataGridViewCellStyle4.NullValue = null;
            dataGridViewCellStyle4.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgTGWithGIT.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dtgTGWithGIT.ColumnHeadersHeight = 35;
            this.dtgTGWithGIT.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.gITNameDataGridViewTextBoxColumn,
            this.gITIdDataGridViewTextBoxColumn,
            this.GITIdString,
            this.dutyDataGridViewTextBoxColumn});
            this.dtgTGWithGIT.DataSource = this.bdsTourGuideDetail;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.Format = "N2";
            dataGridViewCellStyle5.NullValue = null;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgTGWithGIT.DefaultCellStyle = dataGridViewCellStyle5;
            this.dtgTGWithGIT.EnableHeadersVisualStyles = false;
            this.dtgTGWithGIT.Location = new System.Drawing.Point(8, 521);
            this.dtgTGWithGIT.Margin = new System.Windows.Forms.Padding(4);
            this.dtgTGWithGIT.Name = "dtgTGWithGIT";
            this.dtgTGWithGIT.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgTGWithGIT.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dtgTGWithGIT.RowHeadersVisible = false;
            this.dtgTGWithGIT.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dtgTGWithGIT.RowTemplate.Height = 25;
            this.dtgTGWithGIT.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgTGWithGIT.Size = new System.Drawing.Size(891, 228);
            this.dtgTGWithGIT.TabIndex = 26;
            // 
            // bdsTourGuideDetail
            // 
            this.bdsTourGuideDetail.DataSource = typeof(DTO.Models.Statistical.TourGuideDetailStatistical);
            // 
            // searchTGWithGITDetailPanel
            // 
            this.searchTGWithGITDetailPanel.Controls.Add(this.txtTGWithGITDetail);
            this.searchTGWithGITDetailPanel.Controls.Add(this.lblSearchTGWithGITDetail);
            this.searchTGWithGITDetailPanel.Location = new System.Drawing.Point(0, 756);
            this.searchTGWithGITDetailPanel.Margin = new System.Windows.Forms.Padding(4);
            this.searchTGWithGITDetailPanel.Name = "searchTGWithGITDetailPanel";
            this.searchTGWithGITDetailPanel.Size = new System.Drawing.Size(313, 49);
            this.searchTGWithGITDetailPanel.TabIndex = 25;
            // 
            // txtTGWithGITDetail
            // 
            this.txtTGWithGITDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTGWithGITDetail.Location = new System.Drawing.Point(88, 5);
            this.txtTGWithGITDetail.Margin = new System.Windows.Forms.Padding(4);
            this.txtTGWithGITDetail.Name = "txtTGWithGITDetail";
            this.txtTGWithGITDetail.Size = new System.Drawing.Size(216, 29);
            this.txtTGWithGITDetail.TabIndex = 22;
            this.txtTGWithGITDetail.TextChanged += new System.EventHandler(this.txtTGWithGITDetail_TextChanged);
            // 
            // lblSearchTGWithGITDetail
            // 
            this.lblSearchTGWithGITDetail.AutoSize = true;
            this.lblSearchTGWithGITDetail.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchTGWithGITDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblSearchTGWithGITDetail.ForeColor = System.Drawing.Color.Black;
            this.lblSearchTGWithGITDetail.Location = new System.Drawing.Point(4, 14);
            this.lblSearchTGWithGITDetail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSearchTGWithGITDetail.Name = "lblSearchTGWithGITDetail";
            this.lblSearchTGWithGITDetail.Size = new System.Drawing.Size(72, 17);
            this.lblSearchTGWithGITDetail.TabIndex = 20;
            this.lblSearchTGWithGITDetail.Text = "Tìm kiếm";
            this.lblSearchTGWithGITDetail.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTGWithGITDetail
            // 
            this.lblTGWithGITDetail.AutoSize = true;
            this.lblTGWithGITDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTGWithGITDetail.Location = new System.Drawing.Point(4, 490);
            this.lblTGWithGITDetail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTGWithGITDetail.Name = "lblTGWithGITDetail";
            this.lblTGWithGITDetail.Size = new System.Drawing.Size(266, 17);
            this.lblTGWithGITDetail.TabIndex = 27;
            this.lblTGWithGITDetail.Text = "Nhiệm vụ của nhân viên trong đoàn";
            this.lblTGWithGITDetail.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtpTo
            // 
            this.dtpTo.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTo.CustomFormat = "dd-MM-yyyy";
            this.dtpTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(743, 6);
            this.dtpTo.Margin = new System.Windows.Forms.Padding(4);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(155, 29);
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
            this.lblTo.Location = new System.Drawing.Point(695, 15);
            this.lblTo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(37, 17);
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
            this.dtpFrom.Location = new System.Drawing.Point(531, 6);
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(4);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(155, 29);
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
            this.lblFrom.Location = new System.Drawing.Point(491, 15);
            this.lblFrom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(27, 17);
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
            this.btnStatistic.Location = new System.Drawing.Point(365, 0);
            this.btnStatistic.Margin = new System.Windows.Forms.Padding(5);
            this.btnStatistic.Name = "btnStatistic";
            this.btnStatistic.Size = new System.Drawing.Size(116, 42);
            this.btnStatistic.TabIndex = 34;
            this.btnStatistic.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnStatistic.Click += new System.EventHandler(this.btnStatistic_Click);
            // 
            // tourGuideIdDataGridViewTextBoxColumn
            // 
            this.tourGuideIdDataGridViewTextBoxColumn.DataPropertyName = "TourGuideId";
            this.tourGuideIdDataGridViewTextBoxColumn.HeaderText = "Mã nhân viên";
            this.tourGuideIdDataGridViewTextBoxColumn.Name = "tourGuideIdDataGridViewTextBoxColumn";
            this.tourGuideIdDataGridViewTextBoxColumn.ReadOnly = true;
            this.tourGuideIdDataGridViewTextBoxColumn.Visible = false;
            // 
            // TourGuideIdString
            // 
            this.TourGuideIdString.DataPropertyName = "TourGuideIdString";
            this.TourGuideIdString.HeaderText = "Mã nhân viên";
            this.TourGuideIdString.Name = "TourGuideIdString";
            this.TourGuideIdString.ReadOnly = true;
            // 
            // firstNameDataGridViewTextBoxColumn
            // 
            this.firstNameDataGridViewTextBoxColumn.DataPropertyName = "FirstName";
            this.firstNameDataGridViewTextBoxColumn.HeaderText = "Họ";
            this.firstNameDataGridViewTextBoxColumn.Name = "firstNameDataGridViewTextBoxColumn";
            this.firstNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // lastNameDataGridViewTextBoxColumn
            // 
            this.lastNameDataGridViewTextBoxColumn.DataPropertyName = "LastName";
            this.lastNameDataGridViewTextBoxColumn.HeaderText = "Tên";
            this.lastNameDataGridViewTextBoxColumn.Name = "lastNameDataGridViewTextBoxColumn";
            this.lastNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // numberOfGITDataGridViewTextBoxColumn
            // 
            this.numberOfGITDataGridViewTextBoxColumn.DataPropertyName = "NumberOfGIT";
            this.numberOfGITDataGridViewTextBoxColumn.HeaderText = "Số lượng đoàn tham gia";
            this.numberOfGITDataGridViewTextBoxColumn.Name = "numberOfGITDataGridViewTextBoxColumn";
            this.numberOfGITDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // gITNameDataGridViewTextBoxColumn
            // 
            this.gITNameDataGridViewTextBoxColumn.DataPropertyName = "GITName";
            this.gITNameDataGridViewTextBoxColumn.HeaderText = "Tên đoàn";
            this.gITNameDataGridViewTextBoxColumn.Name = "gITNameDataGridViewTextBoxColumn";
            this.gITNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // gITIdDataGridViewTextBoxColumn
            // 
            this.gITIdDataGridViewTextBoxColumn.DataPropertyName = "GITId";
            this.gITIdDataGridViewTextBoxColumn.HeaderText = "Mã đoàn";
            this.gITIdDataGridViewTextBoxColumn.Name = "gITIdDataGridViewTextBoxColumn";
            this.gITIdDataGridViewTextBoxColumn.ReadOnly = true;
            this.gITIdDataGridViewTextBoxColumn.Visible = false;
            // 
            // GITIdString
            // 
            this.GITIdString.DataPropertyName = "GITIdString";
            this.GITIdString.HeaderText = "Mã đoàn";
            this.GITIdString.Name = "GITIdString";
            this.GITIdString.ReadOnly = true;
            // 
            // dutyDataGridViewTextBoxColumn
            // 
            this.dutyDataGridViewTextBoxColumn.DataPropertyName = "Duty";
            this.dutyDataGridViewTextBoxColumn.HeaderText = "Nhiệm vụ phụ trách trong đoàn";
            this.dutyDataGridViewTextBoxColumn.Name = "dutyDataGridViewTextBoxColumn";
            this.dutyDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // TourGuideStatisticUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnStatistic);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.lblTGWithGITDetail);
            this.Controls.Add(this.dtgTGWithGIT);
            this.Controls.Add(this.searchTGWithGITDetailPanel);
            this.Controls.Add(this.dtgTourGuide);
            this.Controls.Add(this.searchTourGuidePanel);
            this.Controls.Add(this.lblTourGuideStatistic);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "TourGuideStatisticUC";
            this.Size = new System.Drawing.Size(907, 847);
            this.Load += new System.EventHandler(this.TourGuideStatisticUC_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgTourGuide)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsTourGuide)).EndInit();
            this.searchTourGuidePanel.ResumeLayout(false);
            this.searchTourGuidePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTGWithGIT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsTourGuideDetail)).EndInit();
            this.searchTGWithGITDetailPanel.ResumeLayout(false);
            this.searchTGWithGITDetailPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTourGuideStatistic;
        private System.Windows.Forms.DataGridView dtgTourGuide;
        private System.Windows.Forms.Panel searchTourGuidePanel;
        private System.Windows.Forms.TextBox txtSearchTourGuide;
        private System.Windows.Forms.Label lblSearchTourGuide;
        private System.Windows.Forms.DataGridView dtgTGWithGIT;
        private System.Windows.Forms.Panel searchTGWithGITDetailPanel;
        private System.Windows.Forms.TextBox txtTGWithGITDetail;
        private System.Windows.Forms.Label lblSearchTGWithGITDetail;
        private System.Windows.Forms.Label lblTGWithGITDetail;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblFrom;
        private Bunifu.Framework.UI.BunifuThinButton2 btnStatistic;
        private System.Windows.Forms.BindingSource bdsTourGuide;
        private System.Windows.Forms.BindingSource bdsTourGuideDetail;
        private System.Windows.Forms.DataGridViewTextBoxColumn tourGuideIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TourGuideIdString;
        private System.Windows.Forms.DataGridViewTextBoxColumn firstNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn lastNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn numberOfGITDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn gITNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn gITIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn GITIdString;
        private System.Windows.Forms.DataGridViewTextBoxColumn dutyDataGridViewTextBoxColumn;
    }
}
