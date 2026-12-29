using Cpp2ILInjected;

namespace PlayEveryWare.Common;

[Token(Token = "0x2000007")]
public abstract class Wrapped<T> where T : struct
{
	[Token(Token = "0x400000F")]
	[FieldOffset(Offset = "0x0")]
	protected T _value;

	[Token(Token = "0x600001A")]
	[Address(RVA = "0x24DCAA0", Offset = "0x24D8AA0", Length = "0x10")]
	public T Unwrap()
	{
		return default;
	}

	[Token(Token = "0x600001B")]
	[Address(RVA = "0x24DCAD0", Offset = "0x24D8AD0", Length = "0x8")]
	protected Wrapped()
	{
	}
}
