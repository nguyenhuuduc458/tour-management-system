namespace PhanLop.UI
{
    partial class MainFRM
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainFRM));
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.topPanel = new System.Windows.Forms.Panel();
            this.btnMinimize = new Bunifu.Framework.UI.BunifuFlatButton();
            this.btnClose = new Bunifu.Framework.UI.BunifuFlatButton();
            this.lblFRM = new System.Windows.Forms.Label();
            this.bunifuDragControl1 = new Bunifu.Framework.UI.BunifuDragControl(this.components);
            this.btnTourFRM = new Bunifu.Framework.UI.BunifuTileButton();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnGITFRM = new Bunifu.Framework.UI.BunifuTileButton();
            this.btnTourGuideFRM = new Bunifu.Framework.UI.BunifuTileButton();
            this.btnExpenseFRM = new Bunifu.Framework.UI.BunifuTileButton();
            this.btnStatistic = new Bunifu.Framework.UI.BunifuTileButton();
            this.btnCustomer = new Bunifu.Framework.UI.BunifuTileButton();
            this.topPanel.SuspendLayout();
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
            this.topPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.topPanel.Name = "topPanel";
            this.topPanel.Size = new System.Drawing.Size(693, 62);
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
            this.btnMinimize.Location = new System.Drawing.Point(611, 15);
            this.btnMinimize.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Normalcolor = System.Drawing.Color.Transparent;
            this.btnMinimize.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            this.btnMinimize.OnHoverTextColor = System.Drawing.Color.DimGray;
            this.btnMinimize.selected = false;
            this.btnMinimize.Size = new System.Drawing.Size(33, 31);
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
            this.btnClose.Location = new System.Drawing.Point(652, 15);
            this.btnClose.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Normalcolor = System.Drawing.Color.Transparent;
            this.btnClose.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(17)))), ((int)(((byte)(35)))));
            this.btnClose.OnHoverTextColor = System.Drawing.Color.White;
            this.btnClose.selected = false;
            this.btnClose.Size = new System.Drawing.Size(33, 31);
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
            this.lblFRM.Location = new System.Drawing.Point(16, 22);
            this.lblFRM.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFRM.Name = "lblFRM";
            this.lblFRM.Size = new System.Drawing.Size(228, 20);
            this.lblFRM.TabIndex = 2;
            this.lblFRM.Text = "QUẢN LÝ TOUR DU LỊCH";
            this.lblFRM.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // bunifuDragControl1
            // 
            this.bunifuDragControl1.Fixed = true;
            this.bunifuDragControl1.Horizontal = true;
            this.bunifuDragControl1.TargetControl = this.topPanel;
            this.bunifuDragControl1.Vertical = true;
            // 
            // btnTourFRM
            // 
            this.btnTourFRM.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnTourFRM.color = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnTourFRM.colorActive = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnTourFRM.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTourFRM.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTourFRM.ForeColor = System.Drawing.Color.White;
            this.btnTourFRM.Image = ((System.Drawing.Image)(resources.GetObject("btnTourFRM.Image")));
            this.btnTourFRM.ImagePosition = 18;
            this.btnTourFRM.ImageZoom = 40;
            this.btnTourFRM.LabelPosition = 36;
            this.btnTourFRM.LabelText = "TOUR DU LỊCH";
            this.btnTourFRM.Location = new System.Drawing.Point(53, 185);
            this.btnTourFRM.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnTourFRM.Name = "btnTourFRM";
            this.btnTourFRM.Size = new System.Drawing.Size(161, 129);
            this.btnTourFRM.TabIndex = 1;
            this.btnTourFRM.Click += new System.EventHandler(this.btnTourFRM_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitle.Location = new System.Drawing.Point(212, 102);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(270, 31);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Text = "BẢNG ĐIỀU KHIỂN";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnGITFRM
            // 
            this.btnGITFRM.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnGITFRM.color = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnGITFRM.colorActive = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnGITFRM.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGITFRM.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGITFRM.ForeColor = System.Drawing.Color.White;
            this.btnGITFRM.Image = ((System.Drawing.Image)(resources.GetObject("btnGITFRM.Image")));
            this.btnGITFRM.ImagePosition = 18;
            this.btnGITFRM.ImageZoom = 40;
            this.btnGITFRM.LabelPosition = 36;
            this.btnGITFRM.LabelText = "ĐOÀN KHÁCH";
            this.btnGITFRM.Location = new System.Drawing.Point(483, 185);
            this.btnGITFRM.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnGITFRM.Name = "btnGITFRM";
            this.btnGITFRM.Size = new System.Drawing.Size(161, 129);
            this.btnGITFRM.TabIndex = 4;
            this.btnGITFRM.Click += new System.EventHandler(this.btnGITFRM_Click);
            // 
            // btnTourGuideFRM
            // 
            this.btnTourGuideFRM.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnTourGuideFRM.color = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnTourGuideFRM.colorActive = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnTourGuideFRM.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTourGuideFRM.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTourGuideFRM.ForeColor = System.Drawing.Color.White;
            this.btnTourGuideFRM.Image = ((System.Drawing.Image)(resources.GetObject("btnTourGuideFRM.Image")));
            this.btnTourGuideFRM.ImagePosition = 18;
            this.btnTourGuideFRM.ImageZoom = 40;
            this.btnTourGuideFRM.LabelPosition = 36;
            this.btnTourGuideFRM.LabelText = "NHÂN VIÊN";
            this.btnTourGuideFRM.Location = new System.Drawing.Point(53, 346);
            this.btnTourGuideFRM.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnTourGuideFRM.Name = "btnTourGuideFRM";
            this.btnTourGuideFRM.Size = new System.Drawing.Size(161, 129);
            this.btnTourGuideFRM.TabIndex = 5;
            this.btnTourGuideFRM.Click += new System.EventHandler(this.btnTourGuideFRM_Click);
            // 
            // btnExpenseFRM
            // 
            this.btnExpenseFRM.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnExpenseFRM.color = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnExpenseFRM.colorActive = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnExpenseFRM.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExpenseFRM.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExpenseFRM.ForeColor = System.Drawing.Color.White;
            this.btnExpenseFRM.Image = ((System.Drawing.Image)(resources.GetObject("btnExpenseFRM.Image")));
            this.btnExpenseFRM.ImagePosition = 18;
            this.btnExpenseFRM.ImageZoom = 35;
            this.btnExpenseFRM.LabelPosition = 38;
            this.btnExpenseFRM.LabelText = "CHI PHÍ";
            this.btnExpenseFRM.Location = new System.Drawing.Point(269, 346);
            this.btnExpenseFRM.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnExpenseFRM.Name = "btnExpenseFRM";
            this.btnExpenseFRM.Size = new System.Drawing.Size(161, 129);
            this.btnExpenseFRM.TabIndex = 6;
            this.btnExpenseFRM.Click += new System.EventHandler(this.btnExpenseFRM_Click);
            // 
            // btnStatistic
            // 
            this.btnStatistic.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnStatistic.color = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnStatistic.colorActive = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnStatistic.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStatistic.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStatistic.ForeColor = System.Drawing.Color.White;
            this.btnStatistic.Image = ((System.Drawing.Image)(resources.GetObject("btnStatistic.Image")));
            this.btnStatistic.ImagePosition = 18;
            this.btnStatistic.ImageZoom = 35;
            this.btnStatistic.LabelPosition = 38;
            this.btnStatistic.LabelText = "THỐNG KÊ";
            this.btnStatistic.Location = new System.Drawing.Point(483, 346);
            this.btnStatistic.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnStatistic.Name = "btnStatistic";
            this.btnStatistic.Size = new System.Drawing.Size(161, 129);
            this.btnStatistic.TabIndex = 7;
            // 
            // btnCustomer
            // 
            this.btnCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnCustomer.color = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnCustomer.colorActive = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustomer.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCustomer.ForeColor = System.Drawing.Color.White;
            this.btnCustomer.Image = ((System.Drawing.Image)(resources.GetObject("btnCustomer.Image")));
            this.btnCustomer.ImagePosition = 18;
            this.btnCustomer.ImageZoom = 40;
            this.btnCustomer.LabelPosition = 36;
            this.btnCustomer.LabelText = "KHÁCH HÀNG";
            this.btnCustomer.Location = new System.Drawing.Point(269, 185);
            this.btnCustomer.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnCustomer.Name = "btnCustomer";
            this.btnCustomer.Size = new System.Drawing.Size(161, 129);
            this.btnCustomer.TabIndex = 8;
            this.btnCustomer.Click += new System.EventHandler(this.btnCustomer_Click);
            // 
            // MainFRM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(693, 521);
            this.Controls.Add(this.btnCustomer);
            this.Controls.Add(this.btnStatistic);
            this.Controls.Add(this.btnExpenseFRM);
            this.Controls.Add(this.btnTourGuideFRM);
            this.Controls.Add(this.btnGITFRM);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnTourFRM);
            this.Controls.Add(this.topPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "MainFRM";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý tour du lịch";
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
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
        private Bunifu.Framework.UI.BunifuTileButton btnTourFRM;
        private Bunifu.Framework.UI.BunifuTileButton btnStatistic;
        private Bunifu.Framework.UI.BunifuTileButton btnExpenseFRM;
        private Bunifu.Framework.UI.BunifuTileButton btnTourGuideFRM;
        private Bunifu.Framework.UI.BunifuTileButton btnGITFRM;
        private System.Windows.Forms.Label lblTitle;
        private Bunifu.Framework.UI.BunifuTileButton btnCustomer;
    }
}