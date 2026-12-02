namespace NT106_GROUP10
{
    partial class CommentItemControl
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
            this.picAvatar = new System.Windows.Forms.PictureBox();
            this.pnlBubble = new System.Windows.Forms.Panel();
            this.lblText = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblOptions = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.pnlEdit = new System.Windows.Forms.Panel();
            this.txtEdit = new System.Windows.Forms.TextBox();
            this.btnSaveEdit = new System.Windows.Forms.Button();
            this.btnCancelEdit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).BeginInit();
            this.pnlBubble.SuspendLayout();
            this.pnlEdit.SuspendLayout();
            this.SuspendLayout();
            // 
            // picAvatar
            // 
            this.picAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(235)))));
            this.picAvatar.Location = new System.Drawing.Point(0, 2);
            this.picAvatar.Name = "picAvatar";
            this.picAvatar.Size = new System.Drawing.Size(34, 34);
            this.picAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAvatar.TabIndex = 0;
            this.picAvatar.TabStop = false;
            // 
            // pnlBubble
            // 
            this.pnlBubble.AutoSize = true;
            this.pnlBubble.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlBubble.Controls.Add(this.lblText);
            this.pnlBubble.Controls.Add(this.lblName);
            this.pnlBubble.Location = new System.Drawing.Point(42, 0);
            this.pnlBubble.MaximumSize = new System.Drawing.Size(480, 0);
            this.pnlBubble.Name = "pnlBubble";
            this.pnlBubble.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.pnlBubble.Size = new System.Drawing.Size(180, 50);
            this.pnlBubble.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblName.Location = new System.Drawing.Point(12, 8);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(75, 15);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Người dùng";
            // 
            // lblText
            // 
            this.lblText.AutoSize = true;
            this.lblText.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblText.Location = new System.Drawing.Point(12, 25);
            this.lblText.MaximumSize = new System.Drawing.Size(450, 0);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(120, 17);
            this.lblText.TabIndex = 1;
            this.lblText.Text = "Nội dung bình luận";
            // 
            // lblOptions
            // 
            this.lblOptions.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblOptions.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOptions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblOptions.Location = new System.Drawing.Point(228, 12);
            this.lblOptions.Name = "lblOptions";
            this.lblOptions.Size = new System.Drawing.Size(28, 26);
            this.lblOptions.TabIndex = 3;
            this.lblOptions.Text = "•••";
            this.lblOptions.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblOptions.Visible = false;
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblTime.Location = new System.Drawing.Point(52, 54);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(52, 13);
            this.lblTime.TabIndex = 2;
            this.lblTime.Text = "Vừa xong";
            // 
            // pnlEdit
            // 
            this.pnlEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlEdit.Controls.Add(this.btnCancelEdit);
            this.pnlEdit.Controls.Add(this.btnSaveEdit);
            this.pnlEdit.Controls.Add(this.txtEdit);
            this.pnlEdit.Location = new System.Drawing.Point(42, 0);
            this.pnlEdit.Name = "pnlEdit";
            this.pnlEdit.Size = new System.Drawing.Size(480, 68);
            this.pnlEdit.TabIndex = 4;
            this.pnlEdit.Visible = false;
            // 
            // txtEdit
            // 
            this.txtEdit.BackColor = System.Drawing.Color.White;
            this.txtEdit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEdit.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEdit.Location = new System.Drawing.Point(8, 8);
            this.txtEdit.Name = "txtEdit";
            this.txtEdit.Size = new System.Drawing.Size(464, 24);
            this.txtEdit.TabIndex = 0;
            // 
            // btnSaveEdit
            // 
            this.btnSaveEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(102)))), ((int)(((byte)(255)))));
            this.btnSaveEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveEdit.FlatAppearance.BorderSize = 0;
            this.btnSaveEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveEdit.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveEdit.ForeColor = System.Drawing.Color.White;
            this.btnSaveEdit.Location = new System.Drawing.Point(412, 37);
            this.btnSaveEdit.Name = "btnSaveEdit";
            this.btnSaveEdit.Size = new System.Drawing.Size(60, 24);
            this.btnSaveEdit.TabIndex = 1;
            this.btnSaveEdit.Text = "Lưu";
            this.btnSaveEdit.UseVisualStyleBackColor = false;
            // 
            // btnCancelEdit
            // 
            this.btnCancelEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(235)))));
            this.btnCancelEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelEdit.FlatAppearance.BorderSize = 0;
            this.btnCancelEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelEdit.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCancelEdit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnCancelEdit.Location = new System.Drawing.Point(346, 37);
            this.btnCancelEdit.Name = "btnCancelEdit";
            this.btnCancelEdit.Size = new System.Drawing.Size(60, 24);
            this.btnCancelEdit.TabIndex = 2;
            this.btnCancelEdit.Text = "Hủy";
            this.btnCancelEdit.UseVisualStyleBackColor = false;
            // 
            // CommentItemControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlEdit);
            this.Controls.Add(this.lblOptions);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.pnlBubble);
            this.Controls.Add(this.picAvatar);
            this.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.Name = "CommentItemControl";
            this.Size = new System.Drawing.Size(550, 72);
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).EndInit();
            this.pnlBubble.ResumeLayout(false);
            this.pnlBubble.PerformLayout();
            this.pnlEdit.ResumeLayout(false);
            this.pnlEdit.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox picAvatar;
        private System.Windows.Forms.Panel pnlBubble;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblText;
        private System.Windows.Forms.Label lblOptions;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Panel pnlEdit;
        private System.Windows.Forms.TextBox txtEdit;
        private System.Windows.Forms.Button btnSaveEdit;
        private System.Windows.Forms.Button btnCancelEdit;
    }
}