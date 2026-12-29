using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Lobby;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000021")]
public class Lobby
{
	[Token(Token = "0x400008D")]
	[FieldOffset(Offset = "0x10")]
	public string Id;

	[Token(Token = "0x400008E")]
	[FieldOffset(Offset = "0x18")]
	public ProductUserId LobbyOwner;

	[Token(Token = "0x400008F")]
	[FieldOffset(Offset = "0x20")]
	public EpicAccountId LobbyOwnerAccountId;

	[Token(Token = "0x4000090")]
	[FieldOffset(Offset = "0x28")]
	public string LobbyOwnerDisplayName;

	[Token(Token = "0x4000091")]
	[FieldOffset(Offset = "0x30")]
	public string BucketId;

	[Token(Token = "0x4000092")]
	[FieldOffset(Offset = "0x38")]
	public uint MaxNumLobbyMembers;

	[Token(Token = "0x4000093")]
	[FieldOffset(Offset = "0x3C")]
	public LobbyPermissionLevel LobbyPermissionLevel;

	[Token(Token = "0x4000094")]
	[FieldOffset(Offset = "0x40")]
	public uint AvailableSlots;

	[Token(Token = "0x4000095")]
	[FieldOffset(Offset = "0x44")]
	public bool AllowInvites;

	[Token(Token = "0x4000096")]
	[FieldOffset(Offset = "0x45")]
	public bool? DisableHostMigration;

	[Token(Token = "0x4000097")]
	[FieldOffset(Offset = "0x47")]
	public bool IsLocalUserDeafened;

	[Token(Token = "0x4000098")]
	[FieldOffset(Offset = "0x48")]
	public string RTCRoomName;

	[Token(Token = "0x4000099")]
	[FieldOffset(Offset = "0x50")]
	public bool RTCRoomConnected;

	[Token(Token = "0x400009A")]
	[FieldOffset(Offset = "0x58")]
	public NotifyEventHandle RTCRoomConnectionChanged;

	[Token(Token = "0x400009B")]
	[FieldOffset(Offset = "0x60")]
	public NotifyEventHandle RTCRoomParticipantUpdate;

	[Token(Token = "0x400009C")]
	[FieldOffset(Offset = "0x68")]
	public NotifyEventHandle RTCRoomParticipantAudioUpdate;

	[Token(Token = "0x400009D")]
	[FieldOffset(Offset = "0x70")]
	public bool PresenceEnabled;

	[Token(Token = "0x400009E")]
	[FieldOffset(Offset = "0x71")]
	public bool RTCRoomEnabled;

	[Token(Token = "0x400009F")]
	[FieldOffset(Offset = "0x78")]
	public List<LobbyAttribute> Attributes;

	[Token(Token = "0x40000A0")]
	[FieldOffset(Offset = "0x80")]
	public List<LobbyMember> Members;

	[Token(Token = "0x40000A1")]
	[FieldOffset(Offset = "0x88")]
	public bool _SearchResult;

	[Token(Token = "0x40000A2")]
	[FieldOffset(Offset = "0x89")]
	public bool _BeingCreated;

	[Token(Token = "0x60000E0")]
	[Address(RVA = "0x1BF6894", Offset = "0x1BF2894", Length = "0x20")]
	public bool IsValid()
	{
		return false;
	}

	[Token(Token = "0x60000E1")]
	[Address(RVA = "0x1BF5CB8", Offset = "0x1BF1CB8", Length = "0x14")]
	public bool IsOwner(ProductUserId userProductId)
	{
		return false;
	}

	[Token(Token = "0x60000E2")]
	[Address(RVA = "0x1BFF508", Offset = "0x1BFB508", Length = "0xEC")]
	public void Clear()
	{
	}

	[Token(Token = "0x60000E3")]
	[Address(RVA = "0x1BFF5F4", Offset = "0x1BFB5F4", Length = "0x2A0")]
	public void InitFromLobbyHandle(string lobbyId)
	{
	}

	[Token(Token = "0x60000E4")]
	[Address(RVA = "0x1BFF894", Offset = "0x1BFB894", Length = "0x9A0")]
	public void InitFromLobbyDetails(LobbyDetails outLobbyDetailsHandle)
	{
	}

	[Token(Token = "0x60000E5")]
	[Address(RVA = "0x1C00508", Offset = "0x1BFC508", Length = "0x17C")]
	public Lobby()
	{
	}
}
