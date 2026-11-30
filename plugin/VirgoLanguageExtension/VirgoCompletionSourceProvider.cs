using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.Utilities;

namespace VirgoLanguageExtension
{
    /// <summary>
    /// 【文件用途】告诉 VS：“凡是 virgo 内容的文件，都请用 VirgoCompletionSource 提供补全”。
    ///
    /// [ContentType("virgo")] 必须与内容类型名完全一致，否则补全不会出现。
    /// NavigatorService 用来计算“光标所在单词的范围”，补全时只替换这个词。
    /// </summary>
    [Export(typeof(ICompletionSourceProvider))]
    [ContentType("virgo")]
    [Name("VirgoCompletion")]
    internal sealed class VirgoCompletionSourceProvider : ICompletionSourceProvider
    {
        [Import]
        internal ITextStructureNavigatorSelectorService NavigatorService { get; set; }

        public ICompletionSource TryCreateCompletionSource(ITextBuffer textBuffer)
        {
            if (textBuffer == null) throw new ArgumentNullException(nameof(textBuffer));
            return new VirgoCompletionSource(textBuffer, NavigatorService);
        }
    }
}
