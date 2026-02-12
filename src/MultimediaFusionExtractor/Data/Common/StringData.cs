#nullable disable
using BinarySerializer;

namespace MultimediaFusionExtractor.Data;

public class StringData : BinarySerializable
{
    public string Value { get; set; }

    public override void SerializeImpl(SerializerObject s)
    {
        Value = s.SerializeString(Value, name: nameof(Value));
    }
}