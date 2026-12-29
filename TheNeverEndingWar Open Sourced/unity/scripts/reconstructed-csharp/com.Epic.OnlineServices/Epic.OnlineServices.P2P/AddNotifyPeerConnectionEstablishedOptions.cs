using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200085F")]
public struct AddNotifyPeerConnectionEstablishedOptions
{
	[Token(Token = "0x170008BE")]
	[field: Token(Token = "0x400177F")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60022E9")]
		[Address(RVA = "0x1BCFB84", Offset = "0x1BCBB84", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60022EA")]
		[Address(RVA = "0x1BCFB8C", Offset = "0x1BCBB8C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008BF")]
	[field: Token(Token = "0x4001780")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe SocketId? SocketId
	{
		[CompilerGenerated]
		[Token(Token = "0x60022EB")]
		[Address(RVA = "0x1BCFB94", Offset = "0x1BCBB94", Length = "0x18")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.P2P.AddNotifyPeerConnectionEstablishedOptions)+18]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.P2P.AddNotifyPeerConnectionEstablishedOptions)+28]
			_ = 0;
			return (SocketId?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x60022EC")]
		[Address(RVA = "0x1BCFBAC", Offset = "0x1BCBBAC", Length = "0x28")]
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
