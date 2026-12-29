using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001FB")]
public sealed class RTCDataInterface : Handle
{
	[Token(Token = "0x400063A")]
	public const int ADDNOTIFYDATARECEIVED_API_LATEST = 1;

	[Token(Token = "0x400063B")]
	public const int ADDNOTIFYPARTICIPANTUPDATED_API_LATEST = 1;

	[Token(Token = "0x400063C")]
	public const int MAX_PACKET_SIZE = 1170;

	[Token(Token = "0x400063D")]
	public const int SENDDATA_API_LATEST = 1;

	[Token(Token = "0x400063E")]
	public const int UPDATERECEIVING_API_LATEST = 1;

	[Token(Token = "0x400063F")]
	public const int UPDATESENDING_API_LATEST = 1;

	[Token(Token = "0x6000A08")]
	[Address(RVA = "0x1B64248", Offset = "0x1B60248", Length = "0x8")]
	public RTCDataInterface()
	{
	}

	[Token(Token = "0x6000A09")]
	[Address(RVA = "0x1B64250", Offset = "0x1B60250", Length = "0x8")]
	public RTCDataInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6000A0A")]
	[Address(RVA = "0x1B64258", Offset = "0x1B60258", Length = "0x19C")]
	public ulong AddNotifyDataReceived(ref AddNotifyDataReceivedOptions options, object clientData, OnDataReceivedCallback completionDelegate)
	{
		return 0uL;
	}

	[Token(Token = "0x6000A0B")]
	[Address(RVA = "0x1B643F4", Offset = "0x1B603F4", Length = "0x19C")]
	public ulong AddNotifyParticipantUpdated(ref AddNotifyParticipantUpdatedOptions options, object clientData, OnParticipantUpdatedCallback completionDelegate)
	{
		return 0uL;
	}

	[Token(Token = "0x6000A0C")]
	[Address(RVA = "0x1B64590", Offset = "0x1B60590", Length = "0x74")]
	public void RemoveNotifyDataReceived(ulong notificationId)
	{
	}

	[Token(Token = "0x6000A0D")]
	[Address(RVA = "0x1B64604", Offset = "0x1B60604", Length = "0x74")]
	public void RemoveNotifyParticipantUpdated(ulong notificationId)
	{
	}

	[Token(Token = "0x6000A0E")]
	[Address(RVA = "0x1B64678", Offset = "0x1B60678", Length = "0xA4")]
	public Result SendData(ref SendDataOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6000A0F")]
	[Address(RVA = "0x1B647BC", Offset = "0x1B607BC", Length = "0x184")]
	public void UpdateReceiving(ref UpdateReceivingOptions options, object clientData, OnUpdateReceivingCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000A10")]
	[Address(RVA = "0x1B649EC", Offset = "0x1B609EC", Length = "0x180")]
	public void UpdateSending(ref UpdateSendingOptions options, object clientData, OnUpdateSendingCallback completionDelegate)
	{
	}
}
