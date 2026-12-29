using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000863")]
public struct AddNotifyPeerConnectionRequestOptions
{
	[Token(Token = "0x170008C2")]
	[field: Token(Token = "0x4001789")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60022F5")]
		[Address(RVA = "0x1BCFCEC", Offset = "0x1BCBCEC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60022F6")]
		[Address(RVA = "0x1BCFCF4", Offset = "0x1BCBCF4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008C3")]
	[field: Token(Token = "0x400178A")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe SocketId? SocketId
	{
		[CompilerGenerated]
		[Token(Token = "0x60022F7")]
		[Address(RVA = "0x1BCFCFC", Offset = "0x1BCBCFC", Length = "0x18")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.P2P.AddNotifyPeerConnectionRequestOptions)+18]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.P2P.AddNotifyPeerConnectionRequestOptions)+28]
			_ = 0;
			return (SocketId?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x60022F8")]
		[Address(RVA = "0x1BCFD14", Offset = "0x1BCBD14", Length = "0x28")]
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
