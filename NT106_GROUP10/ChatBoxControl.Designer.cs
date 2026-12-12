namespace NT106_GROUP10
{
    partial class ChatBoxControl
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
            this.pnlChatHeader = new System.Windows.Forms.Panel();
            this.picInfor = new System.Windows.Forms.PictureBox();
            this.picVideoCall = new System.Windows.Forms.PictureBox();
            this.picCall = new System.Windows.Forms.PictureBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblDisplayname = new System.Windows.Forms.Label();
            this.picAvartar = new System.Windows.Forms.PictureBox();
            this.pnlChatBottom = new System.Windows.Forms.Panel();
            this.btnSend = new System.Windows.Forms.PictureBox();
            this.pnlInputBox = new System.Windows.Forms.Panel();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.btnVoice = new System.Windows.Forms.PictureBox();
            this.btnImage = new System.Windows.Forms.PictureBox();
            this.btnFile = new System.Windows.Forms.PictureBox();
            this.pnlBottomLine = new System.Windows.Forms.Panel();
            this.pnlBottomLine1 = new System.Windows.Forms.FlowLayoutPanel();
            this.flpMessages = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlHeaderLine = new System.Windows.Forms.Panel();
            this.pnlHeaderLine1 = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlChatHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picInfor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picVideoCall)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCall)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAvartar)).BeginInit();
            this.pnlChatBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnSend)).BeginInit();
            this.pnlInputBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnVoice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFile)).BeginInit();
            this.pnlBottomLine.SuspendLayout();
            this.pnlHeaderLine.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlChatHeader
            // 
            this.pnlChatHeader.Controls.Add(this.picInfor);
            this.pnlChatHeader.Controls.Add(this.picVideoCall);
            this.pnlChatHeader.Controls.Add(this.picCall);
            this.pnlChatHeader.Controls.Add(this.lblStatus);
            this.pnlChatHeader.Controls.Add(this.lblUsername);
            this.pnlChatHeader.Controls.Add(this.lblDisplayname);
            this.pnlChatHeader.Controls.Add(this.picAvartar);
            this.pnlChatHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlChatHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlChatHeader.Name = "pnlChatHeader";
            this.pnlChatHeader.Size = new System.Drawing.Size(821, 85);
            this.pnlChatHeader.TabIndex = 0;
            // 
            // picInfor
            // 
            this.picInfor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.picInfor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picInfor.Image = global::NT106_GROUP10.Properties.Resources.ic_infor_100;
            this.picInfor.Location = new System.Drawing.Point(769, 22);
            this.picInfor.Name = "picInfor";
            this.picInfor.Size = new System.Drawing.Size(40, 40);
            this.picInfor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picInfor.TabIndex = 7;
            this.picInfor.TabStop = false;
            // 
            // picVideoCall
            // 
            this.picVideoCall.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.picVideoCall.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picVideoCall.Image = global::NT106_GROUP10.Properties.Resources.ic_videocall_100;
            this.picVideoCall.Location = new System.Drawing.Point(725, 22);
            this.picVideoCall.Name = "picVideoCall";
            this.picVideoCall.Size = new System.Drawing.Size(40, 40);
            this.picVideoCall.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picVideoCall.TabIndex = 6;
            this.picVideoCall.TabStop = false;
            // 
            // picCall
            // 
            this.picCall.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.picCall.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picCall.Image = global::NT106_GROUP10.Properties.Resources.ic_Call2_100;
            this.picCall.Location = new System.Drawing.Point(681, 22);
            this.picCall.Name = "picCall";
            this.picCall.Size = new System.Drawing.Size(40, 40);
            this.picCall.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCall.TabIndex = 5;
            this.picCall.TabStop = false;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(162)))), ((int)(((byte)(76)))));
            this.lblStatus.Location = new System.Drawing.Point(81, 50);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(131, 20);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "● Đang hoạt động";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUsername.ForeColor = System.Drawing.Color.Gray;
            this.lblUsername.Location = new System.Drawing.Point(81, 32);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(102, 20);
            this.lblUsername.TabIndex = 3;
            this.lblUsername.Text = "My UserName";
            // 
            // lblDisplayname
            // 
            this.lblDisplayname.AutoSize = true;
            this.lblDisplayname.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblDisplayname.Location = new System.Drawing.Point(80, 10);
            this.lblDisplayname.Name = "lblDisplayname";
            this.lblDisplayname.Size = new System.Drawing.Size(174, 28);
            this.lblDisplayname.TabIndex = 2;
            this.lblDisplayname.Text = "My DisplayName";
            // 
            // picAvartar
            // 
            this.picAvartar.Location = new System.Drawing.Point(20, 14);
            this.picAvartar.Name = "picAvartar";
            this.picAvartar.Size = new System.Drawing.Size(50, 50);
            this.picAvartar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAvartar.TabIndex = 0;
            this.picAvartar.TabStop = false;
            // 
            // pnlChatBottom
            // 
            this.pnlChatBottom.Controls.Add(this.btnSend);
            this.pnlChatBottom.Controls.Add(this.pnlInputBox);
            this.pnlChatBottom.Controls.Add(this.btnVoice);
            this.pnlChatBottom.Controls.Add(this.btnImage);
            this.pnlChatBottom.Controls.Add(this.btnFile);
            this.pnlChatBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlChatBottom.Location = new System.Drawing.Point(0, 718);
            this.pnlChatBottom.Name = "pnlChatBottom";
            this.pnlChatBottom.Size = new System.Drawing.Size(821, 85);
            this.pnlChatBottom.TabIndex = 1;
            // 
            // btnSend
            // 
            this.btnSend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSend.Enabled = false;
            this.btnSend.Image = global::NT106_GROUP10.Properties.Resources.ic_Send_100;
            this.btnSend.Location = new System.Drawing.Point(739, 21);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(66, 42);
            this.btnSend.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnSend.TabIndex = 12;
            this.btnSend.TabStop = false;
            // 
            // pnlInputBox
            // 
            this.pnlInputBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlInputBox.Controls.Add(this.txtMessage);
            this.pnlInputBox.Location = new System.Drawing.Point(156, 17);
            this.pnlInputBox.Name = "pnlInputBox";
            this.pnlInputBox.Size = new System.Drawing.Size(575, 50);
            this.pnlInputBox.TabIndex = 11;
            // 
            // txtMessage
            // 
            this.txtMessage.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMessage.BackColor = System.Drawing.Color.White;
            this.txtMessage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMessage.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtMessage.Location = new System.Drawing.Point(18, 13);
            this.txtMessage.Multiline = true;
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.Size = new System.Drawing.Size(539, 24);
            this.txtMessage.TabIndex = 0;
            // 
            // btnVoice
            // 
            this.btnVoice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnVoice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVoice.Image = global::NT106_GROUP10.Properties.Resources.ic_micro_100;
            this.btnVoice.Location = new System.Drawing.Point(108, 22);
            this.btnVoice.Name = "btnVoice";
            this.btnVoice.Size = new System.Drawing.Size(40, 40);
            this.btnVoice.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnVoice.TabIndex = 10;
            this.btnVoice.TabStop = false;
            // 
            // btnImage
            // 
            this.btnImage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImage.Image = global::NT106_GROUP10.Properties.Resources.ic_image_100;
            this.btnImage.Location = new System.Drawing.Point(62, 22);
            this.btnImage.Name = "btnImage";
            this.btnImage.Size = new System.Drawing.Size(40, 40);
            this.btnImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnImage.TabIndex = 9;
            this.btnImage.TabStop = false;
            // 
            // btnFile
            // 
            this.btnFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnFile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFile.Image = global::NT106_GROUP10.Properties.Resources.ic_file_100;
            this.btnFile.Location = new System.Drawing.Point(16, 22);
            this.btnFile.Name = "btnFile";
            this.btnFile.Size = new System.Drawing.Size(40, 40);
            this.btnFile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnFile.TabIndex = 8;
            this.btnFile.TabStop = false;
            // 
            // pnlBottomLine
            // 
            this.pnlBottomLine.Controls.Add(this.pnlBottomLine1);
            this.pnlBottomLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottomLine.Location = new System.Drawing.Point(0, 717);
            this.pnlBottomLine.Name = "pnlBottomLine";
            this.pnlBottomLine.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.pnlBottomLine.Size = new System.Drawing.Size(821, 1);
            this.pnlBottomLine.TabIndex = 2;
            // 
            // pnlBottomLine1
            // 
            this.pnlBottomLine1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(219)))), ((int)(((byte)(219)))));
            this.pnlBottomLine1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBottomLine1.Location = new System.Drawing.Point(20, 0);
            this.pnlBottomLine1.Name = "pnlBottomLine1";
            this.pnlBottomLine1.Size = new System.Drawing.Size(781, 1);
            this.pnlBottomLine1.TabIndex = 0;
            // 
            // flpMessages
            // 
            this.flpMessages.AutoScroll = true;
            this.flpMessages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMessages.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMessages.Location = new System.Drawing.Point(0, 86);
            this.flpMessages.Name = "flpMessages";
            this.flpMessages.Size = new System.Drawing.Size(821, 631);
            this.flpMessages.TabIndex = 3;
            this.flpMessages.WrapContents = false;
            // 
            // pnlHeaderLine
            // 
            this.pnlHeaderLine.Controls.Add(this.pnlHeaderLine1);
            this.pnlHeaderLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderLine.Location = new System.Drawing.Point(0, 85);
            this.pnlHeaderLine.Name = "pnlHeaderLine";
            this.pnlHeaderLine.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.pnlHeaderLine.Size = new System.Drawing.Size(821, 1);
            this.pnlHeaderLine.TabIndex = 4;
            // 
            // pnlHeaderLine1
            // 
            this.pnlHeaderLine1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(219)))), ((int)(((byte)(219)))));
            this.pnlHeaderLine1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeaderLine1.Location = new System.Drawing.Point(20, 0);
            this.pnlHeaderLine1.Name = "pnlHeaderLine1";
            this.pnlHeaderLine1.Size = new System.Drawing.Size(781, 1);
            this.pnlHeaderLine1.TabIndex = 0;
            // 
            // ChatBoxControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.flpMessages);
            this.Controls.Add(this.pnlHeaderLine);
            this.Controls.Add(this.pnlBottomLine);
            this.Controls.Add(this.pnlChatBottom);
            this.Controls.Add(this.pnlChatHeader);
            this.Name = "ChatBoxControl";
            this.Size = new System.Drawing.Size(821, 803);
            this.pnlChatHeader.ResumeLayout(false);
            this.pnlChatHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picInfor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picVideoCall)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCall)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAvartar)).EndInit();
            this.pnlChatBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnSend)).EndInit();
            this.pnlInputBox.ResumeLayout(false);
            this.pnlInputBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnVoice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFile)).EndInit();
            this.pnlBottomLine.ResumeLayout(false);
            this.pnlHeaderLine.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlChatHeader;
        private System.Windows.Forms.Panel pnlChatBottom;
        private System.Windows.Forms.Panel pnlBottomLine;
        private System.Windows.Forms.FlowLayoutPanel flpMessages;
        private System.Windows.Forms.FlowLayoutPanel pnlBottomLine1;
        private System.Windows.Forms.Panel pnlHeaderLine;
        private System.Windows.Forms.FlowLayoutPanel pnlHeaderLine1;
        private System.Windows.Forms.PictureBox picAvartar;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblDisplayname;
        private System.Windows.Forms.PictureBox picInfor;
        private System.Windows.Forms.PictureBox picVideoCall;
        private System.Windows.Forms.PictureBox picCall;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.PictureBox btnSend;
        private System.Windows.Forms.Panel pnlInputBox;
        private System.Windows.Forms.PictureBox btnVoice;
        private System.Windows.Forms.PictureBox btnImage;
        private System.Windows.Forms.PictureBox btnFile;
        private System.Windows.Forms.TextBox txtMessage;
    }
}
