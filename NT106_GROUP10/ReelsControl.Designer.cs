namespace NT106_GROUP10
{
    partial class ReelsControl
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
            this.Card = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnOpenLiked = new System.Windows.Forms.Button();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.picAvatar = new System.Windows.Forms.PictureBox();
            this.btnLike = new System.Windows.Forms.Button();
            this.lblLikeCount = new System.Windows.Forms.Label();
            this.btnPrev = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.lblAuthorName = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblCaption = new System.Windows.Forms.Label();
            this.pnlVideoHost = new System.Windows.Forms.Panel();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.Card.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).BeginInit();
            this.pnlVideoHost.SuspendLayout();
            this.SuspendLayout();
            // 
            // Card
            // 
            this.Card.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.Card.BackColor = System.Drawing.Color.White;
            this.Card.Controls.Add(this.lblTitle);
            this.Card.Controls.Add(this.btnOpenLiked);
            this.Card.Controls.Add(this.pnlDivider);
            this.Card.Controls.Add(this.picAvatar);
            this.Card.Controls.Add(this.btnLike);
            this.Card.Controls.Add(this.lblLikeCount);
            this.Card.Controls.Add(this.btnPrev);
            this.Card.Controls.Add(this.btnNext);
            this.Card.Controls.Add(this.lblAuthorName);
            this.Card.Controls.Add(this.lblTime);
            this.Card.Controls.Add(this.lblCaption);
            this.Card.Controls.Add(this.pnlVideoHost);
            this.Card.Location = new System.Drawing.Point(290, 0);
            this.Card.Margin = new System.Windows.Forms.Padding(2);
            this.Card.Name = "Card";
            this.Card.Size = new System.Drawing.Size(540, 840);
            this.Card.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(24, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(148, 35);
            this.lblTitle.TabIndex = 14;
            this.lblTitle.Text = "Video ngắn";
            // 
            // btnOpenLiked
            // 
            this.btnOpenLiked.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpenLiked.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(241)))), ((int)(((byte)(242)))));
            this.btnOpenLiked.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOpenLiked.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(205)))), ((int)(((byte)(211)))));
            this.btnOpenLiked.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenLiked.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOpenLiked.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(29)))), ((int)(((byte)(72)))));
            this.btnOpenLiked.Location = new System.Drawing.Point(356, 11);
            this.btnOpenLiked.Name = "btnOpenLiked";
            this.btnOpenLiked.Size = new System.Drawing.Size(165, 32);
            this.btnOpenLiked.TabIndex = 0;
            this.btnOpenLiked.Text = "❤️ Video đã tim";
            this.btnOpenLiked.UseVisualStyleBackColor = false;
            this.btnOpenLiked.Click += new System.EventHandler(this.btnOpenLiked_Click);
            // 
            // pnlDivider
            // 
            this.pnlDivider.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pnlDivider.Location = new System.Drawing.Point(0, 54);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(540, 1);
            this.pnlDivider.TabIndex = 15;
            // 
            // picAvatar
            // 
            this.picAvatar.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.picAvatar.Location = new System.Drawing.Point(432, 212);
            this.picAvatar.Name = "picAvatar";
            this.picAvatar.Size = new System.Drawing.Size(48, 48);
            this.picAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAvatar.TabIndex = 6;
            this.picAvatar.TabStop = false;
            // 
            // btnLike
            // 
            this.btnLike.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnLike.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnLike.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLike.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnLike.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLike.Font = new System.Drawing.Font("Segoe UI Emoji", 15F);
            this.btnLike.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(29)))), ((int)(((byte)(72)))));
            this.btnLike.Location = new System.Drawing.Point(432, 278);
            this.btnLike.Name = "btnLike";
            this.btnLike.Size = new System.Drawing.Size(48, 48);
            this.btnLike.TabIndex = 7;
            this.btnLike.Text = "🤍";
            this.btnLike.UseVisualStyleBackColor = false;
            this.btnLike.Click += new System.EventHandler(this.btnLike_Click);
            // 
            // lblLikeCount
            // 
            this.lblLikeCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblLikeCount.BackColor = System.Drawing.Color.White;
            this.lblLikeCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLikeCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblLikeCount.Location = new System.Drawing.Point(427, 329);
            this.lblLikeCount.Name = "lblLikeCount";
            this.lblLikeCount.Size = new System.Drawing.Size(60, 22);
            this.lblLikeCount.TabIndex = 8;
            this.lblLikeCount.Text = "0";
            this.lblLikeCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPrev
            // 
            this.btnPrev.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPrev.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnPrev.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrev.FlatAppearance.BorderSize = 0;
            this.btnPrev.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrev.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPrev.ForeColor = System.Drawing.Color.White;
            this.btnPrev.Location = new System.Drawing.Point(436, 368);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(44, 44);
            this.btnPrev.TabIndex = 9;
            this.btnPrev.Text = "▲";
            this.btnPrev.UseVisualStyleBackColor = false;
            this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
            // 
            // btnNext
            // 
            this.btnNext.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(436, 432);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(44, 44);
            this.btnNext.TabIndex = 10;
            this.btnNext.Text = "▼";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // lblAuthorName
            // 
            this.lblAuthorName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblAuthorName.AutoSize = true;
            this.lblAuthorName.BackColor = System.Drawing.Color.White;
            this.lblAuthorName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblAuthorName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblAuthorName.Location = new System.Drawing.Point(51, 744);
            this.lblAuthorName.Name = "lblAuthorName";
            this.lblAuthorName.Size = new System.Drawing.Size(128, 30);
            this.lblAuthorName.TabIndex = 11;
            this.lblAuthorName.Text = "@username";
            // 
            // lblTime
            // 
            this.lblTime.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTime.AutoSize = true;
            this.lblTime.BackColor = System.Drawing.Color.White;
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTime.Location = new System.Drawing.Point(57, 721);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(81, 23);
            this.lblTime.TabIndex = 12;
            this.lblTime.Text = "Thời gian";
            // 
            // lblCaption
            // 
            this.lblCaption.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblCaption.AutoEllipsis = true;
            this.lblCaption.BackColor = System.Drawing.Color.White;
            this.lblCaption.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblCaption.Location = new System.Drawing.Point(56, 784);
            this.lblCaption.Name = "lblCaption";
            this.lblCaption.Size = new System.Drawing.Size(360, 44);
            this.lblCaption.TabIndex = 13;
            this.lblCaption.Text = "Mô tả video...";
            // 
            // pnlVideoHost
            // 
            this.pnlVideoHost.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlVideoHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlVideoHost.Controls.Add(this.lblEmpty);
            this.pnlVideoHost.Location = new System.Drawing.Point(56, 70);
            this.pnlVideoHost.Name = "pnlVideoHost";
            this.pnlVideoHost.Size = new System.Drawing.Size(360, 640);
            this.pnlVideoHost.TabIndex = 5;
            // 
            // lblEmpty
            // 
            this.lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmpty.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblEmpty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblEmpty.Location = new System.Drawing.Point(0, 0);
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.Size = new System.Drawing.Size(360, 640);
            this.lblEmpty.TabIndex = 16;
            this.lblEmpty.Text = "Đang tải video...";
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmpty.Visible = false;
            // 
            // ReelsControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.Card);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ReelsControl";
            this.Size = new System.Drawing.Size(1120, 840);
            this.Card.ResumeLayout(false);
            this.Card.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).EndInit();
            this.pnlVideoHost.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Panel Card;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlDivider;
        public System.Windows.Forms.Label lblTime;
        public System.Windows.Forms.Button btnOpenLiked;
        public System.Windows.Forms.Panel pnlVideoHost;
        public System.Windows.Forms.Label lblCaption;
        public System.Windows.Forms.Label lblLikeCount;
        public System.Windows.Forms.Button btnLike;
        public System.Windows.Forms.PictureBox picAvatar;
        public System.Windows.Forms.Label lblAuthorName;
        public System.Windows.Forms.Button btnNext;
        public System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Label lblEmpty;
    }
}