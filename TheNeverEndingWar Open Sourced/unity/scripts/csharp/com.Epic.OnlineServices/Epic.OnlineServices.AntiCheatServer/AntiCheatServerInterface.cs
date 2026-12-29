using System;
using Cpp2ILInjected;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x20006F6")]
public sealed class AntiCheatServerInterface : Handle
{
	[Token(Token = "0x4001299")]
	public const int ADDNOTIFYCLIENTACTIONREQUIRED_API_LATEST = 1;

	[Token(Token = "0x400129A")]
	public const int ADDNOTIFYCLIENTAUTHSTATUSCHANGED_API_LATEST = 1;

	[Token(Token = "0x400129B")]
	public const int ADDNOTIFYMESSAGETOCLIENT_API_LATEST = 1;

	[Token(Token = "0x400129C")]
	public const int BEGINSESSION_API_LATEST = 3;

	[Token(Token = "0x400129D")]
	public const int BEGINSESSION_MAX_REGISTERTIMEOUT = 120;

	[Token(Token = "0x400129E")]
	public const int BEGINSESSION_MIN_REGISTERTIMEOUT = 10;

	[Token(Token = "0x400129F")]
	public const int ENDSESSION_API_LATEST = 1;

	[Token(Token = "0x40012A0")]
	public const int GETPROTECTMESSAGEOUTPUTLENGTH_API_LATEST = 1;

	[Token(Token = "0x40012A1")]
	public const int ONMESSAGETOCLIENTCALLBACK_MAX_MESSAGE_SIZE = 512;

	[Token(Token = "0x40012A2")]
	public const int PROTECTMESSAGE_API_LATEST = 1;

	[Token(Token = "0x40012A3")]
	public const int RECEIVEMESSAGEFROMCLIENT_API_LATEST = 1;

	[Token(Token = "0x40012A4")]
	public const int REGISTERCLIENT_API_LATEST = 4;

	[Token(Token = "0x40012A5")]
	public const int SETCLIENTNETWORKSTATE_API_LATEST = 1;

	[Token(Token = "0x40012A6")]
	public const int UNPROTECTMESSAGE_API_LATEST = 1;

	[Token(Token = "0x40012A7")]
	public const int UNREGISTERCLIENT_API_LATEST = 1;

	[Token(Token = "0x6001D14")]
	[Address(RVA = "0x1BB7044", Offset = "0x1BB3044", Length = "0x8")]
	public AntiCheatServerInterface()
	{
	}

	[Token(Token = "0x6001D15")]
	[Address(RVA = "0x1BB704C", Offset = "0x1BB304C", Length = "0x8")]
	public AntiCheatServerInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6001D16")]
	[Address(RVA = "0x1BB7054", Offset = "0x1BB3054", Length = "0x188")]
	public ulong AddNotifyClientActionRequired(ref AddNotifyClientActionRequiredOptions options, object clientData, OnClientActionRequiredCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6001D17")]
	[Address(RVA = "0x1BB7290", Offset = "0x1BB3290", Length = "0x188")]
	public ulong AddNotifyClientAuthStatusChanged(ref AddNotifyClientAuthStatusChangedOptions options, object clientData, OnClientAuthStatusChangedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6001D18")]
	[Address(RVA = "0x1BB74CC", Offset = "0x1BB34CC", Length = "0x188")]
	public ulong AddNotifyMessageToClient(ref AddNotifyMessageToClientOptions options, object clientData, OnMessageToClientCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6001D19")]
	[Address(RVA = "0x1BB7708", Offset = "0x1BB3708", Length = "0xA0")]
	public Result BeginSession(ref BeginSessionOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001D1A")]
	[Address(RVA = "0x1BB784C", Offset = "0x1BB384C", Length = "0x88")]
	public Result EndSession(ref EndSessionOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001D1B")]
	[Address(RVA = "0x1BB78E0", Offset = "0x1BB38E0", Length = "0xA4")]
	public Result GetProtectMessageOutputLength(ref GetProtectMessageOutputLengthOptions options, out uint outBufferSizeBytes)
	{
		outBufferSizeBytes = default;
		return Result.Success;
	}

	[Token(Token = "0x6001D1C")]
	[Address(RVA = "0x1BB7998", Offset = "0x1BB3998", Length = "0xA0")]
	public Result LogEvent(ref LogEventOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001D1D")]
	[Address(RVA = "0x1BB7AE0", Offset = "0x1BB3AE0", Length = "0x9C")]
	public Result LogGameRoundEnd(ref LogGameRoundEndOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001D1E")]
	[Address(RVA = "0x1BB7B90", Offset = "0x1BB3B90", Length = "0xA4")]
	public Result LogGameRoundStart(ref LogGameRoundStartOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001D1F")]
	[Address(RVA = "0x1BB7CE4", Offset = "0x1BB3CE4", Length = "0x9C")]
	public Result LogPlayerDespawn(ref LogPlayerDespawnOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001D20")]
	[Address(RVA = "0x1BB7D94", Offset = "0x1BB3D94", Length = "0xA0")]
	public Result LogPlayerRevive(ref LogPlayerReviveOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001D21")]
	[Address(RVA = "0x1BB7E50", Offset = "0x1BB3E50", Length = "0xA4")]
	public Result LogPlayerSpawn(ref LogPlayerSpawnOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001D22")]
	[Address(RVA = "0x1BB7F18", Offset = "0x1BB3F18", Length = "0xAC")]
	public Result LogPlayerTakeDamage(ref LogPlayerTakeDamageOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001D23")]
	[Address(RVA = "0x1BB81AC", Offset = "0x1BB41AC", Length = "0xA8")]
	public Result LogPlayerTick(ref LogPlayerTickOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001D24")]
	[Address(RVA = "0x1BB8368", Offset = "0x1BB4368", Length = "0xB4")]
	public Result LogPlayerUseAbility(ref LogPlayerUseAbilityOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001D25")]
	[Address(RVA = "0x1BB8448", Offset = "0x1BB4448", Length = "0x9C")]
	public Result LogPlayerUseWeapon(ref LogPlayerUseWeaponOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001D26")]
	[Address(RVA = "0x1BB859C", Offset = "0x1BB459C", Length = "0xE4")]
	public Result ProtectMessage(ref ProtectMessageOptions options, ArraySegment<byte> outBuffer, out uint outBytesWritten)
	{
		outBytesWritten = default;
		return Result.Success;
	}

	[Token(Token = "0x6001D27")]
	[Address(RVA = "0x1BB8718", Offset = "0x1BB4718", Length = "0xA0")]
	public Result ReceiveMessageFromClient(ref ReceiveMessageFromClientOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001D28")]
	[Address(RVA = "0x1BB8844", Offset = "0x1BB4844", Length = "0xA8")]
	public Result RegisterClient(ref RegisterClientOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001D29")]
	[Address(RVA = "0x1BB89B4", Offset = "0x1BB49B4", Length = "0xA0")]
	public Result RegisterEvent(ref RegisterEventOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001D2A")]
	[Address(RVA = "0x1BB8B0C", Offset = "0x1BB4B0C", Length = "0x74")]
	public void RemoveNotifyClientActionRequired(ulong notificationId)
	{
	}

	[Token(Token = "0x6001D2B")]
	[Address(RVA = "0x1BB8B80", Offset = "0x1BB4B80", Length = "0x74")]
	public void RemoveNotifyClientAuthStatusChanged(ulong notificationId)
	{
	}

	[Token(Token = "0x6001D2C")]
	[Address(RVA = "0x1BB8BF4", Offset = "0x1BB4BF4", Length = "0x74")]
	public void RemoveNotifyMessageToClient(ulong notificationId)
	{
	}

	[Token(Token = "0x6001D2D")]
	[Address(RVA = "0x1BB8C68", Offset = "0x1BB4C68", Length = "0xA4")]
	public Result SetClientDetails(ref SetClientDetailsOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001D2E")]
	[Address(RVA = "0x1BB8D30", Offset = "0x1BB4D30", Length = "0xA0")]
	public Result SetClientNetworkState(ref SetClientNetworkStateOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001D2F")]
	[Address(RVA = "0x1BB8E50", Offset = "0x1BB4E50", Length = "0x9C")]
	public Result SetGameSessionId(ref SetGameSessionIdOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001D30")]
	[Address(RVA = "0x1BB8F68", Offset = "0x1BB4F68", Length = "0xE4")]
	public Result UnprotectMessage(ref UnprotectMessageOptions options, ArraySegment<byte> outBuffer, out uint outBytesWritten)
	{
		outBytesWritten = default;
		return Result.Success;
	}

	[Token(Token = "0x6001D31")]
	[Address(RVA = "0x1BB90E4", Offset = "0x1BB50E4", Length = "0x9C")]
	public Result UnregisterClient(ref UnregisterClientOptions options)
	{
		return Result.Success;
	}
}
