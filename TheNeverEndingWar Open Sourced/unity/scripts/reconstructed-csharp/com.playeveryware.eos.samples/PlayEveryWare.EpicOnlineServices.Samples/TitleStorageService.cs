using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Epic.OnlineServices;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.TitleStorage;
using PlayEveryWare.EpicOnlineServices.Events;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000068")]
public class TitleStorageService : StorageService<TitleStorageFileTransferRequestWrapper>
{
	[Token(Token = "0x40001CE")]
	[FieldOffset(Offset = "0x48")]
	private List<string> CurrentFileNames;

	[Token(Token = "0x40001CF")]
	private static readonly Lazy<TitleStorageService> s_LazyInstance;

	[CompilerGenerated]
	[Token(Token = "0x40001D0")]
	[FieldOffset(Offset = "0x50")]
	private EOSResultEventHandler QueryListCallback__BackingField;

	[Token(Token = "0x17000017")]
	public static TitleStorageService Instance
	{
		[Token(Token = "0x60002C4")]
		[Address(RVA = "0x1C2A4EC", Offset = "0x1C264EC", Length = "0x78")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE40E0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [3CE40E8]
				object obj4 = 0;
				// not recovered: Method not found @2A00CDC
				TitleStorageService result = default;
				return result;
			}
			return (TitleStorageService)(object)new NullReferenceException();
		}
	}

	[Token(Token = "0x17000018")]
	public EOSResultEventHandler QueryListCallback
	{
		[CompilerGenerated]
		[Token(Token = "0x60002C6")]
		[Address(RVA = "0x1C2A5EC", Offset = "0x1C265EC", Length = "0x8")]
		get
		{
			return QueryListCallback__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60002C7")]
		[Address(RVA = "0x1C2A5F4", Offset = "0x1C265F4", Length = "0x8")]
		private set
		{
			object obj = this + 80;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60002C5")]
	[Address(RVA = "0x1C2A564", Offset = "0x1C26564", Length = "0x88")]
	private TitleStorageService()
	{
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj2 = this + 72;
		obj2 = list;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @235751C
	}

	[Token(Token = "0x60002C8")]
	[Address(RVA = "0x1C2A5FC", Offset = "0x1C265FC", Length = "0x8")]
	public List<string> GetCachedCurrentFileNames()
	{
		return CurrentFileNames;
	}

	[Token(Token = "0x60002C9")]
	[Address(RVA = "0x1C2A604", Offset = "0x1C26604", Length = "0x88")]
	protected override Task InternalRefreshAsync()
	{
		// not recovered: Unmanaged memory load: [3CD7CF0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v56 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v58 @ X8_v7+30]
		return (Task)0;
	}

	[Token(Token = "0x60002CA")]
	[Address(RVA = "0x1C2A68C", Offset = "0x1C2668C", Length = "0x290")]
	public unsafe void QueryFileList(string[] tags, EOSResultEventHandler QueryFileListCompleted)
	{
		if (tags != null && tags.Length != 0)
		{
			// not recovered: Unmanaged memory load: [3CE2628]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			bool flag = tags.Length < 1;
			object obj3 = default;
			object obj2 = obj3;
			if (!flag)
			{
				object obj4 = tags.Length & 0xFFFFFFFFL;
				object obj5 = 32;
				object obj6 = 0;
				object obj7 = 0;
				while (true)
				{
					bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
					object obj8 = !flag2;
					if (obj8 == null)
					{
						bool flag3 = obj6 == null;
						object obj9 = !flag3;
						if (obj9 == null)
						{
							obj6 = 1;
						}
						// not recovered: Unmanaged memory load: [tags @ X1 (System.String[])+v156 @ X26_v5]
						Utf8String utf8String = (string)0;
						object obj10 = obj7;
						// not recovered: Unmanaged memory load: [v68 @ X0_v41+18]
						bool flag4 = (nint)obj10 < 0;
						object obj11 = !flag4;
						if (obj11 == null)
						{
							object obj12 = obj3 + obj5;
							// not recovered: Method not found @1833880
							obj4 = tags.Length;
							obj7++;
							obj5 += 8;
							if ((nint)obj7 >= tags.Length)
							{
								break;
							}
							continue;
						}
					}
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					throw new NullReferenceException();
				}
				obj2 = obj3;
			}
		}
		else
		{
			object obj2 = 0;
		}
		object obj14 = default;
		object obj13 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj14, 8));
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj15 = 0;
		object obj16 = obj15;
		// not recovered: Unmanaged memory load: [v286 @ X0_v11+98]
		object obj17 = 0;
		// not recovered: Method not found @1833880
		object obj18 = this + 80;
		obj18 = QueryFileListCompleted;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		object obj19 = obj15;
		// not recovered: Unmanaged memory load: [v358 @ X0_v21+98]
		object obj20 = 0;
		// not recovered: Unmanaged memory load: [3CE40F0]
		object obj21 = 0;
		// not recovered: Unmanaged memory load: [3CE40F8]
		object obj22 = 0;
		// not recovered: Unmanaged memory load: [v254 @ X8_v13+38]
		TitleStorageInterface titleStorageInterface = ((PlatformInterface)0).GetTitleStorageInterface();
		OnQueryFileListCompleteCallback completionCallback = new OnQueryFileListCompleteCallback(this, (IntPtr)obj22);
		QueryFileListOptions options = default;
		titleStorageInterface.QueryFileList(ref options, null, completionCallback);
	}

	[Token(Token = "0x60002CB")]
	[Address(RVA = "0x1C2A91C", Offset = "0x1C2691C", Length = "0x3E4")]
	private unsafe void OnQueryFileListCompleted(ref QueryFileListCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		System.__Canon _Canon;
		EOSResultEventHandler eOSResultEventHandler;
		IndexOutOfRangeException ex = default;
		System.__Canon _Canon2;
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj2 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag = array == null;
			object obj3 = default;
			_Canon = (System.__Canon)(&obj3);
			if (!flag)
			{
				object obj4 = default;
				bool flag2 = obj4 == null;
				_Canon = (System.__Canon)(&obj3);
				if (!flag2)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v421 @ X8_v48 (Il2CppClass<System.Object[]>)+40]
					_Canon = (System.__Canon)0;
					// not recovered: Method not found @1833984
					bool flag3 = ex == null;
					// not recovered: Unmanaged memory load: [v421 @ X8_v48 (Il2CppClass<System.Object[]>)+40]
					_Canon2 = (System.__Canon)0;
					if (flag3)
					{
						goto IL_0609;
					}
				}
				if (array.Length == 0)
				{
					goto IL_05f3;
				}
				object obj5 = array + 32;
				obj5 = obj4;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE4108]
				object format = 0;
				Debug.LogErrorFormat((string)format, array);
				eOSResultEventHandler = QueryListCallback__BackingField;
				if (QueryListCallback__BackingField != null)
				{
					Result result = data.ResultCode__BackingField;
					goto IL_064f;
				}
				return;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE4100]
			object message = 0;
			Debug.Log(message);
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			bool flag4 = instance == null;
			_Canon = null;
			if (!flag4)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj6 = 0;
				object obj7 = obj6;
				// not recovered: Unmanaged memory load: [v511 @ X0_v24+98]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v407 @ X8_v20+38]
				bool flag5 = (nint)0 == 0;
				_Canon = null;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [v407 @ X8_v20+38]
					TitleStorageInterface titleStorageInterface = ((PlatformInterface)0).GetTitleStorageInterface();
					List<string> currentFileNames = CurrentFileNames;
					bool flag6 = CurrentFileNames == null;
					_Canon = null;
					if (!flag6)
					{
						int version = currentFileNames._version + 1;
						currentFileNames._size = 0;
						currentFileNames._version = version;
						bool flag7 = currentFileNames._size < 1;
						int num2 = 0;
						object obj9 = default;
						if (!flag7)
						{
							Array.Clear(currentFileNames._items, 0, currentFileNames._size);
							obj9 = 0;
							num2 = 0;
						}
						if (data.FileCount__BackingField == 0)
						{
							goto IL_05ae;
						}
						// not recovered: Unmanaged memory load: [3CD4DA8]
						object obj10 = 0;
						object obj11 = 0;
						object obj12 = 0;
						object obj13 = obj9;
						nint num3 = currentFileNames._size;
						CopyFileMetadataAtIndexOptions options = default;
						Utf8String utf8String = default;
						while (true)
						{
							EOSManager.EOSSingleton instance2 = EOSManager.Instance;
							bool flag8 = instance2 == null;
							obj9 = obj13;
							_Canon = (System.__Canon)num2;
							if (flag8)
							{
								break;
							}
							object obj14 = obj6;
							// not recovered: Unmanaged memory load: [v584 @ X0_v34+98]
							object obj15 = 0;
							// not recovered: Method not found @1833880
							bool flag9 = (object)titleStorageInterface == null;
							obj9 = obj13;
							// not recovered: Unmanaged memory load: [v410 @ X8_v27+10]
							_Canon = (System.__Canon)0;
							if (flag9)
							{
								break;
							}
							Result result2 = titleStorageInterface.CopyFileMetadataAtIndex(ref options, out var outMetadata);
							bool flag10 = (FileMetadata)outMetadata == (FileMetadata)(object)0;
							num3 = (nint)(&outMetadata);
							num2 = (int)(&options);
							if (!flag10)
							{
								bool flag11 = obj11 == null;
								object obj16 = !flag11;
								if (obj16 == null)
								{
									obj11 = 1;
								}
								string value = utf8String;
								bool flag12 = string.IsNullOrEmpty(value);
								bool flag13 = !flag12;
								object obj17 = !flag13;
								num3 = (nint)(&outMetadata);
								List<System.__Canon> list = (List<System.__Canon>)(object)utf8String;
								num2 = 0;
								if (obj17 == null)
								{
									list = (List<System.__Canon>)(object)CurrentFileNames;
									Utf8String utf8String2 = (((FileMetadata)outMetadata != (FileMetadata)(object)0) ? utf8String : null);
									string text = utf8String2;
									bool flag14 = list == null;
									obj9 = 0;
									num3 = (nint)(&outMetadata);
									_Canon = null;
									if (flag14)
									{
										break;
									}
									System.__Canon[] items = list._items;
									version = (int)obj10;
									int version2 = list._version + 1;
									list._version = version2;
									bool flag15 = list._items == null;
									obj9 = 0;
									num3 = (nint)(&outMetadata);
									_Canon = null;
									if (flag15)
									{
										break;
									}
									bool flag16 = list._size < items.Length;
									object obj18 = !flag16;
									if (obj18 == null)
									{
										int size = list._size + 1;
										list._size = size;
										version = items.Length;
										bool flag17 = list._size < items.Length;
										object obj19 = !flag17;
										obj9 = 0;
										num3 = (nint)(&outMetadata);
										_Canon = (System.__Canon)(object)text;
										if (obj19 != null)
										{
											goto IL_05f3;
										}
										object obj20 = list._items + list._size;
										object obj21 = obj20 + 32;
										obj21 = text;
										// not recovered: Method not found @1833880
										num3 = (nint)(&outMetadata);
										num2 = (int)text;
									}
									else
									{
										// not recovered: Unmanaged memory load: [v560 @ X9_v11 (System.Int32)+38]
										object obj22 = 0;
										// not recovered: Unmanaged memory load: [v618 @ X8_v33+58]
										num3 = 0;
										list.AddWithResize((System.__Canon)(object)text);
										num2 = (int)text;
									}
								}
							}
							obj12++;
							bool flag18 = (int)data.FileCount__BackingField != (nint)obj12;
							obj9 = 0;
							obj13 = 0;
							if (flag18)
							{
								continue;
							}
							goto IL_05ae;
						}
					}
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_05f3;
		IL_05ae:
		eOSResultEventHandler = QueryListCallback__BackingField;
		if (QueryListCallback__BackingField != null)
		{
			Result result = Result.Success;
			goto IL_064f;
		}
		return;
		IL_0609:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_05f3:
		ex = new IndexOutOfRangeException();
		_Canon2 = _Canon;
		goto IL_0609;
		IL_064f:
		// not recovered: Indirect call: v184.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
	}

	[Token(Token = "0x60002CC")]
	[Address(RVA = "0x1C2AD00", Offset = "0x1C26D00", Length = "0x244")]
	public unsafe void DownloadFile(string fileName, EOSResultEventHandler ReadFileCompleted)
	{
		// not recovered: Unmanaged memory load: [3CE4110]
		object obj = 0;
		object obj2 = new object();
		object obj3 = obj2 + 16;
		obj3 = fileName;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 32;
		obj4 = this;
		// not recovered: Method not found @1833880
		object obj5 = obj2 + 40;
		obj5 = ReadFileCompleted;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj6 = 0;
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [v181 @ X0_v20+98]
		object obj8 = 0;
		object obj9 = obj2 + 24;
		// not recovered: Unmanaged memory load: [v103 @ X8_v8+10]
		obj9 = 0;
		// not recovered: Method not found @1833880
		bool flag = (Handle)obj9 == null;
		bool flag2 = !flag;
		object obj10 = !flag2;
		if (obj10 == null && ((ProductUserId)obj9).IsValid())
		{
			Utf8String utf8String = (string)obj3;
			object obj12 = default;
			object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj12, 8));
			// not recovered: Method not found @1833880
			// not recovered: Method not found @1833880
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			TitleStorageInterface eOSTitleStorageInterface = instance2.GetEOSTitleStorageInterface();
			// not recovered: Unmanaged memory load: [3CE4118]
			object obj13 = 0;
			object obj14 = default;
			OnQueryFileCompleteCallback completionCallback = new OnQueryFileCompleteCallback(obj2, (IntPtr)obj14);
			// not recovered: Unmanaged memory load: [3CE4120]
			obj14 = 0;
			QueryFileOptions options = default;
			eOSTitleStorageInterface.QueryFile(ref options, null, completionCallback);
		}
	}

	[Token(Token = "0x60002CD")]
	[Address(RVA = "0x1C2AF4C", Offset = "0x1C26F4C", Length = "0x98")]
	private void OnFileReceived(ref ReadFileCallbackInfo data)
	{
		string text = data.Filename__BackingField;
		// not recovered: Unmanaged memory load: [3CE4128]
		object obj = 0;
		// not recovered: Method not found @2356DA4
	}

	[Token(Token = "0x60002CE")]
	[Address(RVA = "0x1C2AFE4", Offset = "0x1C26FE4", Length = "0x15C")]
	private unsafe void OnFileTransferProgressUpdated(ref FileTransferProgressCallbackInfo data)
	{
		if (data.TotalFileSizeBytes__BackingField == 0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [3CDC968]
		object obj2 = 0;
		// not recovered: Method not found @1833988
		object obj3 = default;
		bool flag = obj3 == null;
		object obj5 = default;
		object obj4 = (object)(&obj5);
		object[] array = default;
		IndexOutOfRangeException ex = default;
		object obj6;
		if (!flag)
		{
			nint num = (nint)array;
			// not recovered: Unmanaged memory load: [v139 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
			obj4 = 0;
			// not recovered: Method not found @1833984
			bool flag2 = ex == null;
			// not recovered: Unmanaged memory load: [v139 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
			obj6 = 0;
			if (flag2)
			{
				goto IL_0203;
			}
		}
		if (array.Length != 0)
		{
			object obj7 = array + 32;
			obj7 = obj3;
			// not recovered: Method not found @1833880
			// not recovered: Method not found @1833988
			object obj8 = default;
			bool flag3 = obj8 == null;
			object obj9 = default;
			obj4 = (object)(&obj9);
			if (!flag3)
			{
				nint num2 = (nint)array;
				// not recovered: Unmanaged memory load: [v174 @ X8_v17 (Il2CppClass<System.Object[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag4 = ex == null;
				// not recovered: Unmanaged memory load: [v174 @ X8_v17 (Il2CppClass<System.Object[]>)+40]
				obj6 = 0;
				if (flag4)
				{
					goto IL_0203;
				}
			}
			object obj10 = array.Length & 0xFFFFFFFEL;
			if (obj10 != null)
			{
				// not recovered: Unmanaged memory load: [3CE4130]
				object format = 0;
				object obj11 = array + 40;
				obj11 = obj8;
				// not recovered: Method not found @1833880
				Debug.LogFormat((string)format, array);
				return;
			}
		}
		ex = new IndexOutOfRangeException();
		obj6 = obj4;
		goto IL_0203;
		IL_0203:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex2 = new ArgumentNullException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x60002CF")]
	[Address(RVA = "0x1C2B140", Offset = "0x1C27140", Length = "0xD4")]
	private ReadResult OnFileDataReceived(ref ReadFileDataCallbackInfo data)
	{
		string text = data.Filename__BackingField;
		// not recovered: Method not found @2357258
		object obj = default;
		bool flag = (nint)obj < 3;
		object obj2 = !flag;
		if (obj2 == null)
		{
			object obj3 = 10874880 + 2196;
			// not recovered: Unmanaged memory load: [v95 @ X8_v5+v58 @ X0_v18*4]
			return (ReadResult)0;
		}
		// not recovered: Method not found @18338E0
		ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException();
		// not recovered: Method not found @18338E0
		ArgumentNullException ex2 = new ArgumentNullException();
		return (ReadResult)ex2;
	}

	[Token(Token = "0x60002D0")]
	[Address(RVA = "0x1C2B214", Offset = "0x1C27214", Length = "0x118")]
	static TitleStorageService()
	{
		// not recovered: Unmanaged memory load: [3CE4140]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4148]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE4160]
		object obj3 = 0;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [3CE4158]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE4150]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CE40E0]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v62 @ X0_v3+98]
		object obj8 = 0;
		Func<System.__Canon> func = new Func<System.__Canon>(obj8, (IntPtr)obj3);
		object obj9 = null;
		// not recovered: Method not found @2A004BC
		object obj10 = obj7;
		// not recovered: Unmanaged memory load: [v88 @ X8_v5+98]
		object obj11 = 0;
		obj11 = obj9;
		object obj12 = obj7;
		// not recovered: Method not found @1833880
	}
}
