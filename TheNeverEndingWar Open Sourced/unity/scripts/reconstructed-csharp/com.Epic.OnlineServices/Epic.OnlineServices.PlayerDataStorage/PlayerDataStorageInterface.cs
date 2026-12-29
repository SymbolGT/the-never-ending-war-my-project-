using System;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000388")]
public sealed class PlayerDataStorageInterface : Handle
{
	[Token(Token = "0x40009ED")]
	public const int COPYFILEMETADATAATINDEXOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40009EE")]
	public const int COPYFILEMETADATAATINDEX_API_LATEST = 1;

	[Token(Token = "0x40009EF")]
	public const int COPYFILEMETADATABYFILENAMEOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40009F0")]
	public const int COPYFILEMETADATABYFILENAME_API_LATEST = 1;

	[Token(Token = "0x40009F1")]
	public const int DELETECACHEOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40009F2")]
	public const int DELETECACHE_API_LATEST = 1;

	[Token(Token = "0x40009F3")]
	public const int DELETEFILEOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40009F4")]
	public const int DELETEFILE_API_LATEST = 1;

	[Token(Token = "0x40009F5")]
	public const int DUPLICATEFILEOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40009F6")]
	public const int DUPLICATEFILE_API_LATEST = 1;

	[Token(Token = "0x40009F7")]
	public const int FILEMETADATA_API_LATEST = 3;

	[Token(Token = "0x40009F8")]
	public const int FILENAME_MAX_LENGTH_BYTES = 64;

	[Token(Token = "0x40009F9")]
	public const int GETFILEMETADATACOUNTOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40009FA")]
	public const int GETFILEMETADATACOUNT_API_LATEST = 1;

	[Token(Token = "0x40009FB")]
	public const int QUERYFILELISTOPTIONS_API_LATEST = 2;

	[Token(Token = "0x40009FC")]
	public const int QUERYFILELIST_API_LATEST = 2;

	[Token(Token = "0x40009FD")]
	public const int QUERYFILEOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40009FE")]
	public const int QUERYFILE_API_LATEST = 1;

	[Token(Token = "0x40009FF")]
	public const int READFILEOPTIONS_API_LATEST = 2;

	[Token(Token = "0x4000A00")]
	public const int READFILE_API_LATEST = 2;

	[Token(Token = "0x4000A01")]
	public const int TIME_UNDEFINED = -1;

	[Token(Token = "0x4000A02")]
	public const int WRITEFILEOPTIONS_API_LATEST = 2;

	[Token(Token = "0x4000A03")]
	public const int WRITEFILE_API_LATEST = 2;

	[Token(Token = "0x6001009")]
	[Address(RVA = "0x1B7E6BC", Offset = "0x1B7A6BC", Length = "0x8")]
	public PlayerDataStorageInterface()
	{
	}

	[Token(Token = "0x600100A")]
	[Address(RVA = "0x1B7E6C4", Offset = "0x1B7A6C4", Length = "0x8")]
	public PlayerDataStorageInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x600100B")]
	[Address(RVA = "0x1B7E6CC", Offset = "0x1B7A6CC", Length = "0xE8")]
	public Result CopyFileMetadataAtIndex(ref CopyFileMetadataAtIndexOptions copyFileMetadataOptions, out FileMetadata? outMetadata)
	{
		CopyFileMetadataAtIndexOptionsInternal copyFileMetadataOptions2 = default;
		copyFileMetadataOptions2.Set(ref copyFileMetadataOptions);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_PlayerDataStorage_CopyFileMetadataAtIndex(base.InnerHandle__BackingField, ref copyFileMetadataOptions2, out var outMetadata2);
			Helper.Dispose(ref copyFileMetadataOptions2);
			Helper.Get<FileMetadataInternal, FileMetadata>(outMetadata2, out outMetadata);
			if (outMetadata2 != (IntPtr)0)
			{
				Bindings.EOS_PlayerDataStorage_FileMetadata_Release(outMetadata2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600100C")]
	[Address(RVA = "0x1B7E7B4", Offset = "0x1B7A7B4", Length = "0xE8")]
	public Result CopyFileMetadataByFilename(ref CopyFileMetadataByFilenameOptions copyFileMetadataOptions, out FileMetadata? outMetadata)
	{
		CopyFileMetadataByFilenameOptionsInternal copyFileMetadataOptions2 = default;
		copyFileMetadataOptions2.Set(ref copyFileMetadataOptions);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_PlayerDataStorage_CopyFileMetadataByFilename(base.InnerHandle__BackingField, ref copyFileMetadataOptions2, out var outMetadata2);
			Helper.Dispose(ref copyFileMetadataOptions2);
			Helper.Get<FileMetadataInternal, FileMetadata>(outMetadata2, out outMetadata);
			if (outMetadata2 != (IntPtr)0)
			{
				Bindings.EOS_PlayerDataStorage_FileMetadata_Release(outMetadata2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600100D")]
	[Address(RVA = "0x1B7E89C", Offset = "0x1B7A89C", Length = "0x184")]
	public unsafe Result DeleteCache(ref DeleteCacheOptions options, object clientData, OnDeleteCacheCompleteCallback completionCallback)
	{
		OnDeleteCacheCompleteCallback onDeleteCacheCompleteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onDeleteCacheCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			DeleteCacheOptionsInternal options2 = default;
			ref DeleteCacheOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(DeleteCacheOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v89 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onDeleteCacheCompleteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(DeleteCacheOptions*)obj3;
				if (!flag2)
				{
					OnDeleteCacheCompleteCallbackInternal completionCallback2 = OnDeleteCacheCompleteCallbackInternalImplementation.Delegate;
					Result result = Bindings.EOS_PlayerDataStorage_DeleteCache(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionCallback2);
					Helper.Dispose(ref options2);
					return result;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (Result)ex4;
	}

	[Token(Token = "0x600100E")]
	[Address(RVA = "0x1B7EA20", Offset = "0x1B7AA20", Length = "0x184")]
	public unsafe void DeleteFile(ref DeleteFileOptions deleteOptions, object clientData, OnDeleteFileCompleteCallback completionCallback)
	{
		OnDeleteFileCompleteCallback onDeleteFileCompleteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onDeleteFileCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			DeleteFileOptionsInternal deleteOptions2 = default;
			ref DeleteFileOptions other = default;
			deleteOptions2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(DeleteFileOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onDeleteFileCompleteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(DeleteFileOptions*)obj3;
				if (!flag2)
				{
					OnDeleteFileCompleteCallbackInternal completionCallback2 = OnDeleteFileCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_PlayerDataStorage_DeleteFile(base.InnerHandle__BackingField, ref deleteOptions2, clientDataPointer, completionCallback2);
					Helper.Dispose(ref deleteOptions2);
					return;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600100F")]
	[Address(RVA = "0x1B7EBA4", Offset = "0x1B7ABA4", Length = "0x180")]
	public unsafe void DuplicateFile(ref DuplicateFileOptions duplicateOptions, object clientData, OnDuplicateFileCompleteCallback completionCallback)
	{
		OnDuplicateFileCompleteCallback onDuplicateFileCompleteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onDuplicateFileCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			DuplicateFileOptionsInternal duplicateOptions2 = default;
			ref DuplicateFileOptions other = default;
			duplicateOptions2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(DuplicateFileOptions*)1;
			DuplicateFileOptionsInternal duplicateFileOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				duplicateFileOptionsInternal = (DuplicateFileOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onDuplicateFileCompleteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(DuplicateFileOptions*)obj3;
				if (!flag3)
				{
					OnDuplicateFileCompleteCallbackInternal completionCallback2 = OnDuplicateFileCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_PlayerDataStorage_DuplicateFile(base.InnerHandle__BackingField, ref duplicateOptions2, clientDataPointer, completionCallback2);
					Helper.Dispose(ref duplicateOptions2);
					return;
				}
			}
			obj3 = obj2;
			duplicateFileOptionsInternal = (DuplicateFileOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001010")]
	[Address(RVA = "0x1B7ED24", Offset = "0x1B7AD24", Length = "0xAC")]
	public Result GetFileMetadataCount(ref GetFileMetadataCountOptions getFileMetadataCountOptions, out int outFileMetadataCount)
	{
		GetFileMetadataCountOptionsInternal getFileMetadataCountOptions2 = default;
		getFileMetadataCountOptions2.Set(ref getFileMetadataCountOptions);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_PlayerDataStorage_GetFileMetadataCount(base.InnerHandle__BackingField, ref getFileMetadataCountOptions2, out outFileMetadataCount);
			Helper.Dispose(ref getFileMetadataCountOptions2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001011")]
	[Address(RVA = "0x1B7EDD0", Offset = "0x1B7ADD0", Length = "0x184")]
	public unsafe void QueryFile(ref QueryFileOptions queryFileOptions, object clientData, OnQueryFileCompleteCallback completionCallback)
	{
		OnQueryFileCompleteCallback onQueryFileCompleteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryFileCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryFileOptionsInternal queryFileOptions2 = default;
			ref QueryFileOptions other = default;
			queryFileOptions2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryFileOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onQueryFileCompleteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(QueryFileOptions*)obj3;
				if (!flag2)
				{
					OnQueryFileCompleteCallbackInternal completionCallback2 = OnQueryFileCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_PlayerDataStorage_QueryFile(base.InnerHandle__BackingField, ref queryFileOptions2, clientDataPointer, completionCallback2);
					Helper.Dispose(ref queryFileOptions2);
					return;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001012")]
	[Address(RVA = "0x1B7EFE0", Offset = "0x1B7AFE0", Length = "0x17C")]
	public unsafe void QueryFileList(ref QueryFileListOptions queryFileListOptions, object clientData, OnQueryFileListCompleteCallback completionCallback)
	{
		OnQueryFileListCompleteCallback onQueryFileListCompleteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryFileListCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryFileListOptionsInternal queryFileListOptions2 = default;
			ref QueryFileListOptions other = default;
			queryFileListOptions2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryFileListOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v89 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onQueryFileListCompleteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(QueryFileListOptions*)obj3;
				if (!flag2)
				{
					OnQueryFileListCompleteCallbackInternal completionCallback2 = OnQueryFileListCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_PlayerDataStorage_QueryFileList(base.InnerHandle__BackingField, ref queryFileListOptions2, clientDataPointer, completionCallback2);
					Helper.Dispose(ref queryFileListOptions2);
					return;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001013")]
	[Address(RVA = "0x1B7F1D8", Offset = "0x1B7B1D8", Length = "0x274")]
	public PlayerDataStorageFileTransferRequest ReadFile(ref ReadFileOptions readOptions, object clientData, OnReadFileCompleteCallback completionCallback)
	{
		OnReadFileCompleteCallback onReadFileCompleteCallback = default;
		IndexOutOfRangeException ex = default;
		if (onReadFileCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			ReadFileOptionsInternal readOptions2 = default;
			ref ReadFileOptions reference = default;
			readOptions2.Set(ref reference);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			Delegate[] array2 = (Delegate[])1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v109 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				array2 = (Delegate[])0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_03e3;
				}
				if (array.Length == 0)
				{
					goto IL_03d5;
				}
				object obj2 = array + 32;
				obj2 = onReadFileCompleteCallback;
				// not recovered: Method not found @1833880
				object clientData2 = default;
				Helper.AddCallback(out var clientDataPointer, clientData2, array);
				// not recovered: Unknown call target operand: "SzArrayNew"
				Delegate[] array3 = default;
				bool flag2 = array3 == null;
				onReadFileCompleteCallback = null;
				clientData2 = array;
				array2 = (Delegate[])1;
				if (!flag2)
				{
					bool flag3 = reference.ReadFileDataCallback__BackingField == null;
					Delegate[] array4 = (Delegate[])1;
					if (!flag3)
					{
						nint num2 = (nint)array3;
						// not recovered: Unmanaged memory load: [v187 @ X8_v15 (Il2CppClass<System.Delegate[]>)+40]
						array4 = (Delegate[])0;
						// not recovered: Method not found @1833984
						bool flag4 = ex == null;
						onReadFileCompleteCallback = null;
						clientData2 = array;
						// not recovered: Unmanaged memory load: [v187 @ X8_v15 (Il2CppClass<System.Delegate[]>)+40]
						array2 = (Delegate[])0;
						if (flag4)
						{
							goto IL_03e3;
						}
					}
					bool flag5 = array3.Length == 0;
					onReadFileCompleteCallback = null;
					clientData2 = array;
					array2 = array4;
					if (flag5)
					{
						goto IL_03d5;
					}
					object obj3 = array3 + 32;
					obj3 = reference.ReadFileDataCallback__BackingField;
					// not recovered: Method not found @1833880
					Helper.AddCallback(clientDataPointer, array3);
					// not recovered: Unknown call target operand: "SzArrayNew"
					Delegate[] array5 = default;
					bool flag6 = array5 == null;
					onReadFileCompleteCallback = null;
					clientData2 = null;
					array2 = (Delegate[])1;
					if (!flag6)
					{
						bool flag7 = reference.FileTransferProgressCallback__BackingField == null;
						Delegate[] array6 = (Delegate[])1;
						if (!flag7)
						{
							nint num3 = (nint)array5;
							// not recovered: Unmanaged memory load: [v188 @ X8_v14 (Il2CppClass<System.Delegate[]>)+40]
							array6 = (Delegate[])0;
							// not recovered: Method not found @1833984
							bool flag8 = ex == null;
							onReadFileCompleteCallback = null;
							clientData2 = null;
							// not recovered: Unmanaged memory load: [v188 @ X8_v14 (Il2CppClass<System.Delegate[]>)+40]
							array2 = (Delegate[])0;
							if (flag8)
							{
								goto IL_03e3;
							}
						}
						bool flag9 = array5.Length == 0;
						onReadFileCompleteCallback = null;
						clientData2 = null;
						array2 = array6;
						if (flag9)
						{
							goto IL_03d5;
						}
						object obj4 = array5 + 32;
						obj4 = reference.FileTransferProgressCallback__BackingField;
						// not recovered: Method not found @1833880
						Helper.AddCallback(clientDataPointer, array5);
						bool flag10 = (object)this == null;
						onReadFileCompleteCallback = null;
						clientData2 = null;
						array2 = array5;
						if (!flag10)
						{
							// not recovered: Unmanaged memory load: [3CDDDE8]
							object obj5 = 0;
							OnReadFileCompleteCallbackInternal completionCallback2 = OnReadFileCompleteCallbackInternalImplementation.Delegate;
							IntPtr intPtr = Bindings.EOS_PlayerDataStorage_ReadFile(base.InnerHandle__BackingField, ref readOptions2, clientDataPointer, completionCallback2);
							Helper.Dispose(ref readOptions2);
							// not recovered: Method not found @1EA0CC8
							PlayerDataStorageFileTransferRequest result = default;
							return result;
						}
					}
				}
			}
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_03d5;
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex3 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		return (PlayerDataStorageFileTransferRequest)(object)new ArgumentNullException();
		IL_03d5:
		ex = new IndexOutOfRangeException();
		goto IL_03e3;
		IL_03e3:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6001014")]
	[Address(RVA = "0x1B7F598", Offset = "0x1B7B598", Length = "0x274")]
	public PlayerDataStorageFileTransferRequest WriteFile(ref WriteFileOptions writeOptions, object clientData, OnWriteFileCompleteCallback completionCallback)
	{
		OnWriteFileCompleteCallback onWriteFileCompleteCallback = default;
		IndexOutOfRangeException ex = default;
		if (onWriteFileCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			WriteFileOptionsInternal writeOptions2 = default;
			ref WriteFileOptions reference = default;
			writeOptions2.Set(ref reference);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			Delegate[] array2 = (Delegate[])1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v109 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				array2 = (Delegate[])0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_03e3;
				}
				if (array.Length == 0)
				{
					goto IL_03d5;
				}
				object obj2 = array + 32;
				obj2 = onWriteFileCompleteCallback;
				// not recovered: Method not found @1833880
				object clientData2 = default;
				Helper.AddCallback(out var clientDataPointer, clientData2, array);
				// not recovered: Unknown call target operand: "SzArrayNew"
				Delegate[] array3 = default;
				bool flag2 = array3 == null;
				onWriteFileCompleteCallback = null;
				clientData2 = array;
				array2 = (Delegate[])1;
				if (!flag2)
				{
					bool flag3 = reference.WriteFileDataCallback__BackingField == null;
					Delegate[] array4 = (Delegate[])1;
					if (!flag3)
					{
						nint num2 = (nint)array3;
						// not recovered: Unmanaged memory load: [v187 @ X8_v15 (Il2CppClass<System.Delegate[]>)+40]
						array4 = (Delegate[])0;
						// not recovered: Method not found @1833984
						bool flag4 = ex == null;
						onWriteFileCompleteCallback = null;
						clientData2 = array;
						// not recovered: Unmanaged memory load: [v187 @ X8_v15 (Il2CppClass<System.Delegate[]>)+40]
						array2 = (Delegate[])0;
						if (flag4)
						{
							goto IL_03e3;
						}
					}
					bool flag5 = array3.Length == 0;
					onWriteFileCompleteCallback = null;
					clientData2 = array;
					array2 = array4;
					if (flag5)
					{
						goto IL_03d5;
					}
					object obj3 = array3 + 32;
					obj3 = reference.WriteFileDataCallback__BackingField;
					// not recovered: Method not found @1833880
					Helper.AddCallback(clientDataPointer, array3);
					// not recovered: Unknown call target operand: "SzArrayNew"
					Delegate[] array5 = default;
					bool flag6 = array5 == null;
					onWriteFileCompleteCallback = null;
					clientData2 = null;
					array2 = (Delegate[])1;
					if (!flag6)
					{
						bool flag7 = reference.FileTransferProgressCallback__BackingField == null;
						Delegate[] array6 = (Delegate[])1;
						if (!flag7)
						{
							nint num3 = (nint)array5;
							// not recovered: Unmanaged memory load: [v188 @ X8_v14 (Il2CppClass<System.Delegate[]>)+40]
							array6 = (Delegate[])0;
							// not recovered: Method not found @1833984
							bool flag8 = ex == null;
							onWriteFileCompleteCallback = null;
							clientData2 = null;
							// not recovered: Unmanaged memory load: [v188 @ X8_v14 (Il2CppClass<System.Delegate[]>)+40]
							array2 = (Delegate[])0;
							if (flag8)
							{
								goto IL_03e3;
							}
						}
						bool flag9 = array5.Length == 0;
						onWriteFileCompleteCallback = null;
						clientData2 = null;
						array2 = array6;
						if (flag9)
						{
							goto IL_03d5;
						}
						object obj4 = array5 + 32;
						obj4 = reference.FileTransferProgressCallback__BackingField;
						// not recovered: Method not found @1833880
						Helper.AddCallback(clientDataPointer, array5);
						bool flag10 = (object)this == null;
						onWriteFileCompleteCallback = null;
						clientData2 = null;
						array2 = array5;
						if (!flag10)
						{
							// not recovered: Unmanaged memory load: [3CDDDE8]
							object obj5 = 0;
							OnWriteFileCompleteCallbackInternal completionCallback2 = OnWriteFileCompleteCallbackInternalImplementation.Delegate;
							IntPtr intPtr = Bindings.EOS_PlayerDataStorage_WriteFile(base.InnerHandle__BackingField, ref writeOptions2, clientDataPointer, completionCallback2);
							Helper.Dispose(ref writeOptions2);
							// not recovered: Method not found @1EA0CC8
							PlayerDataStorageFileTransferRequest result = default;
							return result;
						}
					}
				}
			}
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_03d5;
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex3 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		return (PlayerDataStorageFileTransferRequest)(object)new ArgumentNullException();
		IL_03d5:
		ex = new IndexOutOfRangeException();
		goto IL_03e3;
		IL_03e3:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}
}
