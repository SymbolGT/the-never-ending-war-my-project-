using System;

namespace Epic.OnlineServices;

[Token(Token = "0x2000011")]
internal class CachedTypeAllocationException : AllocationException
{
	[Token(Token = "0x60000A1")]
	[Address(RVA = "0x1B30090", Offset = "0x1B2C090", Length = "0xA8")]
	public CachedTypeAllocationException(IntPtr pointer, Type foundType, Type expectedType)
	{
		// not recovered: Unmanaged memory load: [3CD6C20]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDBBF8]
		IntPtr intPtr = default;
		base._002Ector(string.Format((string)0, foundType, expectedType, intPtr.ToString((string)obj)));
	}
}
