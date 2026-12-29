using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200012F")]
internal struct JoinSessionAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinSessionAcceptedCallbackInfo>
{
	[Token(Token = "0x400046A")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400046B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400046C")]
	[FieldOffset(Offset = "0x10")]
	private ulong m_UiEventId;

	[Token(Token = "0x17000118")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000719")]
		[Address(RVA = "0x1B55EE4", Offset = "0x1B51EE4", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x600071A")]
	[Address(RVA = "0x1B55EEC", Offset = "0x1B51EEC", Length = "0xD0")]
	public unsafe void Get(out JoinSessionAcceptedCallbackInfo other)
	{
		other.LocalUserId__BackingField = null;
		other.UiEventId__BackingField = 0uL;
		other.ClientData__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		_ = m_UiEventId;
	}
}
