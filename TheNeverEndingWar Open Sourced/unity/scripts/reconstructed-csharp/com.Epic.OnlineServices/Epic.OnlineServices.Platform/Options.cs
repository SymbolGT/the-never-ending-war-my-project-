using System;
using System.Runtime.CompilerServices;
using Epic.OnlineServices.IntegratedPlatform;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x20007AB")]
public struct Options
{
	[Token(Token = "0x170007DB")]
	[field: Token(Token = "0x400153D")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr Reserved
	{
		[Token(Token = "0x6001FEF")]
		[Address(RVA = "0x1BC1F8C", Offset = "0x1BBDF8C", Length = "0x8")]
		get;
		[Token(Token = "0x6001FF0")]
		[Address(RVA = "0x1BC1F94", Offset = "0x1BBDF94", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007DC")]
	[field: Token(Token = "0x400153E")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String ProductId
	{
		[Token(Token = "0x6001FF1")]
		[Address(RVA = "0x1BC1F9C", Offset = "0x1BBDF9C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001FF2")]
		[Address(RVA = "0x1BC1FA4", Offset = "0x1BBDFA4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007DD")]
	[field: Token(Token = "0x400153F")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String SandboxId
	{
		[Token(Token = "0x6001FF3")]
		[Address(RVA = "0x1BC1FAC", Offset = "0x1BBDFAC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001FF4")]
		[Address(RVA = "0x1BC1FB4", Offset = "0x1BBDFB4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007DE")]
	[field: Token(Token = "0x4001540")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ClientCredentials ClientCredentials
	{
		[Token(Token = "0x6001FF5")]
		[Address(RVA = "0x1BC1FBC", Offset = "0x1BBDFBC", Length = "0xC")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001FF6")]
		[Address(RVA = "0x1BC1FC8", Offset = "0x1BBDFC8", Length = "0xC")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007DF")]
	[field: Token(Token = "0x4001541")]
	[field: FieldOffset(Offset = "0x28")]
	public bool IsServer
	{
		[Token(Token = "0x6001FF7")]
		[Address(RVA = "0x1BC1FD4", Offset = "0x1BBDFD4", Length = "0x8")]
		get;
		[Token(Token = "0x6001FF8")]
		[Address(RVA = "0x1BC1FDC", Offset = "0x1BBDFDC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007E0")]
	[field: Token(Token = "0x4001542")]
	[field: FieldOffset(Offset = "0x30")]
	public unsafe Utf8String EncryptionKey
	{
		[Token(Token = "0x6001FF9")]
		[Address(RVA = "0x1BC1FE4", Offset = "0x1BBDFE4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001FFA")]
		[Address(RVA = "0x1BC1FEC", Offset = "0x1BBDFEC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007E1")]
	[field: Token(Token = "0x4001543")]
	[field: FieldOffset(Offset = "0x38")]
	public unsafe Utf8String OverrideCountryCode
	{
		[Token(Token = "0x6001FFB")]
		[Address(RVA = "0x1BC1FF4", Offset = "0x1BBDFF4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001FFC")]
		[Address(RVA = "0x1BC1FFC", Offset = "0x1BBDFFC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007E2")]
	[field: Token(Token = "0x4001544")]
	[field: FieldOffset(Offset = "0x40")]
	public unsafe Utf8String OverrideLocaleCode
	{
		[Token(Token = "0x6001FFD")]
		[Address(RVA = "0x1BC2004", Offset = "0x1BBE004", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001FFE")]
		[Address(RVA = "0x1BC200C", Offset = "0x1BBE00C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007E3")]
	[field: Token(Token = "0x4001545")]
	[field: FieldOffset(Offset = "0x48")]
	public unsafe Utf8String DeploymentId
	{
		[Token(Token = "0x6001FFF")]
		[Address(RVA = "0x1BC2014", Offset = "0x1BBE014", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002000")]
		[Address(RVA = "0x1BC201C", Offset = "0x1BBE01C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007E4")]
	[field: Token(Token = "0x4001546")]
	[field: FieldOffset(Offset = "0x50")]
	public PlatformFlags Flags
	{
		[Token(Token = "0x6002001")]
		[Address(RVA = "0x1BC2024", Offset = "0x1BBE024", Length = "0x8")]
		get;
		[Token(Token = "0x6002002")]
		[Address(RVA = "0x1BC202C", Offset = "0x1BBE02C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007E5")]
	[field: Token(Token = "0x4001547")]
	[field: FieldOffset(Offset = "0x58")]
	public unsafe Utf8String CacheDirectory
	{
		[Token(Token = "0x6002003")]
		[Address(RVA = "0x1BC2034", Offset = "0x1BBE034", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002004")]
		[Address(RVA = "0x1BC203C", Offset = "0x1BBE03C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 88));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007E6")]
	[field: Token(Token = "0x4001548")]
	[field: FieldOffset(Offset = "0x60")]
	public uint TickBudgetInMilliseconds
	{
		[Token(Token = "0x6002005")]
		[Address(RVA = "0x1BC2044", Offset = "0x1BBE044", Length = "0x8")]
		get;
		[Token(Token = "0x6002006")]
		[Address(RVA = "0x1BC204C", Offset = "0x1BBE04C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007E7")]
	[field: Token(Token = "0x4001549")]
	[field: FieldOffset(Offset = "0x68")]
	public unsafe RTCOptions? RTCOptions
	{
		[CompilerGenerated]
		[Token(Token = "0x6002007")]
		[Address(RVA = "0x1BC2054", Offset = "0x1BBE054", Length = "0x10")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Platform.Options)+78]
			_ = 0;
			return (RTCOptions?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6002008")]
		[Address(RVA = "0x1BC2064", Offset = "0x1BBE064", Length = "0x10")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Platform.RTCOptions>)+10]
			_ = 0;
			field = value;
		}
	}

	[Token(Token = "0x170007E8")]
	[field: Token(Token = "0x400154A")]
	[field: FieldOffset(Offset = "0x88")]
	public unsafe IntegratedPlatformOptionsContainer IntegratedPlatformOptionsContainerHandle
	{
		[Token(Token = "0x6002009")]
		[Address(RVA = "0x1BC2074", Offset = "0x1BBE074", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600200A")]
		[Address(RVA = "0x1BC207C", Offset = "0x1BBE07C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 136));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007E9")]
	[field: Token(Token = "0x400154B")]
	[field: FieldOffset(Offset = "0x90")]
	public IntPtr SystemSpecificOptions
	{
		[Token(Token = "0x600200B")]
		[Address(RVA = "0x1BC2084", Offset = "0x1BBE084", Length = "0x8")]
		get;
		[Token(Token = "0x600200C")]
		[Address(RVA = "0x1BC208C", Offset = "0x1BBE08C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007EA")]
	[field: Token(Token = "0x400154C")]
	[field: FieldOffset(Offset = "0x98")]
	public double? TaskNetworkTimeoutSeconds
	{
		[Token(Token = "0x600200D")]
		[Address(RVA = "0x1BC2094", Offset = "0x1BBE094", Length = "0xC")]
		get;
		[Token(Token = "0x600200E")]
		[Address(RVA = "0x1BC20A0", Offset = "0x1BBE0A0", Length = "0x8")]
		set;
	}
}
