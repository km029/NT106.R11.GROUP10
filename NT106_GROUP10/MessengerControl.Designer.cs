namespace NT106_GROUP10
{
    partial class MessengerControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlRoot = new System.Windows.Forms.Panel();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.flpConversations = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlLeftHeader = new System.Windows.Forms.Panel();
            this.lblLeftSub = new System.Windows.Forms.Label();
            this.lblLeftTitle = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.flpMessages = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlEmptyChat = new System.Windows.Forms.Panel();
            this.lblEmptyChat = new System.Windows.Forms.Label();
            this.pnlComposer = new System.Windows.Forms.Panel();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.btnLike = new System.Windows.Forms.Button();
            this.btnSend = new System.Windows.Forms.Button();
            this.pnlHeaderDivider = new System.Windows.Forms.Panel();
            this.pnlChatHeader = new System.Windows.Forms.Panel();
            this.lblChatSub = new System.Windows.Forms.Label();
            this.lblChatName = new System.Windows.Forms.Label();
            this.picChatAvatar = new System.Windows.Forms.PictureBox();
            this.tmrRefresh = new System.Windows.Forms.Timer(this.components);
            this.pnlRoot.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.pnlLeftHeader.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlEmptyChat.SuspendLayout();
            this.pnlComposer.SuspendLayout();
            this.pnlChatHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picChatAvatar)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlRoot
            // 
            this.pnlRoot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlRoot.Controls.Add(this.splitContainer);
            this.pnlRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRoot.Location = new System.Drawing.Point(0, 0);
            this.pnlRoot.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlRoot.Name = "pnlRoot";
            this.pnlRoot.Size = new System.Drawing.Size(1920, 1231);
            this.pnlRoot.TabIndex = 0;
            // 
            // splitContainer
            // 
            this.splitContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(235)))));
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer.IsSplitterFixed = true;
            this.splitContainer.Location = new System.Drawing.Point(0, 0);
            this.splitContainer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.BackColor = System.Drawing.Color.White;
            this.splitContainer.Panel1.Controls.Add(this.pnlLeft);
            this.splitContainer.Panel1MinSize = 300;
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.BackColor = System.Drawing.Color.White;
            this.splitContainer.Panel2.Controls.Add(this.pnlRight);
            this.splitContainer.Panel2MinSize = 420;
            this.splitContainer.Size = new System.Drawing.Size(1920, 1231);
            this.splitContainer.SplitterDistance = 340;
            this.splitContainer.SplitterWidth = 2;
            this.splitContainer.TabIndex = 0;
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.Controls.Add(this.flpConversations);
            this.pnlLeft.Controls.Add(this.pnlSearch);
            this.pnlLeft.Controls.Add(this.pnlLeftHeader);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(24, 25, 24, 18);
            this.pnlLeft.Size = new System.Drawing.Size(340, 1231);
            this.pnlLeft.TabIndex = 0;
            // 
            // flpConversations
            // 
            this.flpConversations.AutoScroll = true;
            this.flpConversations.BackColor = System.Drawing.Color.White;
            this.flpConversations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpConversations.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpConversations.Location = new System.Drawing.Point(24, 169);
            this.flpConversations.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.flpConversations.Name = "flpConversations";
            this.flpConversations.Padding = new System.Windows.Forms.Padding(0, 15, 0, 9);
            this.flpConversations.Size = new System.Drawing.Size(292, 1044);
            this.flpConversations.TabIndex = 2;
            this.flpConversations.WrapContents = false;
            // 
            // pnlSearch
            // 
            this.pnlSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Location = new System.Drawing.Point(24, 111);
            this.pnlSearch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Padding = new System.Windows.Forms.Padding(18, 14, 18, 12);
            this.pnlSearch.Size = new System.Drawing.Size(292, 58);
            this.pnlSearch.TabIndex = 1;
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.txtSearch.Location = new System.Drawing.Point(18, 14);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(256, 26);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.Text = "Tìm kiếm trên Messenger";
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.Enter += new System.EventHandler(this.txtSearch_Enter);
            this.txtSearch.Leave += new System.EventHandler(this.txtSearch_Leave);
            // 
            // pnlLeftHeader
            // 
            this.pnlLeftHeader.BackColor = System.Drawing.Color.White;
            this.pnlLeftHeader.Controls.Add(this.lblLeftSub);
            this.pnlLeftHeader.Controls.Add(this.lblLeftTitle);
            this.pnlLeftHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLeftHeader.Location = new System.Drawing.Point(24, 25);
            this.pnlLeftHeader.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlLeftHeader.Name = "pnlLeftHeader";
            this.pnlLeftHeader.Size = new System.Drawing.Size(292, 86);
            this.pnlLeftHeader.TabIndex = 0;
            // 
            // lblLeftSub
            // 
            this.lblLeftSub.AutoSize = true;
            this.lblLeftSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLeftSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblLeftSub.Location = new System.Drawing.Point(3, 52);
            this.lblLeftSub.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLeftSub.Name = "lblLeftSub";
            this.lblLeftSub.Size = new System.Drawing.Size(253, 25);
            this.lblLeftSub.TabIndex = 1;
            this.lblLeftSub.Text = "Trò chuyện với bạn bè của bạn";
            // 
            // lblLeftTitle
            // 
            this.lblLeftTitle.AutoSize = true;
            this.lblLeftTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblLeftTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblLeftTitle.Location = new System.Drawing.Point(0, 0);
            this.lblLeftTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLeftTitle.Name = "lblLeftTitle";
            this.lblLeftTitle.Size = new System.Drawing.Size(192, 48);
            this.lblLeftTitle.TabIndex = 0;
            this.lblLeftTitle.Text = "Đoạn chat";
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.flpMessages);
            this.pnlRight.Controls.Add(this.pnlEmptyChat);
            this.pnlRight.Controls.Add(this.pnlComposer);
            this.pnlRight.Controls.Add(this.pnlHeaderDivider);
            this.pnlRight.Controls.Add(this.pnlChatHeader);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(0, 0);
            this.pnlRight.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(1578, 1231);
            this.pnlRight.TabIndex = 0;
            // 
            // flpMessages
            // 
            this.flpMessages.AutoScroll = true;
            this.flpMessages.BackColor = System.Drawing.Color.White;
            this.flpMessages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMessages.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMessages.Location = new System.Drawing.Point(0, 107);
            this.flpMessages.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.flpMessages.Name = "flpMessages";
            this.flpMessages.Padding = new System.Windows.Forms.Padding(30, 22, 30, 22);
            this.flpMessages.Size = new System.Drawing.Size(1578, 1019);
            this.flpMessages.TabIndex = 3;
            this.flpMessages.WrapContents = false;
            // 
            // pnlEmptyChat
            // 
            this.pnlEmptyChat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlEmptyChat.Controls.Add(this.lblEmptyChat);
            this.pnlEmptyChat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmptyChat.Location = new System.Drawing.Point(0, 107);
            this.pnlEmptyChat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlEmptyChat.Name = "pnlEmptyChat";
            this.pnlEmptyChat.Size = new System.Drawing.Size(1578, 1019);
            this.pnlEmptyChat.TabIndex = 4;
            // 
            // lblEmptyChat
            // 
            this.lblEmptyChat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmptyChat.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblEmptyChat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblEmptyChat.Location = new System.Drawing.Point(0, 0);
            this.lblEmptyChat.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmptyChat.Name = "lblEmptyChat";
            this.lblEmptyChat.Size = new System.Drawing.Size(1578, 1019);
            this.lblEmptyChat.TabIndex = 0;
            this.lblEmptyChat.Text = "Chọn một đoạn chat để bắt đầu nhắn tin.";
            this.lblEmptyChat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlComposer
            // 
            this.pnlComposer.BackColor = System.Drawing.Color.White;
            this.pnlComposer.Controls.Add(this.txtMessage);
            this.pnlComposer.Controls.Add(this.btnLike);
            this.pnlComposer.Controls.Add(this.btnSend);
            this.pnlComposer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlComposer.Location = new System.Drawing.Point(0, 1126);
            this.pnlComposer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlComposer.Name = "pnlComposer";
            this.pnlComposer.Padding = new System.Windows.Forms.Padding(24, 22, 24, 22);
            this.pnlComposer.Size = new System.Drawing.Size(1578, 105);
            this.pnlComposer.TabIndex = 2;
            // 
            // txtMessage
            // 
            this.txtMessage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.txtMessage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMessage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.txtMessage.Location = new System.Drawing.Point(36, 32);
            this.txtMessage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMessage.Multiline = true;
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.Size = new System.Drawing.Size(1310, 40);
            this.txtMessage.TabIndex = 1;
            this.txtMessage.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMessage_KeyDown);
            // 
            // btnLike
            // 
            this.btnLike.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLike.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.btnLike.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLike.FlatAppearance.BorderSize = 0;
            this.btnLike.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLike.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnLike.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(132)))), ((int)(((byte)(255)))));
            this.btnLike.Location = new System.Drawing.Point(1361, 25);
            this.btnLike.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnLike.Name = "btnLike";
            this.btnLike.Size = new System.Drawing.Size(57, 55);
            this.btnLike.TabIndex = 0;
            this.btnLike.Text = "👍";
            this.btnLike.UseVisualStyleBackColor = false;
            this.btnLike.Click += new System.EventHandler(this.btnLike_Click);
            // 
            // btnSend
            // 
            this.btnSend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(132)))), ((int)(((byte)(255)))));
            this.btnSend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSend.FlatAppearance.BorderSize = 0;
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Location = new System.Drawing.Point(1430, 25);
            this.btnSend.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(123, 55);
            this.btnSend.TabIndex = 2;
            this.btnSend.Text = "Gửi";
            this.btnSend.UseVisualStyleBackColor = false;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // pnlHeaderDivider
            // 
            this.pnlHeaderDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(235)))));
            this.pnlHeaderDivider.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderDivider.Location = new System.Drawing.Point(0, 105);
            this.pnlHeaderDivider.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlHeaderDivider.Name = "pnlHeaderDivider";
            this.pnlHeaderDivider.Size = new System.Drawing.Size(1578, 2);
            this.pnlHeaderDivider.TabIndex = 1;
            // 
            // pnlChatHeader
            // 
            this.pnlChatHeader.BackColor = System.Drawing.Color.White;
            this.pnlChatHeader.Controls.Add(this.lblChatSub);
            this.pnlChatHeader.Controls.Add(this.lblChatName);
            this.pnlChatHeader.Controls.Add(this.picChatAvatar);
            this.pnlChatHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlChatHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlChatHeader.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlChatHeader.Name = "pnlChatHeader";
            this.pnlChatHeader.Size = new System.Drawing.Size(1578, 105);
            this.pnlChatHeader.TabIndex = 0;
            // 
            // lblChatSub
            // 
            this.lblChatSub.AutoSize = true;
            this.lblChatSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblChatSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblChatSub.Location = new System.Drawing.Point(105, 55);
            this.lblChatSub.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChatSub.Name = "lblChatSub";
            this.lblChatSub.Size = new System.Drawing.Size(224, 23);
            this.lblChatSub.TabIndex = 2;
            this.lblChatSub.Text = "Chọn một người để bắt đầu";
            // 
            // lblChatName
            // 
            this.lblChatName.AutoSize = true;
            this.lblChatName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblChatName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblChatName.Location = new System.Drawing.Point(105, 22);
            this.lblChatName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChatName.Name = "lblChatName";
            this.lblChatName.Size = new System.Drawing.Size(174, 30);
            this.lblChatName.TabIndex = 1;
            this.lblChatName.Text = "Chưa chọn chat";
            // 
            // picChatAvatar
            // 
            this.picChatAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(235)))));
            this.picChatAvatar.Location = new System.Drawing.Point(30, 22);
            this.picChatAvatar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.picChatAvatar.Name = "picChatAvatar";
            this.picChatAvatar.Size = new System.Drawing.Size(60, 62);
            this.picChatAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picChatAvatar.TabIndex = 0;
            this.picChatAvatar.TabStop = false;
            // 
            // tmrRefresh
            // 
            this.tmrRefresh.Interval = 3000;
            this.tmrRefresh.Tick += new System.EventHandler(this.tmrRefresh_Tick);
            // 
            // MessengerControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlRoot);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "MessengerControl";
            this.Size = new System.Drawing.Size(1920, 1231);
            this.Load += new System.EventHandler(this.MessengerControl_Load);
            this.pnlRoot.ResumeLayout(false);
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.pnlLeft.ResumeLayout(false);
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlLeftHeader.ResumeLayout(false);
            this.pnlLeftHeader.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.pnlEmptyChat.ResumeLayout(false);
            this.pnlComposer.ResumeLayout(false);
            this.pnlComposer.PerformLayout();
            this.pnlChatHeader.ResumeLayout(false);
            this.pnlChatHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picChatAvatar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlRoot;
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.FlowLayoutPanel flpConversations;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Panel pnlLeftHeader;
        private System.Windows.Forms.Label lblLeftTitle;
        private System.Windows.Forms.Label lblLeftSub;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.FlowLayoutPanel flpMessages;
        private System.Windows.Forms.Panel pnlEmptyChat;
        private System.Windows.Forms.Label lblEmptyChat;
        private System.Windows.Forms.Panel pnlComposer;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnLike;
        private System.Windows.Forms.Panel pnlChatHeader;
        private System.Windows.Forms.Label lblChatSub;
        private System.Windows.Forms.Label lblChatName;
        private System.Windows.Forms.PictureBox picChatAvatar;
        private System.Windows.Forms.Panel pnlHeaderDivider;
        private System.Windows.Forms.Timer tmrRefresh;
    }
}