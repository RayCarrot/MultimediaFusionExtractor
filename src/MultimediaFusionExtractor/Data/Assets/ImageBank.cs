#nullable disable
using BinarySerializer;

namespace MultimediaFusionExtractor.Data;

public class ImageBank : BinarySerializable
{
    public int ImagesCount { get; set; }
    public Image[] Images { get; set; }

    public override void SerializeImpl(SerializerObject s)
    {
        ImagesCount = s.Serialize<int>(ImagesCount, name: nameof(ImagesCount));
        Images = s.SerializeObjectArray<Image>(Images, ImagesCount, name: nameof(Images));
    }
}