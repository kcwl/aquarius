using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Tagging;

namespace VirgoLanguageExtension
{
    /// <summary>
    /// 【文件用途】高亮的核心：扫描文本，把关键字标成 VirgoKeyword 分类。
    ///
    /// 工作方式：编辑器每次需要重画某段文字时调用 GetTags，
    /// 我们逐词判断是否命中关键字表，命中就产出一个 TagSpan。
    ///
    /// 判断时按"标识符"取词（字母、数字、下划线），所以 messageId 这样的
    /// 长单词不会被误判成 message。
    /// </summary>
    internal sealed class VirgoClassifier : ITagger<ClassificationTag>
    {
        private readonly ITextBuffer _buffer;
        private readonly ClassificationTag _keywordTag;

        /// <summary>文本改变时通知编辑器重画，否则改了字颜色不会跟着变。</summary>
        public event EventHandler<SnapshotSpanEventArgs> TagsChanged;

        internal VirgoClassifier(ITextBuffer buffer, IClassificationType keywordType)
        {
            _buffer = buffer;
            _keywordTag = new ClassificationTag(keywordType);
            _buffer.Changed += OnBufferChanged;
        }

        private void OnBufferChanged(object sender, TextContentChangedEventArgs e)
        {
            var handler = this.TagsChanged;
            if (handler == null)
            {
                return;
            }

            var snapshot = _buffer.CurrentSnapshot;
            handler(this, new SnapshotSpanEventArgs(new SnapshotSpan(snapshot, 0, snapshot.Length)));
        }

        public IEnumerable<ITagSpan<ClassificationTag>> GetTags(NormalizedSnapshotSpanCollection spans)
        {
            if (spans.Count == 0)
            {
                yield break;
            }

            foreach (var span in spans)
            {
                var snapshot = span.Snapshot;
                string text = span.GetText();
                int baseOffset = span.Start.Position;
                int i = 0;

                while (i < text.Length)
                {
                    // 跳过不是标识符开头的字符
                    if (!IsIdentifierStart(text[i]))
                    {
                        i++;
                        continue;
                    }

                    int start = i;
                    while (i < text.Length && IsIdentifierPart(text[i]))
                    {
                        i++;
                    }

                    int length = i - start;
                    if (length > 0 && VirgoKeywords.Set.Contains(text.Substring(start, length)))
                    {
                        yield return new TagSpan<ClassificationTag>(
                            new SnapshotSpan(snapshot, baseOffset + start, length),
                            _keywordTag);
                    }
                }
            }
        }

        private static bool IsIdentifierStart(char c)
        {
            return char.IsLetter(c) || c == '_';
        }

        private static bool IsIdentifierPart(char c)
        {
            return char.IsLetterOrDigit(c) || c == '_';
        }
    }
}
