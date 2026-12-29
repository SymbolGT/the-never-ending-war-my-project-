using System.Runtime.InteropServices;

namespace Obfuz;

[StructLayout((LayoutKind)0, Size = 1)]
[Token(Token = "0x2000007")]
public struct DefaultDynamicEncryptionScope : IEncryptionScope
{
	[Token(Token = "0x6000012")]
	[Address(RVA = "0x2F5D29C", Offset = "0x2F5929C", Length = "0x4C")]
	public void ForcePreserveAOT()
	{
		// not recovered: Unmanaged memory load: [3CFD968]
		object obj = 0;
		// not recovered: Method not found @2710AB0
	}
}
