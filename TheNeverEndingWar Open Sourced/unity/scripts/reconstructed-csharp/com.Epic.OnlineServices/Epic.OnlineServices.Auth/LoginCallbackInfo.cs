using System;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007D5")]
public struct LoginCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40015DC")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40015DD")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000810")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6002098")]
		[Address(RVA = "0x1BC4A94", Offset = "0x1BC0A94", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6002099")]
		[Address(RVA = "0x1BC4A9C", Offset = "0x1BC0A9C", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000811")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600209A")]
		[Address(RVA = "0x1BC4AA4", Offset = "0x1BC0AA4", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600209B")]
		[Address(RVA = "0x1BC4AAC", Offset = "0x1BC0AAC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000812")]
	[field: Token(Token = "0x40015DE")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x600209C")]
		[Address(RVA = "0x1BC4AB4", Offset = "0x1BC0AB4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600209D")]
		[Address(RVA = "0x1BC4ABC", Offset = "0x1BC0ABC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000813")]
	[field: Token(Token = "0x40015DF")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe PinGrantInfo? PinGrantInfo
	{
		[CompilerGenerated]
		[Token(Token = "0x600209E")]
		[Address(RVA = "0x1BC4AC4", Offset = "0x1BC0AC4", Length = "0x18")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Auth.LoginCallbackInfo)+28]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Auth.LoginCallbackInfo)+38]
			_ = 0;
			return (PinGrantInfo?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x600209F")]
		[Address(RVA = "0x1BC4ADC", Offset = "0x1BC0ADC", Length = "0x28")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Auth.PinGrantInfo>)+20]
			_ = 0;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Auth.PinGrantInfo>)+10]
			_ = 0;
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000814")]
	[field: Token(Token = "0x40015E0")]
	[field: FieldOffset(Offset = "0x40")]
	public unsafe ContinuanceToken ContinuanceToken
	{
		[Token(Token = "0x60020A0")]
		[Address(RVA = "0x1BC4B04", Offset = "0x1BC0B04", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60020A1")]
		[Address(RVA = "0x1BC4B0C", Offset = "0x1BC0B0C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000815")]
	[field: Token(Token = "0x40015E1")]
	[field: FieldOffset(Offset = "0x48")]
	public unsafe AccountFeatureRestrictedInfo? AccountFeatureRestrictedInfo_DEPRECATED
	{
		[Token(Token = "0x60020A2")]
		[Address(RVA = "0x1BC4B14", Offset = "0x1BC0B14", Length = "0xC")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60020A3")]
		[Address(RVA = "0x1BC4B20", Offset = "0x1BC0B20", Length = "0x14")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80));
			IntPtr intPtr = default;
			obj = (nint)intPtr;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000816")]
	[field: Token(Token = "0x40015E2")]
	[field: FieldOffset(Offset = "0x58")]
	public unsafe EpicAccountId SelectedAccountId_DEPRECATED
	{
		[Token(Token = "0x60020A4")]
		[Address(RVA = "0x1BC4B34", Offset = "0x1BC0B34", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60020A5")]
		[Address(RVA = "0x1BC4B3C", Offset = "0x1BC0B3C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 88));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60020A6")]
	[Address(RVA = "0x1BC4B44", Offset = "0x1BC0B44", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60020A7")]
	[Address(RVA = "0x1BC4B4C", Offset = "0x1BC0B4C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
