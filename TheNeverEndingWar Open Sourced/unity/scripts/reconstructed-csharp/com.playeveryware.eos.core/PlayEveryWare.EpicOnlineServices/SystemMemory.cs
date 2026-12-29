using System;
using System.Runtime.InteropServices;
using AOT;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200007E")]
public class SystemMemory
{
	[StructLayout((LayoutKind)0, Pack = 8, Size = 8)]
	[Token(Token = "0x200007F")]
	public struct MemCounters
	{
		[Token(Token = "0x4000156")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public long currentMemoryAllocatedInBytes;
	}

	[Token(Token = "0x2000080")]
	public delegate IntPtr EOS_GenericAlignAlloc(UIntPtr sizeInBytes, UIntPtr alignmentInBytes);

	[Token(Token = "0x2000081")]
	public delegate IntPtr EOS_GenericAlignRealloc(IntPtr ptr, UIntPtr sizeInBytes, UIntPtr alignmentInBytes);

	[Token(Token = "0x2000082")]
	public delegate void EOS_GenericFree(IntPtr ptr);

	[Token(Token = "0x4000155")]
	private const string DLLHBinaryName = "DynamicLibraryLoaderHelper";

	[AOT.MonoPInvokeCallback(typeof(EOS_GenericAlignAlloc))]
	[Token(Token = "0x600026C")]
	[Address(RVA = "0x1BE9040", Offset = "0x1BE5040", Length = "0x8")]
	public static IntPtr GenericAlignAlloc(UIntPtr sizeInBytes, UIntPtr alignmentInBytes)
	{
		return (IntPtr)0;
	}

	[AOT.MonoPInvokeCallback(typeof(EOS_GenericAlignRealloc))]
	[Token(Token = "0x600026D")]
	[Address(RVA = "0x1BE9048", Offset = "0x1BE5048", Length = "0x8")]
	public static IntPtr GenericAlignRealloc(IntPtr ptr, UIntPtr sizeInBytes, UIntPtr alignmentInBytes)
	{
		return (IntPtr)0;
	}

	[AOT.MonoPInvokeCallback(typeof(EOS_GenericFree))]
	[Token(Token = "0x600026E")]
	[Address(RVA = "0x1BE903C", Offset = "0x1BE503C", Length = "0x4")]
	public static void GenericFree(IntPtr ptr)
	{
	}

	[Token(Token = "0x600026F")]
	[Address(RVA = "0x1BE9050", Offset = "0x1BE5050", Length = "0x10")]
	public unsafe static void GetAllocatorFunctions(out IntPtr alloc, out IntPtr realloc, out IntPtr free)
	{
		alloc.m_value = (void*)unchecked((nint)null);
		realloc.m_value = (void*)unchecked((nint)null);
		free.m_value = (void*)unchecked((nint)null);
	}

	[Token(Token = "0x6000270")]
	[Address(RVA = "0x1BE9060", Offset = "0x1BE5060", Length = "0x8")]
	public SystemMemory()
	{
	}
}
