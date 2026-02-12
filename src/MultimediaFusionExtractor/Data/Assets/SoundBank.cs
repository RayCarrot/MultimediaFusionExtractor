#nullable disable
using BinarySerializer;

namespace MultimediaFusionExtractor.Data;

public class SoundBank : BinarySerializable
{
    public int SoundsCount { get; set; }
    public Sound[] Sounds { get; set; }

    public override void SerializeImpl(SerializerObject s)
    {
        SoundsCount = s.Serialize<int>(SoundsCount, name: nameof(SoundsCount));
        Sounds = s.SerializeObjectArray<Sound>(Sounds, SoundsCount, name: nameof(Sounds));
    }
}