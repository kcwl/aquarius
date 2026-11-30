using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Utilities;

namespace VirgoLanguageExtension
{
    /// <summary>
    /// 【文件用途】把“virgo”这门语言和“.virgo”后缀注册进 VS 编辑器。
    ///
    /// - ContentTypeDefinition：声明一个名为 virgo 的内容类型，基类取 code，
    ///   从而继承括号匹配、缩进、注释切换等基础编辑能力。
    /// - FileExtensionToContentTypeDefinition：把 .virgo 后缀映射到 virgo 内容类型。
    ///
    /// 下面两个静态字段的值保持为 null 即可，MEF 只把它们当作“导出声明”使用。
    /// 后续的高亮、补全都靠 [ContentType("virgo")] 关联到这里的 virgo。
    /// </summary>
    internal static class VirgoContentTypeDefinition
    {
        [Export]
        [Name("virgo")]
        [BaseDefinition("code")]
        internal static ContentTypeDefinition VirgoContentType = null;

        [Export]
        [FileExtension(".virgo")]
        [ContentType("virgo")]
        internal static FileExtensionToContentTypeDefinition VirgoFileExtension = null;
    }
}
