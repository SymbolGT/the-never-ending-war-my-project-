using Cpp2ILInjected;
using PlayEveryWare.Common;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000044")]
public class ProductionEnvironments
{
	[Token(Token = "0x17000019")]
	[field: Token(Token = "0x40000C0")]
	[field: FieldOffset(Offset = "0x10")]
	public SetOfNamed<Deployment> Deployments
	{
		[Token(Token = "0x60000F7")]
		[Address(RVA = "0x1BDBE34", Offset = "0x1BD7E34", Length = "0x8")]
		get;
	}

	[Token(Token = "0x1700001A")]
	[field: Token(Token = "0x40000C1")]
	[field: FieldOffset(Offset = "0x18")]
	public SetOfNamed<SandboxId> Sandboxes
	{
		[Token(Token = "0x60000F8")]
		[Address(RVA = "0x1BDBE3C", Offset = "0x1BD7E3C", Length = "0x8")]
		get;
	}

	[Token(Token = "0x60000F9")]
	[Address(RVA = "0x1BDB154", Offset = "0x1BD7154", Length = "0x180")]
	public ProductionEnvironments()
	{
	}

	[Token(Token = "0x60000FA")]
	[Address(RVA = "0x1BD6754", Offset = "0x1BD2754", Length = "0x13C")]
	public bool TryGetFirstDefinedNamedDeployment(out Named<Deployment> deployment)
	{
		deployment = null;
		return false;
	}

	[Token(Token = "0x60000FB")]
	[Address(RVA = "0x1BDBE44", Offset = "0x1BD7E44", Length = "0x124")]
	private bool CanSandboxBeRemoved(SandboxId sandbox)
	{
		return false;
	}

	[Token(Token = "0x60000FC")]
	[Address(RVA = "0x1BDB778", Offset = "0x1BD7778", Length = "0xA0")]
	public bool AddDeployment(Deployment deployment)
	{
		return false;
	}
}
