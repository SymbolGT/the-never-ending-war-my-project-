using System;
using Cpp2ILInjected;
using Newtonsoft.Json;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200002C")]
public struct Deployment : IEquatable<Deployment>
{
	[Token(Token = "0x4000062")]
	[FieldOffset(Offset = "0x0")]
	public SandboxId SandboxId;

	[Token(Token = "0x4000063")]
	[FieldOffset(Offset = "0x8")]
	public Guid DeploymentId;

	[JsonIgnore]
	[Token(Token = "0x17000016")]
	public readonly bool IsComplete
	{
		[Token(Token = "0x600009B")]
		[Address(RVA = "0x1BD7CD8", Offset = "0x1BD3CD8", Length = "0x60")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x600009C")]
	[Address(RVA = "0x1BD7D38", Offset = "0x1BD3D38", Length = "0x4C")]
	public bool Equals(Deployment other)
	{
		return false;
	}

	[Token(Token = "0x600009D")]
	[Address(RVA = "0x1BD7D90", Offset = "0x1BD3D90", Length = "0x88")]
	public override bool Equals(object obj)
	{
		return false;
	}

	[Token(Token = "0x600009E")]
	[Address(RVA = "0x1BD7E18", Offset = "0x1BD3E18", Length = "0x130")]
	public override int GetHashCode()
	{
		return 0;
	}

	[Token(Token = "0x600009F")]
	[Address(RVA = "0x1BD7FB4", Offset = "0x1BD3FB4", Length = "0xC0")]
	public override string ToString()
	{
		return null;
	}
}
