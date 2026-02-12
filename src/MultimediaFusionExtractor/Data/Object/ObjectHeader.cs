using BinarySerializer;

namespace MultimediaFusionExtractor.Data;

public class ObjectHeader : BinarySerializable
{
    public short Handle { get; set; }
    public short ObjectType { get; set; }
    public ushort Flags { get; set; }
    public short Reserved { get; set; }
    public uint InkEffect { get; set; }
    public uint InkEffectParameter { get; set; }

    public override void SerializeImpl(SerializerObject s)
    {
        Handle = s.Serialize<short>(Handle, name: nameof(Handle));
        ObjectType = s.Serialize<short>(ObjectType, name: nameof(ObjectType));
        Flags = s.Serialize<ushort>(Flags, name: nameof(Flags));
        Reserved = s.Serialize<short>(Reserved, name: nameof(Reserved));
        InkEffect = s.Serialize<uint>(InkEffect, name: nameof(InkEffect));
        InkEffectParameter = s.Serialize<uint>(InkEffectParameter, name: nameof(InkEffectParameter));
    }
}