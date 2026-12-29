using System;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000DF")]
public sealed class TitleStorageInterface : Handle
{
	[Token(Token = "0x40003A9")]
	public const int COPYFILEMETADATAATINDEXOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40003AA")]
	public const int COPYFILEMETADATAATINDEX_API_LATEST = 1;

	[Token(Token = "0x40003AB")]
	public const int COPYFILEMETADATABYFILENAMEOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40003AC")]
	public const int COPYFILEMETADATABYFILENAME_API_LATEST = 1;

	[Token(Token = "0x40003AD")]
	public const int DELETECACHEOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40003AE")]
	public const int DELETECACHE_API_LATEST = 1;

	[Token(Token = "0x40003AF")]
	public const int FILEMETADATA_API_LATEST = 2;

	[Token(Token = "0x40003B0")]
	public const int FILENAME_MAX_LENGTH_BYTES = 64;

	[Token(Token = "0x40003B1")]
	public const int GETFILEMETADATACOUNTOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40003B2")]
	public const int GETFILEMETADATACOUNT_API_LATEST = 1;

	[Token(Token = "0x40003B3")]
	public const int QUERYFILELISTOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40003B4")]
	public const int QUERYFILELIST_API_LATEST = 1;

	[Token(Token = "0x40003B5")]
	public const int QUERYFILEOPTIONS_API_LATEST = 1;

	[Token(Token = "0x40003B6")]
	public const int QUERYFILE_API_LATEST = 1;

	[Token(Token = "0x40003B7")]
	public const int READFILEOPTIONS_API_LATEST = 2;

	[Token(Token = "0x40003B8")]
	public const int READFILE_API_LATEST = 2;

	[Token(Token = "0x6000615")]
	[Address(RVA = "0x1B5238C", Offset = "0x1B4E38C", Length = "0x8")]
	public TitleStorageInterface()
	{
	}

	[Token(Token = "0x6000616")]
	[Address(RVA = "0x1B52394", Offset = "0x1B4E394", Length = "0x28")]
	public TitleStorageInterface(IntPtr innerHandle)
	{
		base.InnerHandle__BackingField = innerHandle;
	}

	[Token(Token = "0x6000617")]
	[Address(RVA = "0x1B523BC", Offset = "0x1B4E3BC", Length = "0xE0")]
	public Result CopyFileMetadataAtIndex(ref CopyFileMetadataAtIndexOptions options, out FileMetadata? outMetadata)
	{
		CopyFileMetadataAtIndexOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_TitleStorage_CopyFileMetadataAtIndex(base.InnerHandle__BackingField, ref options2, out var outMetadata2);
			Helper.Dispose(ref options2);
			Helper.Get<FileMetadataInternal, FileMetadata>(outMetadata2, out outMetadata);
			if (outMetadata2 != (IntPtr)0)
			{
				Bindings.EOS_TitleStorage_FileMetadata_Release(outMetadata2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000618")]
	[Address(RVA = "0x1B5249C", Offset = "0x1B4E49C", Length = "0xE0")]
	public Result CopyFileMetadataByFilename(ref CopyFileMetadataByFilenameOptions options, out FileMetadata? outMetadata)
	{
		CopyFileMetadataByFilenameOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_TitleStorage_CopyFileMetadataByFilename(base.InnerHandle__BackingField, ref options2, out var outMetadata2);
			Helper.Dispose(ref options2);
			Helper.Get<FileMetadataInternal, FileMetadata>(outMetadata2, out outMetadata);
			if (outMetadata2 != (IntPtr)0)
			{
				Bindings.EOS_TitleStorage_FileMetadata_Release(outMetadata2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000619")]
	[Address(RVA = "0x1B5257C", Offset = "0x1B4E57C", Length = "0x17C")]
	public unsafe Result DeleteCache(ref DeleteCacheOptions options, object clientData, OnDeleteCacheCompleteCallback completionCallback)
	{
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (completionCallback != null)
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
				// not recovered: Unmanaged memory load: [v87 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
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
				obj5 = completionCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(DeleteCacheOptions*)obj3;
				if (!flag2)
				{
					OnDeleteCacheCompleteCallbackInternal completionCallback2 = OnDeleteCacheCompleteCallbackInternalImplementation.Delegate;
					Result result = Bindings.EOS_TitleStorage_DeleteCache(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionCallback2);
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

	[Token(Token = "0x600061A")]
	[Address(RVA = "0x1B526F8", Offset = "0x1B4E6F8", Length = "0x98")]
	public uint GetFileMetadataCount(ref GetFileMetadataCountOptions options)
	{
		GetFileMetadataCountOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			uint result = Bindings.EOS_TitleStorage_GetFileMetadataCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x600061B")]
	[Address(RVA = "0x1B52790", Offset = "0x1B4E790", Length = "0x17C")]
	public unsafe void QueryFile(ref QueryFileOptions options, object clientData, OnQueryFileCompleteCallback completionCallback)
	{
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (completionCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryFileOptionsInternal options2 = default;
			ref QueryFileOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryFileOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v90 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = completionCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(QueryFileOptions*)obj3;
				if (!flag2)
				{
					OnQueryFileCompleteCallbackInternal completionCallback2 = OnQueryFileCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_TitleStorage_QueryFile(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionCallback2);
					Helper.Dispose(ref options2);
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

	[Token(Token = "0x600061C")]
	[Address(RVA = "0x1B5290C", Offset = "0x1B4E90C", Length = "0x178")]
	public unsafe void QueryFileList(ref QueryFileListOptions options, object clientData, OnQueryFileListCompleteCallback completionCallback)
	{
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (completionCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryFileListOptionsInternal options2 = default;
			ref QueryFileListOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryFileListOptions*)1;
			QueryFileListOptionsInternal queryFileListOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v89 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				queryFileListOptionsInternal = (QueryFileListOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = completionCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(QueryFileListOptions*)obj3;
				if (!flag3)
				{
					OnQueryFileListCompleteCallbackInternal completionCallback2 = OnQueryFileListCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_TitleStorage_QueryFileList(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionCallback2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			queryFileListOptionsInternal = (QueryFileListOptionsInternal)0;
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

	[Token(Token = "0x600061D")]
	[Address(RVA = "0x1B52A84", Offset = "0x1B4EA84", Length = "0x25C")]
	public TitleStorageFileTransferRequest ReadFile(ref ReadFileOptions options, object clientData, OnReadFileCompleteCallback completionCallback)
	{
		IndexOutOfRangeException ex = default;
		if (completionCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			ReadFileOptionsInternal options2 = default;
			ref ReadFileOptions reference = default;
			options2.Set(ref reference);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			Delegate[] array2 = (Delegate[])1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v107 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				array2 = (Delegate[])0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_03cc;
				}
				if (array.Length == 0)
				{
					goto IL_03be;
				}
				object obj2 = array + 32;
				obj2 = completionCallback;
				// not recovered: Method not found @1833880
				object clientData2 = default;
				Helper.AddCallback(out var clientDataPointer, clientData2, array);
				// not recovered: Unknown call target operand: "SzArrayNew"
				Delegate[] array3 = default;
				bool flag2 = array3 == null;
				clientData2 = array;
				array2 = (Delegate[])1;
				if (!flag2)
				{
					bool flag3 = reference.ReadFileDataCallback__BackingField == null;
					Delegate[] array4 = (Delegate[])1;
					if (!flag3)
					{
						nint num2 = (nint)array3;
						// not recovered: Unmanaged memory load: [v179 @ X8_v15 (Il2CppClass<System.Delegate[]>)+40]
						array4 = (Delegate[])0;
						// not recovered: Method not found @1833984
						bool flag4 = ex == null;
						clientData2 = array;
						// not recovered: Unmanaged memory load: [v179 @ X8_v15 (Il2CppClass<System.Delegate[]>)+40]
						array2 = (Delegate[])0;
						if (flag4)
						{
							goto IL_03cc;
						}
					}
					bool flag5 = array3.Length == 0;
					clientData2 = array;
					array2 = array4;
					if (flag5)
					{
						goto IL_03be;
					}
					object obj3 = array3 + 32;
					obj3 = reference.ReadFileDataCallback__BackingField;
					// not recovered: Method not found @1833880
					Helper.AddCallback(clientDataPointer, array3);
					// not recovered: Unknown call target operand: "SzArrayNew"
					Delegate[] array5 = default;
					bool flag6 = array5 == null;
					clientData2 = array;
					array2 = (Delegate[])1;
					if (!flag6)
					{
						bool flag7 = reference.FileTransferProgressCallback__BackingField == null;
						Delegate[] array6 = (Delegate[])1;
						if (!flag7)
						{
							nint num3 = (nint)array5;
							// not recovered: Unmanaged memory load: [v180 @ X8_v14 (Il2CppClass<System.Delegate[]>)+40]
							array6 = (Delegate[])0;
							// not recovered: Method not found @1833984
							bool flag8 = ex == null;
							clientData2 = array;
							// not recovered: Unmanaged memory load: [v180 @ X8_v14 (Il2CppClass<System.Delegate[]>)+40]
							array2 = (Delegate[])0;
							if (flag8)
							{
								goto IL_03cc;
							}
						}
						bool flag9 = array5.Length == 0;
						clientData2 = array;
						array2 = array6;
						if (flag9)
						{
							goto IL_03be;
						}
						object obj4 = array5 + 32;
						obj4 = reference.FileTransferProgressCallback__BackingField;
						// not recovered: Method not found @1833880
						Helper.AddCallback(clientDataPointer, array5);
						bool flag10 = (object)this == null;
						clientData2 = array;
						array2 = array5;
						if (!flag10)
						{
							// not recovered: Unmanaged memory load: [3CDC2F8]
							object obj5 = 0;
							OnReadFileCompleteCallbackInternal completionCallback2 = OnReadFileCompleteCallbackInternalImplementation.Delegate;
							IntPtr intPtr = Bindings.EOS_TitleStorage_ReadFile(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionCallback2);
							Helper.Dispose(ref options2);
							// not recovered: Method not found @1EA0CC8
							TitleStorageFileTransferRequest result = default;
							return result;
						}
					}
				}
			}
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_03be;
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex3 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		return (TitleStorageFileTransferRequest)(object)new ArgumentNullException();
		IL_03be:
		ex = new IndexOutOfRangeException();
		goto IL_03cc;
		IL_03cc:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}
}
