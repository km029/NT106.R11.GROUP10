namespace NT106_GROUP10
{
    partial class LikedReelsControl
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
            this.flpLikedReels = new System.Windows.Forms.FlowLayoutPanel();
            this.lblLikedEmpty = new System.Windows.Forms.Label();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.pnlViewer = new System.Windows.Forms.Panel();
            this.pnlViewerVideoHost = new System.Windows.Forms.Panel();
            this.lblViewerStatus = new System.Windows.Forms.Label();
            this.btnCloseViewer = new System.Windows.Forms.Button();
            this.lblViewerAuthor = new System.Windows.Forms.Label();
            this.lblViewerCaption = new System.Windows.Forms.Label();
            this.Card.SuspendLayout();
            this.pnlViewer.SuspendLayout();
            this.pnlViewerVideoHost.SuspendLayout();
            this.SuspendLayout();
            // 
            // Card
            // 
            this.Card.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.Card.BackColor = System.Drawing.Color.White;
            this.Card.Controls.Add(this.flpLikedReels);
            this.Card.Controls.Add(this.lblLikedEmpty);
            this.Card.Controls.Add(this.pnlDivider);
            this.Card.Controls.Add(this.lblCount);
            this.Card.Controls.Add(this.lblHeader);
            this.Card.Controls.Add(this.btnBack);
            this.Card.Controls.Add(this.pnlViewer);
            this.Card.Location = new System.Drawing.Point(210, 0);
            this.Card.Name = "Card";
            this.Card.Size = new System.Drawing.Size(700, 840);
            this.Card.TabIndex = 0;
            // 
            // flpLikedReels
            // 
            this.flpLikedReels.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpLikedReels.AutoScroll = true;
            this.flpLikedReels.BackColor = System.Drawing.Color.White;
            this.flpLikedReels.Location = new System.Drawing.Point(20, 68);
            this.flpLikedReels.Name = "flpLikedReels";
            this.flpLikedReels.Padding = new System.Windows.Forms.Padding(8, 6, 8, 12);
            this.flpLikedReels.Size = new System.Drawing.Size(660, 756);
            this.flpLikedReels.TabIndex = 4;
            // 
            // lblLikedEmpty
            // 
            this.lblLikedEmpty.BackColor = System.Drawing.Color.White;
            this.lblLikedEmpty.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblLikedEmpty.ForeColor = System.Drawing.Color.Gray;
            this.lblLikedEmpty.Location = new System.Drawing.Point(170, 380);
            this.lblLikedEmpty.Name = "lblLikedEmpty";
            this.lblLikedEmpty.Size = new System.Drawing.Size(360, 60);
            this.lblLikedEmpty.TabIndex = 5;
            this.lblLikedEmpty.Text = "Bạn chưa thả tim video nào.";
            this.lblLikedEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLikedEmpty.Visible = false;
            // 
            // pnlDivider
            // 
            this.pnlDivider.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.pnlDivider.Location = new System.Drawing.Point(0, 56);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(700, 1);
            this.pnlDivider.TabIndex = 3;
            // 
            // lblCount
            // 
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.AutoSize = false;
            this.lblCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(241)))), ((int)(((byte)(242)))));
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(29)))), ((int)(((byte)(72)))));
            this.lblCount.Location = new System.Drawing.Point(598, 14);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(82, 28);
            this.lblCount.TabIndex = 2;
            this.lblCount.Text = "0 video";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblHeader.Location = new System.Drawing.Point(140, 16);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(160, 28);
            this.lblHeader.TabIndex = 1;
            this.lblHeader.Text = "Video đã tim";
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnBack.Location = new System.Drawing.Point(20, 12);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(108, 34);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "← Quay lại";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // pnlViewer
            // 
            this.pnlViewer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(17)))), ((int)(((byte)(21)))));
            this.pnlViewer.Controls.Add(this.pnlViewerVideoHost);
            this.pnlViewer.Controls.Add(this.btnCloseViewer);
            this.pnlViewer.Controls.Add(this.lblViewerAuthor);
            this.pnlViewer.Controls.Add(this.lblViewerCaption);
            this.pnlViewer.Location = new System.Drawing.Point(0, 0);
            this.pnlViewer.Name = "pnlViewer";
            this.pnlViewer.Size = new System.Drawing.Size(700, 840);
            this.pnlViewer.TabIndex = 6;
            this.pnlViewer.Visible = false;
            // 
            // pnlViewerVideoHost
            // 
            this.pnlViewerVideoHost.BackColor = System.Drawing.Color.Black;
            this.pnlViewerVideoHost.Controls.Add(this.lblViewerStatus);
            this.pnlViewerVideoHost.Location = new System.Drawing.Point(170, 44);
            this.pnlViewerVideoHost.Name = "pnlViewerVideoHost";
            this.pnlViewerVideoHost.Size = new System.Drawing.Size(360, 640);
            this.pnlViewerVideoHost.TabIndex = 0;
            // 
            // lblViewerStatus
            // 
            this.lblViewerStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblViewerStatus.ForeColor = System.Drawing.Color.Silver;
            this.lblViewerStatus.Location = new System.Drawing.Point(20, 280);
            this.lblViewerStatus.Name = "lblViewerStatus";
            this.lblViewerStatus.Size = new System.Drawing.Size(320, 70);
            this.lblViewerStatus.TabIndex = 0;
            this.lblViewerStatus.Text = "Đang tải video...";
            this.lblViewerStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblViewerStatus.Visible = false;
            // 
            // btnCloseViewer
            // 
            this.btnCloseViewer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(60)))));
            this.btnCloseViewer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCloseViewer.FlatAppearance.BorderSize = 0;
            this.btnCloseViewer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseViewer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCloseViewer.ForeColor = System.Drawing.Color.White;
            this.btnCloseViewer.Location = new System.Drawing.Point(608, 12);
            this.btnCloseViewer.Name = "btnCloseViewer";
            this.btnCloseViewer.Size = new System.Drawing.Size(76, 32);
            this.btnCloseViewer.TabIndex = 1;
            this.btnCloseViewer.Text = "✕ Đóng";
            this.btnCloseViewer.UseVisualStyleBackColor = false;
            this.btnCloseViewer.Click += new System.EventHandler(this.btnCloseViewer_Click);
            // 
            // lblViewerAuthor
            // 
            this.lblViewerAuthor.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblViewerAuthor.ForeColor = System.Drawing.Color.White;
            this.lblViewerAuthor.Location = new System.Drawing.Point(170, 694);
            this.lblViewerAuthor.Name = "lblViewerAuthor";
            this.lblViewerAuthor.Size = new System.Drawing.Size(360, 22);
            this.lblViewerAuthor.TabIndex = 2;
            this.lblViewerAuthor.Text = "@username";
            // 
            // lblViewerCaption
            // 
            this.lblViewerCaption.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblViewerCaption.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblViewerCaption.Location = new System.Drawing.Point(170, 720);
            this.lblViewerCaption.Name = "lblViewerCaption";
            this.lblViewerCaption.Size = new System.Drawing.Size(360, 60);
            this.lblViewerCaption.TabIndex = 3;
            this.lblViewerCaption.Text = "Mô tả video...";
            // 
            // LikedReelsControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.Card);
            this.Name = "LikedReelsControl";
            this.Size = new System.Drawing.Size(1120, 840);
            this.Card.ResumeLayout(false);
            this.Card.PerformLayout();
            this.pnlViewer.ResumeLayout(false);
            this.pnlViewer.PerformLayout();
            this.pnlViewerVideoHost.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel Card;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Label lblHeader;
        public System.Windows.Forms.Label lblCount;
        public System.Windows.Forms.Button btnBack;
        public System.Windows.Forms.FlowLayoutPanel flpLikedReels;
        private System.Windows.Forms.Label lblLikedEmpty;
        private System.Windows.Forms.Panel pnlViewer;
        private System.Windows.Forms.Panel pnlViewerVideoHost;
        private System.Windows.Forms.Label lblViewerStatus;
        private System.Windows.Forms.Button btnCloseViewer;
        private System.Windows.Forms.Label lblViewerAuthor;
        private System.Windows.Forms.Label lblViewerCaption;
    }
}