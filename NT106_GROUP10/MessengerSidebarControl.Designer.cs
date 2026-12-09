namespace NT106_GROUP10
{
    partial class MessengerSidebarControl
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
            this.pnlListHost = new System.Windows.Forms.Panel();
            this.flpConversations = new System.Windows.Forms.FlowLayoutPanel();
            this.lblEmptyList = new System.Windows.Forms.Label();
            this.pnlSearchHost = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnMenu = new System.Windows.Forms.Button();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.cmsSidebar = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuArchiveView = new System.Windows.Forms.ToolStripMenuItem();
            this.Delay = new System.Windows.Forms.Timer(this.components);
            this.pnlListHost.SuspendLayout();
            this.pnlSearchHost.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.cmsSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlListHost
            // 
            this.pnlListHost.BackColor = System.Drawing.Color.White;
            this.pnlListHost.Controls.Add(this.flpConversations);
            this.pnlListHost.Controls.Add(this.lblEmptyList);
            this.pnlListHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlListHost.Location = new System.Drawing.Point(0, 176);
            this.pnlListHost.Name = "pnlListHost";
            this.pnlListHost.Padding = new System.Windows.Forms.Padding(8, 0, 8, 8);
            this.pnlListHost.Size = new System.Drawing.Size(380, 627);
            this.pnlListHost.TabIndex = 2;
            // 
            // flpConversations
            // 
            this.flpConversations.AutoScroll = true;
            this.flpConversations.BackColor = System.Drawing.Color.White;
            this.flpConversations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpConversations.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpConversations.Location = new System.Drawing.Point(8, 0);
            this.flpConversations.Name = "flpConversations";
            this.flpConversations.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.flpConversations.Size = new System.Drawing.Size(364, 619);
            this.flpConversations.TabIndex = 0;
            this.flpConversations.WrapContents = false;
            // 
            // lblEmptyList
            // 
            this.lblEmptyList.BackColor = System.Drawing.Color.White;
            this.lblEmptyList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmptyList.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEmptyList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblEmptyList.Location = new System.Drawing.Point(8, 0);
            this.lblEmptyList.Name = "lblEmptyList";
            this.lblEmptyList.Padding = new System.Windows.Forms.Padding(10, 14, 10, 0);
            this.lblEmptyList.Size = new System.Drawing.Size(364, 619);
            this.lblEmptyList.TabIndex = 1;
            this.lblEmptyList.Text = "Không tìm thấy đoạn chat nào.";
            this.lblEmptyList.Visible = false;
            // 
            // pnlSearchHost
            // 
            this.pnlSearchHost.BackColor = System.Drawing.Color.White;
            this.pnlSearchHost.Controls.Add(this.lblStatus);
            this.pnlSearchHost.Controls.Add(this.pnlSearch);
            this.pnlSearchHost.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearchHost.Location = new System.Drawing.Point(0, 96);
            this.pnlSearchHost.Name = "pnlSearchHost";
            this.pnlSearchHost.Padding = new System.Windows.Forms.Padding(16, 0, 16, 6);
            this.pnlSearchHost.Size = new System.Drawing.Size(380, 80);
            this.pnlSearchHost.TabIndex = 1;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblStatus.Location = new System.Drawing.Point(18, 50);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 15);
            this.lblStatus.TabIndex = 1;
            // 
            // pnlSearch
            // 
            this.pnlSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Location = new System.Drawing.Point(16, 0);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Padding = new System.Windows.Forms.Padding(14, 9, 14, 7);
            this.pnlSearch.Size = new System.Drawing.Size(348, 44);
            this.pnlSearch.TabIndex = 0;
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtSearch.ForeColor = System.Drawing.Color.Gray;
            this.txtSearch.Location = new System.Drawing.Point(14, 9);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(320, 18);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.Text = "Tìm kiếm";
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.Enter += new System.EventHandler(this.txtSearch_Enter);
            this.txtSearch.Leave += new System.EventHandler(this.txtSearch_Leave);
            // 
            // Delay
            // 
            this.Delay.Interval = 500;
            this.Delay.Tick += new System.EventHandler(this.DebounceTimer_Tick);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.btnMenu);
            this.pnlHeader.Controls.Add(this.lblSub);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(380, 96);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnMenu
            // 
            this.btnMenu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.btnMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenu.FlatAppearance.BorderSize = 0;
            this.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnMenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnMenu.Location = new System.Drawing.Point(328, 16);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(36, 32);
            this.btnMenu.TabIndex = 2;
            this.btnMenu.Text = "⋯";
            this.btnMenu.UseVisualStyleBackColor = false;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // lblSub
            // 
            this.lblSub.AutoEllipsis = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblSub.Location = new System.Drawing.Point(16, 62);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(300, 18);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "Trò chuyện với bạn bè của bạn";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblTitle.Location = new System.Drawing.Point(16, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(143, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Đoạn chat";
            // 
            // cmsSidebar
            // 
            this.cmsSidebar.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsSidebar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuArchiveView});
            this.cmsSidebar.Name = "cmsSidebar";
            this.cmsSidebar.Size = new System.Drawing.Size(181, 26);
            // 
            // mnuArchiveView
            // 
            this.mnuArchiveView.Name = "mnuArchiveView";
            this.mnuArchiveView.Size = new System.Drawing.Size(180, 22);
            this.mnuArchiveView.Text = "Lưu trữ";
            this.mnuArchiveView.Click += new System.EventHandler(this.mnuArchiveView_Click);
            // 
            // MessengerSidebarControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlListHost);
            this.Controls.Add(this.pnlSearchHost);
            this.Controls.Add(this.pnlHeader);
            this.Name = "MessengerSidebarControl";
            this.Size = new System.Drawing.Size(380, 803);
            this.pnlListHost.ResumeLayout(false);
            this.pnlSearchHost.ResumeLayout(false);
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.cmsSidebar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlListHost;
        private System.Windows.Forms.FlowLayoutPanel flpConversations;
        private System.Windows.Forms.Label lblEmptyList;
        private System.Windows.Forms.Panel pnlSearchHost;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ContextMenuStrip cmsSidebar;
        private System.Windows.Forms.ToolStripMenuItem mnuArchiveView;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Timer Delay;
    }
}
