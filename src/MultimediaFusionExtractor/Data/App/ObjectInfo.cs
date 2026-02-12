#nullable disable
using BinarySerializer;

namespace MultimediaFusionExtractor.Data;

public class ObjectInfo : BinarySerializable
{
    public ChunkList Chunks { get; set; }

    public override void SerializeImpl(SerializerObject s)
    {
        Chunks = s.SerializeObject<ChunkList>(Chunks, name: nameof(Chunks));
    }
}