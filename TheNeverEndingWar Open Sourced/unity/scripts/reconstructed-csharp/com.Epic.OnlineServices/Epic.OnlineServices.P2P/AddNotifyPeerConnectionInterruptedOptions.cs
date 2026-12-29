using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000861")]
public struct AddNotifyPeerConnectionInterruptedOptions
{
	[Token(Token = "0x170008C0")]
	[field: Token(Token = "0x4001784")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60022EF")]
		[Address(RVA = "0x1BCFC38", Offset = "0x1BCBC38", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60022F0")]
		[Address(RVA = "0x1BCFC40", Offset = "0x1BCBC40", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008C1")]
	[field: Token(Token = "0x4001785")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe SocketId? SocketId
	{
		[CompilerGenerated]
		[Token(Token = "0x60022F1")]
		[Address(RVA = "0x1BCFC48", Offset = "0x1BCBC48", Length = "0x18")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.P2P.AddNotifyPeerConnectionInterruptedOptions)+18]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.P2P.AddNotifyPeerConnectionInterruptedOptions)+28]
			_ = 0;
			return (SocketId?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x60022F2")]
		[Address(RVA = "0x1BCFC60", Offset = "0x1BCBC60", Length = "0x28")]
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
