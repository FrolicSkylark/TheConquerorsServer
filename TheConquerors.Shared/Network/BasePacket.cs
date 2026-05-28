using System;
using System.Buffers.Binary;
using System.Net.WebSockets;

namespace TheConquerors.Shared.Network;

public class BasePacket
{
    public uint seqId;
    public PacketOpCodes opCode;
    public byte[] payload = Array.Empty<byte>();

    public BasePacket(uint seqId, PacketOpCodes opCode, byte[] payload)
    {
        this.seqId = seqId;
        this.opCode = opCode;
        this.payload = payload;
    }

    public byte[] ToBytes()
    {
        var buffer = new byte[4 + 2 + 4 + payload.Length];

        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(0, 4), seqId);
        BinaryPrimitives.WriteUInt16LittleEndian(buffer.AsSpan(4, 2), (ushort)opCode);
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(6, 4), (uint)payload.Length);

        payload.CopyTo(buffer, 10);
        return buffer;
    }

    public static BasePacket FromBytes(byte[] data)
    {
        if (data.Length < 10) throw new Exception("Packet too short");

        var seqId = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(0, 4));
        var opCode = (PacketOpCodes)BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(4, 2));
        var payloadLength = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(6, 4));

        if (payloadLength < 0 || 10 + payloadLength > data.Length) throw new Exception("Invalid payload length");

        var payload = new byte[payloadLength];
        Array.Copy(data, 10, payload, 0, payloadLength);

        return new BasePacket(seqId, opCode, payload);
    }
}