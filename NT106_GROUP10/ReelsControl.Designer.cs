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
            this.btnUpload = new System.Windows.Forms.Button();
            this.btnOpenLiked = new System.Windows.Forms.Button();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.picAvatar = new System.Windows.Forms.PictureBox();
            this.btnLike = new System.Windows.Forms.Button();
            this.lblLikeCount = new System.Windows.Forms.Label();
            this.btnPrev = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblAuthorName = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblDuration = new System.Windows.Forms.Label();
            this.lblCaption = new System.Windows.Forms.Label();
            this.picProgressBar = new System.Windows.Forms.PictureBox();
            this.pnlVideoHost = new System.Windows.Forms.Panel();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.Card.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProgressBar)).BeginInit();
            this.pnlVideoHost.SuspendLayout();
            this.SuspendLayout();
            // 
            // Card
            // 
            this.Card.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.Card.BackColor = System.Drawing.Color.White;
            this.Card.Controls.Add(this.lblTitle);
            this.Card.Controls.Add(this.btnUpload);
            this.Card.Controls.Add(this.btnOpenLiked);
            this.Card.Controls.Add(this.pnlDivider);
            this.Card.Controls.Add(this.picAvatar);
            this.Card.Controls.Add(this.btnLike);
            this.Card.Controls.Add(this.lblLikeCount);
            this.Card.Controls.Add(this.btnPrev);
            this.Card.Controls.Add(this.btnNext);
            this.Card.Controls.Add(this.btnDelete);
            this.Card.Controls.Add(this.lblAuthorName);
            this.Card.Controls.Add(this.lblTime);
            this.Card.Controls.Add(this.lblDuration);
            this.Card.Controls.Add(this.lblCaption);
            this.Card.Controls.Add(this.picProgressBar);
            this.Card.Controls.Add(this.pnlVideoHost);
            this.Card.Location = new System.Drawing.Point(260, 0);
            this.Card.Margin = new System.Windows.Forms.Padding(2);
            this.Card.Name = "Card";
            this.Card.Size = new System.Drawing.Size(600, 840);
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
            // btnUpload
            // 
            this.btnUpload.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(149)))), ((int)(((byte)(246)))));
            this.btnUpload.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpload.FlatAppearance.BorderSize = 0;
            this.btnUpload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpload.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUpload.ForeColor = System.Drawing.Color.White;
            this.btnUpload.Location = new System.Drawing.Point(290, 11);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(128, 32);
            this.btnUpload.TabIndex = 1;
            this.btnUpload.Text = "+ Đăng video";
            this.btnUpload.UseVisualStyleBackColor = false;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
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
            this.btnOpenLiked.Location = new System.Drawing.Point(426, 11);
            this.btnOpenLiked.Name = "btnOpenLiked";
            this.btnOpenLiked.Size = new System.Drawing.Size(152, 32);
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
            this.pnlDivider.Size = new System.Drawing.Size(600, 1);
            this.pnlDivider.TabIndex = 15;
            // 
            // picAvatar
            // 
            this.picAvatar.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.picAvatar.Location = new System.Drawing.Point(466, 212);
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
            this.btnLike.Location = new System.Drawing.Point(466, 278);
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
            this.lblLikeCount.Location = new System.Drawing.Point(460, 329);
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
            this.btnPrev.Location = new System.Drawing.Point(468, 368);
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
            this.btnNext.Location = new System.Drawing.Point(468, 432);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(44, 44);
            this.btnNext.TabIndex = 10;
            this.btnNext.Text = "▼";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Emoji", 12F);
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDelete.Location = new System.Drawing.Point(468, 494);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(44, 44);
            this.btnDelete.TabIndex = 17;
            this.btnDelete.Text = "🗑";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblAuthorName
            // 
            this.lblAuthorName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblAuthorName.AutoSize = true;
            this.lblAuthorName.BackColor = System.Drawing.Color.White;
            this.lblAuthorName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblAuthorName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblAuthorName.Location = new System.Drawing.Point(84, 754);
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
            this.lblTime.Location = new System.Drawing.Point(86, 730);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(81, 23);
            this.lblTime.TabIndex = 12;
            this.lblTime.Text = "Thời gian";
            // 
            // lblDuration
            // 
            this.lblDuration.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblDuration.BackColor = System.Drawing.Color.White;
            this.lblDuration.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDuration.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDuration.Location = new System.Drawing.Point(346, 719);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(100, 18);
            this.lblDuration.TabIndex = 19;
            this.lblDuration.Text = "0:00 / 0:00";
            this.lblDuration.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCaption
            // 
            this.lblCaption.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblCaption.AutoEllipsis = true;
            this.lblCaption.BackColor = System.Drawing.Color.White;
            this.lblCaption.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblCaption.Location = new System.Drawing.Point(86, 788);
            this.lblCaption.Name = "lblCaption";
            this.lblCaption.Size = new System.Drawing.Size(360, 44);
            this.lblCaption.TabIndex = 13;
            this.lblCaption.Text = "Mô tả video...";
            // 
            // picProgressBar
            // 
            this.picProgressBar.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picProgressBar.BackColor = System.Drawing.Color.White;
            this.picProgressBar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picProgressBar.Location = new System.Drawing.Point(84, 700);
            this.picProgressBar.Name = "picProgressBar";
            this.picProgressBar.Size = new System.Drawing.Size(362, 10);
            this.picProgressBar.TabIndex = 18;
            this.picProgressBar.TabStop = false;
            // 
            // pnlVideoHost
            // 
            this.pnlVideoHost.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlVideoHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlVideoHost.Controls.Add(this.lblEmpty);
            this.pnlVideoHost.Location = new System.Drawing.Point(86, 70);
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
            this.lblEmpty.Click += new System.EventHandler(this.lblEmpty_Click);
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
            ((System.ComponentModel.ISupportInitialize)(this.picProgressBar)).EndInit();
            this.pnlVideoHost.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Panel Card;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlDivider;
        public System.Windows.Forms.Label lblTime;
        public System.Windows.Forms.Label lblDuration;
        public System.Windows.Forms.Button btnUpload;
        public System.Windows.Forms.Button btnOpenLiked;
        public System.Windows.Forms.Panel pnlVideoHost;
        public System.Windows.Forms.PictureBox picProgressBar;
        public System.Windows.Forms.Label lblCaption;
        public System.Windows.Forms.Label lblLikeCount;
        public System.Windows.Forms.Button btnLike;
        public System.Windows.Forms.PictureBox picAvatar;
        public System.Windows.Forms.Label lblAuthorName;
        public System.Windows.Forms.Button btnDelete;
        public System.Windows.Forms.Button btnNext;
        public System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Label lblEmpty;
    }
}