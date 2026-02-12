#nullable disable
using System.Text;
using BinarySerializer;

namespace MultimediaFusionExtractor.Data;

public class AppMenuItem : BinarySerializable
{
    public AppMenuItemFlags Flags { get; set; }
    public short Id { get; set; }
    public string Name { get; set; }

    public AppMenuItem[] Children { get; set; }

    public override void SerializeImpl(SerializerObject s)
    {
        Flags = s.Serialize<AppMenuItemFlags>(Flags, name: nameof(Flags));
        Id = s.Serialize<short>(Id, name: nameof(Id));
        Name = s.SerializeString(Name, encoding: Encoding.Unicode, name: nameof(Name));

        if ((Flags & AppMenuItemFlags.HasChildren) != 0)
            Children = s.SerializeObjectArrayUntil<AppMenuItem>(Children, x => (x.Flags & AppMenuItemFlags.Last) != 0, name: nameof(Children));
    }
}