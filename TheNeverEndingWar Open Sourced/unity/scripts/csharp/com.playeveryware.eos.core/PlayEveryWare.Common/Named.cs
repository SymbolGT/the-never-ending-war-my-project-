using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;

namespace PlayEveryWare.Common;

[Token(Token = "0x2000003")]
public class Named<T> : IEquatable<Named<T>>, IComparable<Named<T>>, IEquatable<T>
{
	[CompilerGenerated]
	[Token(Token = "0x4000007")]
	[FieldOffset(Offset = "0x0")]
	private EventHandler<ValueChangedEventArgs<string>> m_NameChanged;

	[Token(Token = "0x4000009")]
	[FieldOffset(Offset = "0x0")]
	public T Value;

	[Token(Token = "0x17000001")]
	[field: Token(Token = "0x4000008")]
	[field: FieldOffset(Offset = "0x0")]
	public string Name
	{
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x2176AE4", Offset = "0x2172AE4", Length = "0x8")]
		get;
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x2176AEC", Offset = "0x2172AEC", Length = "0x8")]
		private set;
	}

	[Token(Token = "0x14000001")]
	public event EventHandler<ValueChangedEventArgs<string>> NameChanged
	{
		[CompilerGenerated]
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x217695C", Offset = "0x217295C", Length = "0xC4")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x2176A20", Offset = "0x2172A20", Length = "0xC4")]
		remove
		{
		}
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x2176AF4", Offset = "0x2172AF4", Length = "0x50")]
	public Named(string name, T value)
	{
	}

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x2176B44", Offset = "0x2172B44", Length = "0xE8")]
	public bool TrySetName(string newName, bool notify = true)
	{
		return false;
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0x2176C2C", Offset = "0x2172C2C", Length = "0x1C")]
	public int CompareTo(Named<T> other)
	{
		return 0;
	}

	[Token(Token = "0x600000B")]
	[Address(RVA = "0x2176C48", Offset = "0x2172C48", Length = "0x38")]
	public bool Equals(T other)
	{
		return false;
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0x2176C80", Offset = "0x2172C80", Length = "0x44")]
	public override bool Equals(object obj)
	{
		return false;
	}

	[Token(Token = "0x600000D")]
	[Address(RVA = "0x2176CC4", Offset = "0x2172CC4", Length = "0x138")]
	public bool Equals(Named<T> other)
	{
		return false;
	}

	[Token(Token = "0x600000E")]
	[Address(RVA = "0x2176DFC", Offset = "0x2172DFC", Length = "0xE0")]
	public override int GetHashCode()
	{
		return 0;
	}

	[Token(Token = "0x600000F")]
	[Address(RVA = "0x2176EDC", Offset = "0x2172EDC", Length = "0x90")]
	public override string ToString()
	{
		return null;
	}
}
