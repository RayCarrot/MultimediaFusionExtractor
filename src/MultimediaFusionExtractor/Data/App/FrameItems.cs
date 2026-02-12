#nullable disable
using BinarySerializer;

namespace MultimediaFusionExtractor.Data;

public class FrameItems : BinarySerializable
{
    public int ObjectsCount { get; set; }
    public ObjectInfo[] Objects { get; set; }

    public override void SerializeImpl(SerializerObject s)
    {
        ObjectsCount = s.Serialize<int>(ObjectsCount, name: nameof(ObjectsCount));
        Objects = s.SerializeObjectArray<ObjectInfo>(Objects, ObjectsCount, name: nameof(Objects));
    }
}