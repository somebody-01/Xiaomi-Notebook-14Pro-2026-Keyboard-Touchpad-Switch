using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.Win32;

internal static class Devices
{
	internal const string KeyboardId = "ACPI\\MSFT0001\\4&2D7CCDC6&0";

	internal const string TouchpadId = "ACPI\\BLTP7853\\4&12050D0C&0";

	private const string DriverKey = "SYSTEM\\CurrentControlSet\\Services\\i8042prt";

	private const uint CmDisablePersist = 8u;

	private const uint DnStarted = 8u;

	[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	private static extern uint CM_Locate_DevNodeW(out uint device, string id, uint flags);

	[DllImport("cfgmgr32.dll", ExactSpelling = true)]
	private static extern uint CM_Get_DevNode_Status(out uint status, out uint problem, uint device, uint flags);

	[DllImport("cfgmgr32.dll", ExactSpelling = true)]
	private static extern uint CM_Disable_DevNode(uint device, uint flags);

	[DllImport("cfgmgr32.dll", ExactSpelling = true)]
	private static extern uint CM_Enable_DevNode(uint device, uint flags);

	[DllImport("cfgmgr32.dll", ExactSpelling = true)]
	private static extern uint CM_MapCrToWin32Err(uint result, uint defaultError);

	private static RegistryKey OpenMachine()
	{
		return RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
	}

	private static int ReadStart()
	{
		using RegistryKey registryKey = OpenMachine();
		using RegistryKey registryKey2 = registryKey.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\i8042prt", writable: false);
		if (registryKey2 == null || registryKey2.GetValue("Start") == null)
		{
			throw new InvalidOperationException("未找到本机内置键盘驱动设置。");
		}
		return Convert.ToInt32(registryKey2.GetValue("Start"));
	}

	private static void WriteStart(int start)
	{
		using (RegistryKey registryKey = OpenMachine())
		{
			using RegistryKey registryKey2 = registryKey.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\i8042prt", writable: true);
			if (registryKey2 == null)
			{
				throw new InvalidOperationException("未找到本机内置键盘驱动设置。");
			}
			registryKey2.SetValue("Start", start, RegistryValueKind.DWord);
		}
		if (ReadStart() != start)
		{
			throw new InvalidOperationException("键盘设置未能保存。");
		}
	}

	private static void ValidateService(string id, string expected)
	{
		using RegistryKey registryKey = OpenMachine();
		using RegistryKey registryKey2 = registryKey.OpenSubKey("SYSTEM\\CurrentControlSet\\Enum\\" + id, writable: false);
		string a = ((registryKey2 == null) ? null : (registryKey2.GetValue("Service") as string));
		if (!string.Equals(a, expected, StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException("本机设备信息与记录不一致，无法操作该设备。");
		}
	}

	private static uint LocateTouchpad()
	{
		Check(CM_Locate_DevNodeW(out var device, "ACPI\\BLTP7853\\4&12050D0C&0", 0u), "查找触摸板");
		return device;
	}

	private static void Check(uint result, string action)
	{
		if (result != 0)
		{
			throw new InvalidOperationException(action + "失败：" + new Win32Exception((int)CM_MapCrToWin32Err(result, 31u)).Message + "（" + result.ToString("X") + "）");
		}
	}

	private static uint Problem(uint device)
	{
		Check(CM_Get_DevNode_Status(out var status, out var problem, device, 0u), "读取触摸板状态");
		if ((status & 0x400) == 0)
		{
			return 0u;
		}
		return problem;
	}

	internal static string Status()
	{
		string text2;
		try
		{
			int num = ReadStart();
			Check(CM_Locate_DevNodeW(out var device, "ACPI\\MSFT0001\\4&2D7CCDC6&0", 0u), "查找内置键盘");
			Check(CM_Get_DevNode_Status(out var status, out var problem, device, 0u), "读取内置键盘状态");
			bool flag = (status & 8) != 0;
			bool flag2 = (status & 0x400) != 0;
			if (!flag2)
			{
				problem = 0u;
			}
			string text = ((num != 3 && num != 4) ? ("启动设置需检查（" + num + "）") : ((flag && !flag2) ? ((num == 4) ? "当前已启用，等待手动重启后关闭" : "已启用") : ((!flag && flag2 && problem == 32) ? ((num == 3) ? "当前已关闭，等待手动重启后恢复" : "已关闭") : ((flag || !flag2 || problem != 22) ? ("状态需检查（问题码 " + problem + "）") : "已关闭（设备已禁用）"))));
			text2 = "内置键盘：" + text;
		}
		catch (Exception ex)
		{
			text2 = "内置键盘：" + ex.Message;
		}
		string text3;
		try
		{
			uint device2 = LocateTouchpad();
			Check(CM_Get_DevNode_Status(out var status2, out var problem2, device2, 0u), "读取触摸板状态");
			bool flag3 = (status2 & 8) != 0;
			bool flag4 = (status2 & 0x400) != 0;
			if (!flag4)
			{
				problem2 = 0u;
			}
			text3 = ((!flag3 && flag4 && (problem2 == 22 || problem2 == 32)) ? "已关闭" : ((!flag3 || flag4) ? ("状态需检查（问题码 " + problem2 + "）") : "已启用"));
		}
		catch (Exception ex2)
		{
			text3 = ex2.Message;
		}
		return text2 + Environment.NewLine + "触摸板：" + text3;
	}

	internal static OperationResult Apply(string action)
	{
		using (WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent())
		{
			if (!new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator))
			{
				return new OperationResult(success: false, "未获得管理员权限，未修改设置。");
			}
		}
		if (action == "disable")
		{
			int start = ReadStart();
			ValidateService("ACPI\\MSFT0001\\4&2D7CCDC6&0", "i8042prt");
			ValidateService("ACPI\\BLTP7853\\4&12050D0C&0", "hidi2c");
			uint device = LocateTouchpad();
			uint num = Problem(device);
			WriteStart(4);
			try
			{
				if (num != 22)
				{
					Check(CM_Disable_DevNode(device, 8u), "关闭触摸板");
				}
			}
			catch (Exception ex)
			{
				try
				{
					WriteStart(start);
					return new OperationResult(success: false, ex.Message + Environment.NewLine + "键盘设置已退回操作前的值，请查看上方状态。");
				}
				catch (Exception ex2)
				{
					return new OperationResult(success: false, ex.Message + Environment.NewLine + "键盘设置回退失败：" + ex2.Message + "。请点击“恢复”。");
				}
			}
			uint num2;
			try
			{
				num2 = Problem(LocateTouchpad());
			}
			catch (Exception ex3)
			{
				return new OperationResult(success: false, "内置键盘已设置为重启后关闭。触摸板状态无法确认：" + ex3.Message);
			}
			if (num2 != 22)
			{
				return new OperationResult(success: false, "已设置内置键盘在重启后关闭。触摸板尚未确认关闭，请查看状态，必要时重启。");
			}
			return new OperationResult(success: true, "触摸板已关闭。内置键盘将在手动重启后关闭。" + Environment.NewLine + "请保存工作后手动重启 Windows。");
		}
		if (action == "restore")
		{
			ValidateService("ACPI\\MSFT0001\\4&2D7CCDC6&0", "i8042prt");
			WriteStart(3);
			try
			{
				ValidateService("ACPI\\BLTP7853\\4&12050D0C&0", "hidi2c");
				uint device2 = LocateTouchpad();
				if (Problem(device2) == 22)
				{
					Check(CM_Enable_DevNode(device2, 0u), "恢复触摸板");
				}
				if (Problem(LocateTouchpad()) != 0)
				{
					return new OperationResult(success: false, "键盘已设置为重启后恢复。触摸板状态尚未恢复正常，请查看状态并手动重启。");
				}
				return new OperationResult(success: true, "触摸板已恢复。内置键盘将在手动重启后恢复。" + Environment.NewLine + "请保存工作后手动重启 Windows。");
			}
			catch (Exception ex4)
			{
				return new OperationResult(success: false, "键盘已设置为重启后恢复。" + Environment.NewLine + "触摸板恢复未完成：" + ex4.Message);
			}
		}
		throw new ArgumentException("未知操作。");
	}
}
