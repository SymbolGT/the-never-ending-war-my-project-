using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Lobby;
using Epic.OnlineServices.RTC;
using Epic.OnlineServices.RTCAudio;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000027")]
public class EOSLobbyManager : IEOSSubManager
{
	[Token(Token = "0x2000028")]
	public delegate void OnLobbyCallback(Result result);

	[Token(Token = "0x2000029")]
	public delegate void OnLobbySearchCallback(Result result);

	[Token(Token = "0x200002A")]
	public delegate void OnMemberUpdateCallback(string LobbyId, ProductUserId MemberId);

	[Token(Token = "0x200002B")]
	public class LobbyChangeEventArgs
	{
		[Token(Token = "0x17000005")]
		[field: Token(Token = "0x40000D4")]
		[field: FieldOffset(Offset = "0x10")]
		public string LobbyId
		{
			[Token(Token = "0x600014F")]
			[Address(RVA = "0x1C0C128", Offset = "0x1C08128", Length = "0x8")]
			get;
		}

		[Token(Token = "0x17000006")]
		[field: Token(Token = "0x40000D5")]
		[field: FieldOffset(Offset = "0x18")]
		public LobbyChangeType LobbyChangeType
		{
			[Token(Token = "0x6000150")]
			[Address(RVA = "0x1C0C130", Offset = "0x1C08130", Length = "0x8")]
			get;
		}

		[Token(Token = "0x6000151")]
		[Address(RVA = "0x1C0C138", Offset = "0x1C08138", Length = "0x3C")]
		public LobbyChangeEventArgs(string lobbyId, LobbyChangeType changeType)
		{
		}
	}

	[Token(Token = "0x200002C")]
	public delegate void LobbyChangeEventHandler(object sender, LobbyChangeEventArgs e);

	[Token(Token = "0x40000BD")]
	[FieldOffset(Offset = "0x10")]
	private Lobby CurrentLobby;

	[Token(Token = "0x40000BE")]
	[FieldOffset(Offset = "0x18")]
	private LobbyJoinRequest ActiveJoin;

	[Token(Token = "0x40000BF")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<ProductUserId, LobbyInvite> Invites;

	[Token(Token = "0x40000C0")]
	[FieldOffset(Offset = "0x28")]
	private LobbyInvite CurrentInvite;

	[Token(Token = "0x40000C1")]
	[FieldOffset(Offset = "0x30")]
	private LobbySearch CurrentSearch;

	[Token(Token = "0x40000C2")]
	[FieldOffset(Offset = "0x38")]
	private Dictionary<Lobby, LobbyDetails> SearchResults;

	[Token(Token = "0x40000C3")]
	[FieldOffset(Offset = "0x40")]
	private NotifyEventHandle LobbyUpdateNotification;

	[Token(Token = "0x40000C4")]
	[FieldOffset(Offset = "0x48")]
	private NotifyEventHandle LobbyMemberUpdateNotification;

	[Token(Token = "0x40000C5")]
	[FieldOffset(Offset = "0x50")]
	private NotifyEventHandle LobbyMemberStatusNotification;

	[Token(Token = "0x40000C6")]
	[FieldOffset(Offset = "0x58")]
	private NotifyEventHandle LobbyInviteNotification;

	[Token(Token = "0x40000C7")]
	[FieldOffset(Offset = "0x60")]
	private NotifyEventHandle LobbyInviteAcceptedNotification;

	[Token(Token = "0x40000C8")]
	[FieldOffset(Offset = "0x68")]
	private NotifyEventHandle JoinLobbyAcceptedNotification;

	[Token(Token = "0x40000C9")]
	[FieldOffset(Offset = "0x70")]
	private NotifyEventHandle LeaveLobbyRequestedNotification;

	[Token(Token = "0x40000CA")]
	private const ulong EOS_INVALID_NOTIFICATIONID = 0uL;

	[Token(Token = "0x40000CB")]
	[FieldOffset(Offset = "0x78")]
	public bool _Dirty;

	[Token(Token = "0x40000CC")]
	[FieldOffset(Offset = "0x80")]
	private OnLobbySearchCallback LobbySearchCallback;

	[Token(Token = "0x40000CD")]
	[FieldOffset(Offset = "0x88")]
	private List<OnMemberUpdateCallback> MemberUpdateCallbacks;

	[Token(Token = "0x40000CE")]
	public const string ATTRIBUTE_KEY_LEVEL = "LEVEL";

	[Token(Token = "0x40000CF")]
	public const string ATTRIBUTE_KEY_BUCKET = "bucket";

	[CompilerGenerated]
	[Token(Token = "0x40000D0")]
	[FieldOffset(Offset = "0x90")]
	private LobbyChangeEventHandler m_LobbyChanged;

	[Token(Token = "0x40000D1")]
	[FieldOffset(Offset = "0x98")]
	private List<Action> LobbyUpdateCallbacks;

	[Token(Token = "0x40000D2")]
	[FieldOffset(Offset = "0xA0")]
	private EOSUserInfoManager UserInfoManager;

	[Token(Token = "0x40000D3")]
	[FieldOffset(Offset = "0xA8")]
	public LocalRTCOptions? customLocalRTCOptions;

	[Token(Token = "0x14000003")]
	public event LobbyChangeEventHandler LobbyChanged
	{
		[CompilerGenerated]
		[Token(Token = "0x60000F4")]
		[Address(RVA = "0x1BF4910", Offset = "0x1BF0910", Length = "0xB0")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x60000F5")]
		[Address(RVA = "0x1C00D08", Offset = "0x1BFCD08", Length = "0xB0")]
		remove
		{
		}
	}

	[Token(Token = "0x60000F6")]
	[Address(RVA = "0x1C00DB8", Offset = "0x1BFCDB8", Length = "0x28")]
	protected virtual void OnLobbyChanged(LobbyChangeEventArgs args)
	{
	}

	[Token(Token = "0x60000F7")]
	[Address(RVA = "0x1C00DE0", Offset = "0x1BFCDE0", Length = "0x2AC")]
	public EOSLobbyManager()
	{
	}

	[Token(Token = "0x60000F8")]
	[Address(RVA = "0x1C0108C", Offset = "0x1BFD08C", Length = "0x8")]
	public Lobby GetCurrentLobby()
	{
		return null;
	}

	[Token(Token = "0x60000F9")]
	[Address(RVA = "0x1C01094", Offset = "0x1BFD094", Length = "0x8")]
	public Dictionary<ProductUserId, LobbyInvite> GetInvites()
	{
		return null;
	}

	[Token(Token = "0x60000FA")]
	[Address(RVA = "0x1C0109C", Offset = "0x1BFD09C", Length = "0x8")]
	public LobbyInvite GetCurrentInvite()
	{
		return null;
	}

	[Token(Token = "0x60000FB")]
	[Address(RVA = "0x1C010A4", Offset = "0x1BFD0A4", Length = "0x8")]
	public LobbySearch GetCurrentSearch()
	{
		return null;
	}

	[Token(Token = "0x60000FC")]
	[Address(RVA = "0x1C010AC", Offset = "0x1BFD0AC", Length = "0x8")]
	public Dictionary<Lobby, LobbyDetails> GetSearchResults()
	{
		return null;
	}

	[Token(Token = "0x60000FD")]
	[Address(RVA = "0x1C010B4", Offset = "0x1BFD0B4", Length = "0x20")]
	private bool IsLobbyNotificationValid(NotifyEventHandle handle)
	{
		return false;
	}

	[Token(Token = "0x60000FE")]
	[Address(RVA = "0x1C010D4", Offset = "0x1BFD0D4", Length = "0x30")]
	private ulong AddNotifyLobbyUpdateReceived(LobbyInterface lobbyInterface, OnLobbyUpdateReceivedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x60000FF")]
	[Address(RVA = "0x1C01104", Offset = "0x1BFD104", Length = "0x30")]
	private ulong AddNotifyLobbyMemberUpdateReceived(LobbyInterface lobbyInterface, OnLobbyMemberUpdateReceivedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6000100")]
	[Address(RVA = "0x1C01134", Offset = "0x1BFD134", Length = "0x30")]
	private ulong AddNotifyLobbyMemberStatusReceived(LobbyInterface lobbyInterface, OnLobbyMemberStatusReceivedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6000101")]
	[Address(RVA = "0x1C01164", Offset = "0x1BFD164", Length = "0x30")]
	private ulong AddNotifyLeaveLobbyRequested(LobbyInterface lobbyInterface, OnLeaveLobbyRequestedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6000102")]
	[Address(RVA = "0x1C01194", Offset = "0x1BFD194", Length = "0x540")]
	private void SubscribeToLobbyUpdates()
	{
	}

	[Token(Token = "0x6000103")]
	[Address(RVA = "0x1C016D4", Offset = "0x1BFD6D4", Length = "0x50")]
	private void UnsubscribeFromLobbyUpdates()
	{
	}

	[Token(Token = "0x6000104")]
	[Address(RVA = "0x1C01724", Offset = "0x1BFD724", Length = "0x484")]
	private void SubscribeToLobbyInvites()
	{
	}

	[Token(Token = "0x6000105")]
	[Address(RVA = "0x1C01BA8", Offset = "0x1BFDBA8", Length = "0x40")]
	private void UnsubscribeFromLobbyInvites()
	{
	}

	[Token(Token = "0x6000106")]
	[Address(RVA = "0x1C01BE8", Offset = "0x1BFDBE8", Length = "0x2C0")]
	private string GetRTCRoomName()
	{
		return null;
	}

	[Token(Token = "0x6000107")]
	[Address(RVA = "0x1C01EA8", Offset = "0x1BFDEA8", Length = "0x8C")]
	private void UnsubscribeFromRTCEvents()
	{
	}

	[Token(Token = "0x6000108")]
	[Address(RVA = "0x1C01F34", Offset = "0x1BFDF34", Length = "0x900")]
	private void SubscribeToRTCEvents()
	{
	}

	[Token(Token = "0x6000109")]
	[Address(RVA = "0x1C02834", Offset = "0x1BFE834", Length = "0x43C")]
	private void OnRTCRoomConnectionChangedReceived(ref RTCRoomConnectionChangedCallbackInfo data)
	{
	}

	[Token(Token = "0x600010A")]
	[Address(RVA = "0x1C02C70", Offset = "0x1BFEC70", Length = "0x454")]
	private void OnRTCRoomParticipantStatusChanged(ref ParticipantStatusChangedCallbackInfo data)
	{
	}

	[Token(Token = "0x600010B")]
	[Address(RVA = "0x1C030C4", Offset = "0x1BFF0C4", Length = "0x2A8")]
	private void OnRTCRoomParticipantAudioUpdateRecieved(ref ParticipantUpdatedCallbackInfo data)
	{
	}

	[Token(Token = "0x600010C")]
	[Address(RVA = "0x1C0336C", Offset = "0x1BFF36C", Length = "0x13C")]
	public void OnLoggedIn()
	{
	}

	[Token(Token = "0x600010D")]
	[Address(RVA = "0x1C034A8", Offset = "0x1BFF4A8", Length = "0x124")]
	public void OnLoggedOut()
	{
	}

	[Token(Token = "0x600010E")]
	[Address(RVA = "0x1C035CC", Offset = "0x1BFF5CC", Length = "0x3BC")]
	public void CreateLobby(Lobby lobbyProperties, OnLobbyCallback CreateLobbyCompleted)
	{
	}

	[Token(Token = "0x600010F")]
	[Address(RVA = "0x1C03988", Offset = "0x1BFF988", Length = "0x8FC")]
	public void ModifyLobby(Lobby lobbyUpdates, OnLobbyCallback ModififyLobbyCompleted)
	{
	}

	[Token(Token = "0x6000110")]
	[Address(RVA = "0x1BF5F44", Offset = "0x1BF1F44", Length = "0x380")]
	public void LeaveLobby(OnLobbyCallback LeaveLobbyCompleted)
	{
	}

	[Token(Token = "0x6000111")]
	[Address(RVA = "0x1C04284", Offset = "0x1C00284", Length = "0x258")]
	public void SendInvite(ProductUserId targetUserId)
	{
	}

	[Token(Token = "0x6000112")]
	[Address(RVA = "0x1BF5004", Offset = "0x1BF1004", Length = "0x480")]
	public void SetMemberAttribute(LobbyAttribute memberAttribute)
	{
	}

	[Token(Token = "0x6000113")]
	[Address(RVA = "0x1C044DC", Offset = "0x1C004DC", Length = "0x164")]
	private void OnSendInviteCompleted(ref SendInviteCallbackInfo data)
	{
	}

	[Token(Token = "0x6000114")]
	[Address(RVA = "0x1C04640", Offset = "0x1C00640", Length = "0x280")]
	private void OnCreateLobbyCompleted(ref CreateLobbyCallbackInfo createLobbyCallbackInfo)
	{
	}

	[Token(Token = "0x6000115")]
	[Address(RVA = "0x1C048C0", Offset = "0x1C008C0", Length = "0xB0")]
	private void OnCurrentLobbyChanged(LobbyChangeType lobbyChangedEvent)
	{
	}

	[Token(Token = "0x6000116")]
	[Address(RVA = "0x1C04AA8", Offset = "0x1C00AA8", Length = "0x204")]
	private void OnUpdateLobbyCallBack(ref UpdateLobbyCallbackInfo data)
	{
	}

	[Token(Token = "0x6000117")]
	[Address(RVA = "0x1C04CAC", Offset = "0x1C00CAC", Length = "0x168")]
	private void OnLobbyUpdated(string lobbyId, OnLobbyCallback LobbyUpdateCompleted)
	{
	}

	[Token(Token = "0x6000118")]
	[Address(RVA = "0x1C04E14", Offset = "0x1C00E14", Length = "0xBC")]
	private void OnLobbyUpdateReceived(ref LobbyUpdateReceivedCallbackInfo data)
	{
	}

	[Token(Token = "0x6000119")]
	[Address(RVA = "0x1C04ED0", Offset = "0x1C00ED0", Length = "0x308")]
	public void DestroyCurrentLobby(ref OnLobbyCallback DestroyCurrentLobbyCompleted)
	{
	}

	[Token(Token = "0x600011A")]
	[Address(RVA = "0x1C051D8", Offset = "0x1C011D8", Length = "0x200")]
	private void OnDestroyLobbyCompleted(ref DestroyLobbyCallbackInfo data)
	{
	}

	[Token(Token = "0x600011B")]
	[Address(RVA = "0x1C053D8", Offset = "0x1C013D8", Length = "0x490")]
	public void EnablePressToTalk(ProductUserId targetUserId, OnLobbyCallback EnablePressToTalkCompleted)
	{
	}

	[Token(Token = "0x600011C")]
	[Address(RVA = "0x1C05868", Offset = "0x1C01868", Length = "0x470")]
	public void PressToTalk(KeyCode PTTKeyCode, OnLobbyCallback TogglePressToTalkCompleted)
	{
	}

	[Token(Token = "0x600011D")]
	[Address(RVA = "0x1C05CD8", Offset = "0x1C01CD8", Length = "0x15C")]
	public void ToggleMute(ProductUserId targetUserId, OnLobbyCallback ToggleMuteCompleted)
	{
	}

	[Token(Token = "0x600011E")]
	[Address(RVA = "0x1C05E34", Offset = "0x1C01E34", Length = "0x540")]
	public void SetMemberMuteStatus(bool shouldUserBeMuted, ProductUserId targetProductUserId, OnLobbyCallback MuteMemberCompleted)
	{
	}

	[Token(Token = "0x600011F")]
	[Address(RVA = "0x1C06374", Offset = "0x1C02374", Length = "0x2C0")]
	public void SetLocalMemberMute(bool shouldSelfBeMuted, OnLobbyCallback MuteLocalMemberCompleted)
	{
	}

	[Token(Token = "0x6000120")]
	[Address(RVA = "0x1C06634", Offset = "0x1C02634", Length = "0x2B8")]
	public void SetLocalMemberDeafen(bool shouldBeDefeaned, OnLobbyCallback DeafenCompleted)
	{
	}

	[Token(Token = "0x6000121")]
	[Address(RVA = "0x1C068EC", Offset = "0x1C028EC", Length = "0x70C")]
	private void OnRTCRoomUpdateSendingCompleted(ref UpdateSendingCallbackInfo data)
	{
	}

	[Token(Token = "0x6000122")]
	[Address(RVA = "0x1C06FF8", Offset = "0x1C02FF8", Length = "0x884")]
	private void OnRTCRoomUpdateReceivingCompleted(ref UpdateReceivingCallbackInfo data)
	{
	}

	[Token(Token = "0x6000123")]
	[Address(RVA = "0x1C0787C", Offset = "0x1C0387C", Length = "0x1DC")]
	public void UpdateBlockStatusForRTCParticipant(ProductUserId targetUserId, bool status, OnLobbyCallback blockRTCParticipantComplete)
	{
	}

	[Token(Token = "0x6000124")]
	[Address(RVA = "0x1C07A58", Offset = "0x1C03A58", Length = "0x744")]
	private void OnRTCBlockParticipantCompleted(ref BlockParticipantCallbackInfo data)
	{
	}

	[Token(Token = "0x6000125")]
	[Address(RVA = "0x1BF5CCC", Offset = "0x1BF1CCC", Length = "0x278")]
	public void KickMember(ProductUserId productUserId, OnLobbyCallback KickMemberCompleted)
	{
	}

	[Token(Token = "0x6000126")]
	[Address(RVA = "0x1C0819C", Offset = "0x1C0419C", Length = "0x1D8")]
	private void OnKickMemberCompleted(ref KickMemberCallbackInfo data)
	{
	}

	[Token(Token = "0x6000127")]
	[Address(RVA = "0x1C08374", Offset = "0x1C04374", Length = "0x154")]
	private void OnKickedFromLobby(string lobbyId)
	{
	}

	[Token(Token = "0x6000128")]
	[Address(RVA = "0x1C084C8", Offset = "0x1C044C8", Length = "0x274")]
	public void PromoteMember(ProductUserId productUserId, OnLobbyCallback PromoteMemberCompleted)
	{
	}

	[Token(Token = "0x6000129")]
	[Address(RVA = "0x1C0873C", Offset = "0x1C0473C", Length = "0x1D8")]
	private void OnPromoteMemberCompleted(ref PromoteMemberCallbackInfo data)
	{
	}

	[Token(Token = "0x600012A")]
	[Address(RVA = "0x1C08914", Offset = "0x1C04914", Length = "0x78")]
	private void OnLeaveLobbyRequested(ref LeaveLobbyRequestedCallbackInfo data)
	{
	}

	[Token(Token = "0x600012B")]
	[Address(RVA = "0x1C0898C", Offset = "0x1C0498C", Length = "0x1D8")]
	private void OnMemberStatusReceived(ref LobbyMemberStatusReceivedCallbackInfo data)
	{
	}

	[Token(Token = "0x600012C")]
	[Address(RVA = "0x1C08B64", Offset = "0x1C04B64", Length = "0x1D0")]
	private void OnMemberUpdateReceived(ref LobbyMemberUpdateReceivedCallbackInfo data)
	{
	}

	[Token(Token = "0x600012D")]
	[Address(RVA = "0x1BF4A74", Offset = "0x1BF0A74", Length = "0xB4")]
	public void AddNotifyMemberUpdateReceived(OnMemberUpdateCallback Callback)
	{
	}

	[Token(Token = "0x600012E")]
	[Address(RVA = "0x1C08D34", Offset = "0x1C04D34", Length = "0x58")]
	public void RemoveNotifyMemberUpdate(OnMemberUpdateCallback Callback)
	{
	}

	[Token(Token = "0x600012F")]
	[Address(RVA = "0x1BF49C0", Offset = "0x1BF09C0", Length = "0xB4")]
	public void AddNotifyLobbyUpdate(Action Callback)
	{
	}

	[Token(Token = "0x6000130")]
	[Address(RVA = "0x1C08D8C", Offset = "0x1C04D8C", Length = "0x58")]
	public void RemoveNotifyLobbyUpdate(Action Callback)
	{
	}

	[Token(Token = "0x6000131")]
	[Address(RVA = "0x1C08DE4", Offset = "0x1C04DE4", Length = "0x498")]
	public void SearchByLobbyId(string lobbyId, OnLobbySearchCallback SearchCompleted)
	{
	}

	[Token(Token = "0x6000132")]
	[Address(RVA = "0x1C0927C", Offset = "0x1C0527C", Length = "0x5A4")]
	public void SearchByAttribute(string attributeKey, string attributeValue, OnLobbySearchCallback SearchCompleted)
	{
	}

	[Token(Token = "0x6000133")]
	[Address(RVA = "0x1C09820", Offset = "0x1C05820", Length = "0x490")]
	private void OnLobbySearchCompleted(ref LobbySearchFindCallbackInfo data)
	{
	}

	[Token(Token = "0x6000134")]
	[Address(RVA = "0x1C09CB0", Offset = "0x1C05CB0", Length = "0xC")]
	private void OnLobbyJoinFailed(string lobbyId)
	{
	}

	[Token(Token = "0x6000135")]
	[Address(RVA = "0x1C09D94", Offset = "0x1C05D94", Length = "0x33C")]
	private void OnLobbyInvite(string inviteId, ProductUserId senderUserId)
	{
	}

	[Token(Token = "0x6000136")]
	[Address(RVA = "0x1C0A0D0", Offset = "0x1C060D0", Length = "0x21C")]
	private void OnJoinLobbyAccepted(ref JoinLobbyAcceptedCallbackInfo data)
	{
	}

	[Token(Token = "0x6000137")]
	[Address(RVA = "0x1C0A614", Offset = "0x1C06614", Length = "0x214")]
	private void OnLobbyInviteReceived(ref LobbyInviteReceivedCallbackInfo data)
	{
	}

	[Token(Token = "0x6000138")]
	[Address(RVA = "0x1C0A828", Offset = "0x1C06828", Length = "0x220")]
	private void OnLobbyInviteAccepted(ref LobbyInviteAcceptedCallbackInfo data)
	{
	}

	[Token(Token = "0x6000139")]
	[Address(RVA = "0x1C09CBC", Offset = "0x1C05CBC", Length = "0xD8")]
	private void PopLobbyInvite()
	{
	}

	[Token(Token = "0x600013A")]
	[Address(RVA = "0x1C0AA48", Offset = "0x1C06A48", Length = "0xB8")]
	private void HackWorkaroundRTCInitIssues()
	{
	}

	[Token(Token = "0x600013B")]
	[Address(RVA = "0x1C04970", Offset = "0x1C00970", Length = "0x138")]
	private void AddLocalUserAttributes()
	{
	}

	[Token(Token = "0x600013C")]
	[Address(RVA = "0x1C0A2EC", Offset = "0x1C062EC", Length = "0x328")]
	public void JoinLobby(string lobbyId, LobbyDetails lobbyDetails, bool presenceEnabled, OnLobbyCallback JoinLobbyCompleted)
	{
	}

	[Token(Token = "0x600013D")]
	[Address(RVA = "0x1C0AB00", Offset = "0x1C06B00", Length = "0x30C")]
	private void OnJoinLobbyCompleted(ref JoinLobbyCallbackInfo data)
	{
	}

	[Token(Token = "0x600013E")]
	[Address(RVA = "0x1C0AE0C", Offset = "0x1C06E0C", Length = "0x234")]
	private void OnLeaveLobbyCompleted(ref LeaveLobbyCallbackInfo data)
	{
	}

	[Token(Token = "0x600013F")]
	[Address(RVA = "0x1C0B040", Offset = "0x1C07040", Length = "0x200")]
	public void DeclineLobbyInvite()
	{
	}

	[Token(Token = "0x6000140")]
	[Address(RVA = "0x1C0B240", Offset = "0x1C07240", Length = "0x17C")]
	private void OnDeclineInviteCompleted(ref RejectInviteCallbackInfo data)
	{
	}

	[Token(Token = "0x6000141")]
	[Address(RVA = "0x1C0B3BC", Offset = "0x1C073BC", Length = "0x10C")]
	public void AcceptCurrentLobbyInvite(bool enablePresence, OnLobbyCallback AcceptLobbyInviteCompleted)
	{
	}

	[Token(Token = "0x6000142")]
	[Address(RVA = "0x1C0B4C8", Offset = "0x1C074C8", Length = "0x108")]
	public void AcceptLobbyInvite(LobbyInvite lobbyInvite, bool enablePresence, OnLobbyCallback AcceptLobbyInviteCompleted)
	{
	}
}
