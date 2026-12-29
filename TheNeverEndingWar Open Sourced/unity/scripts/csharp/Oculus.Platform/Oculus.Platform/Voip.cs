using System;
using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x20000EA")]
public static class Voip
{
	[Token(Token = "0x6000346")]
	[Address(RVA = "0x2F8E81C", Offset = "0x2F8A81C", Length = "0x218")]
	public static Request<MicrophoneAvailabilityState> GetMicrophoneAvailability()
	{
		return null;
	}

	[Token(Token = "0x6000347")]
	[Address(RVA = "0x2F8EA34", Offset = "0x2F8AA34", Length = "0x1CC")]
	public static void SetMicrophoneAvailabilityStateUpdateNotificationCallback(Message<string>.Callback callback)
	{
	}

	[Token(Token = "0x6000348")]
	[Address(RVA = "0x2F8EC00", Offset = "0x2F8AC00", Length = "0x1CC")]
	public static void SetSystemVoipStateNotificationCallback(Message<SystemVoipState>.Callback callback)
	{
	}

	[Token(Token = "0x6000349")]
	[Address(RVA = "0x2F8EDCC", Offset = "0x2F8ADCC", Length = "0x254")]
	public static Request AcceptRequest(ulong userId)
	{
		return null;
	}

	[Token(Token = "0x600034A")]
	[Address(RVA = "0x2F8F020", Offset = "0x2F8B020", Length = "0x270")]
	public static Request<VoipDtxState> GetIsConnectionUsingDtxRequest(ulong peerId)
	{
		return null;
	}

	[Token(Token = "0x600034B")]
	[Address(RVA = "0x2F8F290", Offset = "0x2F8B290", Length = "0x270")]
	public static Request<VoipBitrate> GetLocalBitrateRequest(ulong peerId)
	{
		return null;
	}

	[Token(Token = "0x600034C")]
	[Address(RVA = "0x2F8F500", Offset = "0x2F8B500", Length = "0x218")]
	public static Request<UIntPtr> GetOutputBufferMaxSize()
	{
		return null;
	}

	[Token(Token = "0x600034D")]
	[Address(RVA = "0x2F8F718", Offset = "0x2F8B718", Length = "0x270")]
	public static Request<UIntPtr> GetPcmSize(ulong senderId)
	{
		return null;
	}

	[Token(Token = "0x600034E")]
	[Address(RVA = "0x2F8F988", Offset = "0x2F8B988", Length = "0x270")]
	public static Request<VoipBitrate> GetRemoteBitrateRequest(ulong peerId)
	{
		return null;
	}

	[Token(Token = "0x600034F")]
	[Address(RVA = "0x2F8FBF8", Offset = "0x2F8BBF8", Length = "0x270")]
	public static Request<uint> GetSyncTimestamp(ulong userId)
	{
		return null;
	}

	[Token(Token = "0x6000350")]
	[Address(RVA = "0x2F8FE68", Offset = "0x2F8BE68", Length = "0x2B8")]
	public static Request<long> GetSyncTimestampDifference(uint lhs, uint rhs)
	{
		return null;
	}

	[Token(Token = "0x6000351")]
	[Address(RVA = "0x2F90120", Offset = "0x2F8C120", Length = "0x218")]
	public static Request<VoipMuteState> GetSystemVoipMicrophoneMutedRequest()
	{
		return null;
	}

	[Token(Token = "0x6000352")]
	[Address(RVA = "0x2F90338", Offset = "0x2F8C338", Length = "0x218")]
	public static Request<SystemVoipStatus> GetSystemVoipStatusRequest()
	{
		return null;
	}

	[Token(Token = "0x6000353")]
	[Address(RVA = "0x2F90550", Offset = "0x2F8C550", Length = "0x274")]
	public static Request SetMicrophoneMutedRequest(VoipMuteState state)
	{
		return null;
	}

	[Token(Token = "0x6000354")]
	[Address(RVA = "0x2F907C4", Offset = "0x2F8C7C4", Length = "0x248")]
	public static Request SetNewConnectionOptionsRequest(VoipOptions voipOptions)
	{
		return null;
	}

	[Token(Token = "0x6000355")]
	[Address(RVA = "0x2F90A0C", Offset = "0x2F8CA0C", Length = "0x274")]
	public static Request SetOutputSampleRate(VoipSampleRate rate)
	{
		return null;
	}

	[Token(Token = "0x6000356")]
	[Address(RVA = "0x2F90C80", Offset = "0x2F8CC80", Length = "0x254")]
	public static Request StartRequest(ulong userId)
	{
		return null;
	}

	[Token(Token = "0x6000357")]
	[Address(RVA = "0x2F90ED4", Offset = "0x2F8CED4", Length = "0x254")]
	public static Request StopRequest(ulong userId)
	{
		return null;
	}

	[Token(Token = "0x6000358")]
	[Address(RVA = "0x2F91128", Offset = "0x2F8D128", Length = "0x90")]
	public static void Start(ulong userID)
	{
	}

	[Token(Token = "0x6000359")]
	[Address(RVA = "0x2F913D0", Offset = "0x2F8D3D0", Length = "0x90")]
	public static void Accept(ulong userID)
	{
	}

	[Token(Token = "0x600035A")]
	[Address(RVA = "0x2F91460", Offset = "0x2F8D460", Length = "0x90")]
	public static void Stop(ulong userID)
	{
	}

	[Token(Token = "0x600035B")]
	[Address(RVA = "0x2F914F0", Offset = "0x2F8D4F0", Length = "0x90")]
	public static void SetMicrophoneMuted(VoipMuteState state)
	{
	}

	[Token(Token = "0x600035C")]
	[Address(RVA = "0x2F91580", Offset = "0x2F8D580", Length = "0x90")]
	public static void SetNewConnectionOptions(VoipOptions voipOptions)
	{
	}

	[Token(Token = "0x600035D")]
	[Address(RVA = "0x2F91610", Offset = "0x2F8D610", Length = "0xA0")]
	public static VoipMuteState GetSystemVoipMicrophoneMuted()
	{
		return VoipMuteState.Unknown;
	}

	[Token(Token = "0x600035E")]
	[Address(RVA = "0x2F916B0", Offset = "0x2F8D6B0", Length = "0xA0")]
	public static SystemVoipStatus GetSystemVoipStatus()
	{
		return SystemVoipStatus.Unknown;
	}

	[Token(Token = "0x600035F")]
	[Address(RVA = "0x2F91750", Offset = "0x2F8D750", Length = "0xB0")]
	public static VoipDtxState GetIsConnectionUsingDtx(ulong peerID)
	{
		return VoipDtxState.Unknown;
	}

	[Token(Token = "0x6000360")]
	[Address(RVA = "0x2F91800", Offset = "0x2F8D800", Length = "0xB0")]
	public static VoipBitrate GetLocalBitrate(ulong peerID)
	{
		return VoipBitrate.Unknown;
	}

	[Token(Token = "0x6000361")]
	[Address(RVA = "0x2F918B0", Offset = "0x2F8D8B0", Length = "0xB0")]
	public static VoipBitrate GetRemoteBitrate(ulong peerID)
	{
		return VoipBitrate.Unknown;
	}
}
