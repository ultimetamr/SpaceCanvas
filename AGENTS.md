# 项目工作要求

- Unity 导出、Gradle 构建、APK 安装和模拟器测试都不要使用 Android Studio。请使用 Unity 命令行、Gradle 命令行、PICO CLI 或 ADB。
- PICO 模拟器启动流程以 `docs/PICO_EMULATOR_RUNBOOK.md` 为准。启动模拟器不要使用 `--wipe-data`。
- 本仓库是 Unity 源工程。PICO Vibe Lab 使用独立的 Unity Android Gradle 导出仓库 `SpaceCanvas-VibeLab-Unity`，不要把云打包 Gradle 导出覆盖到本仓库根目录。
- 保留现有 `CloudAndroid-candidate` 目录，未收到明确要求时不要移动或删除它。
- 每次报告模拟器操作时都明确说明没有使用 Android Studio，并区分“模拟器/ADB 已启动”和“应用画面已验证”。