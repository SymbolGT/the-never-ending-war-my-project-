using System;
using System.Runtime.InteropServices;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200007D")]
public class SystemDynamicLibrary
{
	[Token(Token = "0x4000152")]
	private static SystemDynamicLibrary s_instance;

	[Token(Token = "0x4000153")]
	private const string DLLHBinaryName = "DynamicLibraryLoaderHelper_Android";

	[Token(Token = "0x4000154")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
	private IntPtr DLLHContex;

	[Token(Token = "0x17000038")]
	public static SystemDynamicLibrary Instance
	{
		[Token(Token = "0x6000267")]
		[Address(RVA = "0x1BDCC08", Offset = "0x1BD8C08", Length = "0x90")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE1550]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X0_v2+98]
			object obj3 = 0;
			SystemDynamicLibrary result = (SystemDynamicLibrary)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				object obj5 = new object();
				IntPtr intPtr = DLLH_create_context();
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v55 @ X8_v6+98]
				object obj7 = 0;
				obj7 = obj5;
				object obj8 = obj;
				// not recovered: Method not found @1833880
				object obj9 = obj;
				// not recovered: Unmanaged memory load: [v59 @ X8_v9+98]
				object obj10 = 0;
				result = (SystemDynamicLibrary)obj10;
			}
			return result;
		}
	}

	[PreserveSig]
	[Token(Token = "0x6000261")]
	[Address(RVA = "0x1BE8D5C", Offset = "0x1BE4D5C", Length = "0x60")]
	private static extern IntPtr DLLH_create_context();

	[PreserveSig]
	[Token(Token = "0x6000262")]
	[Address(RVA = "0x1BE8DBC", Offset = "0x1BE4DBC", Length = "0x78")]
	private static extern void DLLH_destroy_context(IntPtr context);

	[PreserveSig]
	[Token(Token = "0x6000263")]
	[Address(RVA = "0x1BE8E34", Offset = "0x1BE4E34", Length = "0xA4")]
	private static extern IntPtr DLLH_load_library_at_path(IntPtr ctx, string library_path);

	[PreserveSig]
	[Token(Token = "0x6000264")]
	[Address(RVA = "0x1BE8ED8", Offset = "0x1BE4ED8", Length = "0x88")]
	private static extern bool DLLH_unload_library_at_path(IntPtr ctx, IntPtr library_handle);

	[PreserveSig]
	[Token(Token = "0x6000265")]
	[Address(RVA = "0x1BE8F60", Offset = "0x1BE4F60", Length = "0xB4")]
	private static extern IntPtr DLLH_load_function_with_name(IntPtr ctx, IntPtr library_handle, string function);

	[Token(Token = "0x6000266")]
	[Address(RVA = "0x1BE9014", Offset = "0x1BE5014", Length = "0x20")]
	private SystemDynamicLibrary()
	{
		IntPtr dLLHContex = DLLH_create_context();
		DLLHContex = dLLHContex;
	}

	[Token(Token = "0x6000268")]
	[Address(RVA = "0x1BE9034", Offset = "0x1BE5034", Length = "0x8")]
	public static IntPtr GetHandleForModule(string moduleName)
	{
		return (IntPtr)0;
	}

	[Token(Token = "0x6000269")]
	[Address(RVA = "0x1BDCC98", Offset = "0x1BD8C98", Length = "0x8")]
	public IntPtr LoadLibraryAtPath(string libraryPath)
	{
		return DLLH_load_library_at_path(DLLHContex, libraryPath);
	}

	[Token(Token = "0x600026A")]
	[Address(RVA = "0x1BDCD14", Offset = "0x1BD8D14", Length = "0x8")]
	public bool UnloadLibrary(IntPtr libraryHandle)
	{
		return DLLH_unload_library_at_path(DLLHContex, libraryHandle);
	}

	[Token(Token = "0x600026B")]
	[Address(RVA = "0x1BDCEB0", Offset = "0x1BD8EB0", Length = "0x8")]
	public IntPtr LoadFunctionWithName(IntPtr libraryHandle, string functionName)
	{
		return DLLH_load_function_with_name(DLLHContex, libraryHandle, functionName);
	}
}
