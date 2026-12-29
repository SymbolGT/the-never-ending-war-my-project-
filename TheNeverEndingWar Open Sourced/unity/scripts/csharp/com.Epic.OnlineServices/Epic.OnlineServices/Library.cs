using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x200001C")]
public static class Library
{
	[Token(Token = "0x4000020")]
	public const string NAME = "EOSSDK";

	[Token(Token = "0x4000021")]
	public const CallingConvention CALLING_CONVENTION = CallingConvention.Cdecl;
}
