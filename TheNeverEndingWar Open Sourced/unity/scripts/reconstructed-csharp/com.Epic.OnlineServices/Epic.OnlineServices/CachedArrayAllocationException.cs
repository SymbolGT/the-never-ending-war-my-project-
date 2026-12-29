using System;

namespace Epic.OnlineServices;

[Token(Token = "0x2000012")]
internal class CachedArrayAllocationException : AllocationException
{
	[Token(Token = "0x60000A2")]
	[Address(RVA = "0x1B30138", Offset = "0x1B2C138", Length = "0xE0")]
	public CachedArrayAllocationException(IntPtr pointer, int foundLength, int expectedLength)
	{
		// not recovered: Unmanaged memory load: [3CD6C20]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDBC00]
		object format = 0;
		// not recovered: Unmanaged memory load: [3CD4FE0]
		object obj2 = 0;
		// not recovered: Method not found @1833988
		// not recovered: Method not found @1833988
		IntPtr intPtr = default;
		string arg = intPtr.ToString((string)obj);
		object arg2 = default;
		object arg3 = default;
		base._002Ector(string.Format((string)format, arg2, arg3, arg));
	}
}
