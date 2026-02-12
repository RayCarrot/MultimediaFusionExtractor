#nullable disable
using BinarySerializer;
using BinarySerializer.Audio.RIFF;

namespace MultimediaFusionExtractor.Data;

public class Sound : BinarySerializable
{
    public uint Handle { get; set; }
    public ushort Checksum { get; set; }
    public uint References { get; set; }
    public uint Size { get; set; }
    public uint Flags { get; set; }
    public int Reserved { get; set; }
    public string Name { get; set; }
    public RIFF_Chunk_Format Format { get; set; }
    public short Unknown { get; set; } // Always 0
    public uint DataSize { get; set; }
    public byte[] Data { get; set; }

    public override void SerializeImpl(SerializerObject s)
    {
        Handle = s.Serialize<uint>(Handle, name: nameof(Handle));
        s.DoEncoded(new DeflateEncoder(), () =>
        {
            Checksum = s.Serialize<ushort>(Checksum, name: nameof(Checksum));
            References = s.Serialize<uint>(References, name: nameof(References));
            Size = s.Serialize<uint>(Size, name: nameof(Size));
            Flags = s.Serialize<uint>(Flags, name: nameof(Flags));
            Reserved = s.Serialize<int>(Reserved, name: nameof(Reserved));
            Name = s.SerializeLengthPrefixedString<int>(Name, name: nameof(Name));
            Format = s.SerializeObject<RIFF_Chunk_Format>(Format, name: nameof(Format));
            Unknown = s.Serialize<short>(Unknown, name: nameof(Unknown));
            DataSize = s.Serialize<uint>(DataSize, name: nameof(DataSize));
            Data = s.SerializeArray<byte>(Data, DataSize, name: nameof(Data));
        });
    }
}