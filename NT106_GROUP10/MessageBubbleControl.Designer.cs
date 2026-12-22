namespace NT106_GROUP10
{
    partial class MessageBubbleControl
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
            this.components = new System.ComponentModel.Container();
            this.pnlBubble = new System.Windows.Forms.Panel();
            this.lblText = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmsMessage = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.itemRecall = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlBubble.SuspendLayout();
            this.cmsMessage.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBubble
            // 
            this.pnlBubble.BackColor = System.Drawing.Color.Transparent;
            this.pnlBubble.Controls.Add(this.lblText);
            this.pnlBubble.Location = new System.Drawing.Point(10, 2);
            this.pnlBubble.Name = "pnlBubble";
            this.pnlBubble.Size = new System.Drawing.Size(200, 38);
            this.pnlBubble.TabIndex = 0;
            this.pnlBubble.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBubble_Paint);
            // 
            // lblText
            // 
            this.lblText.AutoSize = true;
            this.lblText.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblText.Location = new System.Drawing.Point(12, 8);
            this.lblText.MaximumSize = new System.Drawing.Size(276, 0);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(151, 23);
            this.lblText.TabIndex = 0;
            this.lblText.Text = "Nội dung tin nhắn";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(142)))), ((int)(((byte)(142)))));
            this.lblStatus.Location = new System.Drawing.Point(161, 43);
            this.lblStatus.MaximumSize = new System.Drawing.Size(276, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(49, 19);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Đã gửi";
            this.lblStatus.Visible = false;
            // 
            // cmsMessage
            // 
            this.cmsMessage.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsMessage.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.itemRecall});
            this.cmsMessage.Name = "cmsMessage";
            this.cmsMessage.Size = new System.Drawing.Size(211, 56);
            // 
            // itemRecall
            // 
            this.itemRecall.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(73)))), ((int)(((byte)(86)))));
            this.itemRecall.Name = "itemRecall";
            this.itemRecall.Size = new System.Drawing.Size(210, 24);
            this.itemRecall.Text = "Thu hồi";
            this.itemRecall.Click += new System.EventHandler(this.itemRecall_Click);
            // 
            // MessageBubbleControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.pnlBubble);
            this.Name = "MessageBubbleControl";
            this.Size = new System.Drawing.Size(360, 65);
            this.pnlBubble.ResumeLayout(false);
            this.pnlBubble.PerformLayout();
            this.cmsMessage.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBubble;
        private System.Windows.Forms.Label lblText;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ContextMenuStrip cmsMessage;
        private System.Windows.Forms.ToolStripMenuItem itemRecall;
    }
}
