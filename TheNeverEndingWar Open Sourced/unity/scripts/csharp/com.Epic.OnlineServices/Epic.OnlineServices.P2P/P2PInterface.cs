using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000854")]
public sealed class P2PInterface : Handle
{
	[Token(Token = "0x400173F")]
	public const int ACCEPTCONNECTION_API_LATEST = 1;

	[Token(Token = "0x4001740")]
	public const int ADDNOTIFYINCOMINGPACKETQUEUEFULL_API_LATEST = 1;

	[Token(Token = "0x4001741")]
	public const int ADDNOTIFYPEERCONNECTIONCLOSED_API_LATEST = 1;

	[Token(Token = "0x4001742")]
	public const int ADDNOTIFYPEERCONNECTIONESTABLISHED_API_LATEST = 1;

	[Token(Token = "0x4001743")]
	public const int ADDNOTIFYPEERCONNECTIONINTERRUPTED_API_LATEST = 1;

	[Token(Token = "0x4001744")]
	public const int ADDNOTIFYPEERCONNECTIONREQUEST_API_LATEST = 1;

	[Token(Token = "0x4001745")]
	public const int CLEARPACKETQUEUE_API_LATEST = 1;

	[Token(Token = "0x4001746")]
	public const int CLOSECONNECTIONS_API_LATEST = 1;

	[Token(Token = "0x4001747")]
	public const int CLOSECONNECTION_API_LATEST = 1;

	[Token(Token = "0x4001748")]
	public const int GETNATTYPE_API_LATEST = 1;

	[Token(Token = "0x4001749")]
	public const int GETNEXTRECEIVEDPACKETSIZE_API_LATEST = 2;

	[Token(Token = "0x400174A")]
	public const int GETPACKETQUEUEINFO_API_LATEST = 1;

	[Token(Token = "0x400174B")]
	public const int GETPORTRANGE_API_LATEST = 1;

	[Token(Token = "0x400174C")]
	public const int GETRELAYCONTROL_API_LATEST = 1;

	[Token(Token = "0x400174D")]
	public const int MAX_CONNECTIONS = 32;

	[Token(Token = "0x400174E")]
	public const int MAX_PACKET_SIZE = 1170;

	[Token(Token = "0x400174F")]
	public const int MAX_QUEUE_SIZE_UNLIMITED = 0;

	[Token(Token = "0x4001750")]
	public const int QUERYNATTYPE_API_LATEST = 1;

	[Token(Token = "0x4001751")]
	public const int RECEIVEPACKET_API_LATEST = 2;

	[Token(Token = "0x4001752")]
	public const int SENDPACKET_API_LATEST = 3;

	[Token(Token = "0x4001753")]
	public const int SETPACKETQUEUESIZE_API_LATEST = 1;

	[Token(Token = "0x4001754")]
	public const int SETPORTRANGE_API_LATEST = 1;

	[Token(Token = "0x4001755")]
	public const int SETRELAYCONTROL_API_LATEST = 1;

	[Token(Token = "0x4001756")]
	public const int SOCKETID_API_LATEST = 1;

	[Token(Token = "0x4001757")]
	public const int SOCKETID_SOCKETNAME_SIZE = 33;

	[Token(Token = "0x60022A4")]
	[Address(RVA = "0x1BCCC6C", Offset = "0x1BC8C6C", Length = "0x2E0")]
	public Result ReceivePacket(ref ReceivePacketOptions options, ref ProductUserId outPeerId, ref SocketId outSocketId, out byte outChannel, ArraySegment<byte> outData, out uint outBytesWritten)
	{
		outChannel = default;
		outBytesWritten = default;
		return Result.Success;
	}

	[Token(Token = "0x60022A5")]
	[Address(RVA = "0x1BCD0E0", Offset = "0x1BC90E0", Length = "0x8")]
	public P2PInterface()
	{
	}

	[Token(Token = "0x60022A6")]
	[Address(RVA = "0x1BCD0E8", Offset = "0x1BC90E8", Length = "0x8")]
	public P2PInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x60022A7")]
	[Address(RVA = "0x1BCD0F0", Offset = "0x1BC90F0", Length = "0xA0")]
	public Result AcceptConnection(ref AcceptConnectionOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x60022A8")]
	[Address(RVA = "0x1BCD25C", Offset = "0x1BC925C", Length = "0x188")]
	public ulong AddNotifyIncomingPacketQueueFull(ref AddNotifyIncomingPacketQueueFullOptions options, object clientData, OnIncomingPacketQueueFullCallback incomingPacketQueueFullHandler)
	{
		return 0uL;
	}

	[Token(Token = "0x60022A9")]
	[Address(RVA = "0x1BCD4A4", Offset = "0x1BC94A4", Length = "0x19C")]
	public ulong AddNotifyPeerConnectionClosed(ref AddNotifyPeerConnectionClosedOptions options, object clientData, OnRemoteConnectionClosedCallback connectionClosedHandler)
	{
		return 0uL;
	}

	[Token(Token = "0x60022AA")]
	[Address(RVA = "0x1BCD7B4", Offset = "0x1BC97B4", Length = "0x19C")]
	public ulong AddNotifyPeerConnectionEstablished(ref AddNotifyPeerConnectionEstablishedOptions options, object clientData, OnPeerConnectionEstablishedCallback connectionEstablishedHandler)
	{
		return 0uL;
	}

	[Token(Token = "0x60022AB")]
	[Address(RVA = "0x1BCDAC4", Offset = "0x1BC9AC4", Length = "0x19C")]
	public ulong AddNotifyPeerConnectionInterrupted(ref AddNotifyPeerConnectionInterruptedOptions options, object clientData, OnPeerConnectionInterruptedCallback connectionInterruptedHandler)
	{
		return 0uL;
	}

	[Token(Token = "0x60022AC")]
	[Address(RVA = "0x1BCDDD4", Offset = "0x1BC9DD4", Length = "0x19C")]
	public ulong AddNotifyPeerConnectionRequest(ref AddNotifyPeerConnectionRequestOptions options, object clientData, OnIncomingConnectionRequestCallback connectionRequestHandler)
	{
		return 0uL;
	}

	[Token(Token = "0x60022AD")]
	[Address(RVA = "0x1BCE0E4", Offset = "0x1BCA0E4", Length = "0xA0")]
	public Result ClearPacketQueue(ref ClearPacketQueueOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x60022AE")]
	[Address(RVA = "0x1BCE250", Offset = "0x1BCA250", Length = "0xA0")]
	public Result CloseConnection(ref CloseConnectionOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x60022AF")]
	[Address(RVA = "0x1BCE3BC", Offset = "0x1BCA3BC", Length = "0xA0")]
	public Result CloseConnections(ref CloseConnectionsOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x60022B0")]
	[Address(RVA = "0x1BCE51C", Offset = "0x1BCA51C", Length = "0x98")]
	public Result GetNATType(ref GetNATTypeOptions options, out NATType outNATType)
	{
		outNATType = default;
		return Result.Success;
	}

	[Token(Token = "0x60022B1")]
	[Address(RVA = "0x1BCE5C0", Offset = "0x1BCA5C0", Length = "0xB0")]
	public Result GetNextReceivedPacketSize(ref GetNextReceivedPacketSizeOptions options, out uint outPacketSizeBytes)
	{
		outPacketSizeBytes = default;
		return Result.Success;
	}

	[Token(Token = "0x60022B2")]
	[Address(RVA = "0x1BCE670", Offset = "0x1BCA670", Length = "0xB4")]
	public Result GetPacketQueueInfo(ref GetPacketQueueInfoOptions options, out PacketQueueInfo outPacketQueueInfo)
	{
		outPacketQueueInfo = default;
		return Result.Success;
	}

	[Token(Token = "0x60022B3")]
	[Address(RVA = "0x1BCE730", Offset = "0x1BCA730", Length = "0xA0")]
	public Result GetPortRange(ref GetPortRangeOptions options, out ushort outPort, out ushort outNumAdditionalPortsToTry)
	{
		outPort = default;
		outNumAdditionalPortsToTry = default;
		return Result.Success;
	}

	[Token(Token = "0x60022B4")]
	[Address(RVA = "0x1BCE7DC", Offset = "0x1BCA7DC", Length = "0x98")]
	public Result GetRelayControl(ref GetRelayControlOptions options, out RelayControl outRelayControl)
	{
		outRelayControl = default;
		return Result.Success;
	}

	[Token(Token = "0x60022B5")]
	[Address(RVA = "0x1BCE880", Offset = "0x1BCA880", Length = "0x170")]
	public void QueryNATType(ref QueryNATTypeOptions options, object clientData, OnQueryNATTypeCompleteCallback completionDelegate)
	{
	}

	[Token(Token = "0x60022B6")]
	[Address(RVA = "0x1BCEAB0", Offset = "0x1BCAAB0", Length = "0x74")]
	public void RemoveNotifyIncomingPacketQueueFull(ulong notificationId)
	{
	}

	[Token(Token = "0x60022B7")]
	[Address(RVA = "0x1BCEB24", Offset = "0x1BCAB24", Length = "0x74")]
	public void RemoveNotifyPeerConnectionClosed(ulong notificationId)
	{
	}

	[Token(Token = "0x60022B8")]
	[Address(RVA = "0x1BCEB98", Offset = "0x1BCAB98", Length = "0x74")]
	public void RemoveNotifyPeerConnectionEstablished(ulong notificationId)
	{
	}

	[Token(Token = "0x60022B9")]
	[Address(RVA = "0x1BCEC0C", Offset = "0x1BCAC0C", Length = "0x74")]
	public void RemoveNotifyPeerConnectionInterrupted(ulong notificationId)
	{
	}

	[Token(Token = "0x60022BA")]
	[Address(RVA = "0x1BCEC80", Offset = "0x1BCAC80", Length = "0x74")]
	public void RemoveNotifyPeerConnectionRequest(ulong notificationId)
	{
	}

	[Token(Token = "0x60022BB")]
	[Address(RVA = "0x1BCECF4", Offset = "0x1BCACF4", Length = "0xA4")]
	public Result SendPacket(ref SendPacketOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x60022BC")]
	[Address(RVA = "0x1BCEE9C", Offset = "0x1BCAE9C", Length = "0xA0")]
	public Result SetPacketQueueSize(ref SetPacketQueueSizeOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x60022BD")]
	[Address(RVA = "0x1BCEF58", Offset = "0x1BCAF58", Length = "0x9C")]
	public Result SetPortRange(ref SetPortRangeOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x60022BE")]
	[Address(RVA = "0x1BCF010", Offset = "0x1BCB010", Length = "0x9C")]
	public Result SetRelayControl(ref SetRelayControlOptions options)
	{
		return Result.Success;
	}
}
