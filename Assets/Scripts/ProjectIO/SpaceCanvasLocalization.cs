using System;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;

namespace SpaceCanvas.ProjectIO
{
    public enum SpaceCanvasLanguage
    {
        English = 0,
        Chinese = 1
    }

    /// <summary>
    /// Small runtime localization layer for the generated MR UI. English is the
    /// default; the source text remains Chinese so existing serialized scenes and
    /// action names stay compatible.
    /// </summary>
    public static class SpaceCanvasLocalization
    {
        public const string PreferenceKey = "SpaceCanvas.Language.v1";
        private static readonly Dictionary<string, string> English = new Dictionary<string, string>();
        private static readonly Dictionary<string, string> ChineseFormats = new Dictionary<string, string>();
        private static readonly Dictionary<string, string> EnglishFormats = new Dictionary<string, string>();
        private static bool initialized;
        private static SpaceCanvasLanguage current;
        public static event Action LanguageChanged;

        public static SpaceCanvasLanguage Current
        {
            get { EnsureInitialized(); return current; }
        }

        public static bool IsChinese { get { return Current == SpaceCanvasLanguage.Chinese; } }
        public static string LanguageToggleText { get { return IsChinese ? "English" : "中文"; } }

        public static void SetLanguage(SpaceCanvasLanguage language)
        {
            EnsureInitialized();
            if (current == language) return;
            current = language;
            PlayerPrefs.SetInt(PreferenceKey, (int)current);
            PlayerPrefs.Save();
            LanguageChanged?.Invoke();
        }

        public static void ToggleLanguage()
        {
            SetLanguage(IsChinese ? SpaceCanvasLanguage.English : SpaceCanvasLanguage.Chinese);
        }

        public static string Localize(string source)
        {
            EnsureInitialized();
            if (string.IsNullOrEmpty(source) || IsChinese) return source;
            if (English.TryGetValue(source, out var translated)) return translated;
            const string projectFormatIntro = "SpaceCanvas 开源工程格式\n\n.spacecanvas 是";
            if (source.StartsWith(projectFormatIntro, StringComparison.Ordinal))
                return "SpaceCanvas open project format\n\n.spacecanvas is editable UTF-8 JSON text.\n\nUnity integration: use Tools > SpaceCanvas > Import Project File.\nReplace assets by placing them in Resources/SpaceCanvasAssets using assetId.\nNew fields should keep defaults and remain backward compatible.\n\nLicense: MIT License. Modify and integrate freely.";
            if (source.StartsWith("工程文件不存在：", StringComparison.Ordinal)) return "Project file not found: " + AfterPrefix(source, "工程文件不存在：");
            if (source.StartsWith("导入失败：", StringComparison.Ordinal)) return "Import failed: " + AfterPrefix(source, "导入失败：");
            if (source.StartsWith("撤销失败：", StringComparison.Ordinal)) return "Undo failed: " + AfterPrefix(source, "撤销失败：");
            if (source.StartsWith("工程已保存：", StringComparison.Ordinal)) return "Project saved: " + AfterPrefix(source, "工程已保存：");
            if (source.StartsWith("保存工程失败：", StringComparison.Ordinal)) return "Save failed: " + AfterPrefix(source, "保存工程失败：");
            if (source.StartsWith("工程导入失败：", StringComparison.Ordinal)) return "Import failed: " + AfterPrefix(source, "工程导入失败：");
            if (source.StartsWith("本地工程列表读取失败：", StringComparison.Ordinal)) return "Could not read local projects: " + AfterPrefix(source, "本地工程列表读取失败：");
            if (source.StartsWith("本地工程读取失败：", StringComparison.Ordinal)) return "Could not read local project: " + AfterPrefix(source, "本地工程读取失败：");
            if (source.StartsWith("诊断已保存：", StringComparison.Ordinal)) return "Diagnostics saved: " + AfterPrefix(source, "诊断已保存：");
            if (source.StartsWith("能力检测失败：", StringComparison.Ordinal)) return "Capability check failed: " + AfterPrefix(source, "能力检测失败：");
            if (source.StartsWith("删除失败：", StringComparison.Ordinal)) return "Delete failed: " + AfterPrefix(source, "删除失败：");
            if (source.StartsWith("添加失败：", StringComparison.Ordinal)) return "Add failed: " + AfterPrefix(source, "添加失败：");
            if (source.StartsWith("复制失败：", StringComparison.Ordinal)) return "Duplicate failed: " + AfterPrefix(source, "复制失败：");
            if (source.StartsWith("配色失败：", StringComparison.Ordinal)) return "Color update failed: " + AfterPrefix(source, "配色失败：");
            if (source.StartsWith("无法预览素材：", StringComparison.Ordinal)) return "Could not preview asset: " + AfterPrefix(source, "无法预览素材：");
            if (source.StartsWith("无法开始编辑：", StringComparison.Ordinal)) return "Could not start editing: " + AfterPrefix(source, "无法开始编辑：");
            if (source.StartsWith("示例工程读取失败：", StringComparison.Ordinal)) return "Could not read template: " + AfterPrefix(source, "示例工程读取失败：");
            if (source.StartsWith("示例工程解析失败：", StringComparison.Ordinal)) return "Could not parse template: " + AfterPrefix(source, "示例工程解析失败：");
            if (source.StartsWith("计算文件校验值失败：", StringComparison.Ordinal)) return "Could not calculate file checksum: " + AfterPrefix(source, "计算文件校验值失败：");
            if (source.StartsWith("工程读取失败：", StringComparison.Ordinal)) return "Could not read project: " + AfterPrefix(source, "工程读取失败：");
            if (source.StartsWith("导出失败：", StringComparison.Ordinal)) return "Export failed: " + AfterPrefix(source, "导出失败：");
            if (source.StartsWith("读取当前场景失败：", StringComparison.Ordinal)) return "Could not read the current scene: " + AfterPrefix(source, "读取当前场景失败：");
            if (source.StartsWith("工程参数比较失败：", StringComparison.Ordinal)) return "Could not compare project data: " + AfterPrefix(source, "工程参数比较失败：");
            if (source.StartsWith("工程 JSON 格式损坏：", StringComparison.Ordinal)) return "The project JSON is malformed: " + AfterPrefix(source, "工程 JSON 格式损坏：");
            if (source.StartsWith("工程解析失败：", StringComparison.Ordinal)) return "Project parsing failed: " + AfterPrefix(source, "工程解析失败：");
            if (source.StartsWith("工程序列化失败：", StringComparison.Ordinal)) return "Project serialization failed: " + AfterPrefix(source, "工程序列化失败：");
            if (source.StartsWith("删除恢复副本失败：", StringComparison.Ordinal)) return "Could not delete the recovery copy: " + AfterPrefix(source, "删除恢复副本失败：");
            if (source.StartsWith("物体 ID 重复：", StringComparison.Ordinal)) return "Duplicate object ID: " + AfterPrefix(source, "物体 ID 重复：");
            if (source.StartsWith("物体旋转四元数不能全为零：", StringComparison.Ordinal)) return "An object's rotation quaternion cannot be all zeros: " + AfterPrefix(source, "物体旋转四元数不能全为零：");
            if (source.StartsWith("父子层级存在循环：", StringComparison.Ordinal)) return "The object hierarchy contains a cycle: " + AfterPrefix(source, "父子层级存在循环：");
            if (source.StartsWith("物体坐标、旋转或缩放含非法数值：", StringComparison.Ordinal)) return "An object has invalid position, rotation, or scale values: " + AfterPrefix(source, "物体坐标、旋转或缩放含非法数值：");
            if (source.StartsWith("SpatialCamera 状态读取失败：", StringComparison.Ordinal)) return "Could not read SpatialCamera status: " + AfterPrefix(source, "SpatialCamera 状态读取失败：");
            if (source.StartsWith("运行平台：", StringComparison.Ordinal)) return "Platform: " + Localize(AfterPrefix(source, "运行平台："));
            if (source.StartsWith("SpatialAdapter：", StringComparison.Ordinal)) return "SpatialAdapter: " + Localize(AfterPrefix(source, "SpatialAdapter："));
            if (source.StartsWith("SpatialCamera：", StringComparison.Ordinal)) return "SpatialCamera: " + Localize(AfterPrefix(source, "SpatialCamera："));
            if (source.StartsWith("空间模式：", StringComparison.Ordinal)) return "Spatial mode: " + Localize(AfterPrefix(source, "空间模式："));
            if (source.StartsWith("Shared Space 状态：", StringComparison.Ordinal)) return "Shared Space status: " + Localize(AfterPrefix(source, "Shared Space 状态："));
            if (source.StartsWith("原生 Planar 窗口 API：", StringComparison.Ordinal)) return "Native planar window API: " + Localize(AfterPrefix(source, "原生 Planar 窗口 API："));
            if (source.StartsWith("原生 Volumetric 窗口 API：", StringComparison.Ordinal)) return "Native volumetric window API: " + Localize(AfterPrefix(source, "原生 Volumetric 窗口 API："));
            if (source.StartsWith("系统键盘：", StringComparison.Ordinal)) return "System keyboard: " + Localize(AfterPrefix(source, "系统键盘："));
            if (source.StartsWith("眼动设备：", StringComparison.Ordinal)) return "Eye tracking: " + Localize(AfterPrefix(source, "眼动设备："));
            if (source.StartsWith("说明：", StringComparison.Ordinal)) return "Notes: " + Localize(AfterPrefix(source, "说明："));
            const string replaceLayoutPrefix = "将替换当前布局，导入后可撤销。\n";
            if (source.StartsWith(replaceLayoutPrefix, StringComparison.Ordinal)) return "The current layout will be replaced. You can undo after importing.\n" + Localize(source.Substring(replaceLayoutPrefix.Length));
            if (source.StartsWith("官方示例  ·  ", StringComparison.Ordinal)) return "Official template  ·  " + AfterPrefix(source, "官方示例  ·  ");
            if (source.StartsWith("版本 ", StringComparison.Ordinal)) return "Version " + AfterPrefix(source, "版本 ");
            const string missingAssetsPrefix = "导入完成，但有 ";
            const string missingAssetsSuffix = " 个素材缺失，已使用默认立方体。";
            if (source.StartsWith(missingAssetsPrefix, StringComparison.Ordinal))
            {
                var suffixIndex = source.IndexOf(missingAssetsSuffix, missingAssetsPrefix.Length, StringComparison.Ordinal);
                if (suffixIndex >= 0)
                {
                    var count = source.Substring(missingAssetsPrefix.Length, suffixIndex - missingAssetsPrefix.Length);
                    var remainder = source.Substring(suffixIndex + missingAssetsSuffix.Length);
                    return "Import completed with " + count + " missing asset(s); a default cube was used."
                        + (string.IsNullOrWhiteSpace(remainder) ? string.Empty : " " + Localize(remainder.TrimStart()));
                }
            }
            const string newerProjectVersion = "工程版本较新，已尽力读取受支持字段。";
            if (source.IndexOf(newerProjectVersion, StringComparison.Ordinal) >= 0)
                source = source.Replace(newerProjectVersion, "The project uses a newer version; supported fields were imported where possible.");
            if (source.StartsWith("动手试试  ", StringComparison.Ordinal)) return "TRY IT  " + source.Substring(6);
            if (source.StartsWith("透明度  ", StringComparison.Ordinal)) return "Opacity  " + source.Substring(5);
            if (source.StartsWith("金属度  ", StringComparison.Ordinal)) return "Metallic  " + source.Substring(5);
            if (source.StartsWith("距离  ", StringComparison.Ordinal)) return "Distance  " + source.Substring(4);
            if (source.StartsWith("高度偏移  ", StringComparison.Ordinal)) return "Height offset  " + source.Substring(6);
            if (source.StartsWith("工作台大小  ", StringComparison.Ordinal)) return "Workbench size  " + source.Substring(7);
            if (source.StartsWith("等比缩放  ×", StringComparison.Ordinal)) return "Uniform scale  ×" + AfterPrefix(source, "等比缩放  ×");
            if (source.StartsWith("放置  ", StringComparison.Ordinal))
            {
                var detail = source.Substring(4);
                var separator = detail.IndexOf("  ·  ", StringComparison.Ordinal);
                if (separator >= 0) return "Place  " + Localize(detail.Substring(0, separator)) + "  ·  Point at the surface, then trigger / pinch again";
                return "Place  " + Localize(detail);
            }
            const string fullStatusPrefix = "空间原型坊   /   ";
            const string mrStatusPrefix = "MR 空间工作台   ·   ";
            const string desktopStatusPrefix = "桌面编辑预览   ·   ";
            if (source.StartsWith(fullStatusPrefix, StringComparison.Ordinal)) return "SPACE CANVAS   /   " + source.Substring(fullStatusPrefix.Length).Replace(" 个物体   /   MR 工作台\n选择素材 · 调整布局 · 保存灵感", " objects   /   MR WORKBENCH\nChoose an asset · arrange it · save the idea");
            if (source.StartsWith(mrStatusPrefix, StringComparison.Ordinal)) return "MR workspace   ·   " + source.Substring(mrStatusPrefix.Length).Replace(" 个物体", " objects");
            if (source.StartsWith(desktopStatusPrefix, StringComparison.Ordinal)) return "Desktop preview   ·   " + source.Substring(desktopStatusPrefix.Length)
                .Replace(" 个物体", " objects").Replace("左侧添加素材，右侧选择并修改参数", "Add assets on the left; select objects and edit values on the right");
            if (source.Contains(" 个物体")) source = source.Replace(" 个物体", " objects");
            if (source.Contains("（文件时间）")) source = source.Replace("（文件时间）", "(file time)");
            if (source.IndexOf('\n') >= 0)
            {
                var lines = source.Split('\n');
                for (var i = 0; i < lines.Length; i++) lines[i] = Localize(lines[i]);
                return string.Join("\n", lines);
            }
            return source;
        }

        private static string AfterPrefix(string source, string prefix)
        {
            return source.Substring(prefix.Length);
        }

        public static string Format(string key, params object[] args)
        {
            EnsureInitialized();
            var formats = IsChinese ? ChineseFormats : EnglishFormats;
            if (!formats.TryGetValue(key, out var format)) return key;
            return string.Format(CultureInfo.InvariantCulture, format, args);
        }

        public static void Set(TMP_Text target, string source)
        {
            if (target == null) return;
            var localized = target.GetComponent<SpaceCanvasLocalizedText>();
            if (localized == null) localized = target.gameObject.AddComponent<SpaceCanvasLocalizedText>();
            localized.SetSource(source);
        }

        public static void Set(UnityEngine.UI.Text target, string source)
        {
            if (target == null) return;
            var localized = target.GetComponent<SpaceCanvasLegacyLocalizedText>();
            if (localized == null) localized = target.gameObject.AddComponent<SpaceCanvasLegacyLocalizedText>();
            localized.SetSource(source);
        }

        public static void SetLiteral(TMP_Text target, string value)
        {
            if (target == null) return;
            var localized = target.GetComponent<SpaceCanvasLocalizedText>();
            if (localized == null) localized = target.gameObject.AddComponent<SpaceCanvasLocalizedText>();
            localized.SetLiteral(value);
        }

        public static void SetLiteral(UnityEngine.UI.Text target, string value)
        {
            if (target == null) return;
            var localized = target.GetComponent<SpaceCanvasLegacyLocalizedText>();
            if (localized == null) localized = target.gameObject.AddComponent<SpaceCanvasLegacyLocalizedText>();
            localized.SetLiteral(value);
        }

        public static void ExcludeFromLocalization(TMP_Text target)
        {
            if (target == null) return;
            var localized = target.GetComponent<SpaceCanvasLocalizedText>();
            if (localized != null) localized.enabled = false;
        }

        public static void ExcludeFromLocalization(UnityEngine.UI.Text target)
        {
            if (target == null) return;
            var localized = target.GetComponent<SpaceCanvasLegacyLocalizedText>();
            if (localized != null) localized.enabled = false;
        }

        public static void SetFormat(TMP_Text target, string key, params object[] args)
        {
            EnsureInitialized();
            if (ChineseFormats.TryGetValue(key, out var source))
                Set(target, string.Format(CultureInfo.InvariantCulture, source, args));
            else Set(target, Format(key, args));
        }

        public static void BindHierarchy(Transform root)
        {
            if (root == null) return;
            foreach (var text in root.GetComponentsInChildren<TMP_Text>(true))
            {
                var input = text.GetComponentInParent<TMP_InputField>(true);
                if (input != null && input.textComponent == text)
                {
                    var inputTextLocalization = text.GetComponent<SpaceCanvasLocalizedText>();
                    if (inputTextLocalization != null) inputTextLocalization.enabled = false;
                    continue;
                }
                var localized = text.GetComponent<SpaceCanvasLocalizedText>();
                if (localized == null)
                {
                    var source = text.text;
                    localized = text.gameObject.AddComponent<SpaceCanvasLocalizedText>();
                    localized.SetSource(source);
                }
                else localized.Refresh();
            }
            foreach (var text in root.GetComponentsInChildren<UnityEngine.UI.Text>(true))
            {
                var input = text.GetComponentInParent<UnityEngine.UI.InputField>(true);
                if (input != null && input.textComponent == text)
                {
                    var inputTextLocalization = text.GetComponent<SpaceCanvasLegacyLocalizedText>();
                    if (inputTextLocalization != null) inputTextLocalization.enabled = false;
                    continue;
                }
                var localized = text.GetComponent<SpaceCanvasLegacyLocalizedText>();
                if (localized == null)
                {
                    var source = text.text;
                    localized = text.gameObject.AddComponent<SpaceCanvasLegacyLocalizedText>();
                    localized.SetSource(source);
                }
                else localized.Refresh();
            }
        }

        private static void EnsureInitialized()
        {
            if (initialized) return;
            initialized = true;
            current = PlayerPrefs.HasKey(PreferenceKey)
                ? (SpaceCanvasLanguage)Mathf.Clamp(PlayerPrefs.GetInt(PreferenceKey), 0, 1)
                : SpaceCanvasLanguage.English;
            AddTranslations();
        }

        private static void Add(string chinese, string english)
        {
            English[chinese] = english;
        }

        private static void AddFormat(string key, string chinese, string english)
        {
            ChineseFormats[key] = chinese;
            EnglishFormats[key] = english;
        }

        private static void AddTranslations()
        {
            Add("工程名称", "Project name");
            Add("工程名", "Project name");
            Add("我的空间", "My space");
            Add("时间未知", "Unknown time");
            Add("倍", "×");
            Add("选择一个场景物体", "Select a scene object");
            Add("Full Space MR · 工程可导出", "Full Space MR · Exportable project");
            Add("同名工程过多，请换一个工程名。", "Too many projects share this name. Choose a different name.");
            Add("PICO 空间能力矩阵", "PICO Spatial Capability Report");
            Add("Android 真机/模拟器", "Android device/emulator");
            Add("Unity Editor", "Unity Editor");
            Add("已安装", "Installed");
            Add("未安装", "Not installed");
            Add("已实例化", "Instantiated");
            Add("类型存在，场景未实例化", "Type found; not instantiated in scene");
            Add("未检测到", "Not detected");
            Add("未报告", "Not reported");
            Add("由 SDK 报告为窗口容器模式", "Reported by the SDK as a window container mode");
            Add("未确认", "Not confirmed");
            Add("已发现", "Found");
            Add("未发现，使用 Unity Canvas fallback", "Not found; using the Unity Canvas fallback");
            Add("未发现，使用 Unity 场景 fallback", "Not found; using the Unity scene fallback");
            Add("可用", "Available");
            Add("不可用/由系统策略决定", "Unavailable or controlled by system policy");
            Add("未检测到，使用手柄/手势射线", "Not detected; using controller/gesture ray");
            Add("当前交付模式：Full Space MR + PICO Passthrough + Unity 世界空间 UI。", "Current delivery mode: Full Space MR + PICO Passthrough + Unity world-space UI.");
            Add("未检测到 SpatialAdapter，运行时使用 OpenXR Full Space MR fallback。", "SpatialAdapter not detected; using the OpenXR Full Space MR fallback.");
            Add("检测到 SpatialCamera，但当前 Unity 包未暴露可调用的多原生窗口创建 API。", "SpatialCamera was detected, but the current Unity package does not expose a callable native multi-window API.");
            Add("SpaceCanvas 工程工具栏", "SpaceCanvas project toolbar");
            Add("保存工程", "Save");
            Add("导入工程", "Open");
            Add("打开新的空间", "Open a new space");
            Add("已保存", "Saved");
            Add("● 未保存", "● Unsaved");
            Add("  ·  有待恢复的副本", "  ·  Recovery copy available");
            Add("  ·  自动备份失败，请手动保存", "  ·  Auto backup failed; save manually");
            Add("碰撞体：开", "Collider: On");
            Add("碰撞体：关", "Collider: Off");
            Add("参数必须是有效数字。", "Enter valid numbers for all parameters.");
            Add("文件不存在。", "File does not exist.");
            Add("文件损坏  ·  点击查看原因", "File is damaged  ·  click to see why");
            Add("工程为空。", "The project is empty.");
            Add("工程数据为空。", "The project data is empty.");
            Add("未指定工程文件路径。", "No project file path was provided.");
            Add("工程字段不一致（可使用导出 JSON 对比工具查看具体差异）。", "Project fields differ. Use the exported JSON comparison tool to inspect the differences.");
            Add("无法读取此版本，请检查文件", "This version cannot be read. Check the file.");
            Add("工程文件超过 16 MB，请检查文件大小。", "The project file exceeds 16 MB.");
            Add("工程文件超过大小限制。", "The project file exceeds the size limit.");
            Add("工程文件必须位于应用的 Projects 沙盒目录中。", "The project file must be in the app's Projects folder.");
            Add("工程物体超过 10000 个，无法安全载入。", "The project contains more than 10,000 objects and cannot be loaded safely.");
            Add("工程序列化失败：", "Project serialization failed: ");
            Add("工程文件为空，无法解析。", "The project file is empty and cannot be parsed.");
            Add("工程 JSON 根节点为空。", "The project JSON root is empty.");
            Add("工程 JSON 格式损坏：", "The project JSON is malformed: ");
            Add("工程解析失败：", "Project parsing failed: ");
            Add("物体 ID 重复：", "Duplicate object ID: ");
            Add("物体旋转四元数不能全为零：", "An object's rotation quaternion cannot be all zeros: ");
            Add("父子层级存在循环：", "The object hierarchy contains a cycle: ");
            Add("物体坐标、旋转或缩放含非法数值：", "An object has invalid position, rotation, or scale values: ");
            Add("导入已暂停：无法备份当前未保存的作品。请先保存或腾出存储空间。", "Import paused because the unsaved work could not be backed up. Save first or free up storage.");
            Add("没有可恢复的副本。", "There is no recovery copy.");
            Add("无法序列化空工程。", "Cannot serialize an empty project.");
            Add("关于开源", "About");
            Add("撤销", "Undo");
            Add("新手教学", "Tutorial");
            Add("重看新手教学", "Replay tutorial");
            Add("本地工程", "Local projects");
            Add("官方示例", "Official templates");
            Add("关闭", "Close");
            Add("返回工作台", "Back to workspace");
            Add("确认导入", "Import");
            Add("取消", "Cancel");
            Add("保存并导入", "Save & import");
            Add("备份并导入", "Back up & import");
            Add("导入工程将清空当前可编辑物体，是否继续？", "Importing will replace the current layout. Continue?");
            Add("当前布局将被替换，导入后可通过撤销恢复。", "The current layout will be replaced. You can undo after importing.");
            Add("未保存的作品会先生成本地恢复备份。", "Unsaved work will be backed up locally first.");
            Add("请先选择并确认一个有效的工程版本。", "Select and confirm a valid project version first.");
            Add("工程导入完成。", "Project imported.");
            Add("工程导入失败。", "Project import failed.");
            Add("保存工程失败。", "Project save failed.");
            Add("官方示例导入完成。", "Official template imported.");
            Add("示例工程导入失败。", "Template import failed.");
            Add("未选择工程文件。", "No project file selected.");
            Add("请选择应用 Projects 目录中的工程。", "Choose a project from the app's Projects folder.");
            Add("没有可撤销的工程操作。", "There is no project operation to undo.");
            Add("已撤销最近一次操作。", "The last operation was undone.");
            Add("操作完成。", "Done.");
            Add("操作失败。", "Operation failed.");
            Add("诊断导出失败，请检查存储空间。", "Diagnostics export failed. Check available storage.");
            Add("视角正在切换，请稍后选择素材。", "The view is changing. Choose an asset in a moment.");
            Add("移动：拖动彩色箭头，或直接拖动物体", "Move: drag the colored arrows or drag the object directly");
            Add("旋转：拖动彩色圆环，或捏住物体转动手腕", "Rotate: drag the colored rings or pinch and turn your wrist");
            Add("缩放：拖动方形手柄，保持模型比例", "Scale: drag the square handle to keep the model proportional");
            Add("已复制物体 · 可拖动手柄继续调整", "Object duplicated · drag the handles to continue adjusting");
            Add("文件损坏  ·  点击查看原因", "File is damaged  ·  click to see why");
            Add("未知的官方示例工程。请从内置示例列表选择。", "Unknown official template. Choose one from the built-in list.");
            Add("还没有保存的空间", "No saved spaces yet");
            Add("在工具栏为工程命名，然后点击保存工程", "Name the project in the toolbar, then click Save");
            Add("暂无预览", "No preview");
            Add("最新", "Latest");
            Add("选择工程版本", "Select project version");
            Add("此版本暂无预览", "No preview available");
            Add("丢弃副本", "Discard copy");
            Add("稍后恢复", "Later");
            Add("恢复作品", "Restore work");
            Add("找到上次未保存的作品", "Found unsaved work");
            Add("可以恢复自动保存的布局。\n恢复前也会保护当前作品；稍后可从“布局”中重新打开。", "Restore the automatically saved layout.\nYour current work is protected first; you can reopen this later from Layout.");
            Add("作品已恢复，仍可撤销。请为恢复的作品保存工程。", "Work restored. You can still undo; save the restored project.");
            Add("没有待恢复的作品。", "There is no work to restore.");
            Add("恢复上次作品", "Restore previous work");
            Add("导出运行诊断", "Export diagnostics");
            Add("舒适的创作位置", "Comfortable workspace position");
            Add("恢复默认", "Reset defaults");
            Add("应用并回正", "Apply & recenter");

            Add("移动", "Move");
            Add("旋转", "Rotate");
            Add("缩放", "Scale");
            Add("删除", "Delete");
            Add("专注编辑", "Focus");
            Add("展开面板", "Show panels");
            Add("布局", "Layout");
            Add("回正", "Recenter");
            Add("选择物体，开始编辑", "Select an object to edit");
            Add("用射线选择工作台上的物体\n或从左侧素材库添加一个模型。\n\n拖动彩色手柄调整布局，\n也可在这里精确输入参数。", "Point at an object to select it,\nor add a model from the collection.\n\nDrag the colored handles to arrange it,\nor enter precise values here.");
            Add("拖动手柄调整 · 每次操作均可撤销", "Drag handles to adjust · every action can be undone");
            Add("箭头移动 · 圆环旋转 · 方柄等比缩放\n一段拖动只记录一次撤销", "Arrow: move · ring: rotate · square handle: scale\nEach drag creates one undo step");
            Add("颜色 #RRGGBB", "Color #RRGGBB");
            Add("透明度 / 金属度 (0–1)", "Opacity / metallic (0–1)");
            Add("位置 (m)", "Position (m)");
            Add("旋转 (°)", "Rotation (°)");
            Add("尺寸", "Size");
            Add("位置", "Position");
            Add("外观与配色", "Appearance & color");
            Add("位置与尺寸", "Position & size");
            Add("原始配色", "Original");
            Add("暖沙", "Warm sand");
            Add("鼠尾草", "Sage");
            Add("深海", "Deep sea");
            Add("复制物体", "Duplicate object");
            Add("删除物体", "Delete object");
            Add("自由轴向", "Free axes");
            Add("吸附 · 开", "Snap · On");
            Add("吸附 · 关", "Snap · Off");
            Add("物理碰撞     已开启", "Physics collision     On");
            Add("物理碰撞     已关闭", "Physics collision     Off");
            Add("输入合法颜色，例如 #38B8CC", "Enter a valid color, for example #38B8CC");
            Add("请输入合法颜色，例如 #38B8CC", "Enter a valid color, for example #38B8CC");
            Add("请输入合法颜色，例如 #D6C4A8", "Enter a valid color, for example #D6C4A8");
            Add("请输入有效数字。", "Enter a valid number.");
            Add("透明度和金属度需在 0–1 之间。", "Opacity and metallic must be between 0 and 1.");
            Add("FULL SPACE MR · 工程可导出", "FULL SPACE MR · Exportable project format");
            Add("FULL SPACE MR   /   格式说明与素材来源见随附文档", "FULL SPACE MR   /   See the bundled docs for format and asset sources");
            Add("MR 空间工作台", "MR workspace");
            Add("桌面编辑预览", "Desktop preview");

            Add("素材库", "Collection");
            Add("素材库 · 36 个可替换模型", "Collection · 36 replaceable models");
            Add("场景与属性", "Scene & properties");
            Add("场景物体 / 属性", "Scene objects / properties");
            Add("SPACE CANVAS   空间原型坊", "SPACE CANVAS");
            Add("空间原型坊", "Space Canvas");
            Add("距离", "Distance");
            Add("高度", "Height");
            Add("大小", "Size");
            Add("全部", "All");
            Add("基础", "Basics");
            Add("家居", "Furniture");
            Add("厨房", "Kitchen");
            Add("办公", "Office");
            Add("展会", "Exhibition");
            Add("装饰", "Decor");
            Add("上一页", "Previous");
            Add("下一页", "Next");
            Add("轻点素材，开始构建你的空间", "Tap an asset to build your space");
            Add("立方体", "Cube");
            Add("球体", "Sphere");
            Add("圆柱体", "Cylinder");
            Add("胶囊体", "Capsule");
            Add("地板", "Floor");
            Add("沙发", "Sofa");
            Add("单人沙发", "Armchair");
            Add("茶几", "Coffee table");
            Add("书桌", "Desk");
            Add("餐椅", "Dining chair");
            Add("置物架", "Shelf");
            Add("电视", "TV");
            Add("落地灯", "Floor lamp");
            Add("床", "Bed");
            Add("操作台", "Counter");
            Add("冰箱", "Fridge");
            Add("微波炉", "Microwave");
            Add("水槽", "Sink");
            Add("显示器", "Monitor");
            Add("键盘", "Keyboard");
            Add("鼠标", "Mouse");
            Add("办公椅", "Office chair");
            Add("隔断", "Partition");
            Add("办公绿植", "Office plant");
            Add("展台", "Display counter");
            Add("背墙", "Back wall");
            Add("易拉宝", "Banner");
            Add("射灯", "Spotlight");
            Add("展凳", "Exhibition stool");
            Add("盆栽", "Plant");
            Add("装饰画", "Wall art");
            Add("地毯", "Rug");
            Add("时钟", "Clock");
            Add("书本", "Book");
            Add("花瓶", "Vase");
            Add("收纳柜", "Cabinet");

            Add("打开你的下一个灵感", "Open your next idea");
            Add("继续本地工程，或从官方空间模板开始。", "Continue a local project, or start from an official space template.");
            Add("导入后可撤销，找回刚才的布局。", "Undo after importing to restore the previous layout.");
            Add("灵感，自由流动。", "Let ideas flow freely.");
            Add("你的空间可以分享，也可以被继续创造。", "Your space can be shared and remixed.");
            Add("开放格式", "Open format");
            Add("开发者接入", "Developer access");
            Add("自由二次创作", "Remix freely");
            Add(".spacecanvas 是可编辑的 UTF-8 JSON 纯文本。", ".spacecanvas is editable UTF-8 JSON text.");
            Add("Unity 菜单：导入PICO工程 > 导入工程文件。", "Unity menu: Import PICO project > Import project file.");
            Add("代码按 MIT 开源，已接入模型按 CC0 授权；可修改与分发。", "Code is MIT-licensed and included models are CC0; modify and redistribute freely.");
            Add("SpaceCanvas 开源工程格式\n\n.spacecanvas 是 UTF-8 JSON 纯文本，可直接编辑。\n\nUnity 接入：使用 导入PICO工程 > 导入工程文件。\n替换素材：按 assetId 放入 Resources/SpaceCanvasAssets。\n扩展字段：新增字段保持默认值和向后兼容。\n\n开源协议：MIT License，允许自由二次开发、修改和集成。", "SpaceCanvas open project format\n\n.spacecanvas is editable UTF-8 JSON text.\n\nUnity integration: use Import PICO project > Import project file.\nReplace assets by placing them in Resources/SpaceCanvasAssets using assetId.\nNew fields should keep defaults and remain backward compatible.\n\nLicense: MIT License. Modify and integrate freely.");

            Add("用一个小作品，认识空间编辑", "Learn spatial editing with a small project");
            Add("01  添加一件喜欢的素材", "01  Add an asset you like");
            Add("02  调整物体的位置", "02  Adjust the object's position");
            Add("03  保存你的第一个工程", "03  Save your first project");
            Add("04  认识工程与官方模板", "04  Explore projects and templates");
            Add("准备好了，开始自由创作", "Ready. Start creating");
            Add("将射线对准“开始体验”。手柄按扳机并松开；手势对准后捏合。\n约 2 分钟，随时可以跳过，不会替换你的作品。", "Point the ray at “Start”. Press and release the trigger; pinch when using hand tracking.\nAbout 2 minutes. You can skip at any time; your work will not be replaced.");
            Add("选择左侧素材缩略图，再把射线对准工作台或桌面。\n看到半透明预览后，再按一次扳机或捏合，确认放置。", "Select an asset thumbnail on the left, then point at the workbench or table.\nWhen the translucent preview appears, press the trigger or pinch again to place it.");
            Add("对准工作台上的物体，按住扳机或捏合，轻轻拖动后松开。\n也可以在右侧属性面板修改位置；下方可切换旋转与缩放。", "Point at an object, hold the trigger or pinch, drag gently, then release.\nYou can also edit its position in the inspector; use the controls below for rotation and scale.");
            Add("在底部输入工程名称，再点击“保存工程”。\n保存成功后会自动进入下一步，作品以开放 JSON 格式保存在本机。", "Enter a project name at the bottom, then click “Save”.\nAfter saving, the tutorial advances and the work is stored locally as open JSON.");
            Add("点击底部“导入工程”，再切换到“官方示例”查看模板。\n这里只需查看；替换场景前仍会询问确认，查看后关闭面板即可。", "Click “Open” at the bottom, then switch to “Official templates”.\nThis step only previews templates; importing always asks for confirmation.");
            Add("下方“撤销”可退回最近一次编辑，最多保留 20 步。\n通过“关于开源”了解工程格式；点击工具栏“?”可随时重看教学。", "Use “Undo” below to step back through recent edits, up to 20 steps.\nUse “About” to learn the project format; click “?” to replay this tutorial.");
            Add("开始体验", "Start");
            Add("开始创作", "Start creating");
            Add("跳过此步", "Skip");
            Add("暂时跳过", "Skip for now");
            Add("SPACE CANVAS  /  新手体验", "SPACE CANVAS  /  TUTORIAL");
            Add("教学完成", "TUTORIAL COMPLETE");
            Add("动手试试", "TRY IT");

            Add("静谧客厅", "Quiet living room");
            Add("品牌展位", "Brand booth");
            Add("灵感工位", "Inspiration workspace");
            Add("LIVING ROOM  /  9 个物体", "LIVING ROOM  /  9 objects");
            Add("EXHIBITION  /  9 个物体", "EXHIBITION  /  9 objects");
            Add("WORKSPACE  /  9 个物体", "WORKSPACE  /  9 objects");
            Add("EXHIBITION  /  8 个物体", "EXHIBITION  /  8 objects");
            Add("桌面编辑预览   ·   9 个物体\n左侧添加素材，右侧选择并修改参数", "Desktop preview   ·   9 objects\nAdd assets on the left; select objects and edit values on the right");
            Add("本地工程  /  .spacecanvas", "LOCAL PROJECTS  /  .spacecanvas");
            Add("01   开放格式", "01   OPEN FORMAT");
            Add("02   开发者接入", "02   DEVELOPER ACCESS");
            Add("03   自由二次创作", "03   REMIX FREELY");
            Add("Unity 菜单：Tools > SpaceCanvas > 导入工程文件。", "Unity menu: Tools > SpaceCanvas > Import Project File.");
            Add("SpaceCanvas 开源工程格式\n\n.spacecanvas 是 UTF-8 JSON 纯文本，可直接编辑。\n\nUnity 接入：使用 Tools > SpaceCanvas > 导入工程文件。\n替换素材：按 assetId 放入 Resources/SpaceCanvasAssets。\n扩展字段：新增字段保持默认值和向后兼容。\n\n开源协议：MIT License，允许自由二次开发、修改和集成。", "SpaceCanvas open project format\n\n.spacecanvas is editable UTF-8 JSON text.\n\nUnity integration: use Tools > SpaceCanvas > Import Project File.\nReplace assets by placing them in Resources/SpaceCanvasAssets using assetId.\nNew fields should keep defaults and remain backward compatible.\n\nLicense: MIT License. Modify and integrate freely.");
            Add("正面", "Front");
            Add("背面", "Back");
            Add("侧面", "Side");
            Add("俯视", "Top");
            Add("视角", "View");
            Add("左转", "Turn left");
            Add("右转", "Turn right");
            Add("复位", "Reset");
            Add("MR 空间工作台   ·   9 个物体\n选择工具后捏住物体操作；下方保存、导入或撤销", "MR WORKSPACE   ·   9 objects\nSelect a tool, then pinch an object; save, open, or undo below");
            Add("SPACE CANVAS   空间原型坊", "SPACE CANVAS");
            Add("碰撞体：开", "Collider: On");
            Add("碰撞体：关", "Collider: Off");
            Add("空间原型坊   /   9 个物体   /   MR 工作台\n选择素材 · 调整布局 · 保存灵感", "SPACE CANVAS   /   9 objects   /   MR WORKBENCH\nChoose an asset · arrange it · save the idea");
            Add("导入官方示例将清空当前可编辑物体，是否继续？", "Importing this official template will replace the current layout. Continue?");
            Add("导入官方示例将清空当前可编辑物体，是否继续？\n未保存的作品会先生成本地恢复备份。", "Importing this official template will replace the current layout. Continue?\nUnsaved work will be backed up locally first.");
            Add("工程读取失败：", "Could not read project: ");
            Add("删除恢复副本失败：", "Could not delete the recovery copy: ");
            Add("恢复副本超过 32 MB 限制，请手动保存工程。", "The recovery copy exceeds the 32 MB limit. Save the project manually.");
            Add("恢复副本校验失败。", "Recovery copy validation failed.");
            Add("未找到可用的 URP PBR 材质：请检查 SpaceCanvasMaterials/DefaultPBR 和 SpaceCanvasAssets/primitive.cube 资源。", "No usable URP PBR material was found. Check SpaceCanvasMaterials/DefaultPBR and SpaceCanvasAssets/primitive.cube.");
            Add("  ·  已自动备份", "  ·  Auto-saved");

            AddFormat("workspace.full.status", "空间原型坊   /   {0} 个物体   /   MR 工作台\n选择素材 · 调整布局 · 保存灵感", "SPACE CANVAS   /   {0} objects   /   MR WORKBENCH\nChoose an asset · arrange it · save the idea");
            AddFormat("workspace.compact.status", "{0}   ·   {1} 个物体", "{0}   ·   {1} objects");
            AddFormat("layout.distance", "距离  {0:0.00} m", "Distance  {0:0.00} m");
            AddFormat("layout.height", "高度偏移  {0:+0.00;-0.00;0.00} m", "Height offset  {0:+0.00;-0.00;0.00} m");
            AddFormat("layout.scale", "工作台大小  {0:0}%", "Workbench size  {0:0}%");
            AddFormat("placement.status", "放置  {0}  ·  对准落点，再按一次扳机 / 捏合", "Place  {0}  ·  Point at the surface, then trigger / pinch again");
            AddFormat("scalar.opacity", "透明度  {0:0.00}", "Opacity  {0:0.00}");
            AddFormat("scalar.metallic", "金属度  {0:0.00}", "Metallic  {0:0.00}");
        }
    }

}
