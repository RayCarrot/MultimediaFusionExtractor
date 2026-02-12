using BinarySerializer;
using BinarySerializer.Audio;
using ImageMagick;
using MultimediaFusionExtractor.Data;

// Parse arguments
string gameFilePath = args[0];
bool log = args.Length > 1 && args[1] == "--log";

// Get paths
string gameDirPath = Path.GetDirectoryName(gameFilePath) ?? "";
string gameFileName = Path.GetFileName(gameFilePath);

// Create the context
ISerializerLogger? logger = log ? new FileSerializerLogger("Log.txt") : null;
using Context context = new(gameDirPath, serializerLogger: logger);

// Add the game file to the context and read it
context.AddFile(new LinearFile(context, gameFileName));
GameData data = FileFactory.Read<GameData>(context, gameFileName);

// Extract data from chunks
foreach (Chunk chunk in data.Chunks.Chunks)
{
    if (chunk.Id == ChunkId.SoundBank)
    {
        string exportDirPath = $"SoundBank_{chunk.Offset.FileOffset:X8}";
        Directory.CreateDirectory(context.GetAbsoluteFilePath(exportDirPath));

        SoundBank soundBank = (SoundBank)chunk.Data;

        for (int i = 0; i < soundBank.SoundsCount; i++)
        {
            Sound item = soundBank.Sounds[i];

            // Convert to WAV
            WAV wav = new()
            {
                Format =
                {
                    FormatType = item.Format.FormatType,
                    ChannelCount = item.Format.ChannelCount,
                    SampleRate = item.Format.SampleRate,
                    ByteRate = item.Format.ByteRate,
                    BitsPerSample = item.Format.BitsPerSample
                },
                Data =
                {
                    Data = item.Data
                }
            };

            // Export the sound as a WAV file
            string soundFileName = Path.Combine(exportDirPath, $"{i}_{item.Name}.wav");
            context.AddFile(new LinearFile(context, soundFileName));
            FileFactory.Write(context, soundFileName, wav);
        }
    }
    else if (chunk.Id == ChunkId.ImageBank)
    {
        string exportDirPath = $"ImageBank_{chunk.Offset.FileOffset:X8}";
        Directory.CreateDirectory(context.GetAbsoluteFilePath(exportDirPath));

        ImageBank imageBank = (ImageBank)chunk.Data;

        for (int i = 0; i < imageBank.ImagesCount; i++)
        {
            Image item = imageBank.Images[i];

            // Convert to RGBA
            byte[] rgba = new byte[item.Width * item.Height * 4];
            for (int pixelIndex = 0; pixelIndex < item.ImgData_BGR555.Length; pixelIndex++)
            {
                rgba[pixelIndex * 4 + 0] = (byte)(item.ImgData_BGR555[pixelIndex].Red * 255);
                rgba[pixelIndex * 4 + 1] = (byte)(item.ImgData_BGR555[pixelIndex].Green * 255);
                rgba[pixelIndex * 4 + 2] = (byte)(item.ImgData_BGR555[pixelIndex].Blue * 255);

                if (item.ImgData_BGR555[pixelIndex].ColorValue != 0)
                    rgba[pixelIndex * 4 + 3] = 255;
            }

            // Export the image as a PNG file
            using MagickImage img = new(rgba, new MagickReadSettings()
            {
                Format = MagickFormat.Rgba,
                Width = (uint?)item.Width,
                Height = (uint?)item.Height
            });
            string imageFileName = Path.Combine(exportDirPath, $"{i}.png");
            img.Write(context.GetAbsoluteFilePath(imageFileName));
        }
    }
}