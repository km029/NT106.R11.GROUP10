namespace NT106_GROUP10
{
    partial class HomeControl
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
            this.pnlMainCenter = new System.Windows.Forms.Panel();
            this.flpFeed = new System.Windows.Forms.FlowLayoutPanel();
            this.flpStories = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlRightSidebar = new System.Windows.Forms.Panel();
            this.flpFriends = new System.Windows.Forms.FlowLayoutPanel();
            this.lblFriendsTitle = new System.Windows.Forms.Label();
            this.Card.SuspendLayout();
            this.pnlMainCenter.SuspendLayout();
            this.pnlRightSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // Card
            // 
            this.Card.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.Card.Controls.Add(this.pnlMainCenter);
            this.Card.Controls.Add(this.pnlRightSidebar);
            this.Card.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Card.Location = new System.Drawing.Point(0, 0);
            this.Card.Name = "Card";
            this.Card.Size = new System.Drawing.Size(1331, 812);
            this.Card.TabIndex = 1;
            // 
            // pnlMainCenter
            // 
            this.pnlMainCenter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.pnlMainCenter.Controls.Add(this.flpFeed);
            this.pnlMainCenter.Controls.Add(this.flpStories);
            this.pnlMainCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainCenter.Location = new System.Drawing.Point(0, 0);
            this.pnlMainCenter.Name = "pnlMainCenter";
            this.pnlMainCenter.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.pnlMainCenter.Size = new System.Drawing.Size(1051, 812);
            this.pnlMainCenter.TabIndex = 4;
            // 
            // flpFeed
            // 
            this.flpFeed.AutoScroll = true;
            this.flpFeed.BackColor = System.Drawing.Color.Transparent;
            this.flpFeed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpFeed.Location = new System.Drawing.Point(20, 126);
            this.flpFeed.Name = "flpFeed";
            this.flpFeed.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this.flpFeed.Size = new System.Drawing.Size(1011, 670);
            this.flpFeed.TabIndex = 1;
            this.flpFeed.WrapContents = false;
            // 
            // flpStories
            // 
            this.flpStories.AutoScroll = true;
            this.flpStories.BackColor = System.Drawing.Color.White;
            this.flpStories.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpStories.Location = new System.Drawing.Point(20, 16);
            this.flpStories.Name = "flpStories";
            this.flpStories.Size = new System.Drawing.Size(1011, 110);
            this.flpStories.TabIndex = 0;
            this.flpStories.WrapContents = false;
            // 
            // pnlRightSidebar
            // 
            this.pnlRightSidebar.BackColor = System.Drawing.Color.White;
            this.pnlRightSidebar.Controls.Add(this.flpFriends);
            this.pnlRightSidebar.Controls.Add(this.lblFriendsTitle);
            this.pnlRightSidebar.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRightSidebar.Location = new System.Drawing.Point(1051, 0);
            this.pnlRightSidebar.Name = "pnlRightSidebar";
            this.pnlRightSidebar.Padding = new System.Windows.Forms.Padding(12, 16, 12, 12);
            this.pnlRightSidebar.Size = new System.Drawing.Size(280, 812);
            this.pnlRightSidebar.TabIndex = 3;
            // 
            // flpFriends
            // 
            this.flpFriends.AutoScroll = true;
            this.flpFriends.BackColor = System.Drawing.Color.White;
            this.flpFriends.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpFriends.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpFriends.Location = new System.Drawing.Point(12, 48);
            this.flpFriends.Name = "flpFriends";
            this.flpFriends.Size = new System.Drawing.Size(256, 752);
            this.flpFriends.TabIndex = 1;
            this.flpFriends.WrapContents = false;
            // 
            // lblFriendsTitle
            // 
            this.lblFriendsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFriendsTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFriendsTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblFriendsTitle.Location = new System.Drawing.Point(12, 16);
            this.lblFriendsTitle.Name = "lblFriendsTitle";
            this.lblFriendsTitle.Size = new System.Drawing.Size(256, 32);
            this.lblFriendsTitle.TabIndex = 0;
            this.lblFriendsTitle.Text = "Bạn bè";
            this.lblFriendsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // HomeControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.Controls.Add(this.Card);
            this.Name = "HomeControl";
            this.Size = new System.Drawing.Size(1331, 812);
            this.Load += new System.EventHandler(this.HomeControl_Load);
            this.Card.ResumeLayout(false);
            this.pnlMainCenter.ResumeLayout(false);
            this.pnlRightSidebar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel Card;
        private System.Windows.Forms.Panel pnlRightSidebar;
        private System.Windows.Forms.Panel pnlMainCenter;
        private System.Windows.Forms.FlowLayoutPanel flpFriends;
        private System.Windows.Forms.Label lblFriendsTitle;
        private System.Windows.Forms.FlowLayoutPanel flpFeed;
        private System.Windows.Forms.FlowLayoutPanel flpStories;
    }
}