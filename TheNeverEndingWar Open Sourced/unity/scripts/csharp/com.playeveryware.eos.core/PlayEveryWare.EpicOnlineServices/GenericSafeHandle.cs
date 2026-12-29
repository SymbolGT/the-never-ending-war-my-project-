using System;
using System.Runtime.ConstrainedExecution;
using Cpp2ILInjected;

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
	}

	[Token(Token = "0x6000219")]
	[Address(RVA = "0x28D9A7C", Offset = "0x28D5A7C", Length = "0x10")]
	private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
	}

	[Token(Token = "0x600021A")]
	protected abstract void ReleaseHandle();

	[Token(Token = "0x600021B")]
	public abstract bool IsValid();

	[Token(Token = "0x600021C")]
	[Address(RVA = "0x28D9950", Offset = "0x28D5950", Length = "0x30")]
	protected virtual void Dispose(bool disposing)
	{
	}

	[Token(Token = "0x600021D")]
	[Address(RVA = "0x28D9AD8", Offset = "0x28D5AD8", Length = "0xC4")]
	~GenericSafeHandle()
	{
	}

	[Token(Token = "0x600021E")]
	[Address(RVA = "0x28D9B9C", Offset = "0x28D5B9C", Length = "0x6C")]
	public void Dispose()
	{
	}
}
