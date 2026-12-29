using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003BD")]
public struct UninstallModOptions
{
	[Token(Token = "0x170003C0")]
	[field: Token(Token = "0x4000AA6")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60010FA")]
		[Address(RVA = "0x1B82AA0", Offset = "0x1B7EAA0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60010FB")]
		[Address(RVA = "0x1B82AA8", Offset = "0x1B7EAA8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003C1")]
	[field: Token(Token = "0x4000AA7")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ModIdentifier? Mod
	{
		[CompilerGenerated]
		[Token(Token = "0x60010FC")]
		[Address(RVA = "0x1B82AB0", Offset = "0x1B7EAB0", Length = "0x18")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Mods.UninstallModOptions)+18]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Mods.UninstallModOptions)+28]
			_ = 0;
			return (ModIdentifier?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x60010FD")]
		[Address(RVA = "0x1B82AC8", Offset = "0x1B7EAC8", Length = "0x28")]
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
