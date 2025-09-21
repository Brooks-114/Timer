namespace Timer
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

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblCountdown = new System.Windows.Forms.Label();
            this.contextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.addCountdownToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editCountdownToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteCountdownToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.switchCountdownToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.positionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.topLeftToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.topRightToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bottomLeftToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bottomRightToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.customToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.scaleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scale50ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scale75ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scale100ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scale125ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scale150ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scale175ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scale200ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scale250ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scale300ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.customScaleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.alwaysVisibleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.runOnStartupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timerUpdate = new System.Windows.Forms.Timer(this.components);
            this.timerAutoHide = new System.Windows.Forms.Timer(this.components);
            this.notifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.contextMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCountdown
            // 
            this.lblCountdown.AutoSize = true;
            this.lblCountdown.ContextMenuStrip = this.contextMenuStrip;
            this.lblCountdown.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCountdown.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountdown.Location = new System.Drawing.Point(0, 0);
            this.lblCountdown.Name = "lblCountdown";
            this.lblCountdown.Padding = new System.Windows.Forms.Padding(10);
            this.lblCountdown.Size = new System.Drawing.Size(115, 40);
            this.lblCountdown.TabIndex = 0;
            this.lblCountdown.Text = "Loading...";
            this.lblCountdown.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCountdown.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseDown);
            this.lblCountdown.MouseMove += new System.Windows.Forms.MouseEventHandler(this.lblCountdown_MouseMove);
            this.lblCountdown.MouseEnter += new System.EventHandler(this.lblCountdown_MouseEnter);
            this.lblCountdown.MouseLeave += new System.EventHandler(this.lblCountdown_MouseLeave);
            // 
            // contextMenuStrip
            // 
            this.contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addCountdownToolStripMenuItem,
            this.editCountdownToolStripMenuItem,
            this.deleteCountdownToolStripMenuItem,
            this.toolStripSeparator1,
            this.switchCountdownToolStripMenuItem,
            this.toolStripSeparator2,
            this.positionToolStripMenuItem,
            this.toolStripSeparator5,
            this.scaleToolStripMenuItem,
            this.toolStripSeparator4,
            this.alwaysVisibleToolStripMenuItem,
            this.runOnStartupToolStripMenuItem,
            this.toolStripSeparator3,
            this.aboutToolStripMenuItem,
            this.toolStripSeparator6,
            this.exitToolStripMenuItem});
            this.contextMenuStrip.Name = "contextMenuStrip";
            this.contextMenuStrip.Size = new System.Drawing.Size(181, 342);
            // 
            // addCountdownToolStripMenuItem
            // 
            this.addCountdownToolStripMenuItem.Name = "addCountdownToolStripMenuItem";
            this.addCountdownToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.addCountdownToolStripMenuItem.Text = "添加倒计日";
            this.addCountdownToolStripMenuItem.Click += new System.EventHandler(this.addCountdownToolStripMenuItem_Click);
            // 
            // editCountdownToolStripMenuItem
            // 
            this.editCountdownToolStripMenuItem.Name = "editCountdownToolStripMenuItem";
            this.editCountdownToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.editCountdownToolStripMenuItem.Text = "编辑倒计日";
            this.addCountdownToolStripMenuItem.Click += new System.EventHandler(this.editCountdownToolStripMenuItem_Click);
            // 
            // deleteCountdownToolStripMenuItem
            // 
            this.deleteCountdownToolStripMenuItem.Name = "deleteCountdownToolStripMenuItem";
            this.deleteCountdownToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.deleteCountdownToolStripMenuItem.Text = "删除倒计日";
            this.deleteCountdownToolStripMenuItem.Click += new System.EventHandler(this.deleteCountdownToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // switchCountdownToolStripMenuItem
            // 
            this.switchCountdownToolStripMenuItem.Name = "switchCountdownToolStripMenuItem";
            this.switchCountdownToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.switchCountdownToolStripMenuItem.Text = "切换倒计日";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(177, 6);
            // 
            // positionToolStripMenuItem
            // 
            this.positionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.topLeftToolStripMenuItem,
            this.topRightToolStripMenuItem,
            this.bottomLeftToolStripMenuItem,
            this.bottomRightToolStripMenuItem,
            this.customToolStripMenuItem});
            this.positionToolStripMenuItem.Name = "positionToolStripMenuItem";
            this.positionToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.positionToolStripMenuItem.Text = "位置";
            // 
            // topLeftToolStripMenuItem
            // 
            this.topLeftToolStripMenuItem.Name = "topLeftToolStripMenuItem";
            this.topLeftToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.topLeftToolStripMenuItem.Text = "左上角";
            this.topLeftToolStripMenuItem.Click += new System.EventHandler(this.positionMenuItem_Click);
            // 
            // topRightToolStripMenuItem
            // 
            this.topRightToolStripMenuItem.Name = "topRightToolStripMenuItem";
            this.topRightToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.topRightToolStripMenuItem.Text = "右上角";
            this.topRightToolStripMenuItem.Click += new System.EventHandler(this.positionMenuItem_Click);
            // 
            // bottomLeftToolStripMenuItem
            // 
            this.bottomLeftToolStripMenuItem.Name = "bottomLeftToolStripMenuItem";
            this.bottomLeftToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.bottomLeftToolStripMenuItem.Text = "左下角";
            this.bottomLeftToolStripMenuItem.Click += new System.EventHandler(this.positionMenuItem_Click);
            // 
            // bottomRightToolStripMenuItem
            // 
            this.bottomRightToolStripMenuItem.Name = "bottomRightToolStripMenuItem";
            this.bottomRightToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.bottomRightToolStripMenuItem.Text = "右下角";
            this.bottomRightToolStripMenuItem.Click += new System.EventHandler(this.positionMenuItem_Click);
            // 
            // customToolStripMenuItem
            // 
            this.customToolStripMenuItem.Name = "customToolStripMenuItem";
            this.customToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.customToolStripMenuItem.Text = "自定义";
            this.customToolStripMenuItem.Click += new System.EventHandler(this.positionMenuItem_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(177, 6);
            // 
            // scaleToolStripMenuItem
            // 
            this.scaleToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.scale50ToolStripMenuItem,
            this.scale75ToolStripMenuItem,
            this.scale100ToolStripMenuItem,
            this.scale125ToolStripMenuItem,
            this.scale150ToolStripMenuItem,
            this.scale175ToolStripMenuItem,
            this.scale200ToolStripMenuItem,
            this.scale250ToolStripMenuItem,
            this.scale300ToolStripMenuItem,
            this.customScaleToolStripMenuItem});
            this.scaleToolStripMenuItem.Name = "scaleToolStripMenuItem";
            this.scaleToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.scaleToolStripMenuItem.Text = "缩放比例";
            // 
            // scale50ToolStripMenuItem
            // 
            this.scale50ToolStripMenuItem.Name = "scale50ToolStripMenuItem";
            this.scale50ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.scale50ToolStripMenuItem.Text = "50%";
            this.scale50ToolStripMenuItem.Click += new System.EventHandler(this.scaleMenuItem_Click);
            // 
            // scale75ToolStripMenuItem
            // 
            this.scale75ToolStripMenuItem.Name = "scale75ToolStripMenuItem";
            this.scale75ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.scale75ToolStripMenuItem.Text = "75%";
            this.scale75ToolStripMenuItem.Click += new System.EventHandler(this.scaleMenuItem_Click);
            // 
            // scale100ToolStripMenuItem
            // 
            this.scale100ToolStripMenuItem.Name = "scale100ToolStripMenuItem";
            this.scale100ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.scale100ToolStripMenuItem.Text = "100%";
            this.scale100ToolStripMenuItem.Click += new System.EventHandler(this.scaleMenuItem_Click);
            // 
            // scale125ToolStripMenuItem
            // 
            this.scale125ToolStripMenuItem.Name = "scale125ToolStripMenuItem";
            this.scale125ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.scale125ToolStripMenuItem.Text = "125%";
            this.scale125ToolStripMenuItem.Click += new System.EventHandler(this.scaleMenuItem_Click);
            // 
            // scale150ToolStripMenuItem
            // 
            this.scale150ToolStripMenuItem.Name = "scale150ToolStripMenuItem";
            this.scale150ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.scale150ToolStripMenuItem.Text = "150%";
            this.scale150ToolStripMenuItem.Click += new System.EventHandler(this.scaleMenuItem_Click);
            // 
            // scale175ToolStripMenuItem
            // 
            this.scale175ToolStripMenuItem.Name = "scale175ToolStripMenuItem";
            this.scale175ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.scale175ToolStripMenuItem.Text = "175%";
            this.scale175ToolStripMenuItem.Click += new System.EventHandler(this.scaleMenuItem_Click);
            // 
            // scale200ToolStripMenuItem
            // 
            this.scale200ToolStripMenuItem.Name = "scale200ToolStripMenuItem";
            this.scale200ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.scale200ToolStripMenuItem.Text = "200%";
            this.scale200ToolStripMenuItem.Click += new System.EventHandler(this.scaleMenuItem_Click);
            // 
            // scale250ToolStripMenuItem
            // 
            this.scale250ToolStripMenuItem.Name = "scale250ToolStripMenuItem";
            this.scale250ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.scale250ToolStripMenuItem.Text = "250%";
            this.scale250ToolStripMenuItem.Click += new System.EventHandler(this.scaleMenuItem_Click);
            // 
            // scale300ToolStripMenuItem
            // 
            this.scale300ToolStripMenuItem.Name = "scale300ToolStripMenuItem";
            this.scale300ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.scale300ToolStripMenuItem.Text = "300%";
            this.scale300ToolStripMenuItem.Click += new System.EventHandler(this.scaleMenuItem_Click);
            // 
            // customScaleToolStripMenuItem
            // 
            this.customScaleToolStripMenuItem.Name = "customScaleToolStripMenuItem";
            this.customScaleToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.customScaleToolStripMenuItem.Text = "自定义...";
            this.customScaleToolStripMenuItem.Click += new System.EventHandler(this.customScaleToolStripMenuItem_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(177, 6);
            // 
            // alwaysVisibleToolStripMenuItem
            // 
            this.alwaysVisibleToolStripMenuItem.CheckOnClick = true;
            this.alwaysVisibleToolStripMenuItem.Name = "alwaysVisibleToolStripMenuItem";
            this.alwaysVisibleToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.alwaysVisibleToolStripMenuItem.Text = "始终显示";
            this.alwaysVisibleToolStripMenuItem.Click += new System.EventHandler(this.alwaysVisibleToolStripMenuItem_Click);
            // 
            // runOnStartupToolStripMenuItem
            // 
            this.runOnStartupToolStripMenuItem.CheckOnClick = true;
            this.runOnStartupToolStripMenuItem.Name = "runOnStartupToolStripMenuItem";
            this.runOnStartupToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.runOnStartupToolStripMenuItem.Text = "开机自启动";
            this.runOnStartupToolStripMenuItem.Click += new System.EventHandler(this.runOnStartupToolStripMenuItem_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(177, 6);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.aboutToolStripMenuItem.Text = "关于";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(177, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.exitToolStripMenuItem.Text = "退出";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // timerUpdate
            // 
            this.timerUpdate.Enabled = true;
            this.timerUpdate.Interval = 1000;
            this.timerUpdate.Tick += new System.EventHandler(this.timerUpdate_Tick);
            // 
            // timerAutoHide
            // 
            this.timerAutoHide.Interval = 1000;
            this.timerAutoHide.Tick += new System.EventHandler(this.timerAutoHide_Tick);
            // 
            // notifyIcon
            // 
            this.notifyIcon.ContextMenuStrip = this.contextMenuStrip;
            this.notifyIcon.Icon = ((System.Drawing.Icion)(resources.GetObject("notifyIcon.Icon")));
            this.notifyIcon.Text = "倒计日程序";
            this.notifyIcon.Visible = true;
            this.notifyIcon.MouseClick += new System.Windows.Forms.MouseEventHandler(this.notifyIcon_MouseClick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(300, 80);
            this.ContextMenuStrip = this.contextMenuStrip;
            this.Controls.Add(this.lblCountdown);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Opacity = 0.8D;
            this.ShowInTaskbar = false;
            this.Text = "倒计日程序";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseUp);
            this.MouseEnter += new System.EventHandler(this.Form1_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.Form1_MouseLeave);
            this.contextMenuStrip.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCountdown;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem addCountdownToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editCountdownToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteCountdownToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem switchCountdownToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem positionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem topLeftToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem topRightToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bottomLeftToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bottomRightToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem customToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem scaleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scale50ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scale75ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scale100ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scale125ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scale150ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scale175ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scale200ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scale250ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scale300ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem customScaleToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem alwaysVisibleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem runOnStartupToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.Timer timerUpdate;
        private System.Windows.Forms.Timer timerAutoHide;
        private System.Windows.Forms.NotifyIcon notifyIcon;
    }
}