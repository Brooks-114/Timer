using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Xml.Serialization;
using Microsoft.Win32;
using System.Diagnostics;

namespace Timer
{
    public partial class Form1 : Form
    {
        private List<CountdownItem> countdowns = new List<CountdownItem>();
        private int currentCountdownIndex = 0;
        private Point mouseDownLocation;
        private string dataFilePath;
        private string settingsFilePath;
        private AppSettings appSettings;
        private bool isDragging = false;
        private string currentPositionPreset = "Custom";
        private float currentScaleFactor = 1.0f;
        private bool isPositionFixed = false;
        private float baseFontSize = 12.0f;

        // 使用属性封装边界控制
        private int left;
        private int top;

        public new int Left
        {
            get 
            { 
                return left; 
            }
            set
            {
                // 获取所有屏幕的总工作区域
                Rectangle WorkingArea = GetTotalWorkingArea();

                // 检查左边界
                if (value < WorkingArea.Left)
                {
                    left = WorkingArea.Left;
                }
                // 检查右边界
                else if (value > WorkingArea.Right - this.Width)
                {
                    left = WorkingArea.Right - this.Width;
                }
                // 正常情况，直接使用传入的值
                else
                {
                    left = value;
                }

                base.Left = left;
            }
        }

        public new int Top
        {
            get 
            { 
                return top; 
            }
            set
            {
                // 获取所有屏幕的总工作区域
                Rectangle WorkingArea = GetTotalWorkingArea();

                // 检查上边界
                if (value < WorkingArea.Top)
                {
                    top = WorkingArea.Top;
                }
                // 检查下边界
                else if (value > WorkingArea.Bottom - this.Height)
                {
                    top = WorkingArea.Bottom - this.Height;
                }
                // 正常情况，直接使用传入的值
                else
                {
                    top = value;
                }

                base.Top = top;
            }
        }

        public Form1()
        {
            InitializeComponent();
            dataFilePath = Path.Combine(Application.StartupPath, "countdowns.xml");
            settingsFilePath = Path.Combine(Application.StartupPath, "settings.xml");

            // 初始化位置属性
            top = base.Top;
            left = base.Left;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 检查数据文件是否存在
            if (!File.Exists(dataFilePath))
            {
                // 创建默认数据文件
                countdowns.Add(new CountdownItem
                {
                    Name = "新年",
                    TargetDate = new DateTime(DateTime.Now.Year + 1, 1, 1)
                });
                SaveCountdowns();
            }

            LoadSettings();
            LoadCountdowns();

            // 检查是否有有效的倒计日
            if (countdowns.Count == 0)
            {
                MessageBox.Show("没有可用的倒计日数据。程序将创建一个默认倒计日。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);

                countdowns.Add(new CountdownItem
                {
                    Name = "新年",
                    TargetDate = new DateTime(DateTime.Now.Year + 1, 1, 1)
                });
                SaveCountdowns();
            }

            // 检查当前选中的倒计日索引是否有效
            if (appSettings.CurrentCountdownIndex < 0 || appSettings.CurrentCountdownIndex >= countdowns.Count)
            {
                appSettings.CurrentCountdownIndex = 0;
                SaveSettings();
            }

            currentCountdownIndex = appSettings.CurrentCountdownIndex;

            // 设置缩放因子
            currentScaleFactor = appSettings.ScaleFactor;
            UpdateScaleMenu();

            // 设置位置预设
            currentPositionPreset = appSettings.PositionPreset;
            UpdatePositionMenu();

            // 设置位置固定状态
            isPositionFixed = (currentPositionPreset != "Custom");

            // 设置开机自启动状态
            runOnStartupToolStripMenuItem.Checked = appSettings.RunOnStartup;
            SetRunOnStartup(appSettings.RunOnStartup);

            // 应用字体和颜色设置
            ApplyFontAndColorSettings();

            // 更新显示
            UpdateCountdownDisplay();

            // 设置窗体位置和大小
            if (appSettings.WindowLocation.X != 0 || appSettings.WindowLocation.Y != 0)
            {
                this.Location = appSettings.WindowLocation;
                this.left = this.Location.X;
                this.top = this.Location.Y;

                // 如果位置被调整，保存新的位置
                if (this.Location != appSettings.WindowLocation)
                {
                    appSettings.WindowLocation = this.Location;
                    SaveSettings();
                }
            }
            else
            {
                SetFormPosition("BottomRight");
            }

            if (appSettings.WindowSize.Width != 0 && appSettings.WindowSize.Height != 0)
            {
                this.Size = appSettings.WindowSize;
            }

            // 监听系统显示设置更改事件
            SystemEvents.DisplaySettingsChanged += SystemEvents_DisplaySettingsChanged;
        }

        private Rectangle GetTotalWorkingArea()
        {
            Rectangle totalArea = Screen.PrimaryScreen.WorkingArea;

            foreach (Screen screen in Screen.AllScreens)
            {
                totalArea = Rectangle.Union(totalArea, screen.WorkingArea);
            }

            return totalArea;
        }

        private void ApplyFontAndColorSettings()
        {
            // 应用字体设置
            if (!string.IsNullOrEmpty(appSettings.FontName) && appSettings.FontSize > 0)
            {
                try
                {
                    FontStyle fontStyle = appSettings.FontBold ? FontStyle.Bold : FontStyle.Regular;
                    lblCountdown.Font = new Font(appSettings.FontName, appSettings.FontSize, fontStyle);
                    baseFontSize = appSettings.FontSize;
                }
                catch
                {
                    // 如果字体设置无效，使用默认字体
                    lblCountdown.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Bold);
                    baseFontSize = 12f;
                }
            }

            // 应用文字颜色设置
            if (!string.IsNullOrEmpty(appSettings.TextColor))
            {
                try
                {
                    lblCountdown.ForeColor = ColorTranslator.FromHtml(appSettings.TextColor);
                }
                catch
                {
                    // 如果颜色设置无效，使用默认颜色
                    lblCountdown.ForeColor = Color.Black;
                }
            }

            // 应用背景颜色设置
            if (!string.IsNullOrEmpty(appSettings.BackgroundColor))
            {
                try
                {
                    this.BackColor = ColorTranslator.FromHtml(appSettings.BackgroundColor);
                    lblCountdown.BackColor = ColorTranslator.FromHtml(appSettings.BackgroundColor);
                }
                catch
                {
                    // 如果颜色设置无效，使用默认颜色
                    this.BackColor = SystemColors.Control;
                    lblCountdown.BackColor = SystemColors.Control;
                }
            }
        }

        private void SystemEvents_DisplaySettingsChanged(object sender, EventArgs e)
        {
            // 系统显示设置更改时，重新定位窗口
            this.Invoke(new Action(() => {
                if (isPositionFixed)
                {
                    SetFormPosition(currentPositionPreset);
                }
            }));
        }

        private void SetFormPosition(string position)
        {
            this.StartPosition = FormStartPosition.Manual;
            Rectangle workingArea = Screen.GetWorkingArea(this);

            switch (position)
            {
                case "TopLeft":
                    this.Location = new Point(
                        workingArea.Left + 5,
                        workingArea.Top + 5);
                    isPositionFixed = true;
                    break;
                case "TopRight":
                    this.Location = new Point(
                        workingArea.Right - this.Width - 5,
                        workingArea.Top + 5);
                    isPositionFixed = true;
                    break;
                case "BottomLeft":
                    this.Location = new Point(
                        workingArea.Left + 5,
                        workingArea.Bottom - this.Height - 5);
                    isPositionFixed = true;
                    break;
                case "BottomRight":
                    this.Location = new Point(
                        workingArea.Right - this.Width - 5,
                        workingArea.Bottom - this.Height - 5);
                    isPositionFixed = true;
                    break;
                case "Custom":
                    isPositionFixed = false;
                    break;
            }

            currentPositionPreset = position;
            UpdatePositionMenu();
        }

        private void UpdatePositionMenu()
        {
            // 清除所有位置菜单项的选中状态
            topLeftToolStripMenuItem.Checked = false;
            topRightToolStripMenuItem.Checked = false;
            bottomLeftToolStripMenuItem.Checked = false;
            bottomRightToolStripMenuItem.Checked = false;
            customToolStripMenuItem.Checked = false;

            // 设置当前选中位置
            switch (currentPositionPreset)
            {
                case "TopLeft":
                    topLeftToolStripMenuItem.Checked = true;
                    break;
                case "TopRight":
                    topRightToolStripMenuItem.Checked = true;
                    break;
                case "BottomLeft":
                    bottomLeftToolStripMenuItem.Checked = true;
                    break;
                case "BottomRight":
                    bottomRightToolStripMenuItem.Checked = true;
                    break;
                case "Custom":
                    customToolStripMenuItem.Checked = true;
                    break;
            }
        }

        private void UpdateScaleMenu()
        {
            // 清除所有缩放菜单项的选中状态
            scale50ToolStripMenuItem.Checked = false;
            scale75ToolStripMenuItem.Checked = false;
            scale100ToolStripMenuItem.Checked = false;
            scale125ToolStripMenuItem.Checked = false;
            scale150ToolStripMenuItem.Checked = false;
            scale175ToolStripMenuItem.Checked = false;
            scale200ToolStripMenuItem.Checked = false;
            scale250ToolStripMenuItem.Checked = false;
            scale300ToolStripMenuItem.Checked = false;

            // 设置当前选中缩放
            if (Math.Abs(currentScaleFactor - 0.5f) < 0.01f)
                scale50ToolStripMenuItem.Checked = true;
            else if (Math.Abs(currentScaleFactor - 0.75f) < 0.01f)
                scale75ToolStripMenuItem.Checked = true;
            else if (Math.Abs(currentScaleFactor - 1.0f) < 0.01f)
                scale100ToolStripMenuItem.Checked = true;
            else if (Math.Abs(currentScaleFactor - 1.25f) < 0.01f)
                scale125ToolStripMenuItem.Checked = true;
            else if (Math.Abs(currentScaleFactor - 1.5f) < 0.01f)
                scale150ToolStripMenuItem.Checked = true;
            else if (Math.Abs(currentScaleFactor - 1.75f) < 0.01f)
                scale175ToolStripMenuItem.Checked = true;
            else if (Math.Abs(currentScaleFactor - 2.0f) < 0.01f)
                scale200ToolStripMenuItem.Checked = true;
            else if (Math.Abs(currentScaleFactor - 2.5f) < 0.01f)
                scale250ToolStripMenuItem.Checked = true;
            else if (Math.Abs(currentScaleFactor - 3.0f) < 0.01f)
                scale300ToolStripMenuItem.Checked = true;
        }

        private void LoadCountdowns()
        {
            if (File.Exists(dataFilePath))
            {
                try
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(List<CountdownItem>));
                    using (FileStream stream = new FileStream(dataFilePath, FileMode.Open))
                    {
                        countdowns = (List<CountdownItem>)serializer.Deserialize(stream);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("加载数据失败: " + ex.Message);
                    countdowns = new List<CountdownItem>();
                }
            }

            // 更新切换菜单
            UpdateSwitchMenu();
        }

        private void LoadSettings()
        {
            if (File.Exists(settingsFilePath))
            {
                try
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(AppSettings));
                    using (FileStream stream = new FileStream(settingsFilePath, FileMode.Open))
                    {
                        appSettings = (AppSettings)serializer.Deserialize(stream);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("加载设置失败: " + ex.Message);
                    appSettings = new AppSettings();
                }
            }
            else
            {
                appSettings = new AppSettings();
            }
        }

        private void SaveCountdowns()
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<CountdownItem>));
                using (FileStream stream = new FileStream(dataFilePath, FileMode.Create))
                {
                    serializer.Serialize(stream, countdowns);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存数据失败: " + ex.Message);
            }
        }

        private void SaveSettings()
        {
            try
            {
                // 更新当前设置
                appSettings.WindowLocation = this.Location;
                appSettings.WindowSize = this.Size;
                appSettings.RunOnStartup = runOnStartupToolStripMenuItem.Checked;
                appSettings.CurrentCountdownIndex = currentCountdownIndex;
                appSettings.PositionPreset = currentPositionPreset;
                appSettings.ScaleFactor = currentScaleFactor;

                // 保存字体设置
                appSettings.FontName = lblCountdown.Font.FontFamily.Name;
                appSettings.FontSize = lblCountdown.Font.Size;
                appSettings.FontBold = lblCountdown.Font.Bold;

                // 保存颜色设置
                appSettings.TextColor = ColorTranslator.ToHtml(lblCountdown.ForeColor);
                appSettings.BackgroundColor = ColorTranslator.ToHtml(this.BackColor);

                XmlSerializer serializer = new XmlSerializer(typeof(AppSettings));
                using (FileStream stream = new FileStream(settingsFilePath, FileMode.Create))
                {
                    serializer.Serialize(stream, appSettings);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存设置失败: " + ex.Message);
            }
        }

        private void SetRunOnStartup(bool runOnStartup)
        {
            try
            {
                RegistryKey rk = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);

                if (runOnStartup)
                {
                    // 检查程序路径是否有效
                    if (File.Exists(Application.ExecutablePath))
                    {
                        rk.SetValue(Application.ProductName, Application.ExecutablePath);
                    }
                    else
                    {
                        MessageBox.Show("无法设置开机自启动，程序路径无效。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        runOnStartupToolStripMenuItem.Checked = false;
                    }
                }
                else
                {
                    rk.DeleteValue(Application.ProductName, false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("设置开机自启动失败: " + ex.Message);
                runOnStartupToolStripMenuItem.Checked = false;
            }
        }

        private void UpdateCountdownDisplay()
        {
            if (countdowns.Count == 0) return;

            CountdownItem current = countdowns[currentCountdownIndex];
            TimeSpan remaining = current.TargetDate - DateTime.Now;

            if (remaining.TotalDays > 30)
            {
                lblCountdown.Text = $"{current.Name}: {remaining.Days} 天";
            }
            else if (remaining.TotalDays > 1)
            {
                lblCountdown.Text = $"{current.Name}: {remaining.Days} 天 {remaining.Hours} 小时";
            }
            else if (remaining.TotalHours > 1)
            {
                lblCountdown.Text = $"{current.Name}: {remaining.Hours} 小时 {remaining.Minutes} 分钟";
            }
            else if (remaining.TotalMinutes > 1)
            {
                lblCountdown.Text = $"{current.Name}: {remaining.Minutes} 分钟 {remaining.Seconds} 秒";
            }
            else if (remaining.TotalSeconds > 0)
            {
                lblCountdown.Text = $"{current.Name}: {remaining.Seconds} 秒";
            }
            else
            {
                lblCountdown.Text = $"{current.Name} 已到达!";
            }

            // 设置字体大小，根据缩放因子调整
            float scaledFontSize = baseFontSize * currentScaleFactor;
            lblCountdown.Font = new Font(lblCountdown.Font.FontFamily, scaledFontSize, lblCountdown.Font.Style);
            lblCountdown.TextAlign = ContentAlignment.MiddleCenter;

            // 调整窗体大小以适应文本，考虑缩放因子
            using (Graphics g = CreateGraphics())
            {
                SizeF textSize = g.MeasureString(lblCountdown.Text, lblCountdown.Font);
                this.Size = new Size(
                    (int)(textSize.Width) + 40,
                    (int)(textSize.Height) + 20);
            }

            // 如果位置是固定的，重新设置位置以确保在正确的位置
            if (isPositionFixed)
            {
                SetFormPosition(currentPositionPreset);
            }
        }

        private void UpdateSwitchMenu()
        {
            // 清除现有的切换菜单项
            switchCountdownToolStripMenuItem.DropDownItems.Clear();

            // 添加新的倒计日选项
            for (int i = 0; i < countdowns.Count; i++)
            {
                int index = i; // 创建局部变量以避免闭包问题
                ToolStripMenuItem item = new ToolStripMenuItem(countdowns[i].Name);
                item.Checked = (i == currentCountdownIndex);
                item.Click += (s, e) => {
                    // 检查索引是否有效
                    if (index >= 0 && index < countdowns.Count)
                    {
                        currentCountdownIndex = index;
                        UpdateCountdownDisplay();
                        UpdateSwitchMenu();
                        SaveSettings();
                    }
                    else
                    {
                        MessageBox.Show("无效的倒计日索引。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };
                switchCountdownToolStripMenuItem.DropDownItems.Add(item);

                this.Left += 0;
                this.Top += 0;
            }
        }

        private void TimerUpdate_Tick(object sender, EventArgs e)
        {
            UpdateCountdownDisplay();
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && !isPositionFixed)
            {
                mouseDownLocation = e.Location;
                isDragging = true;
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging && e.Button == MouseButtons.Left && !isPositionFixed)
            {
                this.Left += e.X - mouseDownLocation.X;
                this.Top += e.Y - mouseDownLocation.Y;
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
            // 当用户拖动窗口时，自动切换到自定义位置
            if (currentPositionPreset != "Custom")
            {
                currentPositionPreset = "Custom";
                isPositionFixed = false;
                UpdatePositionMenu();
                SaveSettings();
            }
        }

        private void LblCountdown_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging && e.Button == MouseButtons.Left && !isPositionFixed)
            {
                this.Left += e.X - mouseDownLocation.X;
                this.Top += e.Y - mouseDownLocation.Y;
            }
        }

        private void AddCountdownToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 临时关闭TopMost属性，确保编辑窗口可见
            this.TopMost = false;

            using (CountdownForm form = new CountdownForm())
            {
                // 设置编辑窗口的Owner为当前窗口，确保它显示在主窗口之上
                form.Owner = this;
                form.StartPosition = FormStartPosition.CenterParent;

                if (form.ShowDialog() == DialogResult.OK)
                {
                    countdowns.Add(form.Countdown);
                    currentCountdownIndex = countdowns.Count - 1;
                    UpdateCountdownDisplay();
                    UpdateSwitchMenu();
                    SaveCountdowns();
                    SaveSettings();
                }
            }

            // 恢复TopMost属性
            this.TopMost = true;
        }

        private void EditCountdownToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (countdowns.Count == 0) return;

            // 检查当前选中的倒计日索引是否有效
            if (currentCountdownIndex < 0 || currentCountdownIndex >= countdowns.Count)
            {
                MessageBox.Show("当前选中的倒计日无效。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                currentCountdownIndex = 0;
                UpdateCountdownDisplay();
                UpdateSwitchMenu();
                return;
            }

            // 临时关闭TopMost属性，确保编辑窗口可见
            this.TopMost = false;

            using (CountdownForm form = new CountdownForm(countdowns[currentCountdownIndex]))
            {
                // 设置编辑窗口的Owner为当前窗口，确保它显示在主窗口之上
                form.Owner = this;
                form.StartPosition = FormStartPosition.CenterParent;

                if (form.ShowDialog() == DialogResult.OK)
                {
                    countdowns[currentCountdownIndex] = form.Countdown;
                    UpdateCountdownDisplay();
                    UpdateSwitchMenu();
                    SaveCountdowns();
                }
            }

            // 恢复TopMost属性
            this.TopMost = true;
        }

        private void DeleteCountdownToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (countdowns.Count == 0) return;

            // 检查当前选中的倒计日索引是否有效
            if (currentCountdownIndex < 0 || currentCountdownIndex >= countdowns.Count)
            {
                MessageBox.Show("当前选中的倒计日无效。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                currentCountdownIndex = 0;
                UpdateCountdownDisplay();
                UpdateSwitchMenu();
                return;
            }

            if (MessageBox.Show($"确定要删除 '{countdowns[currentCountdownIndex].Name}' 吗?",
                "确认删除", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                countdowns.RemoveAt(currentCountdownIndex);
                if (currentCountdownIndex >= countdowns.Count)
                {
                    currentCountdownIndex = Math.Max(0, countdowns.Count - 1);
                }
                UpdateCountdownDisplay();
                UpdateSwitchMenu();
                SaveCountdowns();
                SaveSettings();
            }
        }

        private void PositionMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menuItem = sender as ToolStripMenuItem;
            if (menuItem != null)
            {
                string position = menuItem.Text;
                switch (position)
                {
                    case "左上角":
                        SetFormPosition("TopLeft");
                        break;
                    case "右上角":
                        SetFormPosition("TopRight");
                        break;
                    case "左下角":
                        SetFormPosition("BottomLeft");
                        break;
                    case "右下角":
                        SetFormPosition("BottomRight");
                        break;
                    case "自定义":
                        currentPositionPreset = "Custom";
                        isPositionFixed = false;
                        UpdatePositionMenu();
                        break;
                }
                SaveSettings();
            }
        }

        private void ScaleMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menuItem = sender as ToolStripMenuItem;
            if (menuItem != null)
            {
                string scaleText = menuItem.Text.Replace("%", "");
                if (float.TryParse(scaleText, out float scale))
                {
                    currentScaleFactor = scale / 100.0f;
                    UpdateScaleMenu();
                    UpdateCountdownDisplay();
                    SaveSettings();
                }
            }

            this.Left += 0;
            this.Top += 0;
        }

        private void CustomScaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 临时关闭TopMost属性，确保自定义缩放窗口可见
            this.TopMost = false;

            // 使用C#原生的方式实现自定义缩放输入
            using (CustomScaleForm scaleForm = new CustomScaleForm((int)(currentScaleFactor * 100)))
            {
                // 设置自定义缩放窗口的Owner为当前窗口
                scaleForm.Owner = this;
                scaleForm.StartPosition = FormStartPosition.CenterParent;

                if (scaleForm.ShowDialog() == DialogResult.OK)
                {
                    float scale = scaleForm.ScaleValue;
                    if (scale >= 10 && scale <= 500)
                    {
                        currentScaleFactor = scale / 100.0f;
                        UpdateScaleMenu();
                        UpdateCountdownDisplay();
                        SaveSettings();
                    }
                    else
                    {
                        MessageBox.Show("缩放比例必须在10%到500%之间。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            // 恢复TopMost属性
            this.TopMost = true;
        }

        private void FontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 临时关闭TopMost属性，确保字体对话框可见
            this.TopMost = false;

            // 设置字体对话框的当前字体
            fontDialog.Font = lblCountdown.Font;

            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                // 应用新字体
                lblCountdown.Font = fontDialog.Font;
                baseFontSize = lblCountdown.Font.Size;

                // 更新显示并保存设置
                UpdateCountdownDisplay();
                SaveSettings();
            }

            // 恢复TopMost属性
            this.TopMost = true;
        }

        private void TextColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 临时关闭TopMost属性，确保颜色对话框可见
            this.TopMost = false;

            // 设置颜色对话框的当前颜色
            colorDialog.Color = lblCountdown.ForeColor;

            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                // 应用新颜色
                lblCountdown.ForeColor = colorDialog.Color;

                // 保存设置
                SaveSettings();
            }

            // 恢复TopMost属性
            this.TopMost = true;
        }

        private void BackgroundColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 临时关闭TopMost属性，确保颜色对话框可见
            this.TopMost = false;

            // 设置颜色对话框的当前颜色
            colorDialog.Color = this.BackColor;

            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                // 应用新背景颜色
                this.BackColor = colorDialog.Color;
                lblCountdown.BackColor = colorDialog.Color;

                // 保存设置
                SaveSettings();
            }

            // 恢复TopMost属性
            this.TopMost = true;
        }

        private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 打开GitHub代码仓库
            try
            {
                string githubUrl = "https://github.com/Brooks-114/Timer.git";
                Process.Start(new ProcessStartInfo
                {
                    FileName = githubUrl,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"无法打开GitHub页面: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RunOnStartupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetRunOnStartup(runOnStartupToolStripMenuItem.Checked);
            SaveSettings();
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 取消事件监听
            SystemEvents.DisplaySettingsChanged -= SystemEvents_DisplaySettingsChanged;

            SaveSettings();
            Application.Exit();
        }

        private void NotifyIcon_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Show();
                this.WindowState = FormWindowState.Normal;
                this.BringToFront();
            }
        }
    }

    [Serializable]
    public class CountdownItem
    {
        public string Name { get; set; }
        public DateTime TargetDate { get; set; }
    }

    [Serializable]
    public class AppSettings
    {
        public Point WindowLocation { get; set; }
        public Size WindowSize { get; set; }
        public bool RunOnStartup { get; set; }
        public int CurrentCountdownIndex { get; set; }
        public string PositionPreset { get; set; }
        public float ScaleFactor { get; set; }

        // 字体设置
        public string FontName { get; set; }
        public float FontSize { get; set; }
        public bool FontBold { get; set; }

        // 颜色设置
        public string TextColor { get; set; }
        public string BackgroundColor { get; set; }

        public AppSettings()
        {
            WindowLocation = new Point(0, 0);
            WindowSize = new Size(0, 0);
            RunOnStartup = false;
            CurrentCountdownIndex = 0;
            PositionPreset = "BottomRight";
            ScaleFactor = 1.0f;

            // 默认字体设置
            FontName = "Microsoft Sans Serif";
            FontSize = 12f;
            FontBold = true;

            // 默认颜色设置
            TextColor = ColorTranslator.ToHtml(Color.Black);
            BackgroundColor = ColorTranslator.ToHtml(SystemColors.Control);
        }
    }
}