using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200073D")]
public struct OnClientActionRequiredCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40013E7")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000768")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001E34")]
		[Address(RVA = "0x1BBB1AC", Offset = "0x1BB71AC", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001E35")]
		[Address(RVA = "0x1BBB1B4", Offset = "0x1BB71B4", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000769")]
	[field: Token(Token = "0x40013E8")]
	[field: FieldOffset(Offset = "0x8")]
	public IntPtr ClientHandle
	{
		[Token(Token = "0x6001E36")]
		[Address(RVA = "0x1BBB1BC", Offset = "0x1BB71BC", Length = "0x8")]
		get;
		[Token(Token = "0x6001E37")]
		[Address(RVA = "0x1BBB1C4", Offset = "0x1BB71C4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700076A")]
	[field: Token(Token = "0x40013E9")]
	[field: FieldOffset(Offset = "0x10")]
	public AntiCheatCommonClientAction ClientAction
	{
		[Token(Token = "0x6001E38")]
		[Address(RVA = "0x1BBB1CC", Offset = "0x1BB71CC", Length = "0x8")]
		get;
		[Token(Token = "0x6001E39")]
		[Address(RVA = "0x1BBB1D4", Offset = "0x1BB71D4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700076B")]
	[field: Token(Token = "0x40013EA")]
	[field: FieldOffset(Offset = "0x14")]
	public AntiCheatCommonClientActionReason ActionReasonCode
	{
		[Token(Token = "0x6001E3A")]
		[Address(RVA = "0x1BBB1DC", Offset = "0x1BB71DC", Length = "0x8")]
		get;
		[Token(Token = "0x6001E3B")]
		[Address(RVA = "0x1BBB1E4", Offset = "0x1BB71E4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700076C")]
	[field: Token(Token = "0x40013EB")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String ActionReasonDetailsString
	{
		[Token(Token = "0x6001E3C")]
		[Address(RVA = "0x1BBB1EC", Offset = "0x1BB71EC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001E3D")]
		[Address(RVA = "0x1BBB1F4", Offset = "0x1BB71F4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001E3E")]
	[Address(RVA = "0x1BBB1FC", Offset = "0x1BB71FC", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001E3F")]
	[Address(RVA = "0x1BBB204", Offset = "0x1BB7204", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
