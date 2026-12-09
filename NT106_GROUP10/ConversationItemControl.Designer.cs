namespace NT106_GROUP10
{
    partial class ConversationItemControl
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
            this.picAvatar = new System.Windows.Forms.PictureBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblPreview = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.pnlUnreadDot = new System.Windows.Forms.Panel();
            this.btnMore = new System.Windows.Forms.Button();
            this.cmsItem = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuCall = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVideo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.mnuArchiveItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDeleteItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).BeginInit();
            this.cmsItem.SuspendLayout();
            this.SuspendLayout();
            // 
            // picAvatar
            // 
            this.picAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(235)))));
            this.picAvatar.Location = new System.Drawing.Point(8, 10);
            this.picAvatar.Name = "picAvatar";
            this.picAvatar.Size = new System.Drawing.Size(48, 48);
            this.picAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAvatar.TabIndex = 0;
            this.picAvatar.TabStop = false;
            // 
            // lblName
            // 
            this.lblName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblName.AutoEllipsis = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblName.Location = new System.Drawing.Point(64, 12);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(210, 20);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Tên người dùng";
            // 
            // lblPreview
            // 
            this.lblPreview.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPreview.AutoEllipsis = true;
            this.lblPreview.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblPreview.Location = new System.Drawing.Point(64, 35);
            this.lblPreview.Name = "lblPreview";
            this.lblPreview.Size = new System.Drawing.Size(210, 18);
            this.lblPreview.TabIndex = 2;
            this.lblPreview.Text = "Bắt đầu cuộc trò chuyện";
            // 
            // lblTime
            // 
            this.lblTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblTime.Location = new System.Drawing.Point(280, 13);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(60, 16);
            this.lblTime.TabIndex = 3;
            this.lblTime.Text = "10:00";
            this.lblTime.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // pnlUnreadDot
            // 
            this.pnlUnreadDot.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlUnreadDot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(102)))), ((int)(((byte)(255)))));
            this.pnlUnreadDot.Location = new System.Drawing.Point(334, 40);
            this.pnlUnreadDot.Name = "pnlUnreadDot";
            this.pnlUnreadDot.Size = new System.Drawing.Size(10, 10);
            this.pnlUnreadDot.TabIndex = 4;
            this.pnlUnreadDot.Visible = false;
            // 
            // btnMore
            // 
            this.btnMore.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMore.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.btnMore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMore.FlatAppearance.BorderSize = 0;
            this.btnMore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMore.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnMore.Location = new System.Drawing.Point(314, 19);
            this.btnMore.Name = "btnMore";
            this.btnMore.Size = new System.Drawing.Size(30, 30);
            this.btnMore.TabIndex = 5;
            this.btnMore.TabStop = false;
            this.btnMore.Text = "⋯";
            this.btnMore.UseVisualStyleBackColor = false;
            this.btnMore.Visible = false;
            this.btnMore.Click += new System.EventHandler(this.btnMore_Click);
            // 
            // cmsItem
            // 
            this.cmsItem.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsItem.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuCall,
            this.mnuVideo,
            this.mnuSeparator,
            this.mnuArchiveItem,
            this.mnuDeleteItem});
            this.cmsItem.Name = "cmsItem";
            this.cmsItem.Size = new System.Drawing.Size(181, 120);
            this.cmsItem.Closed += new System.Windows.Forms.ToolStripDropDownClosedEventHandler(this.cmsItem_Closed);
            // 
            // mnuCall
            // 
            this.mnuCall.Name = "mnuCall";
            this.mnuCall.Size = new System.Drawing.Size(180, 22);
            this.mnuCall.Text = "Gọi điện thoại";
            this.mnuCall.Click += new System.EventHandler(this.mnuCall_Click);
            // 
            // mnuVideo
            // 
            this.mnuVideo.Name = "mnuVideo";
            this.mnuVideo.Size = new System.Drawing.Size(180, 22);
            this.mnuVideo.Text = "Gọi video";
            this.mnuVideo.Click += new System.EventHandler(this.mnuVideo_Click);
            // 
            // mnuSeparator
            // 
            this.mnuSeparator.Name = "mnuSeparator";
            this.mnuSeparator.Size = new System.Drawing.Size(177, 6);
            // 
            // mnuArchiveItem
            // 
            this.mnuArchiveItem.Name = "mnuArchiveItem";
            this.mnuArchiveItem.Size = new System.Drawing.Size(180, 22);
            this.mnuArchiveItem.Text = "Lưu trữ";
            this.mnuArchiveItem.Click += new System.EventHandler(this.mnuArchiveItem_Click);
            // 
            // mnuDeleteItem
            // 
            this.mnuDeleteItem.Name = "mnuDeleteItem";
            this.mnuDeleteItem.Size = new System.Drawing.Size(180, 22);
            this.mnuDeleteItem.Text = "Xóa tin nhắn";
            this.mnuDeleteItem.Click += new System.EventHandler(this.mnuDeleteItem_Click);
            // 
            // ConversationItemControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnMore);
            this.Controls.Add(this.pnlUnreadDot);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.lblPreview);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.picAvatar);
            this.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.Name = "ConversationItemControl";
            this.Size = new System.Drawing.Size(356, 68);
            this.cmsItem.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picAvatar;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblPreview;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Panel pnlUnreadDot;
        private System.Windows.Forms.Button btnMore;
        private System.Windows.Forms.ContextMenuStrip cmsItem;
        private System.Windows.Forms.ToolStripMenuItem mnuCall;
        private System.Windows.Forms.ToolStripMenuItem mnuVideo;
        private System.Windows.Forms.ToolStripSeparator mnuSeparator;
        private System.Windows.Forms.ToolStripMenuItem mnuArchiveItem;
        private System.Windows.Forms.ToolStripMenuItem mnuDeleteItem;
    }
}
