using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Utilities;

namespace VirgoLanguageExtension
{
    /// <summary>
    /// 【文件用途】把 .virgo 后缀注册成一种新语言。
    ///
    /// 这是整条链路的起点：只有 .virgo 被认成内容类型 "virgo"，
    /// 后面挂在这个内容类型上的高亮和补全才会生效。
    /// 如果这个文件没起作用，现象就是「文件打开了，但既不高亮也不补全」。
    /// </summary>
    internal static class VirgoContentTypeDefinition
    {
        /// <summary>
        /// 声明内容类型 "virgo"。
        /// BaseDefinition("code") 表示它继承"代码"这一类的基础行为
        /// （括号匹配、行注释等编辑器基础能力）。
        /// </summary>
        [Export]
        [Name("virgo")]
        [BaseDefinition("code")]
        internal static ContentTypeDefinition VirgoContentType = null;

        /// <summary>把文件扩展名 .virgo 关联到内容类型 "virgo"。</summary>
        [Export]
        [FileExtension(".virgo")]
        [ContentType("virgo")]
        internal static FileExtensionToContentTypeDefinition VirgoFileExtension = null;
    }
}
