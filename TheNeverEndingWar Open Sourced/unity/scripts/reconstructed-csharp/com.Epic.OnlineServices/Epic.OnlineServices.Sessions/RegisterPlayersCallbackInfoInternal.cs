using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200016D")]
internal struct RegisterPlayersCallbackInfoInternal : ICallbackInfoInternal, IGettable<RegisterPlayersCallbackInfo>
{
	[Token(Token = "0x40004AA")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x40004AB")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40004AC")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_RegisteredPlayers;

	[Token(Token = "0x40004AD")]
	[FieldOffset(Offset = "0x18")]
	private uint m_RegisteredPlayersCount;

	[Token(Token = "0x40004AE")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_SanctionedPlayers;

	[Token(Token = "0x40004AF")]
	[FieldOffset(Offset = "0x28")]
	private uint m_SanctionedPlayersCount;

	[Token(Token = "0x1700013D")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60007EF")]
		[Address(RVA = "0x1B5ADC8", Offset = "0x1B56DC8", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x60007F0")]
	[Address(RVA = "0x1B5ADD0", Offset = "0x1B56DD0", Length = "0xFC")]
	public unsafe void Get(out RegisterPlayersCallbackInfo other)
	{
		other.ResultCode__BackingField = Result.Success;
		other.RegisteredPlayers__BackingField = null;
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
		// not recovered: Method not found @1EA4F08
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
	}
}
