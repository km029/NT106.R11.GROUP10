namespace NT106_GROUP10
{
    partial class LikedReelItemCard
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
            this.lblAuthor = new System.Windows.Forms.Label();
            this.lblCaption = new System.Windows.Forms.Label();
            this.btnUnlike = new System.Windows.Forms.Button();
            this.picThumb = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picThumb)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAuthor
            // 
            this.lblAuthor.AutoSize = true;
            this.lblAuthor.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAuthor.Location = new System.Drawing.Point(8, 182);
            this.lblAuthor.Name = "lblAuthor";
            this.lblAuthor.Size = new System.Drawing.Size(80, 17);
            this.lblAuthor.TabIndex = 1;
            this.lblAuthor.Text = "@username";
            // 
            // lblCaption
            // 
            this.lblCaption.AutoEllipsis = true;
            this.lblCaption.Location = new System.Drawing.Point(8, 205);
            this.lblCaption.Name = "lblCaption";
            this.lblCaption.Size = new System.Drawing.Size(132, 46);
            this.lblCaption.TabIndex = 2;
            this.lblCaption.Text = "Mô tả video...";
            // 
            // btnUnlike
            // 
            this.btnUnlike.Font = new System.Drawing.Font("Segoe UI Emoji", 12F);
            this.btnUnlike.Location = new System.Drawing.Point(146, 215);
            this.btnUnlike.Name = "btnUnlike";
            this.btnUnlike.Size = new System.Drawing.Size(36, 36);
            this.btnUnlike.TabIndex = 3;
            this.btnUnlike.Text = "❤️";
            this.btnUnlike.UseVisualStyleBackColor = true;
            // 
            // picThumb
            // 
            this.picThumb.BackColor = System.Drawing.Color.Black;
            this.picThumb.Dock = System.Windows.Forms.DockStyle.Top;
            this.picThumb.Location = new System.Drawing.Point(0, 0);
            this.picThumb.Name = "picThumb";
            this.picThumb.Size = new System.Drawing.Size(196, 175);
            this.picThumb.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picThumb.TabIndex = 0;
            this.picThumb.TabStop = false;
            // 
            // LikedReelItemCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.btnUnlike);
            this.Controls.Add(this.lblCaption);
            this.Controls.Add(this.lblAuthor);
            this.Controls.Add(this.picThumb);
            this.Margin = new System.Windows.Forms.Padding(8);
            this.Name = "LikedReelItemCard";
            this.Size = new System.Drawing.Size(196, 265);
            ((System.ComponentModel.ISupportInitialize)(this.picThumb)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picThumb;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.Label lblCaption;
        private System.Windows.Forms.Button btnUnlike;
    }
}
