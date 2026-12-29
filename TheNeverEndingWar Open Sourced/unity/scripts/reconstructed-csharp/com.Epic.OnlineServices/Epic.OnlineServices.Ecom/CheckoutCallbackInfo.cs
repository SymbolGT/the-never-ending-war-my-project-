using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005A4")]
public struct CheckoutCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000F72")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000F73")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170005B6")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x600181D")]
		[Address(RVA = "0x1BA0F60", Offset = "0x1B9CF60", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600181E")]
		[Address(RVA = "0x1BA0F68", Offset = "0x1B9CF68", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170005B7")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600181F")]
		[Address(RVA = "0x1BA0F70", Offset = "0x1B9CF70", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001820")]
		[Address(RVA = "0x1BA0F78", Offset = "0x1B9CF78", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005B8")]
	[field: Token(Token = "0x4000F74")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001821")]
		[Address(RVA = "0x1BA0F80", Offset = "0x1B9CF80", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001822")]
		[Address(RVA = "0x1BA0F88", Offset = "0x1B9CF88", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005B9")]
	[field: Token(Token = "0x4000F75")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String TransactionId
	{
		[Token(Token = "0x6001823")]
		[Address(RVA = "0x1BA0F90", Offset = "0x1B9CF90", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001824")]
		[Address(RVA = "0x1BA0F98", Offset = "0x1B9CF98", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005BA")]
	[field: Token(Token = "0x4000F76")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String CTCToken
	{
		[Token(Token = "0x6001825")]
		[Address(RVA = "0x1BA0FA0", Offset = "0x1B9CFA0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001826")]
		[Address(RVA = "0x1BA0FA8", Offset = "0x1B9CFA8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005BB")]
	[field: Token(Token = "0x4000F77")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe Utf8String CTCTokenType
	{
		[Token(Token = "0x6001827")]
		[Address(RVA = "0x1BA0FB0", Offset = "0x1B9CFB0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001828")]
		[Address(RVA = "0x1BA0FB8", Offset = "0x1B9CFB8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170005BC")]
	[field: Token(Token = "0x4000F78")]
	[field: FieldOffset(Offset = "0x30")]
	public unsafe Utf8String CatalogRegion
	{
		[Token(Token = "0x6001829")]
		[Address(RVA = "0x1BA0FC0", Offset = "0x1B9CFC0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600182A")]
		[Address(RVA = "0x1BA0FC8", Offset = "0x1B9CFC8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600182B")]
	[Address(RVA = "0x1BA0FD0", Offset = "0x1B9CFD0", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600182C")]
	[Address(RVA = "0x1BA0FD8", Offset = "0x1B9CFD8", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
