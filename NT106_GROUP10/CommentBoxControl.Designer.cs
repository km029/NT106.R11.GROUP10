namespace NT106_GROUP10
{
    partial class CommentBoxControl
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlInputPill = new System.Windows.Forms.Panel();
            this.txtComment = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.picMyAvatar = new System.Windows.Forms.PictureBox();
            this.flpBody = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlPostPreview = new System.Windows.Forms.Panel();
            this.pnlPostActions = new System.Windows.Forms.Panel();
            this.btnModalCommentFocus = new System.Windows.Forms.Button();
            this.btnModalLike = new System.Windows.Forms.Button();
            this.lblPostStats = new System.Windows.Forms.Label();
            this.picPostImage = new System.Windows.Forms.PictureBox();
            this.lblPostCaption = new System.Windows.Forms.Label();
            this.lblPostTime = new System.Windows.Forms.Label();
            this.lblPostAuthorName = new System.Windows.Forms.Label();
            this.picPostAuthorAvatar = new System.Windows.Forms.PictureBox();
            this.pnlTop.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.pnlInputPill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMyAvatar)).BeginInit();
            this.flpBody.SuspendLayout();
            this.pnlPostPreview.SuspendLayout();
            this.pnlPostActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPostImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPostAuthorAvatar)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.btnClose);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(1, 1);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(618, 52);
            this.pnlTop.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(235)))));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnClose.Location = new System.Drawing.Point(570, 9);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(34, 34);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "✕";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(618, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Bài viết của Người dùng";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.White;
            this.pnlBottom.Controls.Add(this.pnlInputPill);
            this.pnlBottom.Controls.Add(this.picMyAvatar);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(1, 603);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(618, 64);
            this.pnlBottom.TabIndex = 1;
            // 
            // pnlInputPill
            // 
            this.pnlInputPill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlInputPill.Controls.Add(this.txtComment);
            this.pnlInputPill.Controls.Add(this.btnSend);
            this.pnlInputPill.Location = new System.Drawing.Point(60, 12);
            this.pnlInputPill.Name = "pnlInputPill";
            this.pnlInputPill.Padding = new System.Windows.Forms.Padding(14, 9, 6, 9);
            this.pnlInputPill.Size = new System.Drawing.Size(542, 40);
            this.pnlInputPill.TabIndex = 0;
            // 
            // txtComment
            // 
            this.txtComment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.txtComment.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtComment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtComment.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtComment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.txtComment.Location = new System.Drawing.Point(14, 9);
            this.txtComment.Name = "txtComment";
            this.txtComment.Size = new System.Drawing.Size(482, 18);
            this.txtComment.TabIndex = 0;
            // 
            // btnSend
            // 
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.btnSend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSend.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnSend.FlatAppearance.BorderSize = 0;
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(102)))), ((int)(((byte)(255)))));
            this.btnSend.Location = new System.Drawing.Point(496, 9);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(40, 22);
            this.btnSend.TabIndex = 1;
            this.btnSend.Text = "➤";
            this.btnSend.UseVisualStyleBackColor = false;
            // 
            // picMyAvatar
            // 
            this.picMyAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(235)))));
            this.picMyAvatar.Location = new System.Drawing.Point(16, 14);
            this.picMyAvatar.Name = "picMyAvatar";
            this.picMyAvatar.Size = new System.Drawing.Size(36, 36);
            this.picMyAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMyAvatar.TabIndex = 1;
            this.picMyAvatar.TabStop = false;
            // 
            // flpBody
            // 
            this.flpBody.AutoScroll = true;
            this.flpBody.BackColor = System.Drawing.Color.White;
            this.flpBody.Controls.Add(this.pnlPostPreview);
            this.flpBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpBody.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpBody.Location = new System.Drawing.Point(1, 53);
            this.flpBody.Name = "flpBody";
            this.flpBody.Padding = new System.Windows.Forms.Padding(16, 10, 16, 12);
            this.flpBody.Size = new System.Drawing.Size(618, 550);
            this.flpBody.TabIndex = 2;
            this.flpBody.WrapContents = false;
            // 
            // pnlPostPreview
            // 
            this.pnlPostPreview.BackColor = System.Drawing.Color.White;
            this.pnlPostPreview.Controls.Add(this.pnlPostActions);
            this.pnlPostPreview.Controls.Add(this.picPostImage);
            this.pnlPostPreview.Controls.Add(this.lblPostCaption);
            this.pnlPostPreview.Controls.Add(this.lblPostTime);
            this.pnlPostPreview.Controls.Add(this.lblPostAuthorName);
            this.pnlPostPreview.Controls.Add(this.picPostAuthorAvatar);
            this.pnlPostPreview.Location = new System.Drawing.Point(16, 10);
            this.pnlPostPreview.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.pnlPostPreview.Name = "pnlPostPreview";
            this.pnlPostPreview.Size = new System.Drawing.Size(570, 440);
            this.pnlPostPreview.TabIndex = 0;
            // 
            // pnlPostActions
            // 
            this.pnlPostActions.Controls.Add(this.btnModalCommentFocus);
            this.pnlPostActions.Controls.Add(this.btnModalLike);
            this.pnlPostActions.Controls.Add(this.lblPostStats);
            this.pnlPostActions.Location = new System.Drawing.Point(0, 372);
            this.pnlPostActions.Name = "pnlPostActions";
            this.pnlPostActions.Size = new System.Drawing.Size(570, 68);
            this.pnlPostActions.TabIndex = 5;
            // 
            // btnModalCommentFocus
            // 
            this.btnModalCommentFocus.BackColor = System.Drawing.Color.White;
            this.btnModalCommentFocus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModalCommentFocus.FlatAppearance.BorderSize = 0;
            this.btnModalCommentFocus.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.btnModalCommentFocus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModalCommentFocus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnModalCommentFocus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.btnModalCommentFocus.Location = new System.Drawing.Point(286, 30);
            this.btnModalCommentFocus.Name = "btnModalCommentFocus";
            this.btnModalCommentFocus.Size = new System.Drawing.Size(281, 34);
            this.btnModalCommentFocus.TabIndex = 2;
            this.btnModalCommentFocus.Text = "💬  Bình luận";
            this.btnModalCommentFocus.UseVisualStyleBackColor = false;
            // 
            // btnModalLike
            // 
            this.btnModalLike.BackColor = System.Drawing.Color.White;
            this.btnModalLike.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModalLike.FlatAppearance.BorderSize = 0;
            this.btnModalLike.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.btnModalLike.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModalLike.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnModalLike.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.btnModalLike.Location = new System.Drawing.Point(5, 30);
            this.btnModalLike.Name = "btnModalLike";
            this.btnModalLike.Size = new System.Drawing.Size(275, 34);
            this.btnModalLike.TabIndex = 1;
            this.btnModalLike.Text = "👍  Thích";
            this.btnModalLike.UseVisualStyleBackColor = false;
            // 
            // lblPostStats
            // 
            this.lblPostStats.AutoSize = true;
            this.lblPostStats.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPostStats.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblPostStats.Location = new System.Drawing.Point(2, 6);
            this.lblPostStats.Name = "lblPostStats";
            this.lblPostStats.Size = new System.Drawing.Size(110, 15);
            this.lblPostStats.TabIndex = 0;
            this.lblPostStats.Text = "👍 0   •   0 bình luận";
            // 
            // picPostImage
            // 
            this.picPostImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.picPostImage.Location = new System.Drawing.Point(0, 78);
            this.picPostImage.Name = "picPostImage";
            this.picPostImage.Size = new System.Drawing.Size(570, 290);
            this.picPostImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPostImage.TabIndex = 4;
            this.picPostImage.TabStop = false;
            // 
            // lblPostCaption
            // 
            this.lblPostCaption.AutoSize = true;
            this.lblPostCaption.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblPostCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblPostCaption.Location = new System.Drawing.Point(3, 45);
            this.lblPostCaption.MaximumSize = new System.Drawing.Size(566, 0);
            this.lblPostCaption.Name = "lblPostCaption";
            this.lblPostCaption.Size = new System.Drawing.Size(114, 19);
            this.lblPostCaption.TabIndex = 3;
            this.lblPostCaption.Text = "Nội dung bài viết";
            // 
            // lblPostTime
            // 
            this.lblPostTime.AutoSize = true;
            this.lblPostTime.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPostTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblPostTime.Location = new System.Drawing.Point(48, 24);
            this.lblPostTime.Name = "lblPostTime";
            this.lblPostTime.Size = new System.Drawing.Size(79, 15);
            this.lblPostTime.TabIndex = 2;
            this.lblPostTime.Text = "Vừa xong • 🌐";
            // 
            // lblPostAuthorName
            // 
            this.lblPostAuthorName.AutoSize = true;
            this.lblPostAuthorName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPostAuthorName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblPostAuthorName.Location = new System.Drawing.Point(48, 3);
            this.lblPostAuthorName.Name = "lblPostAuthorName";
            this.lblPostAuthorName.Size = new System.Drawing.Size(89, 19);
            this.lblPostAuthorName.TabIndex = 1;
            this.lblPostAuthorName.Text = "Người dùng";
            // 
            // picPostAuthorAvatar
            // 
            this.picPostAuthorAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(235)))));
            this.picPostAuthorAvatar.Location = new System.Drawing.Point(0, 2);
            this.picPostAuthorAvatar.Name = "picPostAuthorAvatar";
            this.picPostAuthorAvatar.Size = new System.Drawing.Size(40, 40);
            this.picPostAuthorAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPostAuthorAvatar.TabIndex = 0;
            this.picPostAuthorAvatar.TabStop = false;
            // 
            // CommentBoxControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.flpBody);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.Name = "CommentBoxControl";
            this.Padding = new System.Windows.Forms.Padding(1);
            this.Size = new System.Drawing.Size(620, 668);
            this.pnlTop.ResumeLayout(false);
            this.pnlBottom.ResumeLayout(false);
            this.pnlInputPill.ResumeLayout(false);
            this.pnlInputPill.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMyAvatar)).EndInit();
            this.flpBody.ResumeLayout(false);
            this.pnlPostPreview.ResumeLayout(false);
            this.pnlPostPreview.PerformLayout();
            this.pnlPostActions.ResumeLayout(false);
            this.pnlPostActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPostImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPostAuthorAvatar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.PictureBox picMyAvatar;
        private System.Windows.Forms.Panel pnlInputPill;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.TextBox txtComment;
        private System.Windows.Forms.FlowLayoutPanel flpBody;
        private System.Windows.Forms.Panel pnlPostPreview;
        private System.Windows.Forms.PictureBox picPostAuthorAvatar;
        private System.Windows.Forms.Label lblPostAuthorName;
        private System.Windows.Forms.Label lblPostTime;
        private System.Windows.Forms.Label lblPostCaption;
        private System.Windows.Forms.PictureBox picPostImage;
        private System.Windows.Forms.Panel pnlPostActions;
        private System.Windows.Forms.Label lblPostStats;
        private System.Windows.Forms.Button btnModalLike;
        private System.Windows.Forms.Button btnModalCommentFocus;
    }
}