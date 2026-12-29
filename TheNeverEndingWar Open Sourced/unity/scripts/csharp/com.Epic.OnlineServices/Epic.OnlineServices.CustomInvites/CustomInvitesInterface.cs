using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000636")]
public sealed class CustomInvitesInterface : Handle
{
	[Token(Token = "0x4001108")]
	public const int ACCEPTREQUESTTOJOIN_API_LATEST = 1;

	[Token(Token = "0x4001109")]
	public const int ADDNOTIFYCUSTOMINVITEACCEPTED_API_LATEST = 1;

	[Token(Token = "0x400110A")]
	public const int ADDNOTIFYCUSTOMINVITERECEIVED_API_LATEST = 1;

	[Token(Token = "0x400110B")]
	public const int ADDNOTIFYCUSTOMINVITEREJECTED_API_LATEST = 1;

	[Token(Token = "0x400110C")]
	public const int ADDNOTIFYREQUESTTOJOINACCEPTED_API_LATEST = 1;

	[Token(Token = "0x400110D")]
	public const int ADDNOTIFYREQUESTTOJOINRECEIVED_API_LATEST = 1;

	[Token(Token = "0x400110E")]
	public const int ADDNOTIFYREQUESTTOJOINREJECTED_API_LATEST = 1;

	[Token(Token = "0x400110F")]
	public const int ADDNOTIFYREQUESTTOJOINRESPONSERECEIVED_API_LATEST = 1;

	[Token(Token = "0x4001110")]
	public const int ADDNOTIFYSENDCUSTOMNATIVEINVITEREQUESTED_API_LATEST = 1;

	[Token(Token = "0x4001111")]
	public const int DISABLEREQUESTTOJOIN_API_LATEST = 1;

	[Token(Token = "0x4001112")]
	public const int FINALIZEINVITE_API_LATEST = 1;

	[Token(Token = "0x4001113")]
	public const int MAX_PAYLOAD_LENGTH = 500;

	[Token(Token = "0x4001114")]
	public const int REJECTREQUESTTOJOIN_API_LATEST = 1;

	[Token(Token = "0x4001115")]
	public const int SENDCUSTOMINVITE_API_LATEST = 1;

	[Token(Token = "0x4001116")]
	public const int SENDREQUESTTOJOIN_API_LATEST = 1;

	[Token(Token = "0x4001117")]
	public const int SETCUSTOMINVITE_API_LATEST = 1;

	[Token(Token = "0x6001A25")]
	[Address(RVA = "0x1BA8CEC", Offset = "0x1BA4CEC", Length = "0x8")]
	public CustomInvitesInterface()
	{
	}

	[Token(Token = "0x6001A26")]
	[Address(RVA = "0x1BA8CF4", Offset = "0x1BA4CF4", Length = "0x8")]
	public CustomInvitesInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6001A27")]
	[Address(RVA = "0x1BA8CFC", Offset = "0x1BA4CFC", Length = "0x184")]
	public void AcceptRequestToJoin(ref AcceptRequestToJoinOptions options, object clientData, OnAcceptRequestToJoinCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001A28")]
	[Address(RVA = "0x1BA8F34", Offset = "0x1BA4F34", Length = "0x188")]
	public ulong AddNotifyCustomInviteAccepted(ref AddNotifyCustomInviteAcceptedOptions options, object clientData, OnCustomInviteAcceptedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6001A29")]
	[Address(RVA = "0x1BA9170", Offset = "0x1BA5170", Length = "0x188")]
	public ulong AddNotifyCustomInviteReceived(ref AddNotifyCustomInviteReceivedOptions options, object clientData, OnCustomInviteReceivedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6001A2A")]
	[Address(RVA = "0x1BA93AC", Offset = "0x1BA53AC", Length = "0x188")]
	public ulong AddNotifyCustomInviteRejected(ref AddNotifyCustomInviteRejectedOptions options, object clientData, OnCustomInviteRejectedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6001A2B")]
	[Address(RVA = "0x1BA95E8", Offset = "0x1BA55E8", Length = "0x188")]
	public ulong AddNotifyRequestToJoinAccepted(ref AddNotifyRequestToJoinAcceptedOptions options, object clientData, OnRequestToJoinAcceptedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6001A2C")]
	[Address(RVA = "0x1BA9824", Offset = "0x1BA5824", Length = "0x188")]
	public ulong AddNotifyRequestToJoinReceived(ref AddNotifyRequestToJoinReceivedOptions options, object clientData, OnRequestToJoinReceivedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6001A2D")]
	[Address(RVA = "0x1BA9A60", Offset = "0x1BA5A60", Length = "0x188")]
	public ulong AddNotifyRequestToJoinRejected(ref AddNotifyRequestToJoinRejectedOptions options, object clientData, OnRequestToJoinRejectedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6001A2E")]
	[Address(RVA = "0x1BA9C9C", Offset = "0x1BA5C9C", Length = "0x188")]
	public ulong AddNotifyRequestToJoinResponseReceived(ref AddNotifyRequestToJoinResponseReceivedOptions options, object clientData, OnRequestToJoinResponseReceivedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6001A2F")]
	[Address(RVA = "0x1BA9ED8", Offset = "0x1BA5ED8", Length = "0x188")]
	public ulong AddNotifySendCustomNativeInviteRequested(ref AddNotifySendCustomNativeInviteRequestedOptions options, object clientData, OnSendCustomNativeInviteRequestedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6001A30")]
	[Address(RVA = "0x1BAA114", Offset = "0x1BA6114", Length = "0x88")]
	public Result DisableRequestToJoin(ref DisableRequestToJoinOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001A31")]
	[Address(RVA = "0x1BAA1A8", Offset = "0x1BA61A8", Length = "0xA4")]
	public Result FinalizeInvite(ref FinalizeInviteOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001A32")]
	[Address(RVA = "0x1BAA2F4", Offset = "0x1BA62F4", Length = "0x184")]
	public void RejectRequestToJoin(ref RejectRequestToJoinOptions options, object clientData, OnRejectRequestToJoinCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001A33")]
	[Address(RVA = "0x1BAA5B8", Offset = "0x1BA65B8", Length = "0x74")]
	public void RemoveNotifyCustomInviteAccepted(ulong inId)
	{
	}

	[Token(Token = "0x6001A34")]
	[Address(RVA = "0x1BAA62C", Offset = "0x1BA662C", Length = "0x74")]
	public void RemoveNotifyCustomInviteReceived(ulong inId)
	{
	}

	[Token(Token = "0x6001A35")]
	[Address(RVA = "0x1BAA6A0", Offset = "0x1BA66A0", Length = "0x74")]
	public void RemoveNotifyCustomInviteRejected(ulong inId)
	{
	}

	[Token(Token = "0x6001A36")]
	[Address(RVA = "0x1BAA714", Offset = "0x1BA6714", Length = "0x74")]
	public void RemoveNotifyRequestToJoinAccepted(ulong inId)
	{
	}

	[Token(Token = "0x6001A37")]
	[Address(RVA = "0x1BAA788", Offset = "0x1BA6788", Length = "0x74")]
	public void RemoveNotifyRequestToJoinReceived(ulong inId)
	{
	}

	[Token(Token = "0x6001A38")]
	[Address(RVA = "0x1BAA7FC", Offset = "0x1BA67FC", Length = "0x74")]
	public void RemoveNotifyRequestToJoinRejected(ulong inId)
	{
	}

	[Token(Token = "0x6001A39")]
	[Address(RVA = "0x1BAA870", Offset = "0x1BA6870", Length = "0x74")]
	public void RemoveNotifyRequestToJoinResponseReceived(ulong inId)
	{
	}

	[Token(Token = "0x6001A3A")]
	[Address(RVA = "0x1BAA8E4", Offset = "0x1BA68E4", Length = "0x74")]
	public void RemoveNotifySendCustomNativeInviteRequested(ulong inId)
	{
	}

	[Token(Token = "0x6001A3B")]
	[Address(RVA = "0x1BAA958", Offset = "0x1BA6958", Length = "0x180")]
	public void SendCustomInvite(ref SendCustomInviteOptions options, object clientData, OnSendCustomInviteCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001A3C")]
	[Address(RVA = "0x1BAAC34", Offset = "0x1BA6C34", Length = "0x184")]
	public void SendRequestToJoin(ref SendRequestToJoinOptions options, object clientData, OnSendRequestToJoinCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001A3D")]
	[Address(RVA = "0x1BAAEF8", Offset = "0x1BA6EF8", Length = "0xA0")]
	public Result SetCustomInvite(ref SetCustomInviteOptions options)
	{
		return Result.Success;
	}
}
