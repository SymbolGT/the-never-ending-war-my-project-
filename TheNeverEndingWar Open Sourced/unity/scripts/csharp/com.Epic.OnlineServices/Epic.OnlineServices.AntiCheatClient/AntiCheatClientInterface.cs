using System;
using Cpp2ILInjected;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200075B")]
public sealed class AntiCheatClientInterface : Handle
{
	[Token(Token = "0x400142C")]
	public const int ADDEXTERNALINTEGRITYCATALOG_API_LATEST = 1;

	[Token(Token = "0x400142D")]
	public const int ADDNOTIFYCLIENTINTEGRITYVIOLATED_API_LATEST = 1;

	[Token(Token = "0x400142E")]
	public const int ADDNOTIFYMESSAGETOPEER_API_LATEST = 1;

	[Token(Token = "0x400142F")]
	public const int ADDNOTIFYMESSAGETOSERVER_API_LATEST = 1;

	[Token(Token = "0x4001430")]
	public const int ADDNOTIFYPEERACTIONREQUIRED_API_LATEST = 1;

	[Token(Token = "0x4001431")]
	public const int ADDNOTIFYPEERAUTHSTATUSCHANGED_API_LATEST = 1;

	[Token(Token = "0x4001432")]
	public const int BEGINSESSION_API_LATEST = 3;

	[Token(Token = "0x4001433")]
	public const int ENDSESSION_API_LATEST = 1;

	[Token(Token = "0x4001434")]
	public const int GETMODULEBUILDID_API_LATEST = 1;

	[Token(Token = "0x4001435")]
	public const int GETPERSISTENTSETTING_API_LATEST = 1;

	[Token(Token = "0x4001436")]
	public const int GETPROTECTMESSAGEOUTPUTLENGTH_API_LATEST = 1;

	[Token(Token = "0x4001437")]
	public const int GETSYSTEMCONFIG_API_LATEST = 1;

	[Token(Token = "0x4001438")]
	public const int GETSYSTEMREQUIREMENTSTATUS_API_LATEST = 1;

	[Token(Token = "0x4001439")]
	public const int ONMESSAGETOPEERCALLBACK_MAX_MESSAGE_SIZE = 512;

	[Token(Token = "0x400143A")]
	public const int ONMESSAGETOSERVERCALLBACK_MAX_MESSAGE_SIZE = 512;

	[Token(Token = "0x400143B")]
	public static readonly IntPtr PEER_SELF;

	[Token(Token = "0x400143C")]
	public const int PERSISTENTSETTING_MAX_VALUE_LENGTH = 256;

	[Token(Token = "0x400143D")]
	public const int POLLSTATUS_API_LATEST = 1;

	[Token(Token = "0x400143E")]
	public const int PROTECTMESSAGE_API_LATEST = 1;

	[Token(Token = "0x400143F")]
	public const int RECEIVEMESSAGEFROMPEER_API_LATEST = 1;

	[Token(Token = "0x4001440")]
	public const int RECEIVEMESSAGEFROMSERVER_API_LATEST = 1;

	[Token(Token = "0x4001441")]
	public const int REGISTERPEER_API_LATEST = 3;

	[Token(Token = "0x4001442")]
	public const int REGISTERPEER_MAX_AUTHENTICATIONTIMEOUT = 120;

	[Token(Token = "0x4001443")]
	public const int REGISTERPEER_MIN_AUTHENTICATIONTIMEOUT = 40;

	[Token(Token = "0x4001444")]
	public const int RESERVED02_API_LATEST = 1;

	[Token(Token = "0x4001445")]
	public const int SETPERSISTENTSETTING_API_LATEST = 1;

	[Token(Token = "0x4001446")]
	public const int UNPROTECTMESSAGE_API_LATEST = 1;

	[Token(Token = "0x4001447")]
	public const int UNREGISTERPEER_API_LATEST = 1;

	[Token(Token = "0x6001E92")]
	[Address(RVA = "0x1BBB904", Offset = "0x1BB7904", Length = "0x8")]
	public AntiCheatClientInterface()
	{
	}

	[Token(Token = "0x6001E93")]
	[Address(RVA = "0x1BBB90C", Offset = "0x1BB790C", Length = "0x8")]
	public AntiCheatClientInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6001E94")]
	[Address(RVA = "0x1BBB914", Offset = "0x1BB7914", Length = "0x9C")]
	public Result AddExternalIntegrityCatalog(ref AddExternalIntegrityCatalogOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001E95")]
	[Address(RVA = "0x1BBB9B0", Offset = "0x1BB79B0", Length = "0x188")]
	public ulong AddNotifyClientIntegrityViolated(ref AddNotifyClientIntegrityViolatedOptions options, object clientData, OnClientIntegrityViolatedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6001E96")]
	[Address(RVA = "0x1BBBBEC", Offset = "0x1BB7BEC", Length = "0x188")]
	public ulong AddNotifyMessageToPeer(ref AddNotifyMessageToPeerOptions options, object clientData, OnMessageToPeerCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6001E97")]
	[Address(RVA = "0x1BBBE28", Offset = "0x1BB7E28", Length = "0x188")]
	public ulong AddNotifyMessageToServer(ref AddNotifyMessageToServerOptions options, object clientData, OnMessageToServerCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6001E98")]
	[Address(RVA = "0x1BBC064", Offset = "0x1BB8064", Length = "0x188")]
	public ulong AddNotifyPeerActionRequired(ref AddNotifyPeerActionRequiredOptions options, object clientData, OnPeerActionRequiredCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6001E99")]
	[Address(RVA = "0x1BBC2A0", Offset = "0x1BB82A0", Length = "0x188")]
	public ulong AddNotifyPeerAuthStatusChanged(ref AddNotifyPeerAuthStatusChangedOptions options, object clientData, OnPeerAuthStatusChangedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6001E9A")]
	[Address(RVA = "0x1BBC4DC", Offset = "0x1BB84DC", Length = "0xA0")]
	public Result BeginSession(ref BeginSessionOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001E9B")]
	[Address(RVA = "0x1BBC604", Offset = "0x1BB8604", Length = "0x88")]
	public Result EndSession(ref EndSessionOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001E9C")]
	[Address(RVA = "0x1BBC698", Offset = "0x1BB8698", Length = "0x98")]
	public Result GetModuleBuildId(ref GetModuleBuildIdOptions options, out uint outModuleBuildId)
	{
		outModuleBuildId = default;
		return Result.Success;
	}

	[Token(Token = "0x6001E9D")]
	[Address(RVA = "0x1BBC73C", Offset = "0x1BB873C", Length = "0xFC")]
	public Result GetPersistentSetting(ref GetPersistentSettingOptions options, out PersistentSettingValue outValue, out Utf8String outValueStringBuffer)
	{
		outValue = default;
		outValueStringBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x6001E9E")]
	[Address(RVA = "0x1BBC854", Offset = "0x1BB8854", Length = "0xA4")]
	public Result GetProtectMessageOutputLength(ref GetProtectMessageOutputLengthOptions options, out uint outBufferSizeBytes)
	{
		outBufferSizeBytes = default;
		return Result.Success;
	}

	[Token(Token = "0x6001E9F")]
	[Address(RVA = "0x1BBC90C", Offset = "0x1BB890C", Length = "0x98")]
	public Result GetSystemConfig(ref GetSystemConfigOptions options, out AntiCheatCommonClientSystemConfig outSystemConfig)
	{
		outSystemConfig = default;
		return Result.Success;
	}

	[Token(Token = "0x6001EA0")]
	[Address(RVA = "0x1BBC9B0", Offset = "0x1BB89B0", Length = "0xE8")]
	public Result GetSystemRequirementStatus(ref GetSystemRequirementStatusOptions options, out AntiCheatClientSystemRequirementStatus outRequirementStatus, out Utf8String outReason)
	{
		outRequirementStatus = default;
		outReason = null;
		return Result.Success;
	}

	[Token(Token = "0x6001EA1")]
	[Address(RVA = "0x1BBCAB4", Offset = "0x1BB8AB4", Length = "0xE8")]
	public Result PollStatus(ref PollStatusOptions options, out AntiCheatClientViolationType outViolationType, out Utf8String outMessage)
	{
		outViolationType = default;
		outMessage = null;
		return Result.Success;
	}

	[Token(Token = "0x6001EA2")]
	[Address(RVA = "0x1BBCBB0", Offset = "0x1BB8BB0", Length = "0xE0")]
	public Result ProtectMessage(ref ProtectMessageOptions options, ArraySegment<byte> outBuffer, out uint outBytesWritten)
	{
		outBytesWritten = default;
		return Result.Success;
	}

	[Token(Token = "0x6001EA3")]
	[Address(RVA = "0x1BBCD20", Offset = "0x1BB8D20", Length = "0xA0")]
	public Result ReceiveMessageFromPeer(ref ReceiveMessageFromPeerOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001EA4")]
	[Address(RVA = "0x1BBCE4C", Offset = "0x1BB8E4C", Length = "0x9C")]
	public Result ReceiveMessageFromServer(ref ReceiveMessageFromServerOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001EA5")]
	[Address(RVA = "0x1BBCF6C", Offset = "0x1BB8F6C", Length = "0xA8")]
	public Result RegisterPeer(ref RegisterPeerOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001EA6")]
	[Address(RVA = "0x1BBD0D0", Offset = "0x1BB90D0", Length = "0x74")]
	public void RemoveNotifyClientIntegrityViolated(ulong notificationId)
	{
	}

	[Token(Token = "0x6001EA7")]
	[Address(RVA = "0x1BBD144", Offset = "0x1BB9144", Length = "0x74")]
	public void RemoveNotifyMessageToPeer(ulong notificationId)
	{
	}

	[Token(Token = "0x6001EA8")]
	[Address(RVA = "0x1BBD1B8", Offset = "0x1BB91B8", Length = "0x74")]
	public void RemoveNotifyMessageToServer(ulong notificationId)
	{
	}

	[Token(Token = "0x6001EA9")]
	[Address(RVA = "0x1BBD22C", Offset = "0x1BB922C", Length = "0x74")]
	public void RemoveNotifyPeerActionRequired(ulong notificationId)
	{
	}

	[Token(Token = "0x6001EAA")]
	[Address(RVA = "0x1BBD2A0", Offset = "0x1BB92A0", Length = "0x74")]
	public void RemoveNotifyPeerAuthStatusChanged(ulong notificationId)
	{
	}

	[Token(Token = "0x6001EAB")]
	[Address(RVA = "0x1BBD314", Offset = "0x1BB9314", Length = "0xBC")]
	public Result Reserved02(ref Reserved02Options options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001EAC")]
	[Address(RVA = "0x1BBD418", Offset = "0x1BB9418", Length = "0xA0")]
	public Result SetPersistentSetting(ref SetPersistentSettingOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001EAD")]
	[Address(RVA = "0x1BBD58C", Offset = "0x1BB958C", Length = "0xE0")]
	public Result UnprotectMessage(ref UnprotectMessageOptions options, ArraySegment<byte> outBuffer, out uint outBytesWritten)
	{
		outBytesWritten = default;
		return Result.Success;
	}

	[Token(Token = "0x6001EAE")]
	[Address(RVA = "0x1BBD6FC", Offset = "0x1BB96FC", Length = "0x9C")]
	public Result UnregisterPeer(ref UnregisterPeerOptions options)
	{
		return Result.Success;
	}
}
