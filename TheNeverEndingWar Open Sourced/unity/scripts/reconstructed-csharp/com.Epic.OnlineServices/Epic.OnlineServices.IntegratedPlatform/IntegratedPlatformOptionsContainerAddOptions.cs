using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x2000555")]
public struct IntegratedPlatformOptionsContainerAddOptions
{
	[Token(Token = "0x1700054A")]
	[field: Token(Token = "0x4000E8B")]
	[field: FieldOffset(Offset = "0x0")]
	public unsafe Options? Options
	{
		[CompilerGenerated]
		[Token(Token = "0x60016C5")]
		[Address(RVA = "0x1B9C180", Offset = "0x1B98180", Length = "0xC")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.IntegratedPlatform.IntegratedPlatformOptionsContainerAddOptions)+10]
			_ = 0;
			return (Options?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x60016C6")]
		[Address(RVA = "0x1B9C18C", Offset = "0x1B9818C", Length = "0x1C")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			field = value;
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.IntegratedPlatform.Options>)+10]
			_ = 0;
			// not recovered: Method not found @1833880
		}
	}
}
