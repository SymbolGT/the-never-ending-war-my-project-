using System;
using System.Collections.Generic;
using Cpp2ILInjected;

namespace PlayEveryWare.Common;

[Token(Token = "0x2000004")]
public class SetOfNamed<T> : List<Named<T>> where T : new()
{
	[Token(Token = "0x400000A")]
	[FieldOffset(Offset = "0x0")]
	private readonly string _defaultNamePattern;

	[Token(Token = "0x400000B")]
	[FieldOffset(Offset = "0x0")]
	private Func<T, bool> _removePredicate;

	[Token(Token = "0x400000C")]
	[FieldOffset(Offset = "0x0")]
	private readonly HashSet<string> _existingNames;

	[Token(Token = "0x6000010")]
	[Address(RVA = "0x22FF0E8", Offset = "0x22FB0E8", Length = "0xC0")]
	public SetOfNamed(string defaultNamePattern = "NamedItem")
	{
	}

	[Token(Token = "0x6000011")]
	[Address(RVA = "0x2300520", Offset = "0x22FC520", Length = "0x8")]
	public void SetRemovePredicate(Func<T, bool> removePredicate)
	{
	}

	[Token(Token = "0x6000012")]
	[Address(RVA = "0x22FF1A8", Offset = "0x22FB1A8", Length = "0xF0")]
	private string GetNewItemName()
	{
		return null;
	}

	[Token(Token = "0x6000013")]
	[Address(RVA = "0x22FF298", Offset = "0x22FB298", Length = "0x1AC")]
	public bool Add(T value = default(T))
	{
		return false;
	}

	[Token(Token = "0x6000014")]
	[Address(RVA = "0x22FF568", Offset = "0x22FB568", Length = "0x118")]
	private void OnItemNameChanged(object sender, ValueChangedEventArgs<string> e)
	{
	}

	[Token(Token = "0x6000015")]
	[Address(RVA = "0x2300AE0", Offset = "0x22FCAE0", Length = "0x58")]
	private bool ContainsName(string name)
	{
		return false;
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x22FF444", Offset = "0x22FB444", Length = "0x124")]
	private bool ContainsValue(T item)
	{
		return false;
	}

	[Token(Token = "0x6000017")]
	[Address(RVA = "0x22FF680", Offset = "0x22FB680", Length = "0xE4")]
	public new bool Remove(Named<T> item)
	{
		return false;
	}
}
