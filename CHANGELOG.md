# 小米笔记本 14 Pro 2026 键盘触控板开关 · 更新日志

[English](#english) · [发布流程](RELEASING.md) · [Release process](RELEASING.md#english)

## [v1.0.4](https://github.com/somebody-01/Xiaomi-Notebook-14Pro-2026-Keyboard-Touchpad-Switch/releases/tag/v1.0.4) · 2026-12-31

- Windows 安装向导支持从 v1.0.0 至 v1.0.3 直接升级到 v1.0.4。升级前请保存工作。若已关闭内置键盘和触控板，先恢复设备，手动重启 Windows，确认两者可用后再退出程序。
- 向导显示实际安装的版本，并按该版的文件清单核对程序。确认后沿用原目录和安装范围，保留用户文件、设置及现有快捷方式。升级不会切换设备。
- 修复从旧版升级后再卸载时，部分未修改的快捷方式可能残留的问题。卸载仍会保留用户改动过的快捷方式。

## [v1.0.3](https://github.com/somebody-01/Xiaomi-Notebook-14Pro-2026-Keyboard-Touchpad-Switch/releases/tag/v1.0.3) · 2026-12-22

- 安装向导支持从 v1.0.2 原地升级。升级或卸载前请先保存工作。若已关闭内置键盘和触控板，请先恢复，手动重启 Windows，确认两者可用后再退出程序。
- 确认升级后，向导沿用原安装目录和安装范围，保留用户数据以及桌面和开始菜单中的快捷方式。升级成功后，向导只清理旧版安装时写入、新版不再需要的文件。如果升级失败，向导会尝试恢复旧版。
- 主窗口新增外接键鼠和设备恢复提醒。每次打开主窗口仍会在后台检查新版，确认后才会在浏览器中打开下载链接，不会自动安装。

## [v1.0.2](https://github.com/somebody-01/Xiaomi-Notebook-14Pro-2026-Keyboard-Touchpad-Switch/releases/tag/v1.0.2) · 2026-12-21

- 每次打开主窗口都在后台检查一次 GitHub 正式版。同一天再次打开也能收到新版提示。
- 确认后才会打开浏览器下载。设备启停、恢复及后台状态查询不触发检查。
- 修复 Windows 安装向导在目标文件夹尚未创建时可能提示“无法解析安装路径”的问题。

## [v1.0.1](https://github.com/somebody-01/Xiaomi-Notebook-14Pro-2026-Keyboard-Touchpad-Switch/releases/tag/v1.0.1) · 2026-12-20

- 程序启动时每天最多检查一次新版本。发现新版后会先询问，确认后才在浏览器中打开下载链接。
- 只有打开主窗口时才检查更新。关闭、恢复设备和后台查询状态的流程保持不变。

## [v1.0.0](https://github.com/somebody-01/Xiaomi-Notebook-14Pro-2026-Keyboard-Touchpad-Switch/releases/tag/v1.0.0) · 2026-12-20 · 首个正式版

早先我陆续写了几个小工具自用。那会儿算是我的“蛮荒时期”，哪里不顺手就改哪里，既没用 Git 管理版本，也没记更新日志。

为了把这些小工具长期保存下来，也方便以后继续维护，我把 **v1.0.0** 定为小米笔记本 14 Pro 2026 键盘触控板开关的第一个正式版。从这一版起，我用 Git 记录代码改动，并为每个版本写更新日志。

使用外接键盘和鼠标时，可以关闭笔记本的内置键盘和触控板，避免误触。需要用回内置设备时，可以在同一窗口恢复。

---

## English

**Xiaomi Notebook 14 Pro 2026 Keyboard and Touchpad Switch · Changelog**

### [v1.0.4](https://github.com/somebody-01/Xiaomi-Notebook-14Pro-2026-Keyboard-Touchpad-Switch/releases/tag/v1.0.4) · 2026-12-31

- The Windows setup wizard can upgrade v1.0.0 through v1.0.3 directly to v1.0.4. Save your work first. If you disabled the built-in keyboard and touchpad, restore them, restart Windows manually and verify that both work before closing the app.
- Setup shows the installed version and checks its files against the matching inventory. After you confirm, setup keeps the installation folder and scope, files, settings and existing shortcuts. Both devices stay in their current state.
- Fixed an issue where uninstalling after an upgrade could leave unchanged shortcuts behind. The uninstaller still keeps shortcuts you modified.

### [v1.0.3](https://github.com/somebody-01/Xiaomi-Notebook-14Pro-2026-Keyboard-Touchpad-Switch/releases/tag/v1.0.3) · 2026-12-22

- Setup now offers an in-place upgrade from v1.0.2. Save your work before upgrading or uninstalling. If you disabled the built-in keyboard and touchpad, restore them, restart Windows manually and check that both work before closing the app.
- Once you confirm, setup keeps your data, installation folder, installation scope and shortcuts on the desktop and Start menu. After a successful upgrade, setup removes only obsolete files installed by the previous version. If the upgrade fails, it tries to restore the previous version.
- The main window now reminds you to check your external keyboard and mouse and to restore the built-in devices. It still checks for updates in the background at each launch. The browser opens the download only with your confirmation. Nothing is installed automatically.

### [v1.0.2](https://github.com/somebody-01/Xiaomi-Notebook-14Pro-2026-Keyboard-Touchpad-Switch/releases/tag/v1.0.2) · 2026-12-21

- The main window checks GitHub for a stable update every time it opens, including repeat launches on the same day.
- The browser opens the download only with your confirmation. Device control, recovery and background status checks do not trigger update requests.
- Fixed a Windows installer error when the selected destination folder did not yet exist.

### [v1.0.1](https://github.com/somebody-01/Xiaomi-Notebook-14Pro-2026-Keyboard-Touchpad-Switch/releases/tag/v1.0.1) · 2026-12-20

- The app checks for updates at startup at most once a day. When a newer version is available, it asks before opening the download link in your browser.
- Only the main window checks for updates. Disabling or restoring the devices and checking their status in the background still work as before.

### [v1.0.0](https://github.com/somebody-01/Xiaomi-Notebook-14Pro-2026-Keyboard-Touchpad-Switch/releases/tag/v1.0.0) · 2026-12-20 · First official release

I think of those early days as my “Wild West” phase. I wrote a few small tools for myself and tweaked them as I went. I didn’t use Git or keep a changelog.

I wanted to keep these tools around and make them easier to maintain. I chose **v1.0.0** as the first official release of Xiaomi Notebook 14 Pro 2026 Keyboard and Touchpad Switch. From this version on, I track changes in Git and write release notes for each version.

Disable the built-in keyboard and touchpad to prevent accidental input when using an external keyboard and mouse. Restore them from the same window.
