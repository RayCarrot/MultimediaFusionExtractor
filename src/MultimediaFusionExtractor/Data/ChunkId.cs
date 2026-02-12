namespace MultimediaFusionExtractor.Data;

public enum ChunkId : short
{
    AppName = 0x2224,
    AppAuthor = 0x2225,
    AppMenu = 0x2226,
    FrameItems = 0x2229,
    EditorFilename = 0x222E,
    TargetFilename = 0x222F,

    Frame = 0x3333,
    FrameName = 0x3335,

    ObjectHeader = 0x4444,
    ObjectName = 0x4445,

    ImageBank = 0x6666,
    SoundBank = 0x6668,

    End = 0x7F7F,
}