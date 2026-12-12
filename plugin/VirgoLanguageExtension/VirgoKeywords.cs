using System;
using System.Collections.Generic;

namespace VirgoLanguageExtension
{
    /// <summary>
    /// 【文件用途】关键字总表 —— 全工程唯一的数据来源。
    /// 高亮（VirgoClassifier）和补全（VirgoCompletionSource）都读这里的集合，
    /// 所以以后要加/删关键字，只改这一个文件即可，两处效果自动保持一致。
    /// </summary>
    internal static class VirgoKeywords
    {
        /// <summary>按下标顺序排列的关键字，补全列表用（顺序即下拉框中的显示顺序）。</summary>
        public static readonly string[] All =
        {
            "message",
            "request",
            "response",
            "enum",
            "struct"
        };

        /// <summary>用于高亮时快速判断某个单词是不是关键字。</summary>
        public static readonly HashSet<string> Set =
            new HashSet<string>(All, StringComparer.Ordinal);
    }
}
