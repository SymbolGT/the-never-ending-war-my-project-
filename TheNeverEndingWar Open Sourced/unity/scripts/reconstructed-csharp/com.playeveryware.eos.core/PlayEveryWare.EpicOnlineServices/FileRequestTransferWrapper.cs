using System;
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
		object obj = this + 16;
		obj = instance;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60001F3")]
	[Address(RVA = "0x288B410", Offset = "0x2887410", Length = "0xB8")]
	unsafe ~FileRequestTransferWrapper()
	{
		// not recovered: Method not found @288B5A0
		object obj = 0;
		OutOfMemoryException ex = null;
		object obj3 = default;
		nint num = default;
		object obj6 = default;
		while (true)
		{
			object obj2 = (object)(&obj3);
			OutOfMemoryException ex2;
			if (obj2 != null)
			{
				obj2.Finalize();
				bool flag = ex == null;
				object obj4 = !flag;
				num = unchecked((nint)null);
				if (obj4 == null)
				{
					bool flag2 = obj == null;
					object obj5 = !flag2;
					num = unchecked((nint)null);
					ex2 = ex;
					if (obj5 == null)
					{
						break;
					}
					goto IL_00ca;
				}
			}
			else
			{
				NullReferenceException ex3 = new NullReferenceException();
			}
			ex2 = new OutOfMemoryException();
			goto IL_00ca;
			IL_00ca:
			// not recovered: Method not found @186C100
			switch ((long)num)
			{
			case 2L:
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj = 1;
				break;
			case 1L:
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				ex = (OutOfMemoryException)obj6;
				break;
			default:
				// not recovered: Method not found @1603254
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
		}
	}

	[Token(Token = "0x60001F4")]
	[Address(RVA = "0x288B4C8", Offset = "0x28874C8", Length = "0x24")]
	public static bool operator ==(FileRequestTransferWrapper<T> wrapper, object obj)
	{
		if ((object)wrapper != null)
		{
			T instance = wrapper._instance;
			if (wrapper._instance != null)
			{
				nint num = (nint)instance;
				// not recovered: Indirect jump: [v17 @ X8_v1 (Il2CppClass<T>)+130] (should have been resolved before IL gen)
			}
		}
		return obj == null;
	}

	[Token(Token = "0x60001F5")]
	[Address(RVA = "0x288B4EC", Offset = "0x28874EC", Length = "0x38")]
	public static bool operator !=(FileRequestTransferWrapper<T> wrapper, object obj)
	{
		if ((object)wrapper != null)
		{
			T instance = wrapper._instance;
			if (wrapper._instance != null)
			{
				nint num = (nint)instance;
				// not recovered: Indirect call: [v19 @ X8_v3 (Il2CppClass<T>)+130] (should have been resolved before IL gen)
				goto IL_007f;
			}
		}
		bool flag = obj == null;
		bool flag2 = flag;
		goto IL_007f;
		IL_007f:
		object obj2 = !flag2;
		return (byte)(1 & obj2) != 0;
	}

	[Token(Token = "0x60001F6")]
	[Address(RVA = "0x288B524", Offset = "0x2887524", Length = "0x64")]
	public override bool Equals(object obj)
	{
		if ((object)this != obj && _instance != obj)
		{
			if (obj != null)
			{
				nint num = 0;
				nint num2 = (nint)obj;
				// not recovered: Unmanaged memory load: [v86 @ X8_v2 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.FileRequestTransferWrapper`1::Equals>)+10]
				object obj2 = 0;
				// not recovered: Unmanaged memory load: [v87 @ X9_v2 (Il2CppClass<System.Object>)+128]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v56 @ X8_v3+128]
				bool flag = num3 < 0;
				object obj3 = !flag;
				object obj4 = ~obj3;
				if (obj4 == null)
				{
					// not recovered: Unmanaged memory load: [v87 @ X9_v2 (Il2CppClass<System.Object>)+A8]
					nint num4 = 0;
					// not recovered: Unmanaged memory load: [v56 @ X8_v3+128]
					object obj5 = num4 + 0;
					// not recovered: Unmanaged memory load: [v98 @ X9_v4-8]
					if (0 == (nint)obj2)
					{
						T instance = _instance;
						// not recovered: Unmanaged memory load: [obj @ X1 (System.Object)+10]
						return object.Equals(instance, 0);
					}
				}
			}
			return false;
		}
		return true;
	}

	[Token(Token = "0x60001F7")]
	[Address(RVA = "0x288B588", Offset = "0x2887588", Length = "0x18")]
	public unsafe override int GetHashCode()
	{
		int num = (int)_instance;
		if (_instance != null)
		{
			int value = ((int*)num)->m_value;
			// not recovered: Indirect jump: [v3 @ X8_v1 (System.Int32)+150] (should have been resolved before IL gen)
		}
		return (int)_instance;
	}

	[Token(Token = "0x60001F8")]
	public abstract Result CancelRequest();

	[Token(Token = "0x60001F9")]
	public abstract void Release();

	[Token(Token = "0x60001FA")]
	[Address(RVA = "0x288B5A0", Offset = "0x28875A0", Length = "0x7C")]
	public void Dispose()
	{
		bool flag = (byte)(~(_disposed ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj == null)
		{
			nint num = (nint)this;
			// not recovered: Indirect call: [v39 @ X8_v6 (Il2CppClass<PlayEveryWare.EpicOnlineServices.FileRequestTransferWrapper`1<T>>)+1B0] (should have been resolved before IL gen)
			_instance = null;
			_disposed = true;
		}
		GC.SuppressFinalize(this);
	}

	[Token(Token = "0x60001FB")]
	[Address(RVA = "0x288B61C", Offset = "0x288761C", Length = "0x3C")]
	protected void Dispose(bool disposing)
	{
		if (~(_disposed ? 1u : 0u) != 0)
		{
			if (disposing)
			{
				nint num = (nint)this;
				// not recovered: Indirect call: [v29 @ X8_v4 (Il2CppClass<PlayEveryWare.EpicOnlineServices.FileRequestTransferWrapper`1<T>>)+1B0] (should have been resolved before IL gen)
				_instance = null;
			}
			_disposed = true;
		}
	}
}
