using Cpp2ILInjected;
using Epic.OnlineServices.Presence;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200001A")]
public class PresenceInfo
{
	[Token(Token = "0x4000059")]
	[FieldOffset(Offset = "0x10")]
	public Status Status;

	[Token(Token = "0x400005A")]
	[FieldOffset(Offset = "0x18")]
	public string RichText;

	[Token(Token = "0x400005B")]
	[FieldOffset(Offset = "0x20")]
	public string Application;

	[Token(Token = "0x400005C")]
	[FieldOffset(Offset = "0x28")]
	public string Platform;

	[Token(Token = "0x400005D")]
	[FieldOffset(Offset = "0x30")]
	public string JoinInfo;

	[Token(Token = "0x600008C")]
	[Address(RVA = "0x1BF6CB8", Offset = "0x1BF2CB8", Length = "0x8")]
	public PresenceInfo()
	{
	}
}
