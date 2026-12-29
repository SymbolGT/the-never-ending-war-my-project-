using Cpp2ILInjected;
using Epic.OnlineServices.Platform;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000011")]
public class EOSInitializeOptions
{
	[Token(Token = "0x4000017")]
	[FieldOffset(Offset = "0x10")]
	public AndroidInitializeOptions options;

	[Token(Token = "0x6000030")]
	[Address(RVA = "0x1BD3D70", Offset = "0x1BCFD70", Length = "0x8")]
	public EOSInitializeOptions()
	{
	}
}
