using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Reports;
using Epic.OnlineServices.Sanctions;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000038")]
public class EOSReportsManager : IEOSSubManager
{
	[Token(Token = "0x2000039")]
	public delegate void OnSanctionsCallback(Result result);

	[Token(Token = "0x4000104")]
	[FieldOffset(Offset = "0x10")]
	private Dictionary<ProductUserId, List<Sanction>> CachedPlayerSanctions;

	[Token(Token = "0x4000105")]
	[FieldOffset(Offset = "0x18")]
	private bool CachedPlayerSanctionsDirty;

	[Token(Token = "0x4000106")]
	[FieldOffset(Offset = "0x20")]
	private OnSanctionsCallback QueryActivePlayerSanctionsCallback;

	[Token(Token = "0x6000181")]
	[Address(RVA = "0x1C0F6F0", Offset = "0x1C0B6F0", Length = "0xA0")]
	public EOSReportsManager()
	{
	}

	[Token(Token = "0x6000182")]
	[Address(RVA = "0x1C0F790", Offset = "0x1C0B790", Length = "0x284")]
	public void SendPlayerBehaviorReport(ProductUserId targetPlayer, PlayerReportsCategory category, string message = "")
	{
	}

	[Token(Token = "0x6000183")]
	[Address(RVA = "0x1C0FA14", Offset = "0x1C0BA14", Length = "0x164")]
	private void OnSendPlayerBehaviorReportCompleted(ref SendPlayerBehaviorReportCompleteCallbackInfo data)
	{
	}

	[Token(Token = "0x6000184")]
	[Address(RVA = "0x1C0FB78", Offset = "0x1C0BB78", Length = "0x208")]
	public void QueryActivePlayerSanctions(ProductUserId targetPlayer, OnSanctionsCallback QueryActivePlayerSanctionsCompleted)
	{
	}

	[Token(Token = "0x6000185")]
	[Address(RVA = "0x1C0FD80", Offset = "0x1C0BD80", Length = "0x59C")]
	private void OnQueryActivePlayerSanctionsCompleted(ref QueryActivePlayerSanctionsCallbackInfo data)
	{
	}

	[Token(Token = "0x6000186")]
	[Address(RVA = "0x1C1031C", Offset = "0x1C0C31C", Length = "0x2C")]
	public bool GetCachedPlayerSanctions(out Dictionary<ProductUserId, List<Sanction>> PlayerSanctions)
	{
		PlayerSanctions = null;
		return false;
	}
}
