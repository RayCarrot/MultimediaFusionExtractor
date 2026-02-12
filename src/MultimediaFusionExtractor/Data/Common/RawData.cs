#nullable disable
using BinarySerializer;

namespace MultimediaFusionExtractor.Data;

public class RawData : BinarySerializable
{
    public int Pre_Size { get; set; }

    public byte[] Data { get; set; }

    public override void SerializeImpl(SerializerObject s)
    {
        Data = s.SerializeArray<byte>(Data, Pre_Size, name: nameof(Data));
    }
}