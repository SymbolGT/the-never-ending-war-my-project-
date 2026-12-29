using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000025")]
public class LobbyRTCState
{
	[Token(Token = "0x40000B4")]
	[FieldOffset(Offset = "0x10")]
	public bool IsInRTCRoom;

	[Token(Token = "0x40000B5")]
	[FieldOffset(Offset = "0x11")]
	public bool IsTalking;

	[Token(Token = "0x40000B6")]
	[FieldOffset(Offset = "0x12")]
	public bool IsLocalMuted;

	[Token(Token = "0x40000B7")]
	[FieldOffset(Offset = "0x13")]
	public bool IsAudioOutputDisabled;

	[Token(Token = "0x40000B8")]
	[FieldOffset(Offset = "0x14")]
	public bool MuteActionInProgress;

	[Token(Token = "0x40000B9")]
	[FieldOffset(Offset = "0x15")]
	public bool PressToTalkEnabled;

	[Token(Token = "0x40000BA")]
	[FieldOffset(Offset = "0x16")]
	public bool IsBlocked;

	[Token(Token = "0x60000F0")]
	[Address(RVA = "0x1C00BD4", Offset = "0x1BFCBD4", Length = "0x8")]
	public LobbyRTCState()
	{
	}
}
