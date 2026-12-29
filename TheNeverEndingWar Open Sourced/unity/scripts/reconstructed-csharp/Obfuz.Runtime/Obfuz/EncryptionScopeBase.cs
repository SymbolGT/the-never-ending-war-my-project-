using System;

namespace Obfuz;

[Token(Token = "0x2000006")]
public abstract class EncryptionScopeBase : IEncryptionScope
{
	[Token(Token = "0x6000010")]
	[Address(RVA = "0x2F5D248", Offset = "0x2F59248", Length = "0x4C")]
	public void ForcePreserveAOT()
	{
		int num = EncryptionService<System.__Canon>.Encrypt(0, 0, 0);
	}

	[Token(Token = "0x6000011")]
	[Address(RVA = "0x2F5D294", Offset = "0x2F59294", Length = "0x8")]
	protected EncryptionScopeBase()
	{
	}
}
