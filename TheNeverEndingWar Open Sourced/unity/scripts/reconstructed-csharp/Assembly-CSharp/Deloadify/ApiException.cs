using System;

namespace Deloadify;

[Token(Token = "0x2000236")]
public class ApiException : Exception
{
	[Token(Token = "0x40017AB")]
	[FieldOffset(Offset = "0x90")]
	public readonly long Status;

	[Token(Token = "0x40017AC")]
	[FieldOffset(Offset = "0x98")]
	public readonly string Code;

	[Token(Token = "0x17000272")]
	public bool Blocked
	{
		[Token(Token = "0x60012AE")]
		[Address(RVA = "0x1A6D6CC", Offset = "0x1A696CC", Length = "0x10")]
		get
		{
			object obj = Status - 403;
			return obj == null;
		}
	}

	[Token(Token = "0x60012AD")]
	[Address(RVA = "0x1A6D670", Offset = "0x1A69670", Length = "0x5C")]
	public ApiException(long _1, string _2)
		: base(_2)
	{
		object obj = this + 152;
		obj = _2;
		// not recovered: Method not found @1833880
	}
}
