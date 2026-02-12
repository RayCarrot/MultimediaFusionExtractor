using BinarySerializer;

namespace MultimediaFusionExtractor.Data;

// Re-implemented from https://github.com/fnmwolf/Anaconda/blob/9b00bb4227cc3ddd6f7baefe06120368bd7226e9/mmfparser/data/tinflate.c
public class DeflateEncoder : IStreamEncoder
{
    static DeflateEncoder()
    {
        // Build fixed huffman trees
        BuildFixedTrees(FixedLengthTree, FixedDistanceTree);

        // Build extra bits and base tables
        BuildBitsBase(LengthBits, LengthBase, 4, 3);
        BuildBitsBase(DistanceBits, DistanceBase, 2, 1);

        // Fix a special case
        LengthBits[28] = 0;
        LengthBase[28] = 258;
    }

    private static Tree FixedLengthTree { get; } = new();
    private static Tree FixedDistanceTree { get; } = new();

    private static byte[] LengthBits { get; } = new byte[30];
    private static ushort[] LengthBase { get; } = new ushort[30];

    private static byte[] DistanceBits { get; } = new byte[30];
    private static ushort[] DistanceBase { get; } = new ushort[30];

    private static byte[] CodeLengthCodesOrdering { get; } =
    [
        18, 17, 16, 0, 1, 2, 3, 4, 5,
        6, 7, 8, 9, 10, 11, 12, 13,
        14, 15
    ];

    private static void BuildBitsBase(byte[] bits, ushort[] bitsBase, int delta, int first)
    {
        for (int i = 0; i < delta; i++)
            bits[i] = 0;
        for (int i = 0; i < 30 - delta; i++)
            bits[i + delta] = (byte)(i / delta);

        int sum = first;
        for (int i = 0; i < 30; i++)
        {
            bitsBase[i] = (ushort)sum;
            sum += 1 << bits[i];
        }
    }

    private static void BuildFixedTrees(Tree lengthTree, Tree distanceTree)
    {
        for (int i = 0; i < 7; i++)
            lengthTree.Table[i] = 0;

        lengthTree.Table[7] = 24;
        lengthTree.Table[8] = 152;
        lengthTree.Table[9] = 112;

        for (int i = 0; i < 24; i++) 
            lengthTree.Trans[i] = (ushort)(256 + i);
        for (int i = 0; i < 144; i++) 
            lengthTree.Trans[24 + i] = (ushort)i;
        for (int i = 0; i < 8; i++) 
            lengthTree.Trans[24 + 144 + i] = (ushort)(280 + i);
        for (int i = 0; i < 112; i++) 
            lengthTree.Trans[24 + 144 + 8 + i] = (ushort)(144 + i);

        for (int i = 0; i < 5; i++) 
            distanceTree.Table[i] = 0;

        distanceTree.Table[5] = 32;

        for (int i = 0; i < 32; i++) 
            distanceTree.Trans[i] = (ushort)i;
    }

    private static void BuildTree(Tree tree, byte[] lengths, uint lengthsOffset, uint num)
    {
        ushort[] offs = new ushort[16];

        // Clear code length count table
        for (int i = 0; i < 16; i++)
            tree.Table[i] = 0;

        // Ccan symbol lengths, and sum code length counts
        for (int i = 0; i < num; i++)
            tree.Table[lengths[lengthsOffset + i]]++;

        tree.Table[0] = 0;

        // Compute offset table for distribution sort
        uint sum = 0;
        for (int i = 0; i < 16; i++)
        {
            offs[i] = (ushort)sum;
            sum += tree.Table[i];
        }

        // Create code->symbol translation table (symbols sorted by code)
        for (int i = 0; i < num; ++i)
        {
            if (lengths[lengthsOffset + i] != 0)
                tree.Trans[offs[lengths[lengthsOffset + i]]++] = (ushort)i;
        }
    }

    private static int GetBit(Data data)
    {
        // Check if tag is empty
        if (data.BitCount == 0)
        {
            // Load next tag
            data.Tag = data.SourceStream.ReadByte();
            data.BitCount = 7;
        }
        else
        {
            data.BitCount--;
        }

        // Shift bit out of tag
        uint bit = (uint)(data.Tag & 0x01);
        data.Tag >>= 1;

        return (int)bit;
    }

    private static uint ReadBits(Data data, int num, int bitBase)
    {
        uint val = 0;

        if (num != 0)
        {
            uint limit = (uint)(1 << num);
            uint mask;

            for (mask = 1; mask < limit; mask *= 2)
                if (GetBit(data) != 0)
                    val += mask;
        }

        return (uint)(val + bitBase);
    }

    private static int DecodeSymbol(Data data, Tree tree)
    {
        int sum = 0;
        int cur = 0;
        int len = 0;

        // Get more bits while code value is above sum
        do
        {
            cur = 2 * cur + GetBit(data);

            len++;

            sum += tree.Table[len];
            cur -= tree.Table[len];
        } while (cur >= 0);

        return tree.Trans[sum + cur];
    }

    private static void DecodeTrees(Data data, Tree lengthTree, Tree distanceTree)
    {
        Tree code_tree = new();
        byte[] lengths = new byte[288 + 32];

        // Get 5 bits HLIT (257-286)
        uint hlit = ReadBits(data, 5, 257);

        // Get 5 bits HDIST (1-32)
        uint hdist = ReadBits(data, 5, 1);

        // Get 4 bits HCLEN (4-19)
        uint hclen = ReadBits(data, 4, 4);

        for (int i = 0; i < 19; i++) 
            lengths[i] = 0;

        // read code lengths for code length alphabet
        for (int i = 0; i < hclen; i++)
        {
            // Get 3 bits code length (0-7)
            uint clen = ReadBits(data, 3, 0);
            lengths[CodeLengthCodesOrdering[i]] = (byte)clen;
        }

        // Build code length tree
        BuildTree(code_tree, lengths, 0, 19);

        // Decode code lengths for the dynamic trees
        for (int num = 0; num < hlit + hdist;)
        {
            int sym = DecodeSymbol(data, code_tree);

            switch (sym)
            {
                case 16:
                    // Copy previous code length 3-6 times (read 2 bits)
                    byte prev = lengths[num - 1];
                    for (uint length = ReadBits(data, 2, 3); length != 0; length--)
                        lengths[num++] = prev;
                    break;
                
                case 17:
                    // Repeat code length 0 for 3-10 times (read 3 bits)
                    for (uint length = ReadBits(data, 3, 3); length != 0; length--)
                        lengths[num++] = 0;
                    break;
                
                case 18:
                    // Repeat code length 0 for 11-138 times (read 7 bits)
                    for (uint length = ReadBits(data, 7, 11); length != 0; length--)
                        lengths[num++] = 0;
                    break;

                default:
                    // Values 0-15 represent the actual code lengths
                    lengths[num++] = (byte)sym;
                    break;
            }
        }

        // Build dynamic trees
        BuildTree(lengthTree, lengths, 0, hlit);
        BuildTree(distanceTree, lengths, hlit, hdist);
    }

    private static void InflateBlockData(Data data, Tree lengthTree, Tree distanceTree)
    {
        while (true)
        {
            int sym = DecodeSymbol(data, lengthTree);

            // Check for end of block
            if (sym == 256)
                return;

            if (sym < 256)
            {
                data.DestStream.WriteByte((byte)sym);
            }
            else
            {
                sym -= 257;

                // Possibly get more bits from length code
                int length = (int)ReadBits(data, LengthBits[sym], LengthBase[sym]);

                int dist = DecodeSymbol(data, distanceTree);

                // Possibly get more bits from distance code
                int offs = (int)ReadBits(data, DistanceBits[dist], DistanceBase[dist]);

                // Copy match
                long basePos = data.DestStream.Position;
                for (int i = 0; i < length; i++)
                {
                    data.DestStream.Position = basePos + (i - offs);
                    byte b = (byte)data.DestStream.ReadByte();

                    data.DestStream.Position = basePos + i;
                    data.DestStream.WriteByte(b);
                }

                data.DestStream.Position = basePos + length;
            }
        }
    }

    private static void InflateUncompressedBlock(Data data)
    {
        // Get length
        byte b1 = (byte)data.SourceStream.ReadByte();
        byte b2 = (byte)data.SourceStream.ReadByte();
        uint length = b2;
        length = 256 * length + b1;

        // Copy block
        for (int i = 0; i < length; i++)
            data.DestStream.WriteByte((byte)data.SourceStream.ReadByte());

        // Make sure we start next block on a byte boundary
        data.BitCount = 0;
    }

    private static void InflateFixedBlock(Data data)
    {
        InflateBlockData(data, FixedLengthTree, FixedDistanceTree);
    }

    private static void InflateDynamicBlock(Data data)
    {
        DecodeTrees(data, data.LengthTree, data.DistanceTree);
        InflateBlockData(data, data.LengthTree, data.DistanceTree);
    }

    public string Name => "MMF";

    public void DecodeStream(Stream input, Stream output)
    {
        using Reader reader = new(input, leaveOpen: true);
        
        // Read decompressed size
        reader.ReadInt32();

        Data data = new(input, output);

        int bfinal;
        do
        {
            // Read block type
            uint btype = ReadBits(data, 3, 0);

            // Read final block flag
            bfinal = GetBit(data);

            // Decompress block with the specified type
            switch (btype)
            {
                case 5:
                    // Fixed huffman trees
                    InflateFixedBlock(data);
                    break;

                case 6:
                    // Dynamic huffman trees
                    InflateDynamicBlock(data);
                    break;

                case 7:
                    // Uncompressed
                    InflateUncompressedBlock(data);
                    break;

                default:
                    throw new Exception($"Invalid compression type {btype}");
            }
        } while (bfinal == 0);
    }

    public void EncodeStream(Stream input, Stream output)
    {
        throw new NotImplementedException();
    }

    public class Data
    {
        public Data(Stream sourceStream, Stream destStream)
        {
            SourceStream = sourceStream;
            DestStream = destStream;
        }

        public Stream SourceStream { get; }
        public Stream DestStream { get; }

        public int Tag { get; set; }
        public uint BitCount { get; set; }

        public Tree LengthTree { get; } = new();
        public Tree DistanceTree { get; } = new();
    }

    public class Tree
    {
        public ushort[] Table { get; } = new ushort[16];
        public ushort[] Trans { get; } = new ushort[288];
    }
}