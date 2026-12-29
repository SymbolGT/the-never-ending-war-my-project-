using System;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Serializable]
[Token(Token = "0x20000C4")]
public class PlayerDataInventory
{
	[Token(Token = "0x40003DF")]
	public const string InventoryType = "INVENTORY";

	[Token(Token = "0x40003E0")]
	[FieldOffset(Offset = "0x10")]
	public string Type;

	[Token(Token = "0x40003E1")]
	[FieldOffset(Offset = "0x18")]
	public int Sword;

	[Token(Token = "0x40003E2")]
	[FieldOffset(Offset = "0x1C")]
	public int Potion;

	[Token(Token = "0x40003E3")]
	[FieldOffset(Offset = "0x20")]
	public int Gold;

	[Token(Token = "0x40003E4")]
	[FieldOffset(Offset = "0x24")]
	public int Ration;

	[Token(Token = "0x600052A")]
	[Address(RVA = "0x1C5025C", Offset = "0x1C4C25C", Length = "0x4C")]
	public bool IsValid()
	{
		// not recovered: Unmanaged memory load: [3CE51C8]
		object obj = 0;
		return Type == (string)obj;
	}

	[Token(Token = "0x600052B")]
	[Address(RVA = "0x1C502A8", Offset = "0x1C4C2A8", Length = "0x58")]
	public PlayerDataInventory()
	{
		// not recovered: Unmanaged memory load: [3CE51C8]
		object obj = 0;
		object obj2 = this + 16;
		obj2 = obj;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
