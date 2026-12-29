using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Epic.OnlineServices;
using Epic.OnlineServices.PlayerDataStorage;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000065")]
public class PlayerDataStorageService : StorageService<PlayerDataStorageFileTransferRequestWrapper>
{
	[CompilerGenerated]
	[Token(Token = "0x40001C6")]
	[FieldOffset(Offset = "0x48")]
	private Action m_OnFileListUpdated;

	[Token(Token = "0x40001C7")]
	private static readonly Lazy<PlayerDataStorageService> s_LazyInstance;

	[Token(Token = "0x17000016")]
	public static PlayerDataStorageService Instance
	{
		[Token(Token = "0x60002A7")]
		[Address(RVA = "0x1C27A10", Offset = "0x1C23A10", Length = "0x78")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE3F60]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [3CE3F68]
				object obj4 = 0;
				// not recovered: Method not found @2A00CDC
				PlayerDataStorageService result = default;
				return result;
			}
			return (PlayerDataStorageService)(object)new NullReferenceException();
		}
	}

	[Token(Token = "0x14000004")]
	public event Action OnFileListUpdated
	{
		[CompilerGenerated]
		[Token(Token = "0x60002A5")]
		[Address(RVA = "0x1C278B0", Offset = "0x1C238B0", Length = "0xB0")]
		add
		{
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj = 0;
			object obj2 = this + 72;
			Delegate obj3 = (Delegate)obj2;
			Delegate obj6 = default;
			while (true)
			{
				Delegate obj4 = Delegate.Combine(obj3, value);
				if ((object)obj4 != null && obj4 != obj)
				{
					break;
				}
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj5 = (((object)obj6 != obj3) ? obj6 : obj3);
				// not recovered: Method not found @1835088
				bool flag = (object)obj5 != obj3;
				obj3 = obj5;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x60002A6")]
		[Address(RVA = "0x1C27960", Offset = "0x1C23960", Length = "0xB0")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj = 0;
			object obj2 = this + 72;
			Delegate obj3 = (Delegate)obj2;
			Delegate obj6 = default;
			while (true)
			{
				Delegate obj4 = Delegate.Remove(obj3, value);
				if ((object)obj4 != null && obj4 != obj)
				{
					break;
				}
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj5 = (((object)obj6 != obj3) ? obj6 : obj3);
				// not recovered: Method not found @1835088
				bool flag = (object)obj5 != obj3;
				obj3 = obj5;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[Token(Token = "0x60002A8")]
	[Address(RVA = "0x1C27A88", Offset = "0x1C23A88", Length = "0x8")]
	private PlayerDataStorageService()
	{
		// not recovered: Method not found @235751C
	}

	[Token(Token = "0x60002A9")]
	[Address(RVA = "0x1C27A90", Offset = "0x1C23A90", Length = "0x168")]
	public void QueryFileList()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v103 @ X0_v10+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v81 @ X8_v8+10]
		bool flag = (Handle)0 == null;
		bool flag2 = !flag;
		object obj4 = !flag2;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [v81 @ X8_v8+10]
			if (((ProductUserId)0).IsValid())
			{
				// not recovered: Method not found @1833880
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				PlayerDataStorageInterface playerDataStorageInterface = instance2.GetPlayerDataStorageInterface();
				// not recovered: Unmanaged memory load: [3CE3F70]
				object obj5 = 0;
				object obj6 = default;
				OnQueryFileListCompleteCallback completionCallback = new OnQueryFileListCompleteCallback(this, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE3F78]
				obj6 = 0;
				QueryFileListOptions queryFileListOptions = default;
				playerDataStorageInterface.QueryFileList(ref queryFileListOptions, null, completionCallback);
			}
		}
	}

	[Token(Token = "0x60002AA")]
	[Address(RVA = "0x1C27BF8", Offset = "0x1C23BF8", Length = "0x358")]
	public unsafe void DownloadFile(string fileName, Action downloadCompletedCallback = null)
	{
		// not recovered: Unmanaged memory load: [3CE3F80]
		object obj = 0;
		object obj2 = new object();
		object obj3 = obj2 + 16;
		obj3 = fileName;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 72;
		obj4 = downloadCompletedCallback;
		// not recovered: Method not found @1833880
		object obj5 = obj2 + 80;
		obj5 = this;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj6 = 0;
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [v232 @ X0_v20+98]
		object obj8 = 0;
		object obj9 = obj2 + 24;
		// not recovered: Unmanaged memory load: [v128 @ X8_v8+10]
		obj9 = 0;
		// not recovered: Method not found @1833880
		bool flag = (Handle)obj9 == null;
		bool flag2 = !flag;
		object obj10 = !flag2;
		if (obj10 == null && ((ProductUserId)obj9).IsValid())
		{
			// not recovered: Method not found @1833880
			Utf8String utf8String = (string)obj3;
			object obj12 = default;
			object obj11 = (nint)(&obj12) | (nint)8;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD9E98]
			object obj13 = 0;
			object obj14 = default;
			OnReadFileDataCallback onReadFileDataCallback = new OnReadFileDataCallback(this, (IntPtr)obj14);
			// not recovered: Unmanaged memory load: [3CE3F98]
			obj14 = 0;
			object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj12, 24));
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CE3F88]
			object obj16 = 0;
			object obj17 = default;
			OnFileTransferProgressCallback onFileTransferProgressCallback = new OnFileTransferProgressCallback(this, (IntPtr)obj17);
			// not recovered: Unmanaged memory load: [3CE3FA0]
			obj17 = 0;
			object obj18 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj12, 32));
			// not recovered: Method not found @1833880
			object obj19 = obj2 + 32;
			_ = 4096;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v56 @ X0_v3 (System.Object)+10]
			Utf8String utf8String2 = (string)0;
			object obj21 = default;
			object obj20 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj21, 8));
			// not recovered: Method not found @1833880
			// not recovered: Method not found @1833880
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			PlayerDataStorageInterface playerDataStorageInterface = instance2.GetPlayerDataStorageInterface();
			// not recovered: Unmanaged memory load: [3CE3F90]
			object obj22 = 0;
			object obj23 = default;
			OnQueryFileCompleteCallback completionCallback = new OnQueryFileCompleteCallback(obj2, (IntPtr)obj23);
			// not recovered: Unmanaged memory load: [3CE3FA8]
			obj23 = 0;
			QueryFileOptions queryFileOptions = default;
			playerDataStorageInterface.QueryFile(ref queryFileOptions, null, completionCallback);
		}
	}

	[Token(Token = "0x60002AB")]
	[Address(RVA = "0x1C27F58", Offset = "0x1C23F58", Length = "0x480")]
	public unsafe bool StartFileDataUpload(string fileName, Action fileCreatedCallback = null)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		bool flag = instance == null;
		WriteFileOptions writeFileOptions = (WriteFileOptions)0;
		Action action = fileCreatedCallback;
		string text = fileName;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v236 @ X0_v15+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v165 @ X8_v10+10]
			bool flag2 = (Handle)0 == null;
			bool flag3 = !flag2;
			object obj4 = !flag3;
			if (obj4 != null)
			{
				goto IL_04d5;
			}
			// not recovered: Unmanaged memory load: [v165 @ X8_v10+10]
			bool flag4 = (nint)0 == 0;
			writeFileOptions = (WriteFileOptions)0;
			action = null;
			text = null;
			if (!flag4)
			{
				// not recovered: Unmanaged memory load: [v165 @ X8_v10+10]
				if (!((ProductUserId)0).IsValid())
				{
					goto IL_04d5;
				}
				// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+40]
				bool flag5 = (nint)0 == 0;
				writeFileOptions = (WriteFileOptions)0;
				action = null;
				text = null;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [3CE3FB0]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+40]
					bool flag6 = ((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)fileName, out var value);
					bool flag7 = !flag6;
					object obj6 = !flag7;
					object obj7 = ~obj6;
					System.__Canon _Canon = ((obj7 != null) ? null : value);
					// not recovered: Method not found @1833880
					Utf8String utf8String = fileName;
					WriteFileOptions writeFileOptions2 = default;
					object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref writeFileOptions2, 8));
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD9EC0]
					object obj9 = 0;
					object obj10 = default;
					OnWriteFileDataCallback onWriteFileDataCallback = new OnWriteFileDataCallback(this, (IntPtr)obj10);
					// not recovered: Unmanaged memory load: [3CE3FC8]
					obj10 = 0;
					object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref writeFileOptions2, 24));
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE3F88]
					object obj12 = 0;
					object obj13 = default;
					OnFileTransferProgressCallback onFileTransferProgressCallback = new OnFileTransferProgressCallback(this, (IntPtr)obj13);
					// not recovered: Unmanaged memory load: [3CE3FA0]
					obj13 = 0;
					object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref writeFileOptions2, 32));
					// not recovered: Method not found @1833880
					EOSManager.EOSSingleton instance2 = EOSManager.Instance;
					bool flag8 = instance2 == null;
					object obj15 = 4096;
					writeFileOptions = writeFileOptions2;
					nint num = unchecked((nint)null);
					action = (Action)obj13;
					text = (string)(object)onFileTransferProgressCallback;
					if (!flag8)
					{
						PlayerDataStorageInterface playerDataStorageInterface = instance2.GetPlayerDataStorageInterface();
						// not recovered: Unmanaged memory load: [3CD9EB8]
						object obj16 = 0;
						object obj17 = default;
						OnWriteFileCompleteCallback onWriteFileCompleteCallback = new OnWriteFileCompleteCallback(this, (IntPtr)obj17);
						// not recovered: Unmanaged memory load: [3CE3FD0]
						obj17 = 0;
						bool flag9 = (object)playerDataStorageInterface == null;
						obj15 = 4096;
						writeFileOptions = writeFileOptions2;
						num = unchecked((nint)null);
						action = (Action)obj17;
						text = (string)(object)this;
						if (!flag9)
						{
							WriteFileOptions writeOptions = default;
							PlayerDataStorageFileTransferRequest playerDataStorageFileTransferRequest = playerDataStorageInterface.WriteFile(ref writeOptions, fileCreatedCallback, onWriteFileCompleteCallback);
							if (playerDataStorageFileTransferRequest == null)
							{
								// not recovered: Unmanaged memory load: [3CD4F58]
								object obj18 = 0;
								// not recovered: Unknown call target operand: "SzArrayNew"
								object[] array = default;
								bool flag10 = array == null;
								object obj19 = 0;
								obj15 = 4096;
								writeFileOptions = writeFileOptions2;
								num = (nint)onWriteFileCompleteCallback;
								action = null;
								text = (string)1;
								if (!flag10)
								{
									bool flag11 = fileName == null;
									string text2 = (string)1;
									if (!flag11)
									{
										nint num2 = (nint)array;
										// not recovered: Unmanaged memory load: [v269 @ X8_v50 (Il2CppClass<System.Object[]>)+40]
										text2 = (string)0;
										// not recovered: Method not found @1833984
										bool flag12 = ex == null;
										obj19 = 0;
										obj15 = 4096;
										writeFileOptions = writeFileOptions2;
										num = (nint)onWriteFileCompleteCallback;
										action = null;
										// not recovered: Unmanaged memory load: [v269 @ X8_v50 (Il2CppClass<System.Object[]>)+40]
										text = (string)0;
										if (flag12)
										{
											goto IL_0716;
										}
									}
									bool flag13 = array.Length == 0;
									obj19 = 0;
									obj15 = 4096;
									writeFileOptions = writeFileOptions2;
									num = (nint)onWriteFileCompleteCallback;
									action = null;
									text = text2;
									if (!flag13)
									{
										object obj20 = array + 32;
										obj20 = fileName;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [3CE3FE0]
										object format = 0;
										Debug.LogErrorFormat((string)format, array);
										goto IL_04d5;
									}
									goto IL_0708;
								}
							}
							else
							{
								// not recovered: Unmanaged memory load: [3CE3FD8]
								object obj21 = 0;
								// not recovered: Method not found @23570EC
								PlayerDataStorageFileTransferRequestWrapper playerDataStorageFileTransferRequestWrapper = playerDataStorageFileTransferRequest;
								object obj22 = this + 32;
								obj22 = playerDataStorageFileTransferRequestWrapper;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CE3FC0]
								object obj23 = 0;
								EOSTransferInProgress eOSTransferInProgress = new EOSTransferInProgress();
								bool flag14 = eOSTransferInProgress == null;
								object obj19 = 0;
								obj15 = 4096;
								writeFileOptions = writeFileOptions2;
								num = (nint)onWriteFileCompleteCallback;
								action = null;
								text = null;
								if (!flag14)
								{
									eOSTransferInProgress.Download = false;
									bool flag15 = _Canon == null;
									action = null;
									text = null;
									if (!flag15)
									{
										Encoding uTF = Encoding.UTF8;
										bool flag16 = uTF == null;
										obj19 = 0;
										obj15 = 4096;
										writeFileOptions = writeFileOptions2;
										num = (nint)onWriteFileCompleteCallback;
										action = null;
										text = null;
										if (flag16)
										{
											goto IL_06fa;
										}
										nint num3 = (nint)uTF;
										// not recovered: Indirect call: [v528 @ X8_v40 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
										byte[] array2 = default;
										eOSTransferInProgress.Data = array2;
										action = null;
										text = (string)(object)array2;
									}
									eOSTransferInProgress.CurrentIndex = 0u;
									// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+38]
									bool flag17 = (nint)0 == 0;
									obj19 = 0;
									obj15 = 4096;
									writeFileOptions = writeFileOptions2;
									num = (nint)onWriteFileCompleteCallback;
									if (!flag17)
									{
										// not recovered: Unmanaged memory load: [3CE3FB8]
										object obj24 = 0;
										// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+38]
										((Dictionary<System.__Canon, System.__Canon>)0)[(System.__Canon)(object)fileName] = (System.__Canon)(object)eOSTransferInProgress;
										object obj25 = this + 40;
										obj25 = fileName;
										// not recovered: Method not found @1833880
										return true;
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_06fa;
		IL_0716:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex2 = new ArgumentNullException();
		return (byte)(int)ex2 != 0;
		IL_06fa:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0708;
		IL_04d5:
		return false;
		IL_0708:
		ex = new IndexOutOfRangeException();
		goto IL_0716;
	}

	[Token(Token = "0x60002AC")]
	[Address(RVA = "0x1C283D8", Offset = "0x1C243D8", Length = "0x4AC")]
	private unsafe void SetFileList(List<string> fileNames)
	{
		bool flag = fileNames == null;
		Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
		System.__Canon _Canon = default;
		NullReferenceException ex = (NullReferenceException)(object)_Canon;
		List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)0;
		List<string> list = fileNames;
		object obj4 = default;
		object obj5 = default;
		object obj6 = default;
		object obj7 = default;
		object obj9 = default;
		System.__Canon _Canon2;
		NullReferenceException ex3 = default;
		NullReferenceException ex4;
		NullReferenceException ex5;
		List<System.__Canon>.Enumerator enumerator5;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CE3FB0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE3FE8]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CD4DC0]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD4DB8]
			obj4 = 0;
			// not recovered: Unmanaged memory load: [3CE3FF8]
			obj5 = 0;
			// not recovered: Unmanaged memory load: [3CD4DB0]
			obj6 = 0;
			// not recovered: Unmanaged memory load: [3CD4DA8]
			obj7 = 0;
			// not recovered: Unmanaged memory load: [3CE3FF0]
			object obj8 = 0;
			List<System.__Canon>.Enumerator enumerator3 = ((List<System.__Canon>)(object)fileNames).GetEnumerator();
			List<System.__Canon>.Enumerator enumerator4 = default;
			NullReferenceException ex2;
			while (enumerator2.MoveNext())
			{
				// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+40]
				bool flag2 = (nint)0 == 0;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
				ex = null;
				enumerator2 = enumerator4;
				obj9 = 0;
				ex2 = (NullReferenceException)(&enumerator2);
				enumerator5 = enumerator4;
				_Canon2 = null;
				ex3 = (NullReferenceException)(&enumerator2);
				if (flag2)
				{
					goto IL_0674;
				}
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+40]
				bool flag3 = ((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue(_Canon, out var value);
				bool flag4 = !flag3;
				object obj11 = !flag4;
				nint num = (nint)(&value);
				if (obj11 != null)
				{
					continue;
				}
				// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+40]
				bool flag5 = (nint)0 == 0;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
				num = (nint)(&value);
				ex = null;
				enumerator2 = enumerator4;
				obj9 = 0;
				ex2 = (NullReferenceException)(&enumerator2);
				enumerator5 = enumerator4;
				_Canon2 = _Canon;
				ex3 = (NullReferenceException)(&enumerator2);
				if (!flag5)
				{
					obj10 = obj2;
					// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+40]
					((Dictionary<System.__Canon, System.__Canon>)0).Add(_Canon, null);
					num = unchecked((nint)null);
					continue;
				}
				goto IL_0690;
			}
			// not recovered: Method not found @277284C
			enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
			ex4 = null;
			enumerator2 = enumerator4;
			obj9 = 0;
			ex2 = (NullReferenceException)(&enumerator2);
			enumerator5 = enumerator4;
			list = null;
			ex3 = (NullReferenceException)(&enumerator2);
			ex5 = (NullReferenceException)(&enumerator2);
			goto IL_0237;
		}
		goto IL_06b4;
		IL_06b4:
		ex5 = new NullReferenceException();
		goto IL_06c2;
		IL_06c2:
		// not recovered: Method not found @186C100
		object obj12;
		OutOfMemoryException ex6;
		if ((nint)list == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			ex = (NullReferenceException)1;
			obj12 = obj9;
		}
		else
		{
			bool flag6 = (nint)list != 1;
			OutOfMemoryException ex7 = default;
			ex6 = ex7;
			if (flag6)
			{
				goto IL_08a6;
			}
			// not recovered: Method not found @3AE3D70
			object obj13 = default;
			obj12 = obj13;
			// not recovered: Method not found @3AE3D80
			obj9 = obj13;
		}
		// not recovered: Method not found @277284C
		bool flag7 = obj12 == null;
		ex4 = ex;
		list = null;
		ex5 = ex3;
		if (flag7)
		{
			goto IL_0237;
		}
		OutOfMemoryException ex8 = new OutOfMemoryException();
		list = null;
		ex6 = ex8;
		goto IL_08a6;
		IL_0237:
		bool flag8 = ex4 == null;
		object obj14 = !flag8;
		ex = ex4;
		List<System.__Canon>.Enumerator enumerator7 = default;
		if (obj14 == null)
		{
			List<System.__Canon> list2 = new List<System.__Canon>();
			list = (List<string>)obj4;
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+40]
			bool flag9 = (nint)0 == 0;
			ex = ex4;
			if (!flag9)
			{
				list = (List<string>)obj5;
				// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+40]
				Dictionary<System.__Canon, System.__Canon>.KeyCollection keys = ((Dictionary<System.__Canon, System.__Canon>)0).Keys;
				bool flag10 = keys == null;
				ex = ex4;
				if (!flag10)
				{
					Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator6 = keys.GetEnumerator();
					NullReferenceException ex2 = (NullReferenceException)(&enumerator);
					while (enumerator.MoveNext())
					{
						nint num = (nint)obj6;
						bool flag11 = ((List<System.__Canon>)(object)fileNames).Contains((System.__Canon)(object)ex4);
						bool flag12 = !flag11;
						object obj15 = !flag12;
						if (obj15 != null)
						{
							continue;
						}
						if (list2 != null)
						{
							System.__Canon[] items = list2._items;
							ex2 = (NullReferenceException)obj7;
							int version = list2._version + 1;
							list2._version = version;
							if (list2._items != null)
							{
								version = list2._size;
								bool flag13 = list2._size < items.Length;
								object obj16 = !flag13;
								if (obj16 == null)
								{
									int size = list2._size + 1;
									list2._size = size;
									ex2 = (NullReferenceException)items.Length;
									bool flag14 = list2._size < items.Length;
									object obj17 = !flag14;
									enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)enumerator7;
									ex = null;
									obj9 = 0;
									enumerator5 = enumerator7;
									list = (List<string>)(object)ex4;
									ex3 = (NullReferenceException)(&enumerator);
									if (obj17 == null)
									{
										object obj18 = list2._items + list2._size;
										object obj19 = obj18 + 32;
										obj19 = ex4;
										// not recovered: Method not found @1833880
										continue;
									}
									goto IL_06a6;
								}
								object stackTrace = ((Exception)ex2)._stackTrace;
								// not recovered: Unmanaged memory load: [v649 @ X8_v24 (System.Object)+58]
								num = 0;
								list2.AddWithResize((System.__Canon)(object)ex4);
								continue;
							}
						}
						goto IL_0638;
					}
					// not recovered: Method not found @27B03C4
					enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)enumerator7;
					ex = null;
					obj9 = 0;
					ex2 = null;
					enumerator5 = enumerator7;
					list = null;
					ex3 = (NullReferenceException)(&enumerator);
					ex5 = (NullReferenceException)(&enumerator);
					goto IL_06c2;
				}
			}
			goto IL_06b4;
		}
		goto IL_06c2;
		IL_0674:
		NullReferenceException ex9 = new NullReferenceException();
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_0690;
		IL_0638:
		NullReferenceException ex11 = new NullReferenceException();
		enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)enumerator7;
		ex = null;
		obj9 = 0;
		enumerator5 = enumerator7;
		_Canon2 = (System.__Canon)(object)ex4;
		ex3 = (NullReferenceException)(&enumerator);
		goto IL_0674;
		IL_08a6:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0690:
		NullReferenceException ex12 = new NullReferenceException();
		list = (List<string>)(object)_Canon2;
		goto IL_06a6;
		IL_06a6:
		IndexOutOfRangeException ex13 = new IndexOutOfRangeException();
		goto IL_06b4;
	}

	[Token(Token = "0x60002AD")]
	[Address(RVA = "0x1C28884", Offset = "0x1C24884", Length = "0x9C")]
	public void AddFile(string fileName, string fileContent, Action fileCreatedCallback = null)
	{
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+40]
		((Dictionary<System.__Canon, System.__Canon>)0)[(System.__Canon)(object)fileName] = (System.__Canon)(object)fileContent;
		if (!StartFileDataUpload(fileName, fileCreatedCallback))
		{
			bool flag = EraseLocalData(fileName);
		}
	}

	[Token(Token = "0x60002AE")]
	[Address(RVA = "0x1C28978", Offset = "0x1C24978", Length = "0x1EC")]
	public unsafe void CopyFile(string sourceFileName, string destinationFileName)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v126 @ X0_v10+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v104 @ X8_v8+10]
		bool flag = (Handle)0 == null;
		bool flag2 = !flag;
		object obj4 = !flag2;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [v104 @ X8_v8+10]
			if (((ProductUserId)0).IsValid())
			{
				// not recovered: Method not found @1833880
				Utf8String utf8String = sourceFileName;
				DuplicateFileOptions duplicateFileOptions = default;
				object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref duplicateFileOptions, 8));
				// not recovered: Method not found @1833880
				Utf8String utf8String2 = destinationFileName;
				object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref duplicateFileOptions, 16));
				// not recovered: Method not found @1833880
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				PlayerDataStorageInterface playerDataStorageInterface = instance2.GetPlayerDataStorageInterface();
				// not recovered: Unmanaged memory load: [3CE4008]
				object obj7 = 0;
				object obj8 = default;
				OnDuplicateFileCompleteCallback completionCallback = new OnDuplicateFileCompleteCallback(this, (IntPtr)obj8);
				// not recovered: Unmanaged memory load: [3CE4010]
				obj8 = 0;
				DuplicateFileOptions duplicateOptions = default;
				playerDataStorageInterface.DuplicateFile(ref duplicateOptions, null, completionCallback);
			}
		}
	}

	[Token(Token = "0x60002AF")]
	[Address(RVA = "0x1C28B64", Offset = "0x1C24B64", Length = "0x1C8")]
	public unsafe void DeleteFile(string fileName)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v116 @ X0_v10+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v93 @ X8_v8+10]
		bool flag = (Handle)0 == null;
		bool flag2 = !flag;
		object obj4 = !flag2;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [v93 @ X8_v8+10]
			if (((ProductUserId)0).IsValid())
			{
				bool flag3 = EraseLocalData(fileName);
				// not recovered: Method not found @1833880
				Utf8String utf8String = fileName;
				DeleteFileOptions deleteFileOptions = default;
				object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref deleteFileOptions, 8));
				// not recovered: Method not found @1833880
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				PlayerDataStorageInterface playerDataStorageInterface = instance2.GetPlayerDataStorageInterface();
				// not recovered: Unmanaged memory load: [3CE4018]
				object obj6 = 0;
				object obj7 = default;
				OnDeleteFileCompleteCallback completionCallback = new OnDeleteFileCompleteCallback(this, (IntPtr)obj7);
				// not recovered: Unmanaged memory load: [3CE4020]
				obj7 = 0;
				DeleteFileOptions deleteOptions = default;
				playerDataStorageInterface.DeleteFile(ref deleteOptions, null, completionCallback);
			}
		}
	}

	[Token(Token = "0x60002B0")]
	[Address(RVA = "0x1C28D2C", Offset = "0x1C24D2C", Length = "0x70")]
	public string GetCachedFileContent(string fileName)
	{
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+40]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+40]
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)fileName, out var value);
			return (string)(object)value;
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x60002B1")]
	[Address(RVA = "0x1C28920", Offset = "0x1C24920", Length = "0x58")]
	private bool EraseLocalData(string entryName)
	{
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+40]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+40]
			return ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)entryName);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60002B2")]
	[Address(RVA = "0x1C28D9C", Offset = "0x1C24D9C", Length = "0x1EC")]
	private unsafe WriteResult SendData(string fileName, out ArraySegment<byte> data)
	{
		ref ArraySegment<byte> reference = ref *(ArraySegment<byte>*)null;
		_ = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+38]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+38]
			if (!((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)fileName, out var value))
			{
				// not recovered: Unmanaged memory load: [3CE4030]
				object message = 0;
				Debug.LogError(message);
				return WriteResult.CancelRequest;
			}
			if (value != null)
			{
				if (~(((EOSTransferInProgress)(object)value).Download ? 1u : 0u) == 0)
				{
					// not recovered: Unmanaged memory load: [3CE4038]
					object message2 = 0;
					Debug.LogError(message2);
					return WriteResult.FailRequest;
				}
				if (((EOSTransferInProgress)(object)value).IsDone())
				{
					return WriteResult.CompleteRequest;
				}
				if (value != null)
				{
					uint totalSize = ((EOSTransferInProgress)(object)value).TotalSize;
					if (value != null)
					{
						// not recovered: Unmanaged memory load: [v49 @ stack_-28_v3 (System.__Canon)+14]
						uint val = (uint)((nuint)(int)totalSize - (nuint)0u);
						uint num = Math.Min(4096u, val);
						if (num != 0)
						{
							if (value == null)
							{
								goto IL_0274;
							}
							// not recovered: Method not found @2724860
							reference = ref *(ArraySegment<byte>*)null;
							// not recovered: Method not found @1833880
						}
						if (value != null)
						{
							uint currentIndex = ((EOSTransferInProgress)(object)value).CurrentIndex + num;
							((EOSTransferInProgress)(object)value).CurrentIndex = currentIndex;
							bool flag = ((EOSTransferInProgress)(object)value).IsDone();
							bool flag2 = !flag;
							object obj = !flag2;
							object obj2 = ~obj;
							if (obj2 == null)
							{
								return WriteResult.CompleteRequest;
							}
							return WriteResult.ContinueWriting;
						}
					}
				}
			}
		}
		goto IL_0274;
		IL_0274:
		NullReferenceException ex = new NullReferenceException();
		return (WriteResult)ex;
	}

	[Token(Token = "0x60002B3")]
	[Address(RVA = "0x1C28F88", Offset = "0x1C24F88", Length = "0x188")]
	private void FinishFileUpload(string fileName, Action fileUploadCallback = null)
	{
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+38]
		if (!((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)fileName, out var value))
		{
			return;
		}
		if (~(((EOSTransferInProgress)(object)value).Download ? 1u : 0u) == 0)
		{
			// not recovered: Unmanaged memory load: [3CE4050]
			object message = 0;
			Debug.LogError(message);
			return;
		}
		bool flag = ((EOSTransferInProgress)(object)value).IsDone();
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CE4058]
			object message2 = 0;
			Debug.LogError(message2);
		}
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+38]
		bool flag3 = ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)fileName);
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.PlayerDataStorageService)+28]
		if (fileName.Equals((string)0, StringComparison.OrdinalIgnoreCase))
		{
			// not recovered: Unmanaged memory load: [3CE4048]
			object obj2 = 0;
			// not recovered: Method not found @2356A14
		}
		if (fileUploadCallback != null)
		{
			// not recovered: Indirect call: fileUploadCallback.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x60002B4")]
	[Address(RVA = "0x1C29110", Offset = "0x1C25110", Length = "0x10")]
	protected override void OnLoggedIn(AuthenticationListener.LoginChangeKind changeType)
	{
		if (changeType == AuthenticationListener.LoginChangeKind.Connect)
		{
			QueryFileList();
		}
	}

	[Token(Token = "0x60002B5")]
	[Address(RVA = "0x1C29120", Offset = "0x1C25120", Length = "0x88")]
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

	[Token(Token = "0x60002B6")]
	[Address(RVA = "0x1C291A8", Offset = "0x1C251A8", Length = "0x480")]
	private unsafe void OnQueryFileListCompleted(ref QueryFileListCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		List<System.__Canon> list;
		FileMetadata? outMetadata;
		object obj24 = default;
		object format;
		object[] args;
		object obj8 = default;
		nint num;
		Handle handle;
		Handle handle2;
		IndexOutOfRangeException ex = default;
		if (data.ResultCode__BackingField == Result.Success || data.ResultCode__BackingField == Result.NotFound)
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			bool flag = instance == null;
			handle = null;
			handle2 = null;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v528 @ X0_v20+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v201 @ X8_v15+10]
				bool flag2 = (Handle)0 == null;
				bool flag3 = !flag2;
				object obj4 = !flag3;
				if (obj4 != null)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [v201 @ X8_v15+10]
				bool flag4 = (nint)0 == 0;
				num = unchecked((nint)null);
				handle = null;
				handle2 = null;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [v201 @ X8_v15+10]
					if (!((ProductUserId)0).IsValid())
					{
						return;
					}
					// not recovered: Unmanaged memory load: [3CE4060]
					object message = 0;
					Debug.Log(message);
					EOSManager.EOSSingleton instance2 = EOSManager.Instance;
					bool flag5 = instance2 == null;
					num = unchecked((nint)null);
					handle = null;
					handle2 = null;
					if (!flag5)
					{
						PlayerDataStorageInterface playerDataStorageInterface = instance2.GetPlayerDataStorageInterface();
						// not recovered: Unmanaged memory load: [3CD4DC0]
						object obj5 = 0;
						list = new List<System.__Canon>();
						bool flag6 = data.FileCount__BackingField == 0;
						nint num2 = unchecked((nint)null);
						Handle handle3 = null;
						if (flag6)
						{
							goto IL_04de;
						}
						// not recovered: Unmanaged memory load: [3CD4DA8]
						object obj6 = 0;
						Handle handle4 = null;
						object obj7 = obj8;
						num = unchecked((nint)null);
						Handle handle5 = null;
						object obj9 = 0;
						object obj10 = 0;
						CopyFileMetadataAtIndexOptions copyFileMetadataOptions = default;
						Utf8String utf8String = default;
						while (true)
						{
							// not recovered: Method not found @1833880
							bool flag7 = (object)playerDataStorageInterface == null;
							obj8 = obj7;
							// not recovered: Unmanaged memory load: [v201 @ X8_v15+10]
							handle = (Handle)0;
							// not recovered: Unmanaged memory load: [v201 @ X8_v15+10]
							handle2 = (Handle)0;
							if (flag7)
							{
								break;
							}
							Result result = playerDataStorageInterface.CopyFileMetadataAtIndex(ref copyFileMetadataOptions, out outMetadata);
							bool flag8 = result == Result.Success;
							object obj11 = !flag8;
							if (obj11 == null)
							{
								bool flag9 = (FileMetadata)outMetadata == (FileMetadata)(object)0;
								num2 = (nint)(&outMetadata);
								if (!flag9)
								{
									bool flag10 = obj9 == null;
									object obj12 = !flag10;
									if (obj12 == null)
									{
										obj9 = 1;
									}
									string value = utf8String;
									bool flag11 = string.IsNullOrEmpty(value);
									bool flag12 = !flag11;
									object obj13 = !flag12;
									num2 = (nint)(&outMetadata);
									if (obj13 == null)
									{
										Utf8String utf8String2 = (((FileMetadata)outMetadata != (FileMetadata)(object)0) ? utf8String : null);
										string text = utf8String2;
										bool flag13 = list == null;
										obj8 = 0;
										num = (nint)(&outMetadata);
										// not recovered: Unmanaged memory load: [v201 @ X8_v15+10]
										handle = (Handle)0;
										handle2 = null;
										if (flag13)
										{
											break;
										}
										System.__Canon[] items = list._items;
										object obj14 = obj6;
										int version = list._version + 1;
										list._version = version;
										bool flag14 = list._items == null;
										obj8 = 0;
										num = (nint)(&outMetadata);
										// not recovered: Unmanaged memory load: [v201 @ X8_v15+10]
										handle = (Handle)0;
										handle2 = null;
										if (flag14)
										{
											break;
										}
										bool flag15 = list._size < items.Length;
										object obj15 = !flag15;
										if (obj15 == null)
										{
											int size = list._size + 1;
											list._size = size;
											obj14 = items.Length;
											bool flag16 = list._size < items.Length;
											object obj16 = !flag16;
											obj8 = 0;
											num = (nint)(&outMetadata);
											// not recovered: Unmanaged memory load: [v201 @ X8_v15+10]
											handle = (Handle)0;
											handle2 = (Handle)(object)text;
											if (obj16 != null)
											{
												goto IL_0812;
											}
											object obj17 = list._items + list._size;
											object obj18 = obj17 + 32;
											obj18 = text;
											// not recovered: Method not found @1833880
											num2 = (nint)(&outMetadata);
										}
										else
										{
											// not recovered: Unmanaged memory load: [v597 @ X9_v9+38]
											object obj19 = 0;
											// not recovered: Unmanaged memory load: [v667 @ X8_v45+58]
											num2 = 0;
											list.AddWithResize((System.__Canon)(object)text);
										}
									}
								}
								obj10++;
								bool flag17 = (nint)obj10 < (int)data.FileCount__BackingField;
								object obj20 = !flag17;
								object obj21 = ~obj20;
								obj8 = 0;
								// not recovered: Unmanaged memory load: [v201 @ X8_v15+10]
								handle3 = (Handle)0;
								// not recovered: Unmanaged memory load: [v201 @ X8_v15+10]
								handle4 = (Handle)0;
								obj7 = 0;
								num = num2;
								// not recovered: Unmanaged memory load: [v201 @ X8_v15+10]
								handle5 = (Handle)0;
								if (obj21 != null)
								{
									continue;
								}
								goto IL_04de;
							}
							goto IL_066b;
						}
					}
				}
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj22 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj23 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag18 = array == null;
			handle = null;
			handle2 = (Handle)(&obj24);
			if (!flag18)
			{
				object obj25 = default;
				bool flag19 = obj25 == null;
				Handle handle6 = (Handle)(&obj24);
				if (!flag19)
				{
					nint num3 = (nint)array;
					// not recovered: Unmanaged memory load: [v520 @ X8_v59 (Il2CppClass<System.Object[]>)+40]
					handle6 = (Handle)0;
					// not recovered: Method not found @1833984
					bool flag20 = ex == null;
					handle = null;
					// not recovered: Unmanaged memory load: [v520 @ X8_v59 (Il2CppClass<System.Object[]>)+40]
					handle2 = (Handle)0;
					if (flag20)
					{
						goto IL_0820;
					}
				}
				bool flag21 = array.Length == 0;
				handle = null;
				handle2 = handle6;
				if (flag21)
				{
					goto IL_0812;
				}
				object obj26 = array + 32;
				obj26 = obj25;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE4068]
				format = 0;
				args = array;
				goto IL_096b;
			}
		}
		goto IL_0804;
		IL_04de:
		SetFileList((List<string>)(object)list);
		Action action = this.m_OnFileListUpdated;
		if (this.m_OnFileListUpdated != null)
		{
			// not recovered: Indirect call: v202.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
		}
		return;
		IL_0804:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0812;
		IL_0820:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_066b:
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj27 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [3CD87B0]
		object obj28 = 0;
		// not recovered: Method not found @1833988
		object[] array2 = default;
		bool flag22 = array2 == null;
		obj8 = 0;
		num = (nint)(&outMetadata);
		// not recovered: Unmanaged memory load: [v201 @ X8_v15+10]
		handle = (Handle)0;
		handle2 = (Handle)(&obj24);
		if (flag22)
		{
			goto IL_0804;
		}
		object obj29 = default;
		bool flag23 = obj29 == null;
		Handle handle7 = (Handle)(&obj24);
		if (!flag23)
		{
			nint num4 = (nint)array2;
			// not recovered: Unmanaged memory load: [v536 @ X8_v38 (Il2CppClass<System.Object[]>)+40]
			handle7 = (Handle)0;
			// not recovered: Method not found @1833984
			bool flag24 = ex == null;
			obj8 = 0;
			num = (nint)(&outMetadata);
			// not recovered: Unmanaged memory load: [v201 @ X8_v15+10]
			handle = (Handle)0;
			// not recovered: Unmanaged memory load: [v536 @ X8_v38 (Il2CppClass<System.Object[]>)+40]
			handle2 = (Handle)0;
			if (flag24)
			{
				goto IL_0820;
			}
		}
		bool flag25 = array2.Length == 0;
		obj8 = 0;
		num = (nint)(&outMetadata);
		// not recovered: Unmanaged memory load: [v201 @ X8_v15+10]
		handle = (Handle)0;
		handle2 = handle7;
		if (flag25)
		{
			goto IL_0812;
		}
		object obj30 = array2 + 32;
		obj30 = obj29;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE4070]
		format = 0;
		args = array2;
		goto IL_096b;
		IL_0812:
		ex = new IndexOutOfRangeException();
		goto IL_0820;
		IL_096b:
		Debug.LogErrorFormat((string)format, args);
	}

	[Token(Token = "0x60002B7")]
	[Address(RVA = "0x1C29628", Offset = "0x1C25628", Length = "0xD4")]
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

	[Token(Token = "0x60002B8")]
	[Address(RVA = "0x1C296FC", Offset = "0x1C256FC", Length = "0xE4")]
	private void OnFileReceived(ref ReadFileCallbackInfo data)
	{
		while (true)
		{
			string text = data.Filename__BackingField;
			// not recovered: Unmanaged memory load: [3CE4078]
			object obj = 0;
			// not recovered: Method not found @2356DA4
			object obj2 = data.ClientData__BackingField;
			if (data.ClientData__BackingField != null)
			{
				// not recovered: Unmanaged memory load: [3CD4898]
				object obj3 = 0;
				if (obj2 != obj3)
				{
					break;
				}
				// not recovered: Indirect jump: [v65 @ X8_v6 (System.Object)+18] (should have been resolved before IL gen)
				continue;
			}
			break;
		}
	}

	[Token(Token = "0x60002B9")]
	[Address(RVA = "0x1C297E0", Offset = "0x1C257E0", Length = "0x118")]
	private unsafe WriteResult OnFileDataSend(ref WriteFileDataCallbackInfo data, out ArraySegment<byte> outDataBuffer)
	{
		// not recovered: Unmanaged memory load: [3CE4080]
		object obj = 0;
		string fileName = data.Filename__BackingField;
		WriteResult result = SendData(fileName, out var data2);
		// not recovered: Method not found @2724C48
		// not recovered: Method not found @2723BFC
		object obj3 = default;
		object obj2 = obj3 & 1;
		if (obj2 != null)
		{
			ref ArraySegment<byte> reference = ref *(ArraySegment<byte>*)data2;
			// not recovered: Method not found @1833880
		}
		else
		{
			ref ArraySegment<byte> reference = ref *(ArraySegment<byte>*)null;
			_ = 0;
		}
		return result;
	}

	[Token(Token = "0x60002BA")]
	[Address(RVA = "0x1C298F8", Offset = "0x1C258F8", Length = "0x1F8")]
	private unsafe void OnFileSent(ref WriteFileCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		object obj = data.ClientData__BackingField;
		Action fileUploadCallback;
		if (data.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj2 = 0;
			fileUploadCallback = (Action)((obj != obj2) ? null : data.ClientData__BackingField);
		}
		else
		{
			fileUploadCallback = null;
		}
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj3 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj4 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			object obj6;
			object obj7 = default;
			IndexOutOfRangeException ex = default;
			object obj8;
			if (array != null)
			{
				object obj5 = default;
				bool flag = obj5 == null;
				obj6 = (object)(&obj7);
				if (!flag)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v206 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
					obj6 = 0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v206 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
					obj8 = 0;
					if (flag2)
					{
						goto IL_0236;
					}
				}
				if (array.Length != 0)
				{
					object obj9 = array + 32;
					obj9 = obj5;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE4088]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
					string fileName = data.Filename__BackingField;
					FinishFileUpload(fileName, fileUploadCallback);
					return;
				}
			}
			else
			{
				NullReferenceException ex2 = new NullReferenceException();
				obj6 = (object)(&obj7);
			}
			ex = new IndexOutOfRangeException();
			obj8 = obj6;
			goto IL_0236;
		}
		string fileName2 = data.Filename__BackingField;
		FinishFileUpload(fileName2, fileUploadCallback);
		return;
		IL_0236:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x60002BB")]
	[Address(RVA = "0x1C29AF0", Offset = "0x1C25AF0", Length = "0x15C")]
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
				// not recovered: Unmanaged memory load: [3CE4090]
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

	[Token(Token = "0x60002BC")]
	[Address(RVA = "0x1C29C4C", Offset = "0x1C25C4C", Length = "0x144")]
	private unsafe void OnFileCopied(ref DuplicateFileCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj2 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			object obj4;
			object obj5 = default;
			IndexOutOfRangeException ex = default;
			object obj6;
			if (array != null)
			{
				object obj3 = default;
				bool flag = obj3 == null;
				obj4 = (object)(&obj5);
				if (!flag)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v111 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
					obj4 = 0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v111 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
					obj6 = 0;
					if (flag2)
					{
						goto IL_018b;
					}
				}
				if (array.Length != 0)
				{
					object obj7 = array + 32;
					obj7 = obj3;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE4098]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
					return;
				}
			}
			else
			{
				NullReferenceException ex2 = new NullReferenceException();
				obj4 = (object)(&obj5);
			}
			ex = new IndexOutOfRangeException();
			obj6 = obj4;
			goto IL_018b;
		}
		QueryFileList();
		return;
		IL_018b:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x60002BD")]
	[Address(RVA = "0x1C29D90", Offset = "0x1C25D90", Length = "0x144")]
	private unsafe void OnFileRemoved(ref DeleteFileCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj2 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			object obj4;
			object obj5 = default;
			IndexOutOfRangeException ex = default;
			object obj6;
			if (array != null)
			{
				object obj3 = default;
				bool flag = obj3 == null;
				obj4 = (object)(&obj5);
				if (!flag)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v111 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
					obj4 = 0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v111 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
					obj6 = 0;
					if (flag2)
					{
						goto IL_018b;
					}
				}
				if (array.Length != 0)
				{
					object obj7 = array + 32;
					obj7 = obj3;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE40A0]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
					return;
				}
			}
			else
			{
				NullReferenceException ex2 = new NullReferenceException();
				obj4 = (object)(&obj5);
			}
			ex = new IndexOutOfRangeException();
			obj6 = obj4;
			goto IL_018b;
		}
		QueryFileList();
		return;
		IL_018b:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x60002BE")]
	[Address(RVA = "0x1C29ED4", Offset = "0x1C25ED4", Length = "0x118")]
	static PlayerDataStorageService()
	{
		// not recovered: Unmanaged memory load: [3CE40A8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE40B0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE40C8]
		object obj3 = 0;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [3CE40C0]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE40B8]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CE3F60]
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
