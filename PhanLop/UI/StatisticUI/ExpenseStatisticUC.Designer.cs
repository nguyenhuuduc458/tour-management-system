namespace PhanLop.UI.StatisticUI
{
    partial class ExpenseStatisticUC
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExpenseStatisticUC));
            this.lblGITExpenseStatistic = new System.Windows.Forms.Label();
            this.dtgGITTotalExpense = new System.Windows.Forms.DataGridView();
            this.gITNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GITIdString = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gITIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.expenseValueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bdsGITExpense = new System.Windows.Forms.BindingSource(this.components);
            this.searchGITExpensePanel = new System.Windows.Forms.Panel();
            this.txtSearchGITExpense = new System.Windows.Forms.TextBox();
            this.lblSearchGITExpense = new System.Windows.Forms.Label();
            this.dtgGITExpenseDetail = new System.Windows.Forms.DataGridView();
            this.expenseTypeNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.expenseTypeIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.valueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bdsGITExpenseDetail = new System.Windows.Forms.BindingSource(this.components);
            this.searchGITExpenseDetailPanel = new System.Windows.Forms.Panel();
            this.txtSearchGITExpenseDetail = new System.Windows.Forms.TextBox();
            this.lblSearchGITExpenseDetail = new System.Windows.Forms.Label();
            this.lblGITExpenseDetail = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFrom = new System.Windows.Forms.Label();
            this.cbExpenseType = new System.Windows.Forms.ComboBox();
            this.bdsExpenseType = new System.Windows.Forms.BindingSource(this.components);
            this.lblExpenseType = new System.Windows.Forms.Label();
            this.btnStatistic = new Bunifu.Framework.UI.BunifuThinButton2();
            ((System.ComponentModel.ISupportInitialize)(this.dtgGITTotalExpense)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsGITExpense)).BeginInit();
            this.searchGITExpensePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgGITExpenseDetail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsGITExpenseDetail)).BeginInit();
            this.searchGITExpenseDetailPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bdsExpenseType)).BeginInit();
            this.SuspendLayout();
            // 
            // lblGITExpenseStatistic
            // 
            this.lblGITExpenseStatistic.AutoSize = true;
            this.lblGITExpenseStatistic.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblGITExpenseStatistic.Location = new System.Drawing.Point(4, 17);
            this.lblGITExpenseStatistic.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGITExpenseStatistic.Name = "lblGITExpenseStatistic";
            this.lblGITExpenseStatistic.Size = new System.Drawing.Size(330, 17);
            this.lblGITExpenseStatistic.TabIndex = 22;
            this.lblGITExpenseStatistic.Text = "Danh sách tổng chi phí của mỗi đoàn du lịch";
            this.lblGITExpenseStatistic.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtgGITTotalExpense
            // 
            this.dtgGITTotalExpense.AllowUserToAddRows = false;
            this.dtgGITTotalExpense.AllowUserToDeleteRows = false;
            this.dtgGITTotalExpense.AllowUserToResizeRows = false;
            this.dtgGITTotalExpense.AutoGenerateColumns = false;
            this.dtgGITTotalExpense.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgGITTotalExpense.BackgroundColor = System.Drawing.Color.White;
            this.dtgGITTotalExpense.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dtgGITTotalExpense.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.NullValue = null;
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgGITTotalExpense.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgGITTotalExpense.ColumnHeadersHeight = 35;
            this.dtgGITTotalExpense.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.gITNameDataGridViewTextBoxColumn,
            this.GITIdString,
            this.gITIdDataGridViewTextBoxColumn,
            this.expenseValueDataGridViewTextBoxColumn});
            this.dtgGITTotalExpense.DataSource = this.bdsGITExpense;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.Format = "N2";
            dataGridViewCellStyle2.NullValue = null;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgGITTotalExpense.DefaultCellStyle = dataGridViewCellStyle2;
            this.dtgGITTotalExpense.EnableHeadersVisualStyles = false;
            this.dtgGITTotalExpense.Location = new System.Drawing.Point(8, 50);
            this.dtgGITTotalExpense.Margin = new System.Windows.Forms.Padding(4);
            this.dtgGITTotalExpense.Name = "dtgGITTotalExpense";
            this.dtgGITTotalExpense.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgGITTotalExpense.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dtgGITTotalExpense.RowHeadersVisible = false;
            this.dtgGITTotalExpense.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dtgGITTotalExpense.RowTemplate.Height = 25;
            this.dtgGITTotalExpense.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgGITTotalExpense.Size = new System.Drawing.Size(891, 372);
            this.dtgGITTotalExpense.TabIndex = 24;
            this.dtgGITTotalExpense.CurrentCellChanged += new System.EventHandler(this.dtgGITTotalExpense_CurrentCellChanged);
            // 
            // gITNameDataGridViewTextBoxColumn
            // 
            this.gITNameDataGridViewTextBoxColumn.DataPropertyName = "GITName";
            this.gITNameDataGridViewTextBoxColumn.HeaderText = "Tên đoàn du lịch";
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
            // gITIdDataGridViewTextBoxColumn
            // 
            this.gITIdDataGridViewTextBoxColumn.DataPropertyName = "GITId";
            this.gITIdDataGridViewTextBoxColumn.HeaderText = "GITId";
            this.gITIdDataGridViewTextBoxColumn.Name = "gITIdDataGridViewTextBoxColumn";
            this.gITIdDataGridViewTextBoxColumn.ReadOnly = true;
            this.gITIdDataGridViewTextBoxColumn.Visible = false;
            // 
            // expenseValueDataGridViewTextBoxColumn
            // 
            this.expenseValueDataGridViewTextBoxColumn.DataPropertyName = "ExpenseValue";
            this.expenseValueDataGridViewTextBoxColumn.HeaderText = "Chi phí";
            this.expenseValueDataGridViewTextBoxColumn.Name = "expenseValueDataGridViewTextBoxColumn";
            this.expenseValueDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // bdsGITExpense
            // 
            this.bdsGITExpense.DataSource = typeof(DTO.Models.Statistical.ExpenseStatisticalModel);
            // 
            // searchGITExpensePanel
            // 
            this.searchGITExpensePanel.Controls.Add(this.txtSearchGITExpense);
            this.searchGITExpensePanel.Controls.Add(this.lblSearchGITExpense);
            this.searchGITExpensePanel.Location = new System.Drawing.Point(0, 430);
            this.searchGITExpensePanel.Margin = new System.Windows.Forms.Padding(4);
            this.searchGITExpensePanel.Name = "searchGITExpensePanel";
            this.searchGITExpensePanel.Size = new System.Drawing.Size(309, 46);
            this.searchGITExpensePanel.TabIndex = 23;
            // 
            // txtSearchGITExpense
            // 
            this.txtSearchGITExpense.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchGITExpense.Location = new System.Drawing.Point(88, 5);
            this.txtSearchGITExpense.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearchGITExpense.Name = "txtSearchGITExpense";
            this.txtSearchGITExpense.Size = new System.Drawing.Size(216, 29);
            this.txtSearchGITExpense.TabIndex = 22;
            this.txtSearchGITExpense.TextChanged += new System.EventHandler(this.txtSearchGIT_TextChanged);
            // 
            // lblSearchGITExpense
            // 
            this.lblSearchGITExpense.AutoSize = true;
            this.lblSearchGITExpense.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchGITExpense.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblSearchGITExpense.ForeColor = System.Drawing.Color.Black;
            this.lblSearchGITExpense.Location = new System.Drawing.Point(4, 14);
            this.lblSearchGITExpense.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSearchGITExpense.Name = "lblSearchGITExpense";
            this.lblSearchGITExpense.Size = new System.Drawing.Size(72, 17);
            this.lblSearchGITExpense.TabIndex = 20;
            this.lblSearchGITExpense.Text = "Tìm kiếm";
            this.lblSearchGITExpense.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtgGITExpenseDetail
            // 
            this.dtgGITExpenseDetail.AllowUserToAddRows = false;
            this.dtgGITExpenseDetail.AllowUserToDeleteRows = false;
            this.dtgGITExpenseDetail.AllowUserToResizeRows = false;
            this.dtgGITExpenseDetail.AutoGenerateColumns = false;
            this.dtgGITExpenseDetail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgGITExpenseDetail.BackgroundColor = System.Drawing.Color.White;
            this.dtgGITExpenseDetail.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dtgGITExpenseDetail.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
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
            this.dtgGITExpenseDetail.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dtgGITExpenseDetail.ColumnHeadersHeight = 35;
            this.dtgGITExpenseDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.expenseTypeNameDataGridViewTextBoxColumn,
            this.expenseTypeIdDataGridViewTextBoxColumn,
            this.valueDataGridViewTextBoxColumn});
            this.dtgGITExpenseDetail.DataSource = this.bdsGITExpenseDetail;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.Format = "N2";
            dataGridViewCellStyle5.NullValue = null;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgGITExpenseDetail.DefaultCellStyle = dataGridViewCellStyle5;
            this.dtgGITExpenseDetail.EnableHeadersVisualStyles = false;
            this.dtgGITExpenseDetail.Location = new System.Drawing.Point(8, 521);
            this.dtgGITExpenseDetail.Margin = new System.Windows.Forms.Padding(4);
            this.dtgGITExpenseDetail.Name = "dtgGITExpenseDetail";
            this.dtgGITExpenseDetail.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgGITExpenseDetail.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dtgGITExpenseDetail.RowHeadersVisible = false;
            this.dtgGITExpenseDetail.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dtgGITExpenseDetail.RowTemplate.Height = 25;
            this.dtgGITExpenseDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgGITExpenseDetail.Size = new System.Drawing.Size(891, 228);
            this.dtgGITExpenseDetail.TabIndex = 26;
            // 
            // expenseTypeNameDataGridViewTextBoxColumn
            // 
            this.expenseTypeNameDataGridViewTextBoxColumn.DataPropertyName = "ExpenseTypeName";
            this.expenseTypeNameDataGridViewTextBoxColumn.HeaderText = "Tên chi phí";
            this.expenseTypeNameDataGridViewTextBoxColumn.Name = "expenseTypeNameDataGridViewTextBoxColumn";
            this.expenseTypeNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // expenseTypeIdDataGridViewTextBoxColumn
            // 
            this.expenseTypeIdDataGridViewTextBoxColumn.DataPropertyName = "ExpenseTypeId";
            this.expenseTypeIdDataGridViewTextBoxColumn.HeaderText = "Mã chi phí";
            this.expenseTypeIdDataGridViewTextBoxColumn.Name = "expenseTypeIdDataGridViewTextBoxColumn";
            this.expenseTypeIdDataGridViewTextBoxColumn.ReadOnly = true;
            this.expenseTypeIdDataGridViewTextBoxColumn.Visible = false;
            // 
            // valueDataGridViewTextBoxColumn
            // 
            this.valueDataGridViewTextBoxColumn.DataPropertyName = "Value";
            this.valueDataGridViewTextBoxColumn.HeaderText = "Chi phí";
            this.valueDataGridViewTextBoxColumn.Name = "valueDataGridViewTextBoxColumn";
            this.valueDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // bdsGITExpenseDetail
            // 
            this.bdsGITExpenseDetail.DataSource = typeof(DTO.Models.Statistical.ExpenseDetailStatisticalModel);
            // 
            // searchGITExpenseDetailPanel
            // 
            this.searchGITExpenseDetailPanel.Controls.Add(this.txtSearchGITExpenseDetail);
            this.searchGITExpenseDetailPanel.Controls.Add(this.lblSearchGITExpenseDetail);
            this.searchGITExpenseDetailPanel.Location = new System.Drawing.Point(0, 756);
            this.searchGITExpenseDetailPanel.Margin = new System.Windows.Forms.Padding(4);
            this.searchGITExpenseDetailPanel.Name = "searchGITExpenseDetailPanel";
            this.searchGITExpenseDetailPanel.Size = new System.Drawing.Size(313, 49);
            this.searchGITExpenseDetailPanel.TabIndex = 25;
            // 
            // txtSearchGITExpenseDetail
            // 
            this.txtSearchGITExpenseDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchGITExpenseDetail.Location = new System.Drawing.Point(88, 5);
            this.txtSearchGITExpenseDetail.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearchGITExpenseDetail.Name = "txtSearchGITExpenseDetail";
            this.txtSearchGITExpenseDetail.Size = new System.Drawing.Size(216, 29);
            this.txtSearchGITExpenseDetail.TabIndex = 22;
            this.txtSearchGITExpenseDetail.TextChanged += new System.EventHandler(this.txtSearchGITExpenseDetail_TextChanged);
            // 
            // lblSearchGITExpenseDetail
            // 
            this.lblSearchGITExpenseDetail.AutoSize = true;
            this.lblSearchGITExpenseDetail.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchGITExpenseDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblSearchGITExpenseDetail.ForeColor = System.Drawing.Color.Black;
            this.lblSearchGITExpenseDetail.Location = new System.Drawing.Point(4, 14);
            this.lblSearchGITExpenseDetail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSearchGITExpenseDetail.Name = "lblSearchGITExpenseDetail";
            this.lblSearchGITExpenseDetail.Size = new System.Drawing.Size(72, 17);
            this.lblSearchGITExpenseDetail.TabIndex = 20;
            this.lblSearchGITExpenseDetail.Text = "Tìm kiếm";
            this.lblSearchGITExpenseDetail.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGITExpenseDetail
            // 
            this.lblGITExpenseDetail.AutoSize = true;
            this.lblGITExpenseDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblGITExpenseDetail.Location = new System.Drawing.Point(4, 490);
            this.lblGITExpenseDetail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGITExpenseDetail.Name = "lblGITExpenseDetail";
            this.lblGITExpenseDetail.Size = new System.Drawing.Size(220, 17);
            this.lblGITExpenseDetail.TabIndex = 27;
            this.lblGITExpenseDetail.Text = "Các chi tiết chi phí theo đoàn";
            this.lblGITExpenseDetail.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            // cbExpenseType
            // 
            this.cbExpenseType.DataSource = this.bdsExpenseType;
            this.cbExpenseType.DisplayMember = "ExpenseTypeName";
            this.cbExpenseType.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbExpenseType.FormattingEnabled = true;
            this.cbExpenseType.Location = new System.Drawing.Point(737, 481);
            this.cbExpenseType.Margin = new System.Windows.Forms.Padding(4);
            this.cbExpenseType.Name = "cbExpenseType";
            this.cbExpenseType.Size = new System.Drawing.Size(160, 32);
            this.cbExpenseType.TabIndex = 32;
            this.cbExpenseType.ValueMember = "ExpenseTypeId";
            this.cbExpenseType.SelectedIndexChanged += new System.EventHandler(this.cbExpenseType_SelectedIndexChanged);
            // 
            // bdsExpenseType
            // 
            this.bdsExpenseType.DataSource = typeof(DTO.ExpenseType);
            // 
            // lblExpenseType
            // 
            this.lblExpenseType.AutoSize = true;
            this.lblExpenseType.BackColor = System.Drawing.Color.Transparent;
            this.lblExpenseType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblExpenseType.ForeColor = System.Drawing.Color.Black;
            this.lblExpenseType.Location = new System.Drawing.Point(629, 490);
            this.lblExpenseType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExpenseType.Name = "lblExpenseType";
            this.lblExpenseType.Size = new System.Drawing.Size(92, 17);
            this.lblExpenseType.TabIndex = 33;
            this.lblExpenseType.Text = "Loại chi phí";
            this.lblExpenseType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            // ExpenseStatisticUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnStatistic);
            this.Controls.Add(this.lblExpenseType);
            this.Controls.Add(this.cbExpenseType);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.lblGITExpenseDetail);
            this.Controls.Add(this.dtgGITExpenseDetail);
            this.Controls.Add(this.searchGITExpenseDetailPanel);
            this.Controls.Add(this.dtgGITTotalExpense);
            this.Controls.Add(this.searchGITExpensePanel);
            this.Controls.Add(this.lblGITExpenseStatistic);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ExpenseStatisticUC";
            this.Size = new System.Drawing.Size(907, 847);
            this.Load += new System.EventHandler(this.ExpenseStatisticUC_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgGITTotalExpense)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsGITExpense)).EndInit();
            this.searchGITExpensePanel.ResumeLayout(false);
            this.searchGITExpensePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgGITExpenseDetail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsGITExpenseDetail)).EndInit();
            this.searchGITExpenseDetailPanel.ResumeLayout(false);
            this.searchGITExpenseDetailPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bdsExpenseType)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblGITExpenseStatistic;
        private System.Windows.Forms.DataGridView dtgGITTotalExpense;
        private System.Windows.Forms.Panel searchGITExpensePanel;
        private System.Windows.Forms.TextBox txtSearchGITExpense;
        private System.Windows.Forms.Label lblSearchGITExpense;
        private System.Windows.Forms.DataGridView dtgGITExpenseDetail;
        private System.Windows.Forms.Panel searchGITExpenseDetailPanel;
        private System.Windows.Forms.TextBox txtSearchGITExpenseDetail;
        private System.Windows.Forms.Label lblSearchGITExpenseDetail;
        private System.Windows.Forms.Label lblGITExpenseDetail;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.ComboBox cbExpenseType;
        private System.Windows.Forms.Label lblExpenseType;
        private System.Windows.Forms.BindingSource bdsExpenseType;
        private Bunifu.Framework.UI.BunifuThinButton2 btnStatistic;
        private System.Windows.Forms.DataGridViewTextBoxColumn gITNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn GITIdString;
        private System.Windows.Forms.DataGridViewTextBoxColumn gITIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn expenseValueDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource bdsGITExpense;
        private System.Windows.Forms.BindingSource bdsGITExpenseDetail;
        private System.Windows.Forms.DataGridViewTextBoxColumn expenseTypeNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn expenseTypeIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn valueDataGridViewTextBoxColumn;
    }
}
