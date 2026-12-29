using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.Reports;
using Epic.OnlineServices.Sanctions;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000038")]
public class EOSReportsManager : IEOSSubManager
{
	[Token(Token = "0x2000039")]
	public delegate void OnSanctionsCallback(Result result);

	[Token(Token = "0x4000104")]
	[FieldOffset(Offset = "0x10")]
	private Dictionary<ProductUserId, List<Sanction>> CachedPlayerSanctions;

	[Token(Token = "0x4000105")]
	[FieldOffset(Offset = "0x18")]
	private bool CachedPlayerSanctionsDirty;

	[Token(Token = "0x4000106")]
	[FieldOffset(Offset = "0x20")]
	private OnSanctionsCallback QueryActivePlayerSanctionsCallback;

	[Token(Token = "0x6000181")]
	[Address(RVA = "0x1C0F6F0", Offset = "0x1C0B6F0", Length = "0xA0")]
	public EOSReportsManager()
	{
		// not recovered: Unmanaged memory load: [3CE3258]
		object obj = 0;
		base._002Ector();
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj2 = this + 16;
		obj2 = dictionary;
		// not recovered: Method not found @1833880
		object obj3 = this + 32;
		obj3 = 0;
		_ = 1;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000182")]
	[Address(RVA = "0x1C0F790", Offset = "0x1C0B790", Length = "0x284")]
	public unsafe void SendPlayerBehaviorReport(ProductUserId targetPlayer, PlayerReportsCategory category, string message = "")
	{
		if (targetPlayer.IsValid())
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v207 @ X0_v16+98]
			object obj3 = 0;
			// not recovered: Method not found @1833880
			object obj5 = default;
			object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 8));
			// not recovered: Method not found @1833880
			bool flag = string.IsNullOrEmpty(message);
			bool flag2 = !flag;
			object obj6 = !flag2;
			SendPlayerBehaviorReportOptions options = default;
			if (obj6 == null)
			{
				Utf8String utf8String = message;
				object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 24));
				// not recovered: Method not found @1833880
			}
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			object obj8 = obj;
			// not recovered: Unmanaged memory load: [v257 @ X0_v28+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v105 @ X8_v21+38]
			ReportsInterface reportsInterface = ((PlatformInterface)0).GetReportsInterface();
			// not recovered: Unmanaged memory load: [3CDA178]
			object obj10 = 0;
			object obj11 = default;
			OnSendPlayerBehaviorReportCompleteCallback completionDelegate = new OnSendPlayerBehaviorReportCompleteCallback(this, (IntPtr)obj11);
			// not recovered: Unmanaged memory load: [3CE3268]
			obj11 = 0;
			reportsInterface.SendPlayerBehaviorReport(ref options, null, completionDelegate);
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE3270]
			object message2 = 0;
			Debug.LogError(message2);
		}
	}

	[Token(Token = "0x6000183")]
	[Address(RVA = "0x1C0FA14", Offset = "0x1C0BA14", Length = "0x164")]
	private unsafe void OnSendPlayerBehaviorReportCompleted(ref SendPlayerBehaviorReportCompleteCallbackInfo data)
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
					// not recovered: Unmanaged memory load: [v119 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
					obj4 = 0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v119 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
					obj6 = 0;
					if (flag2)
					{
						goto IL_01a3;
					}
				}
				if (array.Length != 0)
				{
					object obj7 = array + 32;
					obj7 = obj3;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE3278]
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
			goto IL_01a3;
		}
		// not recovered: Unmanaged memory load: [3CE3280]
		object message = 0;
		Debug.Log(message);
		return;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000184")]
	[Address(RVA = "0x1C0FB78", Offset = "0x1C0BB78", Length = "0x208")]
	public unsafe void QueryActivePlayerSanctions(ProductUserId targetPlayer, OnSanctionsCallback QueryActivePlayerSanctionsCompleted)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v132 @ X0_v10+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v108 @ X8_v8+38]
		SanctionsInterface sanctionsInterface = ((PlatformInterface)0).GetSanctionsInterface();
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v186 @ X0_v17+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE3298]
		object message = 0;
		// not recovered: Unmanaged memory load: [3CE3290]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CE3288]
		object obj7 = 0;
		object obj9 = default;
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 8));
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1833880
		object obj10 = this + 32;
		obj10 = QueryActivePlayerSanctionsCompleted;
		// not recovered: Method not found @1833880
		Debug.Log(message);
		OnQueryActivePlayerSanctionsCallback completionDelegate = new OnQueryActivePlayerSanctionsCallback(this, (IntPtr)obj7);
		QueryActivePlayerSanctionsOptions options = default;
		sanctionsInterface.QueryActivePlayerSanctions(ref options, null, completionDelegate);
	}

	[Token(Token = "0x6000185")]
	[Address(RVA = "0x1C0FD80", Offset = "0x1C0BD80", Length = "0x59C")]
	private unsafe void OnQueryActivePlayerSanctionsCompleted(ref QueryActivePlayerSanctionsCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		Sanction sanction;
		long? num2 = default;
		List<Sanction> list;
		DateTime dateTime;
		OnSanctionsCallback queryActivePlayerSanctionsCallback;
		IndexOutOfRangeException ex = default;
		Sanction sanction2;
		long? num;
		nint num4;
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
			num = (long?)(object)0;
			sanction = (Sanction)(&num2);
			if (!flag)
			{
				object obj3 = default;
				bool flag2 = obj3 == null;
				sanction = (Sanction)(&num2);
				if (!flag2)
				{
					nint num3 = (nint)array;
					// not recovered: Unmanaged memory load: [v527 @ X8_v69 (Il2CppClass<System.Object[]>)+40]
					sanction = (Sanction)0;
					// not recovered: Method not found @1833984
					bool flag3 = ex == null;
					num = (long?)(object)0;
					// not recovered: Unmanaged memory load: [v527 @ X8_v69 (Il2CppClass<System.Object[]>)+40]
					sanction2 = (Sanction)0;
					if (flag3)
					{
						goto IL_0934;
					}
				}
				bool flag4 = array.Length == 0;
				num = (long?)(object)0;
				if (flag4)
				{
					goto IL_091e;
				}
				object obj4 = array + 32;
				obj4 = obj3;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE32E0]
				object format = 0;
				Debug.LogErrorFormat((string)format, array);
				queryActivePlayerSanctionsCallback = QueryActivePlayerSanctionsCallback;
				if (QueryActivePlayerSanctionsCallback != null)
				{
					Result result = data.ResultCode__BackingField;
					num = (long?)(object)0;
					goto IL_097a;
				}
				return;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE32D8]
			object message = 0;
			Debug.Log(message);
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			bool flag5 = instance == null;
			num = (long?)(object)0;
			sanction = (Sanction)0;
			if (!flag5)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v645 @ X0_v24+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v511 @ X8_v20+38]
				bool flag6 = (nint)0 == 0;
				num = (long?)(object)0;
				sanction = (Sanction)0;
				if (!flag6)
				{
					// not recovered: Unmanaged memory load: [v511 @ X8_v20+38]
					SanctionsInterface sanctionsInterface = ((PlatformInterface)0).GetSanctionsInterface();
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE32C8]
					object obj8 = 0;
					list = new List<Sanction>();
					// not recovered: Unmanaged memory load: [3CE32C0]
					object obj9 = 0;
					sanction = (Sanction)obj9;
					bool flag7 = (object)sanctionsInterface == null;
					num = (long?)(object)0;
					if (!flag7)
					{
						GetPlayerSanctionCountOptions options = default;
						uint playerSanctionCount = sanctionsInterface.GetPlayerSanctionCount(ref options);
						bool flag8 = playerSanctionCount == 0;
						num = (long?)(object)0;
						num4 = unchecked((nint)null);
						sanction = (Sanction)(&options);
						if (!flag8)
						{
							// not recovered: Unmanaged memory load: [3CE32B8]
							object obj10 = 0;
							long? num5 = (long?)(object)0;
							ProductUserId productUserId = null;
							CopyPlayerSanctionByIndexOptions options2 = (CopyPlayerSanctionByIndexOptions)0;
							long? num6 = (long?)(object)0;
							object obj11 = 0;
							object obj12 = 0;
							object obj13 = 0;
							nint num7 = unchecked((nint)null);
							PlayerSanction? outSanction;
							long? num8 = default;
							long value = default;
							DateTimeOffset dateTimeOffset2 = default;
							Sanction sanction3 = default;
							object obj17;
							while (true)
							{
								// not recovered: Method not found @1833880
								Result result2 = sanctionsInterface.CopyPlayerSanctionByIndex(ref options2, out outSanction);
								bool flag9 = result2 == Result.Success;
								object obj14 = !flag9;
								if (obj14 != null)
								{
									break;
								}
								Utf8String utf8String = (((PlayerSanction)outSanction != (PlayerSanction)(object)0) ? null : null);
								bool flag10 = obj12 == null;
								object obj15 = !flag10;
								if (obj15 == null)
								{
									obj12 = 1;
								}
								string text = utf8String;
								// not recovered: Method not found @1833880
								if ((PlayerSanction)outSanction != (PlayerSanction)(object)0)
								{
									num8 = value;
									num8 = (long?)(object)0;
									num4 = unchecked((nint)null);
									num2 = (long?)(object)0;
								}
								else
								{
									num4 = (nint)(&outSanction);
									num2 = (long?)(object)0;
								}
								long value2 = num5.Value;
								bool flag11 = obj11 == null;
								object obj16 = !flag11;
								if (obj16 == null)
								{
									obj11 = 1;
								}
								DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(value2);
								dateTime = dateTimeOffset2.DateTime;
								bool flag12 = list == null;
								obj17 = 0;
								num = num2;
								sanction = (Sanction)0;
								if (!flag12)
								{
									// not recovered: Unmanaged memory load: [v496 @ X0_v30 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.Sanction>)+10]
									object obj18 = 0;
									object obj19 = obj10;
									// not recovered: Unmanaged memory load: [v496 @ X0_v30 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.Sanction>)+1C]
									object obj20 = (nint)0 + (nint)1;
									// not recovered: Unmanaged memory load: [v496 @ X0_v30 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.Sanction>)+10]
									bool flag13 = (nint)0 == 0;
									obj17 = 0;
									num = num2;
									sanction = sanction3;
									if (!flag13)
									{
										// not recovered: Unmanaged memory load: [v496 @ X0_v30 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.Sanction>)+18]
										nint num9 = 0;
										// not recovered: Unmanaged memory load: [v514 @ X8_v49+18]
										bool flag14 = num9 < 0;
										object obj21 = !flag14;
										if (obj21 == null)
										{
											// not recovered: Unmanaged memory load: [v496 @ X0_v30 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.Sanction>)+18]
											object obj22 = (nint)0 + (nint)1;
											// not recovered: Unmanaged memory load: [v496 @ X0_v30 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.Sanction>)+18]
											nint num10 = 0;
											// not recovered: Unmanaged memory load: [v514 @ X8_v49+18]
											bool flag15 = num10 < 0;
											object obj23 = !flag15;
											obj17 = 0;
											num = num2;
											num4 = (nint)dateTime;
											sanction = sanction3;
											if (obj23 != null)
											{
												goto IL_091e;
											}
											// not recovered: Unmanaged memory load: [v496 @ X0_v30 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.Sanction>)+10]
											nint num11 = 0;
											// not recovered: Unmanaged memory load: [v496 @ X0_v30 (System.Collections.Generic.List`1<PlayEveryWare.EpicOnlineServices.Samples.Sanction>)+18]
											object obj24 = num11 + 0;
											object obj25 = obj24 + 32;
											obj25 = sanction3;
											// not recovered: Method not found @1833880
											obj17 = 0;
											sanction = (Sanction)0;
										}
										else
										{
											// not recovered: Unmanaged memory load: [v483 @ X9_v11+38]
											object obj26 = 0;
											// not recovered: Unmanaged memory load: [v832 @ X8_v51+58]
											obj17 = 0;
											list.AddWithResize(sanction3);
											sanction = sanction3;
										}
										obj13++;
										bool flag16 = (int)playerSanctionCount != (nint)obj13;
										num5 = num2;
										productUserId = data.TargetUserId__BackingField;
										options2 = (CopyPlayerSanctionByIndexOptions)data.TargetUserId__BackingField;
										num6 = num2;
										num7 = (nint)dateTime;
										if (flag16)
										{
											continue;
										}
										goto IL_05db;
									}
								}
								goto IL_0910;
							}
							// not recovered: Unmanaged memory load: [3CD4F58]
							object obj27 = 0;
							// not recovered: Unknown call target operand: "SzArrayNew"
							// not recovered: Unmanaged memory load: [3CD87B0]
							object obj28 = 0;
							// not recovered: Method not found @1833988
							object[] array2 = default;
							bool flag17 = array2 == null;
							obj17 = 0;
							num = (long?)(object)data.TargetUserId__BackingField;
							num4 = (nint)(&outSanction);
							sanction = (Sanction)(&num8);
							if (flag17)
							{
								goto IL_0910;
							}
							object obj29 = default;
							bool flag18 = obj29 == null;
							sanction = (Sanction)(&num8);
							if (!flag18)
							{
								nint num12 = (nint)array2;
								// not recovered: Unmanaged memory load: [v611 @ X8_v44 (Il2CppClass<System.Object[]>)+40]
								sanction = (Sanction)0;
								// not recovered: Method not found @1833984
								bool flag19 = ex == null;
								obj17 = 0;
								num = (long?)(object)data.TargetUserId__BackingField;
								num4 = (nint)(&outSanction);
								// not recovered: Unmanaged memory load: [v611 @ X8_v44 (Il2CppClass<System.Object[]>)+40]
								sanction2 = (Sanction)0;
								if (flag19)
								{
									goto IL_0934;
								}
							}
							bool flag20 = array2.Length == 0;
							obj17 = 0;
							num = (long?)(object)data.TargetUserId__BackingField;
							num4 = (nint)(&outSanction);
							if (flag20)
							{
								goto IL_091e;
							}
							object obj30 = array2 + 32;
							obj30 = obj29;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [3CE32D0]
							object format2 = 0;
							Debug.LogErrorFormat((string)format2, array2);
							obj17 = 0;
							num = (long?)(object)data.TargetUserId__BackingField;
							num4 = unchecked((nint)null);
							sanction = (Sanction)array2;
						}
						goto IL_07a0;
					}
				}
			}
		}
		goto IL_0910;
		IL_0910:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_091e;
		IL_08ce:
		queryActivePlayerSanctionsCallback = QueryActivePlayerSanctionsCallback;
		CachedPlayerSanctionsDirty = true;
		if (QueryActivePlayerSanctionsCallback != null)
		{
			Result result = Result.Success;
			goto IL_097a;
		}
		return;
		IL_0934:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_091e:
		ex = new IndexOutOfRangeException();
		sanction2 = sanction;
		goto IL_0934;
		IL_05db:
		num = num2;
		num4 = (nint)dateTime;
		goto IL_07a0;
		IL_07a0:
		if (CachedPlayerSanctions != null)
		{
			// not recovered: Unmanaged memory load: [3CE32A8]
			object obj31 = 0;
			num4 = (nint)obj31;
			if (((Dictionary<System.__Canon, System.__Canon>)(object)CachedPlayerSanctions).ContainsKey((System.__Canon)(object)data.TargetUserId__BackingField))
			{
				bool flag21 = CachedPlayerSanctions == null;
				sanction = (Sanction)data.TargetUserId__BackingField;
				if (!flag21)
				{
					// not recovered: Unmanaged memory load: [3CE32B0]
					object obj32 = 0;
					object obj17 = obj32;
					((Dictionary<System.__Canon, System.__Canon>)(object)CachedPlayerSanctions)[(System.__Canon)(object)data.TargetUserId__BackingField] = (System.__Canon)(object)list;
					goto IL_08ce;
				}
			}
			else
			{
				bool flag22 = CachedPlayerSanctions == null;
				sanction = (Sanction)data.TargetUserId__BackingField;
				if (!flag22)
				{
					// not recovered: Unmanaged memory load: [3CE32A0]
					object obj33 = 0;
					object obj17 = obj33;
					((Dictionary<System.__Canon, System.__Canon>)(object)CachedPlayerSanctions).Add((System.__Canon)(object)data.TargetUserId__BackingField, (System.__Canon)(object)list);
					goto IL_08ce;
				}
			}
		}
		goto IL_0910;
		IL_097a:
		// not recovered: Indirect call: v230.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
	}

	[Token(Token = "0x6000186")]
	[Address(RVA = "0x1C1031C", Offset = "0x1C0C31C", Length = "0x2C")]
	public unsafe bool GetCachedPlayerSanctions(out Dictionary<ProductUserId, List<Sanction>> PlayerSanctions)
	{
		ref Dictionary<ProductUserId, List<Sanction>> reference = ref *(Dictionary<ProductUserId, List<Sanction>>*)CachedPlayerSanctions;
		// not recovered: Method not found @1833880
		CachedPlayerSanctionsDirty = false;
		return CachedPlayerSanctionsDirty;
	}
}
