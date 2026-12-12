using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace VirgoLanguageExtension
{
    /// <summary>
    /// 【文件用途】声明一种"着色分类"，名字叫 VirgoKeyword。
    ///
    /// 高亮分三步：先声明分类（本文件）→ 给分类指定颜色（VirgoKeywordFormat.cs）
    /// → 把关键字标成这个分类（VirgoClassifier.cs）。
    ///
    /// BaseDefinition("keyword") 让本分类继承 VS 内置 keyword 的配色，
    /// 因此浅色/深色主题下颜色都自动适配，不需要我们把颜色写死。
    /// </summary>
    internal static class VirgoClassificationTypeDefinition
    {
        /// <summary>放在这里，供格式定义与分类器共用，避免字符串写错。</summary>
        internal const string KeywordClassificationName = "VirgoKeyword";

        [Export(typeof(ClassificationTypeDefinition))]
        [Name(KeywordClassificationName)]
        [BaseDefinition("keyword")]
        internal static ClassificationTypeDefinition VirgoKeywordType = null;
    }
}
