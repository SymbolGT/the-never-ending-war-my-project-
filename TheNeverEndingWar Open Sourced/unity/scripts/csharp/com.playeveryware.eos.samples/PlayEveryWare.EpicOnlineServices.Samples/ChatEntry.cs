using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000031")]
public struct ChatEntry
{
	[Token(Token = "0x40000E6")]
	[FieldOffset(Offset = "0x0")]
	public bool isOwnEntry;

	[Token(Token = "0x40000E7")]
	[FieldOffset(Offset = "0x8")]
	public string Message;
}
