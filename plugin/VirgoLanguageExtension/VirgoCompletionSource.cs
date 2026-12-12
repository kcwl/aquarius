using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.Language.Intellisense.AsyncCompletion;
using Microsoft.VisualStudio.Language.Intellisense.AsyncCompletion.Data;
using Microsoft.VisualStudio.Text;

namespace VirgoLanguageExtension
{
    /// <summary>
    /// 【文件用途】补全的核心：把 5 个关键字做成补全项。
    ///
    /// 三个方法对应三个时机：
    ///   InitializeCompletion      —— 用户敲下字符时，决定"要不要参与补全"，并给出替换范围；
    ///   GetCompletionContextAsync —— 生成下拉列表里的补全项；
    ///   GetDescriptionAsync       —— 选中某项时显示的说明文字。
    ///
    /// 关键字列表读 VirgoKeywords.All，与高亮共用同一份数据，
    /// 以后增删关键字只改 VirgoKeywords.cs 一个文件。
    ///
    /// 触发方式：输入字母或下划线自动弹出；Ctrl+J、Ctrl+空格 手动唤出。
    /// 输入 message 的前几个字母（如 me）时，列表会自动过滤出对应项。
    /// </summary>
    internal sealed class VirgoCompletionSource : IAsyncCompletionSource
    {
        /// <summary>
        /// 第一步：判断是否参与本次补全，并告诉编辑器"补全项将替换哪一段文字"。
        /// 这段文字同时用于过滤列表、加粗匹配部分、以及确认后替换。
        /// </summary>
        public CompletionStartData InitializeCompletion(
            CompletionTrigger trigger,
            SnapshotPoint triggerLocation,
            CancellationToken token)
        {
            // 触发来源一：用户刚输入了一个标识符字符（字母或下划线）
            bool typedIdentifierChar =
                char.IsLetter(trigger.Character) || trigger.Character == '_';

            // 触发来源二：用户主动唤出（Ctrl+J、Ctrl+空格）
            bool invokedByUser =
                trigger.Reason == CompletionTriggerReason.Invoke ||
                trigger.Reason == CompletionTriggerReason.InvokeAndCommitIfUnique;

            if (!typedIdentifierChar && !invokedByUser)
            {
                return CompletionStartData.DoesNotParticipateInCompletion;
            }

            var snapshot = triggerLocation.Snapshot;
            int position = triggerLocation.Position;

            // 以光标为中心，向前后扩展到完整标识符：
            // 光标在 "mes|" 上时得到 "mes"，在 "mess|age" 中间时也能得到整个 "message"
            int start = position;
            while (start > 0 && IsIdentifierPart(snapshot[start - 1]))
            {
                start--;
            }

            int end = position;
            while (end < snapshot.Length && IsIdentifierPart(snapshot[end]))
            {
                end++;
            }

            if (start == end)
            {
                // 光标处还没有单词（例如空行上按 Ctrl+J）：
                // 给一个从光标开始的零长区间，输入字母后它会自动跟着变长
                return new CompletionStartData(
                    CompletionParticipation.ProvidesItems,
                    new SnapshotSpan(triggerLocation, 0));
            }

            return new CompletionStartData(
                CompletionParticipation.ProvidesItems,
                new SnapshotSpan(snapshot, start, end - start));
        }

        /// <summary>第二步：生成补全项列表。这里就是把 5 个关键字逐条建成补全项。</summary>
        public Task<CompletionContext> GetCompletionContextAsync(
            IAsyncCompletionSession session,
            CompletionTrigger trigger,
            SnapshotPoint triggerLocation,
            SnapshotSpan applicableToSpan,
            CancellationToken token)
        {
            ImmutableArray<CompletionItem> items = VirgoKeywords.All
                .Select(keyword => new CompletionItem(keyword, this))
                .ToImmutableArray();

            return Task.FromResult(new CompletionContext(items));
        }

        /// <summary>第三步：选中补全项时右侧显示的说明文字。</summary>
        public Task<object> GetDescriptionAsync(
            IAsyncCompletionSession session,
            CompletionItem item,
            CancellationToken token)
        {
            return Task.FromResult<object>("Virgo 关键字：" + item.DisplayText);
        }

        private static bool IsIdentifierPart(char c)
        {
            return char.IsLetterOrDigit(c) || c == '_';
        }
    }
}
