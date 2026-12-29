using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Epic.OnlineServices;
using Epic.OnlineServices.Achievements;
using Epic.OnlineServices.Platform;
using Unity.IL2CPP.Metadata;
using UnityEngine;
using UnityEngine.Networking;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000051")]
public class AchievementsService : EOSService
{
	[Token(Token = "0x2000052")]
	protected struct DownloadDataCallback
	{
		[Token(Token = "0x4000179")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public byte[] data;

		[Token(Token = "0x400017A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public UnityWebRequest.Result result;
	}

	[CompilerGenerated]
	[Token(Token = "0x2000054")]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		[Token(Token = "0x400017F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x4000180")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public List<PlayerAchievement> playerAchievements;

		[Token(Token = "0x6000273")]
		[Address(RVA = "0x1C23E04", Offset = "0x1C1FE04", Length = "0x8")]
		public _003C_003Ec__DisplayClass12_0()
		{
		}

		[Token(Token = "0x6000274")]
		[Address(RVA = "0x1C23E0C", Offset = "0x1C1FE0C", Length = "0x18")]
		internal Task<(Result, List<PlayerAchievement>)> _003CRefreshPlayerAchievementsAsync_003Eb__1(ProductUserId userId)
		{
			if (_003C_003E4__this != null)
			{
				return _003C_003E4__this.QueryPlayerAchievementsAsync(userId);
			}
			return (Task<(Result, List<PlayerAchievement>)>)(object)new NullReferenceException();
		}

		[Token(Token = "0x6000275")]
		[Address(RVA = "0x1C23E24", Offset = "0x1C1FE24", Length = "0x8")]
		internal List<PlayerAchievement> _003CRefreshPlayerAchievementsAsync_003Eb__0(ProductUserId id, List<PlayerAchievement> _)
		{
			return playerAchievements;
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000055")]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		[Token(Token = "0x4000181")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public TaskCompletionSource<List<DefinitionV2>> tcs;

		[Token(Token = "0x4000182")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x6000276")]
		[Address(RVA = "0x1C23E2C", Offset = "0x1C1FE2C", Length = "0x8")]
		public _003C_003Ec__DisplayClass14_0()
		{
		}

		[Token(Token = "0x6000277")]
		[Address(RVA = "0x1C23E34", Offset = "0x1C1FE34", Length = "0x54")]
		internal void _003CQueryAchievementsAsync_003Eb__0(ref OnQueryDefinitionsCompleteCallbackInfo data)
		{
			if (data.ResultCode__BackingField.IsOperationComplete())
			{
				List<DefinitionV2> cachedAchievements = _003C_003E4__this.GetCachedAchievements();
				((TaskCompletionSource<System.__Canon>)(object)tcs).SetResult((System.__Canon)(object)cachedAchievements);
			}
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000056")]
	private sealed class _003C_003Ec__DisplayClass16_0
	{
		[Token(Token = "0x4000183")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public TaskCompletionSource<(Result ResultCode, List<PlayerAchievement> Achievements)> tcs;

		[Token(Token = "0x4000184")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public ProductUserId productUserId;

		[Token(Token = "0x6000278")]
		[Address(RVA = "0x1C23E88", Offset = "0x1C1FE88", Length = "0x8")]
		public _003C_003Ec__DisplayClass16_0()
		{
		}

		[Token(Token = "0x6000279")]
		[Address(RVA = "0x1C23E90", Offset = "0x1C1FE90", Length = "0x108")]
		internal unsafe void _003CQueryPlayerAchievementsAsync_003Eb__0(ref OnQueryPlayerAchievementsCompleteCallbackInfo data)
		{
			if (data.ResultCode__BackingField.IsOperationComplete())
			{
				(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon) result = default;
				System.__Canon item;
				Unity.IL2CPP.Metadata.__Il2CppInt32Enum item2;
				(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon) tuple;
				if (data.ResultCode__BackingField != Result.Success)
				{
					// not recovered: Unmanaged memory load: [3CE3D78]
					object obj = 0;
					List<PlayerAchievement> list = new List<PlayerAchievement>();
					result = ((Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon))0;
					item = (System.__Canon)(object)list;
					item2 = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)data.ResultCode__BackingField;
					tuple = ((Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon))(&result);
				}
				else
				{
					List<PlayerAchievement> cachedPlayerAchievements = GetCachedPlayerAchievements(productUserId);
					item = (System.__Canon)(object)cachedPlayerAchievements;
					item2 = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0;
					tuple = ((Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon))(&result);
				}
				System.Runtime.CompilerServices.Unsafe.Write((void*)(nint)tuple, (item2, item));
				((TaskCompletionSource<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon)>)(object)tcs).SetResult(result);
			}
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000059")]
	private sealed class _003C_003Ec__DisplayClass25_0
	{
		[Token(Token = "0x4000188")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public TaskCompletionSource<(Result, PlayerAchievement)> tcs;

		[Token(Token = "0x4000189")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public DefinitionV2 definition;

		[Token(Token = "0x400018A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x68")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x400018B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x70")]
		public ProductUserId userId;

		[Token(Token = "0x600027E")]
		[Address(RVA = "0x1C24108", Offset = "0x1C20108", Length = "0x8")]
		public _003C_003Ec__DisplayClass25_0()
		{
		}

		[Token(Token = "0x600027F")]
		[Address(RVA = "0x1C24110", Offset = "0x1C20110", Length = "0x3D8")]
		internal unsafe void _003CDoUnlockAchievementAsync_003Eb__0(ref OnUnlockAchievementsCompleteCallbackInfo data)
		{
			if (!data.ResultCode__BackingField.IsOperationComplete())
			{
				return;
			}
			Unity.IL2CPP.Metadata.__Il2CppInt32Enum item = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)data.ResultCode__BackingField;
			object obj2 = default;
			object obj = (object)(&obj2);
			TaskCompletionSource<(Result, PlayerAchievement)> taskCompletionSource;
			PlayerAchievement item2;
			object obj3 = default;
			(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement) tuple;
			if (data.ResultCode__BackingField != Result.Success)
			{
				taskCompletionSource = tcs;
				_ = 0;
				_ = 0;
				_ = 0;
				_ = 0;
				_ = 0;
				_ = 0;
				_ = 0;
				_ = 0;
				_ = 0;
				obj = 0;
				item2 = (PlayerAchievement)(&obj3);
				object obj4 = 0;
				tuple = ((Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement))(&obj2);
				goto IL_0520;
			}
			// not recovered: Unmanaged memory load: [3CE3DE0]
			object obj5 = 0;
			object obj6 = new object();
			_ = 0;
			_ = 0;
			_ = 0;
			_ = 0;
			// not recovered: Method not found @1833880
			DefinitionV2 definitionV = default;
			object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref definitionV, 48));
			// not recovered: Method not found @1833880
			object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref definitionV, 56));
			// not recovered: Method not found @1833880
			DateTime utcNow = DateTime.UtcNow;
			DateTimeOffset value = utcNow;
			DateTimeOffset? dateTimeOffset = value;
			object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref definitionV, 40));
			_ = 0;
			// not recovered: Method not found @1833880
			if (obj6 != null)
			{
				object obj10 = obj6 + 16;
				// not recovered: Method not found @3AE3E70
				object obj11 = obj6 + 16;
				// not recovered: Method not found @1833880
				AchievementsService achievementsService = _003C_003E4__this;
				if (_003C_003E4__this != null)
				{
					// not recovered: Unmanaged memory load: [3CE3D78]
					object obj12 = 0;
					List<PlayerAchievement> list = new List<PlayerAchievement>();
					if (list != null)
					{
						object obj13 = obj6 + 16;
						// not recovered: Method not found @3AE3D60
						// not recovered: Unmanaged memory load: [v360 @ X0_v36 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.PlayerAchievement>)+10]
						object obj14 = 0;
						// not recovered: Unmanaged memory load: [v360 @ X0_v36 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.PlayerAchievement>)+1C]
						object obj15 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v360 @ X0_v36 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.PlayerAchievement>)+10]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v360 @ X0_v36 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.PlayerAchievement>)+18]
							nint num = 0;
							// not recovered: Unmanaged memory load: [v374 @ X8_v20+18]
							bool flag = num < 0;
							object obj16 = !flag;
							if (obj16 == null)
							{
								// not recovered: Unmanaged memory load: [v360 @ X0_v36 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.PlayerAchievement>)+18]
								object obj17 = (nint)0 + (nint)1;
								// not recovered: Unmanaged memory load: [v360 @ X0_v36 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.PlayerAchievement>)+18]
								nint num2 = 0;
								// not recovered: Unmanaged memory load: [v374 @ X8_v20+18]
								bool flag2 = num2 < 0;
								object obj18 = !flag2;
								if (obj18 != null)
								{
									goto IL_04ea;
								}
								// not recovered: Unmanaged memory load: [v360 @ X0_v36 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.PlayerAchievement>)+18]
								object obj19 = (nint)0 * (nint)80;
								// not recovered: Unmanaged memory load: [v360 @ X0_v36 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.PlayerAchievement>)+10]
								object obj20 = 0 + obj19;
								object obj21 = obj20 + 32;
								// not recovered: Method not found @3AE3D60
								object obj22 = obj20 + 32;
								// not recovered: Method not found @1833880
							}
							else
							{
								// not recovered: Method not found @3AE3D60
								list.AddWithResize((PlayerAchievement)(&obj3));
							}
							// not recovered: Unmanaged memory load: [3CE3DD0]
							object obj23 = 0;
							object obj24 = default;
							Func<System.__Canon, System.__Canon, System.__Canon> updateValueFactory = new Func<System.__Canon, System.__Canon, System.__Canon>(obj6, (IntPtr)obj24);
							// not recovered: Unmanaged memory load: [3CE3DD8]
							obj24 = 0;
							if (achievementsService._playerAchievements != null)
							{
								// not recovered: Unmanaged memory load: [3CE3DC8]
								object obj25 = 0;
								System.__Canon _Canon = ((ConcurrentDictionary<System.__Canon, System.__Canon>)(object)achievementsService._playerAchievements).AddOrUpdate((System.__Canon)(object)userId, (System.__Canon)(object)list, updateValueFactory);
								if (_003C_003E4__this != null)
								{
									_003C_003E4__this.NotifyUpdated();
									taskCompletionSource = tcs;
									object obj26 = obj6 + 16;
									// not recovered: Method not found @3AE3D60
									_ = 0;
									_ = 0;
									_ = 0;
									_ = 0;
									obj = 0;
									// not recovered: Method not found @3AE3D60
									item2 = (PlayerAchievement)(&obj3);
									object obj4 = 0;
									item = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0;
									tuple = ((Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement))(&obj2);
									goto IL_0520;
								}
							}
						}
					}
				}
			}
			goto IL_04dc;
			IL_04ea:
			throw new IndexOutOfRangeException();
			IL_04dc:
			NullReferenceException ex = new NullReferenceException();
			goto IL_04ea;
			IL_0520:
			System.Runtime.CompilerServices.Unsafe.Write((void*)(nint)tuple, (item, item2));
			if (taskCompletionSource != null)
			{
				// not recovered: Method not found @3AE3D60
				// not recovered: Method not found @2381364
				return;
			}
			goto IL_04dc;
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200005B")]
	private sealed class _003C_003Ec__DisplayClass28_0
	{
		[Token(Token = "0x400018E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public UnityWebRequest request;

		[Token(Token = "0x400018F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x4000190")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string uri;

		[Token(Token = "0x4000191")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public Action<DownloadDataCallback> callback;

		[Token(Token = "0x6000283")]
		[Address(RVA = "0x1C246FC", Offset = "0x1C206FC", Length = "0x8")]
		public _003C_003Ec__DisplayClass28_0()
		{
		}

		[Token(Token = "0x6000284")]
		[Address(RVA = "0x1C24704", Offset = "0x1C20704", Length = "0x114")]
		internal void _003CGetAndCacheData_003Eb__0(AsyncOperation operation)
		{
			UnityWebRequest.Result result = request.result;
			UnityWebRequest.Result result2 = request.result;
			bool flag = result2 != UnityWebRequest.Result.Success;
			object obj = 0;
			if (!flag)
			{
				AchievementsService achievementsService = _003C_003E4__this;
				UnityWebRequest unityWebRequest = request;
				byte[] data = unityWebRequest.m_DownloadHandler.data;
				// not recovered: Unmanaged memory load: [3CE3DF8]
				object obj2 = 0;
				((ConcurrentDictionary<System.__Canon, System.__Canon>)(object)achievementsService._downloadCache)[(System.__Canon)(object)uri] = (System.__Canon)(object)data;
				UnityWebRequest unityWebRequest2 = request;
				byte[] data2 = unityWebRequest2.m_DownloadHandler.data;
				// not recovered: Method not found @1833880
			}
			Action<DownloadDataCallback> action = callback;
			// not recovered: Indirect call: [v122 @ X8_v6 (System.Action`1<PlayEveryWare.EpicOnlineServices.Samples.AchievementsService+DownloadDataCallback>)+18] (should have been resolved before IL gen)
			request.Dispose();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200005C")]
	private sealed class _003CCachedAchievements_003Ed__20 : IEnumerable<DefinitionV2>, IEnumerable, IEnumerator<DefinitionV2>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000192")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000193")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		private DefinitionV2 _003C_003E2__current;

		[Token(Token = "0x4000194")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x68")]
		private int _003C_003El__initialThreadId;

		[Token(Token = "0x4000195")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x70")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x4000196")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x78")]
		private IEnumerator<DefinitionV2> _003C_003E7__wrap1;

		[Token(Token = "0x17000012")]
		DefinitionV2 IEnumerator<DefinitionV2>.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x6000289")]
			[Address(RVA = "0x1C24BF0", Offset = "0x1C20BF0", Length = "0x10")]
			get
			{
				object obj = this + 24;
				// not recovered: Method not found @3AE3D60
				DefinitionV2 result = default;
				return result;
			}
		}

		[Token(Token = "0x17000013")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x600028B")]
			[Address(RVA = "0x1C24C38", Offset = "0x1C20C38", Length = "0x64")]
			get
			{
				// not recovered: Unmanaged memory load: [3CE3E18]
				object obj = 0;
				object obj2 = this + 24;
				// not recovered: Method not found @3AE3D60
				// not recovered: Method not found @1833988
				object result = default;
				return result;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000285")]
		[Address(RVA = "0x1C24818", Offset = "0x1C20818", Length = "0x34")]
		public _003CCachedAchievements_003Ed__20(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			int currentManagedThreadId = Environment.CurrentManagedThreadId;
			_003C_003El__initialThreadId = currentManagedThreadId;
		}

		[DebuggerHidden]
		[Token(Token = "0x6000286")]
		[Address(RVA = "0x1C2484C", Offset = "0x1C2084C", Length = "0x1C")]
		void IDisposable.Dispose()
		{
			if (_003C_003E1__state != 1)
			{
				object obj = _003C_003E1__state + 3;
				bool flag = obj == null;
				object obj2 = !flag;
				if (obj2 != null)
				{
					return;
				}
			}
			_003C_003Em__Finally1();
		}

		[Token(Token = "0x6000287")]
		[Address(RVA = "0x1C24868", Offset = "0x1C20868", Length = "0x2D8")]
		private unsafe bool MoveNext()
		{
			object obj2 = default;
			object obj = (object)(&obj2);
			bool flag = _003C_003E1__state == 1;
			_ = 0;
			_ = 0;
			_ = 0;
			_003CCachedAchievements_003Ed__20 obj3 = this;
			bool result;
			if (!flag)
			{
				bool flag2 = _003C_003E1__state == 0;
				object obj4 = !flag2;
				result = false;
				if (obj4 != null)
				{
					goto IL_04b9;
				}
				AchievementsService achievementsService = _003C_003E4__this;
				_003C_003E1__state = -1;
				if (_003C_003E4__this == null)
				{
					goto IL_03d1;
				}
				IList<DefinitionV2> achievements = achievementsService._achievements;
				if (achievementsService._achievements == null)
				{
					goto IL_03df;
				}
				nint num = (nint)achievements;
				// not recovered: Unmanaged memory load: [3CE3E00]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v274 @ X8_v22 (Il2CppClass<System.Collections.Generic.IList`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v274 @ X8_v22 (Il2CppClass<System.Collections.Generic.IList`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
				if ((nint)0 == 0)
				{
					goto IL_014b;
				}
				// not recovered: Unmanaged memory load: [v274 @ X8_v22 (Il2CppClass<System.Collections.Generic.IList`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+90]
				object obj7 = (nint)0 + (nint)8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v400 @ X10_v29-8]
					if (0 == (nint)obj5)
					{
						break;
					}
					obj6--;
					obj7 += 16;
					if ((nint)obj6 != 1)
					{
						continue;
					}
					goto IL_014b;
				}
				object obj8 = num + obj7;
				object obj9 = obj8 + 304;
				goto IL_04e2;
			}
			goto IL_061a;
			IL_03d1:
			NullReferenceException ex = new NullReferenceException();
			goto IL_03df;
			IL_03df:
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_03ed;
			IL_0227:
			// not recovered: Method not found @186D9C8
			object obj10 = 0;
			goto IL_0545;
			IL_0379:
			result = false;
			goto IL_04b9;
			IL_04b9:
			return result;
			IL_03ed:
			NullReferenceException ex3 = new NullReferenceException();
			nint num2 = default;
			bool flag3 = num2 != 1;
			NullReferenceException ex4 = ex3;
			if (!flag3)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				object obj11 = default;
				if (obj11 == null)
				{
					goto IL_0379;
				}
				// not recovered: Method not found @1604414
				OutOfMemoryException ex5 = new OutOfMemoryException();
				ex4 = (NullReferenceException)(object)ex5;
			}
			// not recovered: Method not found @160405C
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			bool result2 = default;
			return result2;
			IL_05ae:
			// not recovered: Indirect call: [v503 @ X0_v11] (should have been resolved before IL gen)
			// not recovered: Method not found @3AE3D60
			_003CCachedAchievements_003Ed__20 obj13 = default;
			object obj12 = obj13 + 24;
			// not recovered: Method not found @3AE3D60
			object obj14 = obj13 + 24;
			// not recovered: Method not found @1833880
			obj13._003C_003E1__state = 1;
			result = true;
			goto IL_04b9;
			IL_0332:
			// not recovered: Method not found @186D9C8
			obj10 = 0;
			goto IL_05ae;
			IL_014b:
			// not recovered: Method not found @186D9C8
			obj10 = 0;
			goto IL_04e2;
			IL_04e2:
			// not recovered: Indirect call: [v415 @ X0_v50] (should have been resolved before IL gen)
			object obj15 = obj13 + 120;
			IntPtr intPtr = default;
			obj15 = (nint)intPtr;
			// not recovered: Method not found @1833880
			num2 = intPtr;
			obj3 = obj13;
			goto IL_061a;
			IL_061a:
			IEnumerator<DefinitionV2> enumerator = obj3._003C_003E7__wrap1;
			obj3._003C_003E1__state = -3;
			if (obj3._003C_003E7__wrap1 != null)
			{
				nint num3 = (nint)enumerator;
				// not recovered: Unmanaged memory load: [3CD4D10]
				object obj16 = 0;
				// not recovered: Unmanaged memory load: [v174 @ X8_v6 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
				object obj17 = 0;
				// not recovered: Unmanaged memory load: [v174 @ X8_v6 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
				if ((nint)0 == 0)
				{
					goto IL_0227;
				}
				// not recovered: Unmanaged memory load: [v174 @ X8_v6 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+90]
				object obj18 = (nint)0 + (nint)8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v308 @ X10_v16-8]
					if (0 == (nint)obj16)
					{
						break;
					}
					obj17--;
					obj18 += 16;
					if ((nint)obj17 != 1)
					{
						continue;
					}
					goto IL_0227;
				}
				object obj19 = num3 + obj18;
				object obj20 = obj19 + 304;
				goto IL_0545;
			}
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_03d1;
			IL_0545:
			// not recovered: Unmanaged memory load: [v383 @ X0_v4+8]
			num2 = 0;
			// not recovered: Indirect call: [v383 @ X0_v4] (should have been resolved before IL gen)
			object obj22 = default;
			object obj21 = obj22 & 1;
			if (obj21 != null)
			{
				IEnumerator<DefinitionV2> enumerator2 = obj13._003C_003E7__wrap1;
				if (obj13._003C_003E7__wrap1 == null)
				{
					goto IL_03ed;
				}
				nint num4 = (nint)enumerator2;
				// not recovered: Unmanaged memory load: [3CE3E08]
				object obj23 = 0;
				// not recovered: Unmanaged memory load: [v425 @ X8_v10 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
				object obj24 = 0;
				// not recovered: Unmanaged memory load: [v425 @ X8_v10 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
				if ((nint)0 == 0)
				{
					goto IL_0332;
				}
				// not recovered: Unmanaged memory load: [v425 @ X8_v10 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+90]
				object obj25 = (nint)0 + (nint)8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v486 @ X10_v11-8]
					if (0 == (nint)obj23)
					{
						break;
					}
					obj24--;
					obj25 += 16;
					if ((nint)obj24 != 1)
					{
						continue;
					}
					goto IL_0332;
				}
				object obj26 = num4 + obj25;
				object obj27 = obj26 + 304;
				goto IL_05ae;
			}
			obj13._003C_003Em__Finally1();
			object obj28 = obj13 + 120;
			obj28 = 0;
			// not recovered: Method not found @1833880
			goto IL_0379;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[Token(Token = "0x6000288")]
		[Address(RVA = "0x1C24B40", Offset = "0x1C20B40", Length = "0xB0")]
		private void _003C_003Em__Finally1()
		{
			IEnumerator<DefinitionV2> enumerator = _003C_003E7__wrap1;
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 == null)
			{
				return;
			}
			nint num = (nint)enumerator;
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v38 @ X8_v4 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v38 @ X8_v4 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
			if ((nint)0 == 0)
			{
				goto IL_00a9;
			}
			// not recovered: Unmanaged memory load: [v38 @ X8_v4 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+90]
			object obj3 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v137 @ X10_v7-8]
				if (0 == (nint)obj)
				{
					break;
				}
				obj2--;
				obj3 += 16;
				if ((nint)obj2 != 1)
				{
					continue;
				}
				goto IL_00a9;
			}
			object obj4 = num + obj3;
			object obj5 = obj4 + 304;
			goto IL_0135;
			IL_0135:
			// not recovered: Indirect jump: [v152 @ X0_v2] (should have been resolved before IL gen)
			/*Error: End of method reached without returning.*/;
			IL_00a9:
			// not recovered: Method not found @186D9C8
			goto IL_0135;
		}

		[DebuggerHidden]
		[Token(Token = "0x600028A")]
		[Address(RVA = "0x1C24C00", Offset = "0x1C20C00", Length = "0x38")]
		void IEnumerator.Reset()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}

		[DebuggerHidden]
		[Token(Token = "0x600028C")]
		[Address(RVA = "0x1C24C9C", Offset = "0x1C20C9C", Length = "0xA4")]
		IEnumerator<DefinitionV2> IEnumerable<DefinitionV2>.GetEnumerator()
		{
			object obj = _003C_003E1__state + 2;
			bool flag = obj == null;
			object obj2 = !flag;
			if (obj2 == null)
			{
				int currentManagedThreadId = Environment.CurrentManagedThreadId;
				if (_003C_003El__initialThreadId == currentManagedThreadId)
				{
					_003C_003E1__state = 0;
					return this;
				}
			}
			// not recovered: Unmanaged memory load: [3CE3D10]
			object obj3 = 0;
			object obj4 = new object();
			_ = 0;
			int currentManagedThreadId2 = Environment.CurrentManagedThreadId;
			object obj5 = obj4 + 112;
			obj5 = _003C_003E4__this;
			// not recovered: Method not found @1833880
			return (IEnumerator<DefinitionV2>)obj4;
		}

		[DebuggerHidden]
		[Token(Token = "0x600028D")]
		[Address(RVA = "0x1C24D40", Offset = "0x1C20D40", Length = "0x4")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<DefinitionV2>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200005D")]
	private sealed class _003CCachedPlayerAchievements_003Ed__22 : IEnumerable<PlayerAchievement>, IEnumerable, IEnumerator<PlayerAchievement>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000197")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000198")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		private PlayerAchievement _003C_003E2__current;

		[Token(Token = "0x4000199")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x68")]
		private int _003C_003El__initialThreadId;

		[Token(Token = "0x400019A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x70")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x400019B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x78")]
		private ProductUserId productUserId;

		[Token(Token = "0x400019C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x80")]
		public ProductUserId _003C_003E3__productUserId;

		[Token(Token = "0x400019D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x88")]
		private List<PlayerAchievement>.Enumerator _003C_003E7__wrap1;

		[Token(Token = "0x17000014")]
		PlayerAchievement IEnumerator<PlayerAchievement>.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x6000292")]
			[Address(RVA = "0x1C24FB0", Offset = "0x1C20FB0", Length = "0x10")]
			get
			{
				object obj = this + 24;
				// not recovered: Method not found @3AE3D60
				PlayerAchievement result = default;
				return result;
			}
		}

		[Token(Token = "0x17000015")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x6000294")]
			[Address(RVA = "0x1C24FF8", Offset = "0x1C20FF8", Length = "0x64")]
			get
			{
				// not recovered: Unmanaged memory load: [3CE3E30]
				object obj = 0;
				object obj2 = this + 24;
				// not recovered: Method not found @3AE3D60
				// not recovered: Method not found @1833988
				object result = default;
				return result;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x600028E")]
		[Address(RVA = "0x1C24D44", Offset = "0x1C20D44", Length = "0x34")]
		public _003CCachedPlayerAchievements_003Ed__22(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			int currentManagedThreadId = Environment.CurrentManagedThreadId;
			_003C_003El__initialThreadId = currentManagedThreadId;
		}

		[DebuggerHidden]
		[Token(Token = "0x600028F")]
		[Address(RVA = "0x1C24D78", Offset = "0x1C20D78", Length = "0x30")]
		void IDisposable.Dispose()
		{
			if (_003C_003E1__state != 1)
			{
				object obj = _003C_003E1__state + 3;
				bool flag = obj == null;
				object obj2 = !flag;
				if (obj2 != null)
				{
					return;
				}
			}
			object obj3 = this + 136;
			_003C_003E1__state = -1;
			// not recovered: Method not found @277284C
		}

		[Token(Token = "0x6000290")]
		[Address(RVA = "0x1C24DA8", Offset = "0x1C20DA8", Length = "0x1F0")]
		private unsafe bool MoveNext()
		{
			bool flag = _003C_003E1__state == 1;
			_003CCachedPlayerAchievements_003Ed__22 obj = this;
			_003CCachedPlayerAchievements_003Ed__22 obj6 = default;
			System.__Canon _Canon;
			if (!flag)
			{
				bool flag2 = _003C_003E1__state == 0;
				object obj2 = !flag2;
				IntPtr intPtr = default;
				_Canon = (System.__Canon)(nint)intPtr;
				bool flag3 = false;
				if (obj2 == null)
				{
					AchievementsService achievementsService = _003C_003E4__this;
					_003C_003E1__state = -1;
					if (_003C_003E4__this != null)
					{
						if (achievementsService._playerAchievements != null)
						{
							// not recovered: Unmanaged memory load: [3CE3E20]
							object obj3 = 0;
							_Canon = (System.__Canon)(object)productUserId;
							object obj4;
							if (((ConcurrentDictionary<System.__Canon, System.__Canon>)(object)achievementsService._playerAchievements).TryGetValue((System.__Canon)(object)productUserId, out System.__Canon value))
							{
								bool flag4 = value == null;
								obj4 = (object)(&value);
								if (flag4)
								{
									goto IL_028e;
								}
								List<PlayerAchievement>.Enumerator enumerator = ((List<PlayerAchievement>)(object)value).GetEnumerator();
								// not recovered: Method not found @3AE3D60
								object obj5 = obj6 + 136;
								// not recovered: Method not found @3AE3D60
								object obj7 = obj6 + 136;
								// not recovered: Method not found @1833880
								obj4 = 96;
								obj = obj6;
								goto IL_0379;
							}
							obj4 = (object)(&value);
							flag3 = false;
							goto IL_0303;
						}
					}
					else
					{
						NullReferenceException ex = new NullReferenceException();
					}
					NullReferenceException ex2 = new NullReferenceException();
					_Canon = (System.__Canon)(nint)intPtr;
					goto IL_028e;
				}
				goto IL_0303;
			}
			goto IL_0379;
			IL_0379:
			obj._003C_003E1__state = -3;
			List<PlayerAchievement>.Enumerator enumerator2 = (List<PlayerAchievement>.Enumerator)(obj + 136);
			if (((List<PlayerAchievement>.Enumerator*)enumerator2)->MoveNext())
			{
				object obj8 = obj6 + 24;
				object obj9 = obj6 + 152;
				// not recovered: Method not found @3AE3D60
				object obj10 = obj6 + 24;
				// not recovered: Method not found @1833880
				obj6._003C_003E1__state = 1;
				object obj4 = 80;
				_Canon = null;
				bool flag3 = true;
			}
			else
			{
				obj6._003C_003E1__state = -1;
				object obj11 = obj6 + 136;
				// not recovered: Method not found @277284C
				obj6._003C_003E7__wrap1 = (List<PlayerAchievement>.Enumerator)0;
				_ = 0;
				_ = 0;
				_ = 0;
				_ = 0;
				_ = 0;
				_Canon = null;
				bool flag3 = false;
			}
			goto IL_0303;
			IL_0356:
			// not recovered: Method not found @160407C
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			bool result = default;
			return result;
			IL_028e:
			NullReferenceException ex3 = new NullReferenceException();
			bool flag5 = (nint)_Canon != 1;
			OutOfMemoryException ex4 = (OutOfMemoryException)(object)ex3;
			if (!flag5)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				object obj12 = default;
				bool flag6 = obj12 == null;
				bool flag3 = false;
				if (flag6)
				{
					return flag3;
				}
				goto IL_0303;
			}
			goto IL_0356;
			IL_0303:
			// not recovered: Method not found @1604434
			OutOfMemoryException ex5 = new OutOfMemoryException();
			ex4 = ex5;
			goto IL_0356;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[Token(Token = "0x6000291")]
		[Address(RVA = "0x1C24F98", Offset = "0x1C20F98", Length = "0x18")]
		private void _003C_003Em__Finally1()
		{
			object obj = this + 136;
			_003C_003E1__state = -1;
			// not recovered: Method not found @277284C
		}

		[DebuggerHidden]
		[Token(Token = "0x6000293")]
		[Address(RVA = "0x1C24FC0", Offset = "0x1C20FC0", Length = "0x38")]
		void IEnumerator.Reset()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000295")]
		[Address(RVA = "0x1C2505C", Offset = "0x1C2105C", Length = "0xB4")]
		IEnumerator<PlayerAchievement> IEnumerable<PlayerAchievement>.GetEnumerator()
		{
			object obj = _003C_003E1__state + 2;
			bool flag = obj == null;
			object obj2 = !flag;
			object obj3;
			if (obj2 == null)
			{
				int currentManagedThreadId = Environment.CurrentManagedThreadId;
				if (_003C_003El__initialThreadId == currentManagedThreadId)
				{
					_003C_003E1__state = 0;
					obj3 = this;
					goto IL_00a6;
				}
			}
			// not recovered: Unmanaged memory load: [3CE3D20]
			object obj4 = 0;
			object obj5 = new object();
			_ = 0;
			int currentManagedThreadId2 = Environment.CurrentManagedThreadId;
			object obj6 = obj5 + 112;
			obj6 = _003C_003E4__this;
			// not recovered: Method not found @1833880
			obj3 = obj5;
			goto IL_00a6;
			IL_00a6:
			object obj7 = obj3 + 120;
			obj7 = _003C_003E3__productUserId;
			// not recovered: Method not found @1833880
			return (IEnumerator<PlayerAchievement>)obj3;
		}

		[DebuggerHidden]
		[Token(Token = "0x6000296")]
		[Address(RVA = "0x1C25110", Offset = "0x1C21110", Length = "0x4")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<PlayerAchievement>)this).GetEnumerator();
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200005E")]
	private struct _003CGetAchievementIconTexture_003Ed__19 : IAsyncStateMachine
	{
		[Token(Token = "0x400019E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400019F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<Texture2D> _003C_003Et__builder;

		[Token(Token = "0x40001A0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x40001A1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string achievementId;

		[Token(Token = "0x40001A2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public Func<DefinitionV2, string> uriSelector;

		[Token(Token = "0x40001A3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private Texture2D _003CtextureFromBytes_003E5__2;

		[Token(Token = "0x40001A4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private IEnumerator<DefinitionV2> _003C_003E7__wrap2;

		[Token(Token = "0x40001A5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
		private string _003Curi_003E5__4;

		[Token(Token = "0x40001A6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x50")]
		private TaskAwaiter<byte[]> _003C_003Eu__1;

		[Token(Token = "0x6000297")]
		[Address(RVA = "0x1C25114", Offset = "0x1C21114", Length = "0x93C")]
		private unsafe void MoveNext()
		{
			AchievementsService achievementsService = _003C_003E4__this;
			System.__Canon value;
			int num = default;
			_003CGetAchievementIconTexture_003Ed__19 obj2 = default;
			bool flag4 = default;
			byte[] array;
			TaskAwaiter<System.__Canon> taskAwaiter;
			TaskAwaiter<System.__Canon> taskAwaiter2;
			if (_003C_003E1__state != 0)
			{
				object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
				obj = 0;
				// not recovered: Method not found @1833880
				bool flag = _003C_003E4__this == null;
				taskAwaiter = (TaskAwaiter<System.__Canon>)0;
				value = null;
				num = _003C_003E1__state;
				array = null;
				obj2 = (_003CGetAchievementIconTexture_003Ed__19)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (flag)
				{
					goto IL_0ed4;
				}
				IList<DefinitionV2> achievements = achievementsService._achievements;
				bool flag2 = achievementsService._achievements == null;
				taskAwaiter = (TaskAwaiter<System.__Canon>)0;
				value = null;
				num = _003C_003E1__state;
				array = null;
				obj2 = (_003CGetAchievementIconTexture_003Ed__19)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (flag2)
				{
					goto IL_0ee2;
				}
				nint num2 = (nint)achievements;
				// not recovered: Unmanaged memory load: [3CE3E00]
				taskAwaiter2 = (TaskAwaiter<System.__Canon>)0;
				// not recovered: Unmanaged memory load: [v301 @ X8_v59 (Il2CppClass<System.Collections.Generic.IList`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v301 @ X8_v59 (Il2CppClass<System.Collections.Generic.IList`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
				if ((nint)0 == 0)
				{
					goto IL_0195;
				}
				// not recovered: Unmanaged memory load: [v301 @ X8_v59 (Il2CppClass<System.Collections.Generic.IList`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+90]
				TaskAwaiter<System.__Canon> taskAwaiter3 = (TaskAwaiter<System.__Canon>)((nint)0 + (nint)8);
				bool flag3 = flag4;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v533 @ X10_v49 (System.Runtime.CompilerServices.TaskAwaiter`1<System.__Canon>)-8]
					object obj4 = 0 - taskAwaiter2.m_task;
					// not recovered: Unmanaged memory load: [v533 @ X10_v49 (System.Runtime.CompilerServices.TaskAwaiter`1<System.__Canon>)-8]
					if (0 == (nint)taskAwaiter2.m_task)
					{
						break;
					}
					obj3--;
					obj4 = obj3 - 1;
					bool flag5 = obj4 == null;
					taskAwaiter2 = (TaskAwaiter<System.__Canon>)(taskAwaiter3 + 16);
					flag4 = (nint)obj3 != 1;
					flag3 = flag4;
					taskAwaiter3 = taskAwaiter2;
					if (flag4)
					{
						continue;
					}
					goto IL_0195;
				}
				object obj5 = num2 + taskAwaiter3.m_task;
				object obj6 = obj5 + 304;
				flag4 = flag3;
				taskAwaiter2 = taskAwaiter3;
				goto IL_11c1;
			}
			object obj7 = 0;
			int num3 = (int)(&obj2);
			object obj8 = (object)(&num);
			OutOfMemoryException ex = null;
			goto IL_070f;
			IL_0eb7:
			OutOfMemoryException ex2 = new OutOfMemoryException();
			goto IL_0ec5;
			IL_0ec5:
			// not recovered: Method not found @186C100
			goto IL_0ed4;
			IL_1440:
			// not recovered: Unmanaged memory load: [v1134 @ X0_v15+8]
			array = (byte[])0;
			// not recovered: Indirect call: [v1134 @ X0_v15] (should have been resolved before IL gen)
			goto IL_13ef;
			IL_0f52:
			NullReferenceException ex3 = new NullReferenceException();
			System.__Canon _Canon;
			if ((nint)array == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj7 = 1;
			}
			else
			{
				if ((nint)array != 1)
				{
					// not recovered: Method not found @160409C
					bool flag6 = (nint)array != 1;
					NullReferenceException ex4 = ex3;
					if (!flag6)
					{
						// not recovered: Method not found @3AE3D70
						// not recovered: Unmanaged memory load: [3CD4FE8]
						object obj9 = 0;
						object obj11 = default;
						object obj10 = obj11;
						// not recovered: Method not found @1834088
						object obj13 = default;
						object obj12 = obj13 & 1;
						if (obj12 != null)
						{
							object obj14 = 0;
							object obj16 = default;
							object obj15 = (object)(&obj16);
							object obj17 = 0;
							// not recovered: Method not found @3AE3D80
							((_003CGetAchievementIconTexture_003Ed__19*)(nint)obj2)->_003C_003E1__state = -2;
							object obj18 = obj2 + 56;
							obj18 = 0;
							// not recovered: Method not found @1833880
							// not recovered: Method not found @18338E0
							// not recovered: Method not found @18338E0
							AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)(obj2 + 8);
							// not recovered: Unmanaged memory load: [v1529 @ X19_v11+v1531 @ X20_v11*8]
							((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->SetException((Exception)0);
							return;
						}
						// not recovered: Method not found @3AE3E10
						object obj19 = obj11;
						array = (byte[])(61775872 + 568);
						// not recovered: Method not found @3AE3E20
						// not recovered: Method not found @3AE3D80
						_Canon = null;
						NullReferenceException ex5 = default;
						ex4 = ex5;
					}
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @15D4904
					return;
				}
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				object obj20 = default;
				ex = (OutOfMemoryException)obj20;
			}
			object obj21 = 0;
			object obj22 = 0;
			goto IL_1529;
			IL_145f:
			System.__Canon result = taskAwaiter.GetResult();
			bool flag7 = result == null;
			value = result;
			_Canon = result;
			array = null;
			if (flag7)
			{
				goto IL_0943;
			}
			bool flag8 = _003C_003E4__this == null;
			value = result;
			_Canon = result;
			array = null;
			if (flag8)
			{
				goto IL_0ef0;
			}
			bool flag9 = achievementsService._downloadCache == null;
			value = result;
			_Canon = result;
			array = null;
			int num4;
			int value2;
			if (!flag9)
			{
				// not recovered: Unmanaged memory load: [3CE3DF8]
				num4 = 0;
				value2 = ((int*)num4)->m_value;
				((ConcurrentDictionary<System.__Canon, System.__Canon>)(object)achievementsService._downloadCache)[(System.__Canon)(object)obj2._003Curi_003E5__4] = result;
				value = result;
				_Canon = result;
				array = (byte[])(object)obj2._003Curi_003E5__4;
				goto IL_082d;
			}
			goto IL_0efe;
			IL_0f44:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0f52;
			IL_0f36:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_0f44;
			IL_0ef0:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_0efe;
			IL_0195:
			// not recovered: Method not found @186D9C8
			_Canon = null;
			goto IL_11c1;
			IL_11c1:
			// not recovered: Indirect call: [v673 @ X0_v103] (should have been resolved before IL gen)
			object obj23 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
			Utf8String utf8String = default;
			obj23 = utf8String;
			// not recovered: Method not found @1833880
			bool flag10 = num == 0;
			obj7 = 0;
			num3 = (int)(&obj2);
			obj8 = (object)(&num);
			ex = null;
			if (flag10)
			{
				goto IL_070f;
			}
			// not recovered: Unmanaged memory load: [3CD4D10]
			string text = (string)0;
			// not recovered: Unmanaged memory load: [3CE3E08]
			Action<DownloadDataCallback> action = (Action<DownloadDataCallback>)0;
			object obj24 = 0;
			num4 = (int)(&obj2);
			Utf8String utf8String2 = utf8String;
			object obj28 = default;
			object obj31 = default;
			Utf8String utf8String3 = default;
			Utf8String utf8String4;
			while (true)
			{
				IEnumerator<DefinitionV2> enumerator = obj2._003C_003E7__wrap2;
				if (obj2._003C_003E7__wrap2 != null)
				{
					nint num5 = (nint)enumerator;
					// not recovered: Unmanaged memory load: [v1082 @ X8_v67 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
					num4 = 0;
					// not recovered: Unmanaged memory load: [v1082 @ X8_v67 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
					if ((nint)0 == 0)
					{
						goto IL_0318;
					}
					// not recovered: Unmanaged memory load: [v1082 @ X8_v67 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+90]
					TaskAwaiter<System.__Canon> taskAwaiter4 = (TaskAwaiter<System.__Canon>)((nint)0 + (nint)8);
					bool flag11 = flag4;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v1336 @ X10_v44 (System.Runtime.CompilerServices.TaskAwaiter`1<System.__Canon>)-8]
						object obj4 = 0 - text;
						// not recovered: Unmanaged memory load: [v1336 @ X10_v44 (System.Runtime.CompilerServices.TaskAwaiter`1<System.__Canon>)-8]
						if (0 == (nint)text)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v1082 @ X8_v67 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
						num4 = (int)(-1);
						obj4 = num4 - 1;
						bool flag5 = obj4 == null;
						taskAwaiter2 = (TaskAwaiter<System.__Canon>)(taskAwaiter4 + 16);
						flag4 = num4 != 1;
						flag11 = flag4;
						taskAwaiter4 = taskAwaiter2;
						if (flag4)
						{
							continue;
						}
						goto IL_0318;
					}
					num4 = (int)taskAwaiter4.m_task;
					object obj25 = num5 + taskAwaiter4.m_task;
					object obj26 = obj25 + 304;
					flag4 = flag11;
					taskAwaiter2 = taskAwaiter4;
					goto IL_1264;
				}
				NullReferenceException ex9 = new NullReferenceException();
				array = (byte[])utf8String2;
				goto IL_0e7c;
				IL_1264:
				// not recovered: Unmanaged memory load: [v1361 @ X0_v113+8]
				array = (byte[])0;
				// not recovered: Indirect call: [v1361 @ X0_v113] (should have been resolved before IL gen)
				object obj27 = obj28 & 1;
				bool flag12 = obj27 == null;
				taskAwaiter = (TaskAwaiter<System.__Canon>)0;
				value = null;
				obj7 = 0;
				num3 = (int)(&obj2);
				obj8 = (object)(&num);
				ex = null;
				if (flag12)
				{
					break;
				}
				IEnumerator<DefinitionV2> enumerator2 = obj2._003C_003E7__wrap2;
				if (obj2._003C_003E7__wrap2 == null)
				{
					goto IL_0e7c;
				}
				nint num6 = (nint)enumerator2;
				// not recovered: Unmanaged memory load: [v1392 @ X8_v71 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
				object obj29 = 0;
				// not recovered: Unmanaged memory load: [v1392 @ X8_v71 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
				if ((nint)0 == 0)
				{
					goto IL_046d;
				}
				// not recovered: Unmanaged memory load: [v1392 @ X8_v71 (Il2CppClass<System.Collections.Generic.IEnumerator`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+90]
				TaskAwaiter<System.__Canon> taskAwaiter5 = (TaskAwaiter<System.__Canon>)((nint)0 + (nint)8);
				bool flag13 = flag4;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v1462 @ X10_v39 (System.Runtime.CompilerServices.TaskAwaiter`1<System.__Canon>)-8]
					object obj4 = 0 - action;
					// not recovered: Unmanaged memory load: [v1462 @ X10_v39 (System.Runtime.CompilerServices.TaskAwaiter`1<System.__Canon>)-8]
					if (0 == (nint)action)
					{
						break;
					}
					obj29--;
					obj4 = obj29 - 1;
					bool flag5 = obj4 == null;
					taskAwaiter2 = (TaskAwaiter<System.__Canon>)(taskAwaiter5 + 16);
					flag4 = (nint)obj29 != 1;
					flag13 = flag4;
					taskAwaiter5 = taskAwaiter2;
					if (flag4)
					{
						continue;
					}
					goto IL_046d;
				}
				object obj30 = num6 + taskAwaiter5.m_task;
				obj31 = obj30 + 304;
				flag4 = flag13;
				taskAwaiter2 = taskAwaiter5;
				goto IL_1316;
				IL_046d:
				// not recovered: Method not found @186D9C8
				_Canon = null;
				goto IL_1316;
				IL_1316:
				num4 = (int)obj31;
				// not recovered: Indirect call: [v1482 @ X0_v116] (should have been resolved before IL gen)
				object obj32 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref utf8String3, 8));
				// not recovered: Method not found @3AE3D60
				bool flag14 = obj24 == null;
				object obj33 = !flag14;
				if (obj33 == null)
				{
					obj24 = 1;
				}
				utf8String4 = obj2.achievementId;
				bool flag15 = utf8String3 != utf8String4;
				bool flag16 = !flag15;
				object obj34 = !flag16;
				_Canon = null;
				utf8String2 = utf8String4;
				if (obj34 != null)
				{
					continue;
				}
				goto IL_04c9;
				IL_0e7c:
				NullReferenceException ex10 = new NullReferenceException();
				taskAwaiter = (TaskAwaiter<System.__Canon>)0;
				value = null;
				obj7 = 0;
				num3 = (int)(&obj2);
				obj8 = (object)(&num);
				ex = null;
				goto IL_0eb7;
				IL_0318:
				// not recovered: Method not found @186D9C8
				_Canon = null;
				goto IL_1264;
			}
			goto IL_0943;
			IL_070f:
			taskAwaiter2 = (TaskAwaiter<System.__Canon>)obj2._003C_003Eu__1;
			System.Runtime.CompilerServices.Unsafe.Write(&((_003CGetAchievementIconTexture_003Ed__19*)(nint)obj2)->_003C_003Eu__1, (TaskAwaiter<byte[]>)0);
			((_003CGetAchievementIconTexture_003Ed__19*)(nint)obj2)->_003C_003E1__state = -1;
			taskAwaiter = (TaskAwaiter<System.__Canon>)obj2._003C_003Eu__1;
			num = -1;
			num4 = -1;
			goto IL_145f;
			IL_0f28:
			NullReferenceException ex11 = new NullReferenceException();
			goto IL_0f36;
			IL_0f1a:
			NullReferenceException ex12 = new NullReferenceException();
			goto IL_0f28;
			IL_0f0c:
			NullReferenceException ex13 = new NullReferenceException();
			goto IL_0f1a;
			IL_04c9:
			Func<DefinitionV2, string> func = obj2.uriSelector;
			bool flag17 = obj2.uriSelector == null;
			taskAwaiter = (TaskAwaiter<System.__Canon>)0;
			value = null;
			obj7 = 0;
			num3 = (int)(&obj2);
			obj8 = (object)(&num);
			ex = null;
			_Canon = null;
			array = (byte[])utf8String4;
			if (flag17)
			{
				goto IL_0f0c;
			}
			object obj35 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref utf8String3, 8));
			// not recovered: Method not found @3AE3D60
			// not recovered: Unmanaged memory load: [v712 @ X21_v25 (System.Func`2<Epic.OnlineServices.Achievements.DefinitionV2, System.String>)+28]
			_Canon = (System.__Canon)0;
			// not recovered: Indirect call: [v712 @ X21_v25 (System.Func`2<Epic.OnlineServices.Achievements.DefinitionV2, System.String>)+18] (should have been resolved before IL gen)
			object obj36 = obj2 + 72;
			byte[] array2 = default;
			obj36 = array2;
			// not recovered: Method not found @1833880
			bool flag18 = achievementsService._downloadCache == null;
			taskAwaiter = (TaskAwaiter<System.__Canon>)0;
			value = null;
			obj7 = 0;
			num3 = (int)(&obj2);
			obj8 = (object)(&num);
			ex = null;
			array = array2;
			if (flag18)
			{
				goto IL_0f1a;
			}
			// not recovered: Unmanaged memory load: [3CE3D88]
			num4 = 0;
			_Canon = (System.__Canon)((int*)num4)->m_value;
			if (((ConcurrentDictionary<System.__Canon, System.__Canon>)(object)achievementsService._downloadCache).ContainsKey((System.__Canon)(object)obj2._003Curi_003E5__4))
			{
				bool flag19 = achievementsService._downloadCache == null;
				taskAwaiter = (TaskAwaiter<System.__Canon>)0;
				value = null;
				obj7 = 0;
				num3 = (int)(&obj2);
				obj8 = (object)(&num);
				ex = null;
				array = (byte[])(object)obj2._003Curi_003E5__4;
				if (!flag19)
				{
					// not recovered: Unmanaged memory load: [3CE3E50]
					num4 = 0;
					value2 = ((int*)num4)->m_value;
					bool flag20 = ((ConcurrentDictionary<System.__Canon, System.__Canon>)(object)achievementsService._downloadCache).TryGetValue((System.__Canon)(object)obj2._003Curi_003E5__4, out value);
					taskAwaiter = (TaskAwaiter<System.__Canon>)0;
					obj7 = 0;
					num3 = (int)(&obj2);
					obj8 = (object)(&num);
					ex = null;
					_Canon = (System.__Canon)(&value);
					array = (byte[])(object)obj2._003Curi_003E5__4;
					goto IL_082d;
				}
				goto IL_0f28;
			}
			// not recovered: Unmanaged memory load: [3CE3E70]
			object obj37 = 0;
			object obj38 = new object();
			// not recovered: Unmanaged memory load: [3CE3E60]
			object obj39 = 0;
			TaskCompletionSource<System.__Canon> taskCompletionSource = new TaskCompletionSource<System.__Canon>();
			// not recovered: Unmanaged memory load: [3CE3E58]
			object obj40 = 0;
			array = (byte[])obj40;
			bool flag21 = obj38 == null;
			taskAwaiter = (TaskAwaiter<System.__Canon>)0;
			value = null;
			obj7 = 0;
			num3 = (int)(&obj2);
			obj8 = (object)(&num);
			ex = null;
			if (flag21)
			{
				goto IL_0f36;
			}
			object obj41 = obj38 + 16;
			obj41 = taskCompletionSource;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CE3E38]
			num4 = 0;
			object obj42 = default;
			Action<DownloadDataCallback> action2 = new Action<DownloadDataCallback>(obj38, (IntPtr)obj42);
			// not recovered: Unmanaged memory load: [3CE3E68]
			obj42 = 0;
			_003C_003E4__this.GetAndCacheData(obj2._003Curi_003E5__4, action2);
			object obj43 = obj41;
			bool flag22 = obj41 == null;
			taskAwaiter = (TaskAwaiter<System.__Canon>)0;
			value2 = 0;
			value = null;
			obj7 = 0;
			num3 = (int)(&obj2);
			obj8 = (object)(&num);
			ex = null;
			_Canon = (System.__Canon)(object)action2;
			array = (byte[])(object)obj2._003Curi_003E5__4;
			if (flag22)
			{
				goto IL_0f44;
			}
			// not recovered: Unmanaged memory load: [v290 @ X8_v89+10]
			bool flag23 = (nint)0 == 0;
			taskAwaiter = (TaskAwaiter<System.__Canon>)0;
			value2 = 0;
			value = null;
			obj7 = 0;
			num3 = (int)(&obj2);
			obj8 = (object)(&num);
			ex = null;
			_Canon = (System.__Canon)(object)action2;
			array = (byte[])(object)obj2._003Curi_003E5__4;
			if (flag23)
			{
				goto IL_0f52;
			}
			// not recovered: Method not found @23A211C
			// not recovered: Method not found @2380FC0
			object obj45 = default;
			object obj44 = obj45 & 1;
			bool flag24 = obj44 == null;
			object obj46 = !flag24;
			TaskAwaiter<System.__Canon> awaiter = default;
			taskAwaiter = awaiter;
			value2 = 0;
			obj7 = 0;
			num3 = (int)(&obj2);
			obj8 = (object)(&num);
			ex = null;
			if (obj46 != null)
			{
				goto IL_145f;
			}
			((_003CGetAchievementIconTexture_003Ed__19*)(nint)obj2)->_003C_003E1__state = 0;
			object obj47 = obj2 + 80;
			obj47 = awaiter;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CE3E40]
			object obj48 = 0;
			value2 = (int)obj48;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)(obj2 + 8);
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter, ref *(_003CGetAchievementIconTexture_003Ed__19*)obj2);
			value = null;
			num = 0;
			obj7 = 0;
			num3 = (int)(&obj2);
			obj8 = (object)(&num);
			ex = null;
			_Canon = (System.__Canon)obj2;
			obj21 = 1;
			array = (byte[])(&awaiter);
			obj22 = 8;
			goto IL_1529;
			IL_1529:
			object obj49 = obj8 & 0x80000000L;
			if (obj49 != null)
			{
				int value3 = ((int*)num3)->m_value;
				// not recovered: Unmanaged memory load: [v732 @ X8_v13 (System.Int32)+40]
				object obj50 = 0;
				// not recovered: Unmanaged memory load: [v732 @ X8_v13 (System.Int32)+40]
				if ((nint)0 != 0)
				{
					object obj51 = obj50;
					// not recovered: Unmanaged memory load: [3CD4D08]
					taskAwaiter2 = (TaskAwaiter<System.__Canon>)0;
					// not recovered: Unmanaged memory load: [v829 @ X8_v14+126]
					num4 = 0;
					// not recovered: Unmanaged memory load: [v829 @ X8_v14+126]
					if ((nint)0 == 0)
					{
						goto IL_0a50;
					}
					// not recovered: Unmanaged memory load: [v829 @ X8_v14+90]
					TaskAwaiter<System.__Canon> taskAwaiter6 = (TaskAwaiter<System.__Canon>)((nint)0 + (nint)8);
					while (true)
					{
						// not recovered: Unmanaged memory load: [v1062 @ X10_v9 (System.Runtime.CompilerServices.TaskAwaiter`1<System.__Canon>)-8]
						if (0 == (nint)taskAwaiter2.m_task)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v829 @ X8_v14+126]
						num4 = (int)(-1);
						taskAwaiter2 = (TaskAwaiter<System.__Canon>)(taskAwaiter6 + 16);
						bool flag25 = num4 != 1;
						taskAwaiter6 = taskAwaiter2;
						if (flag25)
						{
							continue;
						}
						goto IL_0a50;
					}
					num4 = (int)taskAwaiter6.m_task;
					object obj52 = obj51 + (object)taskAwaiter6.m_task;
					object obj53 = obj52 + 304;
					taskAwaiter2 = taskAwaiter6;
					goto IL_1440;
				}
			}
			goto IL_13ef;
			IL_0a50:
			// not recovered: Method not found @186D9C8
			_Canon = null;
			goto IL_1440;
			IL_13ef:
			bool flag26 = ex == null;
			object obj54 = !flag26;
			if (obj54 != null)
			{
				goto IL_0eb7;
			}
			bool flag27 = obj7 == null;
			object obj55 = !flag27;
			ex2 = ex;
			if (obj55 == null)
			{
				if ((nint)obj22 != 11)
				{
					bool flag28 = obj22 == null;
					object obj56 = !flag28;
					if (obj56 != null)
					{
						return;
					}
				}
				object obj57 = obj2 + 64;
				obj57 = 0;
				// not recovered: Method not found @1833880
				((_003CGetAchievementIconTexture_003Ed__19*)(nint)obj2)->_003C_003E1__state = -2;
				object obj58 = obj2 + 56;
				obj58 = 0;
				// not recovered: Method not found @1833880
				bool flag29 = obj21 == null;
				object obj59 = !flag29;
				if (obj59 == null)
				{
				}
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)(obj2 + 8);
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetResult((System.__Canon)(object)obj2._003CtextureFromBytes_003E5__2);
				return;
			}
			goto IL_0ec5;
			IL_0943:
			obj21 = 0;
			obj22 = 11;
			goto IL_1529;
			IL_0ed4:
			NullReferenceException ex14 = new NullReferenceException();
			goto IL_0ee2;
			IL_082d:
			if (value != null)
			{
				// not recovered: Unmanaged memory load: [3CD6118]
				object obj60 = 0;
				Texture2D texture2D = new Texture2D(2, 2);
				object obj61 = obj2 + 56;
				obj61 = texture2D;
				// not recovered: Method not found @1833880
				bool flag30 = obj2._003CtextureFromBytes_003E5__2.LoadImage((byte[])(object)value);
				bool flag31 = !flag30;
				object obj62 = !flag31;
				value2 = 0;
				_Canon = null;
				array = (byte[])(object)value;
				if (obj62 == null)
				{
					// not recovered: Unmanaged memory load: [3CE3E78]
					object message = 0;
					Debug.LogWarning(message);
					object obj63 = obj2 + 56;
					obj63 = 0;
					// not recovered: Method not found @1833880
					value2 = 0;
					_Canon = null;
					array = null;
				}
			}
			goto IL_0943;
			IL_0ee2:
			NullReferenceException ex15 = new NullReferenceException();
			goto IL_0ef0;
			IL_0efe:
			NullReferenceException ex16 = new NullReferenceException();
			goto IL_0f0c;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000298")]
		[Address(RVA = "0x1C25A50", Offset = "0x1C21A50", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @22DEB70
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200005F")]
	private struct _003CGetAchievementLockedIconTexture_003Ed__18 : IAsyncStateMachine
	{
		[Token(Token = "0x40001A7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40001A8")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<Texture2D> _003C_003Et__builder;

		[Token(Token = "0x40001A9")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x40001AA")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string achievementId;

		[Token(Token = "0x40001AB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<Texture2D> _003C_003Eu__1;

		[Token(Token = "0x6000299")]
		[Address(RVA = "0x1C25AB8", Offset = "0x1C21AB8", Length = "0x2FC")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CE3D98]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v69 @ X0_v11+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v71 @ X8_v10+18]
				Func<DefinitionV2, System.__Canon> func = (Func<DefinitionV2, System.__Canon>)0;
				// not recovered: Unmanaged memory load: [v71 @ X8_v10+18]
				bool flag = (nint)0 == 0;
				object obj4 = !flag;
				nint num2 = default;
				if (obj4 == null)
				{
					// not recovered: Unmanaged memory load: [3CE3E90]
					object obj5 = 0;
					object obj6 = default;
					Func<DefinitionV2, System.__Canon> func2 = new Func<DefinitionV2, System.__Canon>(obj3, (IntPtr)obj6);
					// not recovered: Unmanaged memory load: [3CE3E98]
					obj6 = 0;
					nint num = (nint)obj6;
					object obj7 = obj;
					// not recovered: Unmanaged memory load: [v148 @ X8_v27+98]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v148 @ X8_v27+98]
					object obj9 = (nint)0 + (nint)24;
					// not recovered: Method not found @1833880
					object obj10 = 0;
					num2 = (nint)func2;
					func = func2;
				}
				if (_003C_003E4__this != null)
				{
					Task<Texture2D> achievementIconTexture = _003C_003E4__this.GetAchievementIconTexture(achievementId, (Func<DefinitionV2, string>)(object)func);
					bool flag2 = achievementIconTexture == null;
					object obj10 = 0;
					num2 = (nint)achievementId;
					nint num = (nint)func;
					if (!flag2)
					{
						// not recovered: Method not found @23A211C
						// not recovered: Method not found @2380FC0
						object obj12 = default;
						object obj11 = obj12 & 1;
						bool flag3 = obj11 == null;
						object obj13 = !flag3;
						TaskAwaiter<System.__Canon> awaiter = default;
						taskAwaiter = awaiter;
						if (obj13 == null)
						{
							_003C_003E1__state = 0;
							object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
							obj14 = awaiter;
							// not recovered: Method not found @1833880
							AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_03e1;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
				}
				NullReferenceException ex2 = new NullReferenceException();
				bool flag4 = num2 != 1;
				NullReferenceException ex3 = ex2;
				if (!flag4)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Unmanaged memory load: [3CD4FE8]
					object obj15 = 0;
					object obj17 = default;
					object obj16 = obj17;
					// not recovered: Method not found @1834088
					object obj19 = default;
					object obj18 = obj19 & 1;
					if (obj18 != null)
					{
						object obj20 = 0;
						object obj22 = default;
						object obj21 = (object)(&obj22);
						object obj23 = 0;
						// not recovered: Method not found @3AE3D80
						_003C_003E1__state = -2;
						AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						// not recovered: Method not found @18338E0
						// not recovered: Method not found @18338E0
						// not recovered: Unmanaged memory load: [v299 @ X20_v11+v196 @ X22_v6*8]
						((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetException((Exception)0);
						return;
					}
					// not recovered: Method not found @3AE3E10
					object obj24 = obj17;
					num2 = 61776440;
					// not recovered: Method not found @3AE3E20
					// not recovered: Method not found @3AE3D80
					nint num = 0;
					NullReferenceException ex4 = default;
					ex3 = ex4;
				}
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			_003C_003Eu__1 = (TaskAwaiter<Texture2D>)0;
			_003C_003E1__state = -1;
			taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			goto IL_03e1;
			IL_03e1:
			System.__Canon result = taskAwaiter.GetResult();
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600029A")]
		[Address(RVA = "0x1C25DB4", Offset = "0x1C21DB4", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @22DEB70
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000060")]
	private struct _003CGetAchievementUnlockedIconTexture_003Ed__17 : IAsyncStateMachine
	{
		[Token(Token = "0x40001AC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40001AD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<Texture2D> _003C_003Et__builder;

		[Token(Token = "0x40001AE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x40001AF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string achievementId;

		[Token(Token = "0x40001B0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<Texture2D> _003C_003Eu__1;

		[Token(Token = "0x600029B")]
		[Address(RVA = "0x1C25E1C", Offset = "0x1C21E1C", Length = "0x2FC")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CE3D98]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v69 @ X0_v11+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v71 @ X8_v10+10]
				Func<DefinitionV2, System.__Canon> func = (Func<DefinitionV2, System.__Canon>)0;
				// not recovered: Unmanaged memory load: [v71 @ X8_v10+10]
				bool flag = (nint)0 == 0;
				object obj4 = !flag;
				nint num2 = default;
				if (obj4 == null)
				{
					// not recovered: Unmanaged memory load: [3CE3E90]
					object obj5 = 0;
					object obj6 = default;
					Func<DefinitionV2, System.__Canon> func2 = new Func<DefinitionV2, System.__Canon>(obj3, (IntPtr)obj6);
					// not recovered: Unmanaged memory load: [3CE3EA8]
					obj6 = 0;
					nint num = (nint)obj6;
					object obj7 = obj;
					// not recovered: Unmanaged memory load: [v148 @ X8_v27+98]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v148 @ X8_v27+98]
					object obj9 = (nint)0 + (nint)16;
					// not recovered: Method not found @1833880
					object obj10 = 0;
					num2 = (nint)func2;
					func = func2;
				}
				if (_003C_003E4__this != null)
				{
					Task<Texture2D> achievementIconTexture = _003C_003E4__this.GetAchievementIconTexture(achievementId, (Func<DefinitionV2, string>)(object)func);
					bool flag2 = achievementIconTexture == null;
					object obj10 = 0;
					num2 = (nint)achievementId;
					nint num = (nint)func;
					if (!flag2)
					{
						// not recovered: Method not found @23A211C
						// not recovered: Method not found @2380FC0
						object obj12 = default;
						object obj11 = obj12 & 1;
						bool flag3 = obj11 == null;
						object obj13 = !flag3;
						TaskAwaiter<System.__Canon> awaiter = default;
						taskAwaiter = awaiter;
						if (obj13 == null)
						{
							_003C_003E1__state = 0;
							object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
							obj14 = awaiter;
							// not recovered: Method not found @1833880
							AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_03e1;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
				}
				NullReferenceException ex2 = new NullReferenceException();
				bool flag4 = num2 != 1;
				NullReferenceException ex3 = ex2;
				if (!flag4)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Unmanaged memory load: [3CD4FE8]
					object obj15 = 0;
					object obj17 = default;
					object obj16 = obj17;
					// not recovered: Method not found @1834088
					object obj19 = default;
					object obj18 = obj19 & 1;
					if (obj18 != null)
					{
						object obj20 = 0;
						object obj22 = default;
						object obj21 = (object)(&obj22);
						object obj23 = 0;
						// not recovered: Method not found @3AE3D80
						_003C_003E1__state = -2;
						AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						// not recovered: Method not found @18338E0
						// not recovered: Method not found @18338E0
						// not recovered: Unmanaged memory load: [v299 @ X20_v11+v196 @ X22_v6*8]
						((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetException((Exception)0);
						return;
					}
					// not recovered: Method not found @3AE3E10
					object obj24 = obj17;
					num2 = 61776440;
					// not recovered: Method not found @3AE3E20
					// not recovered: Method not found @3AE3D80
					nint num = 0;
					NullReferenceException ex4 = default;
					ex3 = ex4;
				}
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			_003C_003Eu__1 = (TaskAwaiter<Texture2D>)0;
			_003C_003E1__state = -1;
			taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			goto IL_03e1;
			IL_03e1:
			System.__Canon result = taskAwaiter.GetResult();
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600029C")]
		[Address(RVA = "0x1C26118", Offset = "0x1C22118", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @22DEB70
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000061")]
	private struct _003CInternalRefreshAsync_003Ed__11 : IAsyncStateMachine
	{
		[Token(Token = "0x40001B1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40001B2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40001B3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x40001B4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private ProductUserId _003CproductUserId_003E5__2;

		[Token(Token = "0x40001B5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<List<DefinitionV2>> _003C_003Eu__1;

		[Token(Token = "0x40001B6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x600029D")]
		[Address(RVA = "0x1C26180", Offset = "0x1C22180", Length = "0x8C0")]
		private unsafe void MoveNext()
		{
			EOSService eOSService = _003C_003E4__this;
			bool flag = default;
			TaskAwaiter<System.__Canon> taskAwaiter2;
			int num;
			System.__Canon _Canon;
			ProductUserId productUserId;
			System.__Canon _Canon2;
			if (_003C_003E1__state != 0)
			{
				flag = _003C_003E1__state != 1;
				if (!flag)
				{
					_003C_003Eu__2 = (TaskAwaiter)0;
					_003C_003E1__state = -1;
					TaskAwaiter taskAwaiter = _003C_003Eu__2;
					taskAwaiter.GetResult();
					bool flag2 = _003C_003E4__this == null;
					_Canon = null;
					if (flag2)
					{
						goto IL_0b9f;
					}
					_003C_003E4__this.NotifyUpdated();
				}
				else
				{
					if (_003C_003E4__this == null)
					{
						goto IL_0c0a;
					}
					bool flag3 = _003C_003E4__this.TryGetProductUserId(out System.Runtime.CompilerServices.Unsafe.As<_003CInternalRefreshAsync_003Ed__11, ProductUserId>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
					bool flag4 = !flag3;
					_Canon2 = null;
					if (!flag4)
					{
						productUserId = _003CproductUserId_003E5__2;
						Task<List<DefinitionV2>> task = _003C_003E4__this.QueryAchievementsAsync(_003CproductUserId_003E5__2);
						bool flag5 = task == null;
						_Canon2 = null;
						if (flag5)
						{
							goto IL_0c3c;
						}
						// not recovered: Method not found @23A211C
						// not recovered: Method not found @2380FC0
						object obj2 = default;
						object obj = obj2 & 1;
						bool flag6 = obj == null;
						object obj3 = !flag6;
						_Canon2 = null;
						TaskAwaiter<System.__Canon> awaiter = default;
						taskAwaiter2 = awaiter;
						num = _003C_003E1__state;
						if (obj3 == null)
						{
							_003C_003E1__state = 0;
							object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
							obj4 = awaiter;
							// not recovered: Method not found @1833880
							AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0e81;
					}
				}
				object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
				obj5 = 0;
				_003C_003E1__state = -2;
				AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				// not recovered: Method not found @1833880
				((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->SetResult();
				return;
			}
			_003C_003Eu__1 = (TaskAwaiter<List<DefinitionV2>>)0;
			_003C_003E1__state = -1;
			taskAwaiter2 = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			num = -1;
			goto IL_0e81;
			IL_0bbb:
			NullReferenceException ex = new NullReferenceException();
			goto IL_0bc9;
			IL_0bc9:
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_0bd7;
			IL_0bad:
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_0bbb;
			IL_0e4a:
			// not recovered: Unmanaged memory load: [v1071 @ X0_v15+8]
			_Canon = (System.__Canon)0;
			// not recovered: Indirect call: [v1071 @ X0_v15] (should have been resolved before IL gen)
			object obj6 = default;
			if (obj6 == null)
			{
				goto IL_08f7;
			}
			// not recovered: Unmanaged memory load: [3CD4D10]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [3CD89B8]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [3CE2038]
			object obj9 = 0;
			object obj10 = obj6;
			System.__Canon _Canon3 = _Canon2;
			ProductUserId productUserId2 = default;
			List<System.__Canon> list;
			object obj24 = default;
			while (true)
			{
				object obj11 = obj10;
				// not recovered: Unmanaged memory load: [v1154 @ X8_v37+126]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v1154 @ X8_v37+126]
				if ((nint)0 == 0)
				{
					goto IL_0623;
				}
				// not recovered: Unmanaged memory load: [v1154 @ X8_v37+90]
				object obj13 = (nint)0 + (nint)8;
				bool flag7 = flag;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v1228 @ X10_v32-8]
					if (0 == (nint)obj7)
					{
						break;
					}
					obj12--;
					obj13 += 16;
					flag = (nint)obj12 != 1;
					flag7 = flag;
					if (flag)
					{
						continue;
					}
					goto IL_0623;
				}
				object obj14 = obj11 + obj13;
				object obj15 = obj14 + 304;
				_Canon2 = _Canon3;
				flag = flag7;
				goto IL_0ed9;
				IL_0728:
				// not recovered: Method not found @186D9C8
				_Canon2 = null;
				goto IL_0f42;
				IL_0f42:
				// not recovered: Indirect call: [v1461 @ X0_v52] (should have been resolved before IL gen)
				Task task2 = _003C_003E4__this.RefreshPlayerAchievementsAsync(productUserId2);
				if (list != null)
				{
					System.__Canon[] items = list._items;
					object obj16 = obj9;
					int version = list._version + 1;
					list._version = version;
					if (list._items != null)
					{
						bool flag8 = list._size < items.Length;
						object obj17 = !flag8;
						if (obj17 == null)
						{
							int size = list._size + 1;
							list._size = size;
							bool flag9 = list._size < items.Length;
							object obj18 = !flag9;
							_Canon2 = null;
							_Canon = (System.__Canon)(object)task2;
							if (obj18 != null)
							{
								goto IL_0b91;
							}
							object obj19 = list._items + list._size;
							object obj20 = obj19 + 32;
							obj20 = task2;
							// not recovered: Method not found @1833880
							_Canon2 = null;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v1475 @ X9_v24+38]
							object obj21 = 0;
							// not recovered: Unmanaged memory load: [v1494 @ X8_v48+58]
							_Canon2 = (System.__Canon)0;
							list.AddWithResize((System.__Canon)(object)task2);
						}
						bool flag10 = obj6 == null;
						object obj22 = !flag10;
						_Canon = (System.__Canon)(object)task2;
						obj10 = obj6;
						_Canon3 = _Canon2;
						if (obj22 != null)
						{
							continue;
						}
						goto IL_08f7;
					}
				}
				NullReferenceException ex4 = new NullReferenceException();
				_Canon2 = null;
				_Canon = (System.__Canon)(object)task2;
				goto IL_0b83;
				IL_0b91:
				IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
				goto IL_0b9f;
				IL_0623:
				// not recovered: Method not found @186D9C8
				_Canon2 = null;
				goto IL_0ed9;
				IL_0ed9:
				// not recovered: Unmanaged memory load: [v1275 @ X0_v45+8]
				_Canon = (System.__Canon)0;
				// not recovered: Indirect call: [v1275 @ X0_v45] (should have been resolved before IL gen)
				object obj23 = obj24 & 1;
				if (obj23 == null)
				{
					break;
				}
				if (obj6 == null)
				{
					goto IL_0b83;
				}
				object obj25 = obj6;
				// not recovered: Unmanaged memory load: [v1316 @ X8_v42+126]
				object obj26 = 0;
				// not recovered: Unmanaged memory load: [v1316 @ X8_v42+126]
				if ((nint)0 == 0)
				{
					goto IL_0728;
				}
				// not recovered: Unmanaged memory load: [v1316 @ X8_v42+90]
				object obj27 = (nint)0 + (nint)8;
				bool flag11 = flag;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v1434 @ X10_v27-8]
					if (0 == (nint)obj8)
					{
						break;
					}
					obj26--;
					obj27 += 16;
					flag = (nint)obj26 != 1;
					flag11 = flag;
					if (flag)
					{
						continue;
					}
					goto IL_0728;
				}
				object obj28 = obj25 + obj27;
				object obj29 = obj28 + 304;
				flag = flag11;
				goto IL_0f42;
				IL_0b83:
				NullReferenceException ex6 = new NullReferenceException();
				goto IL_0b91;
			}
			object obj30 = (object)(&num);
			object obj31 = obj30 & 0x80000000L;
			if (obj31 != null)
			{
				object obj33 = default;
				object obj32 = (object)(&obj33);
				object obj34 = obj32;
				if (obj32 != null)
				{
					object obj35 = obj34;
					// not recovered: Unmanaged memory load: [3CD4D08]
					object obj36 = 0;
					// not recovered: Unmanaged memory load: [v1280 @ X8_v31+126]
					object obj37 = 0;
					// not recovered: Unmanaged memory load: [v1280 @ X8_v31+126]
					if ((nint)0 == 0)
					{
						goto IL_09d3;
					}
					// not recovered: Unmanaged memory load: [v1280 @ X8_v31+90]
					object obj38 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v1354 @ X10_v12-8]
						if (0 == (nint)obj36)
						{
							break;
						}
						obj37--;
						obj38 += 16;
						if ((nint)obj37 != 1)
						{
							continue;
						}
						goto IL_09d3;
					}
					object obj39 = obj35 + obj38;
					object obj40 = obj39 + 304;
					goto IL_0fe2;
				}
			}
			goto IL_0be5;
			IL_09d3:
			// not recovered: Method not found @186D9C8
			_Canon2 = null;
			goto IL_0fe2;
			IL_0fe2:
			// not recovered: Unmanaged memory load: [v1427 @ X0_v36+8]
			_Canon = (System.__Canon)0;
			// not recovered: Indirect call: [v1427 @ X0_v36] (should have been resolved before IL gen)
			goto IL_0be5;
			IL_0e81:
			System.__Canon result = taskAwaiter2.GetResult();
			bool flag12 = _003C_003E4__this == null;
			_Canon = result;
			if (flag12)
			{
				goto IL_0bad;
			}
			object obj41 = _003C_003E4__this + 40;
			obj41 = result;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v53 @ X20_v2 (PlayEveryWare.EpicOnlineServices.EOSService)+30]
			bool flag13 = (nint)0 == 0;
			_Canon = result;
			if (flag13)
			{
				goto IL_0bbb;
			}
			// not recovered: Unmanaged memory load: [3CE3EC0]
			object obj42 = 0;
			_Canon2 = (System.__Canon)obj42;
			// not recovered: Unmanaged memory load: [v53 @ X20_v2 (PlayEveryWare.EpicOnlineServices.EOSService)+30]
			bool flag14 = ((ConcurrentDictionary<System.__Canon, System.__Canon>)0).ContainsKey((System.__Canon)(object)_003CproductUserId_003E5__2);
			bool flag15 = !flag14;
			object obj43 = !flag15;
			if (obj43 == null)
			{
				// not recovered: Unmanaged memory load: [3CE3D78]
				object obj44 = 0;
				List<PlayerAchievement> list2 = new List<PlayerAchievement>();
				// not recovered: Unmanaged memory load: [3CE3D70]
				object obj45 = 0;
				productUserId = (ProductUserId)obj45;
				// not recovered: Unmanaged memory load: [3CE3D98]
				object obj46 = 0;
				object obj47 = obj46;
				// not recovered: Unmanaged memory load: [v929 @ X0_v75+98]
				object obj48 = 0;
				// not recovered: Unmanaged memory load: [v931 @ X8_v57+8]
				Func<System.__Canon, System.__Canon, System.__Canon> func = (Func<System.__Canon, System.__Canon, System.__Canon>)0;
				// not recovered: Unmanaged memory load: [v931 @ X8_v57+8]
				bool flag16 = (nint)0 == 0;
				object obj49 = !flag16;
				nint num2 = (nint)obj42;
				Func<System.__Canon, System.__Canon, System.__Canon> func3;
				if (obj49 == null)
				{
					// not recovered: Unmanaged memory load: [3CE3DD0]
					object obj50 = 0;
					object obj51 = default;
					Func<System.__Canon, System.__Canon, System.__Canon> func2 = new Func<System.__Canon, System.__Canon, System.__Canon>(obj48, (IntPtr)obj51);
					// not recovered: Unmanaged memory load: [3CE3ED0]
					obj51 = 0;
					num2 = (nint)obj51;
					object obj52 = obj46;
					// not recovered: Unmanaged memory load: [v986 @ X8_v63+98]
					object obj53 = 0;
					// not recovered: Unmanaged memory load: [v986 @ X8_v63+98]
					object obj54 = (nint)0 + (nint)8;
					// not recovered: Method not found @1833880
					func3 = null;
					func = func2;
					productUserId = (ProductUserId)(object)func2;
				}
				// not recovered: Unmanaged memory load: [v53 @ X20_v2 (PlayEveryWare.EpicOnlineServices.EOSService)+30]
				bool flag17 = (nint)0 == 0;
				_Canon2 = (System.__Canon)num2;
				if (flag17)
				{
					goto IL_0c2e;
				}
				// not recovered: Unmanaged memory load: [3CE3DC8]
				object obj55 = 0;
				// not recovered: Unmanaged memory load: [v53 @ X20_v2 (PlayEveryWare.EpicOnlineServices.EOSService)+30]
				System.__Canon _Canon4 = ((ConcurrentDictionary<System.__Canon, System.__Canon>)0).AddOrUpdate((System.__Canon)(object)_003CproductUserId_003E5__2, (System.__Canon)(object)list2, func);
				func3 = func;
				_Canon2 = (System.__Canon)(object)list2;
			}
			// not recovered: Unmanaged memory load: [3CE2048]
			object obj56 = 0;
			list = new List<System.__Canon>();
			// not recovered: Unmanaged memory load: [3CE2040]
			object obj57 = 0;
			_Canon = (System.__Canon)obj57;
			// not recovered: Unmanaged memory load: [v53 @ X20_v2 (PlayEveryWare.EpicOnlineServices.EOSService)+30]
			if ((nint)0 == 0)
			{
				goto IL_0bc9;
			}
			// not recovered: Unmanaged memory load: [3CE3EC8]
			object obj58 = 0;
			_Canon = (System.__Canon)obj58;
			// not recovered: Unmanaged memory load: [v53 @ X20_v2 (PlayEveryWare.EpicOnlineServices.EOSService)+30]
			ICollection<System.__Canon> keys = ((ConcurrentDictionary<System.__Canon, System.__Canon>)0).Keys;
			if (keys == null)
			{
				goto IL_0bd7;
			}
			nint num3 = (nint)keys;
			// not recovered: Unmanaged memory load: [3CD89B0]
			object obj59 = 0;
			// not recovered: Unmanaged memory load: [v971 @ X8_v14 (Il2CppClass<System.Collections.Generic.ICollection`1<System.__Canon>>)+126]
			object obj60 = 0;
			// not recovered: Unmanaged memory load: [v971 @ X8_v14 (Il2CppClass<System.Collections.Generic.ICollection`1<System.__Canon>>)+126]
			if ((nint)0 == 0)
			{
				goto IL_03e9;
			}
			// not recovered: Unmanaged memory load: [v971 @ X8_v14 (Il2CppClass<System.Collections.Generic.ICollection`1<System.__Canon>>)+90]
			object obj61 = (nint)0 + (nint)8;
			bool flag18 = flag;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1028 @ X10_v37-8]
				if (0 == (nint)obj59)
				{
					break;
				}
				obj60--;
				obj61 += 16;
				flag = (nint)obj60 != 1;
				flag18 = flag;
				if (flag)
				{
					continue;
				}
				goto IL_03e9;
			}
			object obj62 = num3 + obj61;
			object obj63 = obj62 + 304;
			flag = flag18;
			goto IL_0e4a;
			IL_08f7:
			throw new NullReferenceException();
			IL_0b9f:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_0bad;
			IL_0c3c:
			NullReferenceException ex8 = new NullReferenceException();
			bool flag19 = (nint)productUserId != 1;
			NullReferenceException ex9 = ex8;
			if (!flag19)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj64 = 0;
				object obj66 = default;
				object obj65 = obj66;
				// not recovered: Method not found @1834088
				object obj68 = default;
				object obj67 = obj68 & 1;
				if (obj67 != null)
				{
					object obj69 = 0;
					object obj71 = default;
					object obj70 = (object)(&obj71);
					object obj72 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					object obj73 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj73 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Method not found @18338E0
					AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Unmanaged memory load: [v980 @ X20_v5+v704 @ X22_v13*8]
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj74 = obj66;
				productUserId = (ProductUserId)(61775872 + 568);
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				NullReferenceException ex10 = default;
				ex9 = ex10;
				_Canon2 = null;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0c0a:
			NullReferenceException ex11 = new NullReferenceException();
			NullReferenceException ex12 = new NullReferenceException();
			nint num4 = default;
			productUserId = (ProductUserId)num4;
			goto IL_0c2e;
			IL_0c2e:
			NullReferenceException ex13 = new NullReferenceException();
			goto IL_0c3c;
			IL_0be5:
			OutOfMemoryException ex14 = new OutOfMemoryException();
			num4 = (nint)_Canon;
			// not recovered: Method not found @186C100
			goto IL_0c0a;
			IL_03e9:
			// not recovered: Method not found @186D9C8
			_Canon2 = null;
			goto IL_0e4a;
			IL_0bd7:
			NullReferenceException ex15 = new NullReferenceException();
			goto IL_0be5;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600029E")]
		[Address(RVA = "0x1C26A40", Offset = "0x1C22A40", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000062")]
	private struct _003COnLoggedIn_003Ed__9 : IAsyncStateMachine
	{
		[Token(Token = "0x40001B7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40001B8")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40001B9")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x40001BA")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x600029F")]
		[Address(RVA = "0x1C26AA8", Offset = "0x1C22AA8", Length = "0x1B0")]
		private unsafe void MoveNext()
		{
			TaskAwaiter awaiter2 = default;
			if (_003C_003E1__state != 0)
			{
				nint num = default;
				if (_003C_003E4__this != null)
				{
					Task task = _003C_003E4__this.RefreshAsync();
					bool flag = task == null;
					num = unchecked((nint)null);
					if (!flag)
					{
						TaskAwaiter awaiter = task.GetAwaiter();
						bool isCompleted = awaiter2.IsCompleted;
						bool flag2 = !isCompleted;
						object obj = !flag2;
						if (obj == null)
						{
							_003C_003E1__state = 0;
							object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
							obj2 = awaiter2;
							// not recovered: Method not found @1833880
							AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_0294;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
				}
				NullReferenceException ex2 = new NullReferenceException();
				bool flag3 = num != 1;
				NullReferenceException ex3 = ex2;
				if (!flag3)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Unmanaged memory load: [3CD4FE8]
					object obj3 = 0;
					object obj5 = default;
					object obj4 = obj5;
					// not recovered: Method not found @1834088
					object obj7 = default;
					object obj6 = obj7 & 1;
					if (obj6 != null)
					{
						object obj8 = 0;
						object obj10 = default;
						object obj9 = (object)(&obj10);
						object obj11 = 0;
						// not recovered: Method not found @3AE3D80
						_003C_003E1__state = -2;
						AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						// not recovered: Unmanaged memory load: [v125 @ X20_v8+v102 @ X21_v3*8]
						((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->SetException((Exception)0);
						return;
					}
					// not recovered: Method not found @3AE3E10
					object obj12 = obj5;
					num = 61776440;
					// not recovered: Method not found @3AE3E20
					// not recovered: Method not found @3AE3D80
					NullReferenceException ex4 = default;
					ex3 = ex4;
				}
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			_003C_003Eu__1 = (TaskAwaiter)0;
			_003C_003E1__state = -1;
			awaiter2 = _003C_003Eu__1;
			goto IL_0294;
			IL_0294:
			awaiter2.GetResult();
			_003C_003E1__state = -2;
			AsyncVoidMethodBuilder asyncVoidMethodBuilder3 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder3)->SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002A0")]
		[Address(RVA = "0x1C26C58", Offset = "0x1C22C58", Length = "0xC")]
		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000063")]
	private struct _003CRefreshPlayerAchievementsAsync_003Ed__12 : IAsyncStateMachine
	{
		[Token(Token = "0x40001BB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40001BC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40001BD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x40001BE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private _003C_003Ec__DisplayClass12_0 _003C_003E8__1;

		[Token(Token = "0x40001BF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public ProductUserId productUserId;

		[Token(Token = "0x40001C0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<(Result ResultCode, List<PlayerAchievement> Value)> _003C_003Eu__1;

		[Token(Token = "0x60002A1")]
		[Address(RVA = "0x1C26C64", Offset = "0x1C22C64", Length = "0x3D0")]
		private unsafe void MoveNext()
		{
			EOSService eOSService = _003C_003E4__this;
			TaskAwaiter<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon)> taskAwaiter;
			object obj4;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CE3F08]
				object obj = 0;
				object obj2 = new object();
				object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
				obj3 = obj2;
				// not recovered: Method not found @1833880
				bool flag = obj3 == null;
				obj4 = obj2;
				if (flag)
				{
					goto IL_03c3;
				}
				object obj5 = obj3 + 16;
				obj5 = _003C_003E4__this;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE3EF0]
				object obj6 = 0;
				object obj7 = default;
				Func<System.__Canon, System.__Canon> func = new Func<System.__Canon, System.__Canon>(obj3, (IntPtr)obj7);
				// not recovered: Unmanaged memory load: [3CE3F00]
				obj7 = 0;
				nint num = (nint)obj7;
				bool flag2 = _003C_003E4__this == null;
				object obj8 = 0;
				obj4 = obj3;
				if (flag2)
				{
					goto IL_03d1;
				}
				// not recovered: Unmanaged memory load: [3CE3EE8]
				object obj9 = 0;
				num = (nint)obj9;
				Task<(Result, System.__Canon)> task = _003C_003E4__this.ExecuteWithAuthRetryAsync((Func<ProductUserId, Task<(Result ResultCode, System.__Canon Value)>>)(object)func);
				bool flag3 = task == null;
				obj8 = 0;
				obj4 = func;
				if (flag3)
				{
					goto IL_03df;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj11 = default;
				object obj10 = obj11 & 1;
				bool flag4 = obj10 == null;
				object obj12 = !flag4;
				TaskAwaiter<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon)> awaiter = default;
				taskAwaiter = awaiter;
				obj8 = 0;
				if (obj12 == null)
				{
					_003C_003E1__state = 0;
					object obj13 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
					obj13 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<(Result ResultCode, List<PlayerAchievement> Value)>)0;
				_003C_003E1__state = -1;
				taskAwaiter = (TaskAwaiter<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon)>)_003C_003Eu__1;
			}
			(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon) result = taskAwaiter.GetResult();
			object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			if (obj14 != null)
			{
				object obj15 = obj14 + 24;
				obj15 = 0;
				// not recovered: Method not found @1833880
				if (_003C_003E4__this != null)
				{
					object obj16 = _003C_003E8__1;
					if (_003C_003E8__1 == null)
					{
						goto IL_03a2;
					}
					// not recovered: Unmanaged memory load: [3CE3DD0]
					object obj17 = 0;
					object obj18 = default;
					Func<System.__Canon, System.__Canon, System.__Canon> updateValueFactory = new Func<System.__Canon, System.__Canon, System.__Canon>(_003C_003E8__1, (IntPtr)obj18);
					// not recovered: Unmanaged memory load: [3CE3EF8]
					obj18 = 0;
					nint num = (nint)obj18;
					// not recovered: Unmanaged memory load: [v50 @ X20_v2 (PlayEveryWare.EpicOnlineServices.EOSService)+30]
					bool flag5 = (nint)0 == 0;
					object obj8 = 0;
					obj4 = _003C_003E8__1;
					if (!flag5)
					{
						// not recovered: Unmanaged memory load: [3CE3DC8]
						object obj19 = 0;
						// not recovered: Unmanaged memory load: [v50 @ X20_v2 (PlayEveryWare.EpicOnlineServices.EOSService)+30]
						nint num2 = 0;
						ProductUserId key = productUserId;
						// not recovered: Unmanaged memory load: [v174 @ X25_v3 (System.Object)+18]
						System.__Canon _Canon = ((ConcurrentDictionary<System.__Canon, System.__Canon>)num2).AddOrUpdate((System.__Canon)(object)key, (System.__Canon)0, updateValueFactory);
						_003C_003E1__state = -2;
						_003C_003E8__1 = null;
						// not recovered: Method not found @1833880
						AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->SetResult();
						return;
					}
					goto IL_03b5;
				}
			}
			else
			{
				NullReferenceException ex = new NullReferenceException();
			}
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_03a2;
			IL_03c3:
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_03d1;
			IL_03d1:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_03df;
			IL_03b5:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_03c3;
			IL_03df:
			NullReferenceException ex6 = new NullReferenceException();
			bool flag6 = (nint)obj4 != 1;
			NullReferenceException ex7 = ex6;
			if (!flag6)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj20 = 0;
				object obj22 = default;
				object obj21 = obj22;
				// not recovered: Method not found @1834088
				object obj24 = default;
				object obj23 = obj24 & 1;
				if (obj23 != null)
				{
					object obj25 = 0;
					object obj27 = default;
					object obj26 = (object)(&obj27);
					object obj28 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					object obj29 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj29 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Method not found @18338E0
					AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Unmanaged memory load: [v292 @ X20_v10+v294 @ X22_v5*8]
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj30 = obj22;
				obj4 = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				nint num = 0;
				NullReferenceException ex8 = default;
				ex7 = ex8;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_03a2:
			NullReferenceException ex9 = new NullReferenceException();
			obj4 = null;
			goto IL_03b5;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002A2")]
		[Address(RVA = "0x1C27034", Offset = "0x1C23034", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000064")]
	private struct _003CUnlockAchievementAsync_003Ed__24 : IAsyncStateMachine
	{
		[Token(Token = "0x40001C1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40001C2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<PlayerAchievement> _003C_003Et__builder;

		[Token(Token = "0x40001C3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public AchievementsService _003C_003E4__this;

		[Token(Token = "0x40001C4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string achievementId;

		[Token(Token = "0x40001C5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<(Result ResultCode, PlayerAchievement Value)> _003C_003Eu__1;

		[Token(Token = "0x60002A3")]
		[Address(RVA = "0x1C2709C", Offset = "0x1C2309C", Length = "0x7AC")]
		private unsafe void MoveNext()
		{
			bool flag = _003C_003E1__state == 0;
			object obj = 0;
			object obj3 = default;
			object obj2 = obj3;
			Utf8String utf8String;
			NullReferenceException ex3 = default;
			object obj23 = default;
			TaskAwaiter<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)> taskAwaiter;
			PlayerAchievement playerAchievement;
			ref _003CUnlockAchievementAsync_003Ed__24 reference;
			object obj7;
			ref _003CUnlockAchievementAsync_003Ed__24 reference2 = default;
			ArgumentNullException ex2 = default;
			ArgumentNullException ex;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [3CE3F38]
				object obj4 = 0;
				AchievementsService achievementsService = _003C_003E4__this;
				object obj5 = new object();
				bool flag2 = obj5 == null;
				obj = 0;
				ex = null;
				object obj6 = obj3;
				ex2 = (ArgumentNullException)obj5;
				obj7 = obj3;
				if (flag2)
				{
					goto IL_08b3;
				}
				utf8String = (Utf8String)(object)_003C_003E4__this;
				object obj8 = obj5 + 16;
				obj8 = _003C_003E4__this;
				// not recovered: Method not found @1833880
				object obj9 = obj5 + 24;
				obj9 = 0;
				_ = 0;
				_ = 0;
				_ = 0;
				_ = 0;
				_ = 0;
				bool flag3 = _003C_003E4__this == null;
				obj = 0;
				ex = (ArgumentNullException)(object)_003C_003E4__this;
				obj6 = obj3;
				obj7 = obj3;
				if (flag3)
				{
					goto IL_08f0;
				}
				IList<DefinitionV2> achievements = achievementsService._achievements;
				bool flag4 = achievementsService._achievements == null;
				ex2 = (ArgumentNullException)(object)ex3;
				obj2 = obj3;
				if (flag4)
				{
					goto IL_03ac;
				}
				// not recovered: Unmanaged memory load: [3CE3C90]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [3CE3D18]
				object obj11 = 0;
				reference = ref reference2;
				object obj12 = 0;
				obj7 = 0;
				Utf8String utf8String3 = default;
				Utf8String utf8String4 = default;
				while (true)
				{
					nint num = (nint)achievements;
					// not recovered: Unmanaged memory load: [v755 @ X8_v55 (Il2CppClass<System.Collections.Generic.IList`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
					object obj13 = 0;
					// not recovered: Unmanaged memory load: [v755 @ X8_v55 (Il2CppClass<System.Collections.Generic.IList`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
					if ((nint)0 == 0)
					{
						goto IL_01f1;
					}
					// not recovered: Unmanaged memory load: [v755 @ X8_v55 (Il2CppClass<System.Collections.Generic.IList`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+90]
					object obj14 = (nint)0 + (nint)8;
					object obj15;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v894 @ X10_v23-8]
						if (0 == (nint)obj10)
						{
							break;
						}
						obj13--;
						obj15 = obj14 + 16;
						bool flag5 = (nint)obj13 != 1;
						obj14 = obj15;
						if (flag5)
						{
							continue;
						}
						goto IL_01f1;
					}
					object obj16 = num + obj14;
					object obj17 = obj16 + 304;
					obj15 = obj14;
					goto IL_0c50;
					IL_0c50:
					// not recovered: Unmanaged memory load: [v966 @ X0_v95+8]
					ex = (ArgumentNullException)0;
					// not recovered: Indirect call: [v966 @ X0_v95] (should have been resolved before IL gen)
					bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) >= System.Runtime.CompilerServices.Unsafe.As<ArgumentNullException, UIntPtr>(ref ex2);
					obj = 0;
					if (flag6)
					{
						break;
					}
					IList<DefinitionV2> achievements2 = achievementsService._achievements;
					if (achievementsService._achievements == null)
					{
						goto IL_0745;
					}
					nint num2 = (nint)achievements2;
					// not recovered: Unmanaged memory load: [v1005 @ X8_v72 (Il2CppClass<System.Collections.Generic.IList`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
					object obj18 = 0;
					// not recovered: Unmanaged memory load: [v1005 @ X8_v72 (Il2CppClass<System.Collections.Generic.IList`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
					if ((nint)0 == 0)
					{
						goto IL_02f8;
					}
					// not recovered: Unmanaged memory load: [v1005 @ X8_v72 (Il2CppClass<System.Collections.Generic.IList`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+90]
					object obj19 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v1069 @ X10_v18-8]
						if (0 == (nint)obj11)
						{
							break;
						}
						obj18--;
						obj15 = obj19 + 16;
						bool flag7 = (nint)obj18 != 1;
						obj19 = obj15;
						if (flag7)
						{
							continue;
						}
						goto IL_02f8;
					}
					object obj20 = num2 + obj19;
					object obj21 = obj20 + 304;
					obj15 = obj19;
					goto IL_0cb6;
					IL_0cb6:
					// not recovered: Indirect call: [v1093 @ X0_v114] (should have been resolved before IL gen)
					object obj22 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj23, 8));
					// not recovered: Method not found @3AE3D60
					bool flag8 = obj12 == null;
					object obj24 = !flag8;
					if (obj24 == null)
					{
						obj12 = 1;
					}
					Utf8String utf8String2 = achievementId;
					bool flag9 = utf8String3 == utf8String2;
					bool flag10 = !flag9;
					object obj25 = !flag10;
					if (obj25 == null)
					{
						achievements = achievementsService._achievements;
						obj2 = obj7 + 1;
						bool flag11 = achievementsService._achievements == null;
						object obj26 = !flag11;
						reference2 = ref *(_003CUnlockAchievementAsync_003Ed__24*)null;
						utf8String = utf8String2;
						ex2 = (ArgumentNullException)flag9;
						reference = ref *(_003CUnlockAchievementAsync_003Ed__24*)null;
						obj7 = obj2;
						if (obj26 != null)
						{
							continue;
						}
						goto IL_03ac;
					}
					object obj27 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref utf8String4, 8));
					// not recovered: Method not found @3AE3D60
					DefinitionV2? definitionV = (DefinitionV2)(&utf8String4);
					// not recovered: Method not found @3AE3D60
					object obj28 = obj5 + 32;
					// not recovered: Method not found @1833880
					reference = ref *(_003CUnlockAchievementAsync_003Ed__24*)88;
					obj = 0;
					ex = null;
					break;
					IL_02f8:
					// not recovered: Method not found @186D9C8
					goto IL_0cb6;
					IL_01f1:
					// not recovered: Method not found @186D9C8
					reference = ref *(_003CUnlockAchievementAsync_003Ed__24*)null;
					goto IL_0c50;
				}
				bool flag12 = obj9 == null;
				reference2 = ref reference;
				obj6 = obj3;
				ArgumentNullException ex4 = default;
				if (!flag12)
				{
					// not recovered: Unmanaged memory load: [3CE3F28]
					object obj29 = 0;
					object obj30 = default;
					Func<System.__Canon, System.__Canon> func = new Func<System.__Canon, System.__Canon>(obj5, (IntPtr)obj30);
					// not recovered: Unmanaged memory load: [3CE3F30]
					obj30 = 0;
					// not recovered: Unmanaged memory load: [3CE3F20]
					object obj31 = 0;
					reference2 = ref *(_003CUnlockAchievementAsync_003Ed__24*)obj31;
					// not recovered: Method not found @1E655DC
					bool flag13 = ex4 == null;
					object obj32 = 0;
					ex = (ArgumentNullException)(object)func;
					obj6 = obj3;
					obj7 = obj3;
					if (!flag13)
					{
						// not recovered: Method not found @23A211C
						// not recovered: Method not found @2380FC0
						object obj34 = default;
						object obj33 = obj34 & 1;
						bool flag14 = obj33 == null;
						obj32 = 0;
						TaskAwaiter<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)> awaiter = default;
						taskAwaiter = awaiter;
						obj2 = obj3;
						if (!flag14)
						{
							goto IL_05b2;
						}
						_003C_003E1__state = 0;
						object obj35 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
						obj35 = awaiter;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE3F10]
						object obj36 = 0;
						obj32 = obj36;
						AsyncTaskMethodBuilder<PlayerAchievement> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<PlayerAchievement>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncTaskMethodBuilder<PlayerAchievement>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
						reference2 = ref this;
						playerAchievement = (PlayerAchievement)(&awaiter);
						ex2 = (ArgumentNullException)asyncTaskMethodBuilder;
						obj2 = obj3;
						goto IL_070d;
					}
				}
				else
				{
					// not recovered: Method not found @18338E0
					string text = default;
					string message = text + achievementId;
					// not recovered: Method not found @18338E0
					ArgumentException ex5 = new ArgumentException(message);
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v567 @ stack_-288_v2+28]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
					bool flag15 = num3 != 0;
					reference2 = ref *(_003CUnlockAchievementAsync_003Ed__24*)null;
					ex = ex2;
					if (flag15)
					{
						goto IL_0be1;
					}
					ex4 = new ArgumentNullException();
					reference2 = ref *(_003CUnlockAchievementAsync_003Ed__24*)null;
					ex = ex2;
				}
				// not recovered: Unmanaged memory load: [v608 @ X23_v3+28]
				nint num4 = 0;
				// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
				bool flag16 = num4 != 0;
				ex2 = ex4;
				if (!flag16)
				{
					NullReferenceException ex6 = new NullReferenceException();
					bool flag17 = (nint)ex != 1;
					ex2 = (ArgumentNullException)(object)ex6;
					NullReferenceException ex7 = ex6;
					if (!flag17)
					{
						// not recovered: Method not found @3AE3D70
						// not recovered: Unmanaged memory load: [3CD4FE8]
						object obj37 = 0;
						object obj39 = default;
						object obj38 = obj39;
						ex = (ArgumentNullException)obj38;
						// not recovered: Method not found @1834088
						object obj41 = default;
						object obj40 = obj41 & 1;
						if (obj40 != null)
						{
							object obj42 = 0;
							object obj44 = default;
							object obj43 = (object)(&obj44);
							object obj45 = 0;
							// not recovered: Method not found @3AE3D80
							_003C_003E1__state = -2;
							AsyncTaskMethodBuilder<PlayerAchievement> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<PlayerAchievement>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							// not recovered: Method not found @18338E0
							// not recovered: Method not found @18338E0
							// not recovered: Unmanaged memory load: [v1201 @ X20_v8+v931 @ X22_v3*8]
							((AsyncTaskMethodBuilder<PlayerAchievement>*)asyncTaskMethodBuilder2)->SetException((Exception)0);
							ref _003CUnlockAchievementAsync_003Ed__24 reference3 = default;
							reference2 = ref reference3;
							// not recovered: Unmanaged memory load: [v1201 @ X20_v8+v931 @ X22_v3*8]
							playerAchievement = (PlayerAchievement)0;
							ex2 = (ArgumentNullException)asyncTaskMethodBuilder2;
							obj2 = obj6;
							goto IL_070d;
						}
						// not recovered: Method not found @3AE3E10
						ex2 = (ArgumentNullException)obj39;
						// not recovered: Unmanaged memory load: [v567 @ stack_-288_v2+28]
						nint num5 = 0;
						// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
						if (num5 != 0)
						{
							goto IL_0be1;
						}
						ex = (ArgumentNullException)(61775872 + 568);
						// not recovered: Method not found @3AE3E20
						// not recovered: Method not found @3AE3D80
						reference2 = ref *(_003CUnlockAchievementAsync_003Ed__24*)null;
						NullReferenceException ex8 = default;
						ex7 = ex8;
					}
					// not recovered: Unmanaged memory load: [v567 @ stack_-288_v2+28]
					nint num6 = 0;
					// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
					if (num6 == 0)
					{
						// not recovered: Method not found @1924FDC
					}
				}
				goto IL_0be1;
			}
			_003C_003Eu__1 = (TaskAwaiter<(Result ResultCode, PlayerAchievement Value)>)0;
			_003C_003E1__state = -1;
			taskAwaiter = (TaskAwaiter<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>)_003C_003Eu__1;
			goto IL_05b2;
			IL_070d:
			// not recovered: Unmanaged memory load: [v609 @ X23_v9+28]
			nint num7 = 0;
			// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
			bool flag18 = num7 != 0;
			ex = (ArgumentNullException)playerAchievement;
			if (!flag18)
			{
				return;
			}
			goto IL_0be1;
			IL_08b3:
			// not recovered: Unmanaged memory load: [v608 @ X23_v3+28]
			nint num8 = 0;
			// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
			if (num8 == 0)
			{
				ex3 = new NullReferenceException();
				goto IL_08f0;
			}
			goto IL_0be1;
			IL_0be1:
			// not recovered: Method not found @3AE3E30
			// not recovered: Method not found @15D4904
			return;
			IL_05b2:
			(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement) result = taskAwaiter.GetResult();
			object obj46 = (nint)(&obj23) | (nint)4;
			// not recovered: Method not found @3AE3D60
			bool flag19 = obj23 == null;
			object obj47 = !flag19;
			reference = ref *(_003CUnlockAchievementAsync_003Ed__24*)84;
			if (obj47 == null)
			{
				object obj49 = default;
				object obj48 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj49, 4));
				// not recovered: Unmanaged memory load: [3CE3F18]
				object obj50 = 0;
				// not recovered: Method not found @3AE3D60
				_003C_003E1__state = -2;
				AsyncTaskMethodBuilder<PlayerAchievement> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<PlayerAchievement>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				// not recovered: Method not found @3AE3D60
				reference2 = ref *(_003CUnlockAchievementAsync_003Ed__24*)obj50;
				object obj51 = default;
				((AsyncTaskMethodBuilder<PlayerAchievement>*)asyncTaskMethodBuilder3)->SetResult((PlayerAchievement)(&obj51));
				playerAchievement = (PlayerAchievement)(&obj51);
				ex2 = (ArgumentNullException)asyncTaskMethodBuilder3;
				goto IL_070d;
			}
			// not recovered: Unmanaged memory load: [3CE3CD0]
			object obj52 = 0;
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj52);
			// not recovered: Method not found @18338E0
			// not recovered: Method not found @1833988
			object value = default;
			string name = Enum.GetName(typeFromHandle, value);
			// not recovered: Method not found @18338E0
			string text2 = default;
			string message2 = text2 + name;
			// not recovered: Unmanaged memory load: [3CD4FE8]
			object obj53 = 0;
			Exception ex9 = new Exception(message2);
			// not recovered: Method not found @18338E0
			// not recovered: Unmanaged memory load: [v609 @ X23_v9+28]
			nint num9 = 0;
			// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
			bool flag20 = num9 != 0;
			reference2 = ref *(_003CUnlockAchievementAsync_003Ed__24*)null;
			ex = ex2;
			if (!flag20)
			{
				ArgumentNullException ex10 = new ArgumentNullException();
				reference2 = ref *(_003CUnlockAchievementAsync_003Ed__24*)null;
				ex = ex2;
				object obj6 = obj2;
				ex2 = ex10;
				obj7 = obj2;
				goto IL_08b3;
			}
			goto IL_0be1;
			IL_0745:
			// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
			nint num10 = 0;
			// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
			bool flag21 = num10 != 0;
			reference2 = ref reference;
			obj = 0;
			if (!flag21)
			{
				obj = 0;
				obj2 = obj7;
				throw new NullReferenceException();
			}
			goto IL_0be1;
			IL_08f0:
			// not recovered: Unmanaged memory load: [v567 @ stack_-288_v2+28]
			nint num11 = 0;
			// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
			bool flag22 = num11 != 0;
			ex2 = (ArgumentNullException)(object)ex3;
			if (!flag22)
			{
				throw new NullReferenceException();
			}
			goto IL_0be1;
			IL_03ac:
			// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
			nint num12 = 0;
			// not recovered: Unmanaged memory load: [v25 @ SYSREG+28]
			bool flag23 = num12 != 0;
			obj = 0;
			ex = (ArgumentNullException)(object)utf8String;
			if (!flag23)
			{
				obj = 0;
				throw new NullReferenceException();
			}
			goto IL_0be1;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002A4")]
		[Address(RVA = "0x1C27848", Offset = "0x1C23848", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @22DEB70
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Token(Token = "0x4000175")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
	private ConcurrentDictionary<string, byte[]> _downloadCache;

	[Token(Token = "0x4000176")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
	private IList<DefinitionV2> _achievements;

	[Token(Token = "0x4000177")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
	private ConcurrentDictionary<ProductUserId, List<PlayerAchievement>> _playerAchievements;

	[Token(Token = "0x4000178")]
	private static readonly Lazy<AchievementsService> s_LazyInstance;

	[Token(Token = "0x17000011")]
	public static AchievementsService Instance
	{
		[Token(Token = "0x6000255")]
		[Address(RVA = "0x1C221AC", Offset = "0x1C1E1AC", Length = "0x78")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE2018]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [3CE3C48]
				object obj4 = 0;
				// not recovered: Method not found @2A00CDC
				AchievementsService result = default;
				return result;
			}
			return (AchievementsService)(object)new NullReferenceException();
		}
	}

	[Token(Token = "0x6000256")]
	[Address(RVA = "0x1C22224", Offset = "0x1C1E224", Length = "0x134")]
	private AchievementsService()
	{
		// not recovered: Unmanaged memory load: [3CE3C50]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE3C60]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE3C70]
		object obj3 = 0;
		ConcurrentDictionary<System.__Canon, System.__Canon> concurrentDictionary = new ConcurrentDictionary<System.__Canon, System.__Canon>();
		object obj4 = this + 32;
		obj4 = concurrentDictionary;
		// not recovered: Method not found @1833880
		List<DefinitionV2> list = new List<DefinitionV2>();
		object obj5 = this + 40;
		obj5 = list;
		// not recovered: Method not found @1833880
		ConcurrentDictionary<System.__Canon, System.__Canon> concurrentDictionary2 = new ConcurrentDictionary<System.__Canon, System.__Canon>();
		object obj6 = this + 48;
		obj6 = concurrentDictionary2;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Conditional("ENABLE_DEBUG_ACHIEVEMENTS_SERVICE")]
	[Token(Token = "0x6000257")]
	[Address(RVA = "0x1C22358", Offset = "0x1C1E358", Length = "0x58")]
	private static void Log(string toPrint)
	{
		Debug.Log(toPrint);
	}

	[Token(Token = "0x6000258")]
	[Address(RVA = "0x1C223B0", Offset = "0x1C1E3B0", Length = "0x7C")]
	private static string ProductUserIdToString(ProductUserId productUserId)
	{
		if ((object)productUserId != null)
		{
			Result result = productUserId.ToString(out var outBuffer);
			return outBuffer;
		}
		return (string)(object)new NullReferenceException();
	}

	[AsyncStateMachine(typeof(_003COnLoggedIn_003Ed__9))]
	[Token(Token = "0x6000259")]
	[Address(RVA = "0x1C2242C", Offset = "0x1C1E42C", Length = "0x80")]
	protected unsafe override void OnLoggedIn(AuthenticationListener.LoginChangeKind changeType)
	{
		AsyncVoidMethodBuilder asyncVoidMethodBuilder = AsyncVoidMethodBuilder.Create();
		_003COnLoggedIn_003Ed__9 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->Start(ref stateMachine);
	}

	[Token(Token = "0x600025A")]
	[Address(RVA = "0x1C224AC", Offset = "0x1C1E4AC", Length = "0xF8")]
	protected override void Reset()
	{
		((ConcurrentDictionary<System.__Canon, System.__Canon>)(object)_downloadCache).Clear();
		IList<DefinitionV2> achievements = _achievements;
		nint num = (nint)achievements;
		// not recovered: Unmanaged memory load: [3CE3C90]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v96 @ X8_v6 (Il2CppClass<System.Collections.Generic.IList`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [v96 @ X8_v6 (Il2CppClass<System.Collections.Generic.IList`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
		if ((nint)0 == 0)
		{
			goto IL_00c4;
		}
		// not recovered: Unmanaged memory load: [v96 @ X8_v6 (Il2CppClass<System.Collections.Generic.IList`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+90]
		object obj3 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v167 @ X10_v8-8]
			if (0 == (nint)obj)
			{
				break;
			}
			obj2--;
			obj3 += 16;
			if ((nint)obj2 != 1)
			{
				continue;
			}
			goto IL_00c4;
		}
		object obj4 = obj3 + 3;
		object obj5 = num + obj4;
		object obj6 = obj5 + 304;
		goto IL_013d;
		IL_00c4:
		// not recovered: Method not found @186D9C8
		goto IL_013d;
		IL_013d:
		// not recovered: Indirect call: [v182 @ X0_v5] (should have been resolved before IL gen)
		((ConcurrentDictionary<System.__Canon, System.__Canon>)(object)_playerAchievements).Clear();
		base.Reset();
	}

	[AsyncStateMachine(typeof(_003CInternalRefreshAsync_003Ed__11))]
	[Token(Token = "0x600025B")]
	[Address(RVA = "0x1C225A4", Offset = "0x1C1E5A4", Length = "0xC4")]
	protected unsafe override Task InternalRefreshAsync()
	{
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
		_003CInternalRefreshAsync_003Ed__11 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->Start(ref stateMachine);
		AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshPlayerAchievementsAsync_003Ed__12))]
	[Token(Token = "0x600025C")]
	[Address(RVA = "0x1C22668", Offset = "0x1C1E668", Length = "0xE0")]
	private unsafe Task RefreshPlayerAchievementsAsync(ProductUserId productUserId)
	{
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
		_003CRefreshPlayerAchievementsAsync_003Ed__12 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 48));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->Start(ref stateMachine);
		AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->Task;
	}

	[Token(Token = "0x600025D")]
	[Address(RVA = "0x1C22748", Offset = "0x1C1E748", Length = "0xA8")]
	private static AchievementsInterface GetEOSAchievementInterface()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		if (instance != null)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v69 @ X0_v10+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v53 @ X8_v8+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v53 @ X8_v8+38]
				return ((PlatformInterface)0).GetAchievementsInterface();
			}
		}
		return (AchievementsInterface)(object)new NullReferenceException();
	}

	[Token(Token = "0x600025E")]
	[Address(RVA = "0x1C227F0", Offset = "0x1C1E7F0", Length = "0x1A0")]
	private Task<List<DefinitionV2>> QueryAchievementsAsync(ProductUserId productUserId)
	{
		// not recovered: Unmanaged memory load: [3CE3C98]
		object obj = 0;
		_003C_003Ec__DisplayClass14_0 obj2 = new _003C_003Ec__DisplayClass14_0();
		if (obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3CE3CB0]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE3CA0]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CE3CB8]
			object obj5 = 0;
			object obj6 = obj2 + 24;
			obj6 = this;
			// not recovered: Method not found @1833880
			// not recovered: Method not found @1833880
			TaskCompletionSource<System.__Canon> taskCompletionSource = new TaskCompletionSource<System.__Canon>();
			object obj7 = obj2 + 16;
			obj7 = taskCompletionSource;
			// not recovered: Method not found @1833880
			AchievementsInterface eOSAchievementInterface = GetEOSAchievementInterface();
			OnQueryDefinitionsCompleteCallback completionDelegate = new OnQueryDefinitionsCompleteCallback(obj2, (IntPtr)obj5);
			if ((object)eOSAchievementInterface != null)
			{
				QueryDefinitionsOptions options = default;
				eOSAchievementInterface.QueryDefinitions(ref options, null, completionDelegate);
				object obj8 = obj7;
				if (obj7 != null)
				{
					// not recovered: Unmanaged memory load: [v120 @ X8_v7+10]
					return (Task<List<DefinitionV2>>)0;
				}
			}
		}
		return (Task<List<DefinitionV2>>)(object)new NullReferenceException();
	}

	[Token(Token = "0x600025F")]
	[Address(RVA = "0x1C22990", Offset = "0x1C1E990", Length = "0x2E8")]
	private unsafe List<DefinitionV2> GetCachedAchievements()
	{
		// not recovered: Unmanaged memory load: [3CE3C60]
		object obj = 0;
		uint achievementsCount = GetAchievementsCount();
		List<DefinitionV2> list = new List<DefinitionV2>();
		if (achievementsCount != 0)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CE3CC8]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE3CD0]
			object obj4 = 0;
			object obj5 = 0;
			object obj6 = 0;
			object obj7 = 0;
			CopyAchievementDefinitionV2ByIndexOptions copyAchievementDefinitionV2ByIndexOptions = (CopyAchievementDefinitionV2ByIndexOptions)0;
			CopyAchievementDefinitionV2ByIndexOptions options = default;
			object value = default;
			Result result2 = default;
			DefinitionV2? definitionV = default;
			do
			{
				AchievementsInterface eOSAchievementInterface = GetEOSAchievementInterface();
				if ((object)eOSAchievementInterface != null)
				{
					Result result = eOSAchievementInterface.CopyAchievementDefinitionV2ByIndex(ref options, out var outDefinition);
					if (result != Result.Success)
					{
						bool flag = obj5 == null;
						object obj8 = !flag;
						if (obj8 == null)
						{
							obj5 = 1;
						}
						Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj4);
						// not recovered: Method not found @1833988
						bool flag2 = obj6 == null;
						object obj9 = !flag2;
						if (obj9 == null)
						{
							obj6 = 1;
						}
						string name = Enum.GetName(typeFromHandle, value);
						string text = (string)obj3 + name;
						bool flag3 = obj7 == null;
						object obj10 = !flag3;
						if (obj10 == null)
						{
							obj7 = 1;
						}
						Debug.LogWarning(text);
						result2 = result;
						string text2 = text;
					}
					else if ((DefinitionV2)outDefinition != (DefinitionV2)(object)0)
					{
						DefinitionV2 value2 = definitionV.Value;
						if (list != null)
						{
							// not recovered: Method not found @3AE3D60
							// not recovered: Unmanaged memory load: [v81 @ X0_v6 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.DefinitionV2>)+10]
							object obj11 = 0;
							// not recovered: Unmanaged memory load: [3CE3CC0]
							object obj12 = 0;
							// not recovered: Unmanaged memory load: [v81 @ X0_v6 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.DefinitionV2>)+1C]
							object obj13 = (nint)0 + (nint)1;
							string text2 = (string)obj12;
							// not recovered: Unmanaged memory load: [v81 @ X0_v6 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.DefinitionV2>)+10]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v81 @ X0_v6 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.DefinitionV2>)+18]
								nint num = 0;
								// not recovered: Unmanaged memory load: [v291 @ X8_v11+18]
								bool flag4 = num < 0;
								object obj14 = !flag4;
								if (obj14 == null)
								{
									// not recovered: Unmanaged memory load: [v81 @ X0_v6 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.DefinitionV2>)+18]
									object obj15 = (nint)0 + (nint)1;
									// not recovered: Unmanaged memory load: [v81 @ X0_v6 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.DefinitionV2>)+18]
									nint num2 = 0;
									// not recovered: Unmanaged memory load: [v291 @ X8_v11+18]
									bool flag5 = num2 < 0;
									object obj16 = !flag5;
									if (obj16 != null)
									{
										goto IL_0339;
									}
									// not recovered: Unmanaged memory load: [v81 @ X0_v6 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.DefinitionV2>)+18]
									object obj17 = (nint)0 * (nint)80;
									// not recovered: Unmanaged memory load: [v81 @ X0_v6 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.DefinitionV2>)+10]
									text2 = (string)(0 + obj17);
									object obj18 = text2 + 32;
									// not recovered: Method not found @3AE3D60
									object obj19 = text2 + 32;
									// not recovered: Method not found @1833880
								}
								else
								{
									// not recovered: Method not found @3AE3D60
									list.AddWithResize((DefinitionV2)(&result2));
								}
								goto IL_0128;
							}
						}
						goto IL_032b;
					}
					goto IL_0128;
				}
				goto IL_032b;
				IL_032b:
				NullReferenceException ex = new NullReferenceException();
				goto IL_0339;
				IL_0128:
				copyAchievementDefinitionV2ByIndexOptions = (CopyAchievementDefinitionV2ByIndexOptions)(copyAchievementDefinitionV2ByIndexOptions + 1);
				continue;
				IL_0339:
				return (List<DefinitionV2>)(object)new IndexOutOfRangeException();
			}
			while ((object)achievementsCount != (object)copyAchievementDefinitionV2ByIndexOptions);
		}
		return list;
	}

	[Token(Token = "0x6000260")]
	[Address(RVA = "0x1C22CE0", Offset = "0x1C1ECE0", Length = "0x1A8")]
	private unsafe Task<(Result, List<PlayerAchievement>)> QueryPlayerAchievementsAsync(ProductUserId productUserId)
	{
		// not recovered: Unmanaged memory load: [3CE3CD8]
		object obj = 0;
		_003C_003Ec__DisplayClass16_0 obj2 = new _003C_003Ec__DisplayClass16_0();
		if (obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3CE3CF0]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE3CE0]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CE3CF8]
			object obj5 = 0;
			object obj6 = obj2 + 24;
			obj6 = productUserId;
			// not recovered: Method not found @1833880
			object obj8 = default;
			object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj8, 8));
			// not recovered: Method not found @1833880
			// not recovered: Method not found @1833880
			TaskCompletionSource<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon)> taskCompletionSource = new TaskCompletionSource<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon)>();
			object obj9 = obj2 + 16;
			obj9 = taskCompletionSource;
			// not recovered: Method not found @1833880
			AchievementsInterface eOSAchievementInterface = GetEOSAchievementInterface();
			OnQueryPlayerAchievementsCompleteCallback completionDelegate = new OnQueryPlayerAchievementsCompleteCallback(obj2, (IntPtr)obj5);
			if ((object)eOSAchievementInterface != null)
			{
				QueryPlayerAchievementsOptions options = default;
				eOSAchievementInterface.QueryPlayerAchievements(ref options, null, completionDelegate);
				object obj10 = obj9;
				if (obj9 != null)
				{
					// not recovered: Unmanaged memory load: [v114 @ X8_v7+10]
					return (Task<(Result, List<PlayerAchievement>)>)0;
				}
			}
		}
		return (Task<(Result, List<PlayerAchievement>)>)(object)new NullReferenceException();
	}

	[AsyncStateMachine(typeof(_003CGetAchievementUnlockedIconTexture_003Ed__17))]
	[Token(Token = "0x6000261")]
	[Address(RVA = "0x1C22E88", Offset = "0x1C1EE88", Length = "0xF8")]
	public unsafe Task<Texture2D> GetAchievementUnlockedIconTexture(string achievementId)
	{
		// not recovered: Method not found @22DEB64
		_003CGetAchievementUnlockedIconTexture_003Ed__17 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<Texture2D>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[AsyncStateMachine(typeof(_003CGetAchievementLockedIconTexture_003Ed__18))]
	[Token(Token = "0x6000262")]
	[Address(RVA = "0x1C22F80", Offset = "0x1C1EF80", Length = "0xF8")]
	public unsafe Task<Texture2D> GetAchievementLockedIconTexture(string achievementId)
	{
		// not recovered: Method not found @22DEB64
		_003CGetAchievementLockedIconTexture_003Ed__18 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<Texture2D>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[AsyncStateMachine(typeof(_003CGetAchievementIconTexture_003Ed__19))]
	[Token(Token = "0x6000263")]
	[Address(RVA = "0x1C23078", Offset = "0x1C1F078", Length = "0x110")]
	private unsafe Task<Texture2D> GetAchievementIconTexture(string achievementId, Func<DefinitionV2, string> uriSelector)
	{
		// not recovered: Method not found @22DEB64
		_003CGetAchievementIconTexture_003Ed__19 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 48));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<Texture2D>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[IteratorStateMachine(typeof(_003CCachedAchievements_003Ed__20))]
	[Token(Token = "0x6000264")]
	[Address(RVA = "0x1C23188", Offset = "0x1C1F188", Length = "0x74")]
	public IEnumerable<DefinitionV2> CachedAchievements()
	{
		// not recovered: Unmanaged memory load: [3CE3D10]
		object obj = 0;
		_003CCachedAchievements_003Ed__20 obj2 = new _003CCachedAchievements_003Ed__20(-2);
		if (obj2 != null)
		{
			object obj3 = obj2 + 112;
			obj3 = this;
			// not recovered: Method not found @1833880
			return obj2;
		}
		return (IEnumerable<DefinitionV2>)new NullReferenceException();
	}

	[Token(Token = "0x6000265")]
	[Address(RVA = "0x1C231FC", Offset = "0x1C1F1FC", Length = "0xD4")]
	public DefinitionV2 GetAchievementDefinitionAtIndex(int idx)
	{
		IList<DefinitionV2> achievements = _achievements;
		if (_achievements != null)
		{
			nint num = (nint)achievements;
			// not recovered: Unmanaged memory load: [3CE3D18]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v44 @ X8_v2 (Il2CppClass<System.Collections.Generic.IList`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X8_v2 (Il2CppClass<System.Collections.Generic.IList`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+126]
			if ((nint)0 == 0)
			{
				goto IL_00a9;
			}
			// not recovered: Unmanaged memory load: [v44 @ X8_v2 (Il2CppClass<System.Collections.Generic.IList`1<Epic.OnlineServices.Achievements.DefinitionV2>>)+90]
			object obj3 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v99 @ X10_v7-8]
				if (0 == (nint)obj)
				{
					break;
				}
				obj2--;
				obj3 += 16;
				if ((nint)obj2 != 1)
				{
					continue;
				}
				goto IL_00a9;
			}
			object obj4 = num + obj3;
			object obj5 = obj4 + 304;
			goto IL_0133;
		}
		NullReferenceException ex = new NullReferenceException();
		return (DefinitionV2)ex;
		IL_0133:
		// not recovered: Indirect call: [v160 @ X0_v3] (should have been resolved before IL gen)
		// not recovered: Method not found @3AE3D60
		DefinitionV2 result = default;
		return result;
		IL_00a9:
		// not recovered: Method not found @186D9C8
		goto IL_0133;
	}

	[IteratorStateMachine(typeof(_003CCachedPlayerAchievements_003Ed__22))]
	[Token(Token = "0x6000266")]
	[Address(RVA = "0x1C232D0", Offset = "0x1C1F2D0", Length = "0x90")]
	public IEnumerable<PlayerAchievement> CachedPlayerAchievements(ProductUserId productUserId)
	{
		// not recovered: Unmanaged memory load: [3CE3D20]
		object obj = 0;
		_003CCachedPlayerAchievements_003Ed__22 obj2 = new _003CCachedPlayerAchievements_003Ed__22(-2);
		if (obj2 != null)
		{
			object obj3 = obj2 + 112;
			obj3 = this;
			// not recovered: Method not found @1833880
			object obj4 = obj2 + 128;
			obj4 = productUserId;
			// not recovered: Method not found @1833880
			return obj2;
		}
		return (IEnumerable<PlayerAchievement>)new NullReferenceException();
	}

	[Token(Token = "0x6000267")]
	[Address(RVA = "0x1C22C78", Offset = "0x1C1EC78", Length = "0x68")]
	public static uint GetAchievementsCount()
	{
		AchievementsInterface eOSAchievementInterface = GetEOSAchievementInterface();
		GetAchievementDefinitionCountOptions options = default;
		if ((object)eOSAchievementInterface != null)
		{
			return eOSAchievementInterface.GetAchievementDefinitionCount(ref options);
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[AsyncStateMachine(typeof(_003CUnlockAchievementAsync_003Ed__24))]
	[Token(Token = "0x6000268")]
	[Address(RVA = "0x1C23360", Offset = "0x1C1F360", Length = "0xF8")]
	public unsafe Task<PlayerAchievement> UnlockAchievementAsync(string achievementId)
	{
		// not recovered: Method not found @22DEB64
		_003CUnlockAchievementAsync_003Ed__24 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<PlayerAchievement> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<PlayerAchievement>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<PlayerAchievement>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<PlayerAchievement> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<PlayerAchievement>)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder<PlayerAchievement>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x6000269")]
	[Address(RVA = "0x1C23458", Offset = "0x1C1F458", Length = "0x2D0")]
	private unsafe Task<(Result, PlayerAchievement)> DoUnlockAchievementAsync(ProductUserId userId, DefinitionV2 definition)
	{
		// not recovered: Unmanaged memory load: [3CE3D38]
		object obj = 0;
		_003C_003Ec__DisplayClass25_0 obj2 = new _003C_003Ec__DisplayClass25_0();
		UnlockAchievementsOptions unlockAchievementsOptions = default;
		if (obj2 != null)
		{
			object obj3 = obj2 + 24;
			// not recovered: Method not found @3AE3E70
			object obj4 = obj2 + 24;
			// not recovered: Method not found @1833880
			object obj5 = obj2 + 104;
			obj5 = this;
			// not recovered: Method not found @1833880
			object obj6 = obj2 + 112;
			obj6 = userId;
			// not recovered: Method not found @1833880
			bool flag = (Handle)obj6 == null;
			bool flag2 = !flag;
			object obj7 = !flag2;
			if (obj7 != null)
			{
				goto IL_02b9;
			}
			if (obj6 != null)
			{
				if (!((ProductUserId)obj6).IsValid())
				{
					goto IL_02b9;
				}
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE2628]
				object obj8 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				object obj9 = default;
				if (obj9 != null)
				{
					// not recovered: Unmanaged memory load: [v95 @ X0_v34+18]
					if ((nint)0 == 0)
					{
						goto IL_0308;
					}
					object obj10 = obj9 + 32;
					obj10 = obj2.definition;
					// not recovered: Method not found @1833880
					object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref unlockAchievementsOptions, 8));
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE3D50]
					object obj12 = 0;
					object obj13 = null;
					// not recovered: Unmanaged memory load: [3CE3D48]
					object obj14 = 0;
					// not recovered: Method not found @2381188
					object obj15 = obj2 + 16;
					obj15 = obj13;
					// not recovered: Method not found @1833880
					AchievementsInterface eOSAchievementInterface = GetEOSAchievementInterface();
					// not recovered: Unmanaged memory load: [3CE3D40]
					object obj16 = 0;
					object obj17 = default;
					OnUnlockAchievementsCompleteCallback completionDelegate = new OnUnlockAchievementsCompleteCallback(obj2, (IntPtr)obj17);
					// not recovered: Unmanaged memory load: [3CE3D60]
					obj17 = 0;
					if ((object)eOSAchievementInterface != null)
					{
						UnlockAchievementsOptions options = default;
						eOSAchievementInterface.UnlockAchievements(ref options, null, completionDelegate);
						object obj18 = obj15;
						if (obj15 != null)
						{
							// not recovered: Unmanaged memory load: [v111 @ X8_v23+10]
							return (Task<(Result, PlayerAchievement)>)0;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0308;
		IL_02b9:
		(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement) tuple = ((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)3, (PlayerAchievement)(&unlockAchievementsOptions));
		// not recovered: Method not found @3AE3D60
		return (Task<(Result, PlayerAchievement)>)(object)Task.FromResult(((Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement))(&unlockAchievementsOptions));
		IL_0308:
		return (Task<(Result, PlayerAchievement)>)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x600026A")]
	[Address(RVA = "0x1C23728", Offset = "0x1C1F728", Length = "0x228")]
	private unsafe static List<PlayerAchievement> GetCachedPlayerAchievements(ProductUserId productUserId)
	{
		// not recovered: Method not found @1833880
		AchievementsInterface eOSAchievementInterface = GetEOSAchievementInterface();
		List<PlayerAchievement> list;
		if ((object)eOSAchievementInterface != null)
		{
			// not recovered: Unmanaged memory load: [3CE3D78]
			object obj = 0;
			GetPlayerAchievementCountOptions options = default;
			uint playerAchievementCount = eOSAchievementInterface.GetPlayerAchievementCount(ref options);
			object obj3 = default;
			object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 16));
			// not recovered: Method not found @1833880
			// not recovered: Method not found @1833880
			list = new List<PlayerAchievement>();
			if (playerAchievementCount == 0)
			{
				goto IL_02fa;
			}
			// not recovered: Unmanaged memory load: [3CE3D68]
			object obj4 = 0;
			ProductUserId productUserId2 = productUserId;
			object obj5 = 0;
			CopyPlayerAchievementByIndexOptions options2 = default;
			PlayerAchievement? playerAchievement = default;
			object obj15 = default;
			while (true)
			{
				AchievementsInterface eOSAchievementInterface2 = GetEOSAchievementInterface();
				if ((object)eOSAchievementInterface2 == null)
				{
					break;
				}
				Result result = eOSAchievementInterface2.CopyPlayerAchievementByIndex(ref options2, out var outAchievement);
				bool flag = result == Result.Success;
				object obj6 = !flag;
				if (obj6 == null)
				{
					bool flag2 = (PlayerAchievement)outAchievement == (PlayerAchievement)(object)0;
					productUserId2 = (ProductUserId)outAchievement;
					if (!flag2)
					{
						PlayerAchievement value = playerAchievement.Value;
						if (list == null)
						{
							break;
						}
						// not recovered: Method not found @3AE3D60
						// not recovered: Unmanaged memory load: [v229 @ X0_v17 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.PlayerAchievement>)+10]
						productUserId2 = (ProductUserId)0;
						object obj7 = obj4;
						// not recovered: Unmanaged memory load: [v229 @ X0_v17 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.PlayerAchievement>)+1C]
						object obj8 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v229 @ X0_v17 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.PlayerAchievement>)+10]
						if ((nint)0 == 0)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v229 @ X0_v17 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.PlayerAchievement>)+18]
						nint num = 0;
						// not recovered: Unmanaged memory load: [v315 @ X8_v10 (Epic.OnlineServices.ProductUserId)+18]
						bool flag3 = num < 0;
						object obj9 = !flag3;
						if (obj9 == null)
						{
							// not recovered: Unmanaged memory load: [v229 @ X0_v17 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.PlayerAchievement>)+18]
							object obj10 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v229 @ X0_v17 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.PlayerAchievement>)+18]
							nint num2 = 0;
							// not recovered: Unmanaged memory load: [v315 @ X8_v10 (Epic.OnlineServices.ProductUserId)+18]
							bool flag4 = num2 < 0;
							object obj11 = !flag4;
							if (obj11 != null)
							{
								goto IL_030d;
							}
							// not recovered: Unmanaged memory load: [v229 @ X0_v17 (System.Collections.Generic.List`1<Epic.OnlineServices.Achievements.PlayerAchievement>)+18]
							object obj12 = (nint)0 * (nint)80;
							obj7 = (object)productUserId2 + obj12;
							object obj13 = obj7 + 32;
							// not recovered: Method not found @3AE3D60
							object obj14 = obj7 + 32;
							// not recovered: Method not found @1833880
						}
						else
						{
							// not recovered: Method not found @3AE3D60
							// not recovered: Unmanaged memory load: [v305 @ X24_v6+38]
							productUserId2 = (ProductUserId)0;
							list.AddWithResize((PlayerAchievement)(&obj15));
						}
					}
				}
				obj5++;
				if ((int)playerAchievementCount != (nint)obj5)
				{
					continue;
				}
				goto IL_02fa;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_030d;
		IL_02fa:
		return list;
		IL_030d:
		return (List<PlayerAchievement>)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x600026B")]
	[Address(RVA = "0x1C23950", Offset = "0x1C1F950", Length = "0x168")]
	private void GetAndCacheData(string uri, Action<DownloadDataCallback> callback)
	{
		// not recovered: Unmanaged memory load: [3CE3D80]
		object obj = 0;
		_003C_003Ec__DisplayClass28_0 obj2 = new _003C_003Ec__DisplayClass28_0();
		object obj3 = obj2 + 24;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 32;
		obj4 = uri;
		// not recovered: Method not found @1833880
		object obj5 = obj2 + 40;
		obj5 = callback;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE3D88]
		object obj6 = 0;
		if (!((ConcurrentDictionary<System.__Canon, System.__Canon>)(object)_downloadCache).ContainsKey((System.__Canon)obj4))
		{
			UnityWebRequest unityWebRequest = UnityWebRequest.Get(obj2.uri);
			object obj7 = obj2 + 16;
			obj7 = unityWebRequest;
			// not recovered: Method not found @1833880
			UnityWebRequestAsyncOperation unityWebRequestAsyncOperation = ((UnityWebRequest)obj7).SendWebRequest();
			// not recovered: Unmanaged memory load: [3CD9100]
			object obj8 = 0;
			object obj9 = default;
			Action<System.__Canon> value = new Action<System.__Canon>(obj2, (IntPtr)obj9);
			// not recovered: Unmanaged memory load: [3CE3D90]
			obj9 = 0;
			unityWebRequestAsyncOperation.completed += (Action<AsyncOperation>)value;
		}
	}

	[Token(Token = "0x600026C")]
	[Address(RVA = "0x1C23AB8", Offset = "0x1C1FAB8", Length = "0x168")]
	static AchievementsService()
	{
		// not recovered: Unmanaged memory load: [3CE3D98]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE3DA0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE3DB8]
		object obj3 = 0;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [3CE3DB0]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE3DA8]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CE2018]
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
