[简体中文](README.md) · **English**

# Keyboard and Touchpad Switch for Xiaomi Notebook 14 Pro 2026

I use an external keyboard and mouse. To save desk space, I put the external keyboard directly on top of my Xiaomi laptop’s keyboard. That can press the keys underneath, and my wrists sometimes brush the touchpad. I wrote this tool to turn both built-in devices off at my desk and turn them back on before I take the laptop with me.

**[Download the installer · v1.0.1 · Windows x64](https://github.com/somebody-01/Xiaomi-Notebook-14Pro-2026-Keyboard-Touchpad-Switch/releases/download/v1.0.1/Xiaomi-14Pro-2026-Keyboard-Touchpad-Switch-v1.0.1-Setup-x64.exe)**

## Before you switch them off

**Connect an external keyboard and mouse and make sure both work.** The app switches both built-in devices together. It does not check for working external devices.

I built this for my own laptop. Even another machine of the same model may differ. If the app cannot identify either device or reports a mismatch, stop before disabling anything.

## Disable and restore

1. Open the app and check both device statuses. Click **关闭内置键盘和触摸板** (Disable built-in keyboard and touchpad) and approve the Windows administrator prompt.
2. The touchpad usually turns off immediately. Save your work and **restart Windows manually** for the keyboard change to take effect. The app never restarts Windows for you.
3. To turn both devices back on, click **恢复内置键盘和触摸板** (Restore built-in keyboard and touchpad) and approve the prompt. The touchpad usually returns immediately. Restart Windows manually again and confirm both built-in devices work before disconnecting your external keyboard and mouse.

**Uninstalling the app does not restore the devices.** Complete step 3 before uninstalling.

## Updates

Click **检查更新** (Check for updates) to open the releases page in your default browser.

Starting with v1.0.1, the app checks GitHub for stable releases in the background at startup, at most once per user per day. A prompt appears only for a newer version with a matching download. Confirming opens the download in your browser. Nothing is installed automatically. You can dismiss the prompt or work offline.

Upgrade from v1.0.0 manually. On Windows, download the new installer, close the app and uninstall the previous NSIS version before running the new installer. Restore the built-in devices first.
