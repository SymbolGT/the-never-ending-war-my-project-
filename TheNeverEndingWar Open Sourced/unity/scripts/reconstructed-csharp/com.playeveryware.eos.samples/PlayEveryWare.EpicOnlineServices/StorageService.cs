using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Epic.OnlineServices;
using PlayEveryWare.EpicOnlineServices.Events;
using PlayEveryWare.EpicOnlineServices.Samples;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000010")]
public abstract class StorageService<T> : EOSService
{
	[Token(Token = "0x2000011")]
	protected enum FileTransferResult
	{
		[Token(Token = "0x4000033")]
		FailRequest,
		[Token(Token = "0x4000034")]
		CancelRequest,
		[Token(Token = "0x4000035")]
		ContinueReading
	}

	[Token(Token = "0x400002C")]
	[FieldOffset(Offset = "0x0")]
	protected T CurrentTransferHandle;

	[Token(Token = "0x400002D")]
	[FieldOffset(Offset = "0x0")]
	protected string CurrentTransferName;

	[CompilerGenerated]
	[Token(Token = "0x400002E")]
	[FieldOffset(Offset = "0x0")]
	private EOSResultEventHandler m_OnFileDownloaded;

	[Token(Token = "0x400002F")]
	protected const uint MAX_CHUNK_SIZE = 4096u;

	[Token(Token = "0x4000030")]
	[FieldOffset(Offset = "0x0")]
	protected Dictionary<string, EOSTransferInProgress> _transfersInProgress;

	[Token(Token = "0x4000031")]
	[FieldOffset(Offset = "0x0")]
	protected Dictionary<string, string> _locallyCachedData;

	[Token(Token = "0x14000002")]
	public event EOSResultEventHandler OnFileDownloaded
	{
		[CompilerGenerated]
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x23568B4", Offset = "0x23528B4", Length = "0xB0")]
		add
		{
			// not recovered: Unmanaged memory load: [3CE52E8]
			object obj = 0;
			object obj2 = this + 48;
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
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x2356964", Offset = "0x2352964", Length = "0xB0")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CE52E8]
			object obj = 0;
			object obj2 = this + 48;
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

	[Token(Token = "0x600003E")]
	[Address(RVA = "0x2356A14", Offset = "0x2352A14", Length = "0x144")]
	protected void ClearCurrentTransfer()
	{
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v38 @ X8_v5+98]
		object obj3 = 0;
		object obj4 = this + 40;
		obj4 = obj3;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v41 @ X20_v3-8]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v41 @ X20_v3-8]
		if ((nint)0 == 0)
		{
			return;
		}
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [3CE72C0]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v8+126]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v8+126]
		if ((nint)0 == 0)
		{
			goto IL_00a9;
		}
		// not recovered: Unmanaged memory load: [v49 @ X8_v8+90]
		object obj9 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v185 @ X10_v16-8]
			if (0 == (nint)obj7)
			{
				break;
			}
			obj8--;
			obj9 += 16;
			if ((nint)obj8 != 1)
			{
				continue;
			}
			goto IL_00a9;
		}
		object obj10 = obj9 + 1;
		object obj11 = obj6 + obj10;
		object obj12 = obj11 + 304;
		goto IL_0258;
		IL_018a:
		// not recovered: Method not found @186D9C8
		goto IL_02bb;
		IL_00a9:
		// not recovered: Method not found @186D9C8
		goto IL_0258;
		IL_0258:
		// not recovered: Indirect call: [v200 @ X0_v5] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+20]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+20]
		if ((nint)0 == 0)
		{
			return;
		}
		object obj14 = obj13;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [v204 @ X8_v11+126]
		object obj16 = 0;
		// not recovered: Unmanaged memory load: [v204 @ X8_v11+126]
		if ((nint)0 == 0)
		{
			goto IL_018a;
		}
		// not recovered: Unmanaged memory load: [v204 @ X8_v11+90]
		object obj17 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v248 @ X10_v11-8]
			if (0 == (nint)obj15)
			{
				break;
			}
			obj16--;
			obj17 += 16;
			if ((nint)obj16 != 1)
			{
				continue;
			}
			goto IL_018a;
		}
		object obj18 = obj14 + obj17;
		object obj19 = obj18 + 304;
		goto IL_02bb;
		IL_02bb:
		// not recovered: Indirect jump: [v263 @ X0_v8] (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600003F")]
	[Address(RVA = "0x2356B58", Offset = "0x2352B58", Length = "0x8")]
	public Dictionary<string, string> GetLocallyCachedData()
	{
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+40]
		return (Dictionary<string, string>)0;
	}

	[Token(Token = "0x6000040")]
	[Address(RVA = "0x2356B60", Offset = "0x2352B60", Length = "0x244")]
	protected bool TryCancelTransferHandle()
	{
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+20]
		object obj = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+20]
		object obj3;
		if ((nint)0 != 0)
		{
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [3CE72C0]
			obj3 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X8_v5+126]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X8_v5+126]
			if ((nint)0 == 0)
			{
				goto IL_00a9;
			}
			// not recovered: Unmanaged memory load: [v43 @ X8_v5+90]
			object obj5 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v190 @ X10_v22-8]
				if (0 == (nint)obj3)
				{
					break;
				}
				obj4--;
				obj5 += 16;
				if ((nint)obj4 != 1)
				{
					continue;
				}
				goto IL_00a9;
			}
			object obj6 = obj2 + obj5;
			object obj7 = obj6 + 304;
			goto IL_03b0;
		}
		goto IL_0472;
		IL_0400:
		// not recovered: Indirect call: [v363 @ X0_v10] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+20]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+20]
		if ((nint)0 == 0)
		{
			goto IL_0349;
		}
		object obj9 = obj8;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v367 @ X8_v12+126]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v367 @ X8_v12+126]
		if ((nint)0 == 0)
		{
			goto IL_0311;
		}
		// not recovered: Unmanaged memory load: [v367 @ X8_v12+90]
		object obj12 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v410 @ X10_v12-8]
			if (0 == (nint)obj10)
			{
				break;
			}
			obj11--;
			obj12 += 16;
			if ((nint)obj11 != 1)
			{
				continue;
			}
			goto IL_0311;
		}
		object obj13 = obj9 + obj12;
		object obj14 = obj13 + 304;
		goto IL_0463;
		IL_0349:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0472:
		return true;
		IL_0311:
		// not recovered: Method not found @186D9C8
		object obj15 = 0;
		goto IL_0463;
		IL_0463:
		// not recovered: Indirect call: [v425 @ X0_v13] (should have been resolved before IL gen)
		goto IL_0472;
		IL_00a9:
		// not recovered: Method not found @186D9C8
		obj15 = 0;
		goto IL_03b0;
		IL_03b0:
		// not recovered: Indirect call: [v250 @ X0_v5] (should have been resolved before IL gen)
		object obj16 = default;
		if (obj16 != null)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj17 = 0;
			// not recovered: Method not found @1833988
			// not recovered: Unmanaged memory load: [3CE72D0]
			object format = 0;
			object arg = default;
			string text = string.Format((string)format, arg);
			// not recovered: Unmanaged memory load: [3CE72C8]
			object obj18 = 0;
			string message = (string)obj18 + text;
			Debug.LogWarning(message);
			return false;
		}
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+20]
		object obj19 = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+20]
		if ((nint)0 == 0)
		{
			goto IL_0349;
		}
		object obj20 = obj19;
		// not recovered: Unmanaged memory load: [v273 @ X8_v9+126]
		object obj21 = 0;
		// not recovered: Unmanaged memory load: [v273 @ X8_v9+126]
		if ((nint)0 == 0)
		{
			goto IL_0227;
		}
		// not recovered: Unmanaged memory load: [v273 @ X8_v9+90]
		object obj22 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v343 @ X10_v17-8]
			if (0 == (nint)obj3)
			{
				break;
			}
			obj21--;
			obj22 += 16;
			if ((nint)obj21 != 1)
			{
				continue;
			}
			goto IL_0227;
		}
		object obj23 = obj22 + 1;
		object obj24 = obj20 + obj23;
		object obj25 = obj24 + 304;
		goto IL_0400;
		IL_0227:
		// not recovered: Method not found @186D9C8
		obj15 = 1;
		goto IL_0400;
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0x2356DA4", Offset = "0x2352DA4", Length = "0x304")]
	protected unsafe void FinishFileDownload(string fileName, Result result)
	{
		// not recovered: Unmanaged memory load: [3CD87B0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE72D8]
		object format = 0;
		// not recovered: Method not found @1833988
		object arg = default;
		string message = string.Format((string)format, fileName, arg);
		Debug.Log(message);
		// not recovered: Unmanaged memory load: [3CE4028]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+38]
		System.__Canon _Canon;
		string text;
		if (((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)fileName, out var value))
		{
			bool flag = value == null;
			object obj4 = !flag;
			text = (string)(&value);
			_Canon = value;
			if (obj4 != null)
			{
				goto IL_011e;
			}
		}
		// not recovered: Unmanaged memory load: [3CE72F8]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE7300]
		object obj6 = 0;
		text = (string)obj6;
		string message2 = (string)obj5 + fileName + (string)obj6;
		Debug.LogError(message2);
		obj3 = 0;
		_Canon = value;
		goto IL_011e;
		IL_011e:
		// not recovered: Unmanaged memory load: [v220 @ X0_v12 (System.__Canon)+10]
		bool flag2 = (nint)0 == 0;
		object obj7 = !flag2;
		EOSTransferInProgress eOSTransferInProgress = (EOSTransferInProgress)(object)_Canon;
		if (obj7 == null)
		{
			// not recovered: Unmanaged memory load: [3CE72F8]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [3CE72F0]
			object obj9 = 0;
			text = (string)obj9;
			string message3 = (string)obj8 + fileName + (string)obj9;
			Debug.LogError(message3);
			obj3 = 0;
			eOSTransferInProgress = (EOSTransferInProgress)(object)value;
		}
		bool flag3 = eOSTransferInProgress.IsDone();
		bool flag4 = result == Result.Success;
		object obj10 = !flag4;
		if (obj10 == null && flag3)
		{
			Encoding uTF = Encoding.UTF8;
			uint totalSize = ((EOSTransferInProgress)(object)value).TotalSize;
			nint num = (nint)uTF;
			// not recovered: Indirect call: [v274 @ X8_v22 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+40]
			System.__Canon value2 = default;
			((Dictionary<System.__Canon, System.__Canon>)0)[(System.__Canon)(object)fileName] = value2;
		}
		else
		{
			// not recovered: Method not found @1833988
			// not recovered: Unmanaged memory load: [3CE72E0]
			object format2 = 0;
			object arg2 = default;
			string text2 = string.Format((string)format2, arg2);
			// not recovered: Unmanaged memory load: [3CE72E8]
			object obj11 = 0;
			string message4 = (string)obj11 + text2;
			Debug.Log(message4);
		}
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+38]
		bool flag5 = ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)fileName);
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+28]
		if (fileName.Equals((string)0, StringComparison.OrdinalIgnoreCase))
		{
			// not recovered: Method not found @2356A14
		}
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+30]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+30]
		if ((nint)0 != 0)
		{
			// not recovered: Indirect call: [v204 @ X8_v14+18] (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x6000042")]
	[Address(RVA = "0x23570A8", Offset = "0x23530A8", Length = "0x44")]
	protected bool IsTransferring()
	{
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+28]
		if (string.IsNullOrEmpty((string)0))
		{
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+38]
			if ((nint)0 != 0)
			{
				// not recovered: Method not found @26BEC84
				object obj = default;
				bool flag = obj == null;
				return !flag;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return true;
	}

	[Token(Token = "0x6000043")]
	[Address(RVA = "0x23570EC", Offset = "0x23530EC", Length = "0x16C")]
	protected void CancelCurrentTransfer()
	{
		// not recovered: Method not found @23570A8
		object obj2 = default;
		object obj = obj2 & 1;
		if (obj == null)
		{
			return;
		}
		// not recovered: Method not found @2356B60
		object obj4 = default;
		object obj3 = obj4 & 1;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+38]
			nint num = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+28]
			if (((Dictionary<System.__Canon, System.__Canon>)num).TryGetValue((System.__Canon)0, out var value) && value != null)
			{
				// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+38]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+28]
				bool flag = ((Dictionary<System.__Canon, System.__Canon>)num2).Remove((System.__Canon)0);
				// not recovered: Method not found @2356A14
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CE7308]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3CE7310]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+28]
				string message = (string)obj5 + (string)0 + (string)obj6;
				Debug.LogWarning(message);
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE7318]
			object message2 = 0;
			Debug.LogWarning(message2);
		}
	}

	[Token(Token = "0x6000044")]
	[Address(RVA = "0x2357258", Offset = "0x2353258", Length = "0x2C4")]
	protected FileTransferResult ReceiveData(string fileName, ArraySegment<byte> data, uint totalSize)
	{
		// not recovered: Unmanaged memory load: [3CDBB70]
		object obj = 0;
		// not recovered: Method not found @2724C48
		// not recovered: Method not found @2723B84
		object obj3 = default;
		object obj2 = obj3 & 1;
		object message;
		if (obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3CE7348]
			object obj4 = 0;
			message = obj4;
			goto IL_036f;
		}
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+38]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CE4028]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.StorageService`1<T>)+38]
			if (!((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)fileName, out var value))
			{
				// not recovered: Unmanaged memory load: [3CE7320]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3CE7338]
				object obj7 = 0;
				string message2 = (string)obj6 + fileName + (string)obj7;
				Debug.LogError(message2);
				return FileTransferResult.CancelRequest;
			}
			if (value != null)
			{
				// not recovered: Unmanaged memory load: [v99 @ stack_-48_v5 (System.__Canon)+10]
				object obj12;
				object obj13;
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v99 @ stack_-48_v5 (System.__Canon)+14]
					bool flag = (nint)0 == 0;
					object obj8 = !flag;
					System.__Canon _Canon = value;
					if (obj8 == null)
					{
						// not recovered: Unmanaged memory load: [3CD48C8]
						object obj9 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						byte[] data2 = default;
						((EOSTransferInProgress)(object)value).Data = data2;
						bool flag2 = value == null;
						_Canon = value;
						if (flag2)
						{
							goto IL_034c;
						}
					}
					uint totalSize2 = ((EOSTransferInProgress)(object)_Canon).TotalSize;
					if (value == null)
					{
						goto IL_034c;
					}
					// not recovered: Unmanaged memory load: [v99 @ stack_-48_v5 (System.__Canon)+14]
					object obj10 = (nint)0 + (nint)(int)totalSize;
					if ((nint)obj10 <= (int)totalSize2)
					{
						bool flag3 = data == (ArraySegment<byte>)(object)0;
						System.__Canon _Canon2 = value;
						if (!flag3)
						{
							// not recovered: Unmanaged memory load: [v99 @ stack_-48_v5 (System.__Canon)+18]
							nint num = 0;
							// not recovered: Unmanaged memory load: [v99 @ stack_-48_v5 (System.__Canon)+14]
							((Array)data).CopyTo((Array)num, 0L);
							bool flag4 = value == null;
							_Canon2 = value;
							if (flag4)
							{
								goto IL_034c;
							}
						}
						int num2 = (int)totalSize >> 32;
						// not recovered: Unmanaged memory load: [v289 @ X8_v20 (System.__Canon)+14]
						object obj11 = (nint)0 + (nint)num2;
						return FileTransferResult.ContinueReading;
					}
					// not recovered: Unmanaged memory load: [3CE7350]
					obj12 = 0;
					// not recovered: Unmanaged memory load: [3CE7340]
					obj13 = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CE7330]
					obj12 = 0;
					// not recovered: Unmanaged memory load: [3CE7328]
					obj13 = 0;
				}
				string text = (string)obj12 + fileName + (string)obj13;
				message = text;
				goto IL_036f;
			}
		}
		goto IL_034c;
		IL_036f:
		Debug.LogError(message);
		return FileTransferResult.FailRequest;
		IL_034c:
		NullReferenceException ex = new NullReferenceException();
		return (FileTransferResult)ex;
	}

	[Token(Token = "0x6000045")]
	[Address(RVA = "0x235751C", Offset = "0x235351C", Length = "0x100")]
	protected StorageService()
	{
		// not recovered: Unmanaged memory load: [3CE7358]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE5470]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+98]
		object obj5 = 0;
		object obj6 = this + 40;
		obj6 = obj5;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj7 = this + 56;
		obj7 = dictionary;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary2 = new Dictionary<System.__Canon, System.__Canon>();
		object obj8 = this + 64;
		obj8 = dictionary2;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
