using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001BF")]
internal struct UnregisterPlayersCallbackInfoInternal : ICallbackInfoInternal, IGettable<UnregisterPlayersCallbackInfo>
{
	[Token(Token = "0x40005AB")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40005AC")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40005AD")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_UnregisteredPlayers;

	[Token(Token = "0x40005AE")]
	[FieldOffset(Offset = "0x18")]
	private uint m_UnregisteredPlayersCount;

	[Token(Token = "0x17000192")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600092A")]
		[Address(RVA = "0x1B60998", Offset = "0x1B5C998", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x600092B")]
	[Address(RVA = "0x1B609A0", Offset = "0x1B5C9A0", Length = "0xD8")]
	public unsafe void Get(out UnregisterPlayersCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.UnregisteredPlayers__BackingField = null;
		other.ResultCode__BackingField = Result.Success;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CDC860]
		object obj = 0;
		Helper.Get(m_ClientData, out object to);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj2 = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA4F08
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
	}
}
