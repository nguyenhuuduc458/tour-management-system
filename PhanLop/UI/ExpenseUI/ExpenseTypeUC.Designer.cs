namespace PhanLop.UI.ExpenseUI
{
    partial class ExpenseTypeUC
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExpenseTypeUC));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cardExpenseTypeInfo = new Bunifu.Framework.UI.BunifuCards();
            this.txtExpenseTypeName = new System.Windows.Forms.TextBox();
            this.txtExpenseTypeId = new System.Windows.Forms.TextBox();
            this.lblExpenseTypeName = new System.Windows.Forms.Label();
            this.lblExpenseTypeId = new System.Windows.Forms.Label();
            this.lblExpenseTypeInfo = new System.Windows.Forms.Label();
            this.btnInsertExpenseType = new Bunifu.Framework.UI.BunifuThinButton2();
            this.btnUpdateExpenseType = new Bunifu.Framework.UI.BunifuThinButton2();
            this.btnClearExpenseType = new Bunifu.Framework.UI.BunifuThinButton2();
            this.btnDeleteExpenseType = new Bunifu.Framework.UI.BunifuFlatButton();
            this.buttonPanelExpenseType = new System.Windows.Forms.Panel();
            this.searchExpenseTypePanel = new System.Windows.Forms.Panel();
            this.lblSearchExpenseType = new System.Windows.Forms.Label();
            this.txtSearchExpenseType = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.showExpenseTypePanel = new System.Windows.Forms.Panel();
            this.lblExpenseTypeShow = new System.Windows.Forms.Label();
            this.cbExpenseTypeShow = new MetroFramework.Controls.MetroComboBox();
            this.lblExpenseTypeList = new System.Windows.Forms.Label();
            this.dtgExpenseType = new System.Windows.Forms.DataGridView();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.expenseTypeIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.expenseTypeNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bdsExpenseType = new System.Windows.Forms.BindingSource(this.components);
            this.cardExpenseTypeInfo.SuspendLayout();
            this.buttonPanelExpenseType.SuspendLayout();
            this.searchExpenseTypePanel.SuspendLayout();
            this.showExpenseTypePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgExpenseType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsExpenseType)).BeginInit();
            this.SuspendLayout();
            // 
            // cardExpenseTypeInfo
            // 
            this.cardExpenseTypeInfo.BackColor = System.Drawing.Color.White;
            this.cardExpenseTypeInfo.BorderRadius = 5;
            this.cardExpenseTypeInfo.BottomSahddow = true;
            this.cardExpenseTypeInfo.color = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.cardExpenseTypeInfo.Controls.Add(this.txtExpenseTypeName);
            this.cardExpenseTypeInfo.Controls.Add(this.txtExpenseTypeId);
            this.cardExpenseTypeInfo.Controls.Add(this.lblExpenseTypeName);
            this.cardExpenseTypeInfo.Controls.Add(this.lblExpenseTypeId);
            this.cardExpenseTypeInfo.LeftSahddow = false;
            this.cardExpenseTypeInfo.Location = new System.Drawing.Point(277, 31);
            this.cardExpenseTypeInfo.Margin = new System.Windows.Forms.Padding(4);
            this.cardExpenseTypeInfo.Name = "cardExpenseTypeInfo";
            this.cardExpenseTypeInfo.RightSahddow = true;
            this.cardExpenseTypeInfo.ShadowDepth = 20;
            this.cardExpenseTypeInfo.Size = new System.Drawing.Size(863, 106);
            this.cardExpenseTypeInfo.TabIndex = 0;
            // 
            // txtExpenseTypeName
            // 
            this.txtExpenseTypeName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtExpenseTypeName.Location = new System.Drawing.Point(360, 44);
            this.txtExpenseTypeName.Margin = new System.Windows.Forms.Padding(4);
            this.txtExpenseTypeName.Name = "txtExpenseTypeName";
            this.txtExpenseTypeName.Size = new System.Drawing.Size(399, 29);
            this.txtExpenseTypeName.TabIndex = 27;
            // 
            // txtExpenseTypeId
            // 
            this.txtExpenseTypeId.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtExpenseTypeId.Location = new System.Drawing.Point(123, 44);
            this.txtExpenseTypeId.Margin = new System.Windows.Forms.Padding(4);
            this.txtExpenseTypeId.Name = "txtExpenseTypeId";
            this.txtExpenseTypeId.Size = new System.Drawing.Size(193, 29);
            this.txtExpenseTypeId.TabIndex = 26;
            // 
            // lblExpenseTypeName
            // 
            this.lblExpenseTypeName.AutoSize = true;
            this.lblExpenseTypeName.BackColor = System.Drawing.Color.Transparent;
            this.lblExpenseTypeName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblExpenseTypeName.ForeColor = System.Drawing.Color.DarkGray;
            this.lblExpenseTypeName.Location = new System.Drawing.Point(356, 25);
            this.lblExpenseTypeName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExpenseTypeName.Name = "lblExpenseTypeName";
            this.lblExpenseTypeName.Size = new System.Drawing.Size(126, 17);
            this.lblExpenseTypeName.TabIndex = 21;
            this.lblExpenseTypeName.Text = "Nội dung chi phí";
            this.lblExpenseTypeName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblExpenseTypeId
            // 
            this.lblExpenseTypeId.AutoSize = true;
            this.lblExpenseTypeId.BackColor = System.Drawing.Color.Transparent;
            this.lblExpenseTypeId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblExpenseTypeId.ForeColor = System.Drawing.Color.DarkGray;
            this.lblExpenseTypeId.Location = new System.Drawing.Point(119, 25);
            this.lblExpenseTypeId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExpenseTypeId.Name = "lblExpenseTypeId";
            this.lblExpenseTypeId.Size = new System.Drawing.Size(113, 17);
            this.lblExpenseTypeId.TabIndex = 2;
            this.lblExpenseTypeId.Text = "Mã loại chi phí";
            this.lblExpenseTypeId.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblExpenseTypeInfo
            // 
            this.lblExpenseTypeInfo.AutoSize = true;
            this.lblExpenseTypeInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblExpenseTypeInfo.Location = new System.Drawing.Point(273, 11);
            this.lblExpenseTypeInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExpenseTypeInfo.Name = "lblExpenseTypeInfo";
            this.lblExpenseTypeInfo.Size = new System.Drawing.Size(161, 17);
            this.lblExpenseTypeInfo.TabIndex = 1;
            this.lblExpenseTypeInfo.Text = "Thông tin loại chi phí";
            this.lblExpenseTypeInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnInsertExpenseType
            // 
            this.btnInsertExpenseType.ActiveBorderThickness = 1;
            this.btnInsertExpenseType.ActiveCornerRadius = 5;
            this.btnInsertExpenseType.ActiveFillColor = System.Drawing.Color.White;
            this.btnInsertExpenseType.ActiveForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnInsertExpenseType.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnInsertExpenseType.BackColor = System.Drawing.SystemColors.Control;
            this.btnInsertExpenseType.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnInsertExpenseType.BackgroundImage")));
            this.btnInsertExpenseType.ButtonText = "Thêm mới";
            this.btnInsertExpenseType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInsertExpenseType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInsertExpenseType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnInsertExpenseType.IdleBorderThickness = 1;
            this.btnInsertExpenseType.IdleCornerRadius = 5;
            this.btnInsertExpenseType.IdleFillColor = System.Drawing.Color.White;
            this.btnInsertExpenseType.IdleForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnInsertExpenseType.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnInsertExpenseType.Location = new System.Drawing.Point(8, 4);
            this.btnInsertExpenseType.Margin = new System.Windows.Forms.Padding(5);
            this.btnInsertExpenseType.Name = "btnInsertExpenseType";
            this.btnInsertExpenseType.Size = new System.Drawing.Size(116, 57);
            this.btnInsertExpenseType.TabIndex = 4;
            this.btnInsertExpenseType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnInsertExpenseType.Click += new System.EventHandler(this.btnInsertExpenseType_Click);
            // 
            // btnUpdateExpenseType
            // 
            this.btnUpdateExpenseType.ActiveBorderThickness = 1;
            this.btnUpdateExpenseType.ActiveCornerRadius = 5;
            this.btnUpdateExpenseType.ActiveFillColor = System.Drawing.Color.White;
            this.btnUpdateExpenseType.ActiveForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnUpdateExpenseType.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnUpdateExpenseType.BackColor = System.Drawing.SystemColors.Control;
            this.btnUpdateExpenseType.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnUpdateExpenseType.BackgroundImage")));
            this.btnUpdateExpenseType.ButtonText = "Sửa thông tin";
            this.btnUpdateExpenseType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateExpenseType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateExpenseType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnUpdateExpenseType.IdleBorderThickness = 1;
            this.btnUpdateExpenseType.IdleCornerRadius = 5;
            this.btnUpdateExpenseType.IdleFillColor = System.Drawing.Color.White;
            this.btnUpdateExpenseType.IdleForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnUpdateExpenseType.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnUpdateExpenseType.Location = new System.Drawing.Point(132, 4);
            this.btnUpdateExpenseType.Margin = new System.Windows.Forms.Padding(5);
            this.btnUpdateExpenseType.Name = "btnUpdateExpenseType";
            this.btnUpdateExpenseType.Size = new System.Drawing.Size(137, 57);
            this.btnUpdateExpenseType.TabIndex = 5;
            this.btnUpdateExpenseType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnUpdateExpenseType.Click += new System.EventHandler(this.btnUpdateExpenseType_Click);
            // 
            // btnClearExpenseType
            // 
            this.btnClearExpenseType.ActiveBorderThickness = 1;
            this.btnClearExpenseType.ActiveCornerRadius = 5;
            this.btnClearExpenseType.ActiveFillColor = System.Drawing.Color.White;
            this.btnClearExpenseType.ActiveForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnClearExpenseType.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnClearExpenseType.BackColor = System.Drawing.SystemColors.Control;
            this.btnClearExpenseType.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnClearExpenseType.BackgroundImage")));
            this.btnClearExpenseType.ButtonText = "Nhập lại";
            this.btnClearExpenseType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearExpenseType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearExpenseType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnClearExpenseType.IdleBorderThickness = 1;
            this.btnClearExpenseType.IdleCornerRadius = 5;
            this.btnClearExpenseType.IdleFillColor = System.Drawing.Color.White;
            this.btnClearExpenseType.IdleForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnClearExpenseType.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnClearExpenseType.Location = new System.Drawing.Point(277, 4);
            this.btnClearExpenseType.Margin = new System.Windows.Forms.Padding(5);
            this.btnClearExpenseType.Name = "btnClearExpenseType";
            this.btnClearExpenseType.Size = new System.Drawing.Size(116, 57);
            this.btnClearExpenseType.TabIndex = 6;
            this.btnClearExpenseType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClearExpenseType.Click += new System.EventHandler(this.btnClearExpenseType_Click);
            // 
            // btnDeleteExpenseType
            // 
            this.btnDeleteExpenseType.Active = false;
            this.btnDeleteExpenseType.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnDeleteExpenseType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(17)))), ((int)(((byte)(35)))));
            this.btnDeleteExpenseType.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDeleteExpenseType.BorderRadius = 5;
            this.btnDeleteExpenseType.ButtonText = "Xóa";
            this.btnDeleteExpenseType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteExpenseType.DisabledColor = System.Drawing.Color.Gray;
            this.btnDeleteExpenseType.ForeColor = System.Drawing.Color.White;
            this.btnDeleteExpenseType.Iconcolor = System.Drawing.Color.Transparent;
            this.btnDeleteExpenseType.Iconimage = null;
            this.btnDeleteExpenseType.Iconimage_right = null;
            this.btnDeleteExpenseType.Iconimage_right_Selected = null;
            this.btnDeleteExpenseType.Iconimage_Selected = null;
            this.btnDeleteExpenseType.IconMarginLeft = 0;
            this.btnDeleteExpenseType.IconMarginRight = 0;
            this.btnDeleteExpenseType.IconRightVisible = true;
            this.btnDeleteExpenseType.IconRightZoom = 0D;
            this.btnDeleteExpenseType.IconVisible = true;
            this.btnDeleteExpenseType.IconZoom = 90D;
            this.btnDeleteExpenseType.IsTab = false;
            this.btnDeleteExpenseType.Location = new System.Drawing.Point(401, 10);
            this.btnDeleteExpenseType.Margin = new System.Windows.Forms.Padding(5);
            this.btnDeleteExpenseType.Name = "btnDeleteExpenseType";
            this.btnDeleteExpenseType.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(17)))), ((int)(((byte)(35)))));
            this.btnDeleteExpenseType.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(80)))), ((int)(((byte)(92)))));
            this.btnDeleteExpenseType.OnHoverTextColor = System.Drawing.Color.White;
            this.btnDeleteExpenseType.selected = false;
            this.btnDeleteExpenseType.Size = new System.Drawing.Size(116, 44);
            this.btnDeleteExpenseType.TabIndex = 7;
            this.btnDeleteExpenseType.Text = "Xóa";
            this.btnDeleteExpenseType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDeleteExpenseType.Textcolor = System.Drawing.Color.White;
            this.btnDeleteExpenseType.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // buttonPanelExpenseType
            // 
            this.buttonPanelExpenseType.Controls.Add(this.btnInsertExpenseType);
            this.buttonPanelExpenseType.Controls.Add(this.btnDeleteExpenseType);
            this.buttonPanelExpenseType.Controls.Add(this.btnUpdateExpenseType);
            this.buttonPanelExpenseType.Controls.Add(this.btnClearExpenseType);
            this.buttonPanelExpenseType.Location = new System.Drawing.Point(456, 146);
            this.buttonPanelExpenseType.Margin = new System.Windows.Forms.Padding(4);
            this.buttonPanelExpenseType.Name = "buttonPanelExpenseType";
            this.buttonPanelExpenseType.Size = new System.Drawing.Size(524, 62);
            this.buttonPanelExpenseType.TabIndex = 8;
            // 
            // searchExpenseTypePanel
            // 
            this.searchExpenseTypePanel.Controls.Add(this.lblSearchExpenseType);
            this.searchExpenseTypePanel.Controls.Add(this.txtSearchExpenseType);
            this.searchExpenseTypePanel.Location = new System.Drawing.Point(261, 644);
            this.searchExpenseTypePanel.Margin = new System.Windows.Forms.Padding(4);
            this.searchExpenseTypePanel.Name = "searchExpenseTypePanel";
            this.searchExpenseTypePanel.Size = new System.Drawing.Size(309, 46);
            this.searchExpenseTypePanel.TabIndex = 9;
            // 
            // lblSearchExpenseType
            // 
            this.lblSearchExpenseType.AutoSize = true;
            this.lblSearchExpenseType.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchExpenseType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblSearchExpenseType.ForeColor = System.Drawing.Color.Black;
            this.lblSearchExpenseType.Location = new System.Drawing.Point(13, 14);
            this.lblSearchExpenseType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSearchExpenseType.Name = "lblSearchExpenseType";
            this.lblSearchExpenseType.Size = new System.Drawing.Size(72, 17);
            this.lblSearchExpenseType.TabIndex = 20;
            this.lblSearchExpenseType.Text = "Tìm kiếm";
            this.lblSearchExpenseType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSearchExpenseType
            // 
            this.txtSearchExpenseType.BackColor = System.Drawing.Color.White;
            this.txtSearchExpenseType.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.txtSearchExpenseType.BorderColorIdle = System.Drawing.Color.Black;
            this.txtSearchExpenseType.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.txtSearchExpenseType.BorderThickness = 1;
            this.txtSearchExpenseType.characterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtSearchExpenseType.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearchExpenseType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchExpenseType.ForeColor = System.Drawing.Color.Black;
            this.txtSearchExpenseType.isPassword = false;
            this.txtSearchExpenseType.Location = new System.Drawing.Point(96, 6);
            this.txtSearchExpenseType.Margin = new System.Windows.Forms.Padding(5);
            this.txtSearchExpenseType.MaxLength = 32767;
            this.txtSearchExpenseType.Name = "txtSearchExpenseType";
            this.txtSearchExpenseType.Size = new System.Drawing.Size(197, 30);
            this.txtSearchExpenseType.TabIndex = 19;
            this.txtSearchExpenseType.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtSearchExpenseType.OnValueChanged += new System.EventHandler(this.txtSearchExpenseType_OnValueChanged);
            // 
            // showExpenseTypePanel
            // 
            this.showExpenseTypePanel.Controls.Add(this.lblExpenseTypeShow);
            this.showExpenseTypePanel.Controls.Add(this.cbExpenseTypeShow);
            this.showExpenseTypePanel.Location = new System.Drawing.Point(972, 644);
            this.showExpenseTypePanel.Margin = new System.Windows.Forms.Padding(4);
            this.showExpenseTypePanel.Name = "showExpenseTypePanel";
            this.showExpenseTypePanel.Size = new System.Drawing.Size(180, 46);
            this.showExpenseTypePanel.TabIndex = 10;
            // 
            // lblExpenseTypeShow
            // 
            this.lblExpenseTypeShow.AutoSize = true;
            this.lblExpenseTypeShow.BackColor = System.Drawing.Color.Transparent;
            this.lblExpenseTypeShow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblExpenseTypeShow.ForeColor = System.Drawing.Color.Black;
            this.lblExpenseTypeShow.Location = new System.Drawing.Point(9, 14);
            this.lblExpenseTypeShow.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExpenseTypeShow.Name = "lblExpenseTypeShow";
            this.lblExpenseTypeShow.Size = new System.Drawing.Size(64, 17);
            this.lblExpenseTypeShow.TabIndex = 24;
            this.lblExpenseTypeShow.Text = "Hiển thị";
            this.lblExpenseTypeShow.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbExpenseTypeShow
            // 
            this.cbExpenseTypeShow.FormattingEnabled = true;
            this.cbExpenseTypeShow.ItemHeight = 24;
            this.cbExpenseTypeShow.Items.AddRange(new object[] {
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
            this.cbExpenseTypeShow.Location = new System.Drawing.Point(88, 4);
            this.cbExpenseTypeShow.Margin = new System.Windows.Forms.Padding(4);
            this.cbExpenseTypeShow.Name = "cbExpenseTypeShow";
            this.cbExpenseTypeShow.Size = new System.Drawing.Size(80, 30);
            this.cbExpenseTypeShow.TabIndex = 25;
            this.cbExpenseTypeShow.UseSelectable = true;
            this.cbExpenseTypeShow.SelectedIndexChanged += new System.EventHandler(this.cbTourShow_SelectedIndexChanged);
            // 
            // lblExpenseTypeList
            // 
            this.lblExpenseTypeList.AutoSize = true;
            this.lblExpenseTypeList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblExpenseTypeList.Location = new System.Drawing.Point(273, 235);
            this.lblExpenseTypeList.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExpenseTypeList.Name = "lblExpenseTypeList";
            this.lblExpenseTypeList.Size = new System.Drawing.Size(199, 17);
            this.lblExpenseTypeList.TabIndex = 12;
            this.lblExpenseTypeList.Text = "Danh sách các loại chi phí";
            this.lblExpenseTypeList.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtgExpenseType
            // 
            this.dtgExpenseType.AllowUserToAddRows = false;
            this.dtgExpenseType.AllowUserToDeleteRows = false;
            this.dtgExpenseType.AllowUserToResizeRows = false;
            this.dtgExpenseType.AutoGenerateColumns = false;
            this.dtgExpenseType.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgExpenseType.BackgroundColor = System.Drawing.Color.White;
            this.dtgExpenseType.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dtgExpenseType.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgExpenseType.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgExpenseType.ColumnHeadersHeight = 35;
            this.dtgExpenseType.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idDataGridViewTextBoxColumn,
            this.expenseTypeIdDataGridViewTextBoxColumn,
            this.expenseTypeNameDataGridViewTextBoxColumn});
            this.dtgExpenseType.DataSource = this.bdsExpenseType;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgExpenseType.DefaultCellStyle = dataGridViewCellStyle2;
            this.dtgExpenseType.EnableHeadersVisualStyles = false;
            this.dtgExpenseType.Location = new System.Drawing.Point(277, 255);
            this.dtgExpenseType.Margin = new System.Windows.Forms.Padding(4);
            this.dtgExpenseType.Name = "dtgExpenseType";
            this.dtgExpenseType.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgExpenseType.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dtgExpenseType.RowHeadersVisible = false;
            this.dtgExpenseType.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dtgExpenseType.RowTemplate.Height = 25;
            this.dtgExpenseType.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgExpenseType.Size = new System.Drawing.Size(863, 382);
            this.dtgExpenseType.TabIndex = 11;
            this.dtgExpenseType.CurrentCellChanged += new System.EventHandler(this.dtgExpenseType_CurrentCellChanged);
            // 
            // idDataGridViewTextBoxColumn
            // 
            this.idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            this.idDataGridViewTextBoxColumn.HeaderText = "Số thứ tự";
            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            this.idDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // expenseTypeIdDataGridViewTextBoxColumn
            // 
            this.expenseTypeIdDataGridViewTextBoxColumn.DataPropertyName = "ExpenseTypeId";
            this.expenseTypeIdDataGridViewTextBoxColumn.HeaderText = "Mã loại chi phí";
            this.expenseTypeIdDataGridViewTextBoxColumn.Name = "expenseTypeIdDataGridViewTextBoxColumn";
            this.expenseTypeIdDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // expenseTypeNameDataGridViewTextBoxColumn
            // 
            this.expenseTypeNameDataGridViewTextBoxColumn.DataPropertyName = "ExpenseTypeName";
            this.expenseTypeNameDataGridViewTextBoxColumn.HeaderText = "Nội dung chi phí";
            this.expenseTypeNameDataGridViewTextBoxColumn.Name = "expenseTypeNameDataGridViewTextBoxColumn";
            this.expenseTypeNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // bdsExpenseType
            // 
            this.bdsExpenseType.DataSource = typeof(DTO.ExpenseType);
            // 
            // ExpenseTypeUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblExpenseTypeList);
            this.Controls.Add(this.dtgExpenseType);
            this.Controls.Add(this.showExpenseTypePanel);
            this.Controls.Add(this.searchExpenseTypePanel);
            this.Controls.Add(this.buttonPanelExpenseType);
            this.Controls.Add(this.lblExpenseTypeInfo);
            this.Controls.Add(this.cardExpenseTypeInfo);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ExpenseTypeUC";
            this.Size = new System.Drawing.Size(1276, 782);
            this.Load += new System.EventHandler(this.ExpenseTypeUC_Load);
            this.cardExpenseTypeInfo.ResumeLayout(false);
            this.cardExpenseTypeInfo.PerformLayout();
            this.buttonPanelExpenseType.ResumeLayout(false);
            this.searchExpenseTypePanel.ResumeLayout(false);
            this.searchExpenseTypePanel.PerformLayout();
            this.showExpenseTypePanel.ResumeLayout(false);
            this.showExpenseTypePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgExpenseType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsExpenseType)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Bunifu.Framework.UI.BunifuCards cardExpenseTypeInfo;
        private System.Windows.Forms.Label lblExpenseTypeId;
        private System.Windows.Forms.Label lblExpenseTypeInfo;
        private Bunifu.Framework.UI.BunifuThinButton2 btnInsertExpenseType;
        private Bunifu.Framework.UI.BunifuThinButton2 btnUpdateExpenseType;
        private Bunifu.Framework.UI.BunifuThinButton2 btnClearExpenseType;
        private Bunifu.Framework.UI.BunifuFlatButton btnDeleteExpenseType;
        private System.Windows.Forms.Panel buttonPanelExpenseType;
        private System.Windows.Forms.Panel searchExpenseTypePanel;
        private System.Windows.Forms.Label lblSearchExpenseType;
        private Bunifu.Framework.UI.BunifuMetroTextbox txtSearchExpenseType;
        private System.Windows.Forms.Panel showExpenseTypePanel;
        private System.Windows.Forms.Label lblExpenseTypeShow;
        private MetroFramework.Controls.MetroComboBox cbExpenseTypeShow;
        private System.Windows.Forms.Label lblExpenseTypeName;
        private System.Windows.Forms.TextBox txtExpenseTypeId;
        private System.Windows.Forms.TextBox txtExpenseTypeName;
        private System.Windows.Forms.Label lblExpenseTypeList;
        private System.Windows.Forms.DataGridView dtgExpenseType;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn expenseTypeIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn expenseTypeNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource bdsExpenseType;
    }
}
