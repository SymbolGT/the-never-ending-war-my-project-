using System;
using Cpp2ILInjected;
using Epic.OnlineServices.RTCAudio;
using Epic.OnlineServices.RTCData;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002F4")]
public sealed class RTCInterface : Handle
{
	[Token(Token = "0x40008A5")]
	public const int ADDNOTIFYDISCONNECTED_API_LATEST = 1;

	[Token(Token = "0x40008A6")]
	public const int ADDNOTIFYPARTICIPANTSTATUSCHANGED_API_LATEST = 1;

	[Token(Token = "0x40008A7")]
	public const int ADDNOTIFYROOMBEFOREJOIN_API_LATEST = 1;

	[Token(Token = "0x40008A8")]
	public const int ADDNOTIFYROOMSTATISTICSUPDATED_API_LATEST = 1;

	[Token(Token = "0x40008A9")]
	public const int BLOCKPARTICIPANT_API_LATEST = 1;

	[Token(Token = "0x40008AA")]
	public const int JOINROOM_API_LATEST = 1;

	[Token(Token = "0x40008AB")]
	public const int LEAVEROOM_API_LATEST = 1;

	[Token(Token = "0x40008AC")]
	public const int OPTION_API_LATEST = 1;

	[Token(Token = "0x40008AD")]
	public const int OPTION_KEY_MAXCHARCOUNT = 256;

	[Token(Token = "0x40008AE")]
	public const int OPTION_VALUE_MAXCHARCOUNT = 256;

	[Token(Token = "0x40008AF")]
	public const int PARTICIPANTMETADATA_API_LATEST = 1;

	[Token(Token = "0x40008B0")]
	public const int PARTICIPANTMETADATA_KEY_MAXCHARCOUNT = 256;

	[Token(Token = "0x40008B1")]
	public const int PARTICIPANTMETADATA_VALUE_MAXCHARCOUNT = 256;

	[Token(Token = "0x40008B2")]
	public const int SETROOMSETTING_API_LATEST = 1;

	[Token(Token = "0x40008B3")]
	public const int SETSETTING_API_LATEST = 1;

	[Token(Token = "0x6000DE8")]
	[Address(RVA = "0x1B74648", Offset = "0x1B70648", Length = "0x8")]
	public RTCInterface()
	{
	}

	[Token(Token = "0x6000DE9")]
	[Address(RVA = "0x1B74650", Offset = "0x1B70650", Length = "0x8")]
	public RTCInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6000DEA")]
	[Address(RVA = "0x1B74658", Offset = "0x1B70658", Length = "0x19C")]
	public ulong AddNotifyDisconnected(ref AddNotifyDisconnectedOptions options, object clientData, OnDisconnectedCallback completionDelegate)
	{
		return 0uL;
	}

	[Token(Token = "0x6000DEB")]
	[Address(RVA = "0x1B747F4", Offset = "0x1B707F4", Length = "0x19C")]
	public ulong AddNotifyParticipantStatusChanged(ref AddNotifyParticipantStatusChangedOptions options, object clientData, OnParticipantStatusChangedCallback completionDelegate)
	{
		return 0uL;
	}

	[Token(Token = "0x6000DEC")]
	[Address(RVA = "0x1B74990", Offset = "0x1B70990", Length = "0x194")]
	public ulong AddNotifyRoomBeforeJoin(ref AddNotifyRoomBeforeJoinOptions options, object clientData, OnRoomBeforeJoinCallback completionDelegate)
	{
		return 0uL;
	}

	[Token(Token = "0x6000DED")]
	[Address(RVA = "0x1B74B24", Offset = "0x1B70B24", Length = "0x19C")]
	public ulong AddNotifyRoomStatisticsUpdated(ref AddNotifyRoomStatisticsUpdatedOptions options, object clientData, OnRoomStatisticsUpdatedCallback completionDelegate)
	{
		return 0uL;
	}

	[Token(Token = "0x6000DEE")]
	[Address(RVA = "0x1B74CC0", Offset = "0x1B70CC0", Length = "0x184")]
	public void BlockParticipant(ref BlockParticipantOptions options, object clientData, OnBlockParticipantCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000DEF")]
	[Address(RVA = "0x1B74E44", Offset = "0x1B70E44", Length = "0xA0")]
	public RTCAudioInterface GetAudioInterface()
	{
		return null;
	}

	[Token(Token = "0x6000DF0")]
	[Address(RVA = "0x1B74EE4", Offset = "0x1B70EE4", Length = "0xA0")]
	public RTCDataInterface GetDataInterface()
	{
		return null;
	}

	[Token(Token = "0x6000DF1")]
	[Address(RVA = "0x1B74F84", Offset = "0x1B70F84", Length = "0x184")]
	public void JoinRoom(ref JoinRoomOptions options, object clientData, OnJoinRoomCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000DF2")]
	[Address(RVA = "0x1B75108", Offset = "0x1B71108", Length = "0x184")]
	public void LeaveRoom(ref LeaveRoomOptions options, object clientData, OnLeaveRoomCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000DF3")]
	[Address(RVA = "0x1B7528C", Offset = "0x1B7128C", Length = "0x74")]
	public void RemoveNotifyDisconnected(ulong notificationId)
	{
	}

	[Token(Token = "0x6000DF4")]
	[Address(RVA = "0x1B75300", Offset = "0x1B71300", Length = "0x74")]
	public void RemoveNotifyParticipantStatusChanged(ulong notificationId)
	{
	}

	[Token(Token = "0x6000DF5")]
	[Address(RVA = "0x1B75374", Offset = "0x1B71374", Length = "0x74")]
	public void RemoveNotifyRoomBeforeJoin(ulong notificationId)
	{
	}

	[Token(Token = "0x6000DF6")]
	[Address(RVA = "0x1B753E8", Offset = "0x1B713E8", Length = "0x74")]
	public void RemoveNotifyRoomStatisticsUpdated(ulong notificationId)
	{
	}

	[Token(Token = "0x6000DF7")]
	[Address(RVA = "0x1B7545C", Offset = "0x1B7145C", Length = "0xA4")]
	public Result SetRoomSetting(ref SetRoomSettingOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6000DF8")]
	[Address(RVA = "0x1B755AC", Offset = "0x1B715AC", Length = "0xA0")]
	public Result SetSetting(ref SetSettingOptions options)
	{
		return Result.Success;
	}
}
