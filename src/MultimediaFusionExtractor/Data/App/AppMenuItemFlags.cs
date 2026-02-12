#nullable disable
namespace MultimediaFusionExtractor.Data;

[Flags]
public enum AppMenuItemFlags : short
{
    None = 0,
    HasChildren = 1 << 4,
    Last = 1 << 7,
}