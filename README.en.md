[简体中文](README.md) · **English**

# Keyboard and Touchpad Switch for Xiaomi Notebook 14 Pro 2026

I put my external keyboard on top of my laptop keyboard. Sometimes it presses the keys underneath, or my wrists brush the touchpad. This tool turns both built-in devices off at my desk and lets me restore them from the same window before I leave.

**[Download the Windows x64 installer · v1.0.4](https://github.com/somebody-01/Xiaomi-Notebook-14Pro-2026-Keyboard-Touchpad-Switch/releases/download/v1.0.4/Xiaomi-14Pro-2026-Keyboard-Touchpad-Switch-v1.0.4-Setup-x64.exe)** · [Changelog](CHANGELOG.md#english)

For a new installation, run the downloaded `.exe`. Choose who can use the app, which shortcuts to create and an empty folder for the app. Setup leaves both devices as they are.

## Before you switch them off

**Connect an external keyboard and mouse and make sure both work.** The app does not check for working external devices.

I wrote this for the hardware and drivers on my own laptop. Even another machine of the same model may have different device IDs. The app changes the keyboard driver's startup setting. If it cannot identify either device or shows an unexpected status, stop before disabling anything.

## Disable and restore

1. Open the app and check both device statuses. Click **关闭内置键盘和触摸板** (Disable built-in keyboard and touchpad) and approve the Windows administrator prompt.
2. The touchpad usually turns off immediately. Save your work and **restart Windows manually** for the keyboard change to take effect. The app never restarts Windows for you.
3. To turn both devices back on, click **恢复内置键盘和触摸板** (Restore built-in keyboard and touchpad) and approve the prompt. The touchpad usually returns immediately. Restart Windows manually again and confirm both built-in devices work before disconnecting the external keyboard and mouse.

## Updates and removal

Each time the main window opens, the app checks GitHub for a new stable release in the background. It asks before opening the download link in your browser. Nothing is installed automatically. You can also click **检查更新** (Check for updates) to open the [releases page](https://github.com/somebody-01/Xiaomi-Notebook-14Pro-2026-Keyboard-Touchpad-Switch/releases).

**Before upgrading or uninstalling, save your work. If you disabled the built-in devices, follow step 3 to restore them, restart Windows and verify both devices work. Then close the app. Uninstalling does not restore the devices.**

**If you installed v1.0.0 through v1.0.3 with the Windows setup wizard, you can upgrade directly to v1.0.4.** You can skip intermediate releases and keep your current installation.

Run the v1.0.4 installer. On the **确认原地升级** (Confirm in-place upgrade) page, check the installed version, folder and who the app is installed for. Click **确认升级** (Confirm upgrade). Setup keeps your files, preferences and existing desktop and Start menu shortcuts. It leaves both devices unchanged.
