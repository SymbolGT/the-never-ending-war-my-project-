using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000396")]
internal struct ReadFileOptionsInternal : ISettable<ReadFileOptions>, IDisposable
{
	[Token(Token = "0x4000A34")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000A35")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000A36")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Filename;

	[Token(Token = "0x4000A37")]
	[FieldOffset(Offset = "0x18")]
	private uint m_ReadChunkLengthBytes;

	[Token(Token = "0x4000A38")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ReadFileDataCallback;

	[Token(Token = "0x4000A39")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_FileTransferProgressCallback;

	[Token(Token = "0x600105B")]
	[Address(RVA = "0x1B7F44C", Offset = "0x1B7B44C", Length = "0x14C")]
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
			// not recovered: Unmanaged memory load: [3CDDE00]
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
			// not recovered: Unmanaged memory load: [3CDDDF8]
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

	[Token(Token = "0x600105C")]
	[Address(RVA = "0x1B8003C", Offset = "0x1B7C03C", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<ReadFileOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<ReadFileOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
