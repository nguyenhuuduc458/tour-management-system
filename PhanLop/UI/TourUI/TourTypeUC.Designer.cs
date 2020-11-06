namespace PhanLop.UI.TourUI
{
    partial class TourTypeUC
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TourTypeUC));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cardTourTypeInfo = new Bunifu.Framework.UI.BunifuCards();
            this.txtTourTypeName = new System.Windows.Forms.TextBox();
            this.txtTourTypeId = new System.Windows.Forms.TextBox();
            this.lblTourTypeName = new System.Windows.Forms.Label();
            this.lblTourTypeId = new System.Windows.Forms.Label();
            this.bdsTourType = new System.Windows.Forms.BindingSource(this.components);
            this.lblTourTypeInfo = new System.Windows.Forms.Label();
            this.btnInsertTourType = new Bunifu.Framework.UI.BunifuThinButton2();
            this.btnUpdateTourType = new Bunifu.Framework.UI.BunifuThinButton2();
            this.btnClearTourType = new Bunifu.Framework.UI.BunifuThinButton2();
            this.btnDeleteTourType = new Bunifu.Framework.UI.BunifuFlatButton();
            this.buttonPanelTour = new System.Windows.Forms.Panel();
            this.searchTourPanel = new System.Windows.Forms.Panel();
            this.lblSearchTourType = new System.Windows.Forms.Label();
            this.txtSearchTourType = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTourShow = new System.Windows.Forms.Label();
            this.cbTourShow = new MetroFramework.Controls.MetroComboBox();
            this.lblTourTypeList = new System.Windows.Forms.Label();
            this.dtgTourType = new System.Windows.Forms.DataGridView();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tourTypeIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tourTypeNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cardTourTypeInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bdsTourType)).BeginInit();
            this.buttonPanelTour.SuspendLayout();
            this.searchTourPanel.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTourType)).BeginInit();
            this.SuspendLayout();
            // 
            // cardTourTypeInfo
            // 
            this.cardTourTypeInfo.BackColor = System.Drawing.Color.White;
            this.cardTourTypeInfo.BorderRadius = 5;
            this.cardTourTypeInfo.BottomSahddow = true;
            this.cardTourTypeInfo.color = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.cardTourTypeInfo.Controls.Add(this.txtTourTypeName);
            this.cardTourTypeInfo.Controls.Add(this.txtTourTypeId);
            this.cardTourTypeInfo.Controls.Add(this.lblTourTypeName);
            this.cardTourTypeInfo.Controls.Add(this.lblTourTypeId);
            this.cardTourTypeInfo.LeftSahddow = false;
            this.cardTourTypeInfo.Location = new System.Drawing.Point(413, 31);
            this.cardTourTypeInfo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cardTourTypeInfo.Name = "cardTourTypeInfo";
            this.cardTourTypeInfo.RightSahddow = true;
            this.cardTourTypeInfo.ShadowDepth = 20;
            this.cardTourTypeInfo.Size = new System.Drawing.Size(863, 106);
            this.cardTourTypeInfo.TabIndex = 0;
            // 
            // txtTourTypeName
            // 
            this.txtTourTypeName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTourTypeName.Location = new System.Drawing.Point(360, 44);
            this.txtTourTypeName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTourTypeName.Name = "txtTourTypeName";
            this.txtTourTypeName.Size = new System.Drawing.Size(399, 29);
            this.txtTourTypeName.TabIndex = 27;
            // 
            // txtTourTypeId
            // 
            this.txtTourTypeId.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTourTypeId.Location = new System.Drawing.Point(123, 44);
            this.txtTourTypeId.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTourTypeId.Name = "txtTourTypeId";
            this.txtTourTypeId.Size = new System.Drawing.Size(193, 29);
            this.txtTourTypeId.TabIndex = 26;
            // 
            // lblTourTypeName
            // 
            this.lblTourTypeName.AutoSize = true;
            this.lblTourTypeName.BackColor = System.Drawing.Color.Transparent;
            this.lblTourTypeName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTourTypeName.ForeColor = System.Drawing.Color.DarkGray;
            this.lblTourTypeName.Location = new System.Drawing.Point(356, 25);
            this.lblTourTypeName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTourTypeName.Name = "lblTourTypeName";
            this.lblTourTypeName.Size = new System.Drawing.Size(111, 17);
            this.lblTourTypeName.TabIndex = 21;
            this.lblTourTypeName.Text = "Hình thức tour";
            this.lblTourTypeName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTourTypeId
            // 
            this.lblTourTypeId.AutoSize = true;
            this.lblTourTypeId.BackColor = System.Drawing.Color.Transparent;
            this.lblTourTypeId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTourTypeId.ForeColor = System.Drawing.Color.DarkGray;
            this.lblTourTypeId.Location = new System.Drawing.Point(119, 25);
            this.lblTourTypeId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTourTypeId.Name = "lblTourTypeId";
            this.lblTourTypeId.Size = new System.Drawing.Size(94, 17);
            this.lblTourTypeId.TabIndex = 2;
            this.lblTourTypeId.Text = "Mã loại tour";
            this.lblTourTypeId.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // bdsTourType
            // 
            this.bdsTourType.DataSource = typeof(DTO.TourType);
            // 
            // lblTourTypeInfo
            // 
            this.lblTourTypeInfo.AutoSize = true;
            this.lblTourTypeInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTourTypeInfo.Location = new System.Drawing.Point(409, 11);
            this.lblTourTypeInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTourTypeInfo.Name = "lblTourTypeInfo";
            this.lblTourTypeInfo.Size = new System.Drawing.Size(142, 17);
            this.lblTourTypeInfo.TabIndex = 1;
            this.lblTourTypeInfo.Text = "Thông tin loại tour";
            this.lblTourTypeInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnInsertTourType
            // 
            this.btnInsertTourType.ActiveBorderThickness = 1;
            this.btnInsertTourType.ActiveCornerRadius = 5;
            this.btnInsertTourType.ActiveFillColor = System.Drawing.Color.White;
            this.btnInsertTourType.ActiveForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnInsertTourType.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnInsertTourType.BackColor = System.Drawing.SystemColors.Control;
            this.btnInsertTourType.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnInsertTourType.BackgroundImage")));
            this.btnInsertTourType.ButtonText = "Thêm mới";
            this.btnInsertTourType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInsertTourType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInsertTourType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnInsertTourType.IdleBorderThickness = 1;
            this.btnInsertTourType.IdleCornerRadius = 5;
            this.btnInsertTourType.IdleFillColor = System.Drawing.Color.White;
            this.btnInsertTourType.IdleForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnInsertTourType.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnInsertTourType.Location = new System.Drawing.Point(8, 4);
            this.btnInsertTourType.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.btnInsertTourType.Name = "btnInsertTourType";
            this.btnInsertTourType.Size = new System.Drawing.Size(116, 57);
            this.btnInsertTourType.TabIndex = 4;
            this.btnInsertTourType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnInsertTourType.Click += new System.EventHandler(this.btnInsertTourType_Click);
            // 
            // btnUpdateTourType
            // 
            this.btnUpdateTourType.ActiveBorderThickness = 1;
            this.btnUpdateTourType.ActiveCornerRadius = 5;
            this.btnUpdateTourType.ActiveFillColor = System.Drawing.Color.White;
            this.btnUpdateTourType.ActiveForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnUpdateTourType.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnUpdateTourType.BackColor = System.Drawing.SystemColors.Control;
            this.btnUpdateTourType.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnUpdateTourType.BackgroundImage")));
            this.btnUpdateTourType.ButtonText = "Sửa thông tin";
            this.btnUpdateTourType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateTourType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateTourType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnUpdateTourType.IdleBorderThickness = 1;
            this.btnUpdateTourType.IdleCornerRadius = 5;
            this.btnUpdateTourType.IdleFillColor = System.Drawing.Color.White;
            this.btnUpdateTourType.IdleForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnUpdateTourType.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnUpdateTourType.Location = new System.Drawing.Point(132, 4);
            this.btnUpdateTourType.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.btnUpdateTourType.Name = "btnUpdateTourType";
            this.btnUpdateTourType.Size = new System.Drawing.Size(137, 57);
            this.btnUpdateTourType.TabIndex = 5;
            this.btnUpdateTourType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnUpdateTourType.Click += new System.EventHandler(this.btnUpdateTourType_Click);
            // 
            // btnClearTourType
            // 
            this.btnClearTourType.ActiveBorderThickness = 1;
            this.btnClearTourType.ActiveCornerRadius = 5;
            this.btnClearTourType.ActiveFillColor = System.Drawing.Color.White;
            this.btnClearTourType.ActiveForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnClearTourType.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnClearTourType.BackColor = System.Drawing.SystemColors.Control;
            this.btnClearTourType.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnClearTourType.BackgroundImage")));
            this.btnClearTourType.ButtonText = "Nhập lại";
            this.btnClearTourType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearTourType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearTourType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnClearTourType.IdleBorderThickness = 1;
            this.btnClearTourType.IdleCornerRadius = 5;
            this.btnClearTourType.IdleFillColor = System.Drawing.Color.White;
            this.btnClearTourType.IdleForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnClearTourType.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnClearTourType.Location = new System.Drawing.Point(277, 4);
            this.btnClearTourType.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.btnClearTourType.Name = "btnClearTourType";
            this.btnClearTourType.Size = new System.Drawing.Size(116, 57);
            this.btnClearTourType.TabIndex = 6;
            this.btnClearTourType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClearTourType.Click += new System.EventHandler(this.btnClearTourType_Click);
            // 
            // btnDeleteTourType
            // 
            this.btnDeleteTourType.Active = false;
            this.btnDeleteTourType.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnDeleteTourType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(17)))), ((int)(((byte)(35)))));
            this.btnDeleteTourType.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDeleteTourType.BorderRadius = 5;
            this.btnDeleteTourType.ButtonText = "Xóa";
            this.btnDeleteTourType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteTourType.DisabledColor = System.Drawing.Color.Gray;
            this.btnDeleteTourType.ForeColor = System.Drawing.Color.White;
            this.btnDeleteTourType.Iconcolor = System.Drawing.Color.Transparent;
            this.btnDeleteTourType.Iconimage = null;
            this.btnDeleteTourType.Iconimage_right = null;
            this.btnDeleteTourType.Iconimage_right_Selected = null;
            this.btnDeleteTourType.Iconimage_Selected = null;
            this.btnDeleteTourType.IconMarginLeft = 0;
            this.btnDeleteTourType.IconMarginRight = 0;
            this.btnDeleteTourType.IconRightVisible = true;
            this.btnDeleteTourType.IconRightZoom = 0D;
            this.btnDeleteTourType.IconVisible = true;
            this.btnDeleteTourType.IconZoom = 90D;
            this.btnDeleteTourType.IsTab = false;
            this.btnDeleteTourType.Location = new System.Drawing.Point(401, 10);
            this.btnDeleteTourType.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.btnDeleteTourType.Name = "btnDeleteTourType";
            this.btnDeleteTourType.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(17)))), ((int)(((byte)(35)))));
            this.btnDeleteTourType.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(80)))), ((int)(((byte)(92)))));
            this.btnDeleteTourType.OnHoverTextColor = System.Drawing.Color.White;
            this.btnDeleteTourType.selected = false;
            this.btnDeleteTourType.Size = new System.Drawing.Size(116, 44);
            this.btnDeleteTourType.TabIndex = 7;
            this.btnDeleteTourType.Text = "Xóa";
            this.btnDeleteTourType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDeleteTourType.Textcolor = System.Drawing.Color.White;
            this.btnDeleteTourType.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // buttonPanelTour
            // 
            this.buttonPanelTour.Controls.Add(this.btnInsertTourType);
            this.buttonPanelTour.Controls.Add(this.btnDeleteTourType);
            this.buttonPanelTour.Controls.Add(this.btnUpdateTourType);
            this.buttonPanelTour.Controls.Add(this.btnClearTourType);
            this.buttonPanelTour.Location = new System.Drawing.Point(592, 146);
            this.buttonPanelTour.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonPanelTour.Name = "buttonPanelTour";
            this.buttonPanelTour.Size = new System.Drawing.Size(524, 62);
            this.buttonPanelTour.TabIndex = 8;
            // 
            // searchTourPanel
            // 
            this.searchTourPanel.Controls.Add(this.lblSearchTourType);
            this.searchTourPanel.Controls.Add(this.txtSearchTourType);
            this.searchTourPanel.Location = new System.Drawing.Point(395, 644);
            this.searchTourPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.searchTourPanel.Name = "searchTourPanel";
            this.searchTourPanel.Size = new System.Drawing.Size(309, 46);
            this.searchTourPanel.TabIndex = 9;
            // 
            // lblSearchTourType
            // 
            this.lblSearchTourType.AutoSize = true;
            this.lblSearchTourType.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchTourType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblSearchTourType.ForeColor = System.Drawing.Color.Black;
            this.lblSearchTourType.Location = new System.Drawing.Point(13, 14);
            this.lblSearchTourType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSearchTourType.Name = "lblSearchTourType";
            this.lblSearchTourType.Size = new System.Drawing.Size(72, 17);
            this.lblSearchTourType.TabIndex = 20;
            this.lblSearchTourType.Text = "Tìm kiếm";
            this.lblSearchTourType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSearchTourType
            // 
            this.txtSearchTourType.BackColor = System.Drawing.Color.White;
            this.txtSearchTourType.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.txtSearchTourType.BorderColorIdle = System.Drawing.Color.Black;
            this.txtSearchTourType.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.txtSearchTourType.BorderThickness = 1;
            this.txtSearchTourType.characterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtSearchTourType.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearchTourType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchTourType.ForeColor = System.Drawing.Color.Black;
            this.txtSearchTourType.isPassword = false;
            this.txtSearchTourType.Location = new System.Drawing.Point(96, 6);
            this.txtSearchTourType.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.txtSearchTourType.MaxLength = 32767;
            this.txtSearchTourType.Name = "txtSearchTourType";
            this.txtSearchTourType.Size = new System.Drawing.Size(197, 30);
            this.txtSearchTourType.TabIndex = 19;
            this.txtSearchTourType.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtSearchTourType.OnValueChanged += new System.EventHandler(this.txtSearchTourType_OnValueChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblTourShow);
            this.panel1.Controls.Add(this.cbTourShow);
            this.panel1.Location = new System.Drawing.Point(1108, 644);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(180, 46);
            this.panel1.TabIndex = 10;
            // 
            // lblTourShow
            // 
            this.lblTourShow.AutoSize = true;
            this.lblTourShow.BackColor = System.Drawing.Color.Transparent;
            this.lblTourShow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTourShow.ForeColor = System.Drawing.Color.Black;
            this.lblTourShow.Location = new System.Drawing.Point(9, 14);
            this.lblTourShow.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTourShow.Name = "lblTourShow";
            this.lblTourShow.Size = new System.Drawing.Size(64, 17);
            this.lblTourShow.TabIndex = 24;
            this.lblTourShow.Text = "Hiển thị";
            this.lblTourShow.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbTourShow
            // 
            this.cbTourShow.FormattingEnabled = true;
            this.cbTourShow.ItemHeight = 24;
            this.cbTourShow.Items.AddRange(new object[] {
            "5",
            "10",
            "15",
            "20",
            "25",
            "30",
            "35",
            "40",
            "45",
            "50"});
            this.cbTourShow.Location = new System.Drawing.Point(88, 4);
            this.cbTourShow.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbTourShow.Name = "cbTourShow";
            this.cbTourShow.Size = new System.Drawing.Size(80, 30);
            this.cbTourShow.TabIndex = 25;
            this.cbTourShow.UseSelectable = true;
            this.cbTourShow.SelectedIndexChanged += new System.EventHandler(this.cbTourShow_SelectedIndexChanged);
            // 
            // lblTourTypeList
            // 
            this.lblTourTypeList.AutoSize = true;
            this.lblTourTypeList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTourTypeList.Location = new System.Drawing.Point(409, 235);
            this.lblTourTypeList.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTourTypeList.Name = "lblTourTypeList";
            this.lblTourTypeList.Size = new System.Drawing.Size(180, 17);
            this.lblTourTypeList.TabIndex = 12;
            this.lblTourTypeList.Text = "Danh sách các loại tour";
            this.lblTourTypeList.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtgTourType
            // 
            this.dtgTourType.AllowUserToAddRows = false;
            this.dtgTourType.AllowUserToDeleteRows = false;
            this.dtgTourType.AllowUserToResizeRows = false;
            this.dtgTourType.AutoGenerateColumns = false;
            this.dtgTourType.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgTourType.BackgroundColor = System.Drawing.Color.White;
            this.dtgTourType.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dtgTourType.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgTourType.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgTourType.ColumnHeadersHeight = 35;
            this.dtgTourType.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idDataGridViewTextBoxColumn,
            this.tourTypeIdDataGridViewTextBoxColumn,
            this.tourTypeNameDataGridViewTextBoxColumn});
            this.dtgTourType.DataSource = this.bdsTourType;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgTourType.DefaultCellStyle = dataGridViewCellStyle2;
            this.dtgTourType.EnableHeadersVisualStyles = false;
            this.dtgTourType.Location = new System.Drawing.Point(413, 255);
            this.dtgTourType.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtgTourType.Name = "dtgTourType";
            this.dtgTourType.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgTourType.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dtgTourType.RowHeadersVisible = false;
            this.dtgTourType.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dtgTourType.RowTemplate.Height = 25;
            this.dtgTourType.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgTourType.Size = new System.Drawing.Size(863, 382);
            this.dtgTourType.TabIndex = 11;
            this.dtgTourType.CurrentCellChanged += new System.EventHandler(this.dtgTourType_CurrentCellChanged);
            // 
            // idDataGridViewTextBoxColumn
            // 
            this.idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            this.idDataGridViewTextBoxColumn.HeaderText = "Số thứ tự";
            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            this.idDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tourTypeIdDataGridViewTextBoxColumn
            // 
            this.tourTypeIdDataGridViewTextBoxColumn.DataPropertyName = "TourTypeId";
            this.tourTypeIdDataGridViewTextBoxColumn.HeaderText = "Mã loại tour";
            this.tourTypeIdDataGridViewTextBoxColumn.Name = "tourTypeIdDataGridViewTextBoxColumn";
            this.tourTypeIdDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tourTypeNameDataGridViewTextBoxColumn
            // 
            this.tourTypeNameDataGridViewTextBoxColumn.DataPropertyName = "TourTypeName";
            this.tourTypeNameDataGridViewTextBoxColumn.HeaderText = "Hình thức tour";
            this.tourTypeNameDataGridViewTextBoxColumn.Name = "tourTypeNameDataGridViewTextBoxColumn";
            this.tourTypeNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // TourTypeUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblTourTypeList);
            this.Controls.Add(this.dtgTourType);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.searchTourPanel);
            this.Controls.Add(this.buttonPanelTour);
            this.Controls.Add(this.lblTourTypeInfo);
            this.Controls.Add(this.cardTourTypeInfo);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "TourTypeUC";
            this.Size = new System.Drawing.Size(1760, 782);
            this.Load += new System.EventHandler(this.TourTypeUC_Load);
            this.cardTourTypeInfo.ResumeLayout(false);
            this.cardTourTypeInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bdsTourType)).EndInit();
            this.buttonPanelTour.ResumeLayout(false);
            this.searchTourPanel.ResumeLayout(false);
            this.searchTourPanel.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTourType)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Bunifu.Framework.UI.BunifuCards cardTourTypeInfo;
        private System.Windows.Forms.Label lblTourTypeId;
        private System.Windows.Forms.Label lblTourTypeInfo;
        private Bunifu.Framework.UI.BunifuThinButton2 btnInsertTourType;
        private Bunifu.Framework.UI.BunifuThinButton2 btnUpdateTourType;
        private Bunifu.Framework.UI.BunifuThinButton2 btnClearTourType;
        private Bunifu.Framework.UI.BunifuFlatButton btnDeleteTourType;
        private System.Windows.Forms.Panel buttonPanelTour;
        private System.Windows.Forms.Panel searchTourPanel;
        private System.Windows.Forms.Label lblSearchTourType;
        private Bunifu.Framework.UI.BunifuMetroTextbox txtSearchTourType;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTourShow;
        private MetroFramework.Controls.MetroComboBox cbTourShow;
        private System.Windows.Forms.Label lblTourTypeName;
        private System.Windows.Forms.BindingSource bdsTourType;
        private System.Windows.Forms.TextBox txtTourTypeId;
        private System.Windows.Forms.TextBox txtTourTypeName;
        private System.Windows.Forms.Label lblTourTypeList;
        private System.Windows.Forms.DataGridView dtgTourType;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tourTypeIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tourTypeNameDataGridViewTextBoxColumn;
    }
}
