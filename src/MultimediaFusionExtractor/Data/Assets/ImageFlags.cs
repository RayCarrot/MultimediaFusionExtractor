namespace MultimediaFusionExtractor.Data;

[Flags]
public enum ImageFlags : byte
{
    None = 0,
    RLE = 1 << 0,
    RLEW = 1 << 1,
    RLET = 1 << 2,
    LXZ = 1 << 3,
    Alpha = 1 << 4,
    ACE = 1 << 5,
    Mac = 1 << 6,
}