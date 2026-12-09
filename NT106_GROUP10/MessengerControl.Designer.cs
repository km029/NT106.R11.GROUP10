namespace NT106_GROUP10
{
    partial class MessengerControl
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
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.sidebar = new NT106_GROUP10.MessengerSidebarControl();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlMessagesHost = new System.Windows.Forms.Panel();
            this.flpMessages = new System.Windows.Forms.FlowLayoutPanel();
            this.emptyChatControl = new NT106_GROUP10.ChatEmptyStateControl();
            this.composerControl = new NT106_GROUP10.ChatComposerControl();
            this.pnlHeaderDivider = new System.Windows.Forms.Panel();
            this.chatHeaderControl = new NT106_GROUP10.ChatHeaderControl();
            this.tmrRefresh = new System.Windows.Forms.Timer(this.components);
            this.cmsChatMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuArchive = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDelete = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlMessagesHost.SuspendLayout();
            this.cmsChatMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer
            // 
            this.splitContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(235)))));
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer.IsSplitterFixed = true;
            this.splitContainer.Location = new System.Drawing.Point(0, 0);
            this.splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.BackColor = System.Drawing.Color.White;
            this.splitContainer.Panel1.Controls.Add(this.sidebar);
            this.splitContainer.Panel1MinSize = 320;
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.BackColor = System.Drawing.Color.White;
            this.splitContainer.Panel2.Controls.Add(this.pnlRight);
            this.splitContainer.Panel2MinSize = 400;
            this.splitContainer.Size = new System.Drawing.Size(1122, 803);
            this.splitContainer.SplitterDistance = 380;
            this.splitContainer.SplitterWidth = 1;
            this.splitContainer.TabIndex = 0;
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.Color.White;
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(380, 803);
            this.sidebar.TabIndex = 0;
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.pnlMessagesHost);
            this.pnlRight.Controls.Add(this.composerControl);
            this.pnlRight.Controls.Add(this.pnlHeaderDivider);
            this.pnlRight.Controls.Add(this.chatHeaderControl);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(0, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(741, 803);
            this.pnlRight.TabIndex = 0;
            // 
            // pnlMessagesHost
            // 
            this.pnlMessagesHost.BackColor = System.Drawing.Color.White;
            this.pnlMessagesHost.Controls.Add(this.flpMessages);
            this.pnlMessagesHost.Controls.Add(this.emptyChatControl);
            this.pnlMessagesHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMessagesHost.Location = new System.Drawing.Point(0, 73);
            this.pnlMessagesHost.Name = "pnlMessagesHost";
            this.pnlMessagesHost.Size = new System.Drawing.Size(741, 658);
            this.pnlMessagesHost.TabIndex = 3;
            // 
            // flpMessages
            // 
            this.flpMessages.AutoScroll = true;
            this.flpMessages.BackColor = System.Drawing.Color.White;
            this.flpMessages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMessages.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMessages.Location = new System.Drawing.Point(0, 0);
            this.flpMessages.Name = "flpMessages";
            this.flpMessages.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.flpMessages.Size = new System.Drawing.Size(741, 658);
            this.flpMessages.TabIndex = 0;
            this.flpMessages.WrapContents = false;
            // 
            // emptyChatControl
            // 
            this.emptyChatControl.BackColor = System.Drawing.Color.White;
            this.emptyChatControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.emptyChatControl.Location = new System.Drawing.Point(0, 0);
            this.emptyChatControl.Name = "emptyChatControl";
            this.emptyChatControl.Size = new System.Drawing.Size(741, 658);
            this.emptyChatControl.TabIndex = 1;
            // 
            // composerControl
            // 
            this.composerControl.BackColor = System.Drawing.Color.White;
            this.composerControl.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.composerControl.Location = new System.Drawing.Point(0, 731);
            this.composerControl.Name = "composerControl";
            this.composerControl.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.composerControl.Size = new System.Drawing.Size(741, 72);
            this.composerControl.TabIndex = 2;
            // 
            // pnlHeaderDivider
            // 
            this.pnlHeaderDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(235)))));
            this.pnlHeaderDivider.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderDivider.Location = new System.Drawing.Point(0, 72);
            this.pnlHeaderDivider.Name = "pnlHeaderDivider";
            this.pnlHeaderDivider.Size = new System.Drawing.Size(741, 1);
            this.pnlHeaderDivider.TabIndex = 1;
            // 
            // chatHeaderControl
            // 
            this.chatHeaderControl.BackColor = System.Drawing.Color.White;
            this.chatHeaderControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.chatHeaderControl.Location = new System.Drawing.Point(0, 0);
            this.chatHeaderControl.Name = "chatHeaderControl";
            this.chatHeaderControl.Size = new System.Drawing.Size(741, 72);
            this.chatHeaderControl.TabIndex = 0;
            // 
            // tmrRefresh
            // 
            this.tmrRefresh.Interval = 3000;
            this.tmrRefresh.Tick += new System.EventHandler(this.tmrRefresh_Tick);
            // 
            // cmsChatMenu
            // 
            this.cmsChatMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsChatMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuArchive,
            this.mnuDelete});
            this.cmsChatMenu.Name = "cmsChatMenu";
            this.cmsChatMenu.Size = new System.Drawing.Size(181, 48);
            // 
            // mnuArchive
            // 
            this.mnuArchive.Name = "mnuArchive";
            this.mnuArchive.Size = new System.Drawing.Size(180, 22);
            this.mnuArchive.Text = "Lưu trữ đoạn chat";
            this.mnuArchive.Click += new System.EventHandler(this.mnuArchive_Click);
            // 
            // mnuDelete
            // 
            this.mnuDelete.Name = "mnuDelete";
            this.mnuDelete.Size = new System.Drawing.Size(180, 22);
            this.mnuDelete.Text = "Xóa đoạn chat";
            this.mnuDelete.Click += new System.EventHandler(this.mnuDelete_Click);
            // 
            // MessengerControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.splitContainer);
            this.Name = "MessengerControl";
            this.Size = new System.Drawing.Size(1122, 803);
            this.Load += new System.EventHandler(this.MessengerControl_Load);
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlMessagesHost.ResumeLayout(false);
            this.cmsChatMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer;
        private MessengerSidebarControl sidebar;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlMessagesHost;
        private System.Windows.Forms.FlowLayoutPanel flpMessages;
        private ChatEmptyStateControl emptyChatControl;
        private ChatComposerControl composerControl;
        private System.Windows.Forms.Panel pnlHeaderDivider;
        private ChatHeaderControl chatHeaderControl;
        private System.Windows.Forms.Timer tmrRefresh;
        private System.Windows.Forms.ContextMenuStrip cmsChatMenu;
        private System.Windows.Forms.ToolStripMenuItem mnuArchive;
        private System.Windows.Forms.ToolStripMenuItem mnuDelete;
    }
}
