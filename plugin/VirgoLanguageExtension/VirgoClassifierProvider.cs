using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace VirgoLanguageExtension
{
    /// <summary>
    /// 【文件用途】把着色器（VirgoClassifier）挂到 "virgo" 内容类型上。
    ///
    /// 两个 Attribute 决定它生在什么文件里：
    ///   [ContentType("virgo")] —— 只对 .virgo 文件生效；
    ///   [TagType(typeof(ClassificationTag))] —— 声明产出的是"着色标签"。
    ///
    /// 注意 CreateTagger 的签名必须是 CreateTagger&lt;T&gt;(ITextBuffer) where T : ITag，
    /// 这是 ITaggerProvider 接口的定义；写成非泛型的 CreateTagger 会报 CS0535。
    /// </summary>
    [Export(typeof(ITaggerProvider))]
    [ContentType("virgo")]
    [TagType(typeof(ClassificationTag))]
    internal sealed class VirgoClassifierProvider : ITaggerProvider
    {
        /// <summary>由 MEF 注入，用来按名字取到上面声明的着色分类。</summary>
        [Import]
        internal IClassificationTypeRegistryService ClassificationRegistry = null;

        public ITagger<T> CreateTagger<T>(ITextBuffer buffer) where T : ITag
        {
            // 每个缓冲区只创建一次着色器，重复调用返回同一个实例。
            return buffer.Properties.GetOrCreateSingletonProperty(
                () => new VirgoClassifier(
                    buffer,
                    ClassificationRegistry.GetClassificationType(
                        VirgoClassificationTypeDefinition.KeywordClassificationName)))
                as ITagger<T>;
        }
    }
}
