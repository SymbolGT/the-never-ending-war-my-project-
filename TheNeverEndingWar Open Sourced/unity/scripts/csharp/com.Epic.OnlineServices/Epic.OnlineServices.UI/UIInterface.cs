using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x20000AE")]
public sealed class UIInterface : Handle
{
	[Token(Token = "0x4000324")]
	public const int ACKNOWLEDGECORRELATIONID_API_LATEST = 1;

	[Token(Token = "0x4000325")]
	public const int ACKNOWLEDGEEVENTID_API_LATEST = 1;

	[Token(Token = "0x4000326")]
	public const int ADDNOTIFYDISPLAYSETTINGSUPDATED_API_LATEST = 1;

	[Token(Token = "0x4000327")]
	public const int ADDNOTIFYMEMORYMONITOROPTIONS_API_LATEST = 1;

	[Token(Token = "0x4000328")]
	public const int ADDNOTIFYMEMORYMONITOR_API_LATEST = 1;

	[Token(Token = "0x4000329")]
	public const int ADDNOTIFYONSCREENKEYBOARDREQUESTED_API_LATEST = 1;

	[Token(Token = "0x400032A")]
	public const int CONFIGUREONSCREENKEYBOARD_API_LATEST = 1;

	[Token(Token = "0x400032B")]
	public const int EVENTID_INVALID = 0;

	[Token(Token = "0x400032C")]
	public const int GETFRIENDSEXCLUSIVEINPUT_API_LATEST = 1;

	[Token(Token = "0x400032D")]
	public const int GETFRIENDSVISIBLE_API_LATEST = 1;

	[Token(Token = "0x400032E")]
	public const int GETTOGGLEFRIENDSBUTTON_API_LATEST = 1;

	[Token(Token = "0x400032F")]
	public const int GETTOGGLEFRIENDSKEY_API_LATEST = 1;

	[Token(Token = "0x4000330")]
	public const int HIDEFRIENDS_API_LATEST = 1;

	[Token(Token = "0x4000331")]
	public const int ISSOCIALOVERLAYPAUSED_API_LATEST = 1;

	[Token(Token = "0x4000332")]
	public const int PAUSESOCIALOVERLAY_API_LATEST = 1;

	[Token(Token = "0x4000333")]
	public const int PREPRESENT_API_LATEST = 1;

	[Token(Token = "0x4000334")]
	public const int RECT_API_LATEST = 1;

	[Token(Token = "0x4000335")]
	public const int REPORTINPUTSTATE_API_LATEST = 2;

	[Token(Token = "0x4000336")]
	public const int SETDISPLAYPREFERENCE_API_LATEST = 1;

	[Token(Token = "0x4000337")]
	public const int SETTOGGLEFRIENDSBUTTON_API_LATEST = 1;

	[Token(Token = "0x4000338")]
	public const int SETTOGGLEFRIENDSKEY_API_LATEST = 1;

	[Token(Token = "0x4000339")]
	public const int SHOWBLOCKPLAYER_API_LATEST = 1;

	[Token(Token = "0x400033A")]
	public const int SHOWFRIENDS_API_LATEST = 1;

	[Token(Token = "0x400033B")]
	public const int SHOWNATIVEPROFILE_API_LATEST = 1;

	[Token(Token = "0x400033C")]
	public const int SHOWREPORTPLAYER_API_LATEST = 1;

	[Token(Token = "0x6000537")]
	[Address(RVA = "0x1B4E028", Offset = "0x1B4A028", Length = "0x8")]
	public UIInterface()
	{
	}

	[Token(Token = "0x6000538")]
	[Address(RVA = "0x1B4E030", Offset = "0x1B4A030", Length = "0x28")]
	public UIInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6000539")]
	[Address(RVA = "0x1B4E058", Offset = "0x1B4A058", Length = "0xA4")]
	public Result AcknowledgeEventId(ref AcknowledgeEventIdOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x600053A")]
	[Address(RVA = "0x1B4E0FC", Offset = "0x1B4A0FC", Length = "0x17C")]
	public ulong AddNotifyDisplaySettingsUpdated(ref AddNotifyDisplaySettingsUpdatedOptions options, object clientData, OnDisplaySettingsUpdatedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x600053B")]
	[Address(RVA = "0x1B4E278", Offset = "0x1B4A278", Length = "0x17C")]
	public ulong AddNotifyMemoryMonitor(ref AddNotifyMemoryMonitorOptions options, object clientData, OnMemoryMonitorCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x600053C")]
	[Address(RVA = "0x1B4E3F4", Offset = "0x1B4A3F4", Length = "0x17C")]
	public ulong AddNotifyOnScreenKeyboardRequested(ref AddNotifyOnScreenKeyboardRequestedOptions options, object clientData, OnScreenKeyboardRequestedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x600053D")]
	[Address(RVA = "0x1B4E570", Offset = "0x1B4A570", Length = "0x9C")]
	public Result ConfigureOnScreenKeyboard(ref ConfigureOnScreenKeyboardOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x600053E")]
	[Address(RVA = "0x1B4E60C", Offset = "0x1B4A60C", Length = "0xA8")]
	public bool GetFriendsExclusiveInput(ref GetFriendsExclusiveInputOptions options)
	{
		return false;
	}

	[Token(Token = "0x600053F")]
	[Address(RVA = "0x1B4E6B4", Offset = "0x1B4A6B4", Length = "0xA8")]
	public bool GetFriendsVisible(ref GetFriendsVisibleOptions options)
	{
		return false;
	}

	[Token(Token = "0x6000540")]
	[Address(RVA = "0x1B4E75C", Offset = "0x1B4A75C", Length = "0x14")]
	public NotificationLocation GetNotificationLocationPreference()
	{
		return NotificationLocation.TopLeft;
	}

	[Token(Token = "0x6000541")]
	[Address(RVA = "0x1B4E770", Offset = "0x1B4A770", Length = "0x84")]
	public InputStateButtonFlags GetToggleFriendsButton(ref GetToggleFriendsButtonOptions options)
	{
		return InputStateButtonFlags.None;
	}

	[Token(Token = "0x6000542")]
	[Address(RVA = "0x1B4E7F4", Offset = "0x1B4A7F4", Length = "0x84")]
	public KeyCombination GetToggleFriendsKey(ref GetToggleFriendsKeyOptions options)
	{
		return KeyCombination.None;
	}

	[Token(Token = "0x6000543")]
	[Address(RVA = "0x1B4E878", Offset = "0x1B4A878", Length = "0x174")]
	public void HideFriends(ref HideFriendsOptions options, object clientData, OnHideFriendsCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000544")]
	[Address(RVA = "0x1B4E9EC", Offset = "0x1B4A9EC", Length = "0x94")]
	public bool IsSocialOverlayPaused(ref IsSocialOverlayPausedOptions options)
	{
		return false;
	}

	[Token(Token = "0x6000545")]
	[Address(RVA = "0x1B4EA80", Offset = "0x1B4AA80", Length = "0x8C")]
	public bool IsValidButtonCombination(InputStateButtonFlags buttonCombination)
	{
		return false;
	}

	[Token(Token = "0x6000546")]
	[Address(RVA = "0x1B4EB0C", Offset = "0x1B4AB0C", Length = "0x8C")]
	public bool IsValidKeyCombination(KeyCombination keyCombination)
	{
		return false;
	}

	[Token(Token = "0x6000547")]
	[Address(RVA = "0x1B4EB98", Offset = "0x1B4AB98", Length = "0x98")]
	public Result PauseSocialOverlay(ref PauseSocialOverlayOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6000548")]
	[Address(RVA = "0x1B4EC30", Offset = "0x1B4AC30", Length = "0xA4")]
	public Result PrePresent(ref PrePresentOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6000549")]
	[Address(RVA = "0x1B4ECD4", Offset = "0x1B4ACD4", Length = "0x6C")]
	public void RemoveNotifyDisplaySettingsUpdated(ulong id)
	{
	}

	[Token(Token = "0x600054A")]
	[Address(RVA = "0x1B4ED40", Offset = "0x1B4AD40", Length = "0x6C")]
	public void RemoveNotifyMemoryMonitor(ulong id)
	{
	}

	[Token(Token = "0x600054B")]
	[Address(RVA = "0x1B4EDAC", Offset = "0x1B4ADAC", Length = "0x6C")]
	public void RemoveNotifyOnScreenKeyboardRequested(ulong id)
	{
	}

	[Token(Token = "0x600054C")]
	[Address(RVA = "0x1B4EE18", Offset = "0x1B4AE18", Length = "0xA4")]
	public Result ReportInputState(ref ReportInputStateOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x600054D")]
	[Address(RVA = "0x1B4EEBC", Offset = "0x1B4AEBC", Length = "0x98")]
	public Result SetDisplayPreference(ref SetDisplayPreferenceOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x600054E")]
	[Address(RVA = "0x1B4EF54", Offset = "0x1B4AF54", Length = "0x98")]
	public Result SetToggleFriendsButton(ref SetToggleFriendsButtonOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x600054F")]
	[Address(RVA = "0x1B4EFEC", Offset = "0x1B4AFEC", Length = "0x98")]
	public Result SetToggleFriendsKey(ref SetToggleFriendsKeyOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6000550")]
	[Address(RVA = "0x1B4F084", Offset = "0x1B4B084", Length = "0x17C")]
	public void ShowBlockPlayer(ref ShowBlockPlayerOptions options, object clientData, OnShowBlockPlayerCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000551")]
	[Address(RVA = "0x1B4F200", Offset = "0x1B4B200", Length = "0x174")]
	public void ShowFriends(ref ShowFriendsOptions options, object clientData, OnShowFriendsCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000552")]
	[Address(RVA = "0x1B4F374", Offset = "0x1B4B374", Length = "0x17C")]
	public void ShowNativeProfile(ref ShowNativeProfileOptions options, object clientData, OnShowNativeProfileCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000553")]
	[Address(RVA = "0x1B4F4F0", Offset = "0x1B4B4F0", Length = "0x17C")]
	public void ShowReportPlayer(ref ShowReportPlayerOptions options, object clientData, OnShowReportPlayerCallback completionDelegate)
	{
	}
}
