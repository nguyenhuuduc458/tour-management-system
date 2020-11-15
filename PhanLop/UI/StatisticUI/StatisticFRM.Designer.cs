namespace PhanLop.UI.StatisticUI
{
    partial class StatisticFRM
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StatisticFRM));
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.topPanel = new System.Windows.Forms.Panel();
            this.btnMinimize = new Bunifu.Framework.UI.BunifuFlatButton();
            this.btnClose = new Bunifu.Framework.UI.BunifuFlatButton();
            this.lblFRM = new System.Windows.Forms.Label();
            this.bunifuDragControl1 = new Bunifu.Framework.UI.BunifuDragControl(this.components);
            this.contentPanel = new System.Windows.Forms.Panel();
            this.btnExpenseStatistic = new Bunifu.Framework.UI.BunifuThinButton2();
            this.btnReturn = new Bunifu.Framework.UI.BunifuThinButton2();
            this.lblStatisticInfo = new System.Windows.Forms.Label();
            this.cardTourInfo = new Bunifu.Framework.UI.BunifuCards();
            this.btnIncomeStatistic = new Bunifu.Framework.UI.BunifuThinButton2();
            this.btnTourStatistic = new Bunifu.Framework.UI.BunifuThinButton2();
            this.btnTourGuideStatistic = new Bunifu.Framework.UI.BunifuThinButton2();
            this.topPanel.SuspendLayout();
            this.cardTourInfo.SuspendLayout();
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
            this.topPanel.Size = new System.Drawing.Size(897, 50);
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
            this.btnMinimize.Location = new System.Drawing.Point(829, 12);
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
            this.btnClose.Location = new System.Drawing.Point(860, 12);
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
            this.lblFRM.Size = new System.Drawing.Size(114, 16);
            this.lblFRM.TabIndex = 2;
            this.lblFRM.Text = "TOUR DU LỊCH";
            this.lblFRM.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // bunifuDragControl1
            // 
            this.bunifuDragControl1.Fixed = true;
            this.bunifuDragControl1.Horizontal = true;
            this.bunifuDragControl1.TargetControl = this.topPanel;
            this.bunifuDragControl1.Vertical = true;
            // 
            // contentPanel
            // 
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.contentPanel.Location = new System.Drawing.Point(236, 50);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(661, 688);
            this.contentPanel.TabIndex = 3;
            // 
            // btnExpenseStatistic
            // 
            this.btnExpenseStatistic.ActiveBorderThickness = 1;
            this.btnExpenseStatistic.ActiveCornerRadius = 5;
            this.btnExpenseStatistic.ActiveFillColor = System.Drawing.Color.White;
            this.btnExpenseStatistic.ActiveForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnExpenseStatistic.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnExpenseStatistic.BackColor = System.Drawing.Color.Transparent;
            this.btnExpenseStatistic.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnExpenseStatistic.BackgroundImage")));
            this.btnExpenseStatistic.ButtonText = "Chi phí";
            this.btnExpenseStatistic.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExpenseStatistic.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExpenseStatistic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnExpenseStatistic.IdleBorderThickness = 1;
            this.btnExpenseStatistic.IdleCornerRadius = 5;
            this.btnExpenseStatistic.IdleFillColor = System.Drawing.Color.White;
            this.btnExpenseStatistic.IdleForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnExpenseStatistic.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnExpenseStatistic.Location = new System.Drawing.Point(20, 69);
            this.btnExpenseStatistic.Name = "btnExpenseStatistic";
            this.btnExpenseStatistic.Size = new System.Drawing.Size(157, 46);
            this.btnExpenseStatistic.TabIndex = 0;
            this.btnExpenseStatistic.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExpenseStatistic.Click += new System.EventHandler(this.btnExpenseStatistic_Click);
            // 
            // btnReturn
            // 
            this.btnReturn.ActiveBorderThickness = 1;
            this.btnReturn.ActiveCornerRadius = 5;
            this.btnReturn.ActiveFillColor = System.Drawing.Color.White;
            this.btnReturn.ActiveForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnReturn.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnReturn.BackColor = System.Drawing.SystemColors.Control;
            this.btnReturn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnReturn.BackgroundImage")));
            this.btnReturn.ButtonText = "Quay lại trang chính";
            this.btnReturn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReturn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReturn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnReturn.IdleBorderThickness = 1;
            this.btnReturn.IdleCornerRadius = 5;
            this.btnReturn.IdleFillColor = System.Drawing.Color.White;
            this.btnReturn.IdleForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnReturn.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnReturn.Location = new System.Drawing.Point(15, 56);
            this.btnReturn.Margin = new System.Windows.Forms.Padding(4);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(135, 46);
            this.btnReturn.TabIndex = 19;
            this.btnReturn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // lblStatisticInfo
            // 
            this.lblStatisticInfo.AutoSize = true;
            this.lblStatisticInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblStatisticInfo.Location = new System.Drawing.Point(12, 110);
            this.lblStatisticInfo.Name = "lblStatisticInfo";
            this.lblStatisticInfo.Size = new System.Drawing.Size(138, 13);
            this.lblStatisticInfo.TabIndex = 21;
            this.lblStatisticInfo.Text = "Thống kê theo tiêu chí";
            this.lblStatisticInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardTourInfo
            // 
            this.cardTourInfo.BackColor = System.Drawing.Color.White;
            this.cardTourInfo.BorderRadius = 5;
            this.cardTourInfo.BottomSahddow = true;
            this.cardTourInfo.color = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.cardTourInfo.Controls.Add(this.btnIncomeStatistic);
            this.cardTourInfo.Controls.Add(this.btnTourGuideStatistic);
            this.cardTourInfo.Controls.Add(this.btnTourStatistic);
            this.cardTourInfo.Controls.Add(this.btnExpenseStatistic);
            this.cardTourInfo.LeftSahddow = false;
            this.cardTourInfo.Location = new System.Drawing.Point(15, 126);
            this.cardTourInfo.Name = "cardTourInfo";
            this.cardTourInfo.RightSahddow = true;
            this.cardTourInfo.ShadowDepth = 20;
            this.cardTourInfo.Size = new System.Drawing.Size(198, 239);
            this.cardTourInfo.TabIndex = 20;
            // 
            // btnIncomeStatistic
            // 
            this.btnIncomeStatistic.ActiveBorderThickness = 1;
            this.btnIncomeStatistic.ActiveCornerRadius = 5;
            this.btnIncomeStatistic.ActiveFillColor = System.Drawing.Color.White;
            this.btnIncomeStatistic.ActiveForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnIncomeStatistic.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnIncomeStatistic.BackColor = System.Drawing.Color.White;
            this.btnIncomeStatistic.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnIncomeStatistic.BackgroundImage")));
            this.btnIncomeStatistic.ButtonText = "Lợi nhuận";
            this.btnIncomeStatistic.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIncomeStatistic.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIncomeStatistic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnIncomeStatistic.IdleBorderThickness = 1;
            this.btnIncomeStatistic.IdleCornerRadius = 5;
            this.btnIncomeStatistic.IdleFillColor = System.Drawing.Color.White;
            this.btnIncomeStatistic.IdleForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnIncomeStatistic.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnIncomeStatistic.Location = new System.Drawing.Point(20, 17);
            this.btnIncomeStatistic.Name = "btnIncomeStatistic";
            this.btnIncomeStatistic.Size = new System.Drawing.Size(157, 46);
            this.btnIncomeStatistic.TabIndex = 1;
            this.btnIncomeStatistic.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnIncomeStatistic.Click += new System.EventHandler(this.btnIncomeStatistic_Click);
            // 
            // btnTourStatistic
            // 
            this.btnTourStatistic.ActiveBorderThickness = 1;
            this.btnTourStatistic.ActiveCornerRadius = 5;
            this.btnTourStatistic.ActiveFillColor = System.Drawing.Color.White;
            this.btnTourStatistic.ActiveForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnTourStatistic.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnTourStatistic.BackColor = System.Drawing.Color.White;
            this.btnTourStatistic.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnTourStatistic.BackgroundImage")));
            this.btnTourStatistic.ButtonText = "Tour du lịch";
            this.btnTourStatistic.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTourStatistic.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTourStatistic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnTourStatistic.IdleBorderThickness = 1;
            this.btnTourStatistic.IdleCornerRadius = 5;
            this.btnTourStatistic.IdleFillColor = System.Drawing.Color.White;
            this.btnTourStatistic.IdleForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnTourStatistic.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnTourStatistic.Location = new System.Drawing.Point(20, 121);
            this.btnTourStatistic.Name = "btnTourStatistic";
            this.btnTourStatistic.Size = new System.Drawing.Size(157, 46);
            this.btnTourStatistic.TabIndex = 2;
            this.btnTourStatistic.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnTourStatistic.Click += new System.EventHandler(this.btnTourStatistic_Click);
            // 
            // btnTourGuideStatistic
            // 
            this.btnTourGuideStatistic.ActiveBorderThickness = 1;
            this.btnTourGuideStatistic.ActiveCornerRadius = 5;
            this.btnTourGuideStatistic.ActiveFillColor = System.Drawing.Color.White;
            this.btnTourGuideStatistic.ActiveForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnTourGuideStatistic.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
            this.btnTourGuideStatistic.BackColor = System.Drawing.Color.White;
            this.btnTourGuideStatistic.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnTourGuideStatistic.BackgroundImage")));
            this.btnTourGuideStatistic.ButtonText = "Hướng dẫn viên du lịch";
            this.btnTourGuideStatistic.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTourGuideStatistic.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTourGuideStatistic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnTourGuideStatistic.IdleBorderThickness = 1;
            this.btnTourGuideStatistic.IdleCornerRadius = 5;
            this.btnTourGuideStatistic.IdleFillColor = System.Drawing.Color.White;
            this.btnTourGuideStatistic.IdleForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnTourGuideStatistic.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
            this.btnTourGuideStatistic.Location = new System.Drawing.Point(20, 173);
            this.btnTourGuideStatistic.Name = "btnTourGuideStatistic";
            this.btnTourGuideStatistic.Size = new System.Drawing.Size(157, 46);
            this.btnTourGuideStatistic.TabIndex = 3;
            this.btnTourGuideStatistic.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnTourGuideStatistic.Click += new System.EventHandler(this.btnTourGuideStatistic_Click);
            // 
            // StatisticFRM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(897, 738);
            this.Controls.Add(this.lblStatisticInfo);
            this.Controls.Add(this.cardTourInfo);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.topPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "StatisticFRM";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tour du lịch";
            this.Load += new System.EventHandler(this.StatisticFRM_Load);
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            this.cardTourInfo.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private System.Windows.Forms.Panel topPanel;
        private Bunifu.Framework.UI.BunifuDragControl bunifuDragControl1;
        private System.Windows.Forms.Label lblFRM;
        private System.Windows.Forms.Panel contentPanel;
        private Bunifu.Framework.UI.BunifuFlatButton btnClose;
        private Bunifu.Framework.UI.BunifuFlatButton btnMinimize;
        private Bunifu.Framework.UI.BunifuThinButton2 btnExpenseStatistic;
        private Bunifu.Framework.UI.BunifuThinButton2 btnReturn;
        private System.Windows.Forms.Label lblStatisticInfo;
        private Bunifu.Framework.UI.BunifuCards cardTourInfo;
        private Bunifu.Framework.UI.BunifuThinButton2 btnTourGuideStatistic;
        private Bunifu.Framework.UI.BunifuThinButton2 btnTourStatistic;
        private Bunifu.Framework.UI.BunifuThinButton2 btnIncomeStatistic;
    }
}