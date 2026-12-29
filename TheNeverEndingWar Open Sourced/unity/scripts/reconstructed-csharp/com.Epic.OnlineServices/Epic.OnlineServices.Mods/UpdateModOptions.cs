using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003C1")]
public struct UpdateModOptions
{
	[Token(Token = "0x170003C7")]
	[field: Token(Token = "0x4000AB3")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600110C")]
		[Address(RVA = "0x1B82D1C", Offset = "0x1B7ED1C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600110D")]
		[Address(RVA = "0x1B82D24", Offset = "0x1B7ED24", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003C8")]
	[field: Token(Token = "0x4000AB4")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ModIdentifier? Mod
	{
		[CompilerGenerated]
		[Token(Token = "0x600110E")]
		[Address(RVA = "0x1B82D2C", Offset = "0x1B7ED2C", Length = "0x18")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Mods.UpdateModOptions)+18]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Mods.UpdateModOptions)+28]
			_ = 0;
			return (ModIdentifier?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x600110F")]
		[Address(RVA = "0x1B82D44", Offset = "0x1B7ED44", Length = "0x28")]
		set
		{
			field = value;
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Mods.ModIdentifier>)+20]
			_ = 0;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Mods.ModIdentifier>)+10]
			_ = 0;
			// not recovered: Method not found @1833880
		}
	}
}
