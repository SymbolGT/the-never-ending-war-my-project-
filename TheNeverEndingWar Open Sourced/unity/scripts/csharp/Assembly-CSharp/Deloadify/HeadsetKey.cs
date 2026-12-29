using System.Threading.Tasks;
using Cpp2ILInjected;

namespace Deloadify;

[Token(Token = "0x200027C")]
internal static class HeadsetKey
{
	[Token(Token = "0x6001378")]
	[Address(RVA = "0x1A7B13C", Offset = "0x1A7713C", Length = "0xD0")]
	public static Task<string> Get()
	{
		return null;
	}

	[Token(Token = "0x6001379")]
	[Address(RVA = "0x1A7D5C0", Offset = "0x1A795C0", Length = "0xF8")]
	public static Task<string> Sign(string _1)
	{
		return null;
	}
}
