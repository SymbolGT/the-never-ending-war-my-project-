using System;

namespace Epic.OnlineServices;

[Token(Token = "0x2000010")]
internal class ExternalAllocationException : AllocationException
{
	[Token(Token = "0x60000A0")]
	[Address(RVA = "0x1B2FFF0", Offset = "0x1B2BFF0", Length = "0xA0")]
	public ExternalAllocationException(IntPtr pointer, Type type)
	{
		// not recovered: Unmanaged memory load: [3CD6C20]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDBBF0]
		IntPtr intPtr = default;
		base._002Ector(string.Format((string)0, type, intPtr.ToString((string)obj)));
	}
}
