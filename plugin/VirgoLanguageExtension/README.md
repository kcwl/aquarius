# Virgo 语言支持（Visual Studio 扩展）

让 Visual Studio 把 `.virgo` 文件当作一种语言来对待：**关键字高亮** + **输入即弹出的自动补全**。

关键字只有 5 个：`message`、`request`、`response`、`enum`、`struct`。

---

## 一、这次改了什么（补全失效的根因）

你之前反馈"高亮生效、补全不生效"。原因是补全用了 VS2019 时代的旧接口
`ICompletionSource` / `ICompletionSourceProvider`——这套接口现在是被"兼容适配"的，
很多情况下只有按 `Ctrl+J` 才出提示。

本次改成 VS2022 / VS2026 默认使用的**异步补全**接口：

| 旧（不生效） | 新（已生效） |
| --- | --- |
| `ICompletionSourceProvider` | `IAsyncCompletionSourceProvider` |
| `ICompletionSource` | `IAsyncCompletionSource` |
| `AugmentCompletionSession` | `InitializeCompletion` + `GetCompletionContextAsync` + `GetDescriptionAsync` |

对应两个文件被替换：**VirgoCompletionSource.cs**、**VirgoCompletionSourceProvider.cs**。
其余文件与上一版一致。

---

## 二、每个文件的用处

| 文件 | 用处 |
| --- | --- |
| `VirgoLanguageExtension.sln` | 解决方案，双击它打开工程（独立方案，不要并入你原来的 aquarius.sln） |
| `VirgoLanguageExtension.csproj` | 工程文件：目标框架 net48、VS SDK 引用、VSIX 打包设置都在这里 |
| `source.extension.vsixmanifest` | 扩展清单：名字、版本、支持的 VS 版本，以及告诉 VS"这个 DLL 是 MEF 组件" |
| `VirgoKeywords.cs` | **关键字总表**，高亮和补全共用这一处。以后加关键字只改这个文件 |
| `VirgoContentTypeDefinition.cs` | 把 `.virgo` 后缀注册成语言（内容类型 `virgo`）。整条链路的起点 |
| `VirgoClassificationTypeDefinition.cs` | 声明一种着色分类 `VirgoKeyword`，继承 VS 内置 keyword 配色 |
| `VirgoKeywordFormat.cs` | 给上面的分类登记配色项，让它出现在"字体和颜色"设置里可自行改色 |
| `VirgoClassifierProvider.cs` | 把着色器挂到 .virgo 内容类型上 |
| `VirgoClassifier.cs` | 高亮的核心：扫文本、命中关键字就上色 |
| `VirgoCompletionSourceProvider.cs` | 把补全源挂到 .virgo 内容类型上（异步补全） |
| `VirgoCompletionSource.cs` | 补全的核心：5 个关键字做成补全项，负责触发判断与列表生成 |
| `sample.virgo` | 测试用示例脚本，5 个关键字都出现了 |

---

## 三、编译与安装

1. 用 Visual Studio 打开 `VirgoLanguageExtension.sln`。
   - 首次需要装工作负载：Visual Studio 安装程序 → 单个组件 → 勾选
     **Visual Studio 扩展开发**（Visual Studio extension development）。
2. 生成解决方案（`Ctrl+Shift+B`）。NuGet 包会自动还原。
3. 产物位置：`bin\Debug\VirgoLanguageExtension.vsix`。
4. 安装：双击该 `.vsix` → 选择你的 VS 版本 → 安装 → 关闭 VS 后完成安装。
   调试期间也可以直接按 `F5`，它会自动把扩展装进 VS 实验实例。

## 四、验证

1. 用 VS 打开 `sample.virgo`；
2. 5 个关键字应显示为关键字颜色；
3. 在任意位置输入 `me`，应立即弹出 `message`；输入 `re` 弹出 `request`、`response`；
4. `Ctrl+J` 或 `Ctrl+空格` 也能唤出补全列表。

## 五、常见问题

- **装完没有任何反应**：确认 `source.extension.vsixmanifest` 里有
  `<Asset Type="Microsoft.VisualStudio.MefComponent" Path="VirgoLanguageExtension.dll" />`
  这一行。少了它扩展能装上但不会生效。
- **编译报 CS0234（找不到 System.ComponentModel.Composition）**：工程里必须有
  `<Reference Include="System.ComponentModel.Composition" />`，它取自 .NET Framework 自带程序集。
- **只生成 dll、不生成 vsix**：`Microsoft.VsSDK.targets` 的 `Import` 必须放在工程文件最末尾。
- **想加关键字**：在 `VirgoKeywords.cs` 的 `All` 数组里加一项即可，高亮和补全同时生效。
