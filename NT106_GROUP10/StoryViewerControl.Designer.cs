namespace NT106_GROUP10
{
    partial class StoryViewerControl
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Panel pnlMediaHost;
        private System.Windows.Forms.PictureBox picImage;
        private System.Windows.Forms.Panel pnlVideoHost;
        private System.Windows.Forms.Panel pnlCardTop;
        private System.Windows.Forms.Panel pnlProgressBar;
        private System.Windows.Forms.PictureBox picAvatar;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Panel pnlStoryBottom;
        private System.Windows.Forms.Label lblStoryLikes;
        private System.Windows.Forms.Label btnLikeStory;
        private System.Windows.Forms.Timer timer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.pnlMediaHost = new System.Windows.Forms.Panel();
            this.picImage = new System.Windows.Forms.PictureBox();
            this.pnlVideoHost = new System.Windows.Forms.Panel();
            this.pnlStoryBottom = new System.Windows.Forms.Panel();
            this.btnLikeStory = new System.Windows.Forms.Label();
            this.lblStoryLikes = new System.Windows.Forms.Label();
            this.pnlCardTop = new System.Windows.Forms.Panel();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.picAvatar = new System.Windows.Forms.PictureBox();
            this.pnlProgressBar = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnPrev = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.pnlCard.SuspendLayout();
            this.pnlMediaHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picImage)).BeginInit();
            this.pnlStoryBottom.SuspendLayout();
            this.pnlCardTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.pnlCard.Controls.Add(this.pnlMediaHost);
            this.pnlCard.Controls.Add(this.pnlStoryBottom);
            this.pnlCard.Controls.Add(this.pnlCardTop);
            this.pnlCard.Location = new System.Drawing.Point(250, 28);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(380, 660);
            this.pnlCard.TabIndex = 0;
            // 
            // pnlMediaHost
            // 
            this.pnlMediaHost.BackColor = System.Drawing.Color.Black;
            this.pnlMediaHost.Controls.Add(this.picImage);
            this.pnlMediaHost.Controls.Add(this.pnlVideoHost);
            this.pnlMediaHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMediaHost.Location = new System.Drawing.Point(0, 64);
            this.pnlMediaHost.Name = "pnlMediaHost";
            this.pnlMediaHost.Size = new System.Drawing.Size(380, 546);
            this.pnlMediaHost.TabIndex = 2;
            // 
            // picImage
            // 
            this.picImage.BackColor = System.Drawing.Color.Black;
            this.picImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picImage.Location = new System.Drawing.Point(0, 0);
            this.picImage.Name = "picImage";
            this.picImage.Size = new System.Drawing.Size(380, 546);
            this.picImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picImage.TabIndex = 0;
            this.picImage.TabStop = false;
            // 
            // pnlVideoHost
            // 
            this.pnlVideoHost.BackColor = System.Drawing.Color.Black;
            this.pnlVideoHost.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlVideoHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlVideoHost.Location = new System.Drawing.Point(0, 0);
            this.pnlVideoHost.Name = "pnlVideoHost";
            this.pnlVideoHost.Size = new System.Drawing.Size(380, 546);
            this.pnlVideoHost.TabIndex = 1;
            this.pnlVideoHost.Visible = false;
            // 
            // pnlStoryBottom
            // 
            this.pnlStoryBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.pnlStoryBottom.Controls.Add(this.btnLikeStory);
            this.pnlStoryBottom.Controls.Add(this.lblStoryLikes);
            this.pnlStoryBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStoryBottom.Location = new System.Drawing.Point(0, 610);
            this.pnlStoryBottom.Name = "pnlStoryBottom";
            this.pnlStoryBottom.Size = new System.Drawing.Size(380, 50);
            this.pnlStoryBottom.TabIndex = 1;
            // 
            // btnLikeStory
            // 
            this.btnLikeStory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLikeStory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.btnLikeStory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLikeStory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLikeStory.ForeColor = System.Drawing.Color.White;
            this.btnLikeStory.Location = new System.Drawing.Point(248, 8);
            this.btnLikeStory.Name = "btnLikeStory";
            this.btnLikeStory.Size = new System.Drawing.Size(118, 34);
            this.btnLikeStory.TabIndex = 1;
            this.btnLikeStory.Text = "🤍 Thích";
            this.btnLikeStory.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStoryLikes
            // 
            this.lblStoryLikes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.lblStoryLikes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStoryLikes.ForeColor = System.Drawing.Color.White;
            this.lblStoryLikes.Location = new System.Drawing.Point(14, 8);
            this.lblStoryLikes.Name = "lblStoryLikes";
            this.lblStoryLikes.Size = new System.Drawing.Size(145, 34);
            this.lblStoryLikes.TabIndex = 0;
            this.lblStoryLikes.Text = "❤️ 0 lượt thích";
            this.lblStoryLikes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCardTop
            // 
            this.pnlCardTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.pnlCardTop.Controls.Add(this.btnDelete);
            this.pnlCardTop.Controls.Add(this.btnPause);
            this.pnlCardTop.Controls.Add(this.lblTime);
            this.pnlCardTop.Controls.Add(this.lblAuthor);
            this.pnlCardTop.Controls.Add(this.picAvatar);
            this.pnlCardTop.Controls.Add(this.pnlProgressBar);
            this.pnlCardTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCardTop.Location = new System.Drawing.Point(0, 0);
            this.pnlCardTop.Name = "pnlCardTop";
            this.pnlCardTop.Size = new System.Drawing.Size(380, 64);
            this.pnlCardTop.TabIndex = 0;
            // 
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(35)))), ((int)(((byte)(45)))));
            this.btnDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(300, 22);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(32, 32);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "🗑";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnPause
            // 
            this.btnPause.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPause.BackColor = System.Drawing.Color.Transparent;
            this.btnPause.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPause.FlatAppearance.BorderSize = 0;
            this.btnPause.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnPause.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.btnPause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPause.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPause.ForeColor = System.Drawing.Color.White;
            this.btnPause.Location = new System.Drawing.Point(336, 22);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(32, 32);
            this.btnPause.TabIndex = 4;
            this.btnPause.Text = "⏸";
            this.btnPause.UseVisualStyleBackColor = false;
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTime.ForeColor = System.Drawing.Color.Silver;
            this.lblTime.Location = new System.Drawing.Point(58, 39);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(56, 13);
            this.lblTime.TabIndex = 3;
            this.lblTime.Text = "Vừa xong";
            // 
            // lblAuthor
            // 
            this.lblAuthor.AutoSize = true;
            this.lblAuthor.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAuthor.ForeColor = System.Drawing.Color.White;
            this.lblAuthor.Location = new System.Drawing.Point(58, 20);
            this.lblAuthor.Name = "lblAuthor";
            this.lblAuthor.Size = new System.Drawing.Size(82, 17);
            this.lblAuthor.TabIndex = 2;
            this.lblAuthor.Text = "Người đăng";
            // 
            // picAvatar
            // 
            this.picAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.picAvatar.Location = new System.Drawing.Point(14, 20);
            this.picAvatar.Name = "picAvatar";
            this.picAvatar.Size = new System.Drawing.Size(36, 36);
            this.picAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAvatar.TabIndex = 1;
            this.picAvatar.TabStop = false;
            // 
            // pnlProgressBar
            // 
            this.pnlProgressBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlProgressBar.BackColor = System.Drawing.Color.Transparent;
            this.pnlProgressBar.Location = new System.Drawing.Point(12, 10);
            this.pnlProgressBar.Name = "pnlProgressBar";
            this.pnlProgressBar.Size = new System.Drawing.Size(356, 3);
            this.pnlProgressBar.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(840, 20);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(40, 40);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "✕";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // btnPrev
            // 
            this.btnPrev.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnPrev.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrev.FlatAppearance.BorderSize = 0;
            this.btnPrev.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrev.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnPrev.ForeColor = System.Drawing.Color.White;
            this.btnPrev.Location = new System.Drawing.Point(188, 336);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(44, 44);
            this.btnPrev.TabIndex = 2;
            this.btnPrev.Text = "<";
            this.btnPrev.UseVisualStyleBackColor = false;
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(648, 336);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(44, 44);
            this.btnNext.TabIndex = 3;
            this.btnNext.Text = ">";
            this.btnNext.UseVisualStyleBackColor = false;
            // 
            // timer
            // 
            this.timer.Interval = 50;
            // 
            // StoryViewerControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnPrev);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pnlCard);
            this.Name = "StoryViewerControl";
            this.Size = new System.Drawing.Size(900, 720);
            this.pnlCard.ResumeLayout(false);
            this.pnlMediaHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picImage)).EndInit();
            this.pnlStoryBottom.ResumeLayout(false);
            this.pnlCardTop.ResumeLayout(false);
            this.pnlCardTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).EndInit();
            this.ResumeLayout(false);

        }
    }
}