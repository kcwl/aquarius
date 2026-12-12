using System.ComponentModel.Composition;
using System.Collections.Generic;
using Microsoft.VisualStudio.Language.Intellisense.AsyncCompletion;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace VirgoLanguageExtension
{
    /// <summary>
    /// 【文件用途】把补全源挂到 "virgo" 内容类型上。
    ///
    /// 用的是 VS2022 / VS2026 默认的**异步补全**框架（IAsyncCompletionSourceProvider）：
    /// 输入字母就会自动弹出补全列表，Ctrl+J / Ctrl+空格 也能手动唤出。
    ///
    /// 反例：旧接口 ICompletionSourceProvider（ICompletionSource）是被兼容适配的，
    /// 在很多情况下只有 Ctrl+J 才出提示，这正是「打字没有提示」的根因，所以这里不用它。
    ///
    /// 各 Attribute 的含义：
    ///   [Export(typeof(IAsyncCompletionSourceProvider))] —— 注册为补全提供者；
    ///   [Name("...")]                                     —— 提供者名称，需唯一；
    ///   [ContentType("virgo")]                            —— 只对 .virgo 文件生效；
    ///   [TextViewRole(PredefinedTextViewRoles.Editable)]  —— 只挂到可编辑的文本视图。
    /// </summary>
    [Export(typeof(IAsyncCompletionSourceProvider))]
    [Name("Virgo 关键字补全")]
    [ContentType("virgo")]
    [TextViewRole(PredefinedTextViewRoles.Editable)]
    internal sealed class VirgoCompletionSourceProvider : IAsyncCompletionSourceProvider
    {
        /// <summary>每个视图缓存一份补全源，视图关闭时清理，避免内存泄漏。</summary>
        private readonly Dictionary<ITextView, IAsyncCompletionSource> _cache =
            new Dictionary<ITextView, IAsyncCompletionSource>();

        public IAsyncCompletionSource GetOrCreate(ITextView textView)
        {
            IAsyncCompletionSource source;
            if (_cache.TryGetValue(textView, out source))
            {
                return source;
            }

            source = new VirgoCompletionSource();
            textView.Closed += (sender, e) => _cache.Remove(textView);
            _cache[textView] = source;
            return source;
        }
    }
}
