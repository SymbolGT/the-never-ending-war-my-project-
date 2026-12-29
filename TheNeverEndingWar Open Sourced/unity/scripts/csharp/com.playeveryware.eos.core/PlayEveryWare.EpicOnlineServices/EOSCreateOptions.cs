using Cpp2ILInjected;
using Epic.OnlineServices.Platform;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000010")]
public class EOSCreateOptions
{
	[Token(Token = "0x4000016")]
	[FieldOffset(Offset = "0x10")]
	public Options options;

	[Token(Token = "0x600002F")]
	[Address(RVA = "0x1BD3D68", Offset = "0x1BCFD68", Length = "0x8")]
	public EOSCreateOptions()
	{
	}
}
