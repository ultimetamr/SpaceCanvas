# PICO 模拟器启动流程

## 工具和模拟器

- 使用 PICO CLI `pico-cli`，当前版本为 `0.4.2`。
- AVD 名称为 `Pico_Emulator_6_0`，PICO Emulator 版本为 `6.0.0`。
- 模拟器 SDK 程序为 `F:\PICO\sdk\6.0\emulator\emulator.exe`。
- AVD 数据目录通过 C 盘联接到 F 盘。`C:\Users\Administrator\.pico\avd` 是 Junction，目标为 `F:\PICO\tool-data\avd`。
- 当前环境变量 `PICO_EMULATOR_HOME` 指向 `F:\PICO\tool-data\avd`。
- CLI 日志位于 `C:\Users\Administrator\.pico\cli\logs`。

## 启动与确认

在 PowerShell 中运行

```powershell
pico-cli emulator list
pico-cli emulator start --avd Pico_Emulator_6_0 --wait-timeout 180
pico-cli emulator status
pico-cli adb devices
```

如果同一 AVD 已经运行，`start` 会报告复用已有进程。确认 `emulator status` 显示 `Process running: yes` 和 `ADB online: yes`，并且 `pico-cli adb devices` 显示 `emulator-5554 device`。

不要使用 `--wipe-data`，该选项会清除模拟器数据。

## 安装、启动和截图

```powershell
pico-cli app install <apk-path> --device emulator-5554 --replace
pico-cli app launch com.spacecanvas.prototype --device emulator-5554
pico-cli capture screenshot --device emulator-5554 --out <screenshot-path>
```

模拟器进程和 ADB 在线只表示设备已启动。需要查看截图或实际头显画面，才能判断 SpaceCanvas UI 是否正常显示。2026-12-30 使用 PICO CLI 安装并启动本次 Gradle Release APK 后，截图仍显示黑屏加载圈。应用进程处于前台，运行约 60 FPS，未发现 AndroidRuntime 致命异常。应用日志反复出现 `PassthroughFB: Passthrough effect data is NULL!`。PICO 官方资料说明模拟器支持 VST 仿真，因此这条日志尚不能区分模拟器仿真配置与应用透视初始化问题。

## 当前启动记录

2026-12-30 使用 `pico-cli emulator start --avd Pico_Emulator_6_0 --wait-timeout 180` 确认已有模拟器进程并复用。随后 `pico-cli emulator status` 显示设备在线，ADB 设备为 `emulator-5554`，ABI 为 `x86_64`。整个流程未使用 Android Studio。