using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Reports;

[Token(Token = "0x20001E5")]
public struct SendPlayerBehaviorReportOptions
{
	[Token(Token = "0x170001B7")]
	[field: Token(Token = "0x400060C")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId ReporterUserId
	{
		[Token(Token = "0x60009AC")]
		[Address(RVA = "0x1B62A10", Offset = "0x1B5EA10", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60009AD")]
		[Address(RVA = "0x1B62A18", Offset = "0x1B5EA18", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001B8")]
	[field: Token(Token = "0x400060D")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId ReportedUserId
	{
		[Token(Token = "0x60009AE")]
		[Address(RVA = "0x1B62A20", Offset = "0x1B5EA20", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60009AF")]
		[Address(RVA = "0x1B62A28", Offset = "0x1B5EA28", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001B9")]
	[field: Token(Token = "0x400060E")]
	[field: FieldOffset(Offset = "0x10")]
	public PlayerReportsCategory Category
	{
		[Token(Token = "0x60009B0")]
		[Address(RVA = "0x1B62A30", Offset = "0x1B5EA30", Length = "0x8")]
		get;
		[Token(Token = "0x60009B1")]
		[Address(RVA = "0x1B62A38", Offset = "0x1B5EA38", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001BA")]
	[field: Token(Token = "0x400060F")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String Message
	{
		[Token(Token = "0x60009B2")]
		[Address(RVA = "0x1B62A40", Offset = "0x1B5EA40", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60009B3")]
		[Address(RVA = "0x1B62A48", Offset = "0x1B5EA48", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001BB")]
	[field: Token(Token = "0x4000610")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String Context
	{
		[Token(Token = "0x60009B4")]
		[Address(RVA = "0x1B62A50", Offset = "0x1B5EA50", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60009B5")]
		[Address(RVA = "0x1B62A58", Offset = "0x1B5EA58", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
