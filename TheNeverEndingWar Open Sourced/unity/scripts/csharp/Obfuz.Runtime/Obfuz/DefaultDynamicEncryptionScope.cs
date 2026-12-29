using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Obfuz;

[StructLayout((LayoutKind)0, Size = 1)]
[Token(Token = "0x2000007")]
public struct DefaultDynamicEncryptionScope : IEncryptionScope
{
	[Token(Token = "0x6000012")]
	[Address(RVA = "0x2F5D29C", Offset = "0x2F5929C", Length = "0x4C")]
	public void ForcePreserveAOT()
	{
	}
}
