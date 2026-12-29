using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003A7")]
public struct InstallModOptions
{
	[Token(Token = "0x170003AD")]
	[field: Token(Token = "0x4000A78")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60010A5")]
		[Address(RVA = "0x1B80918", Offset = "0x1B7C918", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60010A6")]
		[Address(RVA = "0x1B80920", Offset = "0x1B7C920", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003AE")]
	[field: Token(Token = "0x4000A79")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ModIdentifier? Mod
	{
		[CompilerGenerated]
		[Token(Token = "0x60010A7")]
		[Address(RVA = "0x1B80928", Offset = "0x1B7C928", Length = "0x18")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Mods.InstallModOptions)+18]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Mods.InstallModOptions)+28]
			_ = 0;
			return (ModIdentifier?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x60010A8")]
		[Address(RVA = "0x1B80940", Offset = "0x1B7C940", Length = "0x28")]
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

	[Token(Token = "0x170003AF")]
	[field: Token(Token = "0x4000A7A")]
	[field: FieldOffset(Offset = "0x38")]
	public bool RemoveAfterExit
	{
		[Token(Token = "0x60010A9")]
		[Address(RVA = "0x1B80968", Offset = "0x1B7C968", Length = "0x8")]
		get;
		[Token(Token = "0x60010AA")]
		[Address(RVA = "0x1B80970", Offset = "0x1B7C970", Length = "0x8")]
		set;
	}
}
