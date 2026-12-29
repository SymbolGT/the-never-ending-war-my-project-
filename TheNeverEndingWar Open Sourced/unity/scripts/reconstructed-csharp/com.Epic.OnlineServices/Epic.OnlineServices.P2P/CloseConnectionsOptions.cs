using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000869")]
public struct CloseConnectionsOptions
{
	[Token(Token = "0x170008CA")]
	[field: Token(Token = "0x400179C")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x600230B")]
		[Address(RVA = "0x1BCFF30", Offset = "0x1BCBF30", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600230C")]
		[Address(RVA = "0x1BCFF38", Offset = "0x1BCBF38", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008CB")]
	[field: Token(Token = "0x400179D")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe SocketId? SocketId
	{
		[CompilerGenerated]
		[Token(Token = "0x600230D")]
		[Address(RVA = "0x1BCFF40", Offset = "0x1BCBF40", Length = "0x18")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.P2P.CloseConnectionsOptions)+18]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.P2P.CloseConnectionsOptions)+28]
			_ = 0;
			return (SocketId?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x600230E")]
		[Address(RVA = "0x1BCFF58", Offset = "0x1BCBF58", Length = "0x28")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.P2P.SocketId>)+20]
			_ = 0;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.P2P.SocketId>)+10]
			_ = 0;
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
