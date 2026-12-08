namespace NT106_GROUP10
{
    partial class MessageBubbleControl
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
            this.pnlBubble = new System.Windows.Forms.Panel();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.pnlBubble.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBubble
            // 
            this.pnlBubble.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlBubble.Controls.Add(this.lblTime);
            this.pnlBubble.Controls.Add(this.lblMessage);
            this.pnlBubble.Location = new System.Drawing.Point(18, 6);
            this.pnlBubble.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBubble.Name = "pnlBubble";
            this.pnlBubble.Padding = new System.Windows.Forms.Padding(21, 14, 21, 12);
            this.pnlBubble.Size = new System.Drawing.Size(330, 80);
            this.pnlBubble.TabIndex = 0;
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblTime.Location = new System.Drawing.Point(21, 42);
            this.lblTime.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(44, 20);
            this.lblTime.TabIndex = 1;
            this.lblTime.Text = "10:00";
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMessage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblMessage.Location = new System.Drawing.Point(21, 14);
            this.lblMessage.Margin = new System.Windows.Forms.Padding(0);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(87, 28);
            this.lblMessage.TabIndex = 0;
            this.lblMessage.Text = "Xin chào";
            // 
            // MessageBubbleControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlBubble);
            this.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.Name = "MessageBubbleControl";
            this.Size = new System.Drawing.Size(1170, 95);
            this.pnlBubble.ResumeLayout(false);
            this.pnlBubble.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBubble;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblMessage;
    }
}