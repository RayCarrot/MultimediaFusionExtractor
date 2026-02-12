#nullable disable
using BinarySerializer;

namespace MultimediaFusionExtractor.Data;

public class GameData : BinarySerializable
{
    public short RuntimeVersion { get; set; }
    public short RuntimeSubVersion { get; set; }
    public int ProductVersion { get; set; }
    public int ProductBuild { get; set; }
    public ChunkList Chunks { get; set; }

    public override void SerializeImpl(SerializerObject s)
    {
        s.SerializeMagicString("PAME", 4);
        RuntimeVersion = s.Serialize<short>(RuntimeVersion, name: nameof(RuntimeVersion));
        RuntimeSubVersion = s.Serialize<short>(RuntimeSubVersion, name: nameof(RuntimeSubVersion));
        ProductVersion = s.Serialize<int>(ProductVersion, name: nameof(ProductVersion));
        ProductBuild = s.Serialize<int>(ProductBuild, name: nameof(ProductBuild));
        Chunks = s.SerializeObject<ChunkList>(Chunks, name: nameof(Chunks));
    }
}