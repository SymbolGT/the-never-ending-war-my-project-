using System;
using System.Runtime.ConstrainedExecution;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200006B")]
public abstract class GenericSafeHandle<HandleType> : CriticalFinalizerObject, IDisposable
{
	[Token(Token = "0x4000131")]
	[FieldOffset(Offset = "0x0")]
	protected HandleType handleObject;

	[Token(Token = "0x4000132")]
	[FieldOffset(Offset = "0x0")]
	private bool disposedValue;

	[Token(Token = "0x6000218")]
	[Address(RVA = "0x28D98AC", Offset = "0x28D58AC", Length = "0xA4")]
	public GenericSafeHandle(HandleType handle)
	{
		// not recovered: Unmanaged memory load: [3CE8110]
		object obj = 0;
		base._002Ector();
		handleObject = handle;
		AppDomain currentDomain = AppDomain.CurrentDomain;
		// not recovered: Unmanaged memory load: [v52 @ X8_v4 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.GenericSafeHandle`1::.ctor>)+18]
		UnhandledExceptionEventHandler unhandledExceptionEventHandler = new UnhandledExceptionEventHandler(this, (IntPtr)0);
		nint num = 0;
		// not recovered: Unmanaged memory load: [v52 @ X8_v4 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.GenericSafeHandle`1::.ctor>)+18]
		unhandledExceptionEventHandler._002Ector(this, (IntPtr)0);
		currentDomain.UnhandledException += unhandledExceptionEventHandler;
	}

	[Token(Token = "0x6000219")]
	[Address(RVA = "0x28D9A7C", Offset = "0x28D5A7C", Length = "0x10")]
	private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		nint num = (nint)this;
		// not recovered: Unmanaged memory load: [v0 @ X8_v1 (Il2CppClass<PlayEveryWare.EpicOnlineServices.GenericSafeHandle`1<HandleType>>)+1A0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v0 @ X8_v1 (Il2CppClass<PlayEveryWare.EpicOnlineServices.GenericSafeHandle`1<HandleType>>)+1A8]
		object obj2 = 0;
		// not recovered: Indirect jump: v3 @ X3_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600021A")]
	protected abstract void ReleaseHandle();

	[Token(Token = "0x600021B")]
	public abstract bool IsValid();

	[Token(Token = "0x600021C")]
	[Address(RVA = "0x28D9950", Offset = "0x28D5950", Length = "0x30")]
	protected virtual void Dispose(bool disposing)
	{
		if (~(disposedValue ? 1u : 0u) != 0)
		{
			nint num = (nint)this;
			// not recovered: Indirect call: [v7 @ X8_v2 (Il2CppClass<PlayEveryWare.EpicOnlineServices.GenericSafeHandle`1<HandleType>>)+180] (should have been resolved before IL gen)
			disposedValue = true;
		}
	}

	[Token(Token = "0x600021D")]
	[Address(RVA = "0x28D9AD8", Offset = "0x28D5AD8", Length = "0xC4")]
	unsafe ~GenericSafeHandle()
	{
		nint num = (nint)this;
		// not recovered: Indirect call: [v4 @ X9_v1 (Il2CppClass<PlayEveryWare.EpicOnlineServices.GenericSafeHandle`1<HandleType>>)+1A0] (should have been resolved before IL gen)
		object obj = 0;
		object obj2 = 0;
		OutOfMemoryException ex = null;
		object obj4 = default;
		object obj7 = default;
		while (true)
		{
			object obj3 = (object)(&obj4);
			OutOfMemoryException ex2;
			if (obj3 != null)
			{
				((CriticalFinalizerObject)obj3).Finalize();
				bool flag = ex == null;
				object obj5 = !flag;
				obj = 0;
				if (obj5 == null)
				{
					bool flag2 = obj2 == null;
					object obj6 = !flag2;
					ex2 = ex;
					obj = 0;
					if (obj6 == null)
					{
						return;
					}
					goto IL_00bb;
				}
			}
			else
			{
				NullReferenceException ex3 = new NullReferenceException();
			}
			ex2 = new OutOfMemoryException();
			goto IL_00bb;
			IL_00bb:
			// not recovered: Method not found @186C100
			if ((nint)obj == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj2 = 1;
				continue;
			}
			if ((nint)obj != 1)
			{
				break;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			ex = (OutOfMemoryException)obj7;
		}
		// not recovered: Method not found @1652614
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x600021E")]
	[Address(RVA = "0x28D9B9C", Offset = "0x28D5B9C", Length = "0x6C")]
	public void Dispose()
	{
		nint num = (nint)this;
		// not recovered: Indirect call: [v38 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.GenericSafeHandle`1<HandleType>>)+1A0] (should have been resolved before IL gen)
		GC.SuppressFinalize(this);
	}
}
