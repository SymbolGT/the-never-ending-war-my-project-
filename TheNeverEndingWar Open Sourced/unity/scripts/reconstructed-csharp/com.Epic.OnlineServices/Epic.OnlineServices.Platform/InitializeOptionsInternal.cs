using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x20007A7")]
internal struct InitializeOptionsInternal : ISettable<InitializeOptions>, IDisposable
{
	[Token(Token = "0x400151D")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400151E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AllocateMemoryFunction;

	[Token(Token = "0x400151F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ReallocateMemoryFunction;

	[Token(Token = "0x4001520")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ReleaseMemoryFunction;

	[Token(Token = "0x4001521")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ProductName;

	[Token(Token = "0x4001522")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_ProductVersion;

	[Token(Token = "0x4001523")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_Reserved;

	[Token(Token = "0x4001524")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_SystemInitializeOptions;

	[Token(Token = "0x4001525")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_OverrideThreadAffinity;

	[Token(Token = "0x6001FD9")]
	[Address(RVA = "0x1BBFFC8", Offset = "0x1BBBFC8", Length = "0x168")]
	public unsafe void Set(ref InitializeOptions other)
	{
		Dispose();
		m_ApiVersion = 5;
		m_AllocateMemoryFunction = other.AllocateMemoryFunction__BackingField;
		m_ReallocateMemoryFunction = other.ReallocateMemoryFunction__BackingField;
		m_ReleaseMemoryFunction = other.ReleaseMemoryFunction__BackingField;
		Helper.Set(other.ProductName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<InitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Set(other.ProductVersion__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<InitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
		ref IntPtr reference = ref System.Runtime.CompilerServices.Unsafe.As<InitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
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
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 56));
		m_SystemInitializeOptions = other.SystemInitializeOptions__BackingField;
		// not recovered: Method not found @3AE3D60
		object obj5 = default;
		Helper.Set<InitializeThreadAffinity, InitializeThreadAffinityInternal>((InitializeThreadAffinity?)(object)(&obj5), ref System.Runtime.CompilerServices.Unsafe.As<InitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64)));
	}

	[Token(Token = "0x6001FDA")]
	[Address(RVA = "0x1BC1E1C", Offset = "0x1BBDE1C", Length = "0x88")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<InitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<InitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<InitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<InitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<InitializeOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64)));
	}
}
