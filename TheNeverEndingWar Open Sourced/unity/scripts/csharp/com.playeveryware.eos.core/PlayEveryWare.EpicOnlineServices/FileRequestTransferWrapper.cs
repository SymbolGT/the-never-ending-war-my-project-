using System;
using Cpp2ILInjected;
using Epic.OnlineServices;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000064")]
public abstract class FileRequestTransferWrapper<T> : IFileTransferRequest, IDisposable where T : class
{
	[Token(Token = "0x4000125")]
	[FieldOffset(Offset = "0x0")]
	protected T _instance;

	[Token(Token = "0x4000126")]
	[FieldOffset(Offset = "0x0")]
	private bool _disposed;

	[Token(Token = "0x60001F2")]
	[Address(RVA = "0x288B3E0", Offset = "0x28873E0", Length = "0x30")]
	protected FileRequestTransferWrapper(T instance)
	{
	}

	[Token(Token = "0x60001F3")]
	[Address(RVA = "0x288B410", Offset = "0x2887410", Length = "0xB8")]
	~FileRequestTransferWrapper()
	{
	}

	[Token(Token = "0x60001F4")]
	[Address(RVA = "0x288B4C8", Offset = "0x28874C8", Length = "0x24")]
	public static bool operator ==(FileRequestTransferWrapper<T> wrapper, object obj)
	{
		return false;
	}

	[Token(Token = "0x60001F5")]
	[Address(RVA = "0x288B4EC", Offset = "0x28874EC", Length = "0x38")]
	public static bool operator !=(FileRequestTransferWrapper<T> wrapper, object obj)
	{
		return false;
	}

	[Token(Token = "0x60001F6")]
	[Address(RVA = "0x288B524", Offset = "0x2887524", Length = "0x64")]
	public override bool Equals(object obj)
	{
		return false;
	}

	[Token(Token = "0x60001F7")]
	[Address(RVA = "0x288B588", Offset = "0x2887588", Length = "0x18")]
	public override int GetHashCode()
	{
		return 0;
	}

	[Token(Token = "0x60001F8")]
	public abstract Result CancelRequest();

	[Token(Token = "0x60001F9")]
	public abstract void Release();

	[Token(Token = "0x60001FA")]
	[Address(RVA = "0x288B5A0", Offset = "0x28875A0", Length = "0x7C")]
	public void Dispose()
	{
	}

	[Token(Token = "0x60001FB")]
	[Address(RVA = "0x288B61C", Offset = "0x288761C", Length = "0x3C")]
	protected void Dispose(bool disposing)
	{
	}
}
