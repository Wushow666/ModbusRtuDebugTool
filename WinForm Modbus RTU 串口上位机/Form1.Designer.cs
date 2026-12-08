namespace ModbusSerialMaster
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        private void InitializeComponent()
        {
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.lblParamTitle = new System.Windows.Forms.Label();
            this.lblPort = new System.Windows.Forms.Label();
            this.cbPort = new System.Windows.Forms.ComboBox();
            this.btnRefreshPort = new System.Windows.Forms.Button();
            this.lblBaud = new System.Windows.Forms.Label();
            this.cbBaud = new System.Windows.Forms.ComboBox();
            this.lblDataBits = new System.Windows.Forms.Label();
            this.cbDataBits = new System.Windows.Forms.ComboBox();
            this.lblParity = new System.Windows.Forms.Label();
            this.cbParity = new System.Windows.Forms.ComboBox();
            this.lblStopBits = new System.Windows.Forms.Label();
            this.cbStopBits = new System.Windows.Forms.ComboBox();
            this.pnlLine = new System.Windows.Forms.Panel();
            this.btnOpenSerial = new System.Windows.Forms.Button();
            this.lblConnState = new System.Windows.Forms.Label();
            this.lblOpsTitle = new System.Windows.Forms.Label();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.btnSaveLog = new System.Windows.Forms.Button();
            this.pnlSplit = new System.Windows.Forms.Panel();
            this.chkVerbose = new System.Windows.Forms.CheckBox();
            this.lblFrameStat = new System.Windows.Forms.Label();
            this.txtLog = new System.Windows.Forms.RichTextBox();
            this.lblSendTitle = new System.Windows.Forms.Label();
            this.txtSend = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.btnAddCrc = new System.Windows.Forms.Button();
            this.lblSendHint = new System.Windows.Forms.Label();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlLeft.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.Controls.Add(this.lblParamTitle);
            this.pnlLeft.Controls.Add(this.lblPort);
            this.pnlLeft.Controls.Add(this.cbPort);
            this.pnlLeft.Controls.Add(this.btnRefreshPort);
            this.pnlLeft.Controls.Add(this.lblBaud);
            this.pnlLeft.Controls.Add(this.cbBaud);
            this.pnlLeft.Controls.Add(this.lblDataBits);
            this.pnlLeft.Controls.Add(this.cbDataBits);
            this.pnlLeft.Controls.Add(this.lblParity);
            this.pnlLeft.Controls.Add(this.cbParity);
            this.pnlLeft.Controls.Add(this.lblStopBits);
            this.pnlLeft.Controls.Add(this.cbStopBits);
            this.pnlLeft.Controls.Add(this.pnlLine);
            this.pnlLeft.Controls.Add(this.btnOpenSerial);
            this.pnlLeft.Controls.Add(this.lblConnState);
            this.pnlLeft.Controls.Add(this.lblOpsTitle);
            this.pnlLeft.Controls.Add(this.btnClearLog);
            this.pnlLeft.Controls.Add(this.btnSaveLog);
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(280, 616);
            this.pnlLeft.TabIndex = 0;
            // 
            // lblParamTitle
            // 
            this.lblParamTitle.AutoSize = true;
            this.lblParamTitle.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblParamTitle.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblParamTitle.Location = new System.Drawing.Point(20, 18);
            this.lblParamTitle.Name = "lblParamTitle";
            this.lblParamTitle.Size = new System.Drawing.Size(70, 20);
            this.lblParamTitle.TabIndex = 0;
            this.lblParamTitle.Text = "串口参数";
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPort.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblPort.Location = new System.Drawing.Point(20, 56);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(32, 17);
            this.lblPort.TabIndex = 1;
            this.lblPort.Text = "端口";
            // 
            // cbPort
            // 
            this.cbPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPort.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbPort.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.cbPort.FormattingEnabled = true;
            this.cbPort.Location = new System.Drawing.Point(20, 78);
            this.cbPort.Name = "cbPort";
            this.cbPort.Size = new System.Drawing.Size(138, 25);
            this.cbPort.TabIndex = 2;
            // 
            // btnRefreshPort
            // 
            this.btnRefreshPort.BackColor = System.Drawing.Color.White;
            this.btnRefreshPort.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(208, 215, 226);
            this.btnRefreshPort.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshPort.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnRefreshPort.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnRefreshPort.Location = new System.Drawing.Point(166, 78);
            this.btnRefreshPort.Name = "btnRefreshPort";
            this.btnRefreshPort.Size = new System.Drawing.Size(74, 26);
            this.btnRefreshPort.TabIndex = 3;
            this.btnRefreshPort.Text = "刷新";
            this.btnRefreshPort.UseVisualStyleBackColor = false;
            this.btnRefreshPort.Click += new System.EventHandler(this.btnRefreshPort_Click);
            // 
            // lblBaud
            // 
            this.lblBaud.AutoSize = true;
            this.lblBaud.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblBaud.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblBaud.Location = new System.Drawing.Point(20, 116);
            this.lblBaud.Name = "lblBaud";
            this.lblBaud.Size = new System.Drawing.Size(44, 17);
            this.lblBaud.TabIndex = 4;
            this.lblBaud.Text = "波特率";
            // 
            // cbBaud
            // 
            this.cbBaud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbBaud.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbBaud.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.cbBaud.FormattingEnabled = true;
            this.cbBaud.Location = new System.Drawing.Point(20, 138);
            this.cbBaud.Name = "cbBaud";
            this.cbBaud.Size = new System.Drawing.Size(220, 25);
            this.cbBaud.TabIndex = 5;
            // 
            // lblDataBits
            // 
            this.lblDataBits.AutoSize = true;
            this.lblDataBits.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblDataBits.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDataBits.Location = new System.Drawing.Point(20, 176);
            this.lblDataBits.Name = "lblDataBits";
            this.lblDataBits.Size = new System.Drawing.Size(44, 17);
            this.lblDataBits.TabIndex = 6;
            this.lblDataBits.Text = "数据位";
            // 
            // cbDataBits
            // 
            this.cbDataBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDataBits.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbDataBits.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.cbDataBits.FormattingEnabled = true;
            this.cbDataBits.Location = new System.Drawing.Point(20, 198);
            this.cbDataBits.Name = "cbDataBits";
            this.cbDataBits.Size = new System.Drawing.Size(104, 25);
            this.cbDataBits.TabIndex = 7;
            // 
            // lblParity
            // 
            this.lblParity.AutoSize = true;
            this.lblParity.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblParity.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblParity.Location = new System.Drawing.Point(136, 176);
            this.lblParity.Name = "lblParity";
            this.lblParity.Size = new System.Drawing.Size(44, 17);
            this.lblParity.TabIndex = 8;
            this.lblParity.Text = "校验位";
            // 
            // cbParity
            // 
            this.cbParity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbParity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbParity.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.cbParity.FormattingEnabled = true;
            this.cbParity.Location = new System.Drawing.Point(136, 198);
            this.cbParity.Name = "cbParity";
            this.cbParity.Size = new System.Drawing.Size(104, 25);
            this.cbParity.TabIndex = 9;
            // 
            // lblStopBits
            // 
            this.lblStopBits.AutoSize = true;
            this.lblStopBits.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblStopBits.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblStopBits.Location = new System.Drawing.Point(20, 236);
            this.lblStopBits.Name = "lblStopBits";
            this.lblStopBits.Size = new System.Drawing.Size(44, 17);
            this.lblStopBits.TabIndex = 10;
            this.lblStopBits.Text = "停止位";
            // 
            // cbStopBits
            // 
            this.cbStopBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStopBits.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbStopBits.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.cbStopBits.FormattingEnabled = true;
            this.cbStopBits.Location = new System.Drawing.Point(20, 258);
            this.cbStopBits.Name = "cbStopBits";
            this.cbStopBits.Size = new System.Drawing.Size(104, 25);
            this.cbStopBits.TabIndex = 11;
            // 
            // pnlLine
            // 
            this.pnlLine.BackColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.pnlLine.Location = new System.Drawing.Point(20, 306);
            this.pnlLine.Name = "pnlLine";
            this.pnlLine.Size = new System.Drawing.Size(220, 1);
            this.pnlLine.TabIndex = 12;
            // 
            // btnOpenSerial
            // 
            this.btnOpenSerial.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnOpenSerial.FlatAppearance.BorderSize = 0;
            this.btnOpenSerial.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenSerial.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.btnOpenSerial.ForeColor = System.Drawing.Color.White;
            this.btnOpenSerial.Location = new System.Drawing.Point(20, 326);
            this.btnOpenSerial.Name = "btnOpenSerial";
            this.btnOpenSerial.Size = new System.Drawing.Size(220, 38);
            this.btnOpenSerial.TabIndex = 13;
            this.btnOpenSerial.Text = "打开串口";
            this.btnOpenSerial.UseVisualStyleBackColor = false;
            this.btnOpenSerial.Click += new System.EventHandler(this.btnOpenSerial_Click);
            // 
            // lblConnState
            // 
            this.lblConnState.AutoSize = true;
            this.lblConnState.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblConnState.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblConnState.Location = new System.Drawing.Point(20, 372);
            this.lblConnState.Name = "lblConnState";
            this.lblConnState.Size = new System.Drawing.Size(68, 17);
            this.lblConnState.TabIndex = 14;
            this.lblConnState.Text = "状态：已关闭";
            // 
            // lblOpsTitle
            // 
            this.lblOpsTitle.AutoSize = true;
            this.lblOpsTitle.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblOpsTitle.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblOpsTitle.Location = new System.Drawing.Point(20, 410);
            this.lblOpsTitle.Name = "lblOpsTitle";
            this.lblOpsTitle.Size = new System.Drawing.Size(70, 20);
            this.lblOpsTitle.TabIndex = 15;
            this.lblOpsTitle.Text = "常用操作";
            // 
            // btnClearLog
            // 
            this.btnClearLog.BackColor = System.Drawing.Color.White;
            this.btnClearLog.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(208, 215, 226);
            this.btnClearLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearLog.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.btnClearLog.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnClearLog.Location = new System.Drawing.Point(20, 438);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(220, 32);
            this.btnClearLog.TabIndex = 16;
            this.btnClearLog.Text = "清空日志";
            this.btnClearLog.UseVisualStyleBackColor = false;
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);
            // 
            // btnSaveLog
            // 
            this.btnSaveLog.BackColor = System.Drawing.Color.White;
            this.btnSaveLog.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(208, 215, 226);
            this.btnSaveLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveLog.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.btnSaveLog.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnSaveLog.Location = new System.Drawing.Point(20, 480);
            this.btnSaveLog.Name = "btnSaveLog";
            this.btnSaveLog.Size = new System.Drawing.Size(220, 32);
            this.btnSaveLog.TabIndex = 17;
            this.btnSaveLog.Text = "保存日志";
            this.btnSaveLog.UseVisualStyleBackColor = false;
            this.btnSaveLog.Click += new System.EventHandler(this.btnSaveLog_Click);
            // 
            // pnlSplit
            // 
            this.pnlSplit.BackColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.pnlSplit.Location = new System.Drawing.Point(279, 0);
            this.pnlSplit.Name = "pnlSplit";
            this.pnlSplit.Size = new System.Drawing.Size(1, 616);
            this.pnlSplit.TabIndex = 1;
            // 
            // chkVerbose
            // 
            this.chkVerbose.AutoSize = true;
            this.chkVerbose.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkVerbose.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.chkVerbose.Location = new System.Drawing.Point(300, 20);
            this.chkVerbose.Name = "chkVerbose";
            this.chkVerbose.Size = new System.Drawing.Size(110, 21);
            this.chkVerbose.TabIndex = 2;
            this.chkVerbose.Text = "显示接收明细";
            this.chkVerbose.UseVisualStyleBackColor = true;
            // 
            // lblFrameStat
            // 
            this.lblFrameStat.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblFrameStat.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblFrameStat.Location = new System.Drawing.Point(750, 22);
            this.lblFrameStat.Name = "lblFrameStat";
            this.lblFrameStat.Size = new System.Drawing.Size(210, 20);
            this.lblFrameStat.TabIndex = 3;
            this.lblFrameStat.Text = "收 0 帧    发 0 帧    错误 0";
            this.lblFrameStat.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtLog
            // 
            this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLog.BackColor = System.Drawing.Color.White;
            this.txtLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLog.DetectUrls = false;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtLog.Location = new System.Drawing.Point(300, 56);
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedVertical;
            this.txtLog.Size = new System.Drawing.Size(660, 452);
            this.txtLog.TabIndex = 4;
            this.txtLog.Text = "";
            this.txtLog.WordWrap = false;
            // 
            // lblSendTitle
            // 
            this.lblSendTitle.AutoSize = true;
            this.lblSendTitle.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblSendTitle.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblSendTitle.Location = new System.Drawing.Point(300, 522);
            this.lblSendTitle.Name = "lblSendTitle";
            this.lblSendTitle.Size = new System.Drawing.Size(128, 17);
            this.lblSendTitle.TabIndex = 5;
            this.lblSendTitle.Text = "发送报文（十六进制）";
            // 
            // txtSend
            // 
            this.txtSend.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSend.Font = new System.Drawing.Font("Consolas", 11F);
            this.txtSend.Location = new System.Drawing.Point(300, 544);
            this.txtSend.Name = "txtSend";
            this.txtSend.Size = new System.Drawing.Size(372, 25);
            this.txtSend.TabIndex = 6;
            this.txtSend.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSend_KeyDown);
            // 
            // btnSend
            // 
            this.btnSend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSend.FlatAppearance.BorderSize = 0;
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Location = new System.Drawing.Point(684, 542);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(86, 34);
            this.btnSend.TabIndex = 7;
            this.btnSend.Text = "发送";
            this.btnSend.UseVisualStyleBackColor = false;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // btnAddCrc
            // 
            this.btnAddCrc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddCrc.BackColor = System.Drawing.Color.White;
            this.btnAddCrc.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(208, 215, 226);
            this.btnAddCrc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCrc.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.btnAddCrc.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnAddCrc.Location = new System.Drawing.Point(778, 542);
            this.btnAddCrc.Name = "btnAddCrc";
            this.btnAddCrc.Size = new System.Drawing.Size(86, 34);
            this.btnAddCrc.TabIndex = 8;
            this.btnAddCrc.Text = "补CRC";
            this.btnAddCrc.UseVisualStyleBackColor = false;
            this.btnAddCrc.Click += new System.EventHandler(this.btnAddCrc_Click);
            // 
            // lblSendHint
            // 
            this.lblSendHint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSendHint.AutoSize = true;
            this.lblSendHint.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblSendHint.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblSendHint.Location = new System.Drawing.Point(300, 582);
            this.lblSendHint.Name = "lblSendHint";
            this.lblSendHint.Size = new System.Drawing.Size(340, 16);
            this.lblSendHint.TabIndex = 9;
            this.lblSendHint.Text = "例：输入 01 03 00 00 00 0A 后点「补CRC」自动追加校验字节";
            // 
            // pnlStatus
            // 
            this.pnlStatus.BackColor = System.Drawing.Color.FromArgb(238, 241, 244);
            this.pnlStatus.Controls.Add(this.lblStatus);
            this.pnlStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatus.Location = new System.Drawing.Point(0, 616);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(1000, 24);
            this.pnlStatus.TabIndex = 10;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblStatus.Location = new System.Drawing.Point(12, 4);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(140, 16);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "未连接串口      |      就绪";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.lblSendHint);
            this.Controls.Add(this.btnAddCrc);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.txtSend);
            this.Controls.Add(this.lblSendTitle);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.lblFrameStat);
            this.Controls.Add(this.chkVerbose);
            this.Controls.Add(this.pnlSplit);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlStatus);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Modbus RTU 串口调试助手  v1.0";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblParamTitle;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.ComboBox cbPort;
        private System.Windows.Forms.Button btnRefreshPort;
        private System.Windows.Forms.Label lblBaud;
        private System.Windows.Forms.ComboBox cbBaud;
        private System.Windows.Forms.Label lblDataBits;
        private System.Windows.Forms.ComboBox cbDataBits;
        private System.Windows.Forms.Label lblParity;
        private System.Windows.Forms.ComboBox cbParity;
        private System.Windows.Forms.Label lblStopBits;
        private System.Windows.Forms.ComboBox cbStopBits;
        private System.Windows.Forms.Panel pnlLine;
        private System.Windows.Forms.Button btnOpenSerial;
        private System.Windows.Forms.Label lblConnState;
        private System.Windows.Forms.Label lblOpsTitle;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.Button btnSaveLog;
        private System.Windows.Forms.Panel pnlSplit;
        private System.Windows.Forms.CheckBox chkVerbose;
        private System.Windows.Forms.Label lblFrameStat;
        private System.Windows.Forms.RichTextBox txtLog;
        private System.Windows.Forms.Label lblSendTitle;
        private System.Windows.Forms.TextBox txtSend;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Button btnAddCrc;
        private System.Windows.Forms.Label lblSendHint;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblStatus;
    }
}
