using System.Buffers.Binary;

namespace TheConquerors.Shared;

public class NetPacket {
    public PacketOpCodes OpCode { get; set; }
    public int RequestId { get; set; }
    public byte[] Payload { get; set; } = Array.Empty<byte>();

    public byte[] ToBytes() {
        var buffer = new byte[2 + 4 + 4 + Payload.Length];

        BinaryPrimitives.WriteUInt16LittleEndian(buffer.AsSpan(0, 2), (ushort)OpCode);
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(2, 4), RequestId);
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(6, 4), Payload.Length);

        Payload.CopyTo(buffer, 10);
        return buffer;
    }

    public static NetPacket FromBytes(byte[] data, int length) {
        if (length < 10)
            throw new Exception("Packet too short");

        var opCode = (PacketOpCodes) BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(0, 2));
        var requestId = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(2, 4));
        var payloadLength = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(6, 4));

        if (payloadLength < 0 || 10 + payloadLength > length)
            throw new Exception("Invalid payload length");

        var payload = new byte[payloadLength];
        Array.Copy(data, 10, payload, 0, payloadLength);

        return new NetPacket {
            OpCode = opCode,
            RequestId = requestId,
            Payload = payload
        };
    }
}
