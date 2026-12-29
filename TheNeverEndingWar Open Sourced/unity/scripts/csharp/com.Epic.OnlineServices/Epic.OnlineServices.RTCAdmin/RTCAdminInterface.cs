using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002BB")]
public sealed class RTCAdminInterface : Handle
{
	[Token(Token = "0x4000811")]
	public const int COPYUSERTOKENBYINDEX_API_LATEST = 2;

	[Token(Token = "0x4000812")]
	public const int COPYUSERTOKENBYUSERID_API_LATEST = 2;

	[Token(Token = "0x4000813")]
	public const int KICK_API_LATEST = 1;

	[Token(Token = "0x4000814")]
	public const int QUERYJOINROOMTOKEN_API_LATEST = 3;

	[Token(Token = "0x4000815")]
	public const int SETPARTICIPANTHARDMUTE_API_LATEST = 1;

	[Token(Token = "0x4000816")]
	public const int USERTOKEN_API_LATEST = 1;

	[Token(Token = "0x6000CFC")]
	[Address(RVA = "0x1B70AE4", Offset = "0x1B6CAE4", Length = "0x8")]
	public RTCAdminInterface()
	{
	}

	[Token(Token = "0x6000CFD")]
	[Address(RVA = "0x1B70AEC", Offset = "0x1B6CAEC", Length = "0x8")]
	public RTCAdminInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6000CFE")]
	[Address(RVA = "0x1B70AF4", Offset = "0x1B6CAF4", Length = "0xE4")]
	public Result CopyUserTokenByIndex(ref CopyUserTokenByIndexOptions options, out UserToken? outUserToken)
	{
		outUserToken = null;
		return Result.Success;
	}

	[Token(Token = "0x6000CFF")]
	[Address(RVA = "0x1B70BD8", Offset = "0x1B6CBD8", Length = "0xE8")]
	public Result CopyUserTokenByUserId(ref CopyUserTokenByUserIdOptions options, out UserToken? outUserToken)
	{
		outUserToken = null;
		return Result.Success;
	}

	[Token(Token = "0x6000D00")]
	[Address(RVA = "0x1B70CC0", Offset = "0x1B6CCC0", Length = "0x184")]
	public void Kick(ref KickOptions options, object clientData, OnKickCompleteCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000D01")]
	[Address(RVA = "0x1B70E44", Offset = "0x1B6CE44", Length = "0x188")]
	public void QueryJoinRoomToken(ref QueryJoinRoomTokenOptions options, object clientData, OnQueryJoinRoomTokenCompleteCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000D02")]
	[Address(RVA = "0x1B70FCC", Offset = "0x1B6CFCC", Length = "0x180")]
	public void SetParticipantHardMute(ref SetParticipantHardMuteOptions options, object clientData, OnSetParticipantHardMuteCompleteCallback completionDelegate)
	{
	}
}
