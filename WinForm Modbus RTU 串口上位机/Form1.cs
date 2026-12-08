using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ModbusSerialMaster
{
    public partial class Form1 : Form
    {
        // 串口对象
        private System.IO.Ports.SerialPort _serialPort;
        // 接收缓存，解决粘包半包
        private readonly List<byte> _recvBuffer = new List<byte>();
        // 半包超时定时器（只做心跳检查，不做超时计时）
        private readonly System.Windows.Forms.Timer _timeoutTimer = new System.Windows.Forms.Timer();

        private int _lastRecvTick = 0;                          // 最后一次收到数据的时刻（毫秒）
        private const int HalfPacketTimeoutMs = 200;            // 多久没收到数据算半包
        private int _lastSendTick = 0;                          // 最后一次发送的时刻（毫秒）
        private const int ResponseTimeoutMs = 800;              // 多久没应答算超时

        private int _rxFrames = 0;                              // 收到合法帧计数
        private int _txFrames = 0;                              // 发送帧计数
        private int _errFrames = 0;                             // 异常/错误计数
        private string _connDesc = "";                          // 当前串口参数描述，状态栏用
        private int _lastScrollTick = 0;                        // 上次滚动日志区的时刻，用于节流

        private const int MaxLogLines = 5000;    // 超过这个行数就裁剪
        private const int KeepLogLines = 3000;   // 裁剪后保留最近多少行

        public Form1()
        {
            InitializeComponent();
            this.FormClosing += Form1_FormClosing;
            _timeoutTimer.Interval = 50;        // 这里只是"检查频率"，不是超时时间
            _timeoutTimer.Tick += TimeoutTimer_Tick;
            _timeoutTimer.Start();              // 窗体创建时就启动，一直跑着
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 串口列表
            cbPort.Items.AddRange(System.IO.Ports.SerialPort.GetPortNames());
            if (cbPort.Items.Count > 0) cbPort.SelectedIndex = 0;

            // 波特率
            cbBaud.Items.AddRange(new object[] { "9600", "19200", "38400", "57600", "115200" });
            cbBaud.SelectedItem = "9600";

            // 数据位 / 校验位 / 停止位
            cbDataBits.Items.AddRange(new object[] { "5", "6", "7", "8" });
            cbDataBits.SelectedItem = "8";

            cbParity.Items.AddRange(new object[] { "None", "Odd", "Even", "Mark", "Space" });
            cbParity.SelectedItem = "None";

            cbStopBits.Items.AddRange(new object[] { "1", "1.5", "2" });
            cbStopBits.SelectedItem = "1";

            chkVerbose.Checked = false;
            UpdateConnState(false);
            UpdateFrameStat();
        }

        // ================= 串口开关 =================

        private void btnOpenSerial_Click(object sender, EventArgs e)
        {
            // 已经开着，走关闭流程
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.Close();
                _serialPort.Dispose();
                _serialPort = null;

                lock (_recvBuffer) _recvBuffer.Clear();
                _lastRecvTick = 0;
                _lastSendTick = 0;

                btnOpenSerial.Text = "打开串口";
                SetParamEnabled(true);
                UpdateConnState(false);
                AppendLog("[SYS ] 串口已关闭");
                return;
            }

            if (cbPort.SelectedItem == null) { MessageBox.Show("请选择串口号"); return; }
            if (cbBaud.SelectedItem == null) { MessageBox.Show("请选择波特率"); return; }
            if (cbDataBits.SelectedItem == null || cbParity.SelectedItem == null || cbStopBits.SelectedItem == null)
            {
                MessageBox.Show("请选择完整串口参数");
                return;
            }

            _serialPort = new System.IO.Ports.SerialPort
            {
                PortName = cbPort.SelectedItem.ToString(),
                BaudRate = int.Parse(cbBaud.SelectedItem.ToString()),
                DataBits = int.Parse(cbDataBits.SelectedItem.ToString()),
                Parity = (System.IO.Ports.Parity)Enum.Parse(
                             typeof(System.IO.Ports.Parity), cbParity.SelectedItem.ToString()),
                StopBits = ParseStopBits(cbStopBits.SelectedItem.ToString())
            };

            _serialPort.DataReceived += SerialPort_DataReceived;
            try
            {
                _serialPort.Open();

                _connDesc = string.Format("{0}  {1}  {2}-{3}-{4}",
                    _serialPort.PortName,
                    _serialPort.BaudRate,
                    _serialPort.DataBits,
                    ParityChar(cbParity.SelectedItem.ToString()),
                    cbStopBits.SelectedItem.ToString());

                btnOpenSerial.Text = "关闭串口";
                SetParamEnabled(false);
                UpdateConnState(true);
                AppendLog("[SYS ] 串口已打开 " + _connDesc);
            }
            catch (Exception ex)
            {
                AppendLog("[ERR ] 串口打开失败：" + ex.Message);
                _serialPort.DataReceived -= SerialPort_DataReceived;
                _serialPort.Dispose();
                _serialPort = null;
                UpdateConnState(false);
            }
        }

        // 单独处理 1.5（Enum.Parse 认不了这个值）
        private static System.IO.Ports.StopBits ParseStopBits(string s)
        {
            switch (s)
            {
                case "1.5": return System.IO.Ports.StopBits.OnePointFive;
                case "2": return System.IO.Ports.StopBits.Two;
                default: return System.IO.Ports.StopBits.One;
            }
        }

        // 校验位转成状态栏显示用的单字母
        private static string ParityChar(string parity)
        {
            switch (parity)
            {
                case "Odd": return "O";
                case "Even": return "E";
                case "Mark": return "M";
                case "Space": return "S";
                default: return "N";
            }
        }

        // 打开串口后参数控件禁用，防止界面显示和实际串口配置不一致
        private void SetParamEnabled(bool on)
        {
            cbPort.Enabled = on;
            cbBaud.Enabled = on;
            cbDataBits.Enabled = on;
            cbParity.Enabled = on;
            cbStopBits.Enabled = on;
            btnRefreshPort.Enabled = on;
        }

        // ================= 接收 =================

        private void SerialPort_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            try
            {
                if (_serialPort == null || !_serialPort.IsOpen) return;
                int readLen = _serialPort.BytesToRead;
                if (readLen <= 0) return;

                byte[] tempBuf = new byte[readLen];
                _serialPort.Read(tempBuf, 0, readLen);

                lock (_recvBuffer)
                {
                    _recvBuffer.AddRange(tempBuf);
                }

                if (chkVerbose.Checked)
                    AppendLog("[RX* ] 收到 " + readLen + " 字节：" + BytesToHex(tempBuf));

                _lastRecvTick = Environment.TickCount;
                ParseFrame();
            }
            catch (Exception ex)
            {
                AppendLog("[ERR ] 串口接收异常：" + ex.Message);
            }
        }

        // ================= 解析 =================

        private void ParseFrame()
        {
            lock (_recvBuffer)
            {
                while (_recvBuffer.Count >= 5)
                {
                    byte funcCode = _recvBuffer[1];
                    bool isExceptionResp = (funcCode & 0x80) != 0;
                    int frameLen;

                    if (isExceptionResp)
                    {
                        frameLen = 5;                       // 异常应答固定 5 字节
                    }
                    else if (funcCode == 0x01 || funcCode == 0x02 || funcCode == 0x03 || funcCode == 0x04)
                    {
                        if (_recvBuffer.Count < 3) break;
                        frameLen = 3 + _recvBuffer[2] + 2;   // 读类：3 字节头 + 数据长度 + 2 字节 CRC
                    }
                    else if (funcCode == 0x05 || funcCode == 0x06 || funcCode == 0x0F || funcCode == 0x10)
                    {
                        frameLen = 8;                       // 单写/多写应答固定 8 字节
                    }
                    else
                    {
                        _recvBuffer.RemoveAt(0);            // 未知功能码，丢 1 字节继续找
                        continue;
                    }

                    if (_recvBuffer.Count < frameLen) break; // 不够一整帧，等后续数据

                    byte[] frame = _recvBuffer.GetRange(0, frameLen).ToArray();   // 先不删

                    ushort crcCalc = CalcCRC16(frame, frame.Length - 2);
                    ushort crcRecv = (ushort)(frame[frame.Length - 1] << 8 | frame[frame.Length - 2]);

                    if (crcCalc == crcRecv)
                    {
                        _recvBuffer.RemoveRange(0, frameLen);   // 确认是帧才删
                        _lastSendTick = 0;                      // 设备有回应，清掉应答超时计时
                        _rxFrames++;

                        if (isExceptionResp)
                        {
                            _errFrames++;
                            AppendLog("[ERR ] Modbus 异常应答 · 异常码 " + frame[2].ToString("X2")
                                      + " 报文：" + BytesToHex(frame));
                        }
                        else
                        {
                            AppendLog("[RX  ] " + BytesToHex(frame));
                        }
                        UpdateFrameStat();
                    }
                    else
                    {
                        _errFrames++;
                        _recvBuffer.RemoveAt(0);                // 不是帧，只丢 1 字节重新对齐
                        AppendLog("[ERR ] CRC 校验失败：" + BytesToHex(frame));
                        UpdateFrameStat();
                    }
                }
            }
        }

        // ================= 定时检查 =================

        private void TimeoutTimer_Tick(object sender, EventArgs e)
        {
            // 1) 应答超时：和半包无关，先判断
            if (_lastSendTick != 0 && unchecked(Environment.TickCount - _lastSendTick) > ResponseTimeoutMs)
            {
                _lastSendTick = 0;
                _errFrames++;
                AppendLog("[WARN] 应答超时：" + ResponseTimeoutMs + "ms 内未收到设备回复");
                UpdateFrameStat();
            }

            // 2) 半包超时：一段时间没有新数据，缓存里还有残包就清掉
            int idle = unchecked(Environment.TickCount - _lastRecvTick);
            if (idle < HalfPacketTimeoutMs) return;

            lock (_recvBuffer)
            {
                if (_recvBuffer.Count > 0)
                {
                    AppendLog("[WARN] 半包超时，清空缓存：" + BytesToHex(_recvBuffer.ToArray()));
                    _recvBuffer.Clear();
                }
            }
        }

        // ================= 发送 =================

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                MessageBox.Show("请先打开串口");
                return;
            }

            string hex = txtSend.Text.Trim().Replace(" ", "");
            if (hex.Length == 0)
            {
                MessageBox.Show("请输入要发送的十六进制报文");
                return;
            }

            try
            {
                byte[] sendData = HexToBytes(hex);

                lock (_recvBuffer) _recvBuffer.Clear();   // 发新指令前，清掉上一次的残留
                _serialPort.Write(sendData, 0, sendData.Length);

                _txFrames++;
                _lastSendTick = Environment.TickCount;
                AppendLog("[TX  ] " + BytesToHex(sendData));
                UpdateFrameStat();
            }
            catch (Exception ex)
            {
                AppendLog("[ERR ] 发送异常：" + ex.Message);
            }
        }

        // 回车直接发送
        private void txtSend_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;   // 挡掉回车换行和"叮"的提示音
                btnSend.PerformClick();
            }
        }

        // ================= 补 CRC =================

        private void btnAddCrc_Click(object sender, EventArgs e)
        {
            try
            {
                byte[] body = HexToBytes(txtSend.Text.Trim());
                if (body.Length == 0)
                {
                    MessageBox.Show("请先输入报文内容");
                    return;
                }

                // 防呆：末尾两字节已经是正确 CRC 就不重复追加
                if (body.Length >= 3)
                {
                    ushort crcCheck = CalcCRC16(body, body.Length - 2);
                    ushort tail = (ushort)(body[body.Length - 1] << 8 | body[body.Length - 2]);
                    if (crcCheck == tail)
                    {
                        MessageBox.Show("这一帧已经带正确的 CRC，不需要补");
                        return;
                    }
                }

                byte[] full = new byte[body.Length + 2];
                Array.Copy(body, 0, full, 0, body.Length);

                ushort crc = CalcCRC16(body, body.Length);
                full[body.Length] = (byte)(crc & 0xFF);            // 低字节在前
                full[body.Length + 1] = (byte)((crc >> 8) & 0xFF); // 高字节在后

                txtSend.Text = BytesToHex(full);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "补CRC失败");
            }
        }

        // ================= 刷新端口 =================

        private void btnRefreshPort_Click(object sender, EventArgs e)
        {
            string keep = cbPort.SelectedItem == null ? null : cbPort.SelectedItem.ToString();
            cbPort.Items.Clear();
            cbPort.Items.AddRange(System.IO.Ports.SerialPort.GetPortNames());

            if (keep != null && cbPort.Items.Contains(keep))
                cbPort.SelectedItem = keep;
            else if (cbPort.Items.Count > 0)
                cbPort.SelectedIndex = 0;

            AppendLog("[SYS ] 串口列表已刷新，共 " + cbPort.Items.Count + " 个端口");
        }

        // ================= 工具函数 =================

        // CRC16 Modbus 标准算法
        public static ushort CalcCRC16(byte[] data, int len)
        {
            ushort crc = 0xFFFF;
            for (int i = 0; i < len; i++)
            {
                crc ^= data[i];
                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 0x0001) != 0)
                    {
                        crc >>= 1;
                        crc ^= 0xA001;
                    }
                    else
                    {
                        crc >>= 1;
                    }
                }
            }
            return crc;
        }

        public static string BytesToHex(byte[] data)
        {
            return BitConverter.ToString(data).Replace("-", " ");
        }

        public static byte[] HexToBytes(string hexStr)
        {
            hexStr = hexStr.Replace(" ", "").Replace("\r", "").Replace("\n", "");

            if (hexStr.Length % 2 != 0)
                throw new ArgumentException("十六进制字符长度必须为偶数，请检查输入");

            byte[] buf = new byte[hexStr.Length / 2];
            for (int i = 0; i < buf.Length; i++)
            {
                string sub = hexStr.Substring(i * 2, 2);
                byte b;
                if (!byte.TryParse(sub, System.Globalization.NumberStyles.HexNumber, null, out b))
                {
                    throw new ArgumentException("包含非法十六进制字符：" + sub);
                }
                buf[i] = b;
            }
            return buf;
        }

        // ================= 日志 =================

        private void AppendLog(string msg)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.BeginInvoke(new Action(() => AppendLog(msg)));
                return;
            }

            // 超限裁剪：按“字符区间”删最老的行，而不是给 Text 赋纯文本
            // （赋 Text 会把整篇日志的 RTF 格式清成单色，红绿全变一个颜色）
            int lineCount = txtLog.GetLineFromCharIndex(txtLog.TextLength) + 1;
            if (lineCount > MaxLogLines)
            {
                int cutChar = txtLog.GetFirstCharIndexFromLine(lineCount - KeepLogLines);
                if (cutChar > 0)
                {
                    // 只读状态下 SelectedText 删不掉（静默失效），先临时关掉只读
                    bool readOnly = txtLog.ReadOnly;
                    txtLog.ReadOnly = false;
                    txtLog.Select(0, cutChar);
                    txtLog.SelectedText = string.Empty;   // 删掉前半段，后半段颜色保留
                    txtLog.ReadOnly = readOnly;
                    txtLog.Select(txtLog.TextLength, 0);
                }
            }

            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.SelectionLength = 0;

            // 时间戳
            txtLog.SelectionColor = Color.FromArgb(156, 163, 175);
            txtLog.AppendText(DateTime.Now.ToString("HH:mm:ss.fff") + "  ");

            // 正文按类型上色
            txtLog.SelectionColor = PickColor(msg);
            txtLog.AppendText(msg + "\r\n");

            txtLog.SelectionColor = Color.FromArgb(31, 41, 55);

            // 滚动到底部：节流，100ms 内最多滚一次
            // （ScrollToCaret 一次约 4ms，每条日志都滚会让高频接收明显卡顿）
            int nowTick = Environment.TickCount;
            if (unchecked(nowTick - _lastScrollTick) >= 100)
            {
                _lastScrollTick = nowTick;
                txtLog.ScrollToCaret();
            }
        }

        private static Color PickColor(string msg)
        {
            if (msg.StartsWith("[TX")) return Color.FromArgb(37, 99, 235);       // 发送-蓝
            if (msg.StartsWith("[RX")) return Color.FromArgb(15, 157, 88);      // 接收-绿
            if (msg.StartsWith("[WARN")) return Color.FromArgb(217, 119, 6);    // 警告-橙
            if (msg.StartsWith("[ERR")) return Color.FromArgb(220, 38, 38);     // 错误-红
            return Color.FromArgb(107, 114, 128);                               // 系统-灰
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            txtLog.Clear();
        }

        private void btnSaveLog_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "文本文件(*.txt)|*.txt";
            sfd.FileName = "ModbusLog_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllText(sfd.FileName, txtLog.Text);
                    AppendLog("[SYS ] 日志已保存：" + sfd.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "保存失败");
                }
            }
        }

        // ================= 状态显示 =================

        private void UpdateConnState(bool open)
        {
            if (open)
            {
                lblConnState.Text = "状态：已打开";
                lblConnState.ForeColor = Color.FromArgb(15, 157, 88);
                lblStatus.Text = _connDesc + "      |      已连接";
            }
            else
            {
                lblConnState.Text = "状态：已关闭";
                lblConnState.ForeColor = Color.FromArgb(220, 38, 38);
                lblStatus.Text = "未连接串口      |      就绪";
            }
        }

        private void UpdateFrameStat()
        {
            if (lblFrameStat.InvokeRequired)
            {
                lblFrameStat.BeginInvoke(new Action(UpdateFrameStat));
                return;
            }
            lblFrameStat.Text = string.Format("收 {0} 帧    发 {1} 帧    错误 {2}",
                _rxFrames, _txFrames, _errFrames);
        }

        // ================= 退出清理 =================

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_timeoutTimer != null)
            {
                _timeoutTimer.Stop();
                _timeoutTimer.Dispose();
            }

            if (_serialPort != null)
            {
                if (_serialPort.IsOpen) _serialPort.Close();
                _serialPort.Dispose();
                _serialPort = null;
            }
        }
    }
}
