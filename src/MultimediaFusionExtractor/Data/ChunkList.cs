#nullable disable
using BinarySerializer;

namespace MultimediaFusionExtractor.Data;

public class ChunkList : BinarySerializable
{
    public Chunk[] Chunks { get; set; }

    public override void SerializeImpl(SerializerObject s)
    {
        Chunks = s.SerializeObjectArrayUntil<Chunk>(Chunks, x => x.Id == ChunkId.End, name: nameof(Chunks));
    }
}