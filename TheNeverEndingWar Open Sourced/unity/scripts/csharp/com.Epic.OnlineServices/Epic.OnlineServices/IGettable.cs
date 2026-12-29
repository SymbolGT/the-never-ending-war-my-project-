using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x2000016")]
internal interface IGettable<T> where T : struct
{
	[Token(Token = "0x60000A7")]
	void Get(out T other);
}
[Token(Token = "0x2000017")]
internal interface IGettable<T, TEnum> where T : struct
{
	[Token(Token = "0x60000A8")]
	void Get(out T other, TEnum enumValue, int? arrayLength);
}
