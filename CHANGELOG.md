# 小米笔记本 14 Pro 2026 键盘触控板开关 · 更新日志

[English](#english) · [发布流程](RELEASING.md) · [Release process](RELEASING.md#english)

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
