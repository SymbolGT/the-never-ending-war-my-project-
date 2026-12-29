using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000671")]
internal struct SendCustomInviteCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendCustomInviteCallbackInfo>
{
	[Token(Token = "0x4001170")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4001171")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4001172")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001173")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserIds;

	[Token(Token = "0x4001174")]
	[FieldOffset(Offset = "0x20")]
	private uint m_TargetUserIdsCount;

	[Token(Token = "0x17000686")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001B24")]
		[Address(RVA = "0x1BAE918", Offset = "0x1BAA918", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001B25")]
	[Address(RVA = "0x1BAE920", Offset = "0x1BAA920", Length = "0x10C")]
	public unsafe void Get(out SendCustomInviteCallbackInfo other)
	{
		other.ResultCode__BackingField = Result.Success;
		other.LocalUserId__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDC860]
		object obj2 = 0;
		Helper.Get(m_ClientData, out object to);
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj3 = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA4F08
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		object obj7 = default;
		obj6 = obj7;
		// not recovered: Method not found @1833880
	}
}
