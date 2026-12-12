using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace VirgoLanguageExtension
{
    /// <summary>
    /// 【文件用途】给 VirgoKeyword 分类注册一个编辑器格式，让它出现在
    /// 「工具 → 选项 → 环境 → 字体和颜色」列表中，可以被用户自行改色。
    ///
    /// 这里刻意不写死 ForegroundColor：分类定义里已经 BaseDefinition("keyword")，
    /// 会直接继承 VS 的 keyword 颜色（即 C# 关键字的蓝色）。这样主题切换、
    /// 用户改配色时都自动跟随，不会出现"看起来没高亮"的情况。
    /// </summary>
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = VirgoClassificationTypeDefinition.KeywordClassificationName)]
    [Name(VirgoClassificationTypeDefinition.KeywordClassificationName)]
    [UserVisible(true)]
    [Order(After = Priority.Default)]
    internal sealed class VirgoKeywordFormat : ClassificationFormatDefinition
    {
        public VirgoKeywordFormat()
        {
            DisplayName = "Virgo 关键字";
            IsBold = false;
        }
    }
}
