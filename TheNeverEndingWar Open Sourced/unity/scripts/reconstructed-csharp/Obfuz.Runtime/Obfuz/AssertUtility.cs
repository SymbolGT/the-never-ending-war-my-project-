using System;

namespace Obfuz;

[Token(Token = "0x2000002")]
public static class AssertUtility
{
	[Token(Token = "0x6000001")]
	[Address(RVA = "0x2F5CC78", Offset = "0x2F58C78", Length = "0x58")]
	public static void VerifySecretKey(int expectedValue, int actualValue)
	{
		if (expectedValue == actualValue)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4FE8]
		object obj = 0;
		string message = default;
		Exception ex = new Exception(message);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		throw new ArgumentNullException();
	}
}
