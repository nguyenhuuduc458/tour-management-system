//namespace PhanLop.UI.TourUI
//{
//    partial class TourFRM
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

//        #region Windows Form Designer generated code

//        /// <summary>
//        /// Required method for Designer support - do not modify
//        /// the contents of this method with the code editor.
//        /// </summary>
//        private void InitializeComponent()
//        {
//            this.components = new System.ComponentModel.Container();
//            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TourFRM));
//            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
//            this.topPanel = new System.Windows.Forms.Panel();
//            this.btnMinimize = new Bunifu.Framework.UI.BunifuFlatButton();
//            this.btnClose = new Bunifu.Framework.UI.BunifuFlatButton();
//            this.lblFRM = new System.Windows.Forms.Label();
//            this.bunifuDragControl1 = new Bunifu.Framework.UI.BunifuDragControl(this.components);
//            this.contentPanel = new System.Windows.Forms.Panel();
//            this.btnTourList = new Bunifu.Framework.UI.BunifuThinButton2();
//            this.btnTourType = new Bunifu.Framework.UI.BunifuThinButton2();
//            this.topPanel.SuspendLayout();
//            this.SuspendLayout();
//            // 
//            // bunifuElipse1
//            // 
//            this.bunifuElipse1.ElipseRadius = 5;
//            this.bunifuElipse1.TargetControl = this;
//            // 
//            // topPanel
//            // 
//            this.topPanel.BackColor = System.Drawing.Color.White;
//            this.topPanel.Controls.Add(this.btnMinimize);
//            this.topPanel.Controls.Add(this.btnClose);
//            this.topPanel.Controls.Add(this.lblFRM);
//            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
//            this.topPanel.ForeColor = System.Drawing.SystemColors.ControlText;
//            this.topPanel.Location = new System.Drawing.Point(0, 0);
//            this.topPanel.Name = "topPanel";
//            this.topPanel.Size = new System.Drawing.Size(817, 50);
//            this.topPanel.TabIndex = 0;
//            // 
//            // btnMinimize
//            // 
//            this.btnMinimize.Active = false;
//            this.btnMinimize.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
//            this.btnMinimize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
//            this.btnMinimize.BackColor = System.Drawing.Color.Transparent;
//            this.btnMinimize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
//            this.btnMinimize.BorderRadius = 0;
//            this.btnMinimize.ButtonText = "-";
//            this.btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnMinimize.DisabledColor = System.Drawing.Color.Gray;
//            this.btnMinimize.Iconcolor = System.Drawing.Color.Transparent;
//            this.btnMinimize.Iconimage = null;
//            this.btnMinimize.Iconimage_right = null;
//            this.btnMinimize.Iconimage_right_Selected = null;
//            this.btnMinimize.Iconimage_Selected = null;
//            this.btnMinimize.IconMarginLeft = 0;
//            this.btnMinimize.IconMarginRight = 0;
//            this.btnMinimize.IconRightVisible = true;
//            this.btnMinimize.IconRightZoom = 0D;
//            this.btnMinimize.IconVisible = true;
//            this.btnMinimize.IconZoom = 90D;
//            this.btnMinimize.IsTab = false;
//            this.btnMinimize.Location = new System.Drawing.Point(749, 12);
//            this.btnMinimize.Name = "btnMinimize";
//            this.btnMinimize.Normalcolor = System.Drawing.Color.Transparent;
//            this.btnMinimize.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
//            this.btnMinimize.OnHoverTextColor = System.Drawing.Color.DimGray;
//            this.btnMinimize.selected = false;
//            this.btnMinimize.Size = new System.Drawing.Size(25, 25);
//            this.btnMinimize.TabIndex = 3;
//            this.btnMinimize.Text = "-";
//            this.btnMinimize.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            this.btnMinimize.Textcolor = System.Drawing.Color.DimGray;
//            this.btnMinimize.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            // 
//            // btnClose
//            // 
//            this.btnClose.Active = false;
//            this.btnClose.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(17)))), ((int)(((byte)(35)))));
//            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
//            this.btnClose.BackColor = System.Drawing.Color.Transparent;
//            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
//            this.btnClose.BorderRadius = 0;
//            this.btnClose.ButtonText = "X";
//            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnClose.DisabledColor = System.Drawing.Color.Gray;
//            this.btnClose.Iconcolor = System.Drawing.Color.Transparent;
//            this.btnClose.Iconimage = null;
//            this.btnClose.Iconimage_right = null;
//            this.btnClose.Iconimage_right_Selected = null;
//            this.btnClose.Iconimage_Selected = null;
//            this.btnClose.IconMarginLeft = 0;
//            this.btnClose.IconMarginRight = 0;
//            this.btnClose.IconRightVisible = true;
//            this.btnClose.IconRightZoom = 0D;
//            this.btnClose.IconVisible = true;
//            this.btnClose.IconZoom = 90D;
//            this.btnClose.IsTab = false;
//            this.btnClose.Location = new System.Drawing.Point(780, 12);
//            this.btnClose.Name = "btnClose";
//            this.btnClose.Normalcolor = System.Drawing.Color.Transparent;
//            this.btnClose.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(17)))), ((int)(((byte)(35)))));
//            this.btnClose.OnHoverTextColor = System.Drawing.Color.White;
//            this.btnClose.selected = false;
//            this.btnClose.Size = new System.Drawing.Size(25, 25);
//            this.btnClose.TabIndex = 0;
//            this.btnClose.Text = "X";
//            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            this.btnClose.Textcolor = System.Drawing.Color.DimGray;
//            this.btnClose.TextFont = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            // 
//            // lblFRM
//            // 
//            this.lblFRM.AutoSize = true;
//            this.lblFRM.BackColor = System.Drawing.Color.Transparent;
//            this.lblFRM.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.lblFRM.ForeColor = System.Drawing.Color.DimGray;
//            this.lblFRM.Location = new System.Drawing.Point(12, 18);
//            this.lblFRM.Name = "lblFRM";
//            this.lblFRM.Size = new System.Drawing.Size(114, 16);
//            this.lblFRM.TabIndex = 2;
//            this.lblFRM.Text = "TOUR DU LỊCH";
//            this.lblFRM.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            // 
//            // bunifuDragControl1
//            // 
//            this.bunifuDragControl1.Fixed = true;
//            this.bunifuDragControl1.Horizontal = true;
//            this.bunifuDragControl1.TargetControl = this.topPanel;
//            this.bunifuDragControl1.Vertical = true;
//            // 
//            // contentPanel
//            // 
//            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
//            this.contentPanel.Location = new System.Drawing.Point(0, 108);
//            this.contentPanel.Name = "contentPanel";
//            this.contentPanel.Size = new System.Drawing.Size(817, 357);
//            this.contentPanel.TabIndex = 3;
//            // 
//            // btnTourList
//            // 
//            this.btnTourList.ActiveBorderThickness = 1;
//            this.btnTourList.ActiveCornerRadius = 5;
//            this.btnTourList.ActiveFillColor = System.Drawing.Color.White;
//            this.btnTourList.ActiveForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
//            this.btnTourList.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
//            this.btnTourList.BackColor = System.Drawing.SystemColors.Control;
//            this.btnTourList.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnTourList.BackgroundImage")));
//            this.btnTourList.ButtonText = "Danh sách các tour";
//            this.btnTourList.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnTourList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.btnTourList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
//            this.btnTourList.IdleBorderThickness = 1;
//            this.btnTourList.IdleCornerRadius = 5;
//            this.btnTourList.IdleFillColor = System.Drawing.Color.White;
//            this.btnTourList.IdleForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
//            this.btnTourList.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
//            this.btnTourList.Location = new System.Drawing.Point(13, 56);
//            this.btnTourList.Name = "btnTourList";
//            this.btnTourList.Size = new System.Drawing.Size(157, 46);
//            this.btnTourList.TabIndex = 0;
//            this.btnTourList.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            this.btnTourList.Click += new System.EventHandler(this.btnTourList_Click);
//            // 
//            // btnTourType
//            // 
//            this.btnTourType.ActiveBorderThickness = 1;
//            this.btnTourType.ActiveCornerRadius = 5;
//            this.btnTourType.ActiveFillColor = System.Drawing.Color.White;
//            this.btnTourType.ActiveForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
//            this.btnTourType.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(116)))), ((int)(((byte)(243)))));
//            this.btnTourType.BackColor = System.Drawing.SystemColors.Control;
//            this.btnTourType.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnTourType.BackgroundImage")));
//            this.btnTourType.ButtonText = "Danh sách loại tour";
//            this.btnTourType.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.btnTourType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.btnTourType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
//            this.btnTourType.IdleBorderThickness = 1;
//            this.btnTourType.IdleCornerRadius = 5;
//            this.btnTourType.IdleFillColor = System.Drawing.Color.White;
//            this.btnTourType.IdleForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
//            this.btnTourType.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(62)))), ((int)(((byte)(204)))));
//            this.btnTourType.Location = new System.Drawing.Point(176, 56);
//            this.btnTourType.Name = "btnTourType";
//            this.btnTourType.Size = new System.Drawing.Size(157, 46);
//            this.btnTourType.TabIndex = 4;
//            this.btnTourType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            // 
//            // TourFRM
//            // 
//            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.ClientSize = new System.Drawing.Size(817, 465);
//            this.Controls.Add(this.btnTourType);
//            this.Controls.Add(this.btnTourList);
//            this.Controls.Add(this.contentPanel);
//            this.Controls.Add(this.topPanel);
//            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
//            this.Name = "TourFRM";
//            this.Text = "TourFRM";
//            this.Load += new System.EventHandler(this.TourFRM_Load);
//            this.topPanel.ResumeLayout(false);
//            this.topPanel.PerformLayout();
//            this.ResumeLayout(false);

//        }

//        #endregion

//        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
//        private System.Windows.Forms.Panel topPanel;
//        private Bunifu.Framework.UI.BunifuDragControl bunifuDragControl1;
//        private System.Windows.Forms.Label lblFRM;
//        private System.Windows.Forms.Panel contentPanel;
//        private Bunifu.Framework.UI.BunifuFlatButton btnClose;
//        private Bunifu.Framework.UI.BunifuFlatButton btnMinimize;
//        private Bunifu.Framework.UI.BunifuThinButton2 btnTourList;
//        private Bunifu.Framework.UI.BunifuThinButton2 btnTourType;
//    }
//}