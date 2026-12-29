using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000609")]
internal struct QueryOwnershipBySandboxIdsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryOwnershipBySandboxIdsCallbackInfo>
{
	[Token(Token = "0x400109E")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x400109F")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40010A0")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40010A1")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_SandboxIdItemOwnerships;

	[Token(Token = "0x40010A2")]
	[FieldOffset(Offset = "0x20")]
	private uint m_SandboxIdItemOwnershipsCount;

	[Token(Token = "0x17000622")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600199E")]
		[Address(RVA = "0x1BA7D30", Offset = "0x1BA3D30", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x600199F")]
	[Address(RVA = "0x1BA7D38", Offset = "0x1BA3D38", Length = "0x110")]
	public unsafe void Get(out QueryOwnershipBySandboxIdsCallbackInfo other)
	{
		other.ResultCode__BackingField = Result.Success;
		other.LocalUserId__BackingField = null;
		other.ResultCode__BackingField = m_ResultCode;
		// not recovered: Unmanaged memory load: [3CDBC28]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDF678]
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
		Helper.Get<SandboxIdItemOwnershipInternal, SandboxIdItemOwnership>(m_SandboxIdItemOwnerships, out var to2, m_SandboxIdItemOwnershipsCount, isArrayItemAllocated: false);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj6 = to2;
		// not recovered: Method not found @1833880
	}
}
