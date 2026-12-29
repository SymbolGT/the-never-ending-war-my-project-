using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000DC")]
internal struct ReadFileOptionsInternal : ISettable<ReadFileOptions>, IDisposable
{
	[Token(Token = "0x400039F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40003A0")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40003A1")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x40003A2")]
	[FieldOffset(Offset = "0x18")]
	private uint m_ReadChunkLengthBytes;

	[Token(Token = "0x40003A3")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ReadFileDataCallback;

	[Token(Token = "0x40003A4")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_FileTransferProgressCallback;

	[Token(Token = "0x600060D")]
	[Address(RVA = "0x1B520CC", Offset = "0x1B4E0CC", Length = "0x144")]
	public void Set(ref ReadFileOptions other)
	{
		Dispose();
		m_ApiVersion = 2;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<ReadFileOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.Filename__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<ReadFileOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		m_ReadChunkLengthBytes = other.ReadChunkLengthBytes__BackingField;
		nint readFileDataCallback = default;
		if (other.ReadFileDataCallback__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CDC2C8]
			object obj = 0;
			OnReadFileDataCallbackInternal onReadFileDataCallbackInternal = OnReadFileDataCallbackInternalImplementation.Delegate;
			// not recovered: Method not found @1F2BE60
		}
		else
		{
			readFileDataCallback = 0;
		}
		m_ReadFileDataCallback = readFileDataCallback;
		nint fileTransferProgressCallback = default;
		if (other.FileTransferProgressCallback__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CDC2C0]
			object obj2 = 0;
			OnFileTransferProgressCallbackInternal onFileTransferProgressCallbackInternal = OnFileTransferProgressCallbackInternalImplementation.Delegate;
			bool flag = other.ReadFileDataCallback__BackingField == null;
			object obj3 = !flag;
			if (obj3 == null)
			{
			}
			// not recovered: Method not found @1F2BE60
		}
		else
		{
			fileTransferProgressCallback = 0;
		}
		m_FileTransferProgressCallback = fileTransferProgressCallback;
	}

	[Token(Token = "0x600060E")]
	[Address(RVA = "0x1B52210", Offset = "0x1B4E210", Length = "0x5C")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<ReadFileOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<ReadFileOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
