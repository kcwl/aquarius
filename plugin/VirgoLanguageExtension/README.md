# Virgo 语言支持（Visual Studio 扩展）

为 `.virgo` 脚本文件提供**关键字语法高亮**与**自动补全**。

关键字：`message`、`request`、`response`、`enum`、`struct`

---

## 一、每个文件是干什么的

| 文件 | 作用 | 属于哪条链路 |
|---|---|---|
| `VirgoLanguageExtension.sln` | 解决方案文件，双击它打开工程 | 工程骨架 |
| `VirgoLanguageExtension.csproj` | 工程配置：目标框架、引用、VSIX 打包 | 工程骨架 |
| `source.extension.vsixmanifest` | 扩展清单：扩展名、显示名、安装目标、MEF 资产 | 工程骨架 |
| `VirgoContentTypeDefinition.cs` | 注册 `virgo` 内容类型，并把 `.virgo` 后缀映射过来 | 识别链路 |
| `VirgoClassificationTypeDefinition.cs` | 声明 `VirgoKeyword` 这个分类 | 高亮链路 |
| `VirgoKeywordFormat.cs` | 定义 `VirgoKeyword` 的颜色（蓝） | 高亮链路 |
| `VirgoClassifierProvider.cs` | 把着色器挂到 `virgo` 内容类型 | 高亮链路 |
| `VirgoClassifier.cs` | 逐词判断哪些是关键字（高亮核心） | 高亮链路 |
| `VirgoCompletionSourceProvider.cs` | 把补全源挂到 `virgo` 内容类型 | 补全链路 |
| `VirgoCompletionSource.cs` | 生成 5 个关键字的补全项（补全核心） | 补全链路 |
| `sample.virgo` | 示例脚本，用来验证效果 | 验证 |
| `VirgoLanguageExtension.vsix` | 已打好的安装包，可直接双击安装 | 产物 |

四条链路的依赖关系：

```
.virgo 后缀
   └─> virgo 内容类型            (VirgoContentTypeDefinition.cs)
          ├─> 高亮：ClassifierProvider -> Classifier -> KeywordFormat
          └─> 补全：CompletionSourceProvider -> CompletionSource
```

> 关键点：高亮链路与补全链路互不依赖，但**都依赖第一条“内容类型”链路**。
> 只要 `.virgo` 没被识别成 `virgo` 内容类型，高亮和补全就都会失效。

---

## 二、怎么打开和编译

1. 安装 **Visual Studio 2026**，并在 VS 安装程序里勾选 **“Visual Studio 扩展开发”** 工作负载
   （它提供 VSIX 打包所需的构建目标，缺了它一定会出现“只出 dll 不出 vsix”）。
2. 双击 `VirgoLanguageExtension.sln` 打开，等 NuGet 自动还原完成。
3. 右键项目 → **生成**，在 `bin\Debug\net48\` 下得到 `VirgoLanguageExtension.vsix`。
4. 或者按 **F5**，会自动打开 VS 实验实例，在实例里打开 `sample.virgo` 验证。

> 不要把本工程“添加现有项目”挂进别的旧解决方案（例如 `aquarius.sln`），
> 那类由低版本 VS 创建的解决方案才会触发“需要非功能性更改”的兼容提示。

---

## 三、怎么用

1. 双击 `VirgoLanguageExtension.vsix` 安装，按提示重启 VS。
2. 打开任意 `.virgo` 文件：
   - `message` / `request` / `response` / `enum` / `struct` 显示为蓝色关键字；
   - 输入关键字前几个字母会自动弹出补全，Tab / Enter 确认；
   - 按 `Ctrl+J` 或 `Ctrl+空格` 可手动唤出补全列表。
3. `sample.virgo` 里还放了几组“反例”（`messageId`、`MyMessage`），
   它们不应该变色，用来确认不会误染色。

---

## 四、想改关键字，只改一处

打开 `VirgoClassifier.cs`，改这个集合即可：

```csharp
internal static readonly HashSet<string> Keywords =
    new HashSet<string>(StringComparer.Ordinal)
    {
        "message", "request", "response", "enum", "struct"
    };
```

补全列表直接读同一个集合（见 `VirgoCompletionSource.cs` 里的 `VirgoClassifier.Keywords`），
所以**高亮和补全会自动保持一致**，不需要改第二个地方。

---

## 五、工程里几处容易踩坑的地方（都已在注释中标明）

- **`<Reference Include="System.ComponentModel.Composition" />` 不能删。**
  MEF1 是 .NET Framework 4.8 自带的。如果只依赖 NuGet 传递，该包对 net48 只提供空占位
  （`lib/net462/_._`），编译器就会报 `CS0234` / `CS0246`。
- **工程里没有 `Properties/AssemblyInfo.cs`。**
  程序集信息交给 SDK 自动生成，避免与手写文件冲突导致 `CS0579`（特性重复）。
- **`Microsoft.VsSDK.targets` 必须导入在文件最末尾。**
  它把打包目标追加进 `PrepareForRunDependsOn`；若导入位置靠前，会被
  `Microsoft.Common.CurrentVersion.targets` 覆盖，结果就是“只生成 dll、不生成 vsix”。
- **`<GeneratePkgDefFile>false</GeneratePkgDefFile>`。**
  本扩展是纯 MEF 编辑器扩展、不含 VSPackage，生成 pkgdef 会报
  `No Visual Studio registration attribute found in this assembly`。
- **目标框架用 `net48`，不要写 `vs17_14` / `vs18_11`。**
  后者需要额外的项目 SDK 与 `global.json` 才能解析，写错就直接 `NETSDK1013`。

---

## 六、排查

| 现象 | 原因 | 处理 |
|---|---|---|
| 编译通过但没生成 vsix | 没装“Visual Studio 扩展开发”工作负载 | 装上该工作负载后重新生成 |
| 装了扩展但不高亮、不补全 | 扩展没被加载，或不是 `virgo` 内容类型 | 卸载旧版后重装并重启；必要时清 `ComponentModelCache` |
| 关键字变色但补全不弹 | 触发问题 | 用 `Ctrl+J` 手动触发确认补全源是否已加载 |
| 还原提示找不到 17.14 包 | 本地包源缺该版本 | 把 `csproj` 里两个版本号换成你包源中实际存在的 |
