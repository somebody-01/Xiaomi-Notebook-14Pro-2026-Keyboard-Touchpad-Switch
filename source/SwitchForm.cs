using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

internal sealed class SwitchForm : Form
{
	private readonly Label status = new Label();

	private readonly Label result = new Label();

	private readonly Button disable = new Button();

	private readonly Button restore = new Button();

	private readonly LinkLabel refresh = new LinkLabel();

	private readonly Timer statusTimer = new Timer();

	private bool busy;

	internal SwitchForm()
	{
		SuspendLayout();
		float scale;
		using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero))
		{
			scale = graphics.DpiX / 96f;
		}
		Func<int, int> func = (int value) => (int)Math.Round((float)value * scale);
		base.AutoScaleMode = AutoScaleMode.None;
		Text = "小米笔记本14pro_2026键盘触控板关闭与启动程序";
		Font = new Font("Microsoft YaHei UI", 10.5f);
		base.ClientSize = new Size(func(620), func(460));
		base.StartPosition = FormStartPosition.CenterScreen;
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		BackColor = Color.FromArgb(246, 247, 249);
		base.Padding = new Padding(func(24));
		base.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? SystemIcons.Application;
		TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 1,
			RowCount = 7,
			Margin = new Padding(0)
		};
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, func(72)));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, func(53)));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, func(84)));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, func(64)));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, func(32)));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, func(44)));
		base.Controls.Add(tableLayoutPanel);
		Label control = new Label
		{
			Text = "小米笔记本14pro_2026\r\n键盘触控板关闭与启动程序",
			Font = new Font(Font.FontFamily, 17f, FontStyle.Bold),
			Dock = DockStyle.Fill,
			Margin = new Padding(0)
		};
		Label control2 = new Label
		{
			Text = "关闭内置设备前，请确认外接键盘和鼠标都能用。\r\n触摸板通常会立即切换，键盘需手动重启后才生效。程序不会自动重启。",
			ForeColor = Color.FromArgb(80, 85, 95),
			Dock = DockStyle.Fill,
			Margin = new Padding(0)
		};
		status.Dock = DockStyle.Fill;
		status.BackColor = Color.White;
		status.Padding = new Padding(func(12), func(12), func(8), func(8));
		status.Margin = new Padding(0, 0, 0, func(12));
		tableLayoutPanel.Controls.Add(control, 0, 0);
		tableLayoutPanel.Controls.Add(control2, 0, 1);
		tableLayoutPanel.Controls.Add(status, 0, 2);
		TableLayoutPanel tableLayoutPanel2 = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 2,
			RowCount = 1,
			Margin = new Padding(0, func(2), 0, func(10))
		};
		tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
		tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
		disable.Text = "关闭内置键盘和触摸板";
		restore.Text = "恢复内置键盘和触摸板";
		disable.Dock = (restore.Dock = DockStyle.Fill);
		disable.Margin = new Padding(0, 0, func(6), 0);
		restore.Margin = new Padding(func(6), 0, 0, 0);
		disable.UseVisualStyleBackColor = (restore.UseVisualStyleBackColor = true);
		tableLayoutPanel2.Controls.Add(disable, 0, 0);
		tableLayoutPanel2.Controls.Add(restore, 1, 0);
		tableLayoutPanel.Controls.Add(tableLayoutPanel2, 0, 3);
		refresh.Text = "刷新状态";
		refresh.AutoSize = true;
		refresh.Margin = new Padding(0, 0, 0, 0);
		refresh.LinkClicked += delegate
		{
			RefreshStatus();
		};
		var links = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 2,
			RowCount = 1,
			Margin = new Padding(0)
		};
		links.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		links.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
		var updates = new LinkLabel
		{
			Text = "检查更新",
			AutoSize = true,
			Anchor = AnchorStyles.Top | AnchorStyles.Right,
			Margin = new Padding(func(12), 0, 0, 0)
		};
		updates.LinkClicked += delegate
		{
			const string releases = "https://github.com/somebody-01/Xiaomi-Notebook-14Pro-2026-Keyboard-Touchpad-Switch/releases";
			try
			{
				Process.Start(new ProcessStartInfo(releases) { UseShellExecute = true })?.Dispose();
			}
			catch (Exception)
			{
				MessageBox.Show(this, "无法打开默认浏览器。请在浏览器中打开以下地址查看版本更新。\r\n\r\n" + releases,
					"检查更新", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		};
		links.Controls.Add(refresh, 0, 0);
		links.Controls.Add(updates, 1, 0);
		tableLayoutPanel.Controls.Add(links, 0, 4);
		result.Dock = DockStyle.Fill;
		result.Margin = new Padding(0);
		result.ForeColor = Color.FromArgb(80, 85, 95);
		result.Text = "点击操作按钮后，允许 Windows 管理员授权即可。";
		tableLayoutPanel.Controls.Add(result, 0, 5);
		var upgradeNotice = new Label
		{
			Text = "升级或卸载前，请先保存工作。如已关闭内置键盘和触摸板，\r\n"
				+ "请在退出程序前恢复两者，手动重启 Windows 并确认两者都能用。",
			ForeColor = Color.FromArgb(80, 85, 95),
			Dock = DockStyle.Fill,
			Margin = new Padding(0)
		};
		tableLayoutPanel.Controls.Add(upgradeNotice, 0, 6);
		disable.Click += async delegate
		{
			await RunAction("disable");
		};
		restore.Click += async delegate
		{
			await RunAction("restore");
		};
		base.FormClosing += delegate(object sender, FormClosingEventArgs e)
		{
			if (busy)
			{
				e.Cancel = true;
			}
		};
		RefreshStatus();
		statusTimer.Interval = 2000;
		statusTimer.Tick += delegate
		{
			if (!busy)
			{
				RefreshStatus();
			}
		};
		statusTimer.Start();
		base.Activated += delegate
		{
			if (!busy)
			{
				RefreshStatus();
			}
		};
		base.FormClosed += delegate
		{
			statusTimer.Dispose();
		};
		ResumeLayout(performLayout: true);
	}

	private void RefreshStatus()
	{
		status.Text = Devices.Status();
		refresh.Text = "刷新状态（更新时间 " + DateTime.Now.ToString("HH:mm:ss") + "）";
	}

	private async Task RunAction(string action)
	{
		busy = true;
		Button button = disable;
		Button button2 = restore;
		bool flag = (refresh.Enabled = false);
		bool enabled = (button2.Enabled = flag);
		button.Enabled = enabled;
		result.ForeColor = Color.FromArgb(80, 85, 95);
		result.Text = "正在应用设置，请在 Windows 提示中允许管理员授权……";
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				OperationResult response = await Task.Run(() => Program.RunElevated(action));
				result.ForeColor = (response.Success ? Color.FromArgb(24, 112, 71) : Color.FromArgb(153, 78, 12));
				result.Text = response.Message;
			}
			catch (Exception ex)
			{
				result.ForeColor = Color.FromArgb(153, 78, 12);
				result.Text = "操作未完成：" + ex.Message;
			}
		}
		finally
		{
			RefreshStatus();
			busy = false;
			Button button3 = disable;
			Button button4 = restore;
			bool flag4 = (refresh.Enabled = true);
			bool enabled2 = (button4.Enabled = flag4);
			button3.Enabled = enabled2;
		}
	}
}
