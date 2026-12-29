using System;
using Cpp2ILInjected;
using Newtonsoft.Json;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000045")]
public struct SandboxId : IEquatable<SandboxId>
{
	[Token(Token = "0x40000C2")]
	[FieldOffset(Offset = "0x0")]
	private string _value;

	[Token(Token = "0x40000C3")]
	private const string PreProductionEnvironmentRegex = "^p\\-[a-zA-Z\\d]{30}$";

	[Token(Token = "0x1700001B")]
	public string Value
	{
		[Token(Token = "0x60000FD")]
		[Address(RVA = "0x1BDBF68", Offset = "0x1BD7F68", Length = "0x8")]
		readonly get
		{
			return null;
		}
		[Token(Token = "0x60000FE")]
		[Address(RVA = "0x1BDB614", Offset = "0x1BD7614", Length = "0x164")]
		set
		{
		}
	}

	[JsonIgnore]
	[Token(Token = "0x1700001C")]
	public readonly bool IsEmpty
	{
		[Token(Token = "0x6000103")]
		[Address(RVA = "0x1BD6A3C", Offset = "0x1BD2A3C", Length = "0xA0")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x60000FF")]
	[Address(RVA = "0x1BD6980", Offset = "0x1BD2980", Length = "0xBC")]
	public bool IsValid()
	{
		return false;
	}

	[Token(Token = "0x6000100")]
	[Address(RVA = "0x1BDBF70", Offset = "0x1BD7F70", Length = "0x8")]
	public static bool IsNullOrWhiteSpace(string sandboxString)
	{
		return false;
	}

	[Token(Token = "0x6000101")]
	[Address(RVA = "0x1BDBF78", Offset = "0x1BD7F78", Length = "0x8")]
	public static bool IsNullOrWhiteSpace(SandboxId sandboxId)
	{
		return false;
	}

	[Token(Token = "0x6000102")]
	[Address(RVA = "0x1BDBF80", Offset = "0x1BD7F80", Length = "0x1C")]
	public static SandboxId FromString(string sandboxString)
	{
		return default;
	}

	[Token(Token = "0x6000104")]
	[Address(RVA = "0x1BD7D84", Offset = "0x1BD3D84", Length = "0xC")]
	public readonly bool Equals(SandboxId other)
	{
		return false;
	}

	[Token(Token = "0x6000105")]
	[Address(RVA = "0x1BDBF9C", Offset = "0x1BD7F9C", Length = "0x74")]
	public override readonly bool Equals(object obj)
	{
		return false;
	}

	[Token(Token = "0x6000106")]
	[Address(RVA = "0x1BDC010", Offset = "0x1BD8010", Length = "0x18")]
	public override readonly int GetHashCode()
	{
		return 0;
	}

	[Token(Token = "0x6000107")]
	[Address(RVA = "0x1BDC028", Offset = "0x1BD8028", Length = "0x8")]
	public override readonly string ToString()
	{
		return null;
	}
}
