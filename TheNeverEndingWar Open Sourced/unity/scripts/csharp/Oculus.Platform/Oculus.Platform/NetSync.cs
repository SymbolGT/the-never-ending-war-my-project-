using System;
using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x20000C8")]
public static class NetSync
{
	[Token(Token = "0x60002B0")]
	[Address(RVA = "0x2F80330", Offset = "0x2F7C330", Length = "0x260")]
	public static Request<NetSyncConnection> Connect(NetSyncOptions connectOptions)
	{
		return null;
	}

	[Token(Token = "0x60002B1")]
	[Address(RVA = "0x2F80590", Offset = "0x2F7C590", Length = "0x280")]
	public static Request<NetSyncConnection> Disconnect(long connectionId)
	{
		return null;
	}

	[Token(Token = "0x60002B2")]
	[Address(RVA = "0x2F80810", Offset = "0x2F7C810", Length = "0x280")]
	public static Request<NetSyncSessionList> GetSessions(long connectionId)
	{
		return null;
	}

	[Token(Token = "0x60002B3")]
	[Address(RVA = "0x2F80A90", Offset = "0x2F7CA90", Length = "0x280")]
	public static Request<NetSyncVoipAttenuationValueList> GetVoipAttenuation(long connectionId)
	{
		return null;
	}

	[Token(Token = "0x60002B4")]
	[Address(RVA = "0x2F80D10", Offset = "0x2F7CD10", Length = "0x21C")]
	public static Request<NetSyncVoipAttenuationValueList> GetVoipAttenuationDefault()
	{
		return null;
	}

	[Token(Token = "0x60002B5")]
	[Address(RVA = "0x2F80F2C", Offset = "0x2F7CF2C", Length = "0x2C4")]
	public static Request SetVoipAttenuation(long connectionId, float[] distances, float[] decibels)
	{
		return null;
	}

	[Token(Token = "0x60002B6")]
	[Address(RVA = "0x2F811F0", Offset = "0x2F7D1F0", Length = "0x2F8")]
	public static Request SetVoipAttenuationModel(long connectionId, string name, float[] distances, float[] decibels)
	{
		return null;
	}

	[Token(Token = "0x60002B7")]
	[Address(RVA = "0x2F814E8", Offset = "0x2F7D4E8", Length = "0x314")]
	public static Request SetVoipChannelCfg(long connectionId, string channelName, string attnmodel, bool disableSpatialization)
	{
		return null;
	}

	[Token(Token = "0x60002B8")]
	[Address(RVA = "0x2F817FC", Offset = "0x2F7D7FC", Length = "0x290")]
	public static Request SetVoipGroup(long connectionId, string groupId)
	{
		return null;
	}

	[Token(Token = "0x60002B9")]
	[Address(RVA = "0x2F81A8C", Offset = "0x2F7DA8C", Length = "0x290")]
	public static Request SetVoipListentoChannels(long connectionId, string[] listentoChannels)
	{
		return null;
	}

	[Token(Token = "0x60002BA")]
	[Address(RVA = "0x2F81D1C", Offset = "0x2F7DD1C", Length = "0x2C0")]
	public static Request SetVoipMicSource(long connectionId, NetSyncVoipMicSource micSource)
	{
		return null;
	}

	[Token(Token = "0x60002BB")]
	[Address(RVA = "0x2F81FDC", Offset = "0x2F7DFDC", Length = "0x300")]
	public static Request<NetSyncSetSessionPropertyResult> SetVoipSessionMuted(long connectionId, ulong sessionId, bool muted)
	{
		return null;
	}

	[Token(Token = "0x60002BC")]
	[Address(RVA = "0x2F822DC", Offset = "0x2F7E2DC", Length = "0x290")]
	public static Request SetVoipSpeaktoChannels(long connectionId, string[] speaktoChannels)
	{
		return null;
	}

	[Token(Token = "0x60002BD")]
	[Address(RVA = "0x2F8256C", Offset = "0x2F7E56C", Length = "0x30C")]
	public static Request<NetSyncSetSessionPropertyResult> SetVoipStreamMode(long connectionId, ulong sessionId, NetSyncVoipStreamMode streamMode)
	{
		return null;
	}

	[Token(Token = "0x60002BE")]
	[Address(RVA = "0x2F82878", Offset = "0x2F7E878", Length = "0x1D0")]
	public static void SetConnectionStatusChangedNotificationCallback(Message<NetSyncConnection>.Callback callback)
	{
	}

	[Token(Token = "0x60002BF")]
	[Address(RVA = "0x2F82A48", Offset = "0x2F7EA48", Length = "0x1D0")]
	public static void SetSessionsChangedNotificationCallback(Message<NetSyncSessionsChangedNotification>.Callback callback)
	{
	}

	[Token(Token = "0x60002C0")]
	[Address(RVA = "0x2F82C18", Offset = "0x2F7EC18", Length = "0x2F0")]
	public static Request<UIntPtr> GetAmbisonicFloatPcm(long connectionId, float[] outputBuffer, UIntPtr outputBufferNumElements)
	{
		return null;
	}

	[Token(Token = "0x60002C1")]
	[Address(RVA = "0x2F82F08", Offset = "0x2F7EF08", Length = "0x2F0")]
	public static Request<UIntPtr> GetAmbisonicInt16Pcm(long connectionId, short[] outputBuffer, UIntPtr outputBufferNumElements)
	{
		return null;
	}

	[Token(Token = "0x60002C2")]
	[Address(RVA = "0x2F831F8", Offset = "0x2F7F1F8", Length = "0x2F0")]
	public static Request<UIntPtr> GetAmbisonicInterleavedFloatPcm(long connectionId, float[] outputBuffer, UIntPtr outputBufferNumElements)
	{
		return null;
	}

	[Token(Token = "0x60002C3")]
	[Address(RVA = "0x2F834E8", Offset = "0x2F7F4E8", Length = "0x2F0")]
	public static Request<UIntPtr> GetAmbisonicInterleavedInt16Pcm(long connectionId, short[] outputBuffer, UIntPtr outputBufferNumElements)
	{
		return null;
	}

	[Token(Token = "0x60002C4")]
	[Address(RVA = "0x2F837D8", Offset = "0x2F7F7D8", Length = "0x2E4")]
	public static Request<bool> GetListenerPosition(long connectionId, ulong sessionId, NetSyncVector3 position)
	{
		return null;
	}

	[Token(Token = "0x60002C5")]
	[Address(RVA = "0x2F83ABC", Offset = "0x2F7FABC", Length = "0x330")]
	public static Request<UIntPtr> GetMonostreamFloatPcm(long connectionId, ulong sessionId, float[] outputBuffer, UIntPtr outputBufferNumElements)
	{
		return null;
	}

	[Token(Token = "0x60002C6")]
	[Address(RVA = "0x2F83DEC", Offset = "0x2F7FDEC", Length = "0x330")]
	public static Request<UIntPtr> GetMonostreamInt16Pcm(long connectionId, ulong sessionId, short[] outputBuffer, UIntPtr outputBufferNumElements)
	{
		return null;
	}

	[Token(Token = "0x60002C7")]
	[Address(RVA = "0x2F8411C", Offset = "0x2F8011C", Length = "0x21C")]
	public static Request<UIntPtr> GetPcmBufferMaxSamples()
	{
		return null;
	}

	[Token(Token = "0x60002C8")]
	[Address(RVA = "0x2F84338", Offset = "0x2F80338", Length = "0x2E4")]
	public static Request<bool> GetVoipAmplitude(long connectionId, ulong sessionId, NetSyncVector3 amplitude)
	{
		return null;
	}

	[Token(Token = "0x60002C9")]
	[Address(RVA = "0x2F8461C", Offset = "0x2F8061C", Length = "0x290")]
	public static Request SetListenerPosition(long connectionId, NetSyncVector3 position)
	{
		return null;
	}

	[Token(Token = "0x60002CA")]
	[Address(RVA = "0x2F848AC", Offset = "0x2F808AC", Length = "0x224")]
	public static Request<NetSyncSessionList> GetNextNetSyncSessionListPage(NetSyncSessionList list)
	{
		return null;
	}

	[Token(Token = "0x60002CB")]
	[Address(RVA = "0x2F84AD0", Offset = "0x2F80AD0", Length = "0x224")]
	public static Request<NetSyncVoipAttenuationValueList> GetNextNetSyncVoipAttenuationValueListPage(NetSyncVoipAttenuationValueList list)
	{
		return null;
	}

	[Token(Token = "0x60002CC")]
	[Address(RVA = "0x2F84CF4", Offset = "0x2F80CF4", Length = "0x224")]
	public static Request<NetSyncSessionList> GetPreviousNetSyncSessionListPage(NetSyncSessionList list)
	{
		return null;
	}

	[Token(Token = "0x60002CD")]
	[Address(RVA = "0x2F84F18", Offset = "0x2F80F18", Length = "0x224")]
	public static Request<NetSyncVoipAttenuationValueList> GetPreviousNetSyncVoipAttenuationValueListPage(NetSyncVoipAttenuationValueList list)
	{
		return null;
	}
}
