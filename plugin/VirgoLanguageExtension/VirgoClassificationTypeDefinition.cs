using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace VirgoLanguageExtension
{
    /// <summary>
    /// 【文件用途】定义一个新的分类（分类名：VirgoKeyword）。
    ///
    /// VS 的着色模型是“两段式”：
    ///   1) 本文件负责“声明存在 VirgoKeyword 这个分类”；
    ///   2) VirgoKeywordFormat.cs 负责“这个分类显示成什么颜色”；
    ///   3) VirgoClassifier.cs 负责“哪些文字属于这个分类”。
    /// 三者缺一，关键字都不会变色。
    /// </summary>
    internal static class VirgoClassificationTypeDefinition
    {
        [Export(typeof(ClassificationTypeDefinition))]
        [Name("VirgoKeyword")]
        internal static ClassificationTypeDefinition VirgoKeyword = null;
    }
}
