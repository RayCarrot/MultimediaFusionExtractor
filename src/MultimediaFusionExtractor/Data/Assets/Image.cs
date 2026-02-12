#nullable disable
using BinarySerializer;

namespace MultimediaFusionExtractor.Data;

public class Image : BinarySerializable
{
    public short Checksum { get; set; }
    public int References { get; set; }
    public uint Size { get; set; }
    public short Width { get; set; }
    public short Height { get; set; }
    public ImageGraphicsMode GraphicsMode { get; set; }
    public ImageFlags Flags { get; set; }
    public short XHotspot { get; set; }
    public short YHotspot { get; set; }
    public short ActionX { get; set; }
    public short ActionY { get; set; }

    public BGR555Color[] ImgData_BGR555 { get; set; }

    public override void SerializeImpl(SerializerObject s)
    {
        s.SerializePadding(4, logIfNotNull: true);
        s.DoEncoded(new DeflateEncoder(), () =>
        {
            Checksum = s.Serialize<short>(Checksum, name: nameof(Checksum));
            References = s.Serialize<int>(References, name: nameof(References));
            Size = s.Serialize<uint>(Size, name: nameof(Size));
            Width = s.Serialize<short>(Width, name: nameof(Width));
            Height = s.Serialize<short>(Height, name: nameof(Height));
            GraphicsMode = s.Serialize<ImageGraphicsMode>(GraphicsMode, name: nameof(GraphicsMode));
            Flags = s.Serialize<ImageFlags>(Flags, name: nameof(Flags));
            XHotspot = s.Serialize<short>(XHotspot, name: nameof(XHotspot));
            YHotspot = s.Serialize<short>(YHotspot, name: nameof(YHotspot));
            ActionX = s.Serialize<short>(ActionX, name: nameof(ActionX));
            ActionY = s.Serialize<short>(ActionY, name: nameof(ActionY));

            IStreamEncoder encoder = null;

            if ((Flags & ImageFlags.RLEW) != 0)
                encoder = new ImageRleEncoder(Width, Height, 2);
            else
                throw new NotImplementedException("Not implemented serializing image data not RLEW compressed");

            s.DoEncoded(encoder, () =>
            {
                if (GraphicsMode == ImageGraphicsMode.BGR555)
                    ImgData_BGR555 = s.SerializeObjectArray<BGR555Color>(ImgData_BGR555, Width * Height, name: nameof(ImgData_BGR555));
                else
                    throw new NotImplementedException($"Graphics mode {GraphicsMode} is not implemented");
            });

            if ((Flags & ImageFlags.Alpha) != 0)
                throw new NotImplementedException("Not implemented serializing image data with alpha");
        });
    }
}