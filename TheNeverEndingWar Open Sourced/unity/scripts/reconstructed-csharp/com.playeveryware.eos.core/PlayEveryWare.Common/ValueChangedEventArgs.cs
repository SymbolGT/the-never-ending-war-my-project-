using System;

namespace PlayEveryWare.Common;

[Token(Token = "0x2000006")]
public class ValueChangedEventArgs<TValueType> : EventArgs
{
	[Token(Token = "0x400000D")]
	[FieldOffset(Offset = "0x0")]
	public readonly TValueType OldValue;

	[Token(Token = "0x400000E")]
	[FieldOffset(Offset = "0x0")]
	public readonly TValueType NewValue;

	[Token(Token = "0x6000019")]
	[Address(RVA = "0x23FEE64", Offset = "0x23FAE64", Length = "0x88")]
	public ValueChangedEventArgs(TValueType oldValue, TValueType newValue)
	{
		object obj = this + 16;
		obj = oldValue;
		// not recovered: Method not found @1833880
		object obj2 = this + 24;
		obj2 = newValue;
		// not recovered: Method not found @1833880
	}
}
