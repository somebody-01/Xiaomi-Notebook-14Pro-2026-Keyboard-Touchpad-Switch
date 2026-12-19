using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

internal static class Program
{
	[DllImport("user32.dll")]
	private static extern bool SetProcessDPIAware();

	[STAThread]
	private static int Main(string[] args)
	{
		try
		{
			if (args.Length == 3 && args[0] == "--worker" && (args[1] == "disable" || args[1] == "restore"))
			{
				OperationResult operationResult;
				try
				{
					operationResult = Devices.Apply(args[1]);
				}
				catch (Exception ex)
				{
					operationResult = new OperationResult(success: false, "操作未完成：" + ex.Message);
				}
				using (FileStream stream = new FileStream(args[2], FileMode.CreateNew, FileAccess.Write, FileShare.Read))
				{
					using StreamWriter streamWriter = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					streamWriter.Write((operationResult.Success ? "1\n" : "0\n") + operationResult.Message);
				}
				return (!operationResult.Success) ? 1 : 0;
			}
			if (args.Length == 2 && args[0] == "--status-file")
			{
				File.WriteAllText(args[1], Devices.Status(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
				return 0;
			}
			SetProcessDPIAware();
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(defaultValue: false);
			if (args.Length == 2 && args[0] == "--preview")
			{
				using (SwitchForm switchForm = new SwitchForm())
				{
					switchForm.ShowInTaskbar = false;
					switchForm.Opacity = 0.0;
					switchForm.StartPosition = FormStartPosition.Manual;
					switchForm.Location = new Point(-32000, -32000);
					switchForm.Show();
					Application.DoEvents();
					switchForm.PerformLayout();
					using Bitmap bitmap = new Bitmap(switchForm.Width, switchForm.Height);
					switchForm.DrawToBitmap(bitmap, new Rectangle(Point.Empty, switchForm.Size));
					bitmap.Save(args[1], ImageFormat.Png);
				}
				return 0;
			}
			if (args.Length != 0)
			{
				return 2;
			}
			// Do not perform network I/O on the elevated worker, preview or status paths.
			using (var mainForm = new SwitchForm())
			{
				mainForm.Shown += (sender, e) => ReleaseChecker.OnShown(mainForm,
					"Xiaomi-Notebook-14Pro-2026-Keyboard-Touchpad-Switch",
					"Xiaomi-14Pro-2026-Keyboard-Touchpad-Switch", "Xiaomi14ProInput");
				Application.Run(mainForm);
			}
			return 0;
		}
		catch (Exception ex2)
		{
			if (args.Length == 0)
			{
				MessageBox.Show(ex2.Message, "无法打开设备开关", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			return 1;
		}
	}

	internal static OperationResult RunElevated(string action)
	{
		string text = Path.Combine(Path.GetTempPath(), "internal-input-" + Guid.NewGuid().ToString("N") + ".txt");
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo(Application.ExecutablePath, "--worker " + action + " \"" + text + "\"");
			processStartInfo.UseShellExecute = true;
			processStartInfo.Verb = "runas";
			processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
			using (Process process = Process.Start(processStartInfo))
			{
				process.WaitForExit();
			}
			if (!File.Exists(text))
			{
				return new OperationResult(success: false, "未收到操作结果，请查看上方状态后重试。");
			}
			string[] array = File.ReadAllText(text, Encoding.UTF8).Split(new char[1] { '\n' }, 2);
			if (array.Length != 2)
			{
				return new OperationResult(success: false, "未收到完整操作结果，请查看上方状态。");
			}
			return new OperationResult(array[0].Trim() == "1", array[1]);
		}
		catch (Win32Exception ex)
		{
			if (ex.NativeErrorCode == 1223)
			{
				return new OperationResult(success: false, "已取消管理员授权，未执行操作。");
			}
			return new OperationResult(success: false, "操作未完成：" + ex.Message);
		}
		finally
		{
			try
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
			}
			catch
			{
			}
		}
	}
}
