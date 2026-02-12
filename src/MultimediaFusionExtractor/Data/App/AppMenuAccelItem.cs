#nullable disable
using BinarySerializer;

namespace MultimediaFusionExtractor.Data;

public class AppMenuAccelItem : BinarySerializable
{
    public byte Shift { get; set; }
    public byte Byte_01 { get; set; }
    public short Key { get; set; }
    public short Id { get; set; }
    public short Short_06 { get; set; }

    public override void SerializeImpl(SerializerObject s)
    {
        Shift = s.Serialize<byte>(Shift, name: nameof(Shift));
        Byte_01 = s.Serialize<byte>(Byte_01, name: nameof(Byte_01));
        Key = s.Serialize<short>(Key, name: nameof(Key));
        Id = s.Serialize<short>(Id, name: nameof(Id));
        Short_06 = s.Serialize<short>(Short_06, name: nameof(Short_06));
    }
}