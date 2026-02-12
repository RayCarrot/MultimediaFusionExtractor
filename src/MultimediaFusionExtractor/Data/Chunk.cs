#nullable disable
using BinarySerializer;

namespace MultimediaFusionExtractor.Data;

public class Chunk : BinarySerializable
{
    public ChunkId Id { get; set; }
    public short Flags { get; set; }
    public int Size { get; set; }
    public BinarySerializable Data { get; set; }
    public byte[] RemainingData { get; set; }

    public override void SerializeImpl(SerializerObject s)
    {
        Id = s.Serialize<ChunkId>(Id, name: nameof(Id));
        Flags = s.Serialize<short>(Flags, name: nameof(Flags));
        Size = s.Serialize<int>(Size, name: nameof(Size));

        switch (Id)
        {
            case ChunkId.AppName:
            case ChunkId.AppAuthor:
            case ChunkId.EditorFilename:
            case ChunkId.TargetFilename:
            case ChunkId.FrameName:
            case ChunkId.ObjectName:
                Data = s.SerializeObject<StringData>((StringData)Data, name: nameof(Data));
                break;

            case ChunkId.AppMenu:
                Data = s.SerializeObject<AppMenu>((AppMenu)Data, name: nameof(Data));
                break;

            case ChunkId.FrameItems:
                Data = s.SerializeObject<FrameItems>((FrameItems)Data, name: nameof(Data));
                break;

            case ChunkId.Frame:
                Data = s.SerializeObject<Frame>((Frame)Data, name: nameof(Data));
                break;

            case ChunkId.ObjectHeader:
                Data = s.SerializeObject<ObjectHeader>((ObjectHeader)Data, name: nameof(Data));
                break;

            case ChunkId.ImageBank:
                Data = s.SerializeObject<ImageBank>((ImageBank)Data, name: nameof(Data));
                break;

            case ChunkId.SoundBank:
                Data = s.SerializeObject<SoundBank>((SoundBank)Data, name: nameof(Data));
                break;

            default:
                Data = s.SerializeObject<RawData>((RawData)Data, onPreSerialize: x => x.Pre_Size = Size, name: nameof(Data));
                break;
        }

        Pointer endOffset = Offset + 8 + Size;
        long diff = endOffset.FileOffset - s.CurrentFileOffset;
        if (diff > 0)
        {
            s.SystemLogger?.LogWarning("Chunk data was not fully serialized");
            s.Log("Chunk data was not fully serialized");
            RemainingData = s.SerializeArray<byte>(RemainingData, endOffset.FileOffset - s.CurrentFileOffset, name: nameof(RemainingData));
        }
        else if (diff < 0)
        {
            s.SystemLogger?.LogWarning("Too much data was serialized in the chunk");
            s.Log("Too much data was serialized in the chunk");
            s.Goto(endOffset);
        }
    }
}