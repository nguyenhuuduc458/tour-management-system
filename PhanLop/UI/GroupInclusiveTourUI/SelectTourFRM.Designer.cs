namespace PhanLop.UI.GroupInclusiveTourUI
{
    partial class SelectTourFRM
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

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SelectTourFRM));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.topPanel = new System.Windows.Forms.Panel();
            this.btnMinimize = new Bunifu.Framework.UI.BunifuFlatButton();
            this.btnClose = new Bunifu.Framework.UI.BunifuFlatButton();
            this.lblFRM = new System.Windows.Forms.Label();
            this.bunifuDragControl1 = new Bunifu.Framework.UI.BunifuDragControl(this.components);
            this.searchPanel = new System.Windows.Forms.Panel();
            this.txtSearchTour = new System.Windows.Forms.TextBox();
            this.lblSearchTour = new System.Windows.Forms.Label();
            this.lblTourList = new System.Windows.Forms.Label();
            this.dtgTour = new System.Windows.Forms.DataGridView();
            this.bdsTour = new System.Windows.Forms.BindingSource(this.components);
            this.lblTourInfo = new System.Windows.Forms.Label();
            this.cardCustomerInfo = new Bunifu.Framework.UI.BunifuCards();
            this.txtStatusTourPrice = new System.Windows.Forms.TextBox();
            this.lblStatusTourPrice = new System.Windows.Forms.Label();
            this.txtEndDateTourPrice = new System.Windows.Forms.TextBox();
            this.lblEndDateTourPrice = new System.Windows.Forms.Label();
            this.txtStartDateTourPrice = new System.Windows.Forms.TextBox();
            this.lblStartDateTourPrice = new System.Windows.Forms.Label();
            this.lblCurrency = new System.Windows.Forms.Label();
            this.txtTourPrice = new System.Windows.Forms.TextBox();
            this.lblTourPrice = new System.Windows.Forms.Label();
            this.txtTourDes = new System.Windows.Forms.TextBox();
            this.lblTourDes = new System.Windows.Forms.Label();
            this.txtTourTypeName = new System.Windows.Forms.TextBox();
            this.lblTourTypeName = new System.Windows.Forms.Label();
            this.txtTourName = new System.Windows.Forms.TextBox();
            this.txtTourFeature = new System.Windows.Forms.TextBox();
            this.txtTourDep = new System.Windows.Forms.TextBox();
            this.txtTourId = new System.Windows.Forms.TextBox();
            this.lblTourName = new System.Windows.Forms.Label();
            this.lblTourDep = new System.Windows.Forms.Label();
            this.lblTourFeature = new System.Windows.Forms.Label();
            this.lblTourId = new System.Windows.Forms.Label();
            this.btnSelect = new Bunifu.Framework.UI.BunifuThinButton2();
            this.btnCancel = new Bunifu.Framework.UI.BunifuThinButton2();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tourIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tourNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tourTypeNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tourFeatureDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tourDepDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tourDesDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tourTypeIdIntDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tourTypeIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tourPriceIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tourPriceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.topPanel.SuspendLayout();
            this.searchPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTour)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsTour)).BeginInit();
            this.cardCustomerInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 5;
            this.bunifuElipse1.TargetControl = this;
            // 
            // topPanel
            // 
            this.topPanel.BackColor = System.Drawing.Color.White;
            this.topPanel.Controls.Add(this.btnMinimize);
            this.topPanel.Controls.Add(this.btnClose);
            this.topPanel.Controls.Add(this.lblFRM);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Name = "topPanel";
            this.topPanel.Size = new System.Drawing.Size(1175, 50);
            this.topPanel.TabIndex = 0;
            // 
            // btnMinimize
            // 
            this.btnMinimize.Active = false;
            this.btnMinimize.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnMinimize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimize.BackColor = System.Drawing.Color.Transparent;
            this.btnMinimize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMinimize.BorderRadius = 0;
            this.btnMinimize.ButtonText = "-";
            this.btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMinimize.DisabledColor = System.Drawing.Color.Gray;
            this.btnMinimize.Iconcolor = System.Drawing.Color.Transparent;
            this.btnMinimize.Iconimage = null;
            this.btnMinimize.Iconimage_right = null;
            this.btnMinimize.Iconimage_right_Selected = null;
            this.btnMinimize.Iconimage_Selected = null;
            this.btnMinimize.IconMarginLeft = 0;
            this.btnMinimize.IconMarginRight = 0;
            this.btnMinimize.IconRightVisible = true;
            this.btnMinimize.IconRightZoom = 0D;
            this.btnMinimize.IconVisible = true;
            this.btnMinimize.IconZoom = 90D;
            this.btnMinimize.IsTab = false;
            this.btnMinimize.Location = new System.Drawing.Point(1107, 12);
            this.btnMinimize.Margin = new System.Windows.Forms.Padding(4);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Normalcolor = System.Drawing.Color.Transparent;
            this.btnMinimize.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            this.btnMinimize.OnHoverTextColor = System.Drawing.Color.DimGray;
            this.btnMinimize.selected = false;
            this.btnMinimize.Size = new System.Drawing.Size(25, 25);
            this.btnMinimize.TabIndex = 3;
            this.btnMinimize.Text = "-";
            this.btnMinimize.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnMinimize.Textcolor = System.Drawing.Color.DimGray;
            this.btnMinimize.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnClose
            // 
            this.btnClose.Active = false;
            this.btnClose.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(17)))), ((int)(((byte)(35)))));
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.BorderRadius = 0;
            this.btnClose.ButtonText = "X";
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.DisabledColor = System.Drawing.Color.Gray;
            this.btnClose.Iconcolor = System.Drawing.Color.Transparent;
            this.btnClose.Iconimage = null;
            this.btnClose.Iconimage_right = null;
            this.btnClose.Iconimage_right_Selected = null;
            this.btnClose.Iconimage_Selected = null;
            this.btnClose.IconMarginLeft = 0;
            this.btnClose.IconMarginRight = 0;
            this.btnClose.IconRightVisible = true;
            this.btnClose.IconRightZoom = 0D;
            this.btnClose.IconVisible = true;
            this.btnClose.IconZoom = 90D;
            this.btnClose.IsTab = false;
            this.btnClose.Location = new System.Drawing.Point(1138, 12);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Normalcolor = System.Drawing.Color.Transparent;
            this.btnClose.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(17)))), ((int)(((byte)(35)))));
            this.btnClose.OnHoverTextColor = System.Drawing.Color.White;
            this.btnClose.selected = false;
            this.btnClose.Size = new System.Drawing.Size(25, 25);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "X";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.Textcolor = System.Drawing.Color.DimGray;
            this.btnClose.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblFRM
            // 
            this.lblFRM.AutoSize = true;
            this.lblFRM.BackColor = System.Drawing.Color.Transparent;
            this.lblFRM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFRM.ForeColor = System.Drawing.Color.DimGray;
            this.lblFRM.Location = new System.Drawing.Point(12, 18);
            this.lblFRM.Name = "lblFRM";
            this.lblFRM.Size = new System.Drawing.Size(161, 16);
            this.lblFRM.TabIndex = 2;
            this.lblFRM.Text = "CHỌN TOUR DU LỊCH";
            this.lblFRM.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // bunifuDragControl1
            // 
            this.bunifuDragControl1.Fixed = true;
            this.bunifuDragControl1.Horizontal = true;
            this.bunifuDragControl1.TargetControl = this.topPanel;
            this.bunifuDragControl1.Vertical = true;
            // 
            // searchPanel
            // 
            this.searchPanel.Controls.Add(this.txtSearchTour);
            this.searchPanel.Controls.Add(this.lblSearchTour);
            this.searchPanel.Location = new System.Drawing.Point(404, 391);
            this.searchPanel.Name = "searchPanel";
            this.searchPanel.Size = new System.Drawing.Size(232, 37);
            this.searchPanel.TabIndex = 16;
            // 
            // txtSearchTour
            // 
            this.txtSearchTour.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchTour.Location = new System.Drawing.Point(73, 4);
            this.txtSearchTour.Name = "txtSearchTour";
            this.txtSearchTour.Size = new System.Drawing.Size(156, 24);
            this.txtSearchTour.TabIndex = 22;
            this.txtSearchTour.TextChanged += new System.EventHandler(this.txtSearchTour_TextChanged);
            // 
            // lblSearchTour
            // 
            this.lblSearchTour.AutoSize = true;
            this.lblSearchTour.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchTour.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblSearchTour.ForeColor = System.Drawing.Color.Black;
            this.lblSearchTour.Location = new System.Drawing.Point(10, 11);
            this.lblSearchTour.Name = "lblSearchTour";
            this.lblSearchTour.Size = new System.Drawing.Size(57, 13);
            this.lblSearchTour.TabIndex = 20;
            this.lblSearchTour.Text = "Tìm kiếm";
            this.lblSearchTour.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTourList
            // 
            this.lblTourList.AutoSize = true;
            this.lblTourList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTourList.Location = new System.Drawing.Point(414, 59);
            this.lblTourList.Name = "lblTourList";
            this.lblTourList.Size = new System.Drawing.Size(174, 13);
            this.lblTourList.TabIndex = 14;
            this.lblTourList.Text = "Danh sách các khách du lịch";
            this.lblTourList.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgTour.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dtgTour.ColumnHeadersHeight = 35;
            this.dtgTour.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idDataGridViewTextBoxColumn,
            this.tourIdDataGridViewTextBoxColumn,
            this.tourNameDataGridViewTextBoxColumn,
            this.tourTypeNameDataGridViewTextBoxColumn,
            this.tourFeatureDataGridViewTextBoxColumn,
            this.tourDepDataGridViewTextBoxColumn,
            this.tourDesDataGridViewTextBoxColumn,
            this.tourTypeIdIntDataGridViewTextBoxColumn,
            this.tourTypeIdDataGridViewTextBoxColumn,
            this.tourPriceIdDataGridViewTextBoxColumn,
            this.tourPriceDataGridViewTextBoxColumn});
            this.dtgTour.DataSource = this.bdsTour;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgTour.DefaultCellStyle = dataGridViewCellStyle11;
            this.dtgTour.EnableHeadersVisualStyles = false;
            this.dtgTour.Location = new System.Drawing.Point(417, 75);
            this.dtgTour.Name = "dtgTour";
            this.dtgTour.ReadOnly = true;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgTour.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.dtgTour.RowHeadersVisible = false;
            this.dtgTour.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dtgTour.RowTemplate.Height = 25;
            this.dtgTour.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgTour.Size = new System.Drawing.Size(749, 310);
            this.dtgTour.TabIndex = 13;
            this.dtgTour.CurrentCellChanged += new System.EventHandler(this.dtgTour_CurrentCellChanged);
            // 
            // bdsTour
            // 
            this.bdsTour.DataSource = typeof(DTO.Models.TourModel);
            // 
            // lblTourInfo
            // 
            this.lblTourInfo.AutoSize = true;
            this.lblTourInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTourInfo.Location = new System.Drawing.Point(12, 59);
            this.lblTourInfo.Name = "lblTourInfo";
            this.lblTourInfo.Size = new System.Drawing.Size(154, 13);
            this.lblTourInfo.TabIndex = 12;
            this.lblTourInfo.Text = "Thông tin của tour du lịch";
            this.lblTourInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardCustomerInfo
            // 
            this.cardCustomerInfo.BackColor = System.Drawing.Color.White;
            this.cardCustomerInfo.BorderRadius = 5;
            this.cardCustomerInfo.BottomSahddow = true;
            this.cardCustomerInfo.color = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.cardCustomerInfo.Controls.Add(this.txtStatusTourPrice);
            this.cardCustomerInfo.Controls.Add(this.lblStatusTourPrice);
            this.cardCustomerInfo.Controls.Add(this.txtEndDateTourPrice);
            this.cardCustomerInfo.Controls.Add(this.lblEndDateTourPrice);
            this.cardCustomerInfo.Controls.Add(this.txtStartDateTourPrice);
            this.cardCustomerInfo.Controls.Add(this.lblStartDateTourPrice);
            this.cardCustomerInfo.Controls.Add(this.lblCurrency);
            this.cardCustomerInfo.Controls.Add(this.txtTourPrice);
            this.cardCustomerInfo.Controls.Add(this.lblTourPrice);
            this.cardCustomerInfo.Controls.Add(this.txtTourDes);
            this.cardCustomerInfo.Controls.Add(this.lblTourDes);
            this.cardCustomerInfo.Controls.Add(this.txtTourTypeName);
            this.cardCustomerInfo.Controls.Add(this.lblTourTypeName);
            this.cardCustomerInfo.Controls.Add(this.txtTourName);
            this.cardCustomerInfo.Controls.Add(this.txtTourFeature);
            this.cardCustomerInfo.Controls.Add(this.txtTourDep);
            this.cardCustomerInfo.Controls.Add(this.txtTourId);
            this.cardCustomerInfo.Controls.Add(this.lblTourName);
            this.cardCustomerInfo.Controls.Add(this.lblTourDep);
            this.cardCustomerInfo.Controls.Add(this.lblTourFeature);
            this.cardCustomerInfo.Controls.Add(this.lblTourId);
            this.cardCustomerInfo.LeftSahddow = false;
            this.cardCustomerInfo.Location = new System.Drawing.Point(15, 75);
            this.cardCustomerInfo.Name = "cardCustomerInfo";
            this.cardCustomerInfo.RightSahddow = true;
            this.cardCustomerInfo.ShadowDepth = 20;
            this.cardCustomerInfo.Size = new System.Drawing.Size(382, 399);
            this.cardCustomerInfo.TabIndex = 11;
            // 
            // txtStatusTourPrice
            // 
            this.txtStatusTourPrice.Enabled = false;
            this.txtStatusTourPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStatusTourPrice.Location = new System.Drawing.Point(201, 286);
            this.txtStatusTourPrice.Name = "txtStatusTourPrice";
            this.txtStatusTourPrice.Size = new System.Drawing.Size(146, 24);
            this.txtStatusTourPrice.TabIndex = 47;
            // 
            // lblStatusTourPrice
            // 
            this.lblStatusTourPrice.AutoSize = true;
            this.lblStatusTourPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblStatusTourPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblStatusTourPrice.ForeColor = System.Drawing.Color.DarkGray;
            this.lblStatusTourPrice.Location = new System.Drawing.Point(198, 270);
            this.lblStatusTourPrice.Name = "lblStatusTourPrice";
            this.lblStatusTourPrice.Size = new System.Drawing.Size(136, 13);
            this.lblStatusTourPrice.TabIndex = 46;
            this.lblStatusTourPrice.Text = "Tình trạng áp dụng giá";
            this.lblStatusTourPrice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtEndDateTourPrice
            // 
            this.txtEndDateTourPrice.Enabled = false;
            this.txtEndDateTourPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEndDateTourPrice.Location = new System.Drawing.Point(201, 340);
            this.txtEndDateTourPrice.Name = "txtEndDateTourPrice";
            this.txtEndDateTourPrice.Size = new System.Drawing.Size(146, 24);
            this.txtEndDateTourPrice.TabIndex = 45;
            // 
            // lblEndDateTourPrice
            // 
            this.lblEndDateTourPrice.AutoSize = true;
            this.lblEndDateTourPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblEndDateTourPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblEndDateTourPrice.ForeColor = System.Drawing.Color.DarkGray;
            this.lblEndDateTourPrice.Location = new System.Drawing.Point(198, 324);
            this.lblEndDateTourPrice.Name = "lblEndDateTourPrice";
            this.lblEndDateTourPrice.Size = new System.Drawing.Size(158, 13);
            this.lblEndDateTourPrice.TabIndex = 44;
            this.lblEndDateTourPrice.Text = "Ngày kết thúc áp dụng giá";
            this.lblEndDateTourPrice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtStartDateTourPrice
            // 
            this.txtStartDateTourPrice.Enabled = false;
            this.txtStartDateTourPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStartDateTourPrice.Location = new System.Drawing.Point(32, 340);
            this.txtStartDateTourPrice.Name = "txtStartDateTourPrice";
            this.txtStartDateTourPrice.Size = new System.Drawing.Size(146, 24);
            this.txtStartDateTourPrice.TabIndex = 43;
            // 
            // lblStartDateTourPrice
            // 
            this.lblStartDateTourPrice.AutoSize = true;
            this.lblStartDateTourPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblStartDateTourPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblStartDateTourPrice.ForeColor = System.Drawing.Color.DarkGray;
            this.lblStartDateTourPrice.Location = new System.Drawing.Point(29, 324);
            this.lblStartDateTourPrice.Name = "lblStartDateTourPrice";
            this.lblStartDateTourPrice.Size = new System.Drawing.Size(155, 13);
            this.lblStartDateTourPrice.TabIndex = 42;
            this.lblStartDateTourPrice.Text = "Ngày bắt đầu áp dụng giá";
            this.lblStartDateTourPrice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCurrency
            // 
            this.lblCurrency.AutoSize = true;
            this.lblCurrency.BackColor = System.Drawing.Color.Transparent;
            this.lblCurrency.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblCurrency.ForeColor = System.Drawing.Color.DarkGray;
            this.lblCurrency.Location = new System.Drawing.Point(184, 293);
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.Size = new System.Drawing.Size(15, 13);
            this.lblCurrency.TabIndex = 41;
            this.lblCurrency.Text = "đ";
            this.lblCurrency.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTourPrice
            // 
            this.txtTourPrice.Enabled = false;
            this.txtTourPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTourPrice.Location = new System.Drawing.Point(32, 286);
            this.txtTourPrice.Name = "txtTourPrice";
            this.txtTourPrice.Size = new System.Drawing.Size(146, 24);
            this.txtTourPrice.TabIndex = 40;
            // 
            // lblTourPrice
            // 
            this.lblTourPrice.AutoSize = true;
            this.lblTourPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblTourPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTourPrice.ForeColor = System.Drawing.Color.DarkGray;
            this.lblTourPrice.Location = new System.Drawing.Point(29, 270);
            this.lblTourPrice.Name = "lblTourPrice";
            this.lblTourPrice.Size = new System.Drawing.Size(52, 13);
            this.lblTourPrice.TabIndex = 39;
            this.lblTourPrice.Text = "Giá tour";
            this.lblTourPrice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTourDes
            // 
            this.txtTourDes.Enabled = false;
            this.txtTourDes.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTourDes.Location = new System.Drawing.Point(201, 232);
            this.txtTourDes.Name = "txtTourDes";
            this.txtTourDes.Size = new System.Drawing.Size(146, 24);
            this.txtTourDes.TabIndex = 38;
            // 
            // lblTourDes
            // 
            this.lblTourDes.AutoSize = true;
            this.lblTourDes.BackColor = System.Drawing.Color.Transparent;
            this.lblTourDes.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTourDes.ForeColor = System.Drawing.Color.DarkGray;
            this.lblTourDes.Location = new System.Drawing.Point(198, 216);
            this.lblTourDes.Name = "lblTourDes";
            this.lblTourDes.Size = new System.Drawing.Size(61, 13);
            this.lblTourDes.TabIndex = 37;
            this.lblTourDes.Text = "Điểm đến";
            this.lblTourDes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTourTypeName
            // 
            this.txtTourTypeName.Enabled = false;
            this.txtTourTypeName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTourTypeName.Location = new System.Drawing.Point(32, 128);
            this.txtTourTypeName.Name = "txtTourTypeName";
            this.txtTourTypeName.Size = new System.Drawing.Size(315, 24);
            this.txtTourTypeName.TabIndex = 36;
            // 
            // lblTourTypeName
            // 
            this.lblTourTypeName.AutoSize = true;
            this.lblTourTypeName.BackColor = System.Drawing.Color.Transparent;
            this.lblTourTypeName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTourTypeName.ForeColor = System.Drawing.Color.DarkGray;
            this.lblTourTypeName.Location = new System.Drawing.Point(29, 112);
            this.lblTourTypeName.Name = "lblTourTypeName";
            this.lblTourTypeName.Size = new System.Drawing.Size(88, 13);
            this.lblTourTypeName.TabIndex = 35;
            this.lblTourTypeName.Text = "Hình thức tour";
            this.lblTourTypeName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTourName
            // 
            this.txtTourName.Enabled = false;
            this.txtTourName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTourName.Location = new System.Drawing.Point(32, 82);
            this.txtTourName.Name = "txtTourName";
            this.txtTourName.Size = new System.Drawing.Size(315, 24);
            this.txtTourName.TabIndex = 34;
            // 
            // txtTourFeature
            // 
            this.txtTourFeature.Enabled = false;
            this.txtTourFeature.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTourFeature.Location = new System.Drawing.Point(32, 180);
            this.txtTourFeature.Name = "txtTourFeature";
            this.txtTourFeature.Size = new System.Drawing.Size(315, 24);
            this.txtTourFeature.TabIndex = 29;
            // 
            // txtTourDep
            // 
            this.txtTourDep.Enabled = false;
            this.txtTourDep.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTourDep.Location = new System.Drawing.Point(32, 232);
            this.txtTourDep.Name = "txtTourDep";
            this.txtTourDep.Size = new System.Drawing.Size(146, 24);
            this.txtTourDep.TabIndex = 27;
            // 
            // txtTourId
            // 
            this.txtTourId.Enabled = false;
            this.txtTourId.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTourId.Location = new System.Drawing.Point(32, 31);
            this.txtTourId.Name = "txtTourId";
            this.txtTourId.Size = new System.Drawing.Size(315, 24);
            this.txtTourId.TabIndex = 26;
            // 
            // lblTourName
            // 
            this.lblTourName.AutoSize = true;
            this.lblTourName.BackColor = System.Drawing.Color.Transparent;
            this.lblTourName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTourName.ForeColor = System.Drawing.Color.DarkGray;
            this.lblTourName.Location = new System.Drawing.Point(29, 66);
            this.lblTourName.Name = "lblTourName";
            this.lblTourName.Size = new System.Drawing.Size(55, 13);
            this.lblTourName.TabIndex = 21;
            this.lblTourName.Text = "Tên tour";
            this.lblTourName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTourDep
            // 
            this.lblTourDep.AutoSize = true;
            this.lblTourDep.BackColor = System.Drawing.Color.Transparent;
            this.lblTourDep.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTourDep.ForeColor = System.Drawing.Color.DarkGray;
            this.lblTourDep.Location = new System.Drawing.Point(29, 216);
            this.lblTourDep.Name = "lblTourDep";
            this.lblTourDep.Size = new System.Drawing.Size(64, 13);
            this.lblTourDep.TabIndex = 9;
            this.lblTourDep.Text = "Khởi hành";
            this.lblTourDep.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTourFeature
            // 
            this.lblTourFeature.AutoSize = true;
            this.lblTourFeature.BackColor = System.Drawing.Color.Transparent;
            this.lblTourFeature.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTourFeature.ForeColor = System.Drawing.Color.DarkGray;
            this.lblTourFeature.Location = new System.Drawing.Point(29, 164);
            this.lblTourFeature.Name = "lblTourFeature";
            this.lblTourFeature.Size = new System.Drawing.Size(61, 13);
            this.lblTourFeature.TabIndex = 6;
            this.lblTourFeature.Text = "Đặc điểm";
            this.lblTourFeature.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTourId
            // 
            this.lblTourId.AutoSize = true;
            this.lblTourId.BackColor = System.Drawing.Color.Transparent;
            this.lblTourId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTourId.ForeColor = System.Drawing.Color.DarkGray;
            this.lblTourId.Location = new System.Drawing.Point(29, 15);
            this.lblTourId.Name = "lblTourId";
            this.lblTourId.Size = new System.Drawing.Size(50, 13);
            this.lblTourId.TabIndex = 2;
            this.lblTourId.Text = "Mã tour";
            this.lblTourId.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSelect
            // 
            this.btnSelect.ActiveBorderThickness = 1;
            this.btnSelect.ActiveCornerRadius = 5;
            this.btnSelect.ActiveFillColor = System.Drawing.Color.White;
            this.btnSelect.ActiveForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnSelect.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnSelect.BackColor = System.Drawing.SystemColors.Control;
            this.btnSelect.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSelect.BackgroundImage")));
            this.btnSelect.ButtonText = "Xác nhận chọn";
            this.btnSelect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnSelect.IdleBorderThickness = 1;
            this.btnSelect.IdleCornerRadius = 5;
            this.btnSelect.IdleFillColor = System.Drawing.Color.White;
            this.btnSelect.IdleForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnSelect.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnSelect.Location = new System.Drawing.Point(443, 497);
            this.btnSelect.Margin = new System.Windows.Forms.Padding(4);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(159, 60);
            this.btnSelect.TabIndex = 17;
            this.btnSelect.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.ActiveBorderThickness = 1;
            this.btnCancel.ActiveCornerRadius = 5;
            this.btnCancel.ActiveFillColor = System.Drawing.Color.White;
            this.btnCancel.ActiveForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnCancel.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnCancel.BackColor = System.Drawing.SystemColors.Control;
            this.btnCancel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnCancel.BackgroundImage")));
            this.btnCancel.ButtonText = "Đóng";
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnCancel.IdleBorderThickness = 1;
            this.btnCancel.IdleCornerRadius = 5;
            this.btnCancel.IdleFillColor = System.Drawing.Color.White;
            this.btnCancel.IdleForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnCancel.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnCancel.Location = new System.Drawing.Point(610, 497);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(159, 60);
            this.btnCancel.TabIndex = 18;
            this.btnCancel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // idDataGridViewTextBoxColumn
            // 
            this.idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            this.idDataGridViewTextBoxColumn.HeaderText = "Id";
            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            this.idDataGridViewTextBoxColumn.ReadOnly = true;
            this.idDataGridViewTextBoxColumn.Visible = false;
            // 
            // tourIdDataGridViewTextBoxColumn
            // 
            this.tourIdDataGridViewTextBoxColumn.DataPropertyName = "TourId";
            this.tourIdDataGridViewTextBoxColumn.HeaderText = "Mã tour";
            this.tourIdDataGridViewTextBoxColumn.Name = "tourIdDataGridViewTextBoxColumn";
            this.tourIdDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tourNameDataGridViewTextBoxColumn
            // 
            this.tourNameDataGridViewTextBoxColumn.DataPropertyName = "TourName";
            this.tourNameDataGridViewTextBoxColumn.HeaderText = "Tên đoàn";
            this.tourNameDataGridViewTextBoxColumn.Name = "tourNameDataGridViewTextBoxColumn";
            this.tourNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tourTypeNameDataGridViewTextBoxColumn
            // 
            this.tourTypeNameDataGridViewTextBoxColumn.DataPropertyName = "TourTypeName";
            this.tourTypeNameDataGridViewTextBoxColumn.HeaderText = "Hình thức tour";
            this.tourTypeNameDataGridViewTextBoxColumn.Name = "tourTypeNameDataGridViewTextBoxColumn";
            this.tourTypeNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tourFeatureDataGridViewTextBoxColumn
            // 
            this.tourFeatureDataGridViewTextBoxColumn.DataPropertyName = "TourFeature";
            this.tourFeatureDataGridViewTextBoxColumn.HeaderText = "Đặc điểm";
            this.tourFeatureDataGridViewTextBoxColumn.Name = "tourFeatureDataGridViewTextBoxColumn";
            this.tourFeatureDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tourDepDataGridViewTextBoxColumn
            // 
            this.tourDepDataGridViewTextBoxColumn.DataPropertyName = "TourDep";
            this.tourDepDataGridViewTextBoxColumn.HeaderText = "Khởi hành";
            this.tourDepDataGridViewTextBoxColumn.Name = "tourDepDataGridViewTextBoxColumn";
            this.tourDepDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tourDesDataGridViewTextBoxColumn
            // 
            this.tourDesDataGridViewTextBoxColumn.DataPropertyName = "TourDes";
            this.tourDesDataGridViewTextBoxColumn.HeaderText = "Điểm đến";
            this.tourDesDataGridViewTextBoxColumn.Name = "tourDesDataGridViewTextBoxColumn";
            this.tourDesDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tourTypeIdIntDataGridViewTextBoxColumn
            // 
            this.tourTypeIdIntDataGridViewTextBoxColumn.DataPropertyName = "TourTypeIdInt";
            this.tourTypeIdIntDataGridViewTextBoxColumn.HeaderText = "TourTypeIdInt";
            this.tourTypeIdIntDataGridViewTextBoxColumn.Name = "tourTypeIdIntDataGridViewTextBoxColumn";
            this.tourTypeIdIntDataGridViewTextBoxColumn.ReadOnly = true;
            this.tourTypeIdIntDataGridViewTextBoxColumn.Visible = false;
            // 
            // tourTypeIdDataGridViewTextBoxColumn
            // 
            this.tourTypeIdDataGridViewTextBoxColumn.DataPropertyName = "TourTypeId";
            this.tourTypeIdDataGridViewTextBoxColumn.HeaderText = "TourTypeId";
            this.tourTypeIdDataGridViewTextBoxColumn.Name = "tourTypeIdDataGridViewTextBoxColumn";
            this.tourTypeIdDataGridViewTextBoxColumn.ReadOnly = true;
            this.tourTypeIdDataGridViewTextBoxColumn.Visible = false;
            // 
            // tourPriceIdDataGridViewTextBoxColumn
            // 
            this.tourPriceIdDataGridViewTextBoxColumn.DataPropertyName = "TourPriceId";
            this.tourPriceIdDataGridViewTextBoxColumn.HeaderText = "TourPriceId";
            this.tourPriceIdDataGridViewTextBoxColumn.Name = "tourPriceIdDataGridViewTextBoxColumn";
            this.tourPriceIdDataGridViewTextBoxColumn.ReadOnly = true;
            this.tourPriceIdDataGridViewTextBoxColumn.Visible = false;
            // 
            // tourPriceDataGridViewTextBoxColumn
            // 
            this.tourPriceDataGridViewTextBoxColumn.DataPropertyName = "TourPrice";
            dataGridViewCellStyle10.Format = "N2";
            this.tourPriceDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle10;
            this.tourPriceDataGridViewTextBoxColumn.HeaderText = "Giá";
            this.tourPriceDataGridViewTextBoxColumn.Name = "tourPriceDataGridViewTextBoxColumn";
            this.tourPriceDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // SelectTourFRM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1175, 600);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.searchPanel);
            this.Controls.Add(this.lblTourList);
            this.Controls.Add(this.dtgTour);
            this.Controls.Add(this.lblTourInfo);
            this.Controls.Add(this.cardCustomerInfo);
            this.Controls.Add(this.topPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SelectTourFRM";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chọn tour du lịch";
            this.Load += new System.EventHandler(this.CustomerFRM_Load);
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            this.searchPanel.ResumeLayout(false);
            this.searchPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTour)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsTour)).EndInit();
            this.cardCustomerInfo.ResumeLayout(false);
            this.cardCustomerInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private System.Windows.Forms.Panel topPanel;
        private Bunifu.Framework.UI.BunifuDragControl bunifuDragControl1;
        private System.Windows.Forms.Label lblFRM;
        private Bunifu.Framework.UI.BunifuFlatButton btnClose;
        private Bunifu.Framework.UI.BunifuFlatButton btnMinimize;
        private System.Windows.Forms.Panel searchPanel;
        private System.Windows.Forms.Label lblSearchTour;
        private System.Windows.Forms.Label lblTourList;
        private System.Windows.Forms.DataGridView dtgTour;
        private System.Windows.Forms.Label lblTourInfo;
        private Bunifu.Framework.UI.BunifuCards cardCustomerInfo;
        private System.Windows.Forms.TextBox txtTourFeature;
        private System.Windows.Forms.TextBox txtTourDep;
        private System.Windows.Forms.TextBox txtTourId;
        private System.Windows.Forms.Label lblTourDep;
        private System.Windows.Forms.Label lblTourFeature;
        private System.Windows.Forms.Label lblTourId;
        private System.Windows.Forms.Label lblTourName;
        private System.Windows.Forms.TextBox txtTourName;
        private System.Windows.Forms.TextBox txtTourTypeName;
        private System.Windows.Forms.Label lblTourTypeName;
        private System.Windows.Forms.TextBox txtSearchTour;
        private Bunifu.Framework.UI.BunifuThinButton2 btnSelect;
        private System.Windows.Forms.BindingSource bdsTour;
        private System.Windows.Forms.TextBox txtTourDes;
        private System.Windows.Forms.Label lblTourDes;
        private System.Windows.Forms.TextBox txtStatusTourPrice;
        private System.Windows.Forms.Label lblStatusTourPrice;
        private System.Windows.Forms.TextBox txtEndDateTourPrice;
        private System.Windows.Forms.Label lblEndDateTourPrice;
        private System.Windows.Forms.TextBox txtStartDateTourPrice;
        private System.Windows.Forms.Label lblStartDateTourPrice;
        private System.Windows.Forms.Label lblCurrency;
        private System.Windows.Forms.TextBox txtTourPrice;
        private System.Windows.Forms.Label lblTourPrice;
        private Bunifu.Framework.UI.BunifuThinButton2 btnCancel;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tourIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tourNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tourTypeNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tourFeatureDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tourDepDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tourDesDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tourTypeIdIntDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tourTypeIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tourPriceIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tourPriceDataGridViewTextBoxColumn;
    }
}