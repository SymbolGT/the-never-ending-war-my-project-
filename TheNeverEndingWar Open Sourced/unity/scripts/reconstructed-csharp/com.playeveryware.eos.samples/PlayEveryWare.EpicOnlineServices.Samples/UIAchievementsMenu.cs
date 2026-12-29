using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Epic.OnlineServices;
using Epic.OnlineServices.Achievements;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200006E")]
public class UIAchievementsMenu : SampleMenu
{
	[Token(Token = "0x200006F")]
	private class AchievementData
	{
		[Token(Token = "0x40001EB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public DefinitionV2 Definition;

		[Token(Token = "0x40001EC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x60")]
		public PlayerAchievement? PlayerData;

		[Token(Token = "0x40001ED")]
		[Cpp2ILInjected.FieldOffset(Offset = "0xB8")]
		public Texture2D UnlockedIcon;

		[Token(Token = "0x40001EE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0xC0")]
		public Texture2D LockedIcon;

		[Token(Token = "0x60002EC")]
		[Address(RVA = "0x1C2D974", Offset = "0x1C29974", Length = "0x8")]
		public AchievementData()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000071")]
	private struct _003CAddAchievementButton_003Ed__21 : IAsyncStateMachine
	{
		[Token(Token = "0x40001F0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40001F1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40001F2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public AchievementData achievement;

		[Token(Token = "0x40001F3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public UIAchievementsMenu _003C_003E4__this;

		[Token(Token = "0x40001F4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private string _003CachievementId_003E5__2;

		[Token(Token = "0x40001F5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private UIAchievementButton _003Cbutton_003E5__3;

		[Token(Token = "0x40001F6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private bool _003Cunlocked_003E5__4;

		[Token(Token = "0x40001F7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
		private AchievementData _003C_003E7__wrap4;

		[Token(Token = "0x40001F8")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x50")]
		private TaskAwaiter<Texture2D> _003C_003Eu__1;

		[Token(Token = "0x60002EF")]
		[Address(RVA = "0x1C2D9F4", Offset = "0x1C299F4", Length = "0x694")]
		private unsafe void MoveNext()
		{
			nint num = default;
			object obj22;
			TaskAwaiter<System.__Canon> taskAwaiter;
			System.__Canon _Canon2;
			object obj3;
			if (_003C_003E1__state != 0)
			{
				if (_003C_003E1__state == 1)
				{
					_003C_003Eu__1 = (TaskAwaiter<Texture2D>)0;
					_003C_003E1__state = -1;
					taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
					goto IL_0759;
				}
				AchievementData achievementData = achievement;
				if (achievement == null)
				{
					goto IL_09e0;
				}
				UIAchievementsMenu uIAchievementsMenu = _003C_003E4__this;
				string text = (Utf8String)achievementData.Definition;
				object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
				obj = text;
				// not recovered: Method not found @1833880
				bool flag = (object)_003C_003E4__this == null;
				num = (nint)text;
				if (!flag)
				{
					// not recovered: Unmanaged memory load: [3CE42A8]
					object obj2 = 0;
					obj3 = obj2;
					// not recovered: Method not found @1F3AE00
					object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
					System.__Canon _Canon = default;
					obj4 = _Canon;
					// not recovered: Method not found @1833880
					object obj5 = obj4;
					if (obj4 != null)
					{
						// not recovered: Unmanaged memory load: [v717 @ X8_v54+30]
						object obj6 = 0;
						// not recovered: Unmanaged memory load: [v717 @ X8_v54+30]
						if ((nint)0 != 0)
						{
							object obj7 = obj6;
							num = (nint)obj;
							// not recovered: Unmanaged memory load: [v394 @ X8_v56+5E8]
							obj3 = 0;
							// not recovered: Indirect call: [v394 @ X8_v56+5E0] (should have been resolved before IL gen)
							if (obj4 == null)
							{
								goto IL_09fc;
							}
							GameObject gameObject = ((Component)obj4).gameObject;
							bool flag2 = (object)gameObject == null;
							num = unchecked((nint)null);
							if (flag2)
							{
								goto IL_0a0a;
							}
							gameObject.SetActive(value: true);
							List<UIAchievementButton> achievementListItems = uIAchievementsMenu.achievementListItems;
							bool flag3 = uIAchievementsMenu.achievementListItems == null;
							obj3 = 0;
							num = 1;
							if (flag3)
							{
								goto IL_0a18;
							}
							bool flag4 = obj4 == null;
							obj3 = 0;
							num = 1;
							if (!flag4)
							{
								_ = achievementListItems._size;
								List<System.__Canon> achievementListItems2 = (List<System.__Canon>)(object)uIAchievementsMenu.achievementListItems;
								bool flag5 = uIAchievementsMenu.achievementListItems == null;
								obj3 = 0;
								_Canon2 = (System.__Canon)1;
								if (!flag5)
								{
									// not recovered: Unmanaged memory load: [3CE42A0]
									object obj8 = 0;
									System.__Canon[] items = achievementListItems2._items;
									_Canon2 = (System.__Canon)obj4;
									object obj9 = obj8;
									int version = achievementListItems2._version + 1;
									achievementListItems2._version = version;
									bool flag6 = achievementListItems2._items == null;
									obj3 = 0;
									if (!flag6)
									{
										bool flag7 = achievementListItems2._size < items.Length;
										object obj10 = !flag7;
										if (obj10 == null)
										{
											int size = achievementListItems2._size + 1;
											achievementListItems2._size = size;
											bool flag8 = achievementListItems2._size < items.Length;
											object obj11 = !flag8;
											obj3 = 0;
											if (obj11 != null)
											{
												goto IL_0a74;
											}
											object obj12 = achievementListItems2._items + achievementListItems2._size;
											object obj13 = obj12 + 32;
											obj13 = obj4;
											// not recovered: Method not found @1833880
											obj3 = 0;
										}
										else
										{
											// not recovered: Unmanaged memory load: [v766 @ X9_v35+38]
											object obj14 = 0;
											// not recovered: Unmanaged memory load: [v960 @ X8_v72+58]
											obj3 = 0;
											((List<System.__Canon>)(object)uIAchievementsMenu.achievementListItems).AddWithResize((System.__Canon)obj4);
										}
										num = (nint)achievement;
										if (achievement == null)
										{
											goto IL_0a34;
										}
										PlayerAchievement? playerAchievement = (PlayerAchievement?)(object)(achievement + 96);
										bool flag9 = (byte)(int)playerAchievement != 0;
										if ((int)(~playerAchievement) == 0)
										{
											PlayerAchievement value = ((PlayerAchievement?*)playerAchievement)->Value;
											num = (nint)achievement;
											object obj15 = default;
											double num2 = (double)obj15 - 1.0;
											bool flag10 = num2 < 0.0;
											object obj16 = obj15 ^ 1.0;
											object obj17 = obj15 ^ num2;
											object obj18 = obj16 & obj17;
											bool flag11 = (nint)obj18 < 0;
											bool flag12 = flag10 == flag11;
											flag9 = flag12;
										}
										object obj19 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
										obj19 = num;
										// not recovered: Method not found @1833880
										AchievementsService instance = AchievementsService.Instance;
										if (instance == null)
										{
											goto IL_0a42;
										}
										Task<Texture2D> achievementUnlockedIconTexture = instance.GetAchievementUnlockedIconTexture((string)obj);
										bool flag13 = achievementUnlockedIconTexture == null;
										obj3 = 0;
										_Canon2 = (System.__Canon)obj;
										if (flag13)
										{
											goto IL_0a58;
										}
										// not recovered: Method not found @23A211C
										// not recovered: Method not found @2380FC0
										object obj21 = default;
										object obj20 = obj21 & 1;
										TaskAwaiter<System.__Canon> awaiter = default;
										if (obj20 != null)
										{
											obj3 = 0;
											obj22 = 0;
											taskAwaiter = awaiter;
											goto IL_0c21;
										}
										_003C_003E1__state = 0;
										object obj23 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80));
										obj23 = awaiter;
										// not recovered: Method not found @1833880
										AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
										((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									}
								}
								goto IL_0976;
							}
							goto IL_0a26;
						}
					}
					NullReferenceException ex = new NullReferenceException();
					_Canon2 = _Canon;
					goto IL_0976;
				}
				goto IL_09ee;
			}
			_003C_003Eu__1 = (TaskAwaiter<Texture2D>)0;
			_003C_003E1__state = -1;
			obj22 = 1;
			taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			goto IL_0c21;
			IL_0a34:
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_0a42;
			IL_0992:
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_09a0;
			IL_09ae:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_09bc;
			IL_09d2:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_09e0;
			IL_09bc:
			NullReferenceException ex6 = new NullReferenceException();
			num = (nint)_Canon2;
			goto IL_09d2;
			IL_09e0:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_09ee;
			IL_0c21:
			System.__Canon result = taskAwaiter.GetResult();
			object obj24 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
			bool flag14 = obj24 == null;
			_Canon2 = result;
			if (flag14)
			{
				goto IL_09a0;
			}
			object obj25 = obj24 + 184;
			obj25 = result;
			// not recovered: Method not found @1833880
			obj24 = 0;
			// not recovered: Method not found @1833880
			_Canon2 = (System.__Canon)(object)achievement;
			_003C_003E7__wrap4 = achievement;
			// not recovered: Method not found @1833880
			if (obj22 != null)
			{
			}
			AchievementsService instance2 = AchievementsService.Instance;
			if (instance2 == null)
			{
				goto IL_09ae;
			}
			Task<Texture2D> achievementLockedIconTexture = instance2.GetAchievementLockedIconTexture(_003CachievementId_003E5__2);
			bool flag15 = achievementLockedIconTexture == null;
			obj3 = 0;
			_Canon2 = (System.__Canon)(object)_003CachievementId_003E5__2;
			if (!flag15)
			{
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj27 = default;
				object obj26 = obj27 & 1;
				bool flag16 = obj26 == null;
				obj3 = 0;
				TaskAwaiter<System.__Canon> awaiter2 = default;
				taskAwaiter = awaiter2;
				if (!flag16)
				{
					goto IL_0759;
				}
				_003C_003E1__state = 1;
				object obj28 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80));
				obj28 = awaiter2;
				// not recovered: Method not found @1833880
				AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
				return;
			}
			goto IL_09bc;
			IL_09ee:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_09fc;
			IL_09fc:
			NullReferenceException ex9 = new NullReferenceException();
			goto IL_0a0a;
			IL_0a0a:
			NullReferenceException ex10 = new NullReferenceException();
			goto IL_0a18;
			IL_0a18:
			NullReferenceException ex11 = new NullReferenceException();
			goto IL_0a26;
			IL_09a0:
			NullReferenceException ex12 = new NullReferenceException();
			goto IL_09ae;
			IL_0759:
			System.__Canon result2 = taskAwaiter.GetResult();
			object obj29 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
			bool flag17 = obj29 == null;
			_Canon2 = result2;
			if (flag17)
			{
				goto IL_0984;
			}
			object obj30 = obj29 + 192;
			obj30 = result2;
			// not recovered: Method not found @1833880
			obj29 = 0;
			// not recovered: Method not found @1833880
			object iconTexture;
			if (~(_003Cunlocked_003E5__4 ? 1u : 0u) == 0)
			{
				bool flag18 = achievement == null;
				num = unchecked((nint)null);
				if (flag18)
				{
					goto IL_09d2;
				}
				iconTexture = achievement + 184;
			}
			else
			{
				bool flag19 = achievement == null;
				_Canon2 = null;
				if (flag19)
				{
					goto IL_0a66;
				}
				iconTexture = achievement + 192;
			}
			object obj31 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			bool flag20 = obj31 == null;
			_Canon2 = null;
			if (!flag20)
			{
				((UIAchievementButton)obj31).SetIconTexture((Texture2D)iconTexture);
				_003C_003E1__state = -2;
				object obj32 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
				obj32 = 0;
				// not recovered: Method not found @1833880
				_003Cbutton_003E5__3 = null;
				// not recovered: Method not found @1833880
				AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->SetResult();
				return;
			}
			goto IL_0992;
			IL_0976:
			NullReferenceException ex13 = new NullReferenceException();
			goto IL_0984;
			IL_0984:
			NullReferenceException ex14 = new NullReferenceException();
			goto IL_0992;
			IL_0a74:
			IndexOutOfRangeException ex15 = new IndexOutOfRangeException();
			bool flag21 = (nint)_Canon2 != 1;
			IndexOutOfRangeException ex16 = ex15;
			if (!flag21)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj33 = 0;
				object obj35 = default;
				object obj34 = obj35;
				// not recovered: Method not found @1834088
				object obj37 = default;
				object obj36 = obj37 & 1;
				if (obj36 != null)
				{
					object obj38 = 0;
					object obj40 = default;
					object obj39 = (object)(&obj40);
					object obj41 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					object obj42 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					obj42 = 0;
					// not recovered: Method not found @1833880
					object obj43 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
					obj43 = 0;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder)(obj43 - 48);
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v890 @ X20_v10+v846 @ X22_v3*8]
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder4)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj44 = obj35;
				_Canon2 = (System.__Canon)(61775872 + 568);
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				obj3 = 0;
				IndexOutOfRangeException ex17 = default;
				ex16 = ex17;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0a58:
			NullReferenceException ex18 = new NullReferenceException();
			goto IL_0a66;
			IL_0a42:
			NullReferenceException ex19 = new NullReferenceException();
			_Canon2 = (System.__Canon)num;
			goto IL_0a58;
			IL_0a26:
			NullReferenceException ex20 = new NullReferenceException();
			goto IL_0a34;
			IL_0a66:
			NullReferenceException ex21 = new NullReferenceException();
			goto IL_0a74;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002F0")]
		[Address(RVA = "0x1C2E088", Offset = "0x1C2A088", Length = "0x68")]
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
	[Token(Token = "0x2000072")]
	private struct _003CIncrementLoginStat_003Ed__17 : IAsyncStateMachine
	{
		[Token(Token = "0x40001F9")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40001FA")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40001FB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60002F1")]
		[Address(RVA = "0x1C2E0F0", Offset = "0x1C2A0F0", Length = "0x1F4")]
		private unsafe void MoveNext()
		{
			TaskAwaiter awaiter2 = default;
			if (_003C_003E1__state != 0)
			{
				StatsService instance = StatsService.Instance;
				nint num2 = default;
				if (instance != null)
				{
					// not recovered: Unmanaged memory load: [3CE42B8]
					object obj = 0;
					Task task = instance.IngestStatAsync((string)obj, 1);
					bool flag = task == null;
					int num = 1;
					num2 = (nint)obj;
					if (!flag)
					{
						TaskAwaiter awaiter = task.GetAwaiter();
						bool isCompleted = awaiter2.IsCompleted;
						bool flag2 = !isCompleted;
						object obj2 = !flag2;
						if (obj2 == null)
						{
							_003C_003E1__state = 0;
							object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
							obj3 = awaiter2;
							// not recovered: Method not found @1833880
							AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_02cc;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
				}
				NullReferenceException ex2 = new NullReferenceException();
				bool flag3 = num2 != 1;
				NullReferenceException ex3 = ex2;
				if (!flag3)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Unmanaged memory load: [3CD4FE8]
					object obj4 = 0;
					object obj6 = default;
					object obj5 = obj6;
					// not recovered: Method not found @1834088
					object obj8 = default;
					object obj7 = obj8 & 1;
					if (obj7 != null)
					{
						object obj9 = 0;
						object obj11 = default;
						object obj10 = (object)(&obj11);
						object obj12 = 0;
						// not recovered: Method not found @3AE3D80
						_003C_003E1__state = -2;
						AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						// not recovered: Unmanaged memory load: [v140 @ X20_v8+v116 @ X21_v3*8]
						((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->SetException((Exception)0);
						return;
					}
					// not recovered: Method not found @3AE3E10
					object obj13 = obj6;
					num2 = 61776440;
					// not recovered: Method not found @3AE3E20
					// not recovered: Method not found @3AE3D80
					int num = 0;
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
			goto IL_02cc;
			IL_02cc:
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
		[Token(Token = "0x60002F2")]
		[Address(RVA = "0x1C2E2E4", Offset = "0x1C2A2E4", Length = "0xC")]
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
	[Token(Token = "0x2000073")]
	private struct _003COnAchievementDataUpdated_003Ed__20 : IAsyncStateMachine
	{
		[Token(Token = "0x40001FC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40001FD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40001FE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public UIAchievementsMenu _003C_003E4__this;

		[Token(Token = "0x40001FF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private List<AchievementData>.Enumerator _003C_003E7__wrap1;

		[Token(Token = "0x4000200")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60002F3")]
		[Address(RVA = "0x1C2E2F0", Offset = "0x1C2A2F0", Length = "0xF74")]
		private unsafe void MoveNext()
		{
			UIAchievementsMenu uIAchievementsMenu = _003C_003E4__this;
			nint num = default;
			UnityEngine.Object obj5;
			int num3 = default;
			nint num4 = default;
			List<System.__Canon>.Enumerator enumerator3 = default;
			List<System.__Canon>.Enumerator enumerator;
			List<System.__Canon>.Enumerator enumerator4 = default;
			int num2;
			if (_003C_003E1__state != 0)
			{
				bool flag = (object)_003C_003E4__this == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				if (flag)
				{
					goto IL_17b2;
				}
				bool flag2 = uIAchievementsMenu.achievementListItems == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				if (flag2)
				{
					goto IL_17c0;
				}
				List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)uIAchievementsMenu.achievementListItems).GetEnumerator();
				object obj = 0;
				UnityEngine.Object obj3 = default;
				while (enumerator3.MoveNext())
				{
					bool flag3 = obj == null;
					object obj2 = !flag3;
					if (obj2 == null)
					{
						obj = 1;
					}
					bool flag4 = null == obj3;
					bool flag5 = !flag4;
					object obj4 = !flag5;
					num = 0;
					if (obj4 != null)
					{
						continue;
					}
					bool flag6 = (object)obj3 == null;
					num2 = 0;
					enumerator = enumerator4;
					obj5 = obj3;
					if (!flag6)
					{
						GameObject gameObject = ((Component)obj3).gameObject;
						UnityEngine.Object.Destroy(gameObject);
						num = 0;
						continue;
					}
					goto IL_1740;
				}
				PlayerAchievement? playerAchievement = (PlayerAchievement?)(object)(&num3);
				object obj6 = (Nullable)playerAchievement & 0x80000000L;
				bool flag7 = obj6 == null;
				num4 = unchecked((nint)null);
				if (!flag7)
				{
					// not recovered: Method not found @277284C
					num4 = unchecked((nint)null);
				}
				enumerator = enumerator4;
				goto IL_17ce;
			}
			object obj7 = 0;
			object obj8 = 0;
			object obj9 = 0;
			OutOfMemoryException ex = null;
			_003COnAchievementDataUpdated_003Ed__20 obj10 = default;
			int num5 = (int)(&obj10);
			enumerator3 = (List<System.__Canon>.Enumerator)0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			enumerator4 = (List<System.__Canon>.Enumerator)(&num3);
			_003COnAchievementDataUpdated_003Ed__20 obj11 = (_003COnAchievementDataUpdated_003Ed__20)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
			System.Runtime.CompilerServices.Unsafe.Write(&((_003COnAchievementDataUpdated_003Ed__20*)(nint)obj11)->_003C_003Eu__1, (TaskAwaiter)0);
			((_003COnAchievementDataUpdated_003Ed__20*)(nint)obj11)->_003C_003E1__state = -1;
			TaskAwaiter awaiter = obj11._003C_003Eu__1;
			num3 = -1;
			ref _003COnAchievementDataUpdated_003Ed__20 reference2 = default;
			NullReferenceException ex5;
			object obj23 = default;
			ref _003COnAchievementDataUpdated_003Ed__20 reference;
			AchievementData achievementData;
			while (true)
			{
				awaiter.GetResult();
				reference = ref *(_003COnAchievementDataUpdated_003Ed__20*)num;
				reference2 = ref reference2;
				_003COnAchievementDataUpdated_003Ed__20 obj12 = (_003COnAchievementDataUpdated_003Ed__20)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2);
				List<System.__Canon>.Enumerator enumerator5 = (List<System.__Canon>.Enumerator)(obj12 + 48);
				object obj17;
				if (((List<System.__Canon>.Enumerator*)enumerator5)->MoveNext())
				{
					bool flag8 = (object)_003C_003E4__this == null;
					achievementData = null;
					if (!flag8)
					{
						// not recovered: Unmanaged memory load: [v1641 @ stack_-68_v4 (<OnAchievementDataUpdated>d__20&)+40]
						achievementData = (AchievementData)0;
						UIAchievementsMenu uIAchievementsMenu2 = _003C_003E4__this;
						// not recovered: Unmanaged memory load: [v1641 @ stack_-68_v4 (<OnAchievementDataUpdated>d__20&)+40]
						Task task = uIAchievementsMenu2.AddAchievementButton((AchievementData)0);
						if (task != null)
						{
							TaskAwaiter awaiter2 = task.GetAwaiter();
							bool isCompleted = awaiter.IsCompleted;
							bool flag9 = !isCompleted;
							object obj13 = !flag9;
							num = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference);
							if (obj13 != null)
							{
								continue;
							}
							reference2._003C_003E1__state = 0;
							object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref reference2, 72));
							obj14 = awaiter;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [3CE42C8]
							object obj15 = 0;
							object obj16 = obj15;
							AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref reference2, 8));
							((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref reference2);
							reference = ref reference2;
							num3 = 0;
							achievementData = (AchievementData)(&awaiter);
							obj17 = 17;
							goto IL_247d;
						}
						NullReferenceException ex2 = new NullReferenceException();
					}
					NullReferenceException ex3 = new NullReferenceException();
					goto IL_1c2c;
				}
				achievementData = null;
				obj17 = 18;
				goto IL_247d;
				IL_1c2c:
				OutOfMemoryException ex4 = new OutOfMemoryException();
				goto IL_1c3a;
				IL_247d:
				object obj18 = enumerator4 & 0x80000000L;
				if (obj18 != null)
				{
					object obj19 = ((int*)num5)->m_value + 48;
					// not recovered: Method not found @277284C
					achievementData = null;
				}
				bool flag10 = ex == null;
				object obj20 = !flag10;
				if (obj20 != null)
				{
					goto IL_1c2c;
				}
				bool flag11 = obj9 == null;
				object obj21 = !flag11;
				ex4 = ex;
				if (obj21 != null)
				{
					goto IL_1c3a;
				}
				if (obj17 != null && (nint)obj17 != 18)
				{
					return;
				}
				_ = 0;
				_ = 0;
				reference2._003C_003E7__wrap1 = (List<AchievementData>.Enumerator)0;
				if ((object)_003C_003E4__this != null)
				{
					object obj22 = uIAchievementsMenu.displayIndex + 1;
					if (obj22 != null)
					{
						_003C_003E4__this.OnDefinitionIdButtonClicked(uIAchievementsMenu.displayIndex);
					}
					reference2._003C_003E1__state = -2;
					AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref reference2, 8));
					((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->SetResult();
					return;
				}
				goto IL_1c49;
				IL_1c3a:
				// not recovered: Method not found @186C100
				goto IL_1c49;
				IL_1c49:
				ex5 = new NullReferenceException();
				if ((nint)achievementData == 2)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					obj9 = 1;
				}
				else
				{
					if ((nint)achievementData != 1)
					{
						break;
					}
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					ex = (OutOfMemoryException)obj23;
				}
				obj17 = 0;
				goto IL_247d;
			}
			// not recovered: Method not found @1604220
			NullReferenceException ex6 = ex5;
			AchievementData achievementData2 = achievementData;
			goto IL_1d07;
			IL_1d07:
			if ((nint)achievementData2 == 1)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj24 = 0;
				object obj26 = default;
				object obj25 = obj26;
				// not recovered: Method not found @1834088
				object obj28 = default;
				object obj27 = obj28 & 1;
				if (obj27 != null)
				{
					object obj29 = 0;
					object obj31 = default;
					object obj30 = (object)(&obj31);
					object obj32 = 0;
					// not recovered: Method not found @3AE3D80
					reference2._003C_003E1__state = -2;
					AsyncVoidMethodBuilder asyncVoidMethodBuilder3 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref reference2, 8));
					// not recovered: Unmanaged memory load: [v1646 @ X19_v5+v1644 @ X20_v12*8]
					((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj33 = obj26;
				achievementData = (AchievementData)(61775872 + 568);
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				reference = ref *(_003COnAchievementDataUpdated_003Ed__20*)null;
				NullReferenceException ex7 = default;
				ex6 = ex7;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_17c0:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_17ce;
			IL_17ce:
			OutOfMemoryException ex9 = new OutOfMemoryException();
			// not recovered: Method not found @186C100
			num2 = (int)num;
			NullReferenceException ex10 = new NullReferenceException();
			NullReferenceException ex11 = new NullReferenceException();
			NullReferenceException ex12 = new NullReferenceException();
			NullReferenceException ex13 = new NullReferenceException();
			OutOfMemoryException ex14 = new OutOfMemoryException();
			// not recovered: Method not found @186C100
			NullReferenceException ex15 = new NullReferenceException();
			NullReferenceException ex16 = new NullReferenceException();
			NullReferenceException ex17 = new NullReferenceException();
			NullReferenceException ex18 = new NullReferenceException();
			NullReferenceException ex19 = new NullReferenceException();
			NullReferenceException ex20 = new NullReferenceException();
			NullReferenceException ex21 = new NullReferenceException();
			NullReferenceException ex22 = new NullReferenceException();
			NullReferenceException ex23 = new NullReferenceException();
			NullReferenceException ex24 = new NullReferenceException();
			NullReferenceException ex25 = new NullReferenceException();
			NullReferenceException ex26 = new NullReferenceException();
			OutOfMemoryException ex27 = new OutOfMemoryException();
			reference = ref *(_003COnAchievementDataUpdated_003Ed__20*)num2;
			achievementData = (AchievementData)num4;
			// not recovered: Method not found @186C100
			NullReferenceException ex28 = default;
			ex6 = ex28;
			achievementData2 = achievementData;
			reference2 = ref this;
			goto IL_1d07;
			IL_17b2:
			NullReferenceException ex29 = new NullReferenceException();
			goto IL_17c0;
			IL_1740:
			NullReferenceException ex30 = new NullReferenceException();
			NullReferenceException ex31 = new NullReferenceException();
			NullReferenceException ex32 = new NullReferenceException();
			IndexOutOfRangeException ex33 = new IndexOutOfRangeException();
			NullReferenceException ex34 = new NullReferenceException();
			num = num2;
			NullReferenceException ex35 = new NullReferenceException();
			num4 = (nint)obj5;
			NullReferenceException ex36 = new NullReferenceException();
			goto IL_17b2;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002F4")]
		[Address(RVA = "0x1C2F264", Offset = "0x1C2B264", Length = "0xC")]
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
	[Token(Token = "0x2000074")]
	private struct _003COnRefreshDataClicked_003Ed__19 : IAsyncStateMachine
	{
		[Token(Token = "0x4000201")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000202")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000203")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60002F5")]
		[Address(RVA = "0x1C2F270", Offset = "0x1C2B270", Length = "0x1D8")]
		private unsafe void MoveNext()
		{
			TaskAwaiter awaiter2 = default;
			if (_003C_003E1__state != 0)
			{
				AchievementsService instance = AchievementsService.Instance;
				nint num = default;
				if (instance != null)
				{
					Task task = instance.RefreshAsync();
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
							object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
							obj2 = awaiter2;
							// not recovered: Method not found @1833880
							AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_029e;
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
						// not recovered: Unmanaged memory load: [v130 @ X20_v8+v107 @ X21_v3*8]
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
			goto IL_029e;
			IL_029e:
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
		[Token(Token = "0x60002F6")]
		[Address(RVA = "0x1C2F448", Offset = "0x1C2B448", Length = "0xC")]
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
	[Token(Token = "0x2000075")]
	private struct _003CUnlockAchievement_003Ed__18 : IAsyncStateMachine
	{
		[Token(Token = "0x4000204")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000205")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000206")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public UIAchievementsMenu _003C_003E4__this;

		[Token(Token = "0x4000207")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private DefinitionV2 _003Cdefinition_003E5__2;

		[Token(Token = "0x4000208")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x80")]
		private TaskAwaiter<PlayerAchievement> _003C_003Eu__1;

		[Token(Token = "0x60002F7")]
		[Address(RVA = "0x1C2F454", Offset = "0x1C2B454", Length = "0x484")]
		private unsafe void MoveNext()
		{
			UIAchievementsMenu uIAchievementsMenu = _003C_003E4__this;
			int num;
			TaskAwaiter<PlayerAchievement> taskAwaiter;
			bool flag2;
			PlayerAchievement? playerAchievement;
			object obj2;
			if (_003C_003E1__state != 0)
			{
				if ((object)_003C_003E4__this != null)
				{
					num = uIAchievementsMenu.displayIndex;
					int num2 = (int)(uIAchievementsMenu.displayIndex & 0x80000000L);
					bool flag = num2 == 0;
					object obj = !flag;
					if (obj == null)
					{
						List<System.__Canon> achievementDataList = (List<System.__Canon>)(object)uIAchievementsMenu.achievementDataList;
						flag2 = uIAchievementsMenu.achievementDataList == null;
						playerAchievement = (PlayerAchievement?)(object)0;
						if (flag2)
						{
							goto IL_046e;
						}
						if (uIAchievementsMenu.displayIndex < achievementDataList._size)
						{
							System.__Canon _Canon = ((List<System.__Canon>)(object)uIAchievementsMenu.achievementDataList)[uIAchievementsMenu.displayIndex];
							flag2 = _Canon == null;
							playerAchievement = (PlayerAchievement?)(object)0;
							obj2 = 0;
							if (flag2)
							{
								goto IL_047c;
							}
							object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
							object obj4 = _Canon + 16;
							// not recovered: Method not found @3AE3E70
							object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
							// not recovered: Method not found @1833880
							AchievementsService instance = AchievementsService.Instance;
							string text = (Utf8String)_003Cdefinition_003E5__2;
							flag2 = instance == null;
							playerAchievement = (PlayerAchievement?)(object)0;
							obj2 = 80;
							num = (int)text;
							if (flag2)
							{
								goto IL_048a;
							}
							Task<PlayerAchievement> task = instance.UnlockAchievementAsync(text);
							flag2 = task == null;
							playerAchievement = (PlayerAchievement?)(object)0;
							obj2 = 0;
							num = (int)text;
							if (flag2)
							{
								goto IL_0498;
							}
							// not recovered: Method not found @23A211C
							// not recovered: Method not found @2380FC0
							object obj7 = default;
							object obj6 = obj7 & 1;
							bool flag3 = obj6 == null;
							object obj8 = !flag3;
							TaskAwaiter<PlayerAchievement> awaiter = default;
							taskAwaiter = awaiter;
							if (obj8 == null)
							{
								_003C_003E1__state = 0;
								object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 128));
								obj9 = awaiter;
								// not recovered: Method not found @1833880
								AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
								((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_07e9;
						}
					}
					goto IL_03d8;
				}
				NullReferenceException ex = new NullReferenceException();
				goto IL_0432;
			}
			_003C_003Eu__1 = (TaskAwaiter<PlayerAchievement>)0;
			_003C_003E1__state = -1;
			int num3 = -1;
			taskAwaiter = _003C_003Eu__1;
			goto IL_07e9;
			IL_0662:
			int num4;
			object obj15 = default;
			if (num4 == 1)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj10 = 0;
				object obj11 = default;
				num3 = (int)obj11;
				// not recovered: Method not found @1834088
				object obj13 = default;
				object obj12 = obj13 & 1;
				if (obj12 != null)
				{
					object obj14 = (object)(&obj15);
					// not recovered: Method not found @3AE3D80
					AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					_003C_003E1__state = -2;
					_003Cdefinition_003E5__2 = (DefinitionV2)0;
					_ = 0;
					_ = 0;
					_ = 0;
					_ = 0;
					// not recovered: Unmanaged memory load: [v321 @ X20_v9+v517 @ stack_-90_v3 (System.__Canon)*8]
					((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj16 = obj11;
				num = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				obj2 = 0;
				goto IL_078a;
			}
			goto IL_07a1;
			IL_0440:
			NullReferenceException ex2 = new NullReferenceException();
			playerAchievement = (PlayerAchievement?)(object)0;
			nint num5 = default;
			num = (int)num5;
			goto IL_0460;
			IL_046e:
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_047c;
			IL_0460:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_046e;
			IL_047c:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_048a;
			IL_048a:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0498;
			IL_0498:
			NullReferenceException ex7 = new NullReferenceException();
			bool flag4 = num != 1;
			System.__Canon _Canon2 = null;
			num4 = num;
			NullReferenceException ex8 = ex7;
			if (flag4)
			{
				goto IL_0662;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Unmanaged memory load: [3CD4FE8]
			object obj17 = 0;
			object obj18 = default;
			num3 = (int)obj18;
			num = ((int*)num3)->m_value;
			// not recovered: Method not found @1834088
			object obj20 = default;
			object obj19 = obj20 & 1;
			NullReferenceException ex9 = default;
			if (obj19 != null)
			{
				System.__Canon _Canon3 = null;
				num3 = (int)obj18;
				object obj21 = (object)(&obj15);
				System.__Canon _Canon4 = null;
				// not recovered: Method not found @3AE3D80
				// not recovered: Unmanaged memory load: [v577 @ X20_v11+v154 @ X21_v9 (System.__Canon)*8]
				object obj22 = 0;
				// not recovered: Unmanaged memory load: [v577 @ X20_v11+v154 @ X21_v9 (System.__Canon)*8]
				if ((nint)0 != 0)
				{
					object obj23 = obj22;
					// not recovered: Indirect call: [v600 @ X8_v21+180] (should have been resolved before IL gen)
					// not recovered: Method not found @18338E0
					string text2 = default;
					string text3 = default;
					string message = text2 + text3;
					// not recovered: Method not found @18338E0
					Debug.LogError(message);
					goto IL_03d8;
				}
				ex9 = new NullReferenceException();
				_Canon2 = (System.__Canon)1;
				goto IL_04a6;
			}
			// not recovered: Method not found @3AE3E10
			object obj24 = obj18;
			num = 61775872 + 568;
			// not recovered: Method not found @3AE3E20
			_Canon2 = null;
			obj2 = 0;
			goto IL_078a;
			IL_03d8:
			AsyncVoidMethodBuilder asyncVoidMethodBuilder3 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			_003C_003E1__state = -2;
			_003Cdefinition_003E5__2 = (DefinitionV2)0;
			_ = 0;
			_ = 0;
			_ = 0;
			_ = 0;
			((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder3)->SetResult();
			return;
			IL_07a1:
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			goto IL_04a6;
			IL_078a:
			// not recovered: Method not found @3AE3D80
			NullReferenceException ex10 = default;
			ex8 = ex10;
			goto IL_07a1;
			IL_07e9:
			PlayerAchievement result = taskAwaiter.GetResult();
			// not recovered: Method not found @3AE3D60
			flag2 = (object)_003C_003E4__this == null;
			obj2 = 80;
			PlayerAchievement? playerAchievement2 = default;
			num5 = (nint)(&playerAchievement2);
			if (flag2)
			{
				goto IL_0432;
			}
			flag2 = uIAchievementsMenu.achievementDataList == null;
			obj2 = 80;
			num5 = (nint)(&playerAchievement2);
			if (flag2)
			{
				goto IL_0440;
			}
			System.__Canon _Canon5 = ((List<System.__Canon>)(object)uIAchievementsMenu.achievementDataList)[uIAchievementsMenu.displayIndex];
			// not recovered: Method not found @3AE3D60
			object obj25 = default;
			playerAchievement2 = (PlayerAchievement)(&obj25);
			flag2 = _Canon5 == null;
			playerAchievement = (PlayerAchievement?)(object)0;
			obj2 = 0;
			num = (int)(&obj25);
			if (!flag2)
			{
				object obj26 = _Canon5 + 96;
				// not recovered: Method not found @3AE3D60
				object obj27 = _Canon5 + 104;
				// not recovered: Method not found @1833880
				object obj28 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
				// not recovered: Method not found @3AE3D60
				object obj29 = default;
				_003C_003E4__this.DisplayPlayerAchievement((DefinitionV2)(&obj29));
				goto IL_03d8;
			}
			goto IL_0460;
			IL_0432:
			NullReferenceException ex11 = new NullReferenceException();
			goto IL_0440;
			IL_04a6:
			num4 = num;
			ex8 = ex9;
			goto IL_0662;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002F8")]
		[Address(RVA = "0x1C2F8D8", Offset = "0x1C2B8D8", Length = "0xC")]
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

	[Header("Achievements UI")]
	[Token(Token = "0x40001DD")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
	public Button refreshDataButton;

	[Token(Token = "0x40001DE")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
	public Button loginIncreaseButton;

	[Token(Token = "0x40001DF")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
	public Toggle showDefinitionToggle;

	[Token(Token = "0x40001E0")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x50")]
	public Button unlockAchievementButton;

	[Token(Token = "0x40001E1")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x58")]
	public Text definitionsDescription;

	[Token(Token = "0x40001E2")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x60")]
	public ScrollRect scrollRect;

	[Token(Token = "0x40001E3")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x68")]
	public Transform achievementListContainer;

	[Token(Token = "0x40001E4")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x70")]
	public UIAchievementButton itemTemplate;

	[Token(Token = "0x40001E5")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x78")]
	public RawImage achievementUnlockedIcon;

	[Token(Token = "0x40001E6")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x80")]
	public RawImage achievementLockedIcon;

	[Token(Token = "0x40001E7")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x88")]
	private List<UIAchievementButton> achievementListItems;

	[Token(Token = "0x40001E8")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x90")]
	private bool displayDefinition;

	[Token(Token = "0x40001E9")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x94")]
	private int displayIndex;

	[Token(Token = "0x40001EA")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x98")]
	private List<AchievementData> achievementDataList;

	[Token(Token = "0x60002DF")]
	[Address(RVA = "0x1C2C450", Offset = "0x1C28450", Length = "0x108")]
	protected override void Awake()
	{
		GameObject gameObject = achievementLockedIcon.gameObject;
		gameObject.SetActive(value: false);
		GameObject gameObject2 = achievementUnlockedIcon.gameObject;
		// not recovered: Unmanaged memory load: [3CE1F00]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4218]
		object obj2 = 0;
		gameObject2.SetActive(value: false);
		base.Awake();
		AchievementsService instance = AchievementsService.Instance;
		EOSService.ServiceUpdatedEventHandler value = new EOSService.ServiceUpdatedEventHandler(this, (IntPtr)obj2);
		instance.Updated += value;
	}

	[Token(Token = "0x60002E0")]
	[Address(RVA = "0x1C2C610", Offset = "0x1C28610", Length = "0xCC")]
	protected override void OnDestroy()
	{
		// not recovered: Unmanaged memory load: [3CE1F00]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4218]
		object obj2 = 0;
		base.OnDestroy();
		AchievementsService instance = AchievementsService.Instance;
		EOSService.ServiceUpdatedEventHandler value = new EOSService.ServiceUpdatedEventHandler(this, (IntPtr)obj2);
		instance.Updated -= value;
	}

	[AsyncStateMachine(typeof(_003CIncrementLoginStat_003Ed__17))]
	[Token(Token = "0x60002E1")]
	[Address(RVA = "0x1C2C794", Offset = "0x1C28794", Length = "0x60")]
	public unsafe void IncrementLoginStat()
	{
		AsyncVoidMethodBuilder asyncVoidMethodBuilder = AsyncVoidMethodBuilder.Create();
		_003CIncrementLoginStat_003Ed__17 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->Start(ref stateMachine);
	}

	[AsyncStateMachine(typeof(_003CUnlockAchievement_003Ed__18))]
	[Token(Token = "0x60002E2")]
	[Address(RVA = "0x1C2C7F4", Offset = "0x1C287F4", Length = "0x80")]
	public unsafe void UnlockAchievement()
	{
		// not recovered: Method not found @3AE3E90
		AsyncVoidMethodBuilder asyncVoidMethodBuilder = AsyncVoidMethodBuilder.Create();
		_003CUnlockAchievement_003Ed__18 stateMachine = default;
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 8));
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 8));
		((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->Start(ref stateMachine);
	}

	[AsyncStateMachine(typeof(_003COnRefreshDataClicked_003Ed__19))]
	[Token(Token = "0x60002E3")]
	[Address(RVA = "0x1C2C874", Offset = "0x1C28874", Length = "0x60")]
	public unsafe void OnRefreshDataClicked()
	{
		AsyncVoidMethodBuilder asyncVoidMethodBuilder = AsyncVoidMethodBuilder.Create();
		_003COnRefreshDataClicked_003Ed__19 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->Start(ref stateMachine);
	}

	[AsyncStateMachine(typeof(_003COnAchievementDataUpdated_003Ed__20))]
	[Token(Token = "0x60002E4")]
	[Address(RVA = "0x1C2C8D4", Offset = "0x1C288D4", Length = "0x80")]
	private unsafe void OnAchievementDataUpdated()
	{
		AsyncVoidMethodBuilder asyncVoidMethodBuilder = AsyncVoidMethodBuilder.Create();
		_003COnAchievementDataUpdated_003Ed__20 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->Start(ref stateMachine);
	}

	[AsyncStateMachine(typeof(_003CAddAchievementButton_003Ed__21))]
	[Token(Token = "0x60002E5")]
	[Address(RVA = "0x1C2C954", Offset = "0x1C28954", Length = "0xE8")]
	private unsafe Task AddAchievementButton(AchievementData achievement)
	{
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
		_003CAddAchievementButton_003Ed__21 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->Start(ref stateMachine);
		AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->Task;
	}

	[Token(Token = "0x60002E6")]
	[Address(RVA = "0x1C2CA3C", Offset = "0x1C28A3C", Length = "0x18")]
	public void OnShowDefinitionChanged(bool value)
	{
		displayDefinition = value;
		int num = (int)(displayIndex & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		if (obj == null)
		{
			OnDefinitionIdButtonClicked(displayIndex);
		}
	}

	[Token(Token = "0x60002E7")]
	[Address(RVA = "0x1C2CC0C", Offset = "0x1C28C0C", Length = "0x14")]
	public void RefreshDisplayingDefinition()
	{
		object obj = displayIndex + 1;
		if (obj != null)
		{
			OnDefinitionIdButtonClicked(displayIndex);
		}
	}

	[Token(Token = "0x60002E8")]
	[Address(RVA = "0x1C2CA54", Offset = "0x1C28A54", Length = "0x1B8")]
	public unsafe void OnDefinitionIdButtonClicked(int i)
	{
		uint achievementsCount = AchievementsService.GetAchievementsCount();
		if (i > (int)achievementsCount)
		{
			return;
		}
		displayIndex = i;
		System.__Canon _Canon = ((List<System.__Canon>)(object)achievementDataList)[i];
		object obj = _Canon + 16;
		// not recovered: Method not found @3AE3D60
		GameObject gameObject = achievementLockedIcon.gameObject;
		gameObject.SetActive(value: false);
		GameObject gameObject2 = achievementUnlockedIcon.gameObject;
		gameObject2.SetActive(value: false);
		RawImage rawImage = achievementUnlockedIcon;
		// not recovered: Unmanaged memory load: [v132 @ X0_v9 (System.__Canon)+B8]
		rawImage.texture = (Texture)0;
		RawImage rawImage2 = achievementLockedIcon;
		// not recovered: Unmanaged memory load: [v132 @ X0_v9 (System.__Canon)+C0]
		rawImage2.texture = (Texture)0;
		GameObject gameObject3 = unlockAchievementButton.gameObject;
		gameObject3.SetActive(value: true);
		if (~(displayDefinition ? 1u : 0u) == 0)
		{
			// not recovered: Method not found @3AE3D60
			object obj2 = default;
			DisplayAchievementDefinition((DefinitionV2)(&obj2));
		}
		else
		{
			// not recovered: Method not found @3AE3D60
			object obj3 = default;
			DisplayPlayerAchievement((DefinitionV2)(&obj3));
		}
		// not recovered: Unmanaged memory load: [v132 @ X0_v9 (System.__Canon)+60]
		bool interactable;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v132 @ X0_v9 (System.__Canon)+70]
			double num = 0.0 - 1.0;
			bool flag = num < 0.0;
			interactable = flag;
		}
		else
		{
			bool flag2 = (object)unlockAchievementButton == null;
			object obj4 = !flag2;
			interactable = false;
			if (obj4 == null)
			{
				throw new NullReferenceException();
			}
		}
		unlockAchievementButton.interactable = interactable;
	}

	[Token(Token = "0x60002E9")]
	[Address(RVA = "0x1C2CF48", Offset = "0x1C28F48", Length = "0x90C")]
	private unsafe void DisplayPlayerAchievement(DefinitionV2 definition)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		bool flag = instance == null;
		object obj = 0;
		PlayerAchievement? playerAchievement = (PlayerAchievement?)(object)0;
		double num = 0.0;
		DefinitionV2 definitionV = definition;
		Utf8String utf8String = (Utf8String)66658304;
		bool flag10 = default;
		object obj6;
		nint num4;
		nint num2;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v470 @ X0_v112+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v350 @ X8_v62+10]
			bool flag2 = (Handle)0 == null;
			bool flag3 = !flag2;
			object obj5 = !flag3;
			definitionV = (DefinitionV2)0;
			if (obj5 != null)
			{
				goto IL_02d5;
			}
			// not recovered: Unmanaged memory load: [v350 @ X8_v62+10]
			bool flag4 = (nint)0 == 0;
			obj = 0;
			num2 = unchecked((nint)null);
			playerAchievement = (PlayerAchievement?)(object)0;
			num = 0.0;
			definitionV = (DefinitionV2)0;
			utf8String = (Utf8String)66658304;
			if (!flag4)
			{
				// not recovered: Unmanaged memory load: [v350 @ X8_v62+10]
				bool flag5 = ((ProductUserId)0).IsValid();
				bool flag6 = !flag5;
				definitionV = (DefinitionV2)0;
				if (flag6)
				{
					goto IL_02d5;
				}
				AchievementsService instance2 = AchievementsService.Instance;
				bool flag7 = instance2 == null;
				obj = 0;
				num2 = unchecked((nint)null);
				playerAchievement = (PlayerAchievement?)(object)0;
				num = 0.0;
				definitionV = (DefinitionV2)0;
				utf8String = (Utf8String)66658304;
				if (!flag7)
				{
					// not recovered: Unmanaged memory load: [v350 @ X8_v62+10]
					IEnumerable<PlayerAchievement> enumerable = instance2.CachedPlayerAchievements((ProductUserId)0);
					bool flag8 = enumerable == null;
					obj = 0;
					num2 = unchecked((nint)null);
					playerAchievement = (PlayerAchievement?)(object)0;
					num = 0.0;
					// not recovered: Unmanaged memory load: [v350 @ X8_v62+10]
					definitionV = (DefinitionV2)0;
					utf8String = (Utf8String)66658304;
					if (!flag8)
					{
						nint num3 = (nint)enumerable;
						// not recovered: Unmanaged memory load: [3CE4238]
						obj6 = 0;
						// not recovered: Unmanaged memory load: [v945 @ X8_v69 (Il2CppClass<System.Collections.Generic.IEnumerable`1<Epic.OnlineServices.Achievements.PlayerAchievement>>)+126]
						num4 = 0;
						// not recovered: Unmanaged memory load: [v945 @ X8_v69 (Il2CppClass<System.Collections.Generic.IEnumerable`1<Epic.OnlineServices.Achievements.PlayerAchievement>>)+126]
						if ((nint)0 == 0)
						{
							goto IL_02c1;
						}
						// not recovered: Unmanaged memory load: [v945 @ X8_v69 (Il2CppClass<System.Collections.Generic.IEnumerable`1<Epic.OnlineServices.Achievements.PlayerAchievement>>)+90]
						object obj7 = (nint)0 + (nint)8;
						bool flag9 = flag10;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v1102 @ X10_v38-8]
							double num5 = 0.0 - (double)obj6;
							// not recovered: Unmanaged memory load: [v1102 @ X10_v38-8]
							if (0 == (nint)obj6)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v945 @ X8_v69 (Il2CppClass<System.Collections.Generic.IEnumerable`1<Epic.OnlineServices.Achievements.PlayerAchievement>>)+126]
							num4 = -1;
							num5 = (double)num4 - 1.0;
							bool flag11 = num5 == 0.0;
							obj6 = obj7 + 16;
							flag10 = num4 != 1;
							flag9 = flag10;
							obj7 = obj6;
							if (flag10)
							{
								continue;
							}
							goto IL_02c1;
						}
						num4 = (nint)obj7;
						object obj8 = num3 + obj7;
						object obj9 = obj8 + 304;
						flag10 = flag9;
						obj6 = obj7;
						num2 = unchecked((nint)null);
						goto IL_1923;
					}
				}
			}
		}
		goto IL_17a9;
		IL_02c1:
		// not recovered: Method not found @186D9C8
		num2 = unchecked((nint)null);
		goto IL_1923;
		IL_1923:
		// not recovered: Unmanaged memory load: [v1178 @ X0_v128+8]
		definitionV = (DefinitionV2)0;
		// not recovered: Indirect call: [v1178 @ X0_v128] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CD4D10]
		double num6 = 0.0;
		// not recovered: Unmanaged memory load: [3CE4240]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [3CD87A0]
		object obj11 = 0;
		object obj12 = 0;
		utf8String = (Utf8String)66658304;
		object obj13 = default;
		OutOfMemoryException ex = default;
		object obj14 = default;
		object obj15 = default;
		double num7 = default;
		object obj22 = default;
		object obj27 = default;
		Utf8String utf8String2 = default;
		double num8 = default;
		double num9;
		object obj31;
		while (true)
		{
			bool flag12 = obj13 == null;
			obj = obj13;
			ex = null;
			obj14 = 0;
			obj15 = (object)(&obj);
			object obj16 = (object)(&num7);
			playerAchievement = (PlayerAchievement?)(object)0;
			num = 0.0;
			if (flag12)
			{
				break;
			}
			object obj17 = obj13;
			// not recovered: Unmanaged memory load: [v1268 @ X8_v74+126]
			num4 = 0;
			// not recovered: Unmanaged memory load: [v1268 @ X8_v74+126]
			if ((nint)0 == 0)
			{
				goto IL_05a1;
			}
			// not recovered: Unmanaged memory load: [v1268 @ X8_v74+90]
			object obj18 = (nint)0 + (nint)8;
			bool flag13 = flag10;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1345 @ X10_v33-8]
				double num5 = 0.0 - ((double*)(nint)num6)->m_value;
				// not recovered: Unmanaged memory load: [v1345 @ X10_v33-8]
				if (0.0 == ((double*)(nint)num6)->m_value)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v1268 @ X8_v74+126]
				num4 = -1;
				num5 = (double)num4 - 1.0;
				bool flag11 = num5 == 0.0;
				obj6 = obj18 + 16;
				flag10 = num4 != 1;
				flag13 = flag10;
				obj18 = obj6;
				if (flag10)
				{
					continue;
				}
				goto IL_05a1;
			}
			num4 = (nint)obj18;
			object obj19 = obj17 + obj18;
			object obj20 = obj19 + 304;
			flag10 = flag13;
			obj6 = obj18;
			goto IL_19d1;
			IL_19d1:
			// not recovered: Unmanaged memory load: [v1386 @ X0_v132+8]
			definitionV = (DefinitionV2)0;
			// not recovered: Indirect call: [v1386 @ X0_v132] (should have been resolved before IL gen)
			object obj21 = obj22 & 1;
			bool flag14 = obj21 == null;
			playerAchievement = (PlayerAchievement?)(object)0;
			num = 0.0;
			if (flag14)
			{
				goto IL_07d1;
			}
			bool flag15 = obj13 == null;
			obj = obj13;
			ex = null;
			obj14 = 0;
			obj15 = (object)(&obj);
			obj16 = (object)(&num7);
			playerAchievement = (PlayerAchievement?)(object)0;
			num = 0.0;
			if (flag15)
			{
				goto IL_17c5;
			}
			object obj23 = obj13;
			// not recovered: Unmanaged memory load: [v1413 @ X8_v78+126]
			object obj24 = 0;
			// not recovered: Unmanaged memory load: [v1413 @ X8_v78+126]
			if ((nint)0 == 0)
			{
				goto IL_071c;
			}
			// not recovered: Unmanaged memory load: [v1413 @ X8_v78+90]
			object obj25 = (nint)0 + (nint)8;
			bool flag16 = flag10;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1461 @ X10_v28-8]
				double num5 = 0.0 - (double)obj10;
				// not recovered: Unmanaged memory load: [v1461 @ X10_v28-8]
				if (0 == (nint)obj10)
				{
					break;
				}
				obj24--;
				num5 = (double)obj24 - 1.0;
				bool flag11 = num5 == 0.0;
				obj6 = obj25 + 16;
				flag10 = (nint)obj24 != 1;
				flag16 = flag10;
				obj25 = obj6;
				if (flag10)
				{
					continue;
				}
				goto IL_071c;
			}
			object obj26 = obj23 + obj25;
			obj27 = obj26 + 304;
			flag10 = flag16;
			obj6 = obj25;
			goto IL_1a6a;
			IL_1a6a:
			num4 = (nint)obj27;
			// not recovered: Indirect call: [v1481 @ X0_v136] (should have been resolved before IL gen)
			object obj28 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref num7, 1));
			// not recovered: Method not found @3AE3D60
			utf8String = definition.AchievementId__BackingField;
			bool flag17 = obj12 == null;
			object obj29 = !flag17;
			if (obj29 == null)
			{
				obj12 = 1;
			}
			bool flag18 = (Utf8String)num7 == utf8String;
			bool flag19 = !flag18;
			num2 = unchecked((nint)null);
			definitionV = (DefinitionV2)utf8String;
			if (flag19)
			{
				continue;
			}
			object obj30 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref utf8String2, 8));
			// not recovered: Method not found @3AE3D60
			PlayerAchievement? playerAchievement2 = (PlayerAchievement)(&utf8String2);
			// not recovered: Method not found @3AE3D60
			num8 = 0.0;
			num2 = 88;
			num = 0.0;
			definitionV = (DefinitionV2)(&num7);
			goto IL_07d1;
			IL_07d1:
			obj = obj13;
			ex = null;
			obj14 = 0;
			obj15 = (object)(&obj);
			num9 = num8;
			obj16 = (object)(&num7);
			obj31 = 6;
			goto IL_1c6b;
			IL_071c:
			// not recovered: Method not found @186D9C8
			num2 = unchecked((nint)null);
			goto IL_1a6a;
			IL_05a1:
			// not recovered: Method not found @186D9C8
			num2 = unchecked((nint)null);
			goto IL_19d1;
		}
		goto IL_17b7;
		IL_17d3:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		goto IL_17e1;
		IL_02d5:
		Text text = definitionsDescription;
		bool flag20 = (object)definitionsDescription == null;
		obj = 0;
		num2 = unchecked((nint)null);
		playerAchievement = (PlayerAchievement?)(object)0;
		num = 0.0;
		utf8String = (Utf8String)66658304;
		if (!flag20)
		{
			// not recovered: Unmanaged memory load: [3CE4250]
			object obj32 = 0;
			num4 = (nint)text;
			definitionV = (DefinitionV2)obj32;
			// not recovered: Unmanaged memory load: [v233 @ X9_v2 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
			num2 = 0;
			// not recovered: Indirect call: [v233 @ X9_v2 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
			bool flag21 = (object)definitionsDescription == null;
			obj = 0;
			playerAchievement = (PlayerAchievement?)(object)0;
			num = 0.0;
			utf8String = (Utf8String)66658304;
			if (!flag21)
			{
				GameObject gameObject = definitionsDescription.gameObject;
				bool flag22 = (object)gameObject == null;
				obj = 0;
				playerAchievement = (PlayerAchievement?)(object)0;
				num = 0.0;
				definitionV = (DefinitionV2)0;
				utf8String = (Utf8String)66658304;
				if (!flag22)
				{
					gameObject.SetActive(value: true);
					bool flag23 = (object)unlockAchievementButton == null;
					obj = 0;
					num2 = unchecked((nint)null);
					playerAchievement = (PlayerAchievement?)(object)0;
					num = 0.0;
					definitionV = (DefinitionV2)1;
					utf8String = (Utf8String)66658304;
					if (!flag23)
					{
						unlockAchievementButton.interactable = false;
						return;
					}
				}
			}
		}
		goto IL_17a9;
		IL_17c5:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_17d3;
		IL_17b7:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_17c5;
		IL_17a9:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_17b7;
		IL_1c6b:
		object obj33 = obj15;
		if (obj15 == null)
		{
			goto IL_1b60;
		}
		object obj34 = obj33;
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj6 = 0;
		// not recovered: Unmanaged memory load: [v1191 @ X8_v45+126]
		num4 = 0;
		// not recovered: Unmanaged memory load: [v1191 @ X8_v45+126]
		if ((nint)0 == 0)
		{
			goto IL_08c8;
		}
		// not recovered: Unmanaged memory load: [v1191 @ X8_v45+90]
		object obj35 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v1283 @ X10_v9-8]
			if (0 == (nint)obj6)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v1191 @ X8_v45+126]
			num4 = -1;
			obj6 = obj35 + 16;
			bool flag24 = num4 != 1;
			obj35 = obj6;
			if (flag24)
			{
				continue;
			}
			goto IL_08c8;
		}
		num4 = (nint)obj35;
		object obj36 = obj34 + obj35;
		object obj37 = obj36 + 304;
		obj6 = obj35;
		goto IL_1bb4;
		IL_08c8:
		// not recovered: Method not found @186D9C8
		num2 = unchecked((nint)null);
		goto IL_1bb4;
		IL_1b60:
		bool flag25 = ex == null;
		object obj38 = !flag25;
		num8 = num9;
		if (obj38 != null)
		{
			goto IL_1802;
		}
		bool flag26 = obj14 == null;
		object obj39 = !flag26;
		num8 = num9;
		OutOfMemoryException ex6 = ex;
		object obj53 = default;
		string text3;
		if (obj39 == null)
		{
			if ((nint)obj31 != 6)
			{
				bool flag27 = obj31 == null;
				object obj40 = !flag27;
				if (obj40 != null)
				{
					return;
				}
			}
			if ((PlayerAchievement)playerAchievement != (PlayerAchievement)(object)0)
			{
				PlayerAchievement value = playerAchievement.Value;
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj41 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				object[] array = default;
				bool flag28 = array == null;
				num8 = num9;
				num6 = num7;
				num4 = unchecked((nint)null);
				num = num9;
				definitionV = (DefinitionV2)5;
				if (!flag28)
				{
					bool flag29 = num7 == 0.0;
					DefinitionV2 definitionV2 = (DefinitionV2)5;
					if (!flag29)
					{
						nint num10 = (nint)array;
						// not recovered: Unmanaged memory load: [v745 @ X8_v44 (Il2CppClass<System.Object[]>)+40]
						definitionV2 = (DefinitionV2)0;
						// not recovered: Method not found @1833984
						bool flag30 = ex2 == null;
						num8 = num9;
						num6 = num7;
						num4 = unchecked((nint)null);
						num = num9;
						// not recovered: Unmanaged memory load: [v745 @ X8_v44 (Il2CppClass<System.Object[]>)+40]
						definitionV = (DefinitionV2)0;
						if (flag30)
						{
							goto IL_17e1;
						}
					}
					bool flag31 = array.Length == 0;
					num8 = num9;
					num6 = num7;
					num4 = unchecked((nint)null);
					num = num9;
					definitionV = definitionV2;
					if (!flag31)
					{
						object obj42 = array + 32;
						obj42 = num7;
						// not recovered: Method not found @1833880
						bool flag32 = 0 == 0;
						DefinitionV2 definitionV3 = (DefinitionV2)num7;
						if (!flag32)
						{
							nint num11 = (nint)array;
							// not recovered: Unmanaged memory load: [v746 @ X8_v43 (Il2CppClass<System.Object[]>)+40]
							definitionV3 = (DefinitionV2)0;
							// not recovered: Method not found @1833984
							bool flag33 = ex2 == null;
							num8 = num9;
							num6 = num7;
							num4 = unchecked((nint)null);
							num = num9;
							// not recovered: Unmanaged memory load: [v746 @ X8_v43 (Il2CppClass<System.Object[]>)+40]
							definitionV = (DefinitionV2)0;
							if (flag33)
							{
								goto IL_17e1;
							}
						}
						object obj43 = array.Length & 0xFFFFFFFEL;
						bool flag34 = obj43 == null;
						num8 = num9;
						num6 = num7;
						num4 = unchecked((nint)null);
						num = num9;
						definitionV = definitionV3;
						if (!flag34)
						{
							object obj44 = array + 40;
							obj44 = 0;
							// not recovered: Method not found @1833880
							object obj45 = default;
							bool flag35 = obj45 == null;
							DefinitionV2 definitionV4 = (DefinitionV2)0;
							if (!flag35)
							{
								nint num12 = (nint)array;
								// not recovered: Unmanaged memory load: [v747 @ X8_v42 (Il2CppClass<System.Object[]>)+40]
								definitionV4 = (DefinitionV2)0;
								// not recovered: Method not found @1833984
								bool flag36 = ex2 == null;
								num8 = num9;
								num6 = num7;
								num4 = unchecked((nint)null);
								num = num9;
								// not recovered: Unmanaged memory load: [v747 @ X8_v42 (Il2CppClass<System.Object[]>)+40]
								definitionV = (DefinitionV2)0;
								if (flag36)
								{
									goto IL_17e1;
								}
							}
							bool flag37 = array.Length < 2;
							object obj46 = !flag37;
							object obj47 = array.Length - 2;
							bool flag38 = obj47 == null;
							object obj48 = ~obj46;
							object obj49 = obj48 | flag38;
							num8 = num9;
							num6 = num7;
							num4 = unchecked((nint)null);
							num = num9;
							definitionV = definitionV4;
							if (obj49 == null)
							{
								object obj50 = array + 48;
								obj50 = obj45;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CE4270]
								object obj51 = 0;
								// not recovered: Method not found @1833988
								object obj52 = default;
								bool flag39 = obj52 == null;
								DefinitionV2 definitionV5 = (DefinitionV2)(&obj15);
								if (!flag39)
								{
									nint num13 = (nint)array;
									// not recovered: Unmanaged memory load: [v748 @ X8_v41 (Il2CppClass<System.Object[]>)+40]
									definitionV5 = (DefinitionV2)0;
									// not recovered: Method not found @1833984
									bool flag40 = ex2 == null;
									obj15 = obj53;
									num8 = num9;
									num6 = num7;
									num4 = unchecked((nint)null);
									num = num9;
									// not recovered: Unmanaged memory load: [v748 @ X8_v41 (Il2CppClass<System.Object[]>)+40]
									definitionV = (DefinitionV2)0;
									if (flag40)
									{
										goto IL_17e1;
									}
								}
								object obj54 = array.Length & 0xFFFFFFFCL;
								bool flag41 = obj54 == null;
								obj15 = obj53;
								num8 = num9;
								num6 = num7;
								num4 = unchecked((nint)null);
								num = num9;
								definitionV = definitionV5;
								if (!flag41)
								{
									object obj55 = array + 56;
									obj55 = obj52;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [3CE4248]
									object obj56 = 0;
									// not recovered: Method not found @1833988
									object obj57 = default;
									bool flag42 = obj57 == null;
									DefinitionV2 definitionV6 = (DefinitionV2)(&num7);
									if (!flag42)
									{
										nint num14 = (nint)array;
										// not recovered: Unmanaged memory load: [v749 @ X8_v40 (Il2CppClass<System.Object[]>)+40]
										definitionV6 = (DefinitionV2)0;
										// not recovered: Method not found @1833984
										bool flag43 = ex2 == null;
										obj15 = obj53;
										num7 = num9;
										num8 = 0.0;
										num6 = num9;
										num4 = unchecked((nint)null);
										num = num9;
										// not recovered: Unmanaged memory load: [v749 @ X8_v40 (Il2CppClass<System.Object[]>)+40]
										definitionV = (DefinitionV2)0;
										if (flag43)
										{
											goto IL_17e1;
										}
									}
									bool flag44 = array.Length < 4;
									object obj58 = !flag44;
									object obj59 = array.Length - 4;
									bool flag45 = obj59 == null;
									object obj60 = ~obj58;
									object obj61 = obj60 | flag45;
									obj15 = obj53;
									num7 = num9;
									num8 = 0.0;
									num6 = num9;
									num4 = unchecked((nint)null);
									num = num9;
									definitionV = definitionV6;
									if (obj61 == null)
									{
										object obj62 = array + 64;
										obj62 = obj57;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [3CE4268]
										object format = 0;
										string text2 = string.Format((string)format, array);
										object obj63 = default;
										bool flag46 = obj63 == null;
										obj15 = obj53;
										num7 = num9;
										num6 = num9;
										num2 = unchecked((nint)null);
										definitionV = (DefinitionV2)array;
										text3 = text2;
										if (!flag46)
										{
											// not recovered: Unmanaged memory load: [v1393 @ stack_-188+18]
											bool flag47 = (nint)0 < (nint)1;
											obj15 = obj53;
											num7 = num9;
											num6 = num9;
											num2 = unchecked((nint)null);
											definitionV = (DefinitionV2)array;
											text3 = text2;
											if (!flag47)
											{
												// not recovered: Unmanaged memory load: [3CD4FE0]
												obj12 = 0;
												// not recovered: Unmanaged memory load: [3CE4260]
												obj11 = 0;
												// not recovered: Unmanaged memory load: [v1393 @ stack_-188+18]
												object obj64 = 0 & 0xFFFFFFFFL;
												object obj65 = obj63 + 40;
												object obj67 = default;
												object obj66 = obj67;
												object obj69 = default;
												object obj68 = obj69;
												obj15 = obj53;
												num7 = num9;
												double num16 = default;
												double num15 = num16;
												double num17 = 0.0;
												nint num18 = unchecked((nint)null);
												DefinitionV2 definitionV7 = (DefinitionV2)array;
												string text4 = text2;
												object arg = default;
												object obj72 = default;
												while (true)
												{
													bool flag48 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num17) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj64);
													object obj70 = !flag48;
													obj67 = obj66;
													obj69 = obj68;
													num8 = 0.0;
													object obj16 = obj65;
													num16 = num15;
													num6 = num17;
													num4 = unchecked((nint)null);
													num2 = num18;
													num = num9;
													definitionV = definitionV7;
													if (obj70 != null)
													{
														break;
													}
													num16 = (double)obj65;
													// not recovered: Method not found @1833988
													object obj71 = obj65 >> 32;
													// not recovered: Method not found @1833988
													object format2 = obj11;
													// not recovered: Unmanaged memory load: [v573 @ X27_v6-8]
													string text5 = string.Format((string)format2, 0, arg, obj72);
													string text6 = text4 + text5;
													// not recovered: Unmanaged memory load: [v1393 @ stack_-188+18]
													obj64 = 0;
													num6 = num17 + 1.0;
													obj16 = obj65 + 16;
													double num19 = num6;
													// not recovered: Unmanaged memory load: [v1393 @ stack_-188+18]
													bool flag49 = num19 < 0.0;
													obj67 = 0;
													obj69 = obj72;
													obj15 = obj71;
													num7 = (double)obj65;
													num2 = unchecked((nint)null);
													definitionV = (DefinitionV2)text5;
													text3 = text6;
													obj66 = 0;
													obj68 = obj72;
													obj15 = obj71;
													num7 = (double)obj65;
													obj65 = obj16;
													num15 = (double)obj16;
													num17 = num6;
													num18 = unchecked((nint)null);
													definitionV7 = (DefinitionV2)text5;
													text4 = text6;
													if (flag49)
													{
														continue;
													}
													goto IL_128c;
												}
												goto IL_17d3;
											}
										}
										goto IL_128c;
									}
								}
							}
						}
					}
					goto IL_17d3;
				}
			}
			else
			{
				Text text7 = definitionsDescription;
				bool flag50 = (object)definitionsDescription == null;
				num8 = num9;
				if (!flag50)
				{
					// not recovered: Unmanaged memory load: [3CE4258]
					object obj73 = 0;
					nint num20 = (nint)text7;
					definitionV = (DefinitionV2)obj73;
					// not recovered: Unmanaged memory load: [v234 @ X9_v4 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
					num2 = 0;
					// not recovered: Indirect call: [v234 @ X9_v4 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
					bool flag51 = (object)definitionsDescription == null;
					num8 = num9;
					num4 = num20;
					if (!flag51)
					{
						GameObject gameObject2 = definitionsDescription.gameObject;
						bool flag52 = (object)gameObject2 == null;
						num8 = num9;
						num4 = num20;
						definitionV = (DefinitionV2)0;
						if (!flag52)
						{
							gameObject2.SetActive(value: true);
							bool flag53 = (object)achievementUnlockedIcon == null;
							num8 = num9;
							num4 = num20;
							num2 = unchecked((nint)null);
							definitionV = (DefinitionV2)1;
							if (!flag53)
							{
								GameObject gameObject3 = achievementUnlockedIcon.gameObject;
								bool flag54 = (object)gameObject3 == null;
								num8 = num9;
								num4 = num20;
								num2 = unchecked((nint)null);
								definitionV = (DefinitionV2)0;
								if (!flag54)
								{
									gameObject3.SetActive(value: true);
									bool flag55 = (object)achievementLockedIcon == null;
									num8 = num9;
									num4 = num20;
									num2 = unchecked((nint)null);
									definitionV = (DefinitionV2)1;
									if (!flag55)
									{
										GameObject gameObject4 = achievementLockedIcon.gameObject;
										bool flag56 = (object)gameObject4 == null;
										num8 = num9;
										num4 = num20;
										num2 = unchecked((nint)null);
										definitionV = (DefinitionV2)0;
										if (!flag56)
										{
											gameObject4.SetActive(value: true);
											return;
										}
									}
								}
							}
						}
					}
				}
			}
			goto IL_17a9;
		}
		goto IL_1810;
		IL_1810:
		// not recovered: Method not found @186C100
		if (definitionV == (DefinitionV2)(object)2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj14 = 1;
		}
		else
		{
			if (definitionV != (DefinitionV2)(object)1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj74 = default;
			ex = (OutOfMemoryException)obj74;
		}
		num9 = num8;
		obj31 = 0;
		goto IL_1c6b;
		IL_1802:
		ex6 = new OutOfMemoryException();
		goto IL_1810;
		IL_128c:
		Text text8 = definitionsDescription;
		bool flag57 = (object)definitionsDescription == null;
		num8 = 0.0;
		num4 = unchecked((nint)null);
		num = num9;
		if (!flag57)
		{
			nint num21 = (nint)text8;
			// not recovered: Unmanaged memory load: [v355 @ X8_v33 (Il2CppClass<UnityEngine.UI.Text>)+5E0]
			num4 = 0;
			// not recovered: Unmanaged memory load: [v355 @ X8_v33 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
			num2 = 0;
			// not recovered: Indirect call: [v355 @ X8_v33 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
			bool flag58 = (object)definitionsDescription == null;
			num8 = 0.0;
			num = num9;
			definitionV = (DefinitionV2)text3;
			if (!flag58)
			{
				GameObject gameObject5 = definitionsDescription.gameObject;
				bool flag59 = (object)gameObject5 == null;
				num8 = 0.0;
				num = num9;
				definitionV = (DefinitionV2)0;
				if (!flag59)
				{
					gameObject5.SetActive(value: true);
					bool flag60 = (object)achievementUnlockedIcon == null;
					num8 = 0.0;
					num2 = unchecked((nint)null);
					num = num9;
					definitionV = (DefinitionV2)1;
					if (!flag60)
					{
						GameObject gameObject6 = achievementUnlockedIcon.gameObject;
						bool flag61 = (object)gameObject6 == null;
						num8 = 0.0;
						num2 = unchecked((nint)null);
						num = num9;
						definitionV = (DefinitionV2)0;
						if (!flag61)
						{
							double num22 = (double)obj53 - 1.0;
							bool flag62 = num22 < 0.0;
							bool flag63 = !flag62;
							gameObject6.SetActive(flag63);
							bool flag64 = (object)achievementLockedIcon == null;
							num8 = 0.0;
							num2 = unchecked((nint)null);
							num = 1.0;
							definitionV = (DefinitionV2)flag63;
							if (!flag64)
							{
								GameObject gameObject7 = achievementLockedIcon.gameObject;
								bool flag65 = (object)gameObject7 == null;
								num8 = 0.0;
								num2 = unchecked((nint)null);
								num = 1.0;
								definitionV = (DefinitionV2)0;
								if (!flag65)
								{
									double num23 = (double)obj53 - 1.0;
									bool flag66 = num23 < 0.0;
									gameObject7.SetActive(flag66);
									bool flag67 = (object)unlockAchievementButton == null;
									num8 = 0.0;
									num2 = unchecked((nint)null);
									num = 1.0;
									definitionV = (DefinitionV2)flag66;
									if (!flag67)
									{
										double num24 = (double)obj53 - 1.0;
										bool interactable = num24 < 0.0;
										unlockAchievementButton.interactable = interactable;
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_17a9;
		IL_17e1:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex7 = new ArgumentNullException();
		definitionV = (DefinitionV2)0;
		goto IL_1802;
		IL_1bb4:
		// not recovered: Unmanaged memory load: [v1327 @ X0_v77+8]
		definitionV = (DefinitionV2)0;
		// not recovered: Indirect call: [v1327 @ X0_v77] (should have been resolved before IL gen)
		goto IL_1b60;
	}

	[Token(Token = "0x60002EA")]
	[Address(RVA = "0x1C2CC20", Offset = "0x1C28C20", Length = "0x328")]
	private unsafe void DisplayAchievementDefinition(DefinitionV2 definition)
	{
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object[] array = default;
		bool flag = array == null;
		bool flag2 = true;
		bool flag4;
		string text2;
		NullReferenceException ex = default;
		if (!flag)
		{
			bool flag3 = (object)definition.AchievementId__BackingField == null;
			flag4 = true;
			if (!flag3)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v173 @ X8_v33 (Il2CppClass<System.Object[]>)+40]
				flag4 = false;
				// not recovered: Method not found @1833984
				bool flag5 = ex == null;
				// not recovered: Unmanaged memory load: [v173 @ X8_v33 (Il2CppClass<System.Object[]>)+40]
				flag2 = false;
				if (flag5)
				{
					goto IL_091a;
				}
			}
			if (array.Length != 0)
			{
				object obj2 = array + 32;
				obj2 = definition.AchievementId__BackingField;
				// not recovered: Method not found @1833880
				bool flag6 = (object)definition.UnlockedDisplayName__BackingField == null;
				flag4 = (byte)(int)definition.AchievementId__BackingField != 0;
				if (!flag6)
				{
					nint num2 = (nint)array;
					// not recovered: Unmanaged memory load: [v247 @ X8_v32 (Il2CppClass<System.Object[]>)+40]
					flag4 = false;
					// not recovered: Method not found @1833984
					bool flag7 = ex == null;
					// not recovered: Unmanaged memory load: [v247 @ X8_v32 (Il2CppClass<System.Object[]>)+40]
					flag2 = false;
					if (flag7)
					{
						goto IL_091a;
					}
				}
				object obj3 = array.Length & 0xFFFFFFFEL;
				if (obj3 != null)
				{
					object obj4 = array + 40;
					obj4 = definition.UnlockedDisplayName__BackingField;
					// not recovered: Method not found @1833880
					bool flag8 = (object)definition.UnlockedDescription__BackingField == null;
					flag4 = (byte)(int)definition.UnlockedDisplayName__BackingField != 0;
					if (!flag8)
					{
						nint num3 = (nint)array;
						// not recovered: Unmanaged memory load: [v248 @ X8_v31 (Il2CppClass<System.Object[]>)+40]
						flag4 = false;
						// not recovered: Method not found @1833984
						bool flag9 = ex == null;
						// not recovered: Unmanaged memory load: [v248 @ X8_v31 (Il2CppClass<System.Object[]>)+40]
						flag2 = false;
						if (flag9)
						{
							goto IL_091a;
						}
					}
					bool flag10 = array.Length < 2;
					object obj5 = !flag10;
					object obj6 = array.Length - 2;
					bool flag11 = obj6 == null;
					object obj7 = ~obj5;
					object obj8 = obj7 | flag11;
					if (obj8 == null)
					{
						object obj9 = array + 48;
						obj9 = definition.UnlockedDescription__BackingField;
						// not recovered: Method not found @1833880
						bool flag12 = (object)definition.LockedDisplayName__BackingField == null;
						flag4 = (byte)(int)definition.UnlockedDescription__BackingField != 0;
						if (!flag12)
						{
							nint num4 = (nint)array;
							// not recovered: Unmanaged memory load: [v249 @ X8_v30 (Il2CppClass<System.Object[]>)+40]
							flag4 = false;
							// not recovered: Method not found @1833984
							bool flag13 = ex == null;
							// not recovered: Unmanaged memory load: [v249 @ X8_v30 (Il2CppClass<System.Object[]>)+40]
							flag2 = false;
							if (flag13)
							{
								goto IL_091a;
							}
						}
						object obj10 = array.Length & 0xFFFFFFFCL;
						if (obj10 != null)
						{
							object obj11 = array + 56;
							obj11 = definition.LockedDisplayName__BackingField;
							// not recovered: Method not found @1833880
							bool flag14 = (object)definition.LockedDescription__BackingField == null;
							flag4 = (byte)(int)definition.LockedDisplayName__BackingField != 0;
							if (!flag14)
							{
								nint num5 = (nint)array;
								// not recovered: Unmanaged memory load: [v250 @ X8_v29 (Il2CppClass<System.Object[]>)+40]
								flag4 = false;
								// not recovered: Method not found @1833984
								bool flag15 = ex == null;
								// not recovered: Unmanaged memory load: [v250 @ X8_v29 (Il2CppClass<System.Object[]>)+40]
								flag2 = false;
								if (flag15)
								{
									goto IL_091a;
								}
							}
							bool flag16 = array.Length < 4;
							object obj12 = !flag16;
							object obj13 = array.Length - 4;
							bool flag17 = obj13 == null;
							object obj14 = ~obj12;
							object obj15 = obj14 | flag17;
							if (obj15 == null)
							{
								object obj16 = array + 64;
								obj16 = definition.LockedDescription__BackingField;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CDA688]
								object obj17 = 0;
								// not recovered: Method not found @1833988
								object obj18 = default;
								bool flag18 = obj18 == null;
								object obj19 = default;
								flag4 = (byte)(&obj19) != 0;
								if (!flag18)
								{
									nint num6 = (nint)array;
									// not recovered: Unmanaged memory load: [v251 @ X8_v28 (Il2CppClass<System.Object[]>)+40]
									flag4 = false;
									// not recovered: Method not found @1833984
									bool flag19 = ex == null;
									// not recovered: Unmanaged memory load: [v251 @ X8_v28 (Il2CppClass<System.Object[]>)+40]
									flag2 = false;
									if (flag19)
									{
										goto IL_091a;
									}
								}
								bool flag20 = array.Length < 5;
								object obj20 = !flag20;
								object obj21 = array.Length - 5;
								bool flag21 = obj21 == null;
								object obj22 = ~obj20;
								object obj23 = obj22 | flag21;
								if (obj23 == null)
								{
									// not recovered: Unmanaged memory load: [3CE4230]
									object format = 0;
									object obj24 = array + 72;
									obj24 = obj18;
									// not recovered: Method not found @1833880
									string text = string.Format((string)format, array);
									StatThresholds[] array2 = definition.StatThresholds__BackingField;
									bool flag22 = definition.StatThresholds__BackingField == null;
									nint num7 = unchecked((nint)null);
									flag2 = (byte)(int)array != 0;
									text2 = text;
									if (!flag22)
									{
										bool flag23 = array2.Length < 1;
										num7 = unchecked((nint)null);
										flag2 = (byte)(int)array != 0;
										text2 = text;
										if (!flag23)
										{
											// not recovered: Unmanaged memory load: [3CD4FE0]
											object obj25 = 0;
											// not recovered: Unmanaged memory load: [3CE4228]
											object format2 = 0;
											object obj26 = array2.Length & 0xFFFFFFFFL;
											object obj27 = definition.StatThresholds__BackingField + 40;
											object obj29 = default;
											object obj28 = obj29;
											nint num8 = unchecked((nint)null);
											object obj30 = 0;
											flag4 = (byte)(int)array != 0;
											object arg = default;
											while (true)
											{
												bool flag24 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj30) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj26);
												object obj31 = !flag24;
												obj29 = obj28;
												num7 = num8;
												if (obj31 != null)
												{
													break;
												}
												// not recovered: Method not found @1833988
												// not recovered: Unmanaged memory load: [v267 @ X26_v7-8]
												string text3 = string.Format((string)format2, 0, arg);
												string text4 = text + text3;
												obj26 = array2.Length;
												obj30++;
												obj27 += 16;
												bool flag25 = (nint)obj30 < array2.Length;
												obj29 = 0;
												num7 = unchecked((nint)null);
												flag2 = (byte)(int)text3 != 0;
												text2 = text4;
												obj28 = 0;
												object obj32 = obj27;
												num8 = unchecked((nint)null);
												flag4 = (byte)(int)text3 != 0;
												if (flag25)
												{
													continue;
												}
												goto IL_0756;
											}
											goto IL_08f6;
										}
									}
									goto IL_0756;
								}
							}
						}
					}
				}
			}
			goto IL_08f6;
		}
		goto IL_090c;
		IL_08f6:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		flag2 = flag4;
		goto IL_090c;
		IL_091a:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_0756:
		Text text5 = definitionsDescription;
		if ((object)definitionsDescription != null)
		{
			nint num9 = (nint)text5;
			// not recovered: Unmanaged memory load: [v162 @ X8_v21 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
			nint num7 = 0;
			// not recovered: Indirect call: [v162 @ X8_v21 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
			bool flag26 = (object)definitionsDescription == null;
			flag2 = (byte)(int)text2 != 0;
			if (!flag26)
			{
				GameObject gameObject = definitionsDescription.gameObject;
				bool flag27 = (object)gameObject == null;
				flag2 = false;
				if (!flag27)
				{
					gameObject.SetActive(value: true);
					bool flag28 = (object)achievementUnlockedIcon == null;
					num7 = unchecked((nint)null);
					flag2 = true;
					if (!flag28)
					{
						GameObject gameObject2 = achievementUnlockedIcon.gameObject;
						bool flag29 = (object)gameObject2 == null;
						num7 = unchecked((nint)null);
						flag2 = false;
						if (!flag29)
						{
							gameObject2.SetActive(value: true);
							bool flag30 = (object)achievementLockedIcon == null;
							num7 = unchecked((nint)null);
							flag2 = true;
							if (!flag30)
							{
								GameObject gameObject3 = achievementLockedIcon.gameObject;
								bool flag31 = (object)gameObject3 == null;
								num7 = unchecked((nint)null);
								flag2 = false;
								if (!flag31)
								{
									gameObject3.SetActive(value: true);
									return;
								}
							}
						}
					}
				}
			}
		}
		goto IL_090c;
		IL_090c:
		ex = new NullReferenceException();
		goto IL_091a;
	}

	[Token(Token = "0x60002EB")]
	[Address(RVA = "0x1C2D854", Offset = "0x1C29854", Length = "0xF0")]
	public UIAchievementsMenu()
	{
		// not recovered: Unmanaged memory load: [3CE4278]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4288]
		object obj2 = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj3 = this + 136;
		obj3 = list;
		// not recovered: Method not found @1833880
		displayIndex = -1;
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj4 = this + 152;
		obj4 = list2;
		// not recovered: Method not found @1833880
		((MonoBehaviour)this)._002Ector();
		base.RequiresAuthentication__BackingField = true;
	}
}
