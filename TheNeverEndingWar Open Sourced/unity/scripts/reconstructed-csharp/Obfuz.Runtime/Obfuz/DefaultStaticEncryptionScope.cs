using System.Runtime.InteropServices;

namespace Obfuz;

[StructLayout((LayoutKind)0, Size = 1)]
[Token(Token = "0x2000008")]
public struct DefaultStaticEncryptionScope : IEncryptionScope
{
	[Token(Token = "0x6000013")]
	[Address(RVA = "0x2F5D2E8", Offset = "0x2F592E8", Length = "0x4C")]
	public void ForcePreserveAOT()
	{
		int num = EncryptionService<DefaultStaticEncryptionScope>.Encrypt(0, 0, 0);
	}
}
