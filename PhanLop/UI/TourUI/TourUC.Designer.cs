//namespace PhanLop.UI.TourUI
//{
//    partial class TourUC
//    {
//        /// <summary> 
//        /// Required designer variable.
//        /// </summary>
//        private System.ComponentModel.IContainer components = null;

//        /// <summary> 
//        /// Clean up any resources being used.
//        /// </summary>
//        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//            {
//                components.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        #region Component Designer generated code

//        /// <summary> 
//        /// Required method for Designer support - do not modify 
//        /// the contents of this method with the code editor.
//        /// </summary>
//        private void InitializeComponent()
//        {
//            this.components = new System.ComponentModel.Container();
//            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
//            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
//            this.cardTourInfo = new Bunifu.Framework.UI.BunifuCards();
//            this.lblEndDate = new System.Windows.Forms.Label();
//            this.bunifuDatepicker1 = new Bunifu.Framework.UI.BunifuDatepicker();
//            this.dtpStartDate = new Bunifu.Framework.UI.BunifuDatepicker();
//            this.lblStartDate = new System.Windows.Forms.Label();
//            this.lblTourDes = new System.Windows.Forms.Label();
//            this.txtTourDes = new Bunifu.Framework.UI.BunifuMetroTextbox();
//            this.txtTourDep = new Bunifu.Framework.UI.BunifuMetroTextbox();
//            this.lblTourDep = new System.Windows.Forms.Label();
//            this.lblTourType = new System.Windows.Forms.Label();
//            this.txtTourType = new Bunifu.Framework.UI.BunifuMetroTextbox();
//            this.bunifuMetroTextbox1 = new Bunifu.Framework.UI.BunifuMetroTextbox();
//            this.lblTourFeature = new System.Windows.Forms.Label();
//            this.txtTourName = new Bunifu.Framework.UI.BunifuMetroTextbox();
//            this.txtTourId = new Bunifu.Framework.UI.BunifuMetroTextbox();
//            this.lblTourName = new System.Windows.Forms.Label();
//            this.lblTourId = new System.Windows.Forms.Label();
//            this.lblTourInfo = new System.Windows.Forms.Label();
//            this.dtgTour = new System.Windows.Forms.DataGridView();
//            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.tourIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.tourNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.tourFeatureDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.tourDepDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.tourDesDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.startDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.endDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.tourTypeIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.bdsTour = new System.Windows.Forms.BindingSource(this.components);
//            this.lblTourList = new System.Windows.Forms.Label();
//            this.cardTourInfo.SuspendLayout();
//            ((System.ComponentModel.ISupportInitialize)(this.dtgTour)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.bdsTour)).BeginInit();
//            this.SuspendLayout();
//            // 
//            // cardTourInfo
//            // 
//            this.cardTourInfo.BackColor = System.Drawing.Color.White;
//            this.cardTourInfo.BorderRadius = 5;
//            this.cardTourInfo.BottomSahddow = true;
//            this.cardTourInfo.color = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
//            this.cardTourInfo.Controls.Add(this.lblEndDate);
//            this.cardTourInfo.Controls.Add(this.bunifuDatepicker1);
//            this.cardTourInfo.Controls.Add(this.dtpStartDate);
//            this.cardTourInfo.Controls.Add(this.lblStartDate);
//            this.cardTourInfo.Controls.Add(this.lblTourDes);
//            this.cardTourInfo.Controls.Add(this.txtTourDes);
//            this.cardTourInfo.Controls.Add(this.txtTourDep);
//            this.cardTourInfo.Controls.Add(this.lblTourDep);
//            this.cardTourInfo.Controls.Add(this.lblTourType);
//            this.cardTourInfo.Controls.Add(this.txtTourType);
//            this.cardTourInfo.Controls.Add(this.bunifuMetroTextbox1);
//            this.cardTourInfo.Controls.Add(this.lblTourFeature);
//            this.cardTourInfo.Controls.Add(this.txtTourName);
//            this.cardTourInfo.Controls.Add(this.txtTourId);
//            this.cardTourInfo.Controls.Add(this.lblTourName);
//            this.cardTourInfo.Controls.Add(this.lblTourId);
//            this.cardTourInfo.LeftSahddow = false;
//            this.cardTourInfo.Location = new System.Drawing.Point(14, 25);
//            this.cardTourInfo.Name = "cardTourInfo";
//            this.cardTourInfo.RightSahddow = true;
//            this.cardTourInfo.ShadowDepth = 20;
//            this.cardTourInfo.Size = new System.Drawing.Size(351, 254);
//            this.cardTourInfo.TabIndex = 0;
//            // 
//            // lblEndDate
//            // 
//            this.lblEndDate.AutoSize = true;
//            this.lblEndDate.BackColor = System.Drawing.Color.Transparent;
//            this.lblEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
//            this.lblEndDate.ForeColor = System.Drawing.Color.DarkGray;
//            this.lblEndDate.Location = new System.Drawing.Point(166, 196);
//            this.lblEndDate.Name = "lblEndDate";
//            this.lblEndDate.Size = new System.Drawing.Size(87, 13);
//            this.lblEndDate.TabIndex = 16;
//            this.lblEndDate.Text = "Ngày kết thúc";
//            this.lblEndDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            // 
//            // bunifuDatepicker1
//            // 
//            this.bunifuDatepicker1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
//            this.bunifuDatepicker1.BorderRadius = 0;
//            this.bunifuDatepicker1.ForeColor = System.Drawing.Color.White;
//            this.bunifuDatepicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
//            this.bunifuDatepicker1.FormatCustom = "dd-MM-yyyy";
//            this.bunifuDatepicker1.Location = new System.Drawing.Point(169, 212);
//            this.bunifuDatepicker1.Name = "bunifuDatepicker1";
//            this.bunifuDatepicker1.Size = new System.Drawing.Size(157, 26);
//            this.bunifuDatepicker1.TabIndex = 15;
//            this.bunifuDatepicker1.Value = new System.DateTime(2020, 9, 23, 21, 28, 5, 440);
//            // 
//            // dtpStartDate
//            // 
//            this.dtpStartDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
//            this.dtpStartDate.BorderRadius = 0;
//            this.dtpStartDate.ForeColor = System.Drawing.Color.White;
//            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
//            this.dtpStartDate.FormatCustom = "dd-MM-yyyy";
//            this.dtpStartDate.Location = new System.Drawing.Point(6, 212);
//            this.dtpStartDate.Name = "dtpStartDate";
//            this.dtpStartDate.Size = new System.Drawing.Size(157, 26);
//            this.dtpStartDate.TabIndex = 2;
//            this.dtpStartDate.Value = new System.DateTime(2020, 9, 23, 21, 28, 5, 440);
//            // 
//            // lblStartDate
//            // 
//            this.lblStartDate.AutoSize = true;
//            this.lblStartDate.BackColor = System.Drawing.Color.Transparent;
//            this.lblStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
//            this.lblStartDate.ForeColor = System.Drawing.Color.DarkGray;
//            this.lblStartDate.Location = new System.Drawing.Point(3, 196);
//            this.lblStartDate.Name = "lblStartDate";
//            this.lblStartDate.Size = new System.Drawing.Size(84, 13);
//            this.lblStartDate.TabIndex = 14;
//            this.lblStartDate.Text = "Ngày bắt đầu";
//            this.lblStartDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            // 
//            // lblTourDes
//            // 
//            this.lblTourDes.AutoSize = true;
//            this.lblTourDes.BackColor = System.Drawing.Color.Transparent;
//            this.lblTourDes.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
//            this.lblTourDes.ForeColor = System.Drawing.Color.DarkGray;
//            this.lblTourDes.Location = new System.Drawing.Point(135, 151);
//            this.lblTourDes.Name = "lblTourDes";
//            this.lblTourDes.Size = new System.Drawing.Size(61, 13);
//            this.lblTourDes.TabIndex = 13;
//            this.lblTourDes.Text = "Điểm đến";
//            this.lblTourDes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            // 
//            // txtTourDes
//            // 
//            this.txtTourDes.BorderColorFocused = System.Drawing.Color.Blue;
//            this.txtTourDes.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
//            this.txtTourDes.BorderColorMouseHover = System.Drawing.Color.Blue;
//            this.txtTourDes.BorderThickness = 1;
//            this.txtTourDes.characterCasing = System.Windows.Forms.CharacterCasing.Normal;
//            this.txtTourDes.Cursor = System.Windows.Forms.Cursors.IBeam;
//            this.txtTourDes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.txtTourDes.ForeColor = System.Drawing.Color.Black;
//            this.txtTourDes.isPassword = false;
//            this.txtTourDes.Location = new System.Drawing.Point(138, 168);
//            this.txtTourDes.Margin = new System.Windows.Forms.Padding(4);
//            this.txtTourDes.MaxLength = 32767;
//            this.txtTourDes.Name = "txtTourDes";
//            this.txtTourDes.Size = new System.Drawing.Size(124, 24);
//            this.txtTourDes.TabIndex = 12;
//            this.txtTourDes.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
//            // 
//            // txtTourDep
//            // 
//            this.txtTourDep.BorderColorFocused = System.Drawing.Color.Blue;
//            this.txtTourDep.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
//            this.txtTourDep.BorderColorMouseHover = System.Drawing.Color.Blue;
//            this.txtTourDep.BorderThickness = 1;
//            this.txtTourDep.characterCasing = System.Windows.Forms.CharacterCasing.Normal;
//            this.txtTourDep.Cursor = System.Windows.Forms.Cursors.IBeam;
//            this.txtTourDep.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.txtTourDep.ForeColor = System.Drawing.Color.Black;
//            this.txtTourDep.isPassword = false;
//            this.txtTourDep.Location = new System.Drawing.Point(6, 168);
//            this.txtTourDep.Margin = new System.Windows.Forms.Padding(4);
//            this.txtTourDep.MaxLength = 32767;
//            this.txtTourDep.Name = "txtTourDep";
//            this.txtTourDep.Size = new System.Drawing.Size(124, 24);
//            this.txtTourDep.TabIndex = 11;
//            this.txtTourDep.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
//            // 
//            // lblTourDep
//            // 
//            this.lblTourDep.AutoSize = true;
//            this.lblTourDep.BackColor = System.Drawing.Color.Transparent;
//            this.lblTourDep.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
//            this.lblTourDep.ForeColor = System.Drawing.Color.DarkGray;
//            this.lblTourDep.Location = new System.Drawing.Point(3, 151);
//            this.lblTourDep.Name = "lblTourDep";
//            this.lblTourDep.Size = new System.Drawing.Size(64, 13);
//            this.lblTourDep.TabIndex = 10;
//            this.lblTourDep.Text = "Khởi hành";
//            this.lblTourDep.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            // 
//            // lblTourType
//            // 
//            this.lblTourType.AutoSize = true;
//            this.lblTourType.BackColor = System.Drawing.Color.Transparent;
//            this.lblTourType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
//            this.lblTourType.ForeColor = System.Drawing.Color.DarkGray;
//            this.lblTourType.Location = new System.Drawing.Point(135, 16);
//            this.lblTourType.Name = "lblTourType";
//            this.lblTourType.Size = new System.Drawing.Size(74, 13);
//            this.lblTourType.TabIndex = 9;
//            this.lblTourType.Text = "Mã loại tour";
//            this.lblTourType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            // 
//            // txtTourType
//            // 
//            this.txtTourType.BorderColorFocused = System.Drawing.Color.Blue;
//            this.txtTourType.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
//            this.txtTourType.BorderColorMouseHover = System.Drawing.Color.Blue;
//            this.txtTourType.BorderThickness = 1;
//            this.txtTourType.characterCasing = System.Windows.Forms.CharacterCasing.Normal;
//            this.txtTourType.Cursor = System.Windows.Forms.Cursors.IBeam;
//            this.txtTourType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.txtTourType.ForeColor = System.Drawing.Color.Black;
//            this.txtTourType.isPassword = false;
//            this.txtTourType.Location = new System.Drawing.Point(138, 33);
//            this.txtTourType.Margin = new System.Windows.Forms.Padding(4);
//            this.txtTourType.MaxLength = 32767;
//            this.txtTourType.Name = "txtTourType";
//            this.txtTourType.Size = new System.Drawing.Size(124, 24);
//            this.txtTourType.TabIndex = 8;
//            this.txtTourType.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
//            // 
//            // bunifuMetroTextbox1
//            // 
//            this.bunifuMetroTextbox1.BorderColorFocused = System.Drawing.Color.Blue;
//            this.bunifuMetroTextbox1.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
//            this.bunifuMetroTextbox1.BorderColorMouseHover = System.Drawing.Color.Blue;
//            this.bunifuMetroTextbox1.BorderThickness = 1;
//            this.bunifuMetroTextbox1.characterCasing = System.Windows.Forms.CharacterCasing.Normal;
//            this.bunifuMetroTextbox1.Cursor = System.Windows.Forms.Cursors.IBeam;
//            this.bunifuMetroTextbox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.bunifuMetroTextbox1.ForeColor = System.Drawing.Color.Black;
//            this.bunifuMetroTextbox1.isPassword = false;
//            this.bunifuMetroTextbox1.Location = new System.Drawing.Point(6, 123);
//            this.bunifuMetroTextbox1.Margin = new System.Windows.Forms.Padding(4);
//            this.bunifuMetroTextbox1.MaxLength = 32767;
//            this.bunifuMetroTextbox1.Name = "bunifuMetroTextbox1";
//            this.bunifuMetroTextbox1.Size = new System.Drawing.Size(124, 24);
//            this.bunifuMetroTextbox1.TabIndex = 7;
//            this.bunifuMetroTextbox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
//            // 
//            // lblTourFeature
//            // 
//            this.lblTourFeature.AutoSize = true;
//            this.lblTourFeature.BackColor = System.Drawing.Color.Transparent;
//            this.lblTourFeature.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
//            this.lblTourFeature.ForeColor = System.Drawing.Color.DarkGray;
//            this.lblTourFeature.Location = new System.Drawing.Point(3, 106);
//            this.lblTourFeature.Name = "lblTourFeature";
//            this.lblTourFeature.Size = new System.Drawing.Size(61, 13);
//            this.lblTourFeature.TabIndex = 6;
//            this.lblTourFeature.Text = "Đặc điểm";
//            this.lblTourFeature.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            // 
//            // txtTourName
//            // 
//            this.txtTourName.BorderColorFocused = System.Drawing.Color.Blue;
//            this.txtTourName.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
//            this.txtTourName.BorderColorMouseHover = System.Drawing.Color.Blue;
//            this.txtTourName.BorderThickness = 1;
//            this.txtTourName.characterCasing = System.Windows.Forms.CharacterCasing.Normal;
//            this.txtTourName.Cursor = System.Windows.Forms.Cursors.IBeam;
//            this.txtTourName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.txtTourName.ForeColor = System.Drawing.Color.Black;
//            this.txtTourName.isPassword = false;
//            this.txtTourName.Location = new System.Drawing.Point(6, 78);
//            this.txtTourName.Margin = new System.Windows.Forms.Padding(4);
//            this.txtTourName.MaxLength = 32767;
//            this.txtTourName.Name = "txtTourName";
//            this.txtTourName.Size = new System.Drawing.Size(124, 24);
//            this.txtTourName.TabIndex = 5;
//            this.txtTourName.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
//            // 
//            // txtTourId
//            // 
//            this.txtTourId.BorderColorFocused = System.Drawing.Color.Blue;
//            this.txtTourId.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
//            this.txtTourId.BorderColorMouseHover = System.Drawing.Color.Blue;
//            this.txtTourId.BorderThickness = 1;
//            this.txtTourId.characterCasing = System.Windows.Forms.CharacterCasing.Normal;
//            this.txtTourId.Cursor = System.Windows.Forms.Cursors.IBeam;
//            this.txtTourId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.txtTourId.ForeColor = System.Drawing.Color.Black;
//            this.txtTourId.isPassword = false;
//            this.txtTourId.Location = new System.Drawing.Point(6, 33);
//            this.txtTourId.Margin = new System.Windows.Forms.Padding(4);
//            this.txtTourId.MaxLength = 32767;
//            this.txtTourId.Name = "txtTourId";
//            this.txtTourId.Size = new System.Drawing.Size(124, 24);
//            this.txtTourId.TabIndex = 2;
//            this.txtTourId.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
//            // 
//            // lblTourName
//            // 
//            this.lblTourName.AutoSize = true;
//            this.lblTourName.BackColor = System.Drawing.Color.Transparent;
//            this.lblTourName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
//            this.lblTourName.ForeColor = System.Drawing.Color.DarkGray;
//            this.lblTourName.Location = new System.Drawing.Point(3, 61);
//            this.lblTourName.Name = "lblTourName";
//            this.lblTourName.Size = new System.Drawing.Size(55, 13);
//            this.lblTourName.TabIndex = 4;
//            this.lblTourName.Text = "Tên tour";
//            this.lblTourName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            // 
//            // lblTourId
//            // 
//            this.lblTourId.AutoSize = true;
//            this.lblTourId.BackColor = System.Drawing.Color.Transparent;
//            this.lblTourId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
//            this.lblTourId.ForeColor = System.Drawing.Color.DarkGray;
//            this.lblTourId.Location = new System.Drawing.Point(3, 16);
//            this.lblTourId.Name = "lblTourId";
//            this.lblTourId.Size = new System.Drawing.Size(50, 13);
//            this.lblTourId.TabIndex = 2;
//            this.lblTourId.Text = "Mã tour";
//            this.lblTourId.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            // 
//            // lblTourInfo
//            // 
//            this.lblTourInfo.AutoSize = true;
//            this.lblTourInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
//            this.lblTourInfo.Location = new System.Drawing.Point(11, 9);
//            this.lblTourInfo.Name = "lblTourInfo";
//            this.lblTourInfo.Size = new System.Drawing.Size(87, 13);
//            this.lblTourInfo.TabIndex = 1;
//            this.lblTourInfo.Text = "Thông tin tour";
//            this.lblTourInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            // 
//            // dtgTour
//            // 
//            this.dtgTour.AllowUserToAddRows = false;
//            this.dtgTour.AllowUserToDeleteRows = false;
//            this.dtgTour.AllowUserToOrderColumns = true;
//            this.dtgTour.AllowUserToResizeRows = false;
//            this.dtgTour.AutoGenerateColumns = false;
//            this.dtgTour.BackgroundColor = System.Drawing.Color.White;
//            this.dtgTour.BorderStyle = System.Windows.Forms.BorderStyle.None;
//            this.dtgTour.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
//            this.dtgTour.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
//            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
//            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
//            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
//            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
//            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
//            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
//            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
//            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
//            this.dtgTour.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
//            this.dtgTour.ColumnHeadersHeight = 35;
//            this.dtgTour.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
//            this.dtgTour.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
//            this.idDataGridViewTextBoxColumn,
//            this.tourIdDataGridViewTextBoxColumn,
//            this.tourNameDataGridViewTextBoxColumn,
//            this.tourFeatureDataGridViewTextBoxColumn,
//            this.tourDepDataGridViewTextBoxColumn,
//            this.tourDesDataGridViewTextBoxColumn,
//            this.startDateDataGridViewTextBoxColumn,
//            this.endDateDataGridViewTextBoxColumn,
//            this.tourTypeIdDataGridViewTextBoxColumn});
//            this.dtgTour.DataSource = this.bdsTour;
//            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
//            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
//            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
//            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
//            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.DarkGray;
//            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
//            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
//            this.dtgTour.DefaultCellStyle = dataGridViewCellStyle2;
//            this.dtgTour.EnableHeadersVisualStyles = false;
//            this.dtgTour.Location = new System.Drawing.Point(383, 25);
//            this.dtgTour.Name = "dtgTour";
//            this.dtgTour.RowHeadersVisible = false;
//            this.dtgTour.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
//            this.dtgTour.RowTemplate.Height = 25;
//            this.dtgTour.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
//            this.dtgTour.Size = new System.Drawing.Size(414, 310);
//            this.dtgTour.TabIndex = 2;
//            // 
//            // idDataGridViewTextBoxColumn
//            // 
//            this.idDataGridViewTextBoxColumn.DataPropertyName = "Id";
//            this.idDataGridViewTextBoxColumn.HeaderText = "STT";
//            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
//            this.idDataGridViewTextBoxColumn.Width = 50;
//            // 
//            // tourIdDataGridViewTextBoxColumn
//            // 
//            this.tourIdDataGridViewTextBoxColumn.DataPropertyName = "TourId";
//            this.tourIdDataGridViewTextBoxColumn.HeaderText = "Mã tour";
//            this.tourIdDataGridViewTextBoxColumn.Name = "tourIdDataGridViewTextBoxColumn";
//            // 
//            // tourNameDataGridViewTextBoxColumn
//            // 
//            this.tourNameDataGridViewTextBoxColumn.DataPropertyName = "TourName";
//            this.tourNameDataGridViewTextBoxColumn.HeaderText = "Tên tour";
//            this.tourNameDataGridViewTextBoxColumn.Name = "tourNameDataGridViewTextBoxColumn";
//            // 
//            // tourFeatureDataGridViewTextBoxColumn
//            // 
//            this.tourFeatureDataGridViewTextBoxColumn.DataPropertyName = "TourFeature";
//            this.tourFeatureDataGridViewTextBoxColumn.HeaderText = "Đặc điểm";
//            this.tourFeatureDataGridViewTextBoxColumn.Name = "tourFeatureDataGridViewTextBoxColumn";
//            // 
//            // tourDepDataGridViewTextBoxColumn
//            // 
//            this.tourDepDataGridViewTextBoxColumn.DataPropertyName = "TourDep";
//            this.tourDepDataGridViewTextBoxColumn.HeaderText = "Khởi hành";
//            this.tourDepDataGridViewTextBoxColumn.Name = "tourDepDataGridViewTextBoxColumn";
//            // 
//            // tourDesDataGridViewTextBoxColumn
//            // 
//            this.tourDesDataGridViewTextBoxColumn.DataPropertyName = "TourDes";
//            this.tourDesDataGridViewTextBoxColumn.HeaderText = "Điểm đến";
//            this.tourDesDataGridViewTextBoxColumn.Name = "tourDesDataGridViewTextBoxColumn";
//            // 
//            // startDateDataGridViewTextBoxColumn
//            // 
//            this.startDateDataGridViewTextBoxColumn.DataPropertyName = "StartDate";
//            this.startDateDataGridViewTextBoxColumn.HeaderText = "Ngày bắt đầu";
//            this.startDateDataGridViewTextBoxColumn.Name = "startDateDataGridViewTextBoxColumn";
//            // 
//            // endDateDataGridViewTextBoxColumn
//            // 
//            this.endDateDataGridViewTextBoxColumn.DataPropertyName = "EndDate";
//            this.endDateDataGridViewTextBoxColumn.HeaderText = "Ngày kết thúc";
//            this.endDateDataGridViewTextBoxColumn.Name = "endDateDataGridViewTextBoxColumn";
//            // 
//            // tourTypeIdDataGridViewTextBoxColumn
//            // 
//            this.tourTypeIdDataGridViewTextBoxColumn.DataPropertyName = "TourTypeId";
//            this.tourTypeIdDataGridViewTextBoxColumn.HeaderText = "Mã loại tour";
//            this.tourTypeIdDataGridViewTextBoxColumn.Name = "tourTypeIdDataGridViewTextBoxColumn";
//            // 
//            // bdsTour
//            // 
//            this.bdsTour.DataSource = typeof(DTO.Tour);
//            // 
//            // lblTourList
//            // 
//            this.lblTourList.AutoSize = true;
//            this.lblTourList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
//            this.lblTourList.Location = new System.Drawing.Point(380, 9);
//            this.lblTourList.Name = "lblTourList";
//            this.lblTourList.Size = new System.Drawing.Size(119, 13);
//            this.lblTourList.TabIndex = 3;
//            this.lblTourList.Text = "Danh sách các tour";
//            this.lblTourList.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            // 
//            // TourUC
//            // 
//            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.Controls.Add(this.lblTourList);
//            this.Controls.Add(this.dtgTour);
//            this.Controls.Add(this.lblTourInfo);
//            this.Controls.Add(this.cardTourInfo);
//            this.Name = "TourUC";
//            this.Size = new System.Drawing.Size(817, 357);
//            this.cardTourInfo.ResumeLayout(false);
//            this.cardTourInfo.PerformLayout();
//            ((System.ComponentModel.ISupportInitialize)(this.dtgTour)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.bdsTour)).EndInit();
//            this.ResumeLayout(false);
//            this.PerformLayout();

//        }

//        #endregion

//        private Bunifu.Framework.UI.BunifuCards cardTourInfo;
//        private System.Windows.Forms.Label lblTourId;
//        private System.Windows.Forms.Label lblTourInfo;
//        private System.Windows.Forms.Label lblEndDate;
//        private Bunifu.Framework.UI.BunifuDatepicker bunifuDatepicker1;
//        private Bunifu.Framework.UI.BunifuDatepicker dtpStartDate;
//        private System.Windows.Forms.Label lblStartDate;
//        private System.Windows.Forms.Label lblTourDes;
//        private Bunifu.Framework.UI.BunifuMetroTextbox txtTourDes;
//        private Bunifu.Framework.UI.BunifuMetroTextbox txtTourDep;
//        private System.Windows.Forms.Label lblTourDep;
//        private System.Windows.Forms.Label lblTourType;
//        private Bunifu.Framework.UI.BunifuMetroTextbox txtTourType;
//        private Bunifu.Framework.UI.BunifuMetroTextbox bunifuMetroTextbox1;
//        private System.Windows.Forms.Label lblTourFeature;
//        private Bunifu.Framework.UI.BunifuMetroTextbox txtTourName;
//        private Bunifu.Framework.UI.BunifuMetroTextbox txtTourId;
//        private System.Windows.Forms.Label lblTourName;
//        private System.Windows.Forms.DataGridView dtgTour;
//        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
//        private System.Windows.Forms.DataGridViewTextBoxColumn tourIdDataGridViewTextBoxColumn;
//        private System.Windows.Forms.DataGridViewTextBoxColumn tourNameDataGridViewTextBoxColumn;
//        private System.Windows.Forms.DataGridViewTextBoxColumn tourFeatureDataGridViewTextBoxColumn;
//        private System.Windows.Forms.DataGridViewTextBoxColumn tourDepDataGridViewTextBoxColumn;
//        private System.Windows.Forms.DataGridViewTextBoxColumn tourDesDataGridViewTextBoxColumn;
//        private System.Windows.Forms.DataGridViewTextBoxColumn startDateDataGridViewTextBoxColumn;
//        private System.Windows.Forms.DataGridViewTextBoxColumn endDateDataGridViewTextBoxColumn;
//        private System.Windows.Forms.DataGridViewTextBoxColumn tourTypeIdDataGridViewTextBoxColumn;
//        private System.Windows.Forms.BindingSource bdsTour;
//        private System.Windows.Forms.Label lblTourList;
//    }
//}
