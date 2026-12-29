using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200002D")]
public class SandboxDeploymentOverride
{
	[SandboxIDFieldValidator]
	[Token(Token = "0x4000064")]
	[FieldOffset(Offset = "0x10")]
	public string sandboxID;

	[GUIDFieldValidator]
	[Token(Token = "0x4000065")]
	[FieldOffset(Offset = "0x18")]
	public string deploymentID;

	[Token(Token = "0x60000A0")]
	[Address(RVA = "0x1BD8074", Offset = "0x1BD4074", Length = "0x8")]
	public SandboxDeploymentOverride()
	{
	}
}
