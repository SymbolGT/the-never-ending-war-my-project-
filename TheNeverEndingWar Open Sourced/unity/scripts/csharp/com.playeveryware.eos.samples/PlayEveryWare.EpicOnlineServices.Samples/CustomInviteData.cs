using Cpp2ILInjected;
using Epic.OnlineServices;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000014")]
public class CustomInviteData
{
	[Token(Token = "0x4000041")]
	[FieldOffset(Offset = "0x10")]
	public Utf8String InviteId;

	[Token(Token = "0x4000042")]
	[FieldOffset(Offset = "0x18")]
	public Utf8String Payload;

	[Token(Token = "0x4000043")]
	[FieldOffset(Offset = "0x20")]
	public ProductUserId Sender;

	[Token(Token = "0x4000044")]
	[FieldOffset(Offset = "0x28")]
	public ProductUserId Recipient;

	[Token(Token = "0x6000068")]
	[Address(RVA = "0x1BF277C", Offset = "0x1BEE77C", Length = "0x8")]
	public CustomInviteData()
	{
	}
}
