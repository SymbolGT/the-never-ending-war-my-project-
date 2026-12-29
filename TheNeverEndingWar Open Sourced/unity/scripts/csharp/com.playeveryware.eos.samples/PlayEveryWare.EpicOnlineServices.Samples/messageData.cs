using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000034")]
public struct messageData
{
	[Token(Token = "0x40000ED")]
	[FieldOffset(Offset = "0x0")]
	public messageType type;

	[Token(Token = "0x40000EE")]
	[FieldOffset(Offset = "0x8")]
	public string textData;

	[Token(Token = "0x40000EF")]
	[FieldOffset(Offset = "0x10")]
	public float xPos;

	[Token(Token = "0x40000F0")]
	[FieldOffset(Offset = "0x14")]
	public float yPos;
}
