using BinarySerializer;

namespace MultimediaFusionExtractor.Data;

public class ImageRleEncoder : IStreamEncoder
{
    public ImageRleEncoder(int width, int height, int valueSize)
    {
        Width = width;
        Height = height;
        ValueSize = valueSize;
    }

    public string Name => "RLE";

    public int Width { get; }
    public int Height { get; }
    public int ValueSize { get; }

    private static int GetPadding(int width, int pixelSize, int bytes = 2)
    {
        int pad = bytes - (width * pixelSize) % bytes;
        if (pad == bytes)
            pad = 0;
        return (int)Math.Ceiling(pad / (float)pixelSize);
    }

    public void DecodeStream(Stream input, Stream output)
    {
        byte[] buffer = new byte[ValueSize];
        int pad = GetPadding(Width, 2);

        int pos = 0;

        byte cmd;
        while ((cmd = (byte)input.ReadByte()) != 0)
        {
            if (cmd > 128)
            {
                cmd -= 128;

                for (int i = 0; i < cmd; i++)
                {
                    if (pos % (Width + pad) < Width)
                    {
                        input.ReadExactly(buffer);
                        output.Write(buffer);
                    }

                    pos++;
                }
            }
            else
            {
                input.ReadExactly(buffer);

                for (int i = 0; i < cmd; i++)
                {
                    if (pos % (Width + pad) < Width)
                        output.Write(buffer);

                    pos++;
                }
            }
        }
    }

    public void EncodeStream(Stream input, Stream output)
    {
        throw new NotImplementedException();
    }
}