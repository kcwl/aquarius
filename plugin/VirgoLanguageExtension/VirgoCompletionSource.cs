using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Operations;

namespace VirgoLanguageExtension
{
    /// <summary>
    /// 【文件用途】补全的核心：往补全列表里塞入 5 个关键字。
    ///
    /// 几个关键点：
    /// - 接口签名必须是 AugmentCompletionSession(ICompletionSession, IList&lt;CompletionSet&gt;)
    ///   参数类型写错（例如写成非泛型 IList）会报 CS0535“未实现接口成员”。
    /// - applicableTo 表示“插入后要替换的文本范围”，这里取光标所在单词的范围。
    ///   注意 CreateTrackingSpan 是 ITextSnapshot 的方法，
    ///   写成 extent.Span.CreateTrackingSpan(...) 会报 CS1061。正确写法见下方。
    /// - 关键字直接复用 VirgoClassifier.Keywords，保证高亮与补全永远一致。
    ///
    /// 触发方式：在 .virgo 文件里输入字母即会自动弹出；也可按 Ctrl+J / Ctrl+空格 手动触发。
    /// </summary>
    internal sealed class VirgoCompletionSource : ICompletionSource
    {
        private readonly ITextBuffer _buffer;
        private readonly ITextStructureNavigatorSelectorService _navigatorService;
        private bool _disposed;

        public VirgoCompletionSource(ITextBuffer buffer, ITextStructureNavigatorSelectorService navigatorService)
        {
            _buffer = buffer;
            _navigatorService = navigatorService;
        }

        public void AugmentCompletionSession(ICompletionSession session, IList<CompletionSet> completionSets)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(VirgoCompletionSource));

            var snapshot = _buffer.CurrentSnapshot;
            var triggerPoint = session.GetTriggerPoint(snapshot);
            if (!triggerPoint.HasValue) return;

            // 计算当前单词的范围，作为补全的替换范围
            var navigator = _navigatorService.GetTextStructureNavigator(_buffer);
            var extent = navigator.GetExtentOfWord(triggerPoint.Value);

            // 正确 API：由 snapshot 创建跟踪范围（不是由 SnapshotSpan 创建）
            var applicableTo = snapshot.CreateTrackingSpan(extent.Span, SpanTrackingMode.EdgeInclusive);

            // 关键字来自分类器的同一份清单
            var completions = VirgoClassifier.Keywords
                .Select(k => new Completion(k, k, k, null, null))
                .ToList();

            completionSets.Add(new CompletionSet(
                "VirgoKeywords",
                "Virgo 关键字",
                applicableTo,
                completions,
                Enumerable.Empty<Completion>()));
        }

        public void Dispose()
        {
            _disposed = true;
        }
    }
}
