using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.CustomInvites;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000015")]
public class EOSCustomInvitesManager : IEOSSubManager
{
	[Token(Token = "0x4000045")]
	[FieldOffset(Offset = "0x10")]
	private CustomInvitesInterface CustomInvitesHandle;

	[Token(Token = "0x4000046")]
	[FieldOffset(Offset = "0x18")]
	private List<Action<CustomInviteData>> CustomInviteReceivedCallbacks;

	[Token(Token = "0x4000047")]
	[FieldOffset(Offset = "0x20")]
	private List<Action<CustomInviteData>> CustomInviteAcceptedCallbacks;

	[Token(Token = "0x4000048")]
	[FieldOffset(Offset = "0x28")]
	private List<Action<CustomInviteData>> CustomInviteRejectedCallbacks;

	[Token(Token = "0x4000049")]
	[FieldOffset(Offset = "0x30")]
	private Dictionary<Utf8String, CustomInviteData> PendingInvites;

	[Token(Token = "0x6000069")]
	[Address(RVA = "0x1BF2784", Offset = "0x1BEE784", Length = "0x30C")]
	public EOSCustomInvitesManager()
	{
	}

	[Token(Token = "0x600006A")]
	[Address(RVA = "0x1BF2A90", Offset = "0x1BEEA90", Length = "0x358")]
	private void FinalizeInvite(Utf8String InviteId)
	{
	}

	[Token(Token = "0x600006B")]
	[Address(RVA = "0x1BF2DE8", Offset = "0x1BEEDE8", Length = "0x2A0")]
	private void OnCustomInviteReceived(ref OnCustomInviteReceivedCallbackInfo data)
	{
	}

	[Token(Token = "0x600006C")]
	[Address(RVA = "0x1BF3088", Offset = "0x1BEF088", Length = "0xB4")]
	public void AddNotifyCustomInviteReceived(Action<CustomInviteData> Callback)
	{
	}

	[Token(Token = "0x600006D")]
	[Address(RVA = "0x1BF313C", Offset = "0x1BEF13C", Length = "0x58")]
	public void RemoveNotifyCustomInviteReceived(Action<CustomInviteData> Callback)
	{
	}

	[Token(Token = "0x600006E")]
	[Address(RVA = "0x1BF3194", Offset = "0x1BEF194", Length = "0x264")]
	private void OnCustomInviteAccepted(ref OnCustomInviteAcceptedCallbackInfo data)
	{
	}

	[Token(Token = "0x600006F")]
	[Address(RVA = "0x1BF33F8", Offset = "0x1BEF3F8", Length = "0xB4")]
	public void AddNotifyCustomInviteAccepted(Action<CustomInviteData> Callback)
	{
	}

	[Token(Token = "0x6000070")]
	[Address(RVA = "0x1BF34AC", Offset = "0x1BEF4AC", Length = "0x58")]
	public void RemoveNotifyCustomInviteAccepted(Action<CustomInviteData> Callback)
	{
	}

	[Token(Token = "0x6000071")]
	[Address(RVA = "0x1BF3504", Offset = "0x1BEF504", Length = "0x264")]
	private void OnCustomInviteRejected(ref CustomInviteRejectedCallbackInfo data)
	{
	}

	[Token(Token = "0x6000072")]
	[Address(RVA = "0x1BF3768", Offset = "0x1BEF768", Length = "0xB4")]
	public void AddNotifyCustomInviteRejected(Action<CustomInviteData> Callback)
	{
	}

	[Token(Token = "0x6000073")]
	[Address(RVA = "0x1BF381C", Offset = "0x1BEF81C", Length = "0x58")]
	public void RemoveNotifyCustomInviteRejected(Action<CustomInviteData> Callback)
	{
	}

	[Token(Token = "0x6000074")]
	[Address(RVA = "0x1BF3874", Offset = "0x1BEF874", Length = "0x1B4")]
	public void AcceptInvite(Utf8String InviteId)
	{
	}

	[Token(Token = "0x6000075")]
	[Address(RVA = "0x1BF3A28", Offset = "0x1BEFA28", Length = "0x1B4")]
	public void RejectInvite(Utf8String InviteId)
	{
	}

	[Token(Token = "0x6000076")]
	[Address(RVA = "0x1BF3BDC", Offset = "0x1BEFBDC", Length = "0x138")]
	public void DismissInvite(Utf8String InviteId)
	{
	}

	[Token(Token = "0x6000077")]
	[Address(RVA = "0x1BF3D14", Offset = "0x1BEFD14", Length = "0x228")]
	public void SetPayload(Utf8String InvitePayload)
	{
	}

	[Token(Token = "0x6000078")]
	[Address(RVA = "0x1BF3F3C", Offset = "0x1BEFF3C", Length = "0x78")]
	public void ClearPayload()
	{
	}

	[Token(Token = "0x6000079")]
	[Address(RVA = "0x1BF3FB4", Offset = "0x1BEFFB4", Length = "0x170")]
	public Result DisableRequestToJoin()
	{
		return Result.Success;
	}

	[Token(Token = "0x600007A")]
	[Address(RVA = "0x1BF4124", Offset = "0x1BF0124", Length = "0x2E0")]
	public void SendInvite(ProductUserId RecipientId, OnSendCustomInviteCallback Callback = null)
	{
	}

	[Token(Token = "0x600007B")]
	[Address(RVA = "0x1BF4404", Offset = "0x1BF0404", Length = "0xF4")]
	private void OnSendCustomInvite(ref SendCustomInviteCallbackInfo data)
	{
	}
}
