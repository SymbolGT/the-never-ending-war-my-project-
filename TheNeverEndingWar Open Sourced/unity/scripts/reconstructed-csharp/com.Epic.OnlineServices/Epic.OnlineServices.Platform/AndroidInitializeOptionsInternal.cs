using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x2000799")]
internal struct AndroidInitializeOptionsInternal : ISettable<AndroidInitializeOptions>, IDisposable
{
	[Token(Token = "0x40014DA")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40014DB")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AllocateMemoryFunction;

	[Token(Token = "0x40014DC")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ReallocateMemoryFunction;

	[Token(Token = "0x40014DD")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ReleaseMemoryFunction;

	[Token(Token = "0x40014DE")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ProductName;

	[Token(Token = "0x40014DF")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_ProductVersion;

	[Token(Token = "0x40014E0")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_Reserved;

	[Token(Token = "0x40014E1")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_SystemInitializeOptions;

	[Token(Token = "0x40014E2")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_OverrideThreadAffinity;

	[Token(Token = "0x6001F7C")]
	[Address(RVA = "0x1BBFA38", Offset = "0x1BBBA38", Length = "0x18C")]
	public unsafe void Set(ref AndroidInitializeOptions other)
	{
		Dispose();
		m_ApiVersion = 5;
		m_AllocateMemoryFunction = other.AllocateMemoryFunction__BackingField;
		m_ReallocateMemoryFunction = other.ReallocateMemoryFunction__BackingField;
		m_ReleaseMemoryFunction = other.ReleaseMemoryFunction__BackingField;
		Helper.Set(other.ProductName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AndroidInitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Set(other.ProductVersion__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AndroidInitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
		ref IntPtr reference = ref System.Runtime.CompilerServices.Unsafe.As<AndroidInitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
		reference.m_value = (void*)other.Reserved__BackingField;
		bool flag = other.Reserved__BackingField == (IntPtr)0;
		object obj = !flag;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD4B30]
			object obj2 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			int[] array = default;
			if (array.Length != 0)
			{
				bool flag2 = array.Length == 1;
				array[0] = 1;
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [3CE03C0]
					object obj3 = 0;
					array[1] = 1;
					Helper.Set(array, ref reference, isArrayItemAllocated: false);
					goto IL_0138;
				}
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			throw new NullReferenceException();
		}
		goto IL_0138;
		IL_0138:
		object obj4 = default;
		Helper.Set<AndroidInitializeOptionsSystemInitializeOptions, AndroidInitializeOptionsSystemInitializeOptionsInternal>((AndroidInitializeOptionsSystemInitializeOptions?)(object)(&obj4), ref System.Runtime.CompilerServices.Unsafe.As<AndroidInitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56)));
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 80));
		// not recovered: Method not found @3AE3D60
		object obj6 = default;
		Helper.Set<InitializeThreadAffinity, InitializeThreadAffinityInternal>((InitializeThreadAffinity?)(object)(&obj6), ref System.Runtime.CompilerServices.Unsafe.As<AndroidInitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64)));
	}

	[Token(Token = "0x6001F7D")]
	[Address(RVA = "0x1BBFBC4", Offset = "0x1BBBBC4", Length = "0x88")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AndroidInitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AndroidInitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AndroidInitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AndroidInitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AndroidInitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64)));
	}
}
