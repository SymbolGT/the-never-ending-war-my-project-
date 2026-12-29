using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Epic.OnlineServices;
using Epic.OnlineServices.Leaderboards;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200009E")]
public class UILeaderboardMenu : SampleMenu
{
	[Token(Token = "0x200009F")]
	private enum LeaderboardGroup
	{
		[Token(Token = "0x40002CD")]
		Global,
		[Token(Token = "0x40002CE")]
		Friends
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x20000A0")]
	private struct _003CIngestStatOnClick_003Ed__27 : IAsyncStateMachine
	{
		[Token(Token = "0x40002CF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40002D0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40002D1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public UILeaderboardMenu _003C_003E4__this;

		[Token(Token = "0x40002D2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60003F4")]
		[Address(RVA = "0x1C3B5B0", Offset = "0x1C375B0", Length = "0x388")]
		private unsafe void MoveNext()
		{
			MonoBehaviour monoBehaviour = _003C_003E4__this;
			TaskAwaiter awaiter2 = default;
			nint num = default;
			if (_003C_003E1__state != 0)
			{
				if ((object)_003C_003E4__this != null)
				{
					// not recovered: Unmanaged memory load: [v38 @ X20_v2 (UnityEngine.MonoBehaviour)+60]
					object obj = 0;
					// not recovered: Unmanaged memory load: [v38 @ X20_v2 (UnityEngine.MonoBehaviour)+60]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v53 @ X8_v23+30]
						object obj2 = 0;
						// not recovered: Unmanaged memory load: [v53 @ X8_v23+30]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v79 @ X8_v24+180]
							object message;
							if (string.IsNullOrEmpty((string)0))
							{
								// not recovered: Unmanaged memory load: [3CE4770]
								message = 0;
							}
							else
							{
								// not recovered: Unmanaged memory load: [v38 @ X20_v2 (UnityEngine.MonoBehaviour)+60]
								object obj3 = 0;
								// not recovered: Unmanaged memory load: [v38 @ X20_v2 (UnityEngine.MonoBehaviour)+60]
								bool flag = (nint)0 == 0;
								num = unchecked((nint)null);
								if (flag)
								{
									goto IL_0440;
								}
								// not recovered: Unmanaged memory load: [v131 @ X8_v26+30]
								object obj4 = 0;
								// not recovered: Unmanaged memory load: [v131 @ X8_v26+30]
								bool flag2 = (nint)0 == 0;
								num = unchecked((nint)null);
								if (flag2)
								{
									goto IL_044e;
								}
								// not recovered: Unmanaged memory load: [v153 @ X8_v27+180]
								if (int.TryParse((string)0, out var result))
								{
									// not recovered: Unmanaged memory load: [v38 @ X20_v2 (UnityEngine.MonoBehaviour)+70]
									if (string.IsNullOrEmpty((string)0))
									{
										// not recovered: Unmanaged memory load: [3CE4778]
										object message2 = 0;
										Debug.LogError(message2);
										goto IL_02a7;
									}
									StatsService instance = StatsService.Instance;
									bool flag3 = instance == null;
									int num2 = 0;
									num = unchecked((nint)null);
									if (flag3)
									{
										goto IL_045c;
									}
									// not recovered: Unmanaged memory load: [v38 @ X20_v2 (UnityEngine.MonoBehaviour)+70]
									Task task = instance.IngestStatAsync((string)0, result);
									bool flag4 = task == null;
									object obj5 = 0;
									num2 = result;
									// not recovered: Unmanaged memory load: [v38 @ X20_v2 (UnityEngine.MonoBehaviour)+70]
									num = 0;
									if (flag4)
									{
										goto IL_046a;
									}
									TaskAwaiter awaiter = task.GetAwaiter();
									bool isCompleted = awaiter2.IsCompleted;
									bool flag5 = !isCompleted;
									object obj6 = !flag5;
									obj5 = 0;
									num2 = result;
									if (obj6 == null)
									{
										_003C_003E1__state = 0;
										object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
										obj7 = awaiter2;
										// not recovered: Method not found @1833880
										AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
										((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
										return;
									}
									goto IL_05ff;
								}
								// not recovered: Unmanaged memory load: [3CE4768]
								message = 0;
							}
							Debug.LogWarning(message);
							goto IL_02a7;
						}
						goto IL_0424;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
				}
				NullReferenceException ex2 = new NullReferenceException();
				goto IL_0424;
			}
			_003C_003Eu__1 = (TaskAwaiter)0;
			_003C_003E1__state = -1;
			awaiter2 = _003C_003Eu__1;
			goto IL_05ff;
			IL_0440:
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_044e;
			IL_0432:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_0440;
			IL_045c:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_046a;
			IL_046a:
			NullReferenceException ex6 = new NullReferenceException();
			bool flag6 = num != 1;
			NullReferenceException ex7 = ex6;
			if (!flag6)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj8 = 0;
				object obj10 = default;
				object obj9 = obj10;
				// not recovered: Method not found @1834088
				object obj12 = default;
				object obj11 = obj12 & 1;
				if (obj11 != null)
				{
					object obj13 = 0;
					object obj15 = default;
					object obj14 = (object)(&obj15);
					object obj16 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Unmanaged memory load: [v279 @ X20_v7+v261 @ X21_v3*8]
					((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj17 = obj10;
				num = 61776440;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				int num2 = 0;
				NullReferenceException ex8 = default;
				ex7 = ex8;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_044e:
			NullReferenceException ex9 = new NullReferenceException();
			goto IL_045c;
			IL_02a7:
			_003C_003E1__state = -2;
			AsyncVoidMethodBuilder asyncVoidMethodBuilder3 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder3)->SetResult();
			return;
			IL_0424:
			NullReferenceException ex10 = new NullReferenceException();
			goto IL_0432;
			IL_05ff:
			awaiter2.GetResult();
			bool flag7 = (object)_003C_003E4__this == null;
			num = unchecked((nint)null);
			if (!flag7)
			{
				object obj18 = _003C_003E4__this + 152;
				if (obj18 != null)
				{
					_003C_003E4__this.StopCoroutine((Coroutine)obj18);
				}
				UILeaderboardMenu uILeaderboardMenu = _003C_003E4__this;
				// not recovered: Unmanaged memory load: [v38 @ X20_v2 (UnityEngine.MonoBehaviour)+94]
				IEnumerator routine = uILeaderboardMenu.RefreshCurrentLeaderboardAfterWait(0f);
				Coroutine coroutine = _003C_003E4__this.StartCoroutine(routine);
				obj18 = coroutine;
				// not recovered: Method not found @1833880
				goto IL_02a7;
			}
			goto IL_0432;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60003F5")]
		[Address(RVA = "0x1C3B938", Offset = "0x1C37938", Length = "0xC")]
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

	[CompilerGenerated]
	[Token(Token = "0x20000A1")]
	private sealed class _003CRefreshCurrentLeaderboardAfterWait_003Ed__32 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40002D3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40002D4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40002D5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public float secondsToWait;

		[Token(Token = "0x40002D6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public UILeaderboardMenu _003C_003E4__this;

		[Token(Token = "0x17000026")]
		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x60003F9")]
			[Address(RVA = "0x1C3BAC4", Offset = "0x1C37AC4", Length = "0x8")]
			get
			{
				return _003C_003E2__current;
			}
		}

		[Token(Token = "0x17000027")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x60003FB")]
			[Address(RVA = "0x1C3BB04", Offset = "0x1C37B04", Length = "0x8")]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x60003F6")]
		[Address(RVA = "0x1C3B51C", Offset = "0x1C3751C", Length = "0x28")]
		public _003CRefreshCurrentLeaderboardAfterWait_003Ed__32(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		[Token(Token = "0x60003F7")]
		[Address(RVA = "0x1C3B944", Offset = "0x1C37944", Length = "0x4")]
		void IDisposable.Dispose()
		{
		}

		[Token(Token = "0x60003F8")]
		[Address(RVA = "0x1C3B948", Offset = "0x1C37948", Length = "0x17C")]
		private bool MoveNext()
		{
			if (_003C_003E1__state != 1)
			{
				bool flag = _003C_003E1__state == 0;
				object obj = !flag;
				if (obj == null)
				{
					_003C_003E1__state = -1;
					bool flag2 = secondsToWait < 0f;
					object obj2 = !flag2;
					bool flag3 = secondsToWait == 0f;
					object obj3 = ~obj2;
					object obj4 = obj3 | flag3;
					if (obj4 == null)
					{
						// not recovered: Unmanaged memory load: [3CE28B8]
						object obj5 = 0;
						// not recovered: Method not found @1833988
						// not recovered: Unmanaged memory load: [3CE4780]
						object format = 0;
						object arg = default;
						string message = string.Format((string)format, arg);
						Debug.Log(message);
						// not recovered: Unmanaged memory load: [3CD4DC8]
						object obj6 = 0;
						WaitForSeconds waitForSeconds = new WaitForSeconds(secondsToWait);
						object obj7 = this + 24;
						obj7 = waitForSeconds;
						// not recovered: Method not found @1833880
						_ = 1;
						return true;
					}
				}
			}
			else
			{
				_003C_003E1__state = -1;
				// not recovered: Unmanaged memory load: [3CE4788]
				object message2 = 0;
				Debug.Log(message2);
				if ((object)_003C_003E4__this == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				_003C_003E4__this.RefreshCurrentSelectedLeaderboard();
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60003FA")]
		[Address(RVA = "0x1C3BACC", Offset = "0x1C37ACC", Length = "0x38")]
		void IEnumerator.Reset()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}
	}

	[Header("Leaderboard UI")]
	[Token(Token = "0x40002BE")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
	public GameObject LeaderboardDefinitionsContentParent;

	[Token(Token = "0x40002BF")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
	public GameObject UIFileNameEntryPrefab;

	[Token(Token = "0x40002C0")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
	public Text CurrentSelectedLeaderboardTxt;

	[Token(Token = "0x40002C1")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x50")]
	public GameObject LeaderboardEntriesContentParent;

	[Token(Token = "0x40002C2")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x58")]
	public GameObject UILeaderboardEntryPrefab;

	[Token(Token = "0x40002C3")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x60")]
	public UIConsoleInputField ingestStatValueInput;

	[Token(Token = "0x40002C4")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x68")]
	private string currentSelectedDefinitionLeaderboardId;

	[Token(Token = "0x40002C5")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x70")]
	private string currentSelectedDefinitionStatName;

	[Token(Token = "0x40002C6")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x78")]
	private LeaderboardGroup currentGroup;

	[Token(Token = "0x40002C7")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x80")]
	private EOSLeaderboardManager LeaderboardManager;

	[Token(Token = "0x40002C8")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x88")]
	private EOSFriendsManager PlayerManager;

	[Token(Token = "0x40002C9")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x90")]
	public float SecondsBetweenLeaderboardRefreshes;

	[Token(Token = "0x40002CA")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x94")]
	public float SecondsAfterStatIngestedToRefresh;

	[CompilerGenerated]
	[Token(Token = "0x40002CB")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x98")]
	private Coroutine refreshLeaderboardCoroutine__BackingField;

	[Token(Token = "0x17000025")]
	private Coroutine refreshLeaderboardCoroutine
	{
		[CompilerGenerated]
		[Token(Token = "0x60003E2")]
		[Address(RVA = "0x1C38B78", Offset = "0x1C34B78", Length = "0x8")]
		get
		{
			return refreshLeaderboardCoroutine__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60003E3")]
		[Address(RVA = "0x1C38B80", Offset = "0x1C34B80", Length = "0x8")]
		set
		{
			object obj = this + 152;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60003E4")]
	[Address(RVA = "0x1C38B88", Offset = "0x1C34B88", Length = "0xF0")]
	private void Start()
	{
		object obj3 = default;
		object obj6 = default;
		while (true)
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CE4568]
			object obj = 0;
			// not recovered: Method not found @207FFB0
			object obj2 = this + 136;
			obj2 = obj3;
			// not recovered: Method not found @1833880
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CE4688]
			object obj4 = 0;
			// not recovered: Method not found @207FFB0
			object obj5 = this + 128;
			obj5 = obj6;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v72 @ X19_v3-38]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [3CE4690]
			object obj8 = 0;
			object obj9 = obj7;
			object obj10 = obj8;
			// not recovered: Unmanaged memory load: [v85 @ X9_v1+5E8]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v85 @ X9_v1+5E0]
			object obj12 = 0;
			// not recovered: Indirect jump: v81 @ X3_v1 (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x60003E5")]
	[Address(RVA = "0x1C38C78", Offset = "0x1C34C78", Length = "0xAC")]
	protected override void OnDestroy()
	{
		base.OnDestroy();
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		instance.RemoveManager<T>();
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		instance2.RemoveManager<T>();
	}

	[Token(Token = "0x60003E6")]
	[Address(RVA = "0x1C38D24", Offset = "0x1C34D24", Length = "0x178")]
	private void DefinitionListOnClick(string leaderboardId)
	{
		object obj = this + 104;
		obj = leaderboardId;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v40 @ X21_v3+18]
		bool flag = (nint)0 == 0;
		string text = leaderboardId;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v40 @ X21_v3+18]
			Definition? cachedDefinitionFromId = ((EOSLeaderboardManager)0).GetCachedDefinitionFromId(leaderboardId);
			object obj2 = default;
			if (obj2 != null)
			{
				Utf8String utf8String = default;
				string text2 = utf8String;
				object obj3 = this + 112;
				obj3 = text2;
				// not recovered: Method not found @1833880
				SetCurrentLeaderboardDescription();
				ShowGlobalOnClick();
				return;
			}
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj4 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object[] array = default;
			bool flag2 = array == null;
			nint num = unchecked((nint)null);
			text = (string)1;
			if (!flag2)
			{
				bool flag3 = leaderboardId == null;
				string text3 = (string)1;
				if (!flag3)
				{
					nint num2 = (nint)array;
					// not recovered: Unmanaged memory load: [v104 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
					text3 = (string)0;
					// not recovered: Method not found @1833984
					bool flag4 = ex == null;
					num = unchecked((nint)null);
					// not recovered: Unmanaged memory load: [v104 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
					text = (string)0;
					if (flag4)
					{
						goto IL_01d4;
					}
				}
				bool flag5 = array.Length == 0;
				num = unchecked((nint)null);
				text = text3;
				if (!flag5)
				{
					object obj5 = array + 32;
					obj5 = leaderboardId;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE46A0]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
					return;
				}
				goto IL_01c6;
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_01c6;
		IL_01c6:
		ex = new IndexOutOfRangeException();
		goto IL_01d4;
		IL_01d4:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x60003E7")]
	[Address(RVA = "0x1C3916C", Offset = "0x1C3516C", Length = "0x9B8")]
	private unsafe void QueryRanksCompleted(Result result)
	{
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4D60]
		ArgumentNullException ex = (ArgumentNullException)0;
		IEnumerator enumerator2;
		Result result2 = default;
		IEnumerator enumerator4;
		ArgumentNullException ex5 = default;
		object obj18 = default;
		object obj19 = default;
		int num;
		List<LeaderboardRecord>.Enumerator enumerator;
		List<LeaderboardRecord>.Enumerator enumerator3;
		Result result3;
		IndexOutOfRangeException ex2 = default;
		nint num3;
		if (result != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj2 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag = array == null;
			num = 0;
			enumerator = (List<LeaderboardRecord>.Enumerator)0;
			enumerator2 = null;
			List<LeaderboardRecord> list = null;
			enumerator3 = (List<LeaderboardRecord>.Enumerator)0;
			result2 = result;
			result3 = (Result)(int)(&result2);
			if (!flag)
			{
				object obj3 = default;
				bool flag2 = obj3 == null;
				Result result4 = (Result)(int)(&result2);
				if (!flag2)
				{
					nint num2 = (nint)array;
					// not recovered: Unmanaged memory load: [v487 @ X8_v109 (Il2CppClass<System.Object[]>)+40]
					result4 = Result.Success;
					// not recovered: Method not found @1833984
					bool flag3 = ex2 == null;
					num = 0;
					enumerator = (List<LeaderboardRecord>.Enumerator)0;
					enumerator2 = null;
					list = null;
					enumerator3 = (List<LeaderboardRecord>.Enumerator)0;
					result2 = result;
					// not recovered: Unmanaged memory load: [v487 @ X8_v109 (Il2CppClass<System.Object[]>)+40]
					result3 = Result.Success;
					if (flag3)
					{
						goto IL_1647;
					}
				}
				bool flag4 = array.Length == 0;
				num = 0;
				enumerator = (List<LeaderboardRecord>.Enumerator)0;
				enumerator2 = null;
				list = null;
				enumerator3 = (List<LeaderboardRecord>.Enumerator)0;
				result2 = result;
				result3 = result4;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [3CE46E0]
					object format = 0;
					object obj4 = array + 32;
					obj4 = obj3;
					// not recovered: Method not found @1833880
					Debug.LogErrorFormat((string)format, array);
					goto IL_01c2;
				}
				goto IL_1639;
			}
		}
		else
		{
			bool flag5 = LeaderboardManager == null;
			num = 0;
			enumerator = (List<LeaderboardRecord>.Enumerator)0;
			enumerator2 = null;
			List<LeaderboardRecord> list = null;
			enumerator3 = (List<LeaderboardRecord>.Enumerator)0;
			result3 = result;
			if (!flag5)
			{
				if (!LeaderboardManager.GetCachedLeaderboardRecords(out list))
				{
					return;
				}
				// not recovered: Unknown call target operand: "SzArrayNew"
				bool flag6 = list == null;
				num = 0;
				enumerator = (List<LeaderboardRecord>.Enumerator)0;
				enumerator2 = null;
				enumerator3 = (List<LeaderboardRecord>.Enumerator)0;
				num3 = unchecked((nint)null);
				result3 = Result.NoConnection;
				if (!flag6)
				{
					// not recovered: Unmanaged memory load: [3CD4FE0]
					object obj5 = 0;
					// not recovered: Method not found @1833988
					object[] array2 = default;
					bool flag7 = array2 == null;
					num = 0;
					enumerator = (List<LeaderboardRecord>.Enumerator)0;
					enumerator2 = null;
					enumerator3 = (List<LeaderboardRecord>.Enumerator)0;
					num3 = unchecked((nint)null);
					// not recovered: Unmanaged memory load: [v188 @ stack_-68_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+18]
					result2 = Result.Success;
					result3 = (Result)(int)(&result2);
					if (!flag7)
					{
						object[] array3 = default;
						bool flag8 = array3 == null;
						Result result5 = (Result)(int)(&result2);
						if (!flag8)
						{
							nint num4 = (nint)array2;
							// not recovered: Unmanaged memory load: [v488 @ X8_v104 (Il2CppClass<System.Object[]>)+40]
							result5 = Result.Success;
							// not recovered: Method not found @1833984
							bool flag9 = ex2 == null;
							num = 0;
							enumerator = (List<LeaderboardRecord>.Enumerator)0;
							enumerator2 = null;
							enumerator3 = (List<LeaderboardRecord>.Enumerator)0;
							num3 = unchecked((nint)null);
							// not recovered: Unmanaged memory load: [v188 @ stack_-68_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+18]
							result2 = Result.Success;
							// not recovered: Unmanaged memory load: [v488 @ X8_v104 (Il2CppClass<System.Object[]>)+40]
							result3 = Result.Success;
							if (flag9)
							{
								goto IL_1647;
							}
						}
						bool flag10 = array2.Length == 0;
						num = 0;
						enumerator = (List<LeaderboardRecord>.Enumerator)0;
						enumerator2 = null;
						enumerator3 = (List<LeaderboardRecord>.Enumerator)0;
						num3 = unchecked((nint)null);
						// not recovered: Unmanaged memory load: [v188 @ stack_-68_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+18]
						result2 = Result.Success;
						result3 = result5;
						if (flag10)
						{
							goto IL_1639;
						}
						object obj6 = array2 + 32;
						obj6 = array3;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE46E8]
						object format2 = 0;
						Debug.LogFormat((string)format2, array2);
						bool flag11 = (object)LeaderboardEntriesContentParent == null;
						num = 0;
						enumerator = (List<LeaderboardRecord>.Enumerator)0;
						enumerator2 = null;
						enumerator3 = (List<LeaderboardRecord>.Enumerator)0;
						num3 = unchecked((nint)null);
						// not recovered: Unmanaged memory load: [v188 @ stack_-68_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+18]
						result2 = Result.Success;
						result3 = (Result)array2;
						if (!flag11)
						{
							Transform transform = LeaderboardEntriesContentParent.transform;
							bool flag12 = (object)transform == null;
							num = 0;
							enumerator = (List<LeaderboardRecord>.Enumerator)0;
							enumerator2 = null;
							enumerator3 = (List<LeaderboardRecord>.Enumerator)0;
							num3 = unchecked((nint)null);
							// not recovered: Unmanaged memory load: [v188 @ stack_-68_v11 (System.Collections.Generic.List`1<Epic.OnlineServices.Leaderboards.LeaderboardRecord>)+18]
							result2 = Result.Success;
							result3 = Result.Success;
							if (!flag12)
							{
								enumerator4 = transform.GetEnumerator();
								// not recovered: Unmanaged memory load: [3CD4D10]
								object[] array4 = (object[])0;
								// not recovered: Unmanaged memory load: [3CD4D20]
								ex = (ArgumentNullException)0;
								// not recovered: Unmanaged memory load: [3CD47C0]
								object obj2 = 0;
								object obj7 = 0;
								num3 = unchecked((nint)null);
								nint num5 = unchecked((nint)null);
								Component component = default;
								object obj21 = default;
								while (true)
								{
									if (enumerator4 == null)
									{
										goto IL_14ec;
									}
									nint num6 = (nint)enumerator4;
									// not recovered: Unmanaged memory load: [v1080 @ X8_v41 (Il2CppClass<System.Collections.IEnumerator>)+126]
									object obj8 = 0;
									// not recovered: Unmanaged memory load: [v1080 @ X8_v41 (Il2CppClass<System.Collections.IEnumerator>)+126]
									if ((nint)0 == 0)
									{
										goto IL_0689;
									}
									// not recovered: Unmanaged memory load: [v1080 @ X8_v41 (Il2CppClass<System.Collections.IEnumerator>)+90]
									object obj9 = (nint)0 + (nint)8;
									object obj10;
									while (true)
									{
										// not recovered: Unmanaged memory load: [v1220 @ X10_v45-8]
										if (0 == (nint)array4)
										{
											break;
										}
										obj8--;
										obj10 = obj9 + 16;
										bool flag13 = (nint)obj8 != 1;
										obj9 = obj10;
										if (flag13)
										{
											continue;
										}
										goto IL_0689;
									}
									object obj11 = num6 + obj9;
									object obj12 = obj11 + 304;
									obj10 = obj9;
									goto IL_184e;
									IL_18b8:
									// not recovered: Unmanaged memory load: [v1599 @ X0_v168+8]
									num5 = 0;
									// not recovered: Indirect call: [v1599 @ X0_v168] (should have been resolved before IL gen)
									if ((object)component != null)
									{
										num5 = (nint)ex;
										nint num7 = (nint)component;
										// not recovered: Unmanaged memory load: [v1677 @ X8_v95 (Il2CppClass<UnityEngine.Component>)+128]
										obj10 = 0;
										// not recovered: Unmanaged memory load: [v1677 @ X8_v95 (Il2CppClass<UnityEngine.Component>)+128]
										nint num8 = 0;
										// not recovered: Unmanaged memory load: [v1362 @ X1_v37 (Il2CppClass<System.ArgumentNullException>)+128]
										bool flag14 = num8 < 0;
										object obj13 = !flag14;
										object obj14 = ~obj13;
										if (obj14 == null)
										{
											// not recovered: Unmanaged memory load: [v1677 @ X8_v95 (Il2CppClass<UnityEngine.Component>)+A8]
											nint num9 = 0;
											// not recovered: Unmanaged memory load: [v1362 @ X1_v37 (Il2CppClass<System.ArgumentNullException>)+128]
											object obj15 = num9 + 0;
											// not recovered: Unmanaged memory load: [v1756 @ X8_v98-8]
											if (0 == num5)
											{
												GameObject obj16 = component.gameObject;
												bool flag15 = obj7 == null;
												object obj17 = !flag15;
												if (obj17 == null)
												{
													obj7 = 1;
												}
												UnityEngine.Object.Destroy(obj16);
												num5 = unchecked((nint)null);
												continue;
											}
										}
										InvalidCastException ex3 = new InvalidCastException();
										goto IL_14ec;
									}
									goto IL_1508;
									IL_1508:
									NullReferenceException ex4 = new NullReferenceException();
									num = 0;
									enumerator = (List<LeaderboardRecord>.Enumerator)0;
									ex5 = null;
									obj18 = (object)(&obj19);
									enumerator3 = (List<LeaderboardRecord>.Enumerator)0;
									result2 = (Result)(int)(&enumerator2);
									IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
									IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
									object[] array5 = (object[])num5;
									NullReferenceException ex8 = new NullReferenceException();
									IndexOutOfRangeException ex9 = new IndexOutOfRangeException();
									IndexOutOfRangeException ex10 = new IndexOutOfRangeException();
									NullReferenceException ex11 = new NullReferenceException();
									NullReferenceException ex12 = new NullReferenceException();
									// not recovered: Method not found @1833D8C
									ArgumentNullException ex13 = new ArgumentNullException();
									nint num10 = unchecked((nint)null);
									// not recovered: Method not found @1833D8C
									ArgumentNullException ex14 = new ArgumentNullException();
									object[] array6 = null;
									// not recovered: Method not found @1833D8C
									ArgumentNullException ex15 = new ArgumentNullException();
									nint num11 = unchecked((nint)null);
									// not recovered: Method not found @1833D8C
									ArgumentNullException ex16 = new ArgumentNullException();
									result3 = Result.Success;
									goto IL_162b;
									IL_14fa:
									NullReferenceException ex17 = new NullReferenceException();
									goto IL_1508;
									IL_14ec:
									NullReferenceException ex18 = new NullReferenceException();
									goto IL_14fa;
									IL_0689:
									// not recovered: Method not found @186D9C8
									num3 = unchecked((nint)null);
									goto IL_184e;
									IL_184e:
									// not recovered: Unmanaged memory load: [v1269 @ X0_v88+8]
									num5 = 0;
									// not recovered: Indirect call: [v1269 @ X0_v88] (should have been resolved before IL gen)
									object obj20 = obj21 & 1;
									if (obj20 == null)
									{
										break;
									}
									if (enumerator4 == null)
									{
										goto IL_14fa;
									}
									nint num12 = (nint)enumerator4;
									// not recovered: Unmanaged memory load: [v1374 @ X8_v92 (Il2CppClass<System.Collections.IEnumerator>)+126]
									object obj22 = 0;
									// not recovered: Unmanaged memory load: [v1374 @ X8_v92 (Il2CppClass<System.Collections.IEnumerator>)+126]
									if ((nint)0 == 0)
									{
										goto IL_077e;
									}
									// not recovered: Unmanaged memory load: [v1374 @ X8_v92 (Il2CppClass<System.Collections.IEnumerator>)+90]
									object obj23 = (nint)0 + (nint)8;
									while (true)
									{
										// not recovered: Unmanaged memory load: [v1514 @ X10_v40-8]
										if (0 == (nint)array4)
										{
											break;
										}
										obj22--;
										obj10 = obj23 + 16;
										bool flag16 = (nint)obj22 != 1;
										obj23 = obj10;
										if (flag16)
										{
											continue;
										}
										goto IL_077e;
									}
									object obj24 = obj23 + 1;
									object obj25 = num12 + obj24;
									object obj26 = obj25 + 304;
									obj10 = obj23;
									goto IL_18b8;
									IL_077e:
									// not recovered: Method not found @186D9C8
									num3 = 1;
									goto IL_18b8;
								}
								Result result6 = (Result)(int)(&enumerator2);
								// not recovered: Unmanaged memory load: [3CD4D08]
								ex = (ArgumentNullException)0;
								result3 = (Result)ex;
								// not recovered: Method not found @1833984
								object obj27 = (object)(&obj19);
								object obj28 = default;
								obj27 = obj28;
								if (obj28 == null)
								{
									goto IL_191f;
								}
								object obj29 = obj28;
								// not recovered: Unmanaged memory load: [v1525 @ X8_v88+126]
								object obj30 = 0;
								// not recovered: Unmanaged memory load: [v1525 @ X8_v88+126]
								if ((nint)0 == 0)
								{
									goto IL_0954;
								}
								// not recovered: Unmanaged memory load: [v1525 @ X8_v88+90]
								object obj31 = (nint)0 + (nint)8;
								while (true)
								{
									// not recovered: Unmanaged memory load: [v1698 @ X10_v33-8]
									if (0 == (nint)ex)
									{
										break;
									}
									obj30--;
									object obj10 = obj31 + 16;
									bool flag17 = (nint)obj30 != 1;
									obj31 = obj10;
									if (flag17)
									{
										continue;
									}
									goto IL_0954;
								}
								object obj32 = obj29 + obj31;
								object obj33 = obj32 + 304;
								goto IL_1984;
							}
						}
					}
				}
			}
		}
		goto IL_162b;
		IL_01c2:
		object obj34 = this + 152;
		if (obj34 != null)
		{
			StopCoroutine((Coroutine)obj34);
		}
		IEnumerator routine = RefreshCurrentLeaderboardAfterWait(SecondsBetweenLeaderboardRefreshes);
		Coroutine coroutine = StartCoroutine(routine);
		refreshLeaderboardCoroutine__BackingField = coroutine;
		// not recovered: Method not found @1833880
		return;
		IL_1abf:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_1984:
		// not recovered: Unmanaged memory load: [v1763 @ X0_v162+8]
		result3 = Result.Success;
		// not recovered: Indirect call: [v1763 @ X0_v162] (should have been resolved before IL gen)
		goto IL_191f;
		IL_191f:
		num = 0;
		enumerator = (List<LeaderboardRecord>.Enumerator)0;
		ex5 = null;
		obj18 = (object)(&obj19);
		enumerator2 = enumerator4;
		enumerator3 = (List<LeaderboardRecord>.Enumerator)0;
		result2 = (Result)(int)(&enumerator2);
		goto IL_1677;
		IL_1677:
		OutOfMemoryException ex19 = new OutOfMemoryException();
		NullReferenceException ex20 = new NullReferenceException();
		NullReferenceException ex21 = new NullReferenceException();
		NullReferenceException ex22 = new NullReferenceException();
		NullReferenceException ex23 = new NullReferenceException();
		object obj35;
		NullReferenceException ex24;
		if (result3 == Result.InvalidCredentials)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			ex5 = (ArgumentNullException)1;
			obj35 = obj18;
		}
		else
		{
			bool flag18 = result3 != Result.NoConnection;
			ex24 = ex23;
			if (flag18)
			{
				goto IL_1abf;
			}
			// not recovered: Method not found @3AE3D70
			object obj36 = default;
			obj35 = obj36;
			// not recovered: Method not found @3AE3D80
			obj18 = obj36;
		}
		// not recovered: Method not found @277284C
		bool flag19 = obj35 == null;
		object obj37 = !flag19;
		ArgumentNullException ex25;
		if (obj37 == null)
		{
			result3 = Result.Success;
			ex25 = (ArgumentNullException)result2;
			object obj38 = 0;
			bool flag20 = ex5 == null;
			object obj39 = !flag20;
			if (obj39 == null)
			{
				if ((nint)obj38 != 10 && obj38 != null)
				{
					return;
				}
				goto IL_01c2;
			}
			goto IL_1668;
		}
		OutOfMemoryException ex26 = new OutOfMemoryException();
		result3 = Result.Success;
		ex24 = (NullReferenceException)(object)ex26;
		goto IL_1abf;
		IL_1647:
		// not recovered: Method not found @1833D8C
		ex25 = new ArgumentNullException();
		result3 = Result.Success;
		goto IL_1668;
		IL_1639:
		ex2 = new IndexOutOfRangeException();
		goto IL_1647;
		IL_1668:
		// not recovered: Method not found @186C100
		goto IL_1677;
		IL_162b:
		NullReferenceException ex27 = new NullReferenceException();
		goto IL_1639;
		IL_0954:
		// not recovered: Method not found @186D9C8
		num3 = unchecked((nint)null);
		goto IL_1984;
	}

	[Token(Token = "0x60003E8")]
	[Address(RVA = "0x1C39BA0", Offset = "0x1C35BA0", Length = "0x90")]
	public void RefreshDefinitionsOnClick()
	{
		if (LeaderboardManager != null)
		{
			// not recovered: Unmanaged memory load: [3CE46C0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE4700]
			object obj2 = 0;
			EOSLeaderboardManager.OnLeaderboardCallback queryDefinitionsCompleted = new EOSLeaderboardManager.OnLeaderboardCallback(this, (IntPtr)obj2);
			LeaderboardManager.QueryDefinitions(queryDefinitionsCompleted);
		}
	}

	[Token(Token = "0x60003E9")]
	[Address(RVA = "0x1C39C30", Offset = "0x1C35C30", Length = "0x574")]
	private unsafe void RefreshCachedDefinitions(Result result)
	{
		Dictionary<System.__Canon, Definition>.Enumerator enumerator2 = default;
		IEnumerator enumerator = (IEnumerator)(&enumerator2);
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		bool flag = LeaderboardManager == null;
		IEnumerator enumerator3 = null;
		Dictionary<string, Definition> LeaderboardDefinitions = null;
		GameObject gameObject = (GameObject)66658304;
		IEnumerator enumerator4;
		object obj3 = default;
		NullReferenceException ex3 = default;
		object obj13 = default;
		NullReferenceException ex4 = default;
		Result result2 = default;
		nint num;
		if (!flag)
		{
			if (!LeaderboardManager.GetCachedLeaderboardDefinitions(out LeaderboardDefinitions))
			{
				return;
			}
			bool flag2 = (object)LeaderboardDefinitionsContentParent == null;
			enumerator3 = null;
			num = unchecked((nint)null);
			result2 = (Result)(int)(&LeaderboardDefinitions);
			gameObject = (GameObject)66658304;
			if (!flag2)
			{
				Transform transform = LeaderboardDefinitionsContentParent.transform;
				bool flag3 = (object)transform == null;
				enumerator3 = null;
				num = unchecked((nint)null);
				result2 = Result.Success;
				gameObject = (GameObject)66658304;
				if (!flag3)
				{
					enumerator4 = transform.GetEnumerator();
					// not recovered: Unmanaged memory load: [3CD4D10]
					gameObject = (GameObject)0;
					// not recovered: Unmanaged memory load: [3CD4D20]
					Transform transform2 = (Transform)0;
					object obj = 0;
					object obj2 = (object)(&obj3);
					num = unchecked((nint)null);
					nint num2 = unchecked((nint)null);
					Component component = default;
					object obj15 = default;
					while (true)
					{
						if (enumerator4 == null)
						{
							goto IL_084d;
						}
						nint num3 = (nint)enumerator4;
						// not recovered: Unmanaged memory load: [v514 @ X8_v22 (Il2CppClass<System.Collections.IEnumerator>)+126]
						obj2 = 0;
						// not recovered: Unmanaged memory load: [v514 @ X8_v22 (Il2CppClass<System.Collections.IEnumerator>)+126]
						if ((nint)0 == 0)
						{
							goto IL_01b3;
						}
						// not recovered: Unmanaged memory load: [v514 @ X8_v22 (Il2CppClass<System.Collections.IEnumerator>)+90]
						object obj4 = (nint)0 + (nint)8;
						object obj5;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v630 @ X10_v33-8]
							if (0 == (nint)gameObject)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v514 @ X8_v22 (Il2CppClass<System.Collections.IEnumerator>)+126]
							obj2 = -1;
							obj5 = obj4 + 16;
							bool flag4 = (nint)obj2 != 1;
							obj4 = obj5;
							if (flag4)
							{
								continue;
							}
							goto IL_01b3;
						}
						obj2 = obj4;
						object obj6 = num3 + obj4;
						object obj7 = obj6 + 304;
						obj5 = obj4;
						goto IL_0a86;
						IL_0af0:
						// not recovered: Unmanaged memory load: [v943 @ X0_v85+8]
						result2 = Result.Success;
						// not recovered: Indirect call: [v943 @ X0_v85] (should have been resolved before IL gen)
						if ((object)component != null)
						{
							num2 = (nint)transform2;
							nint num4 = (nint)component;
							// not recovered: Unmanaged memory load: [v976 @ X8_v41 (Il2CppClass<UnityEngine.Component>)+128]
							obj5 = 0;
							// not recovered: Unmanaged memory load: [v610 @ X1_v18 (Il2CppClass<UnityEngine.Transform>)+128]
							obj2 = 0;
							// not recovered: Unmanaged memory load: [v976 @ X8_v41 (Il2CppClass<UnityEngine.Component>)+128]
							nint num5 = 0;
							// not recovered: Unmanaged memory load: [v610 @ X1_v18 (Il2CppClass<UnityEngine.Transform>)+128]
							bool flag5 = num5 < 0;
							object obj8 = !flag5;
							object obj9 = ~obj8;
							if (obj9 == null)
							{
								// not recovered: Unmanaged memory load: [v976 @ X8_v41 (Il2CppClass<UnityEngine.Component>)+A8]
								nint num6 = 0;
								// not recovered: Unmanaged memory load: [v610 @ X1_v18 (Il2CppClass<UnityEngine.Transform>)+128]
								object obj10 = num6 + 0;
								// not recovered: Unmanaged memory load: [v1010 @ X8_v44-8]
								if (0 == num2)
								{
									GameObject obj11 = component.gameObject;
									bool flag6 = obj == null;
									object obj12 = !flag6;
									if (obj12 == null)
									{
										obj = 1;
									}
									UnityEngine.Object.Destroy(obj11);
									num2 = unchecked((nint)null);
									continue;
								}
							}
							InvalidCastException ex = new InvalidCastException();
							goto IL_084d;
						}
						goto IL_0871;
						IL_0871:
						NullReferenceException ex2 = new NullReferenceException();
						ex3 = null;
						obj13 = (object)(&obj3);
						ex4 = (NullReferenceException)(&enumerator3);
						NullReferenceException ex5 = new NullReferenceException();
						NullReferenceException ex6 = new NullReferenceException();
						NullReferenceException ex7 = new NullReferenceException();
						NullReferenceException ex8 = new NullReferenceException();
						NullReferenceException ex9 = new NullReferenceException();
						goto IL_08db;
						IL_085b:
						NullReferenceException ex10 = new NullReferenceException();
						result2 = (Result)num2;
						goto IL_0871;
						IL_084d:
						NullReferenceException ex11 = new NullReferenceException();
						goto IL_085b;
						IL_01b3:
						// not recovered: Method not found @186D9C8
						num = unchecked((nint)null);
						goto IL_0a86;
						IL_0a86:
						// not recovered: Unmanaged memory load: [v700 @ X0_v46+8]
						num2 = 0;
						// not recovered: Indirect call: [v700 @ X0_v46] (should have been resolved before IL gen)
						object obj14 = obj15 & 1;
						if (obj14 == null)
						{
							break;
						}
						if (enumerator4 == null)
						{
							goto IL_085b;
						}
						nint num7 = (nint)enumerator4;
						// not recovered: Unmanaged memory load: [v783 @ X8_v38 (Il2CppClass<System.Collections.IEnumerator>)+126]
						obj2 = 0;
						// not recovered: Unmanaged memory load: [v783 @ X8_v38 (Il2CppClass<System.Collections.IEnumerator>)+126]
						if ((nint)0 == 0)
						{
							goto IL_02b8;
						}
						// not recovered: Unmanaged memory load: [v783 @ X8_v38 (Il2CppClass<System.Collections.IEnumerator>)+90]
						object obj16 = (nint)0 + (nint)8;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v900 @ X10_v28-8]
							if (0 == (nint)gameObject)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v783 @ X8_v38 (Il2CppClass<System.Collections.IEnumerator>)+126]
							obj2 = -1;
							obj5 = obj16 + 16;
							bool flag7 = (nint)obj2 != 1;
							obj16 = obj5;
							if (flag7)
							{
								continue;
							}
							goto IL_02b8;
						}
						obj2 = obj16 + 1;
						object obj17 = num7 + obj2;
						object obj18 = obj17 + 304;
						obj5 = obj16;
						goto IL_0af0;
						IL_02b8:
						// not recovered: Method not found @186D9C8
						num = 1;
						goto IL_0af0;
					}
					NullReferenceException ex12 = (NullReferenceException)(&enumerator3);
					// not recovered: Unmanaged memory load: [3CD4D08]
					transform2 = (Transform)0;
					result2 = (Result)transform2;
					// not recovered: Method not found @1833984
					object obj19 = (object)(&obj3);
					IEnumerator enumerator5 = default;
					obj19 = enumerator5;
					if (enumerator5 == null)
					{
						goto IL_0b57;
					}
					nint num8 = (nint)enumerator5;
					// not recovered: Unmanaged memory load: [v911 @ X8_v34 (Il2CppClass<System.Collections.IEnumerator>)+126]
					obj2 = 0;
					// not recovered: Unmanaged memory load: [v911 @ X8_v34 (Il2CppClass<System.Collections.IEnumerator>)+126]
					if ((nint)0 == 0)
					{
						goto IL_04a6;
					}
					// not recovered: Unmanaged memory load: [v911 @ X8_v34 (Il2CppClass<System.Collections.IEnumerator>)+90]
					object obj20 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v997 @ X10_v21-8]
						if (0 == (nint)transform2)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v911 @ X8_v34 (Il2CppClass<System.Collections.IEnumerator>)+126]
						obj2 = -1;
						object obj5 = obj20 + 16;
						bool flag8 = (nint)obj2 != 1;
						obj20 = obj5;
						if (flag8)
						{
							continue;
						}
						goto IL_04a6;
					}
					obj2 = obj20;
					object obj21 = num8 + obj20;
					object obj22 = obj21 + 304;
					goto IL_0ba7;
				}
			}
		}
		goto IL_08db;
		IL_08f8:
		OutOfMemoryException ex13 = new OutOfMemoryException();
		object obj23;
		if (result2 == Result.InvalidCredentials)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			ex3 = (NullReferenceException)1;
			obj23 = obj13;
		}
		else
		{
			if (result2 != Result.NoConnection)
			{
				goto IL_09ed;
			}
			// not recovered: Method not found @3AE3D70
			object obj24 = default;
			obj23 = obj24;
			// not recovered: Method not found @3AE3D80
			obj13 = obj24;
		}
		// not recovered: Method not found @27AFA94
		bool flag9 = obj23 == null;
		result2 = Result.Success;
		NullReferenceException ex14 = ex4;
		if (flag9)
		{
			bool flag10 = ex3 == null;
			object obj25 = !flag10;
			if (obj25 == null)
			{
				return;
			}
			goto IL_08e9;
		}
		ex13 = new OutOfMemoryException();
		result2 = Result.Success;
		goto IL_09ed;
		IL_08db:
		ex14 = new NullReferenceException();
		goto IL_08e9;
		IL_08e9:
		// not recovered: Method not found @186C100
		goto IL_08f8;
		IL_04a6:
		// not recovered: Method not found @186D9C8
		num = unchecked((nint)null);
		goto IL_0ba7;
		IL_0b57:
		ex3 = null;
		obj13 = (object)(&obj3);
		ex4 = (NullReferenceException)(&enumerator3);
		enumerator3 = enumerator4;
		gameObject = (GameObject)5;
		goto IL_08f8;
		IL_09ed:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0ba7:
		// not recovered: Unmanaged memory load: [v1017 @ X0_v79+8]
		result2 = Result.Success;
		// not recovered: Indirect call: [v1017 @ X0_v79] (should have been resolved before IL gen)
		goto IL_0b57;
	}

	[Token(Token = "0x60003EA")]
	[Address(RVA = "0x1C3A248", Offset = "0x1C36248", Length = "0x6E8")]
	public unsafe void ShowFriendsOnClick()
	{
		if (string.IsNullOrEmpty(currentSelectedDefinitionLeaderboardId))
		{
			// not recovered: Unmanaged memory load: [3CE4728]
			object message = 0;
			Debug.LogError(message);
			return;
		}
		currentGroup = LeaderboardGroup.Friends;
		SetCurrentLeaderboardDescription();
		// not recovered: Unmanaged memory load: [3CD8930]
		object obj = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		// not recovered: Unmanaged memory load: [3CD8938]
		object obj2 = 0;
		System.__Canon _Canon = (System.__Canon)obj2;
		bool flag = PlayerManager == null;
		IEnumerator enumerator = null;
		NullReferenceException ex2 = default;
		NullReferenceException ex = ex2;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		Dictionary<EpicAccountId, FriendData> Friends = null;
		NullReferenceException ex13;
		if (!flag)
		{
			bool cachedFriends = PlayerManager.GetCachedFriends(out Friends);
			bool flag2 = Friends == null;
			enumerator = null;
			ex = ex2;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			nint num = 0;
			_Canon = (System.__Canon)(&Friends);
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CE24F8]
				object obj3 = 0;
				_Canon = (System.__Canon)obj3;
				Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)Friends).Values;
				bool flag3 = values == null;
				enumerator = null;
				ex = ex2;
				enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
				num = 0;
				if (!flag3)
				{
					Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = values.GetEnumerator();
					// not recovered: Unmanaged memory load: [3CD8940]
					object obj4 = 0;
					num = 0;
					Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator5 = default;
					NullReferenceException ex7;
					NullReferenceException ex3;
					Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator4;
					NullReferenceException ex8;
					while (enumerator2.MoveNext())
					{
						bool flag4 = ex2 == null;
						ex3 = ex2;
						_Canon = null;
						if (!flag4)
						{
							bool flag5 = list == null;
							ex3 = ex2;
							_Canon = null;
							if (!flag5)
							{
								System.__Canon[] items = list._items;
								_Canon = (System.__Canon)((Exception)ex2)._data;
								ex3 = (NullReferenceException)obj4;
								int version = list._version + 1;
								list._version = version;
								if (list._items != null)
								{
									version = list._size;
									bool flag6 = list._size < items.Length;
									object obj5 = !flag6;
									if (obj5 == null)
									{
										int size = list._size + 1;
										list._size = size;
										ex3 = (NullReferenceException)items.Length;
										bool flag7 = list._size < items.Length;
										object obj6 = !flag7;
										if (obj6 == null)
										{
											object obj7 = list._items + list._size;
											object obj8 = obj7 + 32;
											obj8 = ((Exception)ex2)._data;
											// not recovered: Method not found @1833880
											continue;
										}
										goto IL_0c5c;
									}
									object stackTrace = ((Exception)ex3)._stackTrace;
									// not recovered: Unmanaged memory load: [v578 @ X8_v71 (System.Object)+58]
									num = 0;
									list.AddWithResize((System.__Canon)((Exception)ex2)._data);
									continue;
								}
							}
							NullReferenceException ex4 = new NullReferenceException();
						}
						NullReferenceException ex5 = new NullReferenceException();
						goto IL_0c5c;
						IL_0c5c:
						IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
						enumerator = null;
						ex = null;
						ex7 = null;
						ex8 = (NullReferenceException)(&enumerator2);
						InvalidCastException ex9 = new InvalidCastException();
						NullReferenceException ex10 = new NullReferenceException();
						NullReferenceException ex11 = new NullReferenceException();
						NullReferenceException ex12 = new NullReferenceException();
						enumerator4 = enumerator5;
						goto IL_0cc1;
					}
					// not recovered: Method not found @27B0764
					enumerator = null;
					ex = null;
					enumerator2 = enumerator5;
					ex7 = null;
					ex3 = null;
					enumerator4 = enumerator5;
					ex8 = (NullReferenceException)(&enumerator2);
					_Canon = null;
					ex13 = (NullReferenceException)(&enumerator2);
					goto IL_0ccf;
				}
			}
		}
		goto IL_0cc1;
		IL_0ccf:
		object obj9 = default;
		object obj11 = default;
		object obj13 = default;
		object obj27 = default;
		while (true)
		{
			// not recovered: Method not found @186C100
			while (true)
			{
				IndexOutOfRangeException ex14 = new IndexOutOfRangeException();
				object obj10;
				object obj17;
				int version;
				NullReferenceException ex3;
				nint num;
				do
				{
					OutOfMemoryException ex15 = new OutOfMemoryException();
					if ((nint)_Canon == 2)
					{
						// not recovered: Method not found @3AE3D70
						// not recovered: Method not found @3AE3D80
						obj9 = 1;
						obj10 = 1;
					}
					else
					{
						if ((nint)_Canon != 1)
						{
							// not recovered: Method not found @15D4910
							// not recovered: Method not found @1924FDC
							// not recovered: Method not found @15D4904
							return;
						}
						// not recovered: Method not found @3AE3D70
						// not recovered: Method not found @3AE3D80
						ex = (NullReferenceException)obj11;
						obj10 = 1;
					}
					// not recovered: Unmanaged memory load: [3CD4D08]
					object obj12 = 0;
					_Canon = (System.__Canon)obj12;
					// not recovered: Method not found @1833984
					NullReferenceException ex7 = (NullReferenceException)obj13;
					if (obj13 == null)
					{
						goto IL_0f4a;
					}
					object obj14 = obj13;
					// not recovered: Unmanaged memory load: [v755 @ X8_v13+126]
					ex3 = (NullReferenceException)0;
					// not recovered: Unmanaged memory load: [v755 @ X8_v13+126]
					if ((nint)0 == 0)
					{
						goto IL_0979;
					}
					// not recovered: Unmanaged memory load: [v755 @ X8_v13+90]
					int num2 = (int)((nint)0 + (nint)8);
					while (true)
					{
						// not recovered: Unmanaged memory load: [v914 @ X10_v7 (System.Int32)-8]
						if (0 == (nint)obj12)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v755 @ X8_v13+126]
						ex3 = (NullReferenceException)(-1);
						version = num2 + 16;
						bool flag8 = (nint)ex3 != 1;
						num2 = version;
						if (flag8)
						{
							continue;
						}
						goto IL_0979;
					}
					ex3 = (NullReferenceException)((int*)num2)->m_value;
					object obj15 = obj14 + ((int*)num2)->m_value;
					object obj16 = obj15 + 304;
					version = num2;
					goto IL_0f97;
					IL_0979:
					// not recovered: Method not found @186D9C8
					num = 0;
					goto IL_0f97;
					IL_0f97:
					// not recovered: Unmanaged memory load: [v958 @ X0_v13+8]
					_Canon = (System.__Canon)0;
					// not recovered: Indirect call: [v958 @ X0_v13] (should have been resolved before IL gen)
					goto IL_0f4a;
					IL_0f4a:
					bool flag9 = ex == null;
					obj17 = !flag9;
				}
				while (obj17 != null);
				bool flag10 = obj9 == null;
				object obj18 = !flag10;
				ex13 = ex;
				if (obj18 != null)
				{
					break;
				}
				if (obj10 == null)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CD4DC0]
				object obj19 = 0;
				List<System.__Canon> list2 = new List<System.__Canon>();
				// not recovered: Unmanaged memory load: [3CD4DB8]
				object obj20 = 0;
				_Canon = (System.__Canon)obj20;
				if (list2 == null)
				{
					goto end_IL_0ccf;
				}
				// not recovered: Unmanaged memory load: [3CD4DA8]
				object obj21 = 0;
				System.__Canon[] items2 = list2._items;
				_Canon = (System.__Canon)(object)currentSelectedDefinitionLeaderboardId;
				ex3 = (NullReferenceException)obj21;
				version = list2._version + 1;
				list2._version = version;
				if (list2._items == null)
				{
					goto end_IL_0ccf;
				}
				version = list2._size;
				bool flag11 = list2._size < items2.Length;
				object obj22 = !flag11;
				if (obj22 == null)
				{
					int size2 = list2._size + 1;
					list2._size = size2;
					ex3 = (NullReferenceException)items2.Length;
					bool flag12 = list2._size < items2.Length;
					object obj23 = !flag12;
					if (obj23 != null)
					{
						continue;
					}
					object obj24 = list2._items + list2._size;
					object obj25 = obj24 + 32;
					obj25 = currentSelectedDefinitionLeaderboardId;
					// not recovered: Method not found @1833880
				}
				else
				{
					list2.AddWithResize((System.__Canon)(object)currentSelectedDefinitionLeaderboardId);
				}
				// not recovered: Unmanaged memory load: [3CE46C0]
				object obj26 = 0;
				EOSLeaderboardManager.OnLeaderboardCallback queryUserScoresCompleted = new EOSLeaderboardManager.OnLeaderboardCallback(this, (IntPtr)obj27);
				// not recovered: Unmanaged memory load: [3CE4720]
				obj27 = 0;
				num = (nint)obj27;
				bool flag13 = LeaderboardManager == null;
				_Canon = (System.__Canon)(object)this;
				if (flag13)
				{
					goto end_IL_0ccf;
				}
				LeaderboardManager.QueryUserScores((List<string>)(object)list2, (List<ProductUserId>)(object)list, queryUserScoresCompleted);
				return;
			}
			continue;
			end_IL_0ccf:
			break;
		}
		goto IL_0cc1;
		IL_0cc1:
		ex13 = new NullReferenceException();
		goto IL_0ccf;
	}

	[Token(Token = "0x60003EB")]
	[Address(RVA = "0x1C3A930", Offset = "0x1C36930", Length = "0xAE8")]
	private unsafe void QueryUserScoresCompleted(Result result)
	{
		// not recovered: Unmanaged memory load: [3F925FF]
		Result result2 = Result.Success;
		// not recovered: Unmanaged memory load: [3CD4D60]
		Result result3 = Result.Success;
		IEnumerator enumerator3;
		Dictionary<string, List<LeaderboardUserScore>> LeaderboardUserScores;
		Result result4;
		IEnumerator enumerator4;
		object obj28 = default;
		int num;
		LeaderboardRecord? leaderboardRecord;
		List<LeaderboardUserScore>.Enumerator enumerator;
		LeaderboardRecord? leaderboardRecord2;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2;
		LeaderboardRecord? leaderboardRecord3;
		Result result5;
		IndexOutOfRangeException ex = default;
		nint num3;
		if (result != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			result2 = Result.Success;
			// not recovered: Unmanaged memory load: [3CD87B0]
			Transform transform = (Transform)0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag = array == null;
			num = 0;
			leaderboardRecord = (LeaderboardRecord?)(object)0;
			enumerator = (List<LeaderboardUserScore>.Enumerator)0;
			leaderboardRecord2 = (LeaderboardRecord?)(object)0;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			enumerator3 = null;
			LeaderboardUserScores = null;
			leaderboardRecord3 = (LeaderboardRecord?)(object)0;
			result4 = result;
			result5 = (Result)(int)(&result4);
			if (!flag)
			{
				object obj = default;
				bool flag2 = obj == null;
				Result result6 = (Result)(int)(&result4);
				if (!flag2)
				{
					nint num2 = (nint)array;
					// not recovered: Unmanaged memory load: [v526 @ X8_v94 (Il2CppClass<System.Object[]>)+40]
					result6 = Result.Success;
					// not recovered: Method not found @1833984
					bool flag3 = ex == null;
					num = 0;
					leaderboardRecord = (LeaderboardRecord?)(object)0;
					enumerator = (List<LeaderboardUserScore>.Enumerator)0;
					leaderboardRecord2 = (LeaderboardRecord?)(object)0;
					enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					enumerator3 = null;
					LeaderboardUserScores = null;
					leaderboardRecord3 = (LeaderboardRecord?)(object)0;
					result4 = result;
					// not recovered: Unmanaged memory load: [v526 @ X8_v94 (Il2CppClass<System.Object[]>)+40]
					result5 = Result.Success;
					if (flag3)
					{
						goto IL_18fb;
					}
				}
				bool flag4 = array.Length == 0;
				num = 0;
				leaderboardRecord = (LeaderboardRecord?)(object)0;
				enumerator = (List<LeaderboardUserScore>.Enumerator)0;
				leaderboardRecord2 = (LeaderboardRecord?)(object)0;
				enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				enumerator3 = null;
				LeaderboardUserScores = null;
				leaderboardRecord3 = (LeaderboardRecord?)(object)0;
				result4 = result;
				result5 = result6;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [3CE4748]
					object format = 0;
					object obj2 = array + 32;
					obj2 = obj;
					// not recovered: Method not found @1833880
					Debug.LogErrorFormat((string)format, array);
					object obj3 = this + 152;
					if (obj3 != null)
					{
						StopCoroutine((Coroutine)obj3);
					}
					IEnumerator routine = RefreshCurrentLeaderboardAfterWait(SecondsBetweenLeaderboardRefreshes);
					Coroutine coroutine = StartCoroutine(routine);
					refreshLeaderboardCoroutine__BackingField = coroutine;
					// not recovered: Method not found @1833880
					return;
				}
				goto IL_18ed;
			}
		}
		else
		{
			bool flag5 = LeaderboardManager == null;
			num = 0;
			leaderboardRecord = (LeaderboardRecord?)(object)0;
			enumerator = (List<LeaderboardUserScore>.Enumerator)0;
			leaderboardRecord2 = (LeaderboardRecord?)(object)0;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			enumerator3 = null;
			LeaderboardUserScores = null;
			leaderboardRecord3 = (LeaderboardRecord?)(object)0;
			result5 = result;
			if (!flag5)
			{
				if (!LeaderboardManager.GetCachedLeaderboardUserScores(out LeaderboardUserScores))
				{
					return;
				}
				bool flag6 = LeaderboardUserScores == null;
				num = 0;
				leaderboardRecord = (LeaderboardRecord?)(object)0;
				enumerator = (List<LeaderboardUserScore>.Enumerator)0;
				leaderboardRecord2 = (LeaderboardRecord?)(object)0;
				enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				enumerator3 = null;
				leaderboardRecord3 = (LeaderboardRecord?)(object)0;
				num3 = unchecked((nint)null);
				result5 = (Result)(int)(&LeaderboardUserScores);
				if (!flag6)
				{
					// not recovered: Method not found @26BEC84
					// not recovered: Unmanaged memory load: [3CD4FE0]
					object obj4 = 0;
					// not recovered: Method not found @1833988
					// not recovered: Unmanaged memory load: [3CE4750]
					object format2 = 0;
					object arg = default;
					string message = string.Format((string)format2, arg);
					result2 = (Result)((Result*)(int)result3)->value__;
					// not recovered: Unmanaged memory load: [v1092 @ X8_v46 (Epic.OnlineServices.Result)+DC]
					OutOfMemoryException ex2 = (OutOfMemoryException)0;
					Debug.Log(message);
					bool flag7 = (object)LeaderboardEntriesContentParent == null;
					num = 0;
					leaderboardRecord = (LeaderboardRecord?)(object)0;
					enumerator = (List<LeaderboardUserScore>.Enumerator)0;
					leaderboardRecord2 = (LeaderboardRecord?)(object)0;
					enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					enumerator3 = null;
					leaderboardRecord3 = (LeaderboardRecord?)(object)0;
					num3 = unchecked((nint)null);
					Result result7 = default;
					result4 = result7;
					result5 = Result.Success;
					if (!flag7)
					{
						Transform transform2 = LeaderboardEntriesContentParent.transform;
						bool flag8 = (object)transform2 == null;
						num = 0;
						leaderboardRecord = (LeaderboardRecord?)(object)0;
						enumerator = (List<LeaderboardUserScore>.Enumerator)0;
						leaderboardRecord2 = (LeaderboardRecord?)(object)0;
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						enumerator3 = null;
						leaderboardRecord3 = (LeaderboardRecord?)(object)0;
						num3 = unchecked((nint)null);
						result4 = result7;
						result5 = Result.Success;
						if (!flag8)
						{
							enumerator4 = transform2.GetEnumerator();
							// not recovered: Unmanaged memory load: [3CD4D10]
							object obj5 = 0;
							// not recovered: Unmanaged memory load: [3CD4D20]
							result3 = Result.Success;
							object obj6 = 0;
							object obj7 = default;
							ex2 = (OutOfMemoryException)(&obj7);
							num3 = unchecked((nint)null);
							result5 = Result.Success;
							result2 = (Result)(int)(&enumerator3);
							object obj11 = default;
							object obj12 = default;
							Component component = default;
							object obj21 = default;
							while (true)
							{
								if (enumerator4 == null)
								{
									goto IL_1864;
								}
								nint num4 = (nint)enumerator4;
								// not recovered: Unmanaged memory load: [v1186 @ X8_v28 (Il2CppClass<System.Collections.IEnumerator>)+126]
								ex2 = (OutOfMemoryException)0;
								// not recovered: Unmanaged memory load: [v1186 @ X8_v28 (Il2CppClass<System.Collections.IEnumerator>)+126]
								if ((nint)0 == 0)
								{
									goto IL_0609;
								}
								// not recovered: Unmanaged memory load: [v1186 @ X8_v28 (Il2CppClass<System.Collections.IEnumerator>)+90]
								object obj8 = (nint)0 + (nint)8;
								object obj9;
								while (true)
								{
									// not recovered: Unmanaged memory load: [v1309 @ X10_v36-8]
									if (0 == (nint)obj5)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v1186 @ X8_v28 (Il2CppClass<System.Collections.IEnumerator>)+126]
									ex2 = (OutOfMemoryException)(-1);
									obj9 = obj8 + 16;
									bool flag9 = (nint)ex2 != 1;
									obj8 = obj9;
									if (flag9)
									{
										continue;
									}
									goto IL_0609;
								}
								ex2 = (OutOfMemoryException)obj8;
								object obj10 = num4 + obj8;
								obj11 = obj10 + 304;
								obj9 = obj8;
								goto IL_1a81;
								IL_1af3:
								result2 = (Result)obj12;
								// not recovered: Unmanaged memory load: [v1540 @ X0_v156+8]
								result5 = Result.Success;
								// not recovered: Indirect call: [v1540 @ X0_v156] (should have been resolved before IL gen)
								if ((object)component != null)
								{
									result5 = (Result)((Result*)(int)result3)->value__;
									nint num5 = (nint)component;
									// not recovered: Unmanaged memory load: [v1573 @ X8_v77 (Il2CppClass<UnityEngine.Component>)+128]
									obj9 = 0;
									// not recovered: Unmanaged memory load: [v518 @ X1_v10 (Epic.OnlineServices.Result)+128]
									ex2 = (OutOfMemoryException)0;
									// not recovered: Unmanaged memory load: [v1573 @ X8_v77 (Il2CppClass<UnityEngine.Component>)+128]
									nint num6 = 0;
									// not recovered: Unmanaged memory load: [v518 @ X1_v10 (Epic.OnlineServices.Result)+128]
									bool flag10 = num6 < 0;
									object obj13 = !flag10;
									object obj14 = ~obj13;
									result2 = (Result)num5;
									if (obj14 == null)
									{
										// not recovered: Unmanaged memory load: [v1573 @ X8_v77 (Il2CppClass<UnityEngine.Component>)+A8]
										nint num7 = 0;
										// not recovered: Unmanaged memory load: [v518 @ X1_v10 (Epic.OnlineServices.Result)+128]
										object obj15 = num7 + 0;
										// not recovered: Unmanaged memory load: [v1607 @ X8_v80-8]
										result2 = Result.Success;
										// not recovered: Unmanaged memory load: [v1607 @ X8_v80-8]
										if ((nint)0 == (nint)result5)
										{
											GameObject obj16 = component.gameObject;
											bool flag11 = obj6 == null;
											object obj17 = !flag11;
											if (obj17 == null)
											{
												// not recovered: Unmanaged memory load: [3CD47C0]
												object obj18 = 0;
												object obj19 = obj18;
												// not recovered: Unmanaged memory load: [v1640 @ X0_v163+DC]
												result2 = Result.Success;
												obj6 = 1;
											}
											UnityEngine.Object.Destroy(obj16);
											result5 = Result.Success;
											continue;
										}
									}
									InvalidCastException ex3 = new InvalidCastException();
									goto IL_1864;
								}
								goto IL_1880;
								IL_1880:
								NullReferenceException ex4 = new NullReferenceException();
								num = 0;
								leaderboardRecord = (LeaderboardRecord?)(object)0;
								enumerator = (List<LeaderboardUserScore>.Enumerator)0;
								leaderboardRecord2 = (LeaderboardRecord?)(object)0;
								enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								leaderboardRecord3 = (LeaderboardRecord?)(object)0;
								result4 = (Result)(int)(&enumerator3);
								NullReferenceException ex5 = new NullReferenceException();
								goto IL_18df;
								IL_1872:
								NullReferenceException ex6 = new NullReferenceException();
								goto IL_1880;
								IL_1864:
								NullReferenceException ex7 = new NullReferenceException();
								goto IL_1872;
								IL_0609:
								// not recovered: Method not found @186D9C8
								num3 = unchecked((nint)null);
								goto IL_1a81;
								IL_1a81:
								result2 = (Result)obj11;
								// not recovered: Unmanaged memory load: [v1435 @ X0_v60+8]
								result5 = Result.Success;
								// not recovered: Indirect call: [v1435 @ X0_v60] (should have been resolved before IL gen)
								object obj20 = obj21 & 1;
								if (obj20 == null)
								{
									break;
								}
								if (enumerator4 == null)
								{
									goto IL_1872;
								}
								nint num8 = (nint)enumerator4;
								// not recovered: Unmanaged memory load: [v1448 @ X8_v74 (Il2CppClass<System.Collections.IEnumerator>)+126]
								ex2 = (OutOfMemoryException)0;
								// not recovered: Unmanaged memory load: [v1448 @ X8_v74 (Il2CppClass<System.Collections.IEnumerator>)+126]
								if ((nint)0 == 0)
								{
									goto IL_070e;
								}
								// not recovered: Unmanaged memory load: [v1448 @ X8_v74 (Il2CppClass<System.Collections.IEnumerator>)+90]
								object obj22 = (nint)0 + (nint)8;
								while (true)
								{
									// not recovered: Unmanaged memory load: [v1500 @ X10_v31-8]
									if (0 == (nint)obj5)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v1448 @ X8_v74 (Il2CppClass<System.Collections.IEnumerator>)+126]
									ex2 = (OutOfMemoryException)(-1);
									obj9 = obj22 + 16;
									bool flag12 = (nint)ex2 != 1;
									obj22 = obj9;
									if (flag12)
									{
										continue;
									}
									goto IL_070e;
								}
								ex2 = (OutOfMemoryException)(obj22 + 1);
								object obj23 = num8 + ex2;
								obj12 = obj23 + 304;
								obj9 = obj22;
								goto IL_1af3;
								IL_070e:
								// not recovered: Method not found @186D9C8
								num3 = 1;
								goto IL_1af3;
							}
							Result result8 = (Result)(int)(&enumerator3);
							// not recovered: Unmanaged memory load: [3CD4D08]
							result3 = Result.Success;
							result5 = (Result)((Result*)(int)result3)->value__;
							// not recovered: Method not found @1833984
							OutOfMemoryException ex8 = (OutOfMemoryException)(&obj7);
							object obj24 = default;
							ex8 = (OutOfMemoryException)obj24;
							bool flag13 = obj24 == null;
							result2 = (Result)(int)(&obj7);
							if (flag13)
							{
								goto IL_1b66;
							}
							object obj25 = obj24;
							// not recovered: Unmanaged memory load: [v1511 @ X8_v70+126]
							ex2 = (OutOfMemoryException)0;
							// not recovered: Unmanaged memory load: [v1511 @ X8_v70+126]
							if ((nint)0 == 0)
							{
								goto IL_0941;
							}
							// not recovered: Unmanaged memory load: [v1511 @ X8_v70+90]
							object obj26 = (nint)0 + (nint)8;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v1594 @ X10_v24-8]
								if ((nint)0 == ((Result*)(int)result3)->value__)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v1511 @ X8_v70+126]
								ex2 = (OutOfMemoryException)(-1);
								object obj9 = obj26 + 16;
								bool flag14 = (nint)ex2 != 1;
								obj26 = obj9;
								if (flag14)
								{
									continue;
								}
								goto IL_0941;
							}
							ex2 = (OutOfMemoryException)obj26;
							object obj27 = obj25 + obj26;
							obj28 = obj27 + 304;
							goto IL_1bdf;
						}
					}
				}
			}
		}
		goto IL_18df;
		IL_18fb:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex9 = new ArgumentNullException();
		result5 = Result.Success;
		// not recovered: Method not found @186C100
		OutOfMemoryException ex10 = new OutOfMemoryException();
		// not recovered: Method not found @186C100
		goto IL_1948;
		IL_1b66:
		num = 0;
		leaderboardRecord = (LeaderboardRecord?)(object)0;
		enumerator = (List<LeaderboardUserScore>.Enumerator)0;
		leaderboardRecord2 = (LeaderboardRecord?)(object)0;
		enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		enumerator3 = enumerator4;
		leaderboardRecord3 = (LeaderboardRecord?)(object)0;
		result4 = (Result)(int)(&enumerator3);
		goto IL_1948;
		IL_18df:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_18ed;
		IL_1948:
		throw new OutOfMemoryException();
		IL_1bdf:
		result2 = (Result)obj28;
		// not recovered: Unmanaged memory load: [v1614 @ X0_v150+8]
		result5 = Result.Success;
		// not recovered: Indirect call: [v1614 @ X0_v150] (should have been resolved before IL gen)
		goto IL_1b66;
		IL_18ed:
		ex = new IndexOutOfRangeException();
		goto IL_18fb;
		IL_0941:
		// not recovered: Method not found @186D9C8
		num3 = unchecked((nint)null);
		goto IL_1bdf;
	}

	[Token(Token = "0x60003EC")]
	[Address(RVA = "0x1C39068", Offset = "0x1C35068", Length = "0x104")]
	public void ShowGlobalOnClick()
	{
		if (string.IsNullOrEmpty(currentSelectedDefinitionLeaderboardId))
		{
			// not recovered: Unmanaged memory load: [3CE46D0]
			object message = 0;
			Debug.LogError(message);
			return;
		}
		// not recovered: Unmanaged memory load: [3CE46C0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE46C8]
		object obj2 = 0;
		currentGroup = LeaderboardGroup.Global;
		SetCurrentLeaderboardDescription();
		EOSLeaderboardManager.OnLeaderboardCallback queryRanksCompleted = new EOSLeaderboardManager.OnLeaderboardCallback(this, (IntPtr)obj2);
		LeaderboardManager.QueryRanks(currentSelectedDefinitionLeaderboardId, queryRanksCompleted);
	}

	[AsyncStateMachine(typeof(_003CIngestStatOnClick_003Ed__27))]
	[Token(Token = "0x60003ED")]
	[Address(RVA = "0x1C3B418", Offset = "0x1C37418", Length = "0x80")]
	public unsafe void IngestStatOnClick()
	{
		AsyncVoidMethodBuilder asyncVoidMethodBuilder = AsyncVoidMethodBuilder.Create();
		_003CIngestStatOnClick_003Ed__27 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->Start(ref stateMachine);
	}

	[Token(Token = "0x60003EE")]
	[Address(RVA = "0x1C3B498", Offset = "0x1C37498", Length = "0x58")]
	protected override void ShowInternal()
	{
		// not recovered: Unmanaged memory load: [3CE4758]
		object methodName = 0;
		Invoke((string)methodName, 0f);
	}

	[Token(Token = "0x60003EF")]
	[Address(RVA = "0x1C3B4F0", Offset = "0x1C374F0", Length = "0x2C")]
	private void InitFriends()
	{
		PlayerManager.QueryFriends(null);
		RefreshDefinitionsOnClick();
	}

	[Token(Token = "0x60003F0")]
	[Address(RVA = "0x1C38E9C", Offset = "0x1C34E9C", Length = "0x1CC")]
	private void SetCurrentLeaderboardDescription()
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		Text currentSelectedLeaderboardTxt = CurrentSelectedLeaderboardTxt;
		// not recovered: Unknown call target operand: "SzArrayNew"
		string[] array = default;
		if (array.Length != 0)
		{
			object obj2 = array + 32;
			obj2 = currentSelectedDefinitionLeaderboardId;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v128 @ X22_v4-8]
			object obj3 = 0 & 0xFFFFFFFEL;
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [3CE46B0]
				object obj4 = 0;
				object obj5 = array + 40;
				obj5 = obj4;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v149 @ X22_v6-10]
				bool flag = (nint)0 < (nint)2;
				object obj6 = !flag;
				// not recovered: Unmanaged memory load: [v149 @ X22_v6-10]
				object obj7 = -2;
				bool flag2 = obj7 == null;
				object obj8 = ~obj6;
				object obj9 = obj8 | flag2;
				if (obj9 == null)
				{
					object obj10 = array + 48;
					obj10 = currentSelectedDefinitionStatName;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v150 @ X22_v8-18]
					object obj11 = 0 & 0xFFFFFFFCL;
					if (obj11 != null)
					{
						// not recovered: Unmanaged memory load: [3CE46A8]
						object obj12 = 0;
						object obj13 = array + 56;
						obj13 = obj4;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE46B8]
						object obj14 = 0;
						Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj14);
						// not recovered: Method not found @1833988
						object value = default;
						string text = Enum.GetName(typeFromHandle, value);
						bool flag3 = array.Length < 4;
						object obj15 = !flag3;
						object obj16 = array.Length - 4;
						bool flag4 = obj16 == null;
						object obj17 = ~obj15;
						object obj18 = obj17 | flag4;
						if (obj18 == null)
						{
							object obj19 = array + 64;
							obj19 = text;
							// not recovered: Method not found @1833880
							string text2 = string.Concat(array);
							nint num = (nint)currentSelectedLeaderboardTxt;
							// not recovered: Indirect call: [v190 @ X8_v18 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
							return;
						}
					}
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x60003F1")]
	[Address(RVA = "0x1C3A1A4", Offset = "0x1C361A4", Length = "0xA4")]
	public void RefreshCurrentSelectedLeaderboard()
	{
		if (string.IsNullOrEmpty(currentSelectedDefinitionLeaderboardId))
		{
			// not recovered: Unmanaged memory load: [3CE4718]
			object message = 0;
			Debug.Log(message);
		}
		else if (currentGroup == LeaderboardGroup.Friends)
		{
			ShowFriendsOnClick();
		}
		else
		{
			ShowGlobalOnClick();
		}
	}

	[IteratorStateMachine(typeof(_003CRefreshCurrentLeaderboardAfterWait_003Ed__32))]
	[Token(Token = "0x60003F2")]
	[Address(RVA = "0x1C39B24", Offset = "0x1C35B24", Length = "0x7C")]
	private IEnumerator RefreshCurrentLeaderboardAfterWait(float secondsToWait)
	{
		// not recovered: Unmanaged memory load: [3CE46F8]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 40;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x60003F3")]
	[Address(RVA = "0x1C3B544", Offset = "0x1C37544", Length = "0x6C")]
	public UILeaderboardMenu()
	{
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v10 @ X8_v1+98]
		object obj3 = 0;
		object obj4 = this + 104;
		obj4 = obj3;
		// not recovered: Method not found @1833880
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v29 @ X8_v3+98]
		object obj6 = 0;
		object obj7 = this + 112;
		obj7 = obj6;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [A1D2F8]
		SecondsBetweenLeaderboardRefreshes = 0f;
		((MonoBehaviour)this)._002Ector();
		base.RequiresAuthentication__BackingField = true;
	}
}
