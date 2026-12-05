namespace NT106_GROUP10
{
    partial class CreatePostBox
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
            this.picMyAvatar = new System.Windows.Forms.PictureBox();
            this.pnlInputWrap = new System.Windows.Forms.Panel();
            this.txtCaption = new System.Windows.Forms.TextBox();
            this.picPreview = new System.Windows.Forms.PictureBox();
            this.btnPickImage = new System.Windows.Forms.Button();
            this.btnRemoveImage = new System.Windows.Forms.Button();
            this.btnPost = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picMyAvatar)).BeginInit();
            this.pnlInputWrap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // picMyAvatar
            // 
            this.picMyAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(235)))));
            this.picMyAvatar.Location = new System.Drawing.Point(16, 14);
            this.picMyAvatar.Name = "picMyAvatar";
            this.picMyAvatar.Size = new System.Drawing.Size(40, 40);
            this.picMyAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMyAvatar.TabIndex = 0;
            this.picMyAvatar.TabStop = false;
            // 
            // pnlInputWrap
            // 
            this.pnlInputWrap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlInputWrap.Controls.Add(this.txtCaption);
            this.pnlInputWrap.Location = new System.Drawing.Point(66, 12);
            this.pnlInputWrap.Name = "pnlInputWrap";
            this.pnlInputWrap.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlInputWrap.Size = new System.Drawing.Size(478, 46);
            this.pnlInputWrap.TabIndex = 1;
            // 
            // txtCaption
            // 
            this.txtCaption.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.txtCaption.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCaption.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.txtCaption.Location = new System.Drawing.Point(14, 10);
            this.txtCaption.Multiline = true;
            this.txtCaption.Name = "txtCaption";
            this.txtCaption.Size = new System.Drawing.Size(450, 26);
            this.txtCaption.TabIndex = 0;
            this.txtCaption.Text = "Bạn đang nghĩ gì thế?";
            // 
            // picPreview
            // 
            this.picPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.picPreview.Location = new System.Drawing.Point(16, 68);
            this.picPreview.Name = "picPreview";
            this.picPreview.Size = new System.Drawing.Size(528, 190);
            this.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPreview.TabIndex = 2;
            this.picPreview.TabStop = false;
            this.picPreview.Visible = false;
            // 
            // btnPickImage
            // 
            this.btnPickImage.BackColor = System.Drawing.Color.White;
            this.btnPickImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPickImage.FlatAppearance.BorderSize = 0;
            this.btnPickImage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.btnPickImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPickImage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnPickImage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(189)))), ((int)(((byte)(98)))));
            this.btnPickImage.Location = new System.Drawing.Point(29, 78);
            this.btnPickImage.Name = "btnPickImage";
            this.btnPickImage.Size = new System.Drawing.Size(127, 34);
            this.btnPickImage.TabIndex = 3;
            this.btnPickImage.Text = "🖼️  Ảnh / Hình";
            this.btnPickImage.UseVisualStyleBackColor = false;
            // 
            // btnRemoveImage
            // 
            this.btnRemoveImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.btnRemoveImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveImage.FlatAppearance.BorderSize = 0;
            this.btnRemoveImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveImage.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnRemoveImage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnRemoveImage.Location = new System.Drawing.Point(164, 78);
            this.btnRemoveImage.Name = "btnRemoveImage";
            this.btnRemoveImage.Size = new System.Drawing.Size(84, 34);
            this.btnRemoveImage.TabIndex = 4;
            this.btnRemoveImage.Text = "✕ Xóa ảnh";
            this.btnRemoveImage.UseVisualStyleBackColor = false;
            this.btnRemoveImage.Visible = false;
            // 
            // btnPost
            // 
            this.btnPost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(102)))), ((int)(((byte)(255)))));
            this.btnPost.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPost.FlatAppearance.BorderSize = 0;
            this.btnPost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPost.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnPost.ForeColor = System.Drawing.Color.White;
            this.btnPost.Location = new System.Drawing.Point(434, 78);
            this.btnPost.Name = "btnPost";
            this.btnPost.Size = new System.Drawing.Size(110, 34);
            this.btnPost.TabIndex = 5;
            this.btnPost.Text = "Đăng";
            this.btnPost.UseVisualStyleBackColor = false;
            // 
            // CreatePostBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnPost);
            this.Controls.Add(this.btnRemoveImage);
            this.Controls.Add(this.btnPickImage);
            this.Controls.Add(this.picPreview);
            this.Controls.Add(this.pnlInputWrap);
            this.Controls.Add(this.picMyAvatar);
            this.Name = "CreatePostBox";
            this.Size = new System.Drawing.Size(560, 124);
            ((System.ComponentModel.ISupportInitialize)(this.picMyAvatar)).EndInit();
            this.pnlInputWrap.ResumeLayout(false);
            this.pnlInputWrap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picMyAvatar;
        private System.Windows.Forms.Panel pnlInputWrap;
        private System.Windows.Forms.TextBox txtCaption;
        private System.Windows.Forms.PictureBox picPreview;
        private System.Windows.Forms.Button btnPickImage;
        private System.Windows.Forms.Button btnRemoveImage;
        private System.Windows.Forms.Button btnPost;
    }
}