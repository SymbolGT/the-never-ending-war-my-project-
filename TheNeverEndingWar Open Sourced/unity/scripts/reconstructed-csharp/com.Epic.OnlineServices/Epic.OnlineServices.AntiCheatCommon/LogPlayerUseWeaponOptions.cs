using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200073B")]
public struct LogPlayerUseWeaponOptions
{
	[Token(Token = "0x17000767")]
	[field: Token(Token = "0x40013E4")]
	[field: FieldOffset(Offset = "0x0")]
	public unsafe LogPlayerUseWeaponData? UseWeaponData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001E30")]
		[Address(RVA = "0x1BBB11C", Offset = "0x1BB711C", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.AntiCheatCommon.LogPlayerUseWeaponOptions)+10]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.AntiCheatCommon.LogPlayerUseWeaponOptions)+20]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.AntiCheatCommon.LogPlayerUseWeaponOptions)+30]
			_ = 0;
			return (LogPlayerUseWeaponData?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6001E31")]
		[Address(RVA = "0x1BBB130", Offset = "0x1BB7130", Length = "0x24")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.AntiCheatCommon.LogPlayerUseWeaponData>)+20]
			_ = 0;
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.AntiCheatCommon.LogPlayerUseWeaponData>)+30]
			_ = 0;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			field = value;
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.AntiCheatCommon.LogPlayerUseWeaponData>)+10]
			_ = 0;
			// not recovered: Method not found @1833880
		}
	}
}
