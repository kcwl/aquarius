using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace VirgoLanguageExtension
{
    /// <summary>
    /// 【文件用途】告诉 VS：“凡是 virgo 内容的文件，都请用 VirgoClassifier 来做着色”。
    ///
    /// [ContentType("virgo")] 是唯一把本功能挂到 .virgo 文件上的开关，
    /// 写错内容类型名（例如写成 "Virgo" 大小写不一致）会导致静默失效、不报错。
    /// [TagType(typeof(ClassificationTag))] 表示本提供器产出的是“分类标记”。
    /// </summary>
    [Export(typeof(ITaggerProvider))]
    [ContentType("virgo")]
    [TagType(typeof(ClassificationTag))]
    internal sealed class VirgoClassifierProvider : ITaggerProvider
    {
        [Import]
        internal IClassificationTypeRegistryService ClassificationRegistry { get; set; }

        public ITagger<T> CreateTagger<T>(ITextBuffer buffer) where T : ITag
        {
            if (buffer == null) throw new ArgumentNullException(nameof(buffer));

            var keywordType = ClassificationRegistry.GetClassificationType("VirgoKeyword");
            return new VirgoClassifier(buffer, keywordType) as ITagger<T>;
        }
    }
}
