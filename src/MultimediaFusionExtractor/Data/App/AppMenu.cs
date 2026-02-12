#nullable disable
using BinarySerializer;

namespace MultimediaFusionExtractor.Data;

public class AppMenu : BinarySerializable
{
    public uint HeaderSize { get; set; }
    public int MenuOffset { get; set; }
    public int MenuSize { get; set; }
    public int AccelOffset { get; set; }
    public int AccelSize { get; set; }

    public int Unknown { get; set; }
    public AppMenuItem[] MenuItems { get; set; }

    public AppMenuAccelItem[] AccelItems { get; set; }

    public override void SerializeImpl(SerializerObject s)
    {
        HeaderSize = s.Serialize<uint>(HeaderSize, name: nameof(HeaderSize));
        MenuOffset = s.Serialize<int>(MenuOffset, name: nameof(MenuOffset));
        MenuSize = s.Serialize<int>(MenuSize, name: nameof(MenuSize));
        AccelOffset = s.Serialize<int>(AccelOffset, name: nameof(AccelOffset));
        AccelSize = s.Serialize<int>(AccelSize, name: nameof(AccelSize));

        s.Goto(Offset + MenuOffset);
        Unknown = s.Serialize<int>(Unknown, name: nameof(Unknown));
        MenuItems = s.SerializeObjectArrayUntil<AppMenuItem>(MenuItems, x => (x.Flags & AppMenuItemFlags.Last) != 0, name: nameof(MenuItems));

        s.Goto(Offset + AccelOffset);
        AccelItems = s.SerializeObjectArray<AppMenuAccelItem>(AccelItems, AccelSize / 8, name: nameof(AccelItems));
    }
}