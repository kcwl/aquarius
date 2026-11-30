using System.ComponentModel.Composition;
using System.Windows.Media;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace VirgoLanguageExtension
{
    /// <summary>
    /// 【文件用途】给 VirgoKeyword 分类指定外观（前景色）。
    ///
    /// 颜色是 RGB(86,156,214)，即 VS 深色主题下 C# 关键字的经典蓝色。
    /// [UserVisible(true)] 表示它会出现在“工具 - 选项 - 字体和颜色”列表里，
    /// 名称显示为“Virgo 关键字”，用户可自行改色。
    ///
    /// 若漏掉本文件，分类器照样产出标记，但没有颜色可套 —— 现象就是“装了却不高亮”。
    /// </summary>
    [Export(typeof(EditorFormatDefinition))]
    [ClassificationType(ClassificationTypeNames = "VirgoKeyword")]
    [Name("VirgoKeyword")]
    [UserVisible(true)]
    [Order(After = Priority.High)]
    internal sealed class VirgoKeywordFormat : ClassificationFormatDefinition
    {
        public VirgoKeywordFormat()
        {
            DisplayName = "Virgo 关键字";
            ForegroundColor = Color.FromRgb(86, 156, 214);
        }
    }
}
