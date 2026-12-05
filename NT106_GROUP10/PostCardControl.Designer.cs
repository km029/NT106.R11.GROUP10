namespace NT106_GROUP10
{
    partial class PostCardControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblOptions = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblAuthorName = new System.Windows.Forms.Label();
            this.picAuthorAvatar = new System.Windows.Forms.PictureBox();
            this.pnlCaption = new System.Windows.Forms.Panel();
            this.lblCaption = new System.Windows.Forms.Label();
            this.picPostImage = new System.Windows.Forms.PictureBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblCommentStat = new System.Windows.Forms.Label();
            this.lblLikeStat = new System.Windows.Forms.Label();
            this.btnComment = new System.Windows.Forms.Button();
            this.btnLike = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAuthorAvatar)).BeginInit();
            this.pnlCaption.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPostImage)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblOptions);
            this.pnlHeader.Controls.Add(this.lblTime);
            this.pnlHeader.Controls.Add(this.lblAuthorName);
            this.pnlHeader.Controls.Add(this.picAuthorAvatar);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(1, 1);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(558, 62);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblOptions
            // 
            this.lblOptions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOptions.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblOptions.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblOptions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblOptions.Location = new System.Drawing.Point(508, 12);
            this.lblOptions.Name = "lblOptions";
            this.lblOptions.Size = new System.Drawing.Size(36, 32);
            this.lblOptions.TabIndex = 4;
            this.lblOptions.Text = "•••";
            this.lblOptions.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblTime.Location = new System.Drawing.Point(64, 33);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(79, 15);
            this.lblTime.TabIndex = 3;
            this.lblTime.Text = "Vừa xong • 🌐";
            // 
            // lblAuthorName
            // 
            this.lblAuthorName.AutoSize = true;
            this.lblAuthorName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAuthorName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblAuthorName.Location = new System.Drawing.Point(64, 12);
            this.lblAuthorName.Name = "lblAuthorName";
            this.lblAuthorName.Size = new System.Drawing.Size(89, 19);
            this.lblAuthorName.TabIndex = 1;
            this.lblAuthorName.Text = "Người dùng";
            // 
            // picAuthorAvatar
            // 
            this.picAuthorAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(235)))));
            this.picAuthorAvatar.Location = new System.Drawing.Point(16, 11);
            this.picAuthorAvatar.Name = "picAuthorAvatar";
            this.picAuthorAvatar.Size = new System.Drawing.Size(40, 40);
            this.picAuthorAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAuthorAvatar.TabIndex = 0;
            this.picAuthorAvatar.TabStop = false;
            // 
            // pnlCaption
            // 
            this.pnlCaption.BackColor = System.Drawing.Color.White;
            this.pnlCaption.Controls.Add(this.lblCaption);
            this.pnlCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCaption.Location = new System.Drawing.Point(1, 63);
            this.pnlCaption.Name = "pnlCaption";
            this.pnlCaption.Size = new System.Drawing.Size(558, 44);
            this.pnlCaption.TabIndex = 1;
            // 
            // lblCaption
            // 
            this.lblCaption.AutoSize = true;
            this.lblCaption.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblCaption.Location = new System.Drawing.Point(16, 2);
            this.lblCaption.MaximumSize = new System.Drawing.Size(526, 0);
            this.lblCaption.Name = "lblCaption";
            this.lblCaption.Size = new System.Drawing.Size(114, 19);
            this.lblCaption.TabIndex = 0;
            this.lblCaption.Text = "Nội dung bài viết";
            // 
            // picPostImage
            // 
            this.picPostImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.picPostImage.Dock = System.Windows.Forms.DockStyle.Top;
            this.picPostImage.Location = new System.Drawing.Point(1, 107);
            this.picPostImage.Name = "picPostImage";
            this.picPostImage.Size = new System.Drawing.Size(558, 340);
            this.picPostImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPostImage.TabIndex = 2;
            this.picPostImage.TabStop = false;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.White;
            this.pnlFooter.Controls.Add(this.lblCommentStat);
            this.pnlFooter.Controls.Add(this.lblLikeStat);
            this.pnlFooter.Controls.Add(this.btnComment);
            this.pnlFooter.Controls.Add(this.btnLike);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFooter.Location = new System.Drawing.Point(1, 447);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(558, 82);
            this.pnlFooter.TabIndex = 3;
            // 
            // lblCommentStat
            // 
            this.lblCommentStat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCommentStat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblCommentStat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCommentStat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblCommentStat.Location = new System.Drawing.Point(412, 10);
            this.lblCommentStat.Name = "lblCommentStat";
            this.lblCommentStat.Size = new System.Drawing.Size(130, 17);
            this.lblCommentStat.TabIndex = 3;
            this.lblCommentStat.Text = "0 bình luận";
            this.lblCommentStat.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblLikeStat
            // 
            this.lblLikeStat.AutoSize = true;
            this.lblLikeStat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLikeStat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblLikeStat.Location = new System.Drawing.Point(16, 10);
            this.lblLikeStat.Name = "lblLikeStat";
            this.lblLikeStat.Size = new System.Drawing.Size(28, 15);
            this.lblLikeStat.TabIndex = 2;
            this.lblLikeStat.Text = "👍 0";
            // 
            // btnComment
            // 
            this.btnComment.BackColor = System.Drawing.Color.White;
            this.btnComment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnComment.FlatAppearance.BorderSize = 0;
            this.btnComment.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.btnComment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComment.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnComment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.btnComment.Location = new System.Drawing.Point(282, 40);
            this.btnComment.Name = "btnComment";
            this.btnComment.Size = new System.Drawing.Size(260, 36);
            this.btnComment.TabIndex = 1;
            this.btnComment.Text = "💬  Bình luận";
            this.btnComment.UseVisualStyleBackColor = false;
            // 
            // btnLike
            // 
            this.btnLike.BackColor = System.Drawing.Color.White;
            this.btnLike.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLike.FlatAppearance.BorderSize = 0;
            this.btnLike.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.btnLike.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLike.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLike.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.btnLike.Location = new System.Drawing.Point(16, 40);
            this.btnLike.Name = "btnLike";
            this.btnLike.Size = new System.Drawing.Size(260, 36);
            this.btnLike.TabIndex = 0;
            this.btnLike.Text = "👍  Thích";
            this.btnLike.UseVisualStyleBackColor = false;
            // 
            // PostCardControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.picPostImage);
            this.Controls.Add(this.pnlCaption);
            this.Controls.Add(this.pnlHeader);
            this.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.Name = "PostCardControl";
            this.Padding = new System.Windows.Forms.Padding(1);
            this.Size = new System.Drawing.Size(560, 532);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAuthorAvatar)).EndInit();
            this.pnlCaption.ResumeLayout(false);
            this.pnlCaption.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPostImage)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblOptions;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblAuthorName;
        private System.Windows.Forms.PictureBox picAuthorAvatar;
        private System.Windows.Forms.Panel pnlCaption;
        private System.Windows.Forms.Label lblCaption;
        private System.Windows.Forms.PictureBox picPostImage;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblCommentStat;
        private System.Windows.Forms.Label lblLikeStat;
        private System.Windows.Forms.Button btnComment;
        private System.Windows.Forms.Button btnLike;
    }
}