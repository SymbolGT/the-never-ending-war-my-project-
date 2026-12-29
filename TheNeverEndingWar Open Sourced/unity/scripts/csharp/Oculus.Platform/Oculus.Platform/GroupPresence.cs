using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x20000A5")]
public static class GroupPresence
{
	[Token(Token = "0x6000223")]
	[Address(RVA = "0x2F74668", Offset = "0x2F70668", Length = "0x208")]
	public static Request Clear()
	{
		return null;
	}

	[Token(Token = "0x6000224")]
	[Address(RVA = "0x2F74870", Offset = "0x2F70870", Length = "0x260")]
	public static Request<UserList> GetInvitableUsers(InviteOptions options)
	{
		return null;
	}

	[Token(Token = "0x6000225")]
	[Address(RVA = "0x2F74AD0", Offset = "0x2F70AD0", Length = "0x21C")]
	public static Request<ApplicationInviteList> GetSentInvites()
	{
		return null;
	}

	[Token(Token = "0x6000226")]
	[Address(RVA = "0x2F74CEC", Offset = "0x2F70CEC", Length = "0x260")]
	public static Request<InvitePanelResultInfo> LaunchInvitePanel(InviteOptions options)
	{
		return null;
	}

	[Token(Token = "0x6000227")]
	[Address(RVA = "0x2F74F4C", Offset = "0x2F70F4C", Length = "0x24C")]
	public static Request LaunchMultiplayerErrorDialog(MultiplayerErrorOptions options)
	{
		return null;
	}

	[Token(Token = "0x6000228")]
	[Address(RVA = "0x2F75198", Offset = "0x2F71198", Length = "0x2C0")]
	public static Request<RejoinDialogResult> LaunchRejoinDialog(string lobby_session_id, string match_session_id, string destination_api_name)
	{
		return null;
	}

	[Token(Token = "0x6000229")]
	[Address(RVA = "0x2F75458", Offset = "0x2F71458", Length = "0x24C")]
	public static Request LaunchRosterPanel(RosterOptions options)
	{
		return null;
	}

	[Token(Token = "0x600022A")]
	[Address(RVA = "0x2F756A4", Offset = "0x2F716A4", Length = "0x320")]
	public static Request<SendInvitesResult> SendInvites(ulong[] userIds)
	{
		return null;
	}

	[Token(Token = "0x600022B")]
	[Address(RVA = "0x2F759C4", Offset = "0x2F719C4", Length = "0x24C")]
	public static Request Set(GroupPresenceOptions groupPresenceOptions)
	{
		return null;
	}

	[Token(Token = "0x600022C")]
	[Address(RVA = "0x2F75C10", Offset = "0x2F71C10", Length = "0x24C")]
	public static Request SetDeeplinkMessageOverride(string deeplinkMessage)
	{
		return null;
	}

	[Token(Token = "0x600022D")]
	[Address(RVA = "0x2F75E5C", Offset = "0x2F71E5C", Length = "0x24C")]
	public static Request SetDestination(string api_name)
	{
		return null;
	}

	[Token(Token = "0x600022E")]
	[Address(RVA = "0x2F760A8", Offset = "0x2F720A8", Length = "0x268")]
	public static Request SetIsJoinable(bool is_joinable)
	{
		return null;
	}

	[Token(Token = "0x600022F")]
	[Address(RVA = "0x2F76310", Offset = "0x2F72310", Length = "0x24C")]
	public static Request SetLobbySession(string id)
	{
		return null;
	}

	[Token(Token = "0x6000230")]
	[Address(RVA = "0x2F7655C", Offset = "0x2F7255C", Length = "0x24C")]
	public static Request SetMatchSession(string id)
	{
		return null;
	}

	[Token(Token = "0x6000231")]
	[Address(RVA = "0x2F767A8", Offset = "0x2F727A8", Length = "0x1D0")]
	public static void SetInvitationsSentNotificationCallback(Message<LaunchInvitePanelFlowResult>.Callback callback)
	{
	}

	[Token(Token = "0x6000232")]
	[Address(RVA = "0x2F76978", Offset = "0x2F72978", Length = "0x1D0")]
	public static void SetJoinIntentReceivedNotificationCallback(Message<GroupPresenceJoinIntent>.Callback callback)
	{
	}

	[Token(Token = "0x6000233")]
	[Address(RVA = "0x2F76B48", Offset = "0x2F72B48", Length = "0x1D0")]
	public static void SetLeaveIntentReceivedNotificationCallback(Message<GroupPresenceLeaveIntent>.Callback callback)
	{
	}

	[Token(Token = "0x6000234")]
	[Address(RVA = "0x2F76D18", Offset = "0x2F72D18", Length = "0x21C")]
	public static Request<DestinationList> GetDestinations()
	{
		return null;
	}

	[Token(Token = "0x6000235")]
	[Address(RVA = "0x2F76F34", Offset = "0x2F72F34", Length = "0x224")]
	public static Request<ApplicationInviteList> GetNextApplicationInviteListPage(ApplicationInviteList list)
	{
		return null;
	}

	[Token(Token = "0x6000236")]
	[Address(RVA = "0x2F77158", Offset = "0x2F73158", Length = "0x224")]
	public static Request<DestinationList> GetNextDestinationListPage(DestinationList list)
	{
		return null;
	}

	[Token(Token = "0x6000237")]
	[Address(RVA = "0x2F7737C", Offset = "0x2F7337C", Length = "0x224")]
	public static Request<ApplicationInviteList> GetPreviousApplicationInviteListPage(ApplicationInviteList list)
	{
		return null;
	}

	[Token(Token = "0x6000238")]
	[Address(RVA = "0x2F775A0", Offset = "0x2F735A0", Length = "0x224")]
	public static Request<DestinationList> GetPreviousDestinationListPage(DestinationList list)
	{
		return null;
	}
}
