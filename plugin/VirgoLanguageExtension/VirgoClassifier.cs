using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Tagging;

namespace VirgoLanguageExtension
{
    /// <summary>
    /// 【文件用途】真正判断“哪几个词要变色”的地方，也就是高亮的核心。
    ///
    /// 做法：在 GetTags 里扫描 VS 交过来的每一段文本，按“标识符”切词，
    /// 命中关键字集合就给这个词打上 VirgoKeyword 标记。
    ///
    /// 采用 IsIdentifierStart/Part 切词，能保证 messageId、my_message 这类词
    /// 不会被误判为关键字（避免出现“message 变蓝而 messageId 也变蓝”）。
    ///
    /// 想增删关键字：只改下面 Keywords 集合即可，补全列表会自动同步（见 VirgoCompletionSource.cs）。
    /// </summary>
    internal sealed class VirgoClassifier : ITagger<ClassificationTag>
    {
        // 唯一的关键字清单（高亮的“单一事实来源”）
        internal static readonly HashSet<string> Keywords =
            new HashSet<string>(StringComparer.Ordinal)
            {
                "message", "request", "response", "enum", "struct"
            };

        private readonly ITextBuffer _buffer;
        private readonly ClassificationTag _keywordTag;

        public event EventHandler<SnapshotSpanEventArgs> TagsChanged;

        public VirgoClassifier(ITextBuffer buffer, IClassificationType keywordType)
        {
            _buffer = buffer;
            _keywordTag = new ClassificationTag(keywordType);
            // 文本变化时通知 VS 重新取标记，否则改完内容颜色不会刷新
            _buffer.Changed += OnBufferChanged;
        }

        private void OnBufferChanged(object sender, TextContentChangedEventArgs e)
        {
            var snapshot = _buffer.CurrentSnapshot;
            TagsChanged?.Invoke(this,
                new SnapshotSpanEventArgs(new SnapshotSpan(snapshot, 0, snapshot.Length)));
        }

        public IEnumerable<ITagSpan<ClassificationTag>> GetTags(NormalizedSnapshotSpanCollection spans)
        {
            if (spans.Count == 0) yield break;

            foreach (var span in spans)
            {
                var snapshot = span.Snapshot;
                string text = span.GetText();
                int baseOffset = span.Start.Position;
                int i = 0;

                while (i < text.Length)
                {
                    if (!IsIdentifierStart(text[i])) { i++; continue; }

                    int start = i;
                    while (i < text.Length && IsIdentifierPart(text[i])) i++;

                    string word = text.Substring(start, i - start);
                    if (Keywords.Contains(word))
                    {
                        var wordSpan = new SnapshotSpan(snapshot, baseOffset + start, i - start);
                        yield return new TagSpan<ClassificationTag>(wordSpan, _keywordTag);
                    }
                }
            }
        }

        private static bool IsIdentifierStart(char c) => char.IsLetter(c) || c == '_';
        private static bool IsIdentifierPart(char c) => char.IsLetterOrDigit(c) || c == '_';
    }
}
