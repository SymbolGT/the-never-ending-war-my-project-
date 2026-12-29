using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x20000A3")]
public static class GraphAPI
{
	[Token(Token = "0x6000221")]
	[Address(RVA = "0x2F741A8", Offset = "0x2F701A8", Length = "0x260")]
	public static Request<string> Get(string url)
	{
		return null;
	}

	[Token(Token = "0x6000222")]
	[Address(RVA = "0x2F74408", Offset = "0x2F70408", Length = "0x260")]
	public static Request<string> Post(string url)
	{
		return null;
	}
}
