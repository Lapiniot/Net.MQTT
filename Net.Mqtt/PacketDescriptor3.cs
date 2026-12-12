namespace Net.Mqtt;

[Union]
internal readonly struct PacketDescriptor3 : PacketDescriptor3.IUnionMembers
{
    private readonly MemoryOrWriter topicOrWriter;
    private readonly ReadOnlyMemory<byte> payload;
    private readonly uint raw;

    private PacketDescriptor3(uint raw) => this.raw = raw;

    private PacketDescriptor3(IMqttPacketWriter writer) => topicOrWriter = new(writer);

    private PacketDescriptor3(ReadOnlyMemory<byte> topic, ReadOnlyMemory<byte> payload, uint flags)
    {
        topicOrWriter = new(topic);
        this.payload = payload;
        raw = flags;
    }

    public object? Value => topicOrWriter.IsMemory
        ? (topicOrWriter.AsMemory(), payload, raw)
        : topicOrWriter.IsWriter
            ? topicOrWriter.AsWriter()
            : (raw & 0xF000_0000) is not 0
                ? raw
                : (raw & 0xFFFF_0000) is 0 && (raw & 0xF000) is not 0
                    ? (ushort)raw
                    : null;

    public bool HasValue => !topicOrWriter.IsEmpty
        || (raw & 0xF000_0000) is not 0
        || (raw & 0xFFFF_0000) is 0 && (raw & 0xF000) is not 0;

    public bool TryGetValue(out uint value)
    {
        if (topicOrWriter.IsEmpty && (raw & 0xF000_0000) is not 0)
        {
            value = raw;
            return true;
        }

        value = default;
        return false;
    }

    public bool TryGetValue(out ushort value)
    {
        if (topicOrWriter.IsEmpty && (raw & 0xFFFF_0000) is 0 && (raw & 0xF000) is not 0)
        {
            value = (ushort)raw;
            return true;
        }

        value = default;
        return false;
    }

    public bool TryGetValue([NotNullWhen(true)] out IMqttPacketWriter? value)
    {
        if (topicOrWriter.IsWriter)
        {
            value = topicOrWriter.AsWriter()!;
            return true;
        }

        value = default;
        return false;
    }

    public bool TryGetValue(out PublishBlock value)
    {
        if (topicOrWriter.IsMemory)
        {
            value = (topicOrWriter.AsMemory(), payload, raw);
            return true;
        }

        value = default;
        return false;
    }

    [StructLayout(LayoutKind.Explicit)]
    private readonly struct MemoryOrWriter
    {
        [FieldOffset(0)] private readonly ReadOnlyMemory<byte> memory;
        [FieldOffset(0)] private readonly IMqttPacketWriter? writer;

        public MemoryOrWriter(ReadOnlyMemory<byte> memory)
        {
            ArgumentOutOfRangeException.ThrowIfZero(memory.Length);
            this.memory = memory;
        }

        public MemoryOrWriter(IMqttPacketWriter writer) => this.writer = writer;

        public readonly ReadOnlyMemory<byte> AsMemory() => memory;

        public readonly IMqttPacketWriter? AsWriter() => writer;

        public bool IsEmpty => writer is null && memory.IsEmpty;

        public bool IsWriter => writer is not null && memory.IsEmpty;

        public bool IsMemory => !memory.IsEmpty;
    }

    public interface IUnionMembers
    {
        static PacketDescriptor3 Create(uint value) => new(value);
        static PacketDescriptor3 Create(ushort value) => new(value);
        static PacketDescriptor3 Create(IMqttPacketWriter value) => new(value);
        static PacketDescriptor3 Create((ReadOnlyMemory<byte> Topic, ReadOnlyMemory<byte> Payload, uint Flags) value) => new(value.Topic, value.Payload, value.Flags);

        object? Value { get; }
        bool HasValue { get; }

        bool TryGetValue(out uint value);
        bool TryGetValue(out ushort value);
        bool TryGetValue(out IMqttPacketWriter? value);
        bool TryGetValue(out PublishBlock value);
    }
}