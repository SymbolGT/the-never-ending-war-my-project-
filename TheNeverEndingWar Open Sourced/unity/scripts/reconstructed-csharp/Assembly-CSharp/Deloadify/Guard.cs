using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Deloadify;

[Token(Token = "0x2000258")]
public class Guard : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000259")]
	private class Challenge
	{
		[Token(Token = "0x4001838")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string nonce;

		[Token(Token = "0x4001839")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string drill;

		[Token(Token = "0x400183A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string rules;

		[Token(Token = "0x400183B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public int[] seeds;

		[Token(Token = "0x600133F")]
		[Address(RVA = "0x1A76760", Offset = "0x1A72760", Length = "0x8")]
		public Challenge()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200025A")]
	private class Accusation
	{
		[Token(Token = "0x400183C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string playerId;

		[Token(Token = "0x400183D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string kind;

		[Token(Token = "0x400183E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public float[] points;

		[Token(Token = "0x6001340")]
		[Address(RVA = "0x1A76768", Offset = "0x1A72768", Length = "0x8")]
		public Accusation()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200025B")]
	private class Proof
	{
		[Token(Token = "0x400183F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string nonce;

		[Token(Token = "0x4001840")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string report;

		[Token(Token = "0x4001841")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string attestation;

		[Token(Token = "0x4001842")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string key;

		[Token(Token = "0x4001843")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public string userId;

		[Token(Token = "0x4001844")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		public string proof;

		[Token(Token = "0x6001341")]
		[Address(RVA = "0x1A76770", Offset = "0x1A72770", Length = "0x8")]
		public Proof()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200025C")]
	private class DevName
	{
		[Token(Token = "0x4001845")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string name;

		[Token(Token = "0x4001846")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string version;

		[Token(Token = "0x6001342")]
		[Address(RVA = "0x1A76778", Offset = "0x1A72778", Length = "0x8")]
		public DevName()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200025D")]
	private class Ticket
	{
		[Token(Token = "0x4001847")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string ticket;

		[Token(Token = "0x6001343")]
		[Address(RVA = "0x1A76780", Offset = "0x1A72780", Length = "0x8")]
		public Ticket()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200025E")]
	private class Pulse
	{
		[Token(Token = "0x4001848")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public double time;

		[Token(Token = "0x4001849")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string room;

		[Token(Token = "0x400184A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string name;

		[Token(Token = "0x6001344")]
		[Address(RVA = "0x1A76788", Offset = "0x1A72788", Length = "0x8")]
		public Pulse()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200025F")]
	private class Deed
	{
		[Token(Token = "0x400184B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string action;

		[Token(Token = "0x400184C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string actorId;

		[Token(Token = "0x400184D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string targetId;

		[Token(Token = "0x6001345")]
		[Address(RVA = "0x1A7546C", Offset = "0x1A7146C", Length = "0x8")]
		public Deed()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000260")]
	private class Verdict
	{
		[Token(Token = "0x400184E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public bool counted;

		[Token(Token = "0x6001346")]
		[Address(RVA = "0x1A76790", Offset = "0x1A72790", Length = "0x8")]
		public Verdict()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000261")]
	private class State
	{
		[Token(Token = "0x400184F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string mode;

		[Token(Token = "0x6001347")]
		[Address(RVA = "0x1A76798", Offset = "0x1A72798", Length = "0x8")]
		public State()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000262")]
	private class Pong
	{
		[Token(Token = "0x4001850")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public bool recheck;

		[Token(Token = "0x6001348")]
		[Address(RVA = "0x1A767A0", Offset = "0x1A727A0", Length = "0x8")]
		public Pong()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000263")]
	private class RewardId
	{
		[Token(Token = "0x4001851")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string id;

		[Token(Token = "0x6001349")]
		[Address(RVA = "0x1A75088", Offset = "0x1A71088", Length = "0x8")]
		public RewardId()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000264")]
	private class Board
	{
		[Token(Token = "0x4001852")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string stat;

		[Token(Token = "0x4001853")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public int count;

		[Token(Token = "0x4001854")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public Score[] players;

		[Token(Token = "0x600134A")]
		[Address(RVA = "0x1A767A8", Offset = "0x1A727A8", Length = "0x8")]
		public Board()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000265")]
	private class Players
	{
		[Token(Token = "0x4001855")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string[] ids;

		[Token(Token = "0x4001856")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string room;

		[Token(Token = "0x4001857")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public bool part;

		[Token(Token = "0x600134B")]
		[Address(RVA = "0x1A767B0", Offset = "0x1A727B0", Length = "0x8")]
		public Players()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000266")]
	private class Move
	{
		[Token(Token = "0x4001858")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string room;

		[Token(Token = "0x4001859")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string[] ids;

		[Token(Token = "0x600134C")]
		[Address(RVA = "0x1A767B8", Offset = "0x1A727B8", Length = "0x8")]
		public Move()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000267")]
	private class DeadPlayers
	{
		[Token(Token = "0x400185A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string[] dead;

		[Token(Token = "0x400185B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public bool recheck;

		[Token(Token = "0x600134D")]
		[Address(RVA = "0x1A767C0", Offset = "0x1A727C0", Length = "0x8")]
		public DeadPlayers()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000269")]
	private sealed class _003C_003Ec__DisplayClass91_0
	{
		[Token(Token = "0x400185F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public Challenge challenge;

		[Token(Token = "0x4001860")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public List<string> found;

		[Token(Token = "0x4001861")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public List<string> edited;

		[Token(Token = "0x4001862")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public List<string> earlier;

		[Token(Token = "0x4001863")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public HeadsetInfo headset;

		[Token(Token = "0x4001864")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		public string folder;

		[Token(Token = "0x6001352")]
		[Address(RVA = "0x1A76B9C", Offset = "0x1A72B9C", Length = "0x8")]
		public _003C_003Ec__DisplayClass91_0()
		{
		}

		[Token(Token = "0x6001353")]
		[Address(RVA = "0x1A76BA4", Offset = "0x1A72BA4", Length = "0x324")]
		internal unsafe Report _003CProve_003Eb__0()
		{
			Challenge challenge = this.challenge;
			bool flag = this.challenge == null;
			NullReferenceException ex2 = default;
			NullReferenceException ex = ex2;
			List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
			IntPtr intPtr = default;
			string text = (string)(nint)intPtr;
			string text2 = (string)66646016;
			object obj9 = default;
			NullReferenceException ex3 = default;
			object obj8;
			bool flag6;
			NullReferenceException ex4;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [3CD88F0]
				object obj = 0;
				text2 = challenge.drill;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v112 @ X0_v25+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v102 @ X8_v15+98]
				text = (string)0;
				string drill = challenge.drill;
				// not recovered: Unmanaged memory load: [v102 @ X8_v15+98]
				Report report = Scanner.Scan(drill, (string)0, _3: true);
				bool flag2 = report == null;
				ex = ex2;
				enumerator = (List<System.__Canon>.Enumerator)0;
				bool flag3 = true;
				if (!flag2)
				{
					List<string> list = report.Lines();
					object obj4 = this + 24;
					obj4 = list;
					// not recovered: Method not found @1833880
					report.Pack();
					bool flag4 = report.patched == null;
					ex = ex2;
					enumerator = (List<System.__Canon>.Enumerator)0;
					flag3 = true;
					text = (string)(object)list;
					text2 = (string)(object)report;
					if (!flag4)
					{
						// not recovered: Unmanaged memory load: [3CD8B40]
						object obj5 = 0;
						flag3 = (byte)(int)obj5 != 0;
						((List<System.__Canon>)(object)report.patched).AddRange((IEnumerable<System.__Canon>)edited);
						bool flag5 = earlier == null;
						ex = ex2;
						enumerator = (List<System.__Canon>.Enumerator)0;
						text = (string)(object)edited;
						text2 = (string)(object)report;
						if (!flag5)
						{
							// not recovered: Unmanaged memory load: [3CD4DC0]
							object obj6 = 0;
							// not recovered: Unmanaged memory load: [3CD8B48]
							object obj7 = 0;
							List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)earlier).GetEnumerator();
							while (enumerator.MoveNext())
							{
								Scanner.Add(report, (string)(object)ex2);
							}
							// not recovered: Method not found @277284C
							obj8 = null;
							flag6 = false;
							ex = null;
							List<System.__Canon>.Enumerator enumerator3 = default;
							enumerator = enumerator3;
							obj9 = 0;
							List<System.__Canon>.Enumerator enumerator4 = enumerator3;
							ex3 = (NullReferenceException)(&enumerator);
							text = null;
							ex4 = (NullReferenceException)(&enumerator);
							text2 = (string)(object)report;
							goto IL_0413;
						}
					}
				}
			}
			ex4 = new NullReferenceException();
			obj8 = null;
			flag6 = false;
			goto IL_0413;
			IL_0413:
			Report report2;
			object obj10 = default;
			Report result = default;
			object obj11 = default;
			object obj13;
			do
			{
				// not recovered: Method not found @186C100
				report2 = (Report)(object)text2;
				object obj12;
				do
				{
					OutOfMemoryException ex5 = new OutOfMemoryException();
					if ((nint)text == 2)
					{
						// not recovered: Method not found @3AE3D70
						// not recovered: Method not found @3AE3D80
						obj10 = 1;
					}
					else
					{
						if ((nint)text != 1)
						{
							// not recovered: Method not found @15D5390
							// not recovered: Method not found @1924FDC
							// not recovered: Method not found @15D4904
							return result;
						}
						// not recovered: Method not found @3AE3D70
						// not recovered: Method not found @3AE3D80
						ex = (NullReferenceException)obj11;
					}
					if (ex3 != null)
					{
						Monitor.Exit(obj9);
						text = null;
					}
					bool flag7 = ex == null;
					obj12 = !flag7;
				}
				while (obj12 != null);
				bool flag8 = obj10 == null;
				obj13 = !flag8;
				ex4 = ex;
				text2 = (string)(object)report2;
			}
			while (obj13 != null);
			return report2;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200026A")]
	private struct _003CBeat_003Ed__94 : IAsyncStateMachine
	{
		[Token(Token = "0x4001865")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4001866")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4001867")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private object _003C_003E7__wrap1;

		[Token(Token = "0x4001868")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private int _003C_003E7__wrap2;

		[Token(Token = "0x4001869")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<Proof> _003C_003Eu__1;

		[Token(Token = "0x400186A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<Session> _003C_003Eu__2;

		[Token(Token = "0x400186B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private TaskAwaiter _003C_003Eu__3;

		[Token(Token = "0x6001354")]
		[Address(RVA = "0x1A77928", Offset = "0x1A73928", Length = "0x864")]
		private unsafe void MoveNext()
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			bool flag = _003C_003E1__state < 4;
			object obj2 = !flag;
			object obj3 = ~obj2;
			int num = _003C_003E1__state;
			if (obj3 == null)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v78 @ X0_v149+98]
				object obj5 = 0;
				_ = 1;
				num = _003C_003E1__state;
			}
			bool flag2 = num < 2;
			object obj6 = !flag2;
			object obj7 = num - 2;
			bool flag3 = obj7 == null;
			object obj8 = ~obj6;
			object obj9 = obj8 | flag3;
			object obj11 = default;
			TaskAwaiter awaiter;
			int num2;
			object obj12 = default;
			TaskAwaiter<System.__Canon> taskAwaiter;
			int num3;
			object obj10;
			TaskAwaiter<System.__Canon> taskAwaiter2;
			if (obj9 == null)
			{
				if (num == 3)
				{
					_003C_003Eu__3 = (TaskAwaiter)0;
					_003C_003E1__state = -1;
					obj10 = (object)(&obj11);
					taskAwaiter = (TaskAwaiter<System.__Canon>)0;
					taskAwaiter2 = (TaskAwaiter<System.__Canon>)0;
					awaiter = _003C_003Eu__3;
					num2 = -1;
					obj12 = 0;
					num3 = -1;
					goto IL_07cb;
				}
				_003C_003E7__wrap2 = 0;
			}
			System.__Canon _Canon;
			nint num4 = default;
			OutOfMemoryException ex;
			object obj16;
			object obj22;
			ref _003CBeat_003Ed__94 reference;
			if (num != 0)
			{
				if (num == 1)
				{
					_003C_003Eu__2 = (TaskAwaiter<Session>)0;
					_003C_003E1__state = -1;
					obj10 = (object)(&obj11);
					taskAwaiter = (TaskAwaiter<System.__Canon>)0;
					taskAwaiter2 = (TaskAwaiter<System.__Canon>)_003C_003Eu__2;
					num2 = -1;
					num3 = -1;
					goto IL_02bb;
				}
				if (num == 2)
				{
					_003C_003Eu__3 = (TaskAwaiter)0;
					_003C_003E1__state = -1;
					obj10 = (object)(&obj11);
					taskAwaiter = (TaskAwaiter<System.__Canon>)0;
					taskAwaiter2 = (TaskAwaiter<System.__Canon>)0;
					awaiter = _003C_003Eu__3;
					num2 = -1;
					num3 = -1;
					goto IL_033f;
				}
				if (Application.isEditor)
				{
					// not recovered: Unmanaged memory load: [3CD8BC8]
					object obj13 = 0;
					object obj14 = new object();
					taskAwaiter = (TaskAwaiter<System.__Canon>)0;
					num2 = _003C_003E1__state;
					_Canon = (System.__Canon)obj14;
					goto IL_0231;
				}
				bool flag4 = obj11 == null;
				object obj15 = !flag4;
				if (obj15 == null)
				{
					bool flag5 = (byte)(int)obj != 0;
					obj11 = 1;
				}
				Task<Proof> task = Prove();
				bool flag6 = task == null;
				ex = null;
				obj16 = 0;
				obj10 = (object)(&obj11);
				taskAwaiter = (TaskAwaiter<System.__Canon>)0;
				taskAwaiter2 = (TaskAwaiter<System.__Canon>)0;
				awaiter = (TaskAwaiter)0;
				num2 = _003C_003E1__state;
				if (flag6)
				{
					goto IL_0a33;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj18 = default;
				object obj17 = obj18 & 1;
				bool flag7 = obj17 == null;
				object obj19 = !flag7;
				TaskAwaiter<System.__Canon> awaiter2 = default;
				taskAwaiter = awaiter2;
				num2 = _003C_003E1__state;
				if (obj19 == null)
				{
					_003C_003E1__state = 0;
					object obj20 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					obj20 = awaiter2;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD8BB0]
					object obj21 = 0;
					obj22 = obj21;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					obj10 = (object)(&obj11);
					reference = ref this;
					num4 = (nint)(&awaiter2);
					taskAwaiter2 = (TaskAwaiter<System.__Canon>)0;
					awaiter = (TaskAwaiter)0;
					num2 = 0;
					obj12 = 1;
					goto IL_089f;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<Proof>)0;
				_003C_003E1__state = -1;
				taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
				num2 = -1;
			}
			System.__Canon result = taskAwaiter.GetResult();
			_Canon = result;
			goto IL_0231;
			IL_0658:
			// not recovered: Unmanaged memory load: [3CD8718]
			object obj23 = 0;
			System.__Canon _Canon2 = (System.__Canon)obj23;
			ApiException ex2;
			nint num5 = (nint)ex2;
			// not recovered: Unmanaged memory load: [v650 @ X8_v19 (Il2CppClass<Deloadify.ApiException>)+128]
			obj10 = 0;
			// not recovered: Unmanaged memory load: [v650 @ X8_v19 (Il2CppClass<Deloadify.ApiException>)+128]
			nint num6 = 0;
			// not recovered: Unmanaged memory load: [v679 @ X1_v38 (System.__Canon)+128]
			bool flag8 = num6 < 0;
			object obj24 = !flag8;
			object obj25 = ~obj24;
			ex = null;
			obj16 = 0;
			obj12 = 0;
			if (obj25 == null)
			{
				// not recovered: Unmanaged memory load: [v650 @ X8_v19 (Il2CppClass<Deloadify.ApiException>)+A8]
				nint num7 = 0;
				// not recovered: Unmanaged memory load: [v679 @ X1_v38 (System.__Canon)+128]
				object obj26 = num7 + 0;
				// not recovered: Unmanaged memory load: [v740 @ X8_v21-8]
				bool flag9 = 0 != (nint)_Canon2;
				num4 = (nint)_Canon2;
				ex = null;
				obj16 = 0;
				obj12 = 0;
				if (!flag9)
				{
					goto IL_0743;
				}
			}
			InvalidCastException ex3 = new InvalidCastException();
			num4 = (nint)_Canon2;
			goto IL_0a25;
			IL_0a04:
			throw new NullReferenceException();
			IL_089f:
			ex = null;
			obj16 = 0;
			object obj27 = 12;
			goto IL_0de6;
			IL_09f6:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_0a04;
			IL_07d9:
			object obj28 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj28 = 0;
			// not recovered: Method not found @1833880
			ex = null;
			obj16 = 0;
			num4 = unchecked((nint)null);
			obj27 = 19;
			goto IL_0de6;
			IL_07cb:
			awaiter.GetResult();
			goto IL_07d9;
			IL_0de6:
			object obj29 = ((TaskAwaiter)(&num2)).m_task & 0x80000000L;
			if (obj29 != null)
			{
				object obj30 = (object)(&obj11);
				object obj31 = obj;
				bool flag10 = obj30 == null;
				object obj32 = !flag10;
				if (obj32 == null)
				{
					obj30 = 1;
					obj31 = obj;
				}
				// not recovered: Unmanaged memory load: [v523 @ X0_v97+98]
				object obj33 = 0;
				_ = 0;
			}
			bool flag11 = ex == null;
			object obj34 = !flag11;
			if (obj34 == null)
			{
				bool flag12 = obj16 == null;
				object obj35 = !flag12;
				OutOfMemoryException ex5 = ex;
				if (obj35 == null)
				{
					if (obj27 == null || (nint)obj27 == 19)
					{
						_003C_003E1__state = -2;
						AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						bool flag13 = obj12 == null;
						object obj36 = !flag13;
						if (obj36 == null)
						{
						}
						((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->SetResult();
					}
					return;
				}
			}
			else
			{
				OutOfMemoryException ex5 = new OutOfMemoryException();
			}
			// not recovered: Method not found @186C100
			_Canon2 = (System.__Canon)num4;
			goto IL_09f6;
			IL_0a25:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0a33;
			IL_02bb:
			System.__Canon result2 = taskAwaiter2.GetResult();
			bool flag14 = obj11 == null;
			object obj37 = !flag14;
			if (obj37 == null)
			{
				obj11 = 1;
			}
			Use((Session)(object)result2);
			Task task2 = Accounts.Renew((Session)(object)result2);
			bool flag15 = task2 == null;
			ex = null;
			obj16 = 0;
			_Canon2 = null;
			awaiter = (TaskAwaiter)0;
			if (!flag15)
			{
				TaskAwaiter awaiter3 = task2.GetAwaiter();
				if (awaiter.IsCompleted)
				{
					goto IL_033f;
				}
				_003C_003E1__state = 2;
				object obj38 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
				obj38 = awaiter;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD8BC0]
				object obj39 = 0;
				obj22 = obj39;
				AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
				reference = ref this;
				num4 = (nint)(&awaiter);
				num2 = 2;
				obj12 = 1;
				goto IL_089f;
			}
			goto IL_09f6;
			IL_0a33:
			NullReferenceException ex7 = new NullReferenceException();
			if (num4 == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj16 = 1;
			}
			else
			{
				if (num4 != 1)
				{
					// not recovered: Method not found @15D540C
					bool flag16 = obj12 == null;
					bool flag17 = num4 != 1;
					NullReferenceException ex8 = ex7;
					if (!flag17)
					{
						// not recovered: Method not found @3AE3D70
						// not recovered: Unmanaged memory load: [3CD4FE8]
						object obj40 = 0;
						object obj42 = default;
						object obj41 = obj42;
						// not recovered: Method not found @1834088
						object obj44 = default;
						object obj43 = obj44 & 1;
						if (obj43 != null)
						{
							object obj45 = 0;
							object obj47 = default;
							object obj46 = (object)(&obj47);
							object obj48 = 0;
							// not recovered: Method not found @3AE3D80
							_003C_003E1__state = -2;
							AsyncTaskMethodBuilder asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							// not recovered: Method not found @18338E0
							if (flag16)
							{
							}
							// not recovered: Unmanaged memory load: [v1067 @ X20_v17+v801 @ X21_v8*8]
							((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder4)->SetException((Exception)0);
							return;
						}
						// not recovered: Method not found @3AE3E10
						object obj49 = obj42;
						num4 = 61776440;
						// not recovered: Method not found @3AE3E20
						// not recovered: Method not found @3AE3D80
						NullReferenceException ex9 = default;
						ex8 = ex9;
						reference = ref *(_003CBeat_003Ed__94*)null;
					}
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @15D4904
					return;
				}
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				object obj50 = default;
				ex = (OutOfMemoryException)obj50;
			}
			obj27 = 0;
			goto IL_0de6;
			IL_0743:
			Task task3 = Recover((ApiException)_003C_003E7__wrap1);
			bool flag18 = task3 == null;
			ex = null;
			obj16 = 0;
			obj12 = 0;
			if (!flag18)
			{
				TaskAwaiter awaiter4 = task3.GetAwaiter();
				bool isCompleted = awaiter.IsCompleted;
				bool flag19 = !isCompleted;
				obj12 = 0;
				if (!flag19)
				{
					goto IL_07cb;
				}
				_003C_003E1__state = 3;
				object obj51 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
				obj51 = awaiter;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD8BC0]
				object obj52 = 0;
				obj22 = obj52;
				AsyncTaskMethodBuilder asyncTaskMethodBuilder5 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder5)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
				reference = ref this;
				num4 = (nint)(&awaiter);
				num2 = 3;
				obj12 = 1;
				goto IL_089f;
			}
			goto IL_0a25;
			IL_0231:
			object obj53 = obj;
			bool flag20 = obj11 == null;
			object obj54 = !flag20;
			if (obj54 == null)
			{
				obj11 = 1;
			}
			// not recovered: Unmanaged memory load: [3CD8BD0]
			object obj55 = 0;
			// not recovered: Unmanaged memory load: [v504 @ X0_v61+98]
			num3 = 0;
			// not recovered: Unmanaged memory load: [3CD8BA8]
			obj10 = 0;
			// not recovered: Unmanaged memory load: [v193 @ X9_v6 (System.Int32)+40]
			reference = ref *(_003CBeat_003Ed__94*)null;
			// not recovered: Method not found @1EDE980
			object obj56 = default;
			bool flag21 = obj56 == null;
			ex = null;
			obj16 = 0;
			obj22 = 0;
			_Canon2 = _Canon;
			taskAwaiter2 = (TaskAwaiter<System.__Canon>)0;
			awaiter = (TaskAwaiter)0;
			if (!flag21)
			{
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj58 = default;
				object obj57 = obj58 & 1;
				bool flag22 = obj57 == null;
				obj22 = 0;
				TaskAwaiter<System.__Canon> awaiter5 = default;
				taskAwaiter2 = awaiter5;
				if (!flag22)
				{
					goto IL_02bb;
				}
				_003C_003E1__state = 1;
				object obj59 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
				obj59 = awaiter5;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD8BB8]
				object obj60 = 0;
				obj22 = obj60;
				AsyncTaskMethodBuilder asyncTaskMethodBuilder6 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder6)->AwaitUnsafeOnCompleted(ref awaiter5, ref this);
				reference = ref this;
				num4 = (nint)(&awaiter5);
				awaiter = (TaskAwaiter)0;
				num2 = 1;
				obj12 = 1;
				goto IL_089f;
			}
			goto IL_0a04;
			IL_033f:
			awaiter.GetResult();
			bool flag23 = _003C_003E7__wrap2 != 1;
			obj12 = 0;
			if (!flag23)
			{
				ex2 = (ApiException)_003C_003E7__wrap1;
				if (obj11 != null)
				{
					bool flag24 = _003C_003E7__wrap1 == null;
					object obj61 = !flag24;
					if (obj61 != null)
					{
						goto IL_0658;
					}
					num4 = unchecked((nint)null);
				}
				else
				{
					bool flag25 = _003C_003E7__wrap1 == null;
					obj11 = 1;
					obj11 = 1;
					num4 = unchecked((nint)null);
					if (!flag25)
					{
						goto IL_0658;
					}
				}
				goto IL_0743;
			}
			goto IL_07d9;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001355")]
		[Address(RVA = "0x1A7818C", Offset = "0x1A7418C", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(_1);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200026B")]
	private struct _003CCall_003Ed__93<T> : IAsyncStateMachine
	{
		[Token(Token = "0x400186C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400186D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

		[Token(Token = "0x400186E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public string path;

		[Token(Token = "0x400186F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public object body;

		[Token(Token = "0x4001870")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x4001871")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private TaskAwaiter<T> _003C_003Eu__2;

		[Token(Token = "0x6001356")]
		[Address(RVA = "0x210F36C", Offset = "0x210B36C", Length = "0x7A4")]
		private unsafe void MoveNext()
		{
			int num;
			TaskAwaiter awaiter = default;
			object obj;
			TaskAwaiter<System.__Canon> taskAwaiter;
			if (_003C_003E1__state <= 1)
			{
				if (_003C_003E1__state != 0)
				{
					if (_003C_003E1__state == 1)
					{
						_ = 0;
						_003C_003E1__state = -1;
						// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Guard+<Call>d__93`1<T>)+38]
						taskAwaiter = (TaskAwaiter<System.__Canon>)0;
						num = 0;
						goto IL_025a;
					}
					goto IL_00fb;
				}
				_ = 0;
				_003C_003E1__state = -1;
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Guard+<Call>d__93`1<T>)+30]
				awaiter = (TaskAwaiter)0;
				obj = 1;
				goto IL_0798;
			}
			object obj2;
			object obj9 = default;
			object obj10 = default;
			string className;
			object obj7;
			nint num2 = default;
			object obj8;
			if (_003C_003E1__state != 2)
			{
				if (_003C_003E1__state != 3)
				{
					goto IL_00fb;
				}
				_ = 0;
				_003C_003E1__state = -1;
				obj2 = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Guard+<Call>d__93`1<T>)+38]
				taskAwaiter = (TaskAwaiter<System.__Canon>)0;
				num = 0;
			}
			else
			{
				_ = 0;
				_003C_003E1__state = -1;
				awaiter.GetResult();
				// not recovered: Unmanaged memory load: [3CD88F0]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v297 @ X0_v88+98]
				object obj5 = 0;
				ArgumentNullException ex = (ArgumentNullException)0;
				className = ((Exception)ex)._className;
				// not recovered: Method not found @1EDE980
				object obj6 = default;
				bool flag = obj6 == null;
				obj7 = 0;
				// not recovered: Unmanaged memory load: [v260 @ X8_v45+40]
				obj8 = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Guard+<Call>d__93`1<T>)+28]
				num2 = 0;
				obj9 = 0;
				obj10 = 0;
				if (flag)
				{
					goto IL_053c;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj12 = default;
				object obj11 = obj12 & 1;
				TaskAwaiter<System.__Canon> awaiter2 = default;
				if (obj11 == null)
				{
					_003C_003E1__state = 3;
					object obj13 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
					obj13 = awaiter2;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref System.Runtime.CompilerServices.Unsafe.As<_003CCall_003Ed__93<T>, _003CCall_003Ed__93<System.__Canon>>(ref this));
					return;
				}
				obj2 = 0;
				taskAwaiter = awaiter2;
				num = 1;
			}
			System.__Canon result = taskAwaiter.GetResult();
			System.__Canon result2 = result;
			goto IL_071d;
			IL_025a:
			System.__Canon result3 = taskAwaiter.GetResult();
			obj2 = 0;
			result2 = result3;
			goto IL_071d;
			IL_00fb:
			nint num3;
			object obj14;
			if (LoggedIn)
			{
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Guard+<Call>d__93`1<T>)+20]
				obj14 = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Guard+<Call>d__93`1<T>)+28]
				num3 = 0;
				goto IL_0190;
			}
			Task task = Login();
			if (task == null)
			{
				goto IL_054a;
			}
			TaskAwaiter awaiter3 = task.GetAwaiter();
			if (awaiter.IsCompleted)
			{
				obj = 0;
				goto IL_0798;
			}
			_003C_003E1__state = 0;
			object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			obj15 = awaiter;
			// not recovered: Method not found @1833880
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter, ref System.Runtime.CompilerServices.Unsafe.As<_003CCall_003Ed__93<T>, _003CCall_003Ed__93<System.__Canon>>(ref this));
			return;
			IL_0798:
			awaiter.GetResult();
			// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Guard+<Call>d__93`1<T>)+20]
			obj14 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Guard+<Call>d__93`1<T>)+28]
			num3 = 0;
			bool flag2 = obj == null;
			obj9 = 0;
			obj10 = 0;
			if (!flag2)
			{
				obj9 = 0;
				obj10 = 0;
			}
			goto IL_0190;
			IL_0190:
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj16 = 0;
			object obj17 = obj16;
			// not recovered: Unmanaged memory load: [v290 @ X8_v30+98]
			object obj18 = 0;
			ArgumentNullException ex2 = (ArgumentNullException)0;
			className = ((Exception)ex2)._className;
			// not recovered: Method not found @1EDE980
			object obj19 = default;
			if (obj19 != null)
			{
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj21 = default;
				object obj20 = obj21 & 1;
				bool flag3 = obj20 == null;
				TaskAwaiter<System.__Canon> awaiter4 = default;
				taskAwaiter = awaiter4;
				num = 1;
				if (!flag3)
				{
					goto IL_025a;
				}
				_003C_003E1__state = 1;
				object obj22 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
				obj22 = awaiter4;
				// not recovered: Method not found @1833880
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter4, ref System.Runtime.CompilerServices.Unsafe.As<_003CCall_003Ed__93<T>, _003CCall_003Ed__93<System.__Canon>>(ref this));
				return;
			}
			NullReferenceException ex3 = new NullReferenceException();
			obj7 = 0;
			// not recovered: Unmanaged memory load: [v209 @ X8_v31+40]
			obj8 = 0;
			num2 = num3;
			goto IL_053c;
			IL_071d:
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			bool flag4 = num == 0;
			object obj23 = !flag4;
			if (obj23 == null)
			{
			}
			bool flag5 = obj2 == null;
			object obj24 = !flag5;
			if (obj24 == null)
			{
			}
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder4)->SetResult(result2);
			return;
			IL_053c:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_054a;
			IL_054a:
			NullReferenceException ex5 = new NullReferenceException();
			bool flag6 = num2 != 1;
			NullReferenceException ex6 = ex5;
			if (!flag6)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj25 = 0;
				object obj27 = default;
				object obj26 = obj27;
				// not recovered: Method not found @1834088
				object obj29 = default;
				object obj28 = obj29 & 1;
				if (obj28 != null)
				{
					object obj30 = 0;
					object obj32 = default;
					object obj31 = (object)(&obj32);
					object obj33 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder5 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					bool flag7 = obj9 == null;
					object obj34 = !flag7;
					if (obj34 == null)
					{
					}
					bool flag8 = obj10 == null;
					object obj35 = !flag8;
					if (obj35 == null)
					{
					}
					// not recovered: Unmanaged memory load: [v635 @ X21_v9+v465 @ X22_v5*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder5)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj36 = obj27;
				num2 = 61776440;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				obj8 = 0;
				NullReferenceException ex7 = default;
				ex6 = ex7;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001357")]
		[Address(RVA = "0x210FB10", Offset = "0x210BB10", Length = "0x4C")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @22DEB70
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200026C")]
	private struct _003CGetDead_003Ed__75 : IAsyncStateMachine
	{
		[Token(Token = "0x4001872")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4001873")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<string[]> _003C_003Et__builder;

		[Token(Token = "0x4001874")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string[] ids;

		[Token(Token = "0x4001875")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public bool wholeRoom;

		[Token(Token = "0x4001876")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<DeadPlayers> _003C_003Eu__1;

		[Token(Token = "0x6001358")]
		[Address(RVA = "0x1A781F4", Offset = "0x1A741F4", Length = "0x3D4")]
		private unsafe void MoveNext()
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			TaskAwaiter<System.__Canon> taskAwaiter;
			object obj4;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CD8BF0]
				object obj2 = 0;
				object obj3 = new object();
				bool flag = obj3 == null;
				obj4 = null;
				if (flag)
				{
					goto IL_01f3;
				}
				object obj5 = obj3 + 16;
				obj5 = ids;
				// not recovered: Method not found @1833880
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v282 @ X0_v58+98]
				object obj7 = 0;
				object obj8 = obj3 + 24;
				// not recovered: Unmanaged memory load: [v284 @ X8_v35+A8]
				obj8 = 0;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD8BF8]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [3CD8BE8]
				object obj10 = 0;
				object obj11 = (wholeRoom ? 1 : 0) ^ 1;
				object obj12 = obj10;
				// not recovered: Method not found @1E8C768
				object obj13 = default;
				bool flag2 = obj13 == null;
				obj4 = obj3;
				if (flag2)
				{
					goto IL_0201;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj15 = default;
				object obj14 = obj15 & 1;
				bool flag3 = obj14 == null;
				object obj16 = !flag3;
				TaskAwaiter<System.__Canon> awaiter = default;
				taskAwaiter = awaiter;
				if (obj16 == null)
				{
					_003C_003E1__state = 0;
					object obj17 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					obj17 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<DeadPlayers>)0;
				_003C_003E1__state = -1;
				taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			}
			System.__Canon result = taskAwaiter.GetResult();
			if (result != null)
			{
				// not recovered: Unmanaged memory load: [v88 @ X0_v4 (System.__Canon)+18]
				if ((nint)0 != 0)
				{
					object obj18 = obj;
					bool flag4 = _003C_003E1__state == 0;
					object obj19 = !flag4;
					if (obj19 == null)
					{
					}
					// not recovered: Unmanaged memory load: [3CD7768]
					object obj20 = 0;
					// not recovered: Unmanaged memory load: [v181 @ X0_v12+98]
					object obj21 = 0;
					object obj22 = obj20;
					// not recovered: Unmanaged memory load: [v212 @ X8_v10+98]
					object obj23 = 0;
					// not recovered: Unmanaged memory load: [v148 @ X9_v3+58]
					nint num = 0;
					// not recovered: Unmanaged memory load: [v160 @ X8_v11+18]
					if ((DateTime)num != (DateTime)0)
					{
						DateTime utcNow = DateTime.UtcNow;
						object obj24 = obj;
						// not recovered: Unmanaged memory load: [v347 @ X8_v12+98]
						object obj25 = 0;
					}
				}
				_003C_003E1__state = -2;
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				// not recovered: Unmanaged memory load: [v88 @ X0_v4 (System.__Canon)+10]
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetResult((System.__Canon)0);
				return;
			}
			NullReferenceException ex = new NullReferenceException();
			obj4 = null;
			goto IL_01f3;
			IL_0201:
			NullReferenceException ex2 = new NullReferenceException();
			bool flag5 = (nint)obj4 != 1;
			NullReferenceException ex3 = ex2;
			if (!flag5)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj26 = 0;
				object obj28 = default;
				object obj27 = obj28;
				// not recovered: Method not found @1834088
				object obj30 = default;
				object obj29 = obj30 & 1;
				if (obj29 != null)
				{
					object obj31 = 0;
					object obj33 = default;
					object obj32 = (object)(&obj33);
					object obj34 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v354 @ X20_v10+v245 @ X22_v3*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj35 = obj28;
				obj4 = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				object obj12 = 0;
				NullReferenceException ex4 = default;
				ex3 = ex4;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_01f3:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_0201;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001359")]
		[Address(RVA = "0x1A785C8", Offset = "0x1A745C8", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @22DEB70
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200026D")]
	private struct _003CGetMode_003Ed__69 : IAsyncStateMachine
	{
		[Token(Token = "0x4001877")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4001878")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		[Token(Token = "0x4001879")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private TaskAwaiter<State> _003C_003Eu__1;

		[Token(Token = "0x600135A")]
		[Address(RVA = "0x1A78630", Offset = "0x1A74630", Length = "0x274")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			object obj6;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CD8C18]
				object obj = 0;
				// not recovered: Unmanaged memory load: [3CD8C08]
				object obj2 = 0;
				// not recovered: Method not found @1EDE980
				object obj3 = default;
				bool flag = obj3 == null;
				object obj4 = 0;
				object obj5 = 0;
				obj6 = 0;
				if (flag)
				{
					goto IL_0197;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj8 = default;
				object obj7 = obj8 & 1;
				bool flag2 = obj7 == null;
				object obj9 = !flag2;
				TaskAwaiter<System.__Canon> awaiter = default;
				taskAwaiter = awaiter;
				obj4 = 0;
				obj5 = 0;
				if (obj9 == null)
				{
					_003C_003E1__state = 0;
					object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
					obj10 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<State>)0;
				_003C_003E1__state = -1;
				taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			}
			System.__Canon result = taskAwaiter.GetResult();
			if (result != null)
			{
				_003C_003E1__state = -2;
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				// not recovered: Unmanaged memory load: [v80 @ X0_v4 (System.__Canon)+10]
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetResult((System.__Canon)0);
				return;
			}
			NullReferenceException ex = new NullReferenceException();
			obj6 = 0;
			goto IL_0197;
			IL_0197:
			NullReferenceException ex2 = new NullReferenceException();
			bool flag3 = (nint)obj6 != 1;
			NullReferenceException ex3 = ex2;
			if (!flag3)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj11 = 0;
				object obj13 = default;
				object obj12 = obj13;
				// not recovered: Method not found @1834088
				object obj15 = default;
				object obj14 = obj15 & 1;
				if (obj14 != null)
				{
					object obj16 = 0;
					object obj18 = default;
					object obj17 = (object)(&obj18);
					object obj19 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v248 @ X20_v7+v156 @ X22_v1*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj20 = obj13;
				obj6 = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				object obj5 = 0;
				NullReferenceException ex4 = default;
				ex3 = ex4;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600135B")]
		[Address(RVA = "0x1A788A4", Offset = "0x1A748A4", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @22DEB70
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200026E")]
	private struct _003CGetMove_003Ed__76 : IAsyncStateMachine
	{
		[Token(Token = "0x400187A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400187B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		[Token(Token = "0x400187C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string room;

		[Token(Token = "0x400187D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string[] ids;

		[Token(Token = "0x400187E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<Move> _003C_003Eu__1;

		[Token(Token = "0x600135C")]
		[Address(RVA = "0x1A7890C", Offset = "0x1A7490C", Length = "0x2EC")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			object obj3;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CD8C30]
				object obj = 0;
				object obj2 = new object();
				bool flag = obj2 == null;
				obj3 = null;
				if (flag)
				{
					goto IL_0205;
				}
				object obj4 = obj2 + 16;
				obj4 = room;
				// not recovered: Method not found @1833880
				object obj5 = obj2 + 24;
				obj5 = ids;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD8C38]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3CD8C28]
				object obj7 = 0;
				object obj8 = obj7;
				// not recovered: Method not found @1E8C768
				object obj9 = default;
				bool flag2 = obj9 == null;
				obj3 = obj2;
				if (flag2)
				{
					goto IL_0213;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj11 = default;
				object obj10 = obj11 & 1;
				bool flag3 = obj10 == null;
				object obj12 = !flag3;
				TaskAwaiter<System.__Canon> awaiter = default;
				taskAwaiter = awaiter;
				if (obj12 == null)
				{
					_003C_003E1__state = 0;
					object obj13 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					obj13 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<Move>)0;
				_003C_003E1__state = -1;
				taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			}
			System.__Canon result = taskAwaiter.GetResult();
			if (result != null)
			{
				_003C_003E1__state = -2;
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				// not recovered: Unmanaged memory load: [v77 @ X0_v4 (System.__Canon)+10]
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetResult((System.__Canon)0);
				return;
			}
			NullReferenceException ex = new NullReferenceException();
			obj3 = null;
			goto IL_0205;
			IL_0213:
			NullReferenceException ex2 = new NullReferenceException();
			bool flag4 = (nint)obj3 != 1;
			NullReferenceException ex3 = ex2;
			if (!flag4)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj14 = 0;
				object obj16 = default;
				object obj15 = obj16;
				// not recovered: Method not found @1834088
				object obj18 = default;
				object obj17 = obj18 & 1;
				if (obj17 != null)
				{
					object obj19 = 0;
					object obj21 = default;
					object obj20 = (object)(&obj21);
					object obj22 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v273 @ X20_v9+v172 @ X22_v1*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj23 = obj16;
				obj3 = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				object obj8 = 0;
				NullReferenceException ex4 = default;
				ex3 = ex4;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0205:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_0213;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600135D")]
		[Address(RVA = "0x1A78BF8", Offset = "0x1A74BF8", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @22DEB70
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200026F")]
	private struct _003CGetTicket_003Ed__70 : IAsyncStateMachine
	{
		[Token(Token = "0x400187F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4001880")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		[Token(Token = "0x4001881")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private TaskAwaiter<Ticket> _003C_003Eu__1;

		[Token(Token = "0x600135E")]
		[Address(RVA = "0x1A78C60", Offset = "0x1A74C60", Length = "0x294")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			object obj5;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CD8C50]
				object obj = 0;
				// not recovered: Unmanaged memory load: [3CD8C48]
				object obj2 = 0;
				object obj3 = obj2;
				// not recovered: Method not found @1E8C768
				object obj4 = default;
				bool flag = obj4 == null;
				obj5 = 0;
				if (flag)
				{
					goto IL_0180;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj7 = default;
				object obj6 = obj7 & 1;
				bool flag2 = obj6 == null;
				object obj8 = !flag2;
				TaskAwaiter<System.__Canon> awaiter = default;
				taskAwaiter = awaiter;
				if (obj8 == null)
				{
					_003C_003E1__state = 0;
					object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
					obj9 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<Ticket>)0;
				_003C_003E1__state = -1;
				taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			}
			System.__Canon result = taskAwaiter.GetResult();
			if (result != null)
			{
				_003C_003E1__state = -2;
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				// not recovered: Unmanaged memory load: [v83 @ X0_v4 (System.__Canon)+10]
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetResult((System.__Canon)0);
				return;
			}
			NullReferenceException ex = new NullReferenceException();
			obj5 = 0;
			goto IL_0180;
			IL_0180:
			NullReferenceException ex2 = new NullReferenceException();
			bool flag3 = (nint)obj5 != 1;
			NullReferenceException ex3 = ex2;
			if (!flag3)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj10 = 0;
				object obj12 = default;
				object obj11 = obj12;
				// not recovered: Method not found @1834088
				object obj14 = default;
				object obj13 = obj14 & 1;
				if (obj13 != null)
				{
					object obj15 = 0;
					object obj17 = default;
					object obj16 = (object)(&obj17);
					object obj18 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v251 @ X20_v7+v155 @ X22_v1*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj19 = obj12;
				obj5 = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				object obj3 = 0;
				NullReferenceException ex4 = default;
				ex3 = ex4;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600135F")]
		[Address(RVA = "0x1A78EF4", Offset = "0x1A74EF4", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @22DEB70
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000270")]
	private struct _003CGetTop_003Ed__73 : IAsyncStateMachine
	{
		[Token(Token = "0x4001882")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4001883")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<Score[]> _003C_003Et__builder;

		[Token(Token = "0x4001884")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string stat;

		[Token(Token = "0x4001885")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public int count;

		[Token(Token = "0x4001886")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<Board> _003C_003Eu__1;

		[Token(Token = "0x6001360")]
		[Address(RVA = "0x1A78F5C", Offset = "0x1A74F5C", Length = "0x2E4")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			object obj3;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CD8C68]
				object obj = 0;
				object obj2 = new object();
				bool flag = obj2 == null;
				obj3 = null;
				if (flag)
				{
					goto IL_01e5;
				}
				object obj4 = obj2 + 16;
				obj4 = stat;
				// not recovered: Method not found @1833880
				_ = count;
				// not recovered: Unmanaged memory load: [3CD8C78]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3CD8C70]
				object obj6 = 0;
				object obj7 = obj6;
				// not recovered: Method not found @1E8C768
				object obj8 = default;
				bool flag2 = obj8 == null;
				obj3 = obj2;
				if (flag2)
				{
					goto IL_01f3;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj10 = default;
				object obj9 = obj10 & 1;
				bool flag3 = obj9 == null;
				object obj11 = !flag3;
				TaskAwaiter<System.__Canon> awaiter = default;
				taskAwaiter = awaiter;
				if (obj11 == null)
				{
					_003C_003E1__state = 0;
					object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					obj12 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<Board>)0;
				_003C_003E1__state = -1;
				taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			}
			System.__Canon result = taskAwaiter.GetResult();
			if (result != null)
			{
				_003C_003E1__state = -2;
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				// not recovered: Unmanaged memory load: [v77 @ X0_v4 (System.__Canon)+20]
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetResult((System.__Canon)0);
				return;
			}
			NullReferenceException ex = new NullReferenceException();
			obj3 = null;
			goto IL_01e5;
			IL_01f3:
			NullReferenceException ex2 = new NullReferenceException();
			bool flag4 = (nint)obj3 != 1;
			NullReferenceException ex3 = ex2;
			if (!flag4)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj13 = 0;
				object obj15 = default;
				object obj14 = obj15;
				// not recovered: Method not found @1834088
				object obj17 = default;
				object obj16 = obj17 & 1;
				if (obj16 != null)
				{
					object obj18 = 0;
					object obj20 = default;
					object obj19 = (object)(&obj20);
					object obj21 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v273 @ X20_v9+v174 @ X22_v1*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj22 = obj15;
				obj3 = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				object obj7 = 0;
				NullReferenceException ex4 = default;
				ex3 = ex4;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_01e5:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_01f3;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001361")]
		[Address(RVA = "0x1A79240", Offset = "0x1A75240", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @22DEB70
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000271")]
	private struct _003CLightScan_003Ed__89 : IAsyncStateMachine
	{
		[Token(Token = "0x4001887")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4001888")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4001889")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private TaskAwaiter<Report> _003C_003Eu__1;

		[Token(Token = "0x400188A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x6001362")]
		[Address(RVA = "0x1A792A8", Offset = "0x1A752A8", Length = "0x4CC")]
		private unsafe void MoveNext()
		{
			TaskAwaiter awaiter = default;
			TaskAwaiter<System.__Canon> taskAwaiter;
			object obj20;
			DateTime dateTime;
			if (_003C_003E1__state != 0)
			{
				if (_003C_003E1__state == 1)
				{
					_003C_003Eu__2 = (TaskAwaiter)0;
					_003C_003E1__state = -1;
					awaiter = _003C_003Eu__2;
					goto IL_0664;
				}
				// not recovered: Unmanaged memory load: [3CD7768]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [3CD88F0]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v161 @ X8_v34+98]
				object obj4 = 0;
				object obj5 = obj3;
				// not recovered: Unmanaged memory load: [3CD8B20]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v178 @ X0_v61+98]
				object obj7 = 0;
				object obj8 = obj6;
				// not recovered: Unmanaged memory load: [v165 @ X8_v35+18]
				int num3 = 0;
				// not recovered: Unmanaged memory load: [v232 @ X0_v63+98]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v234 @ X8_v38+10]
				Func<System.__Canon> function = (Func<System.__Canon>)0;
				// not recovered: Unmanaged memory load: [v234 @ X8_v38+10]
				bool flag = (nint)0 == 0;
				object obj10 = !flag;
				if (obj10 == null)
				{
					// not recovered: Unmanaged memory load: [3CD8C98]
					object obj11 = 0;
					object obj12 = default;
					Func<System.__Canon> func = new Func<System.__Canon>(obj9, (IntPtr)obj12);
					// not recovered: Unmanaged memory load: [3CD8CA8]
					obj12 = 0;
					nint num = (nint)obj12;
					object obj13 = obj6;
					// not recovered: Unmanaged memory load: [v399 @ X8_v51+98]
					object obj14 = 0;
					// not recovered: Unmanaged memory load: [v399 @ X8_v51+98]
					object obj15 = (nint)0 + (nint)16;
					// not recovered: Method not found @1833880
					function = func;
				}
				// not recovered: Unmanaged memory load: [3CD8CA0]
				object obj16 = 0;
				dateTime = (DateTime)obj16;
				Task<System.__Canon> task = Task.Run(function);
				if (task == null)
				{
					NullReferenceException ex = new NullReferenceException();
					goto IL_03d7;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj18 = default;
				object obj17 = obj18 & 1;
				TaskAwaiter<System.__Canon> awaiter2 = default;
				if (obj17 == null)
				{
					_003C_003E1__state = 0;
					object obj19 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
					obj19 = awaiter2;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					return;
				}
				taskAwaiter = awaiter2;
				obj20 = 0;
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<Report>)0;
				_003C_003E1__state = -1;
				taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
				obj20 = 1;
			}
			System.__Canon result = taskAwaiter.GetResult();
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj21 = 0;
			if (obj20 != null)
			{
			}
			if (LoggedIn)
			{
				object obj22 = obj21;
				// not recovered: Unmanaged memory load: [v267 @ X8_v7+98]
				object obj23 = 0;
				// not recovered: Unmanaged memory load: [3CD7768]
				object obj24 = 0;
				object obj25 = obj24;
				if (obj20 != null)
				{
				}
				// not recovered: Unmanaged memory load: [v358 @ X0_v10+98]
				object obj26 = 0;
				// not recovered: Unmanaged memory load: [v153 @ X8_v10+18]
				dateTime = (DateTime)0;
				// not recovered: Unmanaged memory load: [v269 @ X8_v8+58]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v153 @ X8_v10+18]
				if (!((DateTime)num2 == (DateTime)0))
				{
					PlanScan();
					bool flag2 = result == null;
					nint num = 0;
					if (flag2)
					{
						goto IL_03d7;
					}
					List<string> _ = ((Report)(object)result).Lines();
					Keep(_);
					Task task2 = Ping();
					bool flag3 = task2 == null;
					num = 0;
					if (flag3)
					{
						goto IL_03e5;
					}
					TaskAwaiter awaiter3 = task2.GetAwaiter();
					bool isCompleted = awaiter.IsCompleted;
					bool flag4 = !isCompleted;
					object obj27 = !flag4;
					if (obj27 == null)
					{
						_003C_003E1__state = 1;
						object obj28 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
						obj28 = awaiter;
						// not recovered: Method not found @1833880
						AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0664;
				}
			}
			goto IL_0247;
			IL_03e5:
			NullReferenceException ex2 = new NullReferenceException();
			bool flag5 = dateTime != (DateTime)(object)1;
			NullReferenceException ex3 = ex2;
			if (!flag5)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj29 = 0;
				object obj31 = default;
				object obj30 = obj31;
				// not recovered: Method not found @1834088
				object obj33 = default;
				object obj32 = obj33 & 1;
				if (obj32 != null)
				{
					object obj34 = 0;
					object obj36 = default;
					object obj35 = (object)(&obj36);
					object obj37 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v498 @ X20_v10+v278 @ X22_v3*8]
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj38 = obj31;
				dateTime = (DateTime)(61775872 + 568);
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				nint num = 0;
				NullReferenceException ex4 = default;
				ex3 = ex4;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_03d7:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_03e5;
			IL_0247:
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder4)->SetResult();
			return;
			IL_0664:
			awaiter.GetResult();
			goto IL_0247;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001363")]
		[Address(RVA = "0x1A79774", Offset = "0x1A75774", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(_1);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000272")]
	private struct _003CPeek_003Ed__87 : IAsyncStateMachine
	{
		[Token(Token = "0x400188B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400188C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x400188D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private TaskAwaiter<List<string>> _003C_003Eu__1;

		[Token(Token = "0x6001364")]
		[Address(RVA = "0x1A797DC", Offset = "0x1A757DC", Length = "0x3DC")]
		private unsafe void MoveNext()
		{
			// not recovered: Unmanaged memory load: [3CD7768]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj2 = 0;
			TaskAwaiter<System.__Canon> taskAwaiter;
			if (_003C_003E1__state != 0)
			{
				object obj3 = obj;
				object obj4 = obj2;
				// not recovered: Unmanaged memory load: [v71 @ X0_v23+98]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3CD8B20]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v112 @ X8_v18+98]
				object obj7 = 0;
				object obj8 = obj6;
				// not recovered: Unmanaged memory load: [v74 @ X9_v4+18]
				_ = 0;
				// not recovered: Unmanaged memory load: [v127 @ X0_v26+98]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v129 @ X8_v21+8]
				Func<System.__Canon> function = (Func<System.__Canon>)0;
				// not recovered: Unmanaged memory load: [v129 @ X8_v21+8]
				bool flag = (nint)0 == 0;
				object obj10 = !flag;
				if (obj10 == null)
				{
					// not recovered: Unmanaged memory load: [3CD8CB8]
					object obj11 = 0;
					object obj12 = default;
					Func<System.__Canon> func = new Func<System.__Canon>(obj9, (IntPtr)obj12);
					// not recovered: Unmanaged memory load: [3CD8CC8]
					obj12 = 0;
					nint num = (nint)obj12;
					object obj13 = obj6;
					// not recovered: Unmanaged memory load: [v207 @ X8_v43+98]
					object obj14 = 0;
					// not recovered: Unmanaged memory load: [v207 @ X8_v43+98]
					object obj15 = (nint)0 + (nint)8;
					// not recovered: Method not found @1833880
					function = func;
				}
				// not recovered: Unmanaged memory load: [3CD8CC0]
				object obj16 = 0;
				object obj17 = obj16;
				Task<System.__Canon> task = Task.Run(function);
				if (task == null)
				{
					NullReferenceException ex = new NullReferenceException();
					bool flag2 = (nint)obj16 != 1;
					NullReferenceException ex2 = ex;
					if (!flag2)
					{
						// not recovered: Method not found @3AE3D70
						// not recovered: Unmanaged memory load: [3CD4FE8]
						object obj18 = 0;
						object obj20 = default;
						object obj19 = obj20;
						// not recovered: Method not found @1834088
						object obj22 = default;
						object obj21 = obj22 & 1;
						if (obj21 != null)
						{
							object obj23 = 0;
							object obj25 = default;
							object obj24 = (object)(&obj25);
							object obj26 = 0;
							// not recovered: Method not found @3AE3D80
							_003C_003E1__state = -2;
							AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							// not recovered: Method not found @18338E0
							// not recovered: Unmanaged memory load: [v373 @ X20_v13+v262 @ X22_v5*8]
							((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetException((Exception)0);
							return;
						}
						// not recovered: Method not found @3AE3E10
						object obj27 = obj20;
						obj17 = 61775872 + 568;
						// not recovered: Method not found @3AE3E20
						// not recovered: Method not found @3AE3D80
						nint num = 0;
						NullReferenceException ex3 = default;
						ex2 = ex3;
					}
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @15D4904
					return;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj29 = default;
				object obj28 = obj29 & 1;
				bool flag3 = obj28 == null;
				object obj30 = !flag3;
				TaskAwaiter<System.__Canon> awaiter = default;
				taskAwaiter = awaiter;
				if (obj30 == null)
				{
					_003C_003E1__state = 0;
					object obj31 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
					obj31 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<List<string>>)0;
				_003C_003E1__state = -1;
				taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			}
			System.__Canon result = taskAwaiter.GetResult();
			bool flag4 = _003C_003E1__state == 0;
			object obj32 = !flag4;
			if (obj32 == null)
			{
			}
			if (LoggedIn)
			{
				object obj33 = obj2;
				object obj34 = obj;
				// not recovered: Unmanaged memory load: [v180 @ X8_v8+98]
				object obj35 = 0;
				bool flag5 = _003C_003E1__state == 0;
				object obj36 = !flag5;
				if (obj36 == null)
				{
				}
				// not recovered: Unmanaged memory load: [v213 @ X0_v13+98]
				object obj37 = 0;
				// not recovered: Unmanaged memory load: [v182 @ X8_v9+58]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v197 @ X8_v11+18]
				bool flag6 = (DateTime)num2 == (DateTime)0;
				bool flag7 = !flag6;
				object obj38 = !flag7;
				if (obj38 == null)
				{
					PlanPeek();
					Keep((List<string>)(object)result);
				}
			}
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001365")]
		[Address(RVA = "0x1A79BB8", Offset = "0x1A75BB8", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(_1);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000273")]
	private struct _003CPing_003Ed__90 : IAsyncStateMachine
	{
		[Token(Token = "0x400188E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400188F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4001890")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private int _003C_003E7__wrap1;

		[Token(Token = "0x4001891")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private ApiException _003Cerror_003E5__3;

		[Token(Token = "0x4001892")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<Pong> _003C_003Eu__1;

		[Token(Token = "0x4001893")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x6001366")]
		[Address(RVA = "0x1A79C20", Offset = "0x1A75C20", Length = "0x768")]
		private unsafe void MoveNext()
		{
			TaskAwaiter awaiter = default;
			object obj = default;
			TaskAwaiter<System.__Canon> taskAwaiter;
			object obj21;
			object obj22;
			DateTime dateTime;
			if (_003C_003E1__state != 0)
			{
				if (_003C_003E1__state == 1)
				{
					_003C_003Eu__2 = (TaskAwaiter)0;
					_003C_003E1__state = -1;
					awaiter = _003C_003Eu__2;
					obj = 0;
					goto IL_030f;
				}
				// not recovered: Unmanaged memory load: [3CD8CE8]
				object obj2 = 0;
				object obj3 = new object();
				double realtimeSinceStartupAsDouble = Time.realtimeSinceStartupAsDouble;
				bool flag = obj3 == null;
				dateTime = (DateTime)0;
				if (flag)
				{
					goto IL_041c;
				}
				// not recovered: Unmanaged memory load: [3CD88F0]
				object obj4 = 0;
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v501 @ X0_v77+98]
				object obj6 = 0;
				object obj7 = obj3 + 24;
				// not recovered: Unmanaged memory load: [v503 @ X8_v51+A8]
				obj7 = 0;
				// not recovered: Method not found @1833880
				object obj8 = obj4;
				// not recovered: Unmanaged memory load: [v546 @ X0_v83+98]
				object obj9 = 0;
				object obj10 = obj3 + 32;
				// not recovered: Unmanaged memory load: [v548 @ X8_v55+20]
				obj10 = 0;
				// not recovered: Method not found @1833880
				object obj11 = obj4;
				_003C_003E7__wrap1 = 0;
				// not recovered: Unmanaged memory load: [3CD8CF0]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v560 @ X8_v56+98]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [3CD8CD0]
				object obj14 = 0;
				// not recovered: Unmanaged memory load: [v123 @ X8_v57+40]
				object obj15 = 0;
				// not recovered: Method not found @1EDE980
				object obj16 = default;
				bool flag2 = obj16 == null;
				object obj17 = 0;
				dateTime = (DateTime)obj3;
				obj = 66646016;
				if (flag2)
				{
					goto IL_042a;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj19 = default;
				object obj18 = obj19 & 1;
				TaskAwaiter<System.__Canon> awaiter2 = default;
				if (obj18 == null)
				{
					_003C_003E1__state = 0;
					object obj20 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					obj20 = awaiter2;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					return;
				}
				obj17 = 0;
				taskAwaiter = awaiter2;
				obj21 = 1;
				obj = 66646016;
				obj22 = 0;
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<Pong>)0;
				_003C_003E1__state = -1;
				taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
				obj21 = 0;
				obj22 = 1;
			}
			System.__Canon result = taskAwaiter.GetResult();
			if (result != null)
			{
				// not recovered: Unmanaged memory load: [v128 @ X0_v4 (System.__Canon)+10]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [3CD88F0]
					object obj23 = 0;
					object obj24 = obj23;
					if (obj22 != null)
					{
					}
					// not recovered: Unmanaged memory load: [3CD7768]
					object obj25 = 0;
					// not recovered: Unmanaged memory load: [v281 @ X0_v23+98]
					object obj26 = 0;
					object obj27 = obj25;
					// not recovered: Unmanaged memory load: [v416 @ X8_v19+98]
					object obj28 = 0;
					// not recovered: Unmanaged memory load: [v418 @ X8_v20+18]
					dateTime = (DateTime)0;
					// not recovered: Unmanaged memory load: [v287 @ X9_v4+58]
					nint num = 0;
					// not recovered: Unmanaged memory load: [v418 @ X8_v20+18]
					if ((DateTime)num != (DateTime)0)
					{
						DateTime utcNow = DateTime.UtcNow;
						object obj29 = obj23;
						// not recovered: Unmanaged memory load: [v515 @ X8_v22+98]
						object obj30 = 0;
						obj = 0;
					}
					else
					{
						obj = 0;
					}
					object obj15 = 0;
					obj21 = 1;
				}
				else
				{
					dateTime = (DateTime)0;
					obj = 0;
				}
				if (_003C_003E7__wrap1 != 1)
				{
					goto IL_031d;
				}
				bool flag3 = obj21 == null;
				object obj31 = !flag3;
				if (obj31 == null)
				{
				}
				Task task = Recover(_003Cerror_003E5__3);
				if (task != null)
				{
					TaskAwaiter awaiter3 = task.GetAwaiter();
					if (awaiter.IsCompleted)
					{
						goto IL_030f;
					}
					_003C_003E1__state = 1;
					object obj32 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
					obj32 = awaiter;
					// not recovered: Method not found @1833880
					bool flag4 = obj == null;
					object obj33 = !flag4;
					if (obj33 == null)
					{
					}
					AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_0438;
			}
			NullReferenceException ex = new NullReferenceException();
			dateTime = (DateTime)0;
			goto IL_041c;
			IL_030f:
			awaiter.GetResult();
			goto IL_031d;
			IL_0438:
			NullReferenceException ex2 = new NullReferenceException();
			bool flag5 = dateTime != (DateTime)(object)1;
			NullReferenceException ex3 = ex2;
			if (!flag5)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj34 = 0;
				object obj36 = default;
				object obj35 = obj36;
				// not recovered: Method not found @1834088
				object obj38 = default;
				object obj37 = obj38 & 1;
				if (obj37 != null)
				{
					object obj39 = 0;
					object obj41 = default;
					object obj40 = (object)(&obj41);
					object obj42 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					bool flag6 = obj == null;
					object obj43 = !flag6;
					if (obj43 == null)
					{
					}
					// not recovered: Unmanaged memory load: [v573 @ X20_v11+v334 @ X21_v4*8]
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj44 = obj36;
				dateTime = (DateTime)(61775872 + 568);
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				object obj15 = 0;
				NullReferenceException ex4 = default;
				ex3 = ex4;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_041c:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_042a;
			IL_042a:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0438;
			IL_031d:
			object obj45 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj45 = 0;
			// not recovered: Method not found @1833880
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			bool flag7 = obj == null;
			object obj46 = !flag7;
			if (obj46 == null)
			{
			}
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder4)->SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001367")]
		[Address(RVA = "0x1A7A388", Offset = "0x1A76388", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(_1);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000274")]
	private struct _003CProve_003Ed__91 : IAsyncStateMachine
	{
		[Token(Token = "0x4001894")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4001895")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<Proof> _003C_003Et__builder;

		[Token(Token = "0x4001896")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private _003C_003Ec__DisplayClass91_0 _003C_003E8__1;

		[Token(Token = "0x4001897")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private string _003Creport_003E5__2;

		[Token(Token = "0x4001898")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private string _003Ckey_003E5__3;

		[Token(Token = "0x4001899")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<Challenge> _003C_003Eu__1;

		[Token(Token = "0x400189A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private TaskAwaiter<List<string>> _003C_003Eu__2;

		[Token(Token = "0x400189B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
		private TaskAwaiter<HeadsetInfo> _003C_003Eu__3;

		[Token(Token = "0x400189C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x50")]
		private TaskAwaiter<Report> _003C_003Eu__4;

		[Token(Token = "0x400189D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x58")]
		private TaskAwaiter<string> _003C_003Eu__5;

		[Token(Token = "0x6001368")]
		[Address(RVA = "0x1A7A3F0", Offset = "0x1A763F0", Length = "0xC88")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			object obj;
			TaskAwaiter<System.__Canon> taskAwaiter2;
			int num;
			TaskAwaiter<System.__Canon> taskAwaiter3;
			TaskAwaiter<System.__Canon> taskAwaiter4;
			object obj2;
			object obj3;
			string text;
			TaskAwaiter<System.__Canon> taskAwaiter5;
			object obj4;
			nint num2 = default;
			if (_003C_003E1__state <= 2)
			{
				if (_003C_003E1__state == 0)
				{
					_003C_003Eu__1 = (TaskAwaiter<Challenge>)0;
					_003C_003E1__state = -1;
					taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
					obj = 1;
					goto IL_11f0;
				}
				if (_003C_003E1__state == 1)
				{
					_003C_003Eu__2 = (TaskAwaiter<List<string>>)0;
					_003C_003E1__state = -1;
					taskAwaiter2 = (TaskAwaiter<System.__Canon>)_003C_003Eu__2;
					num = 0;
					goto IL_12b4;
				}
				if (_003C_003E1__state == 2)
				{
					_003C_003Eu__3 = (TaskAwaiter<HeadsetInfo>)0;
					_003C_003E1__state = -1;
					taskAwaiter3 = (TaskAwaiter<System.__Canon>)_003C_003Eu__3;
					num = 0;
					goto IL_060b;
				}
			}
			else
			{
				if (_003C_003E1__state == 3)
				{
					_003C_003Eu__4 = (TaskAwaiter<Report>)0;
					_003C_003E1__state = -1;
					taskAwaiter4 = (TaskAwaiter<System.__Canon>)_003C_003Eu__4;
					obj2 = 1;
					goto IL_1224;
				}
				if (_003C_003E1__state == 4)
				{
					_003C_003Eu__5 = (TaskAwaiter<string>)0;
					_003C_003E1__state = -1;
					taskAwaiter5 = (TaskAwaiter<System.__Canon>)_003C_003Eu__5;
					obj3 = 1;
					goto IL_13ce;
				}
				if (_003C_003E1__state == 5)
				{
					_003C_003Eu__5 = (TaskAwaiter<string>)0;
					_003C_003E1__state = -1;
					text = (string)num2;
					taskAwaiter5 = (TaskAwaiter<System.__Canon>)_003C_003Eu__5;
					obj4 = 1;
					goto IL_11c4;
				}
			}
			// not recovered: Unmanaged memory load: [3CD8D40]
			object obj5 = 0;
			object obj6 = new object();
			object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj7 = obj6;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD8D58]
			object _ = 0;
			// not recovered: Unmanaged memory load: [A1DB10]
			float num3 = 0f;
			// not recovered: Unmanaged memory load: [A1DB10]
			Step((string)_, 0f);
			// not recovered: Unmanaged memory load: [3CD8D68]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [3CD8D00]
			object obj9 = 0;
			// not recovered: Method not found @1EDE980
			object obj10 = default;
			bool flag = obj10 == null;
			object obj11 = 0;
			num2 = 0;
			System.__Canon _Canon = null;
			if (flag)
			{
				goto IL_0fea;
			}
			// not recovered: Method not found @23A211C
			// not recovered: Method not found @2380FC0
			object obj13 = default;
			object obj12 = obj13 & 1;
			TaskAwaiter<System.__Canon> awaiter = default;
			if (obj12 != null)
			{
				obj11 = 0;
				num2 = 0;
				taskAwaiter = awaiter;
				obj = 0;
				goto IL_11f0;
			}
			_003C_003E1__state = 0;
			object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			obj14 = awaiter;
			// not recovered: Method not found @1833880
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
			return;
			IL_0f96:
			NullReferenceException ex = new NullReferenceException();
			goto IL_0fa4;
			IL_0eb5:
			NullReferenceException ex2 = new NullReferenceException();
			System.__Canon _Canon2 = null;
			goto IL_0ec8;
			IL_0fea:
			NullReferenceException ex3 = new NullReferenceException();
			bool flag2 = (nint)_Canon != 1;
			NullReferenceException ex4 = ex3;
			if (!flag2)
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
					object obj24 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
					obj24 = 0;
					// not recovered: Method not found @1833880
					object obj25 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj25 = 0;
					// not recovered: Method not found @1833880
					object obj26 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					obj26 = 0;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)(obj26 - 40);
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v1567 @ X20_v19+v1449 @ X22_v7*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj27 = obj17;
				_Canon = (System.__Canon)(61775872 + 568);
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				num2 = 0;
				NullReferenceException ex5 = default;
				ex4 = ex5;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0ec8:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0ed6;
			IL_0ed6:
			NullReferenceException ex7 = new NullReferenceException();
			num2 = (nint)text;
			goto IL_0eec;
			IL_1224:
			System.__Canon result = taskAwaiter4.GetResult();
			_003C_003Ec__DisplayClass91_0 obj28 = _003C_003E8__1;
			bool flag3 = _003C_003E8__1 == null;
			_Canon2 = null;
			if (flag3)
			{
				goto IL_0efa;
			}
			bool flag4 = result == null;
			IEnumerable<System.__Canon> enumerable = null;
			if (flag4)
			{
				goto IL_0f10;
			}
			List<string> list = ((Report)(object)result).Lines();
			bool flag5 = obj28.found == null;
			enumerable = (IEnumerable<System.__Canon>)list;
			if (flag5)
			{
				goto IL_0f1e;
			}
			// not recovered: Unmanaged memory load: [3CD8B40]
			object obj29 = 0;
			num2 = (nint)obj29;
			((List<System.__Canon>)(object)obj28.found).AddRange((IEnumerable<System.__Canon>)list);
			_003C_003Ec__DisplayClass91_0 obj30 = _003C_003E8__1;
			bool flag6 = _003C_003E8__1 == null;
			enumerable = (IEnumerable<System.__Canon>)list;
			if (flag6)
			{
				goto IL_0f2c;
			}
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj31 = 0;
			object obj32 = obj31;
			if (obj2 != null)
			{
			}
			// not recovered: Unmanaged memory load: [v1260 @ X0_v49+98]
			object obj33 = 0;
			List<string> item = obj30.found;
			// not recovered: Unmanaged memory load: [v1260 @ X0_v49+98]
			object obj34 = (nint)0 + (nint)136;
			// not recovered: Method not found @1833880
			string text2 = JsonUtility.ToJson(result);
			object obj35 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj35 = text2;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD8D50]
			object _2 = 0;
			Step((string)_2, 0.5f);
			Task<string> task = HeadsetKey.Get();
			bool flag7 = task == null;
			num3 = 0.5f;
			_Canon = (System.__Canon)(object)text2;
			if (flag7)
			{
				goto IL_0f42;
			}
			// not recovered: Method not found @23A211C
			// not recovered: Method not found @2380FC0
			object obj37 = default;
			object obj36 = obj37 & 1;
			TaskAwaiter<System.__Canon> awaiter2 = default;
			if (obj36 != null)
			{
				num3 = 0.5f;
				taskAwaiter5 = awaiter2;
				obj3 = 0;
				goto IL_13ce;
			}
			_003C_003E1__state = 4;
			object obj38 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 88));
			obj38 = awaiter2;
			// not recovered: Method not found @1833880
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
			return;
			IL_11c4:
			System.__Canon result2 = taskAwaiter5.GetResult();
			// not recovered: Unmanaged memory load: [3CD8BC8]
			object obj39 = 0;
			object obj40 = new object();
			object obj41 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			object obj42 = obj41;
			if (obj41 != null)
			{
				// not recovered: Unmanaged memory load: [v974 @ X8_v63+10]
				object obj43 = 0;
				// not recovered: Unmanaged memory load: [v974 @ X8_v63+10]
				if ((nint)0 != 0)
				{
					if (obj40 != null)
					{
						object obj44 = obj40 + 16;
						// not recovered: Unmanaged memory load: [v1107 @ X8_v66+10]
						obj44 = 0;
						// not recovered: Method not found @1833880
						object obj45 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
						object obj46 = obj40 + 24;
						obj46 = obj45;
						// not recovered: Method not found @1833880
						object obj47 = obj40 + 32;
						obj47 = result2;
						// not recovered: Method not found @1833880
						object obj48 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
						object obj49 = obj40 + 40;
						obj49 = obj48;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CD88F0]
						object obj50 = 0;
						object obj51 = obj50;
						if (obj4 != null)
						{
						}
						// not recovered: Unmanaged memory load: [v1510 @ X0_v120+98]
						object obj52 = 0;
						object obj53 = obj40 + 48;
						// not recovered: Unmanaged memory load: [v1514 @ X8_v68+48]
						obj53 = 0;
						// not recovered: Method not found @1833880
						_003C_003E1__state = -2;
						_003C_003E8__1 = null;
						// not recovered: Method not found @1833880
						_003Creport_003E5__2 = null;
						// not recovered: Method not found @1833880
						_003Ckey_003E5__3 = null;
						// not recovered: Method not found @1833880
						AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder4)->SetResult((System.__Canon)obj40);
						return;
					}
					goto IL_0eb5;
				}
			}
			else
			{
				NullReferenceException ex8 = new NullReferenceException();
			}
			NullReferenceException ex9 = new NullReferenceException();
			goto IL_0eb5;
			IL_060b:
			System.__Canon result3 = taskAwaiter3.GetResult();
			bool flag8 = _003C_003E8__1 == null;
			_Canon = result3;
			if (flag8)
			{
				goto IL_0f50;
			}
			object obj54 = _003C_003E8__1 + 48;
			obj54 = result3;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj55 = 0;
			object obj56 = obj55;
			bool flag9 = num == 0;
			object obj57 = !flag9;
			if (obj57 == null)
			{
			}
			// not recovered: Unmanaged memory load: [v1021 @ X0_v214+98]
			object obj58 = 0;
			// not recovered: Unmanaged memory load: [3CD4DC0]
			object obj59 = 0;
			// not recovered: Unmanaged memory load: [v1026 @ X8_v108+78]
			List<System.__Canon> list2 = new List<System.__Canon>((IEnumerable<System.__Canon>)0);
			// not recovered: Unmanaged memory load: [3CD8B48]
			object obj60 = 0;
			num2 = (nint)obj60;
			bool flag10 = _003C_003E8__1 == null;
			// not recovered: Unmanaged memory load: [v1026 @ X8_v108+78]
			_Canon = (System.__Canon)0;
			if (flag10)
			{
				goto IL_0f5e;
			}
			object obj61 = _003C_003E8__1 + 40;
			obj61 = list2;
			// not recovered: Method not found @1833880
			List<System.__Canon> list3 = new List<System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD4DB8]
			object obj62 = 0;
			_Canon = (System.__Canon)obj62;
			if (_003C_003E8__1 == null)
			{
				goto IL_0f6c;
			}
			object obj63 = _003C_003E8__1 + 24;
			obj63 = list3;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD8C98]
			object obj64 = 0;
			object obj65 = default;
			Func<System.__Canon> function = new Func<System.__Canon>(_003C_003E8__1, (IntPtr)obj65);
			// not recovered: Unmanaged memory load: [3CD8D38]
			obj65 = 0;
			num2 = (nint)obj65;
			// not recovered: Unmanaged memory load: [3CD8CA0]
			object obj66 = 0;
			_Canon = (System.__Canon)obj66;
			Task<System.__Canon> task2 = Task.Run(function);
			bool flag11 = task2 == null;
			obj11 = 0;
			if (flag11)
			{
				goto IL_0f7a;
			}
			// not recovered: Method not found @23A211C
			// not recovered: Method not found @2380FC0
			object obj68 = default;
			object obj67 = obj68 & 1;
			TaskAwaiter<System.__Canon> awaiter3 = default;
			if (obj67 != null)
			{
				obj11 = 0;
				taskAwaiter4 = awaiter3;
				obj2 = 0;
				goto IL_1224;
			}
			_003C_003E1__state = 3;
			object obj69 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80));
			obj69 = awaiter3;
			// not recovered: Method not found @1833880
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder5 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder5)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
			return;
			IL_0fc0:
			NullReferenceException ex10 = new NullReferenceException();
			goto IL_0fce;
			IL_0fce:
			NullReferenceException ex11 = new NullReferenceException();
			goto IL_0fdc;
			IL_0fdc:
			NullReferenceException ex12 = new NullReferenceException();
			goto IL_0fea;
			IL_0fa4:
			NullReferenceException ex13 = new NullReferenceException();
			goto IL_0fb2;
			IL_0eec:
			NullReferenceException ex14 = new NullReferenceException();
			goto IL_0efa;
			IL_0f10:
			NullReferenceException ex15 = new NullReferenceException();
			goto IL_0f1e;
			IL_0efa:
			NullReferenceException ex16 = new NullReferenceException();
			enumerable = (IEnumerable<System.__Canon>)_Canon2;
			goto IL_0f10;
			IL_11f0:
			System.__Canon result4 = taskAwaiter.GetResult();
			bool flag12 = _003C_003E8__1 == null;
			_Canon = result4;
			if (flag12)
			{
				goto IL_0fa4;
			}
			object obj70 = _003C_003E8__1 + 16;
			obj70 = result4;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj71 = 0;
			if (obj != null)
			{
			}
			// not recovered: Unmanaged memory load: [3CD8D48]
			object _3 = 0;
			// not recovered: Unmanaged memory load: [A1DE08]
			num3 = 0f;
			// not recovered: Unmanaged memory load: [A1DE08]
			Step((string)_3, 0f);
			_003C_003Ec__DisplayClass91_0 obj72 = _003C_003E8__1;
			bool flag13 = _003C_003E8__1 == null;
			_Canon = result4;
			if (flag13)
			{
				goto IL_0fb2;
			}
			Challenge challenge = obj72.challenge;
			bool flag14 = obj72.challenge == null;
			_Canon = result4;
			if (flag14)
			{
				goto IL_0fc0;
			}
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj73 = 0;
			object obj74 = obj71;
			// not recovered: Unmanaged memory load: [v265 @ X10_v4+98]
			object obj75 = 0;
			if (challenge.rules == null)
			{
				string text3 = (string)obj73;
			}
			else
			{
				string text3 = challenge.rules;
			}
			// not recovered: Unmanaged memory load: [v265 @ X10_v4+98]
			object obj76 = (nint)0 + (nint)152;
			// not recovered: Method not found @1833880
			string folder = GameFiles.Folder;
			bool flag15 = _003C_003E8__1 == null;
			_Canon = (System.__Canon)(object)folder;
			if (flag15)
			{
				goto IL_0fce;
			}
			object obj77 = _003C_003E8__1 + 56;
			obj77 = folder;
			// not recovered: Method not found @1833880
			Task<List<string>> task3 = ApkCheck.Find();
			bool flag16 = task3 == null;
			_Canon = (System.__Canon)(object)folder;
			if (flag16)
			{
				goto IL_0fdc;
			}
			// not recovered: Method not found @23A211C
			// not recovered: Method not found @2380FC0
			object obj79 = default;
			object obj78 = obj79 & 1;
			bool flag17 = obj78 == null;
			object obj80 = !flag17;
			TaskAwaiter<System.__Canon> awaiter4 = default;
			taskAwaiter2 = awaiter4;
			num = 1;
			if (obj80 == null)
			{
				_003C_003E1__state = 1;
				object obj81 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
				obj81 = awaiter4;
				// not recovered: Method not found @1833880
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder6 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder6)->AwaitUnsafeOnCompleted(ref awaiter4, ref this);
				return;
			}
			goto IL_12b4;
			IL_0f1e:
			NullReferenceException ex17 = new NullReferenceException();
			goto IL_0f2c;
			IL_0f2c:
			NullReferenceException ex18 = new NullReferenceException();
			_Canon = (System.__Canon)enumerable;
			goto IL_0f42;
			IL_0f42:
			NullReferenceException ex19 = new NullReferenceException();
			goto IL_0f50;
			IL_0f5e:
			NullReferenceException ex20 = new NullReferenceException();
			goto IL_0f6c;
			IL_0f6c:
			NullReferenceException ex21 = new NullReferenceException();
			goto IL_0f7a;
			IL_13ce:
			System.__Canon result5 = taskAwaiter5.GetResult();
			object obj82 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			obj82 = result5;
			// not recovered: Method not found @1833880
			if (obj3 != null)
			{
			}
			// not recovered: Unmanaged memory load: [3CD8D60]
			object _4 = 0;
			// not recovered: Unmanaged memory load: [A1D90C]
			num3 = 0f;
			// not recovered: Unmanaged memory load: [A1D90C]
			Step((string)_4, 0f);
			_003C_003Ec__DisplayClass91_0 obj83 = _003C_003E8__1;
			bool flag18 = _003C_003E8__1 == null;
			text = (string)num2;
			_Canon2 = result5;
			if (flag18)
			{
				goto IL_0ec8;
			}
			Challenge challenge2 = obj83.challenge;
			bool flag19 = obj83.challenge == null;
			text = (string)num2;
			_Canon2 = result5;
			if (flag19)
			{
				goto IL_0ed6;
			}
			text = _003Ckey_003E5__3;
			string _5 = Bind(challenge2.nonce, _003Creport_003E5__2, _003Ckey_003E5__3);
			Task<string> task4 = Quest.Attest(_5);
			bool flag20 = task4 == null;
			num2 = (nint)_003Ckey_003E5__3;
			_Canon2 = (System.__Canon)(object)_003Creport_003E5__2;
			if (flag20)
			{
				goto IL_0eec;
			}
			// not recovered: Method not found @23A211C
			// not recovered: Method not found @2380FC0
			object obj85 = default;
			object obj84 = obj85 & 1;
			TaskAwaiter<System.__Canon> awaiter5 = default;
			if (obj84 != null)
			{
				taskAwaiter5 = awaiter5;
				obj4 = 0;
				goto IL_11c4;
			}
			_003C_003E1__state = 5;
			object obj86 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 88));
			obj86 = awaiter5;
			// not recovered: Method not found @1833880
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder7 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder7)->AwaitUnsafeOnCompleted(ref awaiter5, ref this);
			return;
			IL_0f50:
			NullReferenceException ex22 = new NullReferenceException();
			goto IL_0f5e;
			IL_0f7a:
			NullReferenceException ex23 = new NullReferenceException();
			goto IL_0f88;
			IL_0f88:
			NullReferenceException ex24 = new NullReferenceException();
			goto IL_0f96;
			IL_12b4:
			System.__Canon result6 = taskAwaiter2.GetResult();
			bool flag21 = _003C_003E8__1 == null;
			_Canon = result6;
			if (flag21)
			{
				goto IL_0f88;
			}
			object obj87 = _003C_003E8__1 + 32;
			obj87 = result6;
			// not recovered: Method not found @1833880
			Task<HeadsetInfo> task5 = HeadsetInfo.Read();
			bool flag22 = task5 == null;
			_Canon = result6;
			if (!flag22)
			{
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj89 = default;
				object obj88 = obj89 & 1;
				bool flag23 = obj88 == null;
				TaskAwaiter<System.__Canon> awaiter6 = default;
				taskAwaiter3 = awaiter6;
				if (!flag23)
				{
					goto IL_060b;
				}
				_003C_003E1__state = 2;
				object obj90 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
				obj90 = awaiter6;
				// not recovered: Method not found @1833880
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder8 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder8)->AwaitUnsafeOnCompleted(ref awaiter6, ref this);
				return;
			}
			goto IL_0f96;
			IL_0fb2:
			NullReferenceException ex25 = new NullReferenceException();
			goto IL_0fc0;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001369")]
		[Address(RVA = "0x1A7B25C", Offset = "0x1A7725C", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @22DEB70
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000275")]
	private struct _003CRecover_003Ed__95 : IAsyncStateMachine
	{
		[Token(Token = "0x400189E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400189F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40018A0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public ApiException error;

		[Token(Token = "0x40018A1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x600136A")]
		[Address(RVA = "0x1A7B2C4", Offset = "0x1A772C4", Length = "0x4DC")]
		private unsafe void MoveNext()
		{
			// not recovered: Unmanaged memory load: [3CD7768]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj2 = 0;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder;
			TaskAwaiter awaiter2 = default;
			object obj19;
			if (_003C_003E1__state != 0)
			{
				DateTime utcNow = DateTime.UtcNow;
				DateTime dateTime2 = default;
				DateTime dateTime = dateTime2.AddMinutes(1.0);
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v163 @ X0_v18+98]
				object obj4 = 0;
				ApiException ex = error;
				if (error != null)
				{
					if (ex.Status != 401)
					{
						if (ex.Status != 403)
						{
							goto IL_016d;
						}
						object obj5 = obj2;
						// not recovered: Unmanaged memory load: [v323 @ X0_v43+98]
						object obj6 = 0;
						_ = 0;
						// not recovered: Unmanaged memory load: [v323 @ X0_v43+98]
						object obj7 = (nint)0 + (nint)64;
						// not recovered: Method not found @1833880
						object obj8 = obj2;
						// not recovered: Unmanaged memory load: [v415 @ X0_v48+98]
						object obj9 = 0;
						_ = 0;
						// not recovered: Unmanaged memory load: [v415 @ X0_v48+98]
						object obj10 = (nint)0 + (nint)160;
						// not recovered: Method not found @1833880
						object obj11 = obj;
						// not recovered: Unmanaged memory load: [v339 @ X0_v52+98]
						object obj12 = 0;
						object obj13 = obj2;
						// not recovered: Unmanaged memory load: [v456 @ X9_v13+98]
						object obj14 = 0;
						// not recovered: Unmanaged memory load: [v455 @ X8_v35+18]
						_ = 0;
						// not recovered: Unmanaged memory load: [v339 @ X0_v52+98]
						object obj15 = 0;
						// not recovered: Unmanaged memory load: [v456 @ X9_v13+98]
						object obj16 = 0;
						// not recovered: Unmanaged memory load: [v459 @ X8_v37+18]
						_ = 0;
						// not recovered: Unmanaged memory load: [v456 @ X9_v13+98]
						object obj17 = 0;
						object obj18 = obj17;
						if (obj17 != null)
						{
							ApiException ex2 = error;
							bool flag = error == null;
							obj19 = 0;
							if (flag)
							{
								goto IL_020c;
							}
							// not recovered: Indirect call: [v343 @ X8_v40+18] (should have been resolved before IL gen)
						}
						_003C_003E1__state = -2;
						asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						goto IL_018c;
					}
					Task task = Login();
					if (task != null)
					{
						TaskAwaiter awaiter = task.GetAwaiter();
						if (awaiter2.IsCompleted)
						{
							goto IL_03ee;
						}
						_003C_003E1__state = 0;
						object obj20 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
						obj20 = awaiter2;
						// not recovered: Method not found @1833880
						AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
				}
				else
				{
					NullReferenceException ex3 = new NullReferenceException();
				}
				NullReferenceException ex4 = new NullReferenceException();
				obj19 = 0;
				goto IL_020c;
			}
			_003C_003Eu__1 = (TaskAwaiter)0;
			_003C_003E1__state = -1;
			awaiter2 = _003C_003Eu__1;
			goto IL_03ee;
			IL_016d:
			_003C_003E1__state = -2;
			asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			goto IL_018c;
			IL_03ee:
			awaiter2.GetResult();
			goto IL_016d;
			IL_020c:
			NullReferenceException ex5 = new NullReferenceException();
			bool flag2 = (nint)obj19 != 1;
			NullReferenceException ex6 = ex5;
			if (!flag2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj21 = 0;
				object obj23 = default;
				object obj22 = obj23;
				// not recovered: Method not found @1834088
				object obj25 = default;
				object obj24 = obj25 & 1;
				if (obj24 != null)
				{
					object obj26 = 0;
					object obj28 = default;
					object obj27 = (object)(&obj28);
					object obj29 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					bool flag3 = 0 == 0;
					object obj30 = !flag3;
					if (obj30 == null)
					{
					}
					// not recovered: Unmanaged memory load: [v472 @ X20_v14+v270 @ X21_v7*8]
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj31 = obj23;
				obj19 = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				NullReferenceException ex7 = default;
				ex6 = ex7;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_018c:
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600136B")]
		[Address(RVA = "0x1A7B7A0", Offset = "0x1A777A0", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(_1);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000276")]
	private struct _003CReport_003Ed__77 : IAsyncStateMachine
	{
		[Token(Token = "0x40018A2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40018A3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40018A4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string playerId;

		[Token(Token = "0x40018A5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public string kind;

		[Token(Token = "0x40018A6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		public float[] points;

		[Token(Token = "0x40018A7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private TaskAwaiter<Accusation> _003C_003Eu__1;

		[Token(Token = "0x600136C")]
		[Address(RVA = "0x1A7B808", Offset = "0x1A77808", Length = "0x368")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			NullReferenceException ex3;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CD8DA0]
				object obj = 0;
				object obj2 = new object();
				object obj10;
				if (obj2 != null)
				{
					object obj3 = obj2 + 16;
					obj3 = playerId;
					// not recovered: Method not found @1833880
					object obj4 = obj2 + 24;
					obj4 = kind;
					// not recovered: Method not found @1833880
					object obj5 = obj2 + 32;
					obj5 = points;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD8DB8]
					object obj6 = 0;
					// not recovered: Unmanaged memory load: [3CD8DB0]
					object obj7 = 0;
					object obj8 = obj7;
					// not recovered: Method not found @1E8C768
					object obj9 = default;
					bool flag = obj9 == null;
					obj10 = obj2;
					if (!flag)
					{
						// not recovered: Method not found @23A211C
						// not recovered: Method not found @2380FC0
						object obj12 = default;
						object obj11 = obj12 & 1;
						bool flag2 = obj11 == null;
						object obj13 = !flag2;
						TaskAwaiter<System.__Canon> awaiter = default;
						taskAwaiter = awaiter;
						if (obj13 == null)
						{
							_003C_003E1__state = 0;
							object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
							obj14 = awaiter;
							// not recovered: Method not found @1833880
							AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_04e7;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
					obj10 = null;
				}
				NullReferenceException ex2 = new NullReferenceException();
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj15 = 0;
				bool flag3 = (nint)obj10 != 1;
				object obj16 = 0;
				ex3 = ex2;
				object obj24 = default;
				if (!flag3)
				{
					// not recovered: Method not found @3AE3D70
					object obj18 = default;
					object obj17 = obj18;
					obj10 = obj17;
					// not recovered: Method not found @1834088
					object obj20 = default;
					object obj19 = obj20 & 1;
					if (obj19 == null)
					{
						// not recovered: Method not found @3AE3E10
						object obj21 = obj18;
						obj10 = 61775872 + 568;
						// not recovered: Method not found @3AE3E20
						object obj8 = 0;
						goto IL_0497;
					}
					object obj22 = 0;
					object obj23 = (object)(&obj24);
					object obj25 = 0;
					// not recovered: Method not found @3AE3D80
					// not recovered: Unmanaged memory load: [v321 @ X20_v15+v110 @ X21_v8*8]
					object obj26 = 0;
					// not recovered: Unmanaged memory load: [v321 @ X20_v15+v110 @ X21_v8*8]
					if ((nint)0 != 0)
					{
						object obj27 = obj26;
						// not recovered: Indirect call: [v345 @ X8_v25+180] (should have been resolved before IL gen)
						// not recovered: Method not found @18338E0
						string text = default;
						string text2 = default;
						string message = text + text2;
						// not recovered: Method not found @18338E0
						Debug.LogWarning(message);
						goto IL_01d4;
					}
					NullReferenceException ex4 = new NullReferenceException();
					obj16 = 1;
					ex3 = ex4;
				}
				if ((nint)obj10 == 1)
				{
					// not recovered: Method not found @3AE3D70
					object obj29 = default;
					object obj28 = obj29;
					// not recovered: Method not found @1834088
					object obj31 = default;
					object obj30 = obj31 & 1;
					if (obj30 != null)
					{
						object obj32 = (object)(&obj24);
						// not recovered: Method not found @3AE3D80
						_003C_003E1__state = -2;
						AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						// not recovered: Unmanaged memory load: [v184 @ X20_v10+v266 @ stack_-38_v4*8]
						((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->SetException((Exception)0);
						return;
					}
					// not recovered: Method not found @3AE3E10
					object obj33 = obj29;
					obj10 = 61775872 + 568;
					// not recovered: Method not found @3AE3E20
					object obj8 = 0;
					goto IL_0497;
				}
				goto IL_04ae;
			}
			_003C_003Eu__1 = (TaskAwaiter<Accusation>)0;
			_003C_003E1__state = -1;
			taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			goto IL_04e7;
			IL_0497:
			// not recovered: Method not found @3AE3D80
			NullReferenceException ex5 = default;
			ex3 = ex5;
			goto IL_04ae;
			IL_01d4:
			_003C_003E1__state = -2;
			AsyncVoidMethodBuilder asyncVoidMethodBuilder3 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder3)->SetResult();
			return;
			IL_04e7:
			System.__Canon result = taskAwaiter.GetResult();
			goto IL_01d4;
			IL_04ae:
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600136D")]
		[Address(RVA = "0x1A7BB70", Offset = "0x1A77B70", Length = "0xC")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->SetStateMachine(_1);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000277")]
	private struct _003CStartLogin_003Ed__82 : IAsyncStateMachine
	{
		[Token(Token = "0x40018A8")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40018A9")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40018AA")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private Session _003Csession_003E5__2;

		[Token(Token = "0x40018AB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<Session> _003C_003Eu__1;

		[Token(Token = "0x40018AC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private Proof _003Cbody_003E5__3;

		[Token(Token = "0x40018AD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<string> _003C_003Eu__2;

		[Token(Token = "0x40018AE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private TaskAwaiter<Proof> _003C_003Eu__3;

		[Token(Token = "0x40018AF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
		private Proof _003C_003E7__wrap3;

		[Token(Token = "0x600136E")]
		[Address(RVA = "0x1A7BB7C", Offset = "0x1A77B7C", Length = "0xA9C")]
		private unsafe void MoveNext()
		{
			System.__Canon _Canon;
			object obj2;
			TaskAwaiter<System.__Canon> taskAwaiter3;
			object obj3;
			object obj4;
			TaskAwaiter<System.__Canon> taskAwaiter = default;
			object obj5;
			TaskAwaiter<System.__Canon> taskAwaiter2;
			object obj6;
			if (_003C_003E1__state <= 2)
			{
				if (_003C_003E1__state == 0)
				{
					_003C_003Eu__1 = (TaskAwaiter<Session>)0;
					_003C_003E1__state = -1;
					System.__Canon result = taskAwaiter.GetResult();
					object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
					obj = result;
					// not recovered: Method not found @1833880
					_Canon = result;
					goto IL_07a2;
				}
				if (_003C_003E1__state == 1)
				{
					_003C_003Eu__2 = (TaskAwaiter<string>)0;
					_003C_003E1__state = -1;
					taskAwaiter2 = (TaskAwaiter<System.__Canon>)_003C_003Eu__2;
					obj2 = 1;
					goto IL_0d85;
				}
				if (_003C_003E1__state == 2)
				{
					_003C_003Eu__3 = (TaskAwaiter<Proof>)0;
					_003C_003E1__state = -1;
					taskAwaiter3 = (TaskAwaiter<System.__Canon>)_003C_003Eu__3;
					obj3 = 1;
					goto IL_0c74;
				}
			}
			else
			{
				if (_003C_003E1__state == 3)
				{
					_003C_003Eu__2 = (TaskAwaiter<string>)0;
					_003C_003E1__state = -1;
					taskAwaiter2 = (TaskAwaiter<System.__Canon>)_003C_003Eu__2;
					obj4 = 1;
					goto IL_0cf5;
				}
				if (_003C_003E1__state == 4)
				{
					_003C_003Eu__1 = (TaskAwaiter<Session>)0;
					_003C_003E1__state = -1;
					taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
					obj5 = 1;
					goto IL_0e2a;
				}
				if (_003C_003E1__state == 5)
				{
					_003C_003Eu__2 = (TaskAwaiter<string>)0;
					_003C_003E1__state = -1;
					taskAwaiter2 = (TaskAwaiter<System.__Canon>)_003C_003Eu__2;
					obj6 = 1;
					goto IL_0cbb;
				}
			}
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj7 = 0;
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [v305 @ X0_v183+98]
			object obj9 = 0;
			int num2 = 0;
			// not recovered: Unmanaged memory load: [v305 @ X0_v183+98]
			object obj10 = (nint)0 + (nint)64;
			// not recovered: Method not found @1833880
			object obj11 = obj7;
			// not recovered: Unmanaged memory load: [v466 @ X9_v30+98]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v468 @ X8_v111+30]
			bool flag = (UnityEngine.Object)0 == null;
			bool flag2 = !flag;
			object obj13 = 0;
			UnityEngine.Object obj14 = null;
			System.__Canon _Canon2;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD4940]
				object obj15 = 0;
				object name = default;
				GameObject gameObject = new GameObject((string)name);
				// not recovered: Unmanaged memory load: [3CD8E08]
				name = 0;
				bool flag3 = (object)gameObject == null;
				obj13 = 0;
				_Canon2 = (System.__Canon)name;
				if (flag3)
				{
					goto IL_0adf;
				}
				// not recovered: Unmanaged memory load: [3CD8DE0]
				object obj16 = 0;
				// not recovered: Method not found @1E8AC94
				object obj17 = obj7;
				// not recovered: Unmanaged memory load: [v910 @ X8_v131+98]
				object obj18 = 0;
				// not recovered: Unmanaged memory load: [v910 @ X8_v131+98]
				object obj19 = (nint)0 + (nint)48;
				// not recovered: Method not found @1833880
				object obj20 = obj7;
				// not recovered: Unmanaged memory load: [v941 @ X8_v133+98]
				object obj21 = 0;
				// not recovered: Unmanaged memory load: [v678 @ X8_v134+30]
				bool flag4 = (nint)0 == 0;
				obj13 = 0;
				System.__Canon _Canon3 = default;
				_Canon2 = _Canon3;
				if (flag4)
				{
					goto IL_0aed;
				}
				// not recovered: Unmanaged memory load: [v678 @ X8_v134+30]
				GameObject gameObject2 = ((Component)0).gameObject;
				UnityEngine.Object.DontDestroyOnLoad(gameObject2);
				obj13 = 0;
				obj14 = null;
			}
			bool isEditor = Application.isEditor;
			bool flag5 = !isEditor;
			object obj22 = !flag5;
			_Canon2 = (System.__Canon)(object)obj14;
			if (obj22 != null)
			{
				goto IL_0ac3;
			}
			// not recovered: Unmanaged memory load: [3CD8DF0]
			object _ = 0;
			// not recovered: Unmanaged memory load: [A1DDC8]
			float num = 0f;
			// not recovered: Unmanaged memory load: [A1DDC8]
			Step((string)_, 0f);
			Task<string> user = Quest.GetUser();
			bool flag6 = user == null;
			_Canon2 = (System.__Canon)(object)obj14;
			if (flag6)
			{
				goto IL_0ad1;
			}
			// not recovered: Method not found @23A211C
			// not recovered: Method not found @2380FC0
			object obj24 = default;
			object obj23 = obj24 & 1;
			TaskAwaiter<System.__Canon> awaiter = default;
			if (obj23 != null)
			{
				taskAwaiter2 = awaiter;
				obj2 = 0;
				goto IL_0d85;
			}
			_003C_003E1__state = 1;
			object obj25 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			obj25 = awaiter;
			// not recovered: Method not found @1833880
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
			return;
			IL_0a8b:
			NullReferenceException ex = new NullReferenceException();
			goto IL_0a99;
			IL_0c74:
			System.__Canon result2 = taskAwaiter3.GetResult();
			object obj26 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			obj26 = result2;
			// not recovered: Method not found @1833880
			if (obj3 != null)
			{
			}
			// not recovered: Unmanaged memory load: [3CD8E00]
			object _2 = 0;
			// not recovered: Unmanaged memory load: [A1DF48]
			num = 0f;
			// not recovered: Unmanaged memory load: [A1DF48]
			Step((string)_2, 0f);
			_Canon2 = (System.__Canon)(object)_003Cbody_003E5__3;
			object obj27 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
			obj27 = _003Cbody_003E5__3;
			// not recovered: Method not found @1833880
			Task<string> proof = Quest.GetProof();
			if (proof == null)
			{
				goto IL_0aa7;
			}
			// not recovered: Method not found @23A211C
			// not recovered: Method not found @2380FC0
			object obj29 = default;
			object obj28 = obj29 & 1;
			TaskAwaiter<System.__Canon> awaiter2 = default;
			if (obj28 != null)
			{
				taskAwaiter2 = awaiter2;
				obj4 = 0;
				goto IL_0cf5;
			}
			_003C_003E1__state = 3;
			object obj30 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			obj30 = awaiter2;
			// not recovered: Method not found @1833880
			AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
			return;
			IL_0ab5:
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_0ac3;
			IL_0ac3:
			Task<Session> task = DevLogin();
			goto IL_0ad1;
			IL_0ad1:
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_0adf;
			IL_0adf:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_0aed;
			IL_0e2a:
			System.__Canon result3 = taskAwaiter.GetResult();
			object obj31 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj31 = result3;
			// not recovered: Method not found @1833880
			object obj32 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			obj32 = 0;
			// not recovered: Method not found @1833880
			bool flag7 = obj5 == null;
			_Canon = null;
			object obj34 = default;
			object obj33 = obj34;
			object obj36 = default;
			object obj35 = obj36;
			object obj37 = obj13;
			_Canon2 = null;
			if (!flag7)
			{
				goto IL_07a2;
			}
			goto IL_07c7;
			IL_07a2:
			obj33 = obj34;
			obj35 = obj36;
			obj37 = obj13;
			_Canon2 = _Canon;
			goto IL_07c7;
			IL_0d85:
			System.__Canon result4 = taskAwaiter2.GetResult();
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj38 = 0;
			object obj39 = obj38;
			if (obj2 != null)
			{
			}
			// not recovered: Unmanaged memory load: [v476 @ X0_v15+98]
			object obj40 = 0;
			// not recovered: Unmanaged memory load: [v476 @ X0_v15+98]
			object obj41 = (nint)0 + (nint)72;
			// not recovered: Method not found @1833880
			Task<Proof> task2 = Prove();
			bool flag8 = task2 == null;
			_Canon2 = result4;
			if (flag8)
			{
				goto IL_0ab5;
			}
			// not recovered: Method not found @23A211C
			// not recovered: Method not found @2380FC0
			object obj43 = default;
			object obj42 = obj43 & 1;
			TaskAwaiter<System.__Canon> awaiter3 = default;
			if (obj42 != null)
			{
				taskAwaiter3 = awaiter3;
				obj3 = 0;
				goto IL_0c74;
			}
			_003C_003E1__state = 2;
			object obj44 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
			obj44 = awaiter3;
			// not recovered: Method not found @1833880
			AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
			return;
			IL_0aa7:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_0ab5;
			IL_07c7:
			// not recovered: Unmanaged memory load: [3CD8DE8]
			object _3 = 0;
			// not recovered: Unmanaged memory load: [A1D790]
			num = 0f;
			// not recovered: Unmanaged memory load: [A1D790]
			Step((string)_3, 0f);
			Task<string> task3 = Accounts.Use(_003Csession_003E5__2);
			if (task3 != null)
			{
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj46 = default;
				object obj45 = obj46 & 1;
				TaskAwaiter<System.__Canon> awaiter4 = default;
				if (obj45 != null)
				{
					obj34 = obj33;
					obj36 = obj35;
					obj13 = obj37;
					taskAwaiter2 = awaiter4;
					obj6 = 0;
					goto IL_0cbb;
				}
				_003C_003E1__state = 5;
				object obj47 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
				obj47 = awaiter4;
				// not recovered: Method not found @1833880
				AsyncTaskMethodBuilder asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder4)->AwaitUnsafeOnCompleted(ref awaiter4, ref this);
				return;
			}
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0a57;
			IL_0a99:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_0aa7;
			IL_0cf5:
			System.__Canon result5 = taskAwaiter2.GetResult();
			object obj48 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
			bool flag9 = obj48 == null;
			_Canon2 = result5;
			if (flag9)
			{
				goto IL_0a8b;
			}
			object obj49 = obj48 + 56;
			obj49 = result5;
			// not recovered: Method not found @1833880
			obj48 = 0;
			// not recovered: Method not found @1833880
			if (obj4 != null)
			{
			}
			// not recovered: Unmanaged memory load: [3CD8E10]
			object _4 = 0;
			// not recovered: Unmanaged memory load: [A1D960]
			num = 0f;
			// not recovered: Unmanaged memory load: [A1D960]
			Step((string)_4, 0f);
			// not recovered: Unmanaged memory load: [3CD8DF8]
			object obj50 = 0;
			// not recovered: Unmanaged memory load: [3CD8BA8]
			object obj51 = 0;
			_Canon2 = (System.__Canon)(object)_003Cbody_003E5__3;
			obj36 = obj51;
			// not recovered: Method not found @1EDE980
			object obj52 = default;
			bool flag10 = obj52 == null;
			obj34 = 0;
			obj13 = 0;
			if (flag10)
			{
				goto IL_0a99;
			}
			// not recovered: Method not found @23A211C
			// not recovered: Method not found @2380FC0
			object obj54 = default;
			object obj53 = obj54 & 1;
			TaskAwaiter<System.__Canon> awaiter5 = default;
			if (obj53 != null)
			{
				obj34 = 0;
				obj13 = 0;
				taskAwaiter = awaiter5;
				obj5 = 0;
				goto IL_0e2a;
			}
			_003C_003E1__state = 4;
			object obj55 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj55 = awaiter5;
			// not recovered: Method not found @1833880
			AsyncTaskMethodBuilder asyncTaskMethodBuilder5 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder5)->AwaitUnsafeOnCompleted(ref awaiter5, ref this);
			return;
			IL_0a57:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_0a65;
			IL_0aed:
			NullReferenceException ex9 = new NullReferenceException();
			bool flag11 = (nint)_Canon2 != 1;
			NullReferenceException ex10 = ex9;
			if (!flag11)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj56 = 0;
				object obj58 = default;
				object obj57 = obj58;
				// not recovered: Method not found @1834088
				object obj60 = default;
				object obj59 = obj60 & 1;
				if (obj59 != null)
				{
					object obj61 = 0;
					object obj63 = default;
					object obj62 = (object)(&obj63);
					object obj64 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					object obj65 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
					obj65 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Method not found @18338E0
					AsyncTaskMethodBuilder asyncTaskMethodBuilder6 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Unmanaged memory load: [v1181 @ X20_v20+v1026 @ X22_v10*8]
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder6)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj66 = obj58;
				_Canon2 = (System.__Canon)(61775872 + 568);
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				obj13 = 0;
				NullReferenceException ex11 = default;
				ex10 = ex11;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0cbb:
			System.__Canon result6 = taskAwaiter2.GetResult();
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj67 = 0;
			if (obj6 != null)
			{
			}
			object obj68 = obj67;
			// not recovered: Unmanaged memory load: [v692 @ X0_v61+98]
			object obj69 = 0;
			// not recovered: Unmanaged memory load: [v692 @ X0_v61+98]
			object obj70 = (nint)0 + (nint)8;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD4A78]
			object _5 = 0;
			Step((string)_5, 1f);
			object obj71 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			object obj72 = obj71;
			bool flag12 = obj71 == null;
			obj33 = obj34;
			obj35 = obj36;
			num = 1f;
			obj37 = obj13;
			_Canon2 = result6;
			if (flag12)
			{
				goto IL_0a57;
			}
			object obj73 = obj67;
			// not recovered: Unmanaged memory load: [v965 @ X0_v67+98]
			object obj74 = 0;
			// not recovered: Unmanaged memory load: [v769 @ X8_v41+28]
			int num3 = 0;
			// not recovered: Unmanaged memory load: [v965 @ X0_v67+98]
			object obj75 = (nint)0 + (nint)160;
			// not recovered: Method not found @1833880
			object obj76 = obj71;
			bool flag13 = obj71 == null;
			obj33 = obj34;
			obj35 = obj36;
			num = 1f;
			obj37 = obj13;
			// not recovered: Unmanaged memory load: [v769 @ X8_v41+28]
			_Canon2 = (System.__Canon)0;
			if (!flag13)
			{
				object obj77 = obj67;
				// not recovered: Unmanaged memory load: [v1166 @ X0_v72+98]
				object obj78 = 0;
				// not recovered: Unmanaged memory load: [v818 @ X8_v46+20]
				int num4 = 0;
				Use((Session)obj71);
				_003C_003E1__state = -2;
				_003Csession_003E5__2 = null;
				// not recovered: Method not found @1833880
				AsyncTaskMethodBuilder asyncTaskMethodBuilder7 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder7)->SetResult();
				return;
			}
			goto IL_0a65;
			IL_0a65:
			NullReferenceException ex12 = new NullReferenceException();
			obj34 = obj33;
			obj36 = obj35;
			obj13 = obj37;
			goto IL_0a8b;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600136F")]
		[Address(RVA = "0x1A7C7A4", Offset = "0x1A787A4", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(_1);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000278")]
	private struct _003CTell_003Ed__80 : IAsyncStateMachine
	{
		[Token(Token = "0x40018B0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40018B1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40018B2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string path;

		[Token(Token = "0x40018B3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public Deed deed;

		[Token(Token = "0x40018B4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<Verdict> _003C_003Eu__1;

		[Token(Token = "0x6001370")]
		[Address(RVA = "0x1A7C80C", Offset = "0x1A7880C", Length = "0x318")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			NullReferenceException ex2;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CD8E20]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Method not found @1E8C768
				object obj3 = default;
				if (obj3 == null)
				{
					NullReferenceException ex = new NullReferenceException();
					// not recovered: Unmanaged memory load: [3CD4FE8]
					object obj4 = 0;
					bool flag = (nint)this.deed != 1;
					object obj5 = 0;
					Deed deed = this.deed;
					ex2 = ex;
					object obj13 = default;
					if (!flag)
					{
						// not recovered: Method not found @3AE3D70
						object obj7 = default;
						object obj6 = obj7;
						deed = (Deed)obj6;
						// not recovered: Method not found @1834088
						object obj9 = default;
						object obj8 = obj9 & 1;
						if (obj8 == null)
						{
							// not recovered: Method not found @3AE3E10
							object obj10 = obj7;
							deed = (Deed)(61775872 + 568);
							// not recovered: Method not found @3AE3E20
							obj2 = 0;
							goto IL_0424;
						}
						object obj11 = 0;
						object obj12 = (object)(&obj13);
						object obj14 = 0;
						// not recovered: Method not found @3AE3D80
						Deed deed2 = this.deed;
						if (this.deed != null)
						{
							// not recovered: Unmanaged memory load: [v312 @ X20_v15+v265 @ X21_v10*8]
							object obj15 = 0;
							// not recovered: Unmanaged memory load: [v312 @ X20_v15+v265 @ X21_v10*8]
							if ((nint)0 != 0)
							{
								object obj16 = obj15;
								// not recovered: Indirect call: [v123 @ X9_v10+180] (should have been resolved before IL gen)
								// not recovered: Method not found @18338E0
								// not recovered: Method not found @18338E0
								string text = default;
								string text2 = default;
								string text3 = default;
								string message = text + deed2.action + text2 + text3;
								// not recovered: Method not found @18338E0
								Debug.LogWarning(message);
								goto IL_0115;
							}
						}
						else
						{
							NullReferenceException ex3 = new NullReferenceException();
						}
						NullReferenceException ex4 = new NullReferenceException();
						obj5 = 1;
						ex2 = ex4;
					}
					if ((nint)deed == 1)
					{
						// not recovered: Method not found @3AE3D70
						object obj18 = default;
						object obj17 = obj18;
						// not recovered: Method not found @1834088
						object obj20 = default;
						object obj19 = obj20 & 1;
						if (obj19 != null)
						{
							object obj21 = (object)(&obj13);
							// not recovered: Method not found @3AE3D80
							_003C_003E1__state = -2;
							AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							// not recovered: Unmanaged memory load: [v195 @ X20_v10+v259 @ stack_-40_v4*8]
							((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->SetException((Exception)0);
							return;
						}
						// not recovered: Method not found @3AE3E10
						object obj22 = obj18;
						deed = (Deed)(61775872 + 568);
						// not recovered: Method not found @3AE3E20
						obj2 = 0;
						goto IL_0424;
					}
					goto IL_043b;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj24 = default;
				object obj23 = obj24 & 1;
				bool flag2 = obj23 == null;
				object obj25 = !flag2;
				TaskAwaiter<System.__Canon> awaiter = default;
				taskAwaiter = awaiter;
				if (obj25 == null)
				{
					_003C_003E1__state = 0;
					object obj26 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
					obj26 = awaiter;
					// not recovered: Method not found @1833880
					AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<Verdict>)0;
				_003C_003E1__state = -1;
				taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			}
			System.__Canon result = taskAwaiter.GetResult();
			goto IL_0115;
			IL_043b:
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0424:
			// not recovered: Method not found @3AE3D80
			NullReferenceException ex5 = default;
			ex2 = ex5;
			goto IL_043b;
			IL_0115:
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
		[Token(Token = "0x6001371")]
		[Address(RVA = "0x1A7CB24", Offset = "0x1A78B24", Length = "0xC")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->SetStateMachine(_1);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000279")]
	private struct _003CUpdate_003Ed__96 : IAsyncStateMachine
	{
		[Token(Token = "0x40018B5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40018B6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40018B7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x6001372")]
		[Address(RVA = "0x1A7CB30", Offset = "0x1A78B30", Length = "0x54C")]
		private unsafe void MoveNext()
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			bool flag = _003C_003E1__state < 3;
			object obj2 = !flag;
			object obj3 = ~obj2;
			if (obj3 == null)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v68 @ X0_v101+98]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v78 @ X8_v54+68]
				bool flag2 = (nint)0 == 0;
				object obj6 = !flag2;
				if (obj6 != null)
				{
					goto IL_00ce;
				}
			}
			TaskAwaiter awaiter = default;
			DateTime dateTime;
			object obj8;
			object obj10;
			if (_003C_003E1__state != 0)
			{
				if (_003C_003E1__state != 1)
				{
					if (_003C_003E1__state == 2)
					{
						_003C_003Eu__1 = (TaskAwaiter)0;
						_003C_003E1__state = -1;
						awaiter = _003C_003Eu__1;
						goto IL_0809;
					}
					DateTime utcNow = DateTime.UtcNow;
					object obj7 = obj;
					// not recovered: Unmanaged memory load: [v317 @ X8_v12+98]
					obj8 = 0;
					// not recovered: Unmanaged memory load: [v411 @ X8_v15+58]
					dateTime = (DateTime)0;
					// not recovered: Unmanaged memory load: [v411 @ X8_v15+58]
					if (utcNow >= (DateTime)0)
					{
						Task task = Beat();
						if (task != null)
						{
							TaskAwaiter awaiter2 = task.GetAwaiter();
							if (awaiter.IsCompleted)
							{
								goto IL_07ed;
							}
							_003C_003E1__state = 0;
							object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
							obj9 = awaiter;
							// not recovered: Method not found @1833880
							AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						NullReferenceException ex = new NullReferenceException();
						obj10 = 0;
					}
					else
					{
						DateTime utcNow2 = DateTime.UtcNow;
						object obj11 = obj;
						// not recovered: Unmanaged memory load: [v326 @ X8_v36+98]
						obj8 = 0;
						// not recovered: Unmanaged memory load: [v411 @ X8_v15+60]
						dateTime = (DateTime)0;
						// not recovered: Unmanaged memory load: [v411 @ X8_v15+60]
						bool flag3;
						if (!(utcNow2 >= (DateTime)0))
						{
							DateTime utcNow3 = DateTime.UtcNow;
							object obj12 = obj;
							// not recovered: Unmanaged memory load: [v354 @ X8_v38+98]
							obj8 = 0;
							// not recovered: Unmanaged memory load: [v411 @ X8_v15+70]
							dateTime = (DateTime)0;
							// not recovered: Unmanaged memory load: [v411 @ X8_v15+70]
							if (!(utcNow3 >= (DateTime)0))
							{
								goto IL_00ce;
							}
							Task task2 = Peek();
							flag3 = task2 == null;
							obj10 = 0;
							if (flag3)
							{
								goto IL_0496;
							}
							TaskAwaiter awaiter3 = task2.GetAwaiter();
							if (awaiter.IsCompleted)
							{
								goto IL_0809;
							}
							_003C_003E1__state = 2;
							object obj13 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
							obj13 = awaiter;
							// not recovered: Method not found @1833880
							AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						Task task3 = LightScan();
						flag3 = task3 == null;
						obj10 = 0;
						if (!flag3)
						{
							TaskAwaiter awaiter4 = task3.GetAwaiter();
							bool isCompleted = awaiter.IsCompleted;
							bool flag4 = !isCompleted;
							object obj14 = !flag4;
							if (obj14 == null)
							{
								_003C_003E1__state = 1;
								object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
								obj15 = awaiter;
								// not recovered: Method not found @1833880
								AsyncVoidMethodBuilder asyncVoidMethodBuilder3 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
								((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_07fb;
						}
					}
					NullReferenceException ex2 = new NullReferenceException();
					goto IL_0496;
				}
				_003C_003Eu__1 = (TaskAwaiter)0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
				goto IL_07fb;
			}
			_003C_003Eu__1 = (TaskAwaiter)0;
			_003C_003E1__state = -1;
			awaiter = _003C_003Eu__1;
			goto IL_07ed;
			IL_00ce:
			_003C_003E1__state = -2;
			AsyncVoidMethodBuilder asyncVoidMethodBuilder4 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder4)->SetResult();
			return;
			IL_074c:
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			NullReferenceException ex4 = default;
			NullReferenceException ex3 = ex4;
			DateTime dateTime2 = dateTime;
			goto IL_061e;
			IL_07ed:
			awaiter.GetResult();
			goto IL_00ce;
			IL_0809:
			awaiter.GetResult();
			goto IL_00ce;
			IL_061e:
			object obj23 = default;
			object obj17;
			if (dateTime2 == (DateTime)(object)1)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj16 = 0;
				object obj18 = default;
				obj17 = obj18;
				// not recovered: Method not found @1834088
				object obj20 = default;
				object obj19 = obj20 & 1;
				if (obj19 != null)
				{
					object obj21 = 0;
					object obj22 = (object)(&obj23);
					object obj24 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncVoidMethodBuilder asyncVoidMethodBuilder5 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Unmanaged memory load: [v283 @ X20_v10+v232 @ X21_v8*8]
					((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder5)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj25 = obj18;
				dateTime = (DateTime)(61775872 + 568);
				// not recovered: Method not found @3AE3E20
				obj10 = 0;
				goto IL_0735;
			}
			goto IL_074c;
			IL_0735:
			// not recovered: Method not found @3AE3D80
			NullReferenceException ex5 = default;
			ex3 = ex5;
			goto IL_074c;
			IL_07fb:
			awaiter.GetResult();
			goto IL_00ce;
			IL_0496:
			NullReferenceException ex6 = new NullReferenceException();
			bool flag5 = dateTime != (DateTime)(object)1;
			ex3 = ex6;
			dateTime2 = dateTime;
			if (flag5)
			{
				goto IL_061e;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Unmanaged memory load: [3CD4FE8]
			object obj26 = 0;
			object obj27 = default;
			obj17 = obj27;
			// not recovered: Method not found @1834088
			object obj29 = default;
			object obj28 = obj29 & 1;
			if (obj28 != null)
			{
				object obj30 = 0;
				object obj31 = (object)(&obj23);
				object obj32 = 0;
				// not recovered: Method not found @3AE3D80
				// not recovered: Method not found @18338E0
				DateTime utcNow4 = DateTime.UtcNow;
				DateTime dateTime4 = default;
				DateTime dateTime3 = dateTime4.AddMinutes(1.0);
				// not recovered: Method not found @18338E0
				// not recovered: Method not found @18338E0
				// not recovered: Unmanaged memory load: [v522 @ X0_v54+98]
				object obj33 = 0;
				// not recovered: Method not found @18338E0
				// not recovered: Unmanaged memory load: [v465 @ X20_v12+v467 @ X21_v9*8]
				Debug.LogException((Exception)0);
				goto IL_00ce;
			}
			// not recovered: Method not found @3AE3E10
			obj8 = obj27;
			object obj34 = obj27;
			dateTime = (DateTime)(61775872 + 568);
			// not recovered: Method not found @3AE3E20
			obj10 = 0;
			goto IL_0735;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001373")]
		[Address(RVA = "0x1A7D07C", Offset = "0x1A7907C", Length = "0xC")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->SetStateMachine(_1);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4001822")]
	private static Action<string> m_Kicked;

	[Token(Token = "0x4001828")]
	private static Guard instance;

	[Token(Token = "0x4001829")]
	private static Task login;

	[Token(Token = "0x400182A")]
	private static string token;

	[Token(Token = "0x400182B")]
	private static string userId;

	[Token(Token = "0x400182C")]
	private static DateTime newUntil;

	[Token(Token = "0x400182D")]
	private static DateTime nextBeat;

	[Token(Token = "0x400182E")]
	private static DateTime nextScan;

	[Token(Token = "0x400182F")]
	private static bool beating;

	[Token(Token = "0x4001830")]
	private static DateTime nextPeek;

	[Token(Token = "0x4001831")]
	private static readonly HashSet<string> caught;

	[Token(Token = "0x4001832")]
	private static readonly HashSet<string> reported;

	[Token(Token = "0x4001833")]
	private static List<string> sending;

	[Token(Token = "0x4001834")]
	private static readonly HashSet<string> tampered;

	[Token(Token = "0x4001835")]
	private static string rules;

	[Token(Token = "0x17000277")]
	public static string PlayerId
	{
		[CompilerGenerated]
		[Token(Token = "0x600130D")]
		[Address(RVA = "0x1A741D0", Offset = "0x1A701D0", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+8]
			return (string)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600130E")]
		[Address(RVA = "0x1A74228", Offset = "0x1A70228", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj4 = (nint)0 + (nint)8;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000278")]
	public static string Stage
	{
		[CompilerGenerated]
		[Token(Token = "0x600130F")]
		[Address(RVA = "0x1A74290", Offset = "0x1A70290", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+10]
			return (string)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001310")]
		[Address(RVA = "0x1A742E8", Offset = "0x1A702E8", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj4 = (nint)0 + (nint)16;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000279")]
	public static float Progress
	{
		[CompilerGenerated]
		[Token(Token = "0x6001311")]
		[Address(RVA = "0x1A74350", Offset = "0x1A70350", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+18]
			return 0f;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001312")]
		[Address(RVA = "0x1A743A8", Offset = "0x1A703A8", Length = "0x64")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x1700027A")]
	public static string PlayerName
	{
		[CompilerGenerated]
		[Token(Token = "0x6001313")]
		[Address(RVA = "0x1A7440C", Offset = "0x1A7040C", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+20]
			return (string)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001314")]
		[Address(RVA = "0x1A74464", Offset = "0x1A70464", Length = "0x68")]
		set
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj4 = (nint)0 + (nint)32;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700027B")]
	public static bool LoggedIn
	{
		[Token(Token = "0x6001315")]
		[Address(RVA = "0x1A73550", Offset = "0x1A6F550", Length = "0x60")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+40]
			bool flag = (nint)0 == 0;
			return !flag;
		}
	}

	[Token(Token = "0x1700027C")]
	public static bool UpdateSoon
	{
		[CompilerGenerated]
		[Token(Token = "0x6001316")]
		[Address(RVA = "0x1A744CC", Offset = "0x1A704CC", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+28]
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001317")]
		[Address(RVA = "0x1A74524", Offset = "0x1A70524", Length = "0x60")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x1700027D")]
	public static bool IsNew
	{
		[Token(Token = "0x6001318")]
		[Address(RVA = "0x1A74584", Offset = "0x1A70584", Length = "0x90")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7770]
			object obj = 0;
			TimeSpan waitLeft = WaitLeft;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v55 @ X8_v5+98]
			object obj3 = 0;
			return waitLeft > (TimeSpan)obj3;
		}
	}

	[Token(Token = "0x1700027E")]
	public static TimeSpan WaitLeft
	{
		[Token(Token = "0x6001319")]
		[Address(RVA = "0x1A74614", Offset = "0x1A70614", Length = "0xF8")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
			object obj3 = 0;
			DateTime utcNow = DateTime.UtcNow;
			// not recovered: Unmanaged memory load: [v49 @ X9_v1+50]
			if ((DateTime)0 > utcNow)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v67 @ X8_v7+98]
				object obj5 = 0;
				DateTime utcNow2 = DateTime.UtcNow;
				// not recovered: Unmanaged memory load: [v69 @ X8_v8+50]
				return (DateTime)0 - utcNow2;
			}
			// not recovered: Unmanaged memory load: [3CD7770]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v86 @ X0_v10+98]
			object obj8 = 0;
			return (TimeSpan)obj8;
		}
	}

	[Token(Token = "0x1700027F")]
	internal static string VaultKey
	{
		[CompilerGenerated]
		[Token(Token = "0x600131A")]
		[Address(RVA = "0x1A7470C", Offset = "0x1A7070C", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+A0]
			return (string)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600131B")]
		[Address(RVA = "0x1A74764", Offset = "0x1A70764", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj4 = (nint)0 + (nint)160;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000280")]
	internal static string Room
	{
		[CompilerGenerated]
		[Token(Token = "0x600131C")]
		[Address(RVA = "0x1A747CC", Offset = "0x1A707CC", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+A8]
			return (string)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600131D")]
		[Address(RVA = "0x1A74824", Offset = "0x1A70824", Length = "0x68")]
		set
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj4 = (nint)0 + (nint)168;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x14000005")]
	public static event Action<string> Kicked
	{
		[CompilerGenerated]
		[Token(Token = "0x600130B")]
		[Address(RVA = "0x1A73FE8", Offset = "0x1A6FFE8", Length = "0xF4")]
		add
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD7318]
			object obj4 = 0;
			Delegate obj5 = (Delegate)obj3;
			object obj7 = default;
			Delegate obj12 = default;
			while (true)
			{
				Delegate obj6 = Delegate.Combine(obj5, value);
				if ((object)obj6 != null)
				{
					// not recovered: Method not found @1833984
					bool flag = obj7 == null;
					object obj8 = !flag;
					object obj9 = obj7;
					if (obj8 == null)
					{
						break;
					}
				}
				else
				{
					object obj9 = 0;
				}
				object obj10 = obj;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj11 = (((object)obj12 != obj5) ? obj12 : obj5);
				// not recovered: Method not found @1835088
				bool flag2 = (object)obj11 != obj5;
				obj5 = obj11;
				if (!flag2)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x600130C")]
		[Address(RVA = "0x1A740DC", Offset = "0x1A700DC", Length = "0xF4")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD7318]
			object obj4 = 0;
			Delegate obj5 = (Delegate)obj3;
			object obj7 = default;
			Delegate obj12 = default;
			while (true)
			{
				Delegate obj6 = Delegate.Remove(obj5, value);
				if ((object)obj6 != null)
				{
					// not recovered: Method not found @1833984
					bool flag = obj7 == null;
					object obj8 = !flag;
					object obj9 = obj7;
					if (obj8 == null)
					{
						break;
					}
				}
				else
				{
					object obj9 = 0;
				}
				object obj10 = obj;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj11 = (((object)obj12 != obj5) ? obj12 : obj5);
				// not recovered: Method not found @1835088
				bool flag2 = (object)obj11 != obj5;
				obj5 = obj11;
				if (!flag2)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x600131E")]
	[Address(RVA = "0x1A7488C", Offset = "0x1A7088C", Length = "0x37C")]
	private static void Clear()
	{
		// not recovered: Unmanaged memory load: [3CD88F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v50 @ X0_v3+98]
		object obj3 = 0;
		obj3 = 0;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [3CD7768]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v76 @ X0_v8+98]
		object obj7 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v76 @ X0_v8+98]
		object obj8 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		object obj9 = obj;
		// not recovered: Unmanaged memory load: [v83 @ X8_v11+98]
		object obj10 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v83 @ X8_v11+98]
		object obj11 = (nint)0 + (nint)48;
		// not recovered: Method not found @1833880
		object obj12 = obj;
		// not recovered: Unmanaged memory load: [v89 @ X8_v13+98]
		object obj13 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v89 @ X8_v13+98]
		object obj14 = (nint)0 + (nint)56;
		// not recovered: Method not found @1833880
		object obj15 = obj;
		// not recovered: Unmanaged memory load: [v95 @ X8_v15+98]
		object obj16 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v95 @ X8_v15+98]
		object obj17 = (nint)0 + (nint)64;
		// not recovered: Method not found @1833880
		object obj18 = obj;
		// not recovered: Unmanaged memory load: [v101 @ X8_v17+98]
		object obj19 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v101 @ X8_v17+98]
		object obj20 = (nint)0 + (nint)72;
		// not recovered: Method not found @1833880
		object obj21 = obj6;
		// not recovered: Unmanaged memory load: [v112 @ X0_v20+98]
		object obj22 = 0;
		object obj23 = obj;
		// not recovered: Unmanaged memory load: [v151 @ X0_v25+98]
		object obj24 = 0;
		// not recovered: Unmanaged memory load: [v114 @ X8_v20+10]
		_ = 0;
		// not recovered: Unmanaged memory load: [v151 @ X0_v25+98]
		object obj25 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj26 = 0;
		// not recovered: Unmanaged memory load: [v151 @ X0_v25+98]
		object obj27 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v151 @ X0_v25+98]
		object obj28 = (nint)0 + (nint)160;
		// not recovered: Method not found @1833880
		object obj29 = obj;
		// not recovered: Unmanaged memory load: [v174 @ X0_v30+98]
		object obj30 = 0;
		// not recovered: Unmanaged memory load: [v174 @ X0_v30+98]
		object obj31 = (nint)0 + (nint)168;
		// not recovered: Method not found @1833880
		object obj32 = obj;
		// not recovered: Unmanaged memory load: [v181 @ X8_v34+98]
		object obj33 = 0;
		// not recovered: Method not found @29106C8
		object obj34 = obj;
		// not recovered: Unmanaged memory load: [v200 @ X8_v37+98]
		object obj35 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v200 @ X8_v37+98]
		object obj36 = 0;
		// not recovered: Method not found @29106C8
		object obj37 = obj;
		// not recovered: Unmanaged memory load: [v225 @ X8_v39+98]
		object obj38 = 0;
		// not recovered: Method not found @29106C8
		object obj39 = obj;
		// not recovered: Unmanaged memory load: [v227 @ X8_v41+98]
		object obj40 = 0;
		// not recovered: Unmanaged memory load: [v227 @ X8_v41+98]
		object obj41 = (nint)0 + (nint)152;
		// not recovered: Method not found @1833880
		object obj42 = obj;
		// not recovered: Unmanaged memory load: [v249 @ X0_v42+98]
		object obj43 = 0;
		// not recovered: Unmanaged memory load: [v249 @ X0_v42+98]
		object obj44 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		object obj45 = obj;
		// not recovered: Unmanaged memory load: [v216 @ X0_v47+98]
		object obj46 = 0;
		object obj47 = obj6;
		_ = 0;
		// not recovered: Unmanaged memory load: [v271 @ X9_v10+98]
		object obj48 = 0;
		// not recovered: Unmanaged memory load: [v216 @ X0_v47+98]
		object obj49 = 0;
		// not recovered: Unmanaged memory load: [v272 @ X8_v52+18]
		_ = 0;
		// not recovered: Unmanaged memory load: [v271 @ X9_v10+98]
		object obj50 = 0;
		// not recovered: Unmanaged memory load: [v216 @ X0_v47+98]
		object obj51 = 0;
		// not recovered: Unmanaged memory load: [v275 @ X8_v54+18]
		_ = 0;
		// not recovered: Unmanaged memory load: [v271 @ X9_v10+98]
		object obj52 = 0;
		// not recovered: Unmanaged memory load: [v216 @ X0_v47+98]
		object obj53 = 0;
		// not recovered: Unmanaged memory load: [v277 @ X8_v56+18]
		_ = 0;
	}

	[Token(Token = "0x600131F")]
	[Address(RVA = "0x1A74C08", Offset = "0x1A70C08", Length = "0xE4")]
	private static void Step(string _1, float _2)
	{
		// not recovered: Unmanaged memory load: [3CD88F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v62 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v62 @ X0_v6+98]
		object obj4 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v84 @ X0_v11+98]
		object obj6 = 0;
	}

	[Token(Token = "0x6001320")]
	[Address(RVA = "0x1A74CEC", Offset = "0x1A70CEC", Length = "0x94")]
	public static Task Login()
	{
		// not recovered: Unmanaged memory load: [3CD88F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v42 @ X8_v4+38]
		bool flag = (nint)0 == 0;
		// not recovered: Unmanaged memory load: [v42 @ X8_v4+38]
		bool flag2 = false;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+38]
			if (!((Task)0).IsCompleted)
			{
				goto IL_0092;
			}
		}
		Task task = StartLogin();
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v8+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v53 @ X8_v8+98]
		object obj6 = (nint)0 + (nint)56;
		// not recovered: Method not found @1833880
		goto IL_0092;
		IL_0092:
		object obj7 = obj;
		// not recovered: Unmanaged memory load: [v65 @ X8_v6+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v68 @ X8_v7+38]
		return (Task)0;
	}

	[AsyncStateMachine(typeof(_003CGetMode_003Ed__69))]
	[Token(Token = "0x6001321")]
	[Address(RVA = "0x1A74E34", Offset = "0x1A70E34", Length = "0xC4")]
	public unsafe static Task<string> GetMode()
	{
		// not recovered: Method not found @22DEB64
		_003CGetMode_003Ed__69 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<string>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[AsyncStateMachine(typeof(_003CGetTicket_003Ed__70))]
	[Token(Token = "0x6001322")]
	[Address(RVA = "0x1A74EF8", Offset = "0x1A70EF8", Length = "0xC4")]
	public unsafe static Task<string> GetTicket()
	{
		// not recovered: Method not found @22DEB64
		_003CGetTicket_003Ed__70 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<string>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x6001323")]
	[Address(RVA = "0x1A74FBC", Offset = "0x1A70FBC", Length = "0xCC")]
	public static Task<Reward> Claim(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD8AB0]
		object obj = 0;
		object obj2 = new object();
		if (obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3CD8AC0]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD8AB8]
			object obj4 = 0;
			object obj5 = obj2 + 16;
			obj5 = _1;
			// not recovered: Method not found @1833880
			// not recovered: Method not found @1E8C768
			Task<Reward> result = default;
			return result;
		}
		return (Task<Reward>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001324")]
	[Address(RVA = "0x1A75090", Offset = "0x1A71090", Length = "0x80")]
	public static Task<Profile> GetProfile()
	{
		// not recovered: Unmanaged memory load: [3CD8AD0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8AC8]
		object obj2 = 0;
		// not recovered: Method not found @1E8C768
		Task<Profile> result = default;
		return result;
	}

	[AsyncStateMachine(typeof(_003CGetTop_003Ed__73))]
	[Token(Token = "0x6001325")]
	[Address(RVA = "0x1A75110", Offset = "0x1A71110", Length = "0xEC")]
	public unsafe static Task<Score[]> GetTop(string _1, int _2 = 10)
	{
		// not recovered: Method not found @22DEB64
		_003CGetTop_003Ed__73 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<Score[]>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x6001326")]
	[Address(RVA = "0x1A72B08", Offset = "0x1A6EB08", Length = "0x58")]
	public static Task<string[]> GetDead(string[] _1)
	{
		return GetDead(_1, _2: true);
	}

	[AsyncStateMachine(typeof(_003CGetDead_003Ed__75))]
	[Token(Token = "0x6001327")]
	[Address(RVA = "0x1A71FBC", Offset = "0x1A6DFBC", Length = "0xF0")]
	internal unsafe static Task<string[]> GetDead(string[] _1, bool _2)
	{
		// not recovered: Method not found @22DEB64
		_003CGetDead_003Ed__75 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<string[]>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[AsyncStateMachine(typeof(_003CGetMove_003Ed__76))]
	[Token(Token = "0x6001328")]
	[Address(RVA = "0x1A751FC", Offset = "0x1A711FC", Length = "0xF8")]
	public unsafe static Task<string> GetMove(string _1, string[] _2)
	{
		// not recovered: Method not found @22DEB64
		_003CGetMove_003Ed__76 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<string>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[AsyncStateMachine(typeof(_003CReport_003Ed__77))]
	[Token(Token = "0x6001329")]
	[Address(RVA = "0x1A752F4", Offset = "0x1A712F4", Length = "0xB0")]
	public unsafe static void Report(string _1, string _2, float[] _3 = null)
	{
		AsyncVoidMethodBuilder asyncVoidMethodBuilder = AsyncVoidMethodBuilder.Create();
		_003CReport_003Ed__77 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 48));
		// not recovered: Method not found @1833880
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 56));
		// not recovered: Method not found @1833880
		AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->Start(ref stateMachine);
	}

	[Token(Token = "0x600132A")]
	[Address(RVA = "0x1A753A4", Offset = "0x1A713A4", Length = "0xC8")]
	public static void Act(string _1, string _2)
	{
		// not recovered: Unmanaged memory load: [3CD8AE8]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CD8AF0]
		object _3 = 0;
		object obj3 = obj2 + 16;
		obj3 = _1;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 32;
		obj4 = _2;
		// not recovered: Method not found @1833880
		Tell((string)_3, (Deed)obj2);
	}

	[Token(Token = "0x600132B")]
	[Address(RVA = "0x1A75504", Offset = "0x1A71504", Length = "0xE4")]
	public static void Saw(string _1, string _2, string _3)
	{
		// not recovered: Unmanaged memory load: [3CD8AE8]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CD8AF8]
		object _4 = 0;
		object obj3 = obj2 + 16;
		obj3 = _1;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 24;
		obj4 = _2;
		// not recovered: Method not found @1833880
		object obj5 = obj2 + 32;
		obj5 = _3;
		// not recovered: Method not found @1833880
		Tell((string)_4, (Deed)obj2);
	}

	[AsyncStateMachine(typeof(_003CTell_003Ed__80))]
	[Token(Token = "0x600132C")]
	[Address(RVA = "0x1A75474", Offset = "0x1A71474", Length = "0x90")]
	private unsafe static void Tell(string _1, Deed _2)
	{
		AsyncVoidMethodBuilder asyncVoidMethodBuilder = AsyncVoidMethodBuilder.Create();
		_003CTell_003Ed__80 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 48));
		// not recovered: Method not found @1833880
		AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->Start(ref stateMachine);
	}

	[Token(Token = "0x600132D")]
	[Address(RVA = "0x1A755E8", Offset = "0x1A715E8", Length = "0x1D8")]
	internal unsafe static void Tampered(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD88F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v4+90]
		bool lockTaken = default;
		Monitor.Enter(0, ref lockTaken);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v65 @ X8_v5+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v66 @ X8_v6+90]
		bool flag = (nint)0 == 0;
		NullReferenceException ex = null;
		object obj6 = 0;
		System.__Canon _Canon = (System.__Canon)(&lockTaken);
		object obj7 = 0;
		if (flag)
		{
			goto IL_01d4;
		}
		// not recovered: Unmanaged memory load: [3CD7D38]
		object obj8 = 0;
		obj7 = obj8;
		// not recovered: Unmanaged memory load: [v66 @ X8_v6+90]
		bool flag2 = ((HashSet<System.__Canon>)0).Add((System.__Canon)(object)_1);
		bool flag3 = !flag2;
		object obj9 = !flag3;
		object obj10 = ~obj9;
		object obj11;
		if (obj10 == null)
		{
			obj11 = 3 + 1;
			ex = null;
			obj6 = 0;
			_Canon = (System.__Canon)(object)_1;
		}
		else
		{
			ex = null;
			obj6 = 0;
			_Canon = (System.__Canon)(object)_1;
			obj11 = 3;
		}
		goto IL_0307;
		IL_0307:
		object obj12 = (object)(&lockTaken);
		if (obj12 != null)
		{
			object obj14 = default;
			object obj13 = (object)(&obj14);
			Monitor.Exit(obj13);
			_Canon = null;
		}
		bool flag4 = ex == null;
		object obj15 = !flag4;
		NullReferenceException ex2;
		if (obj15 == null)
		{
			bool flag5 = obj6 == null;
			object obj16 = !flag5;
			ex2 = ex;
			if (obj16 == null)
			{
				object obj17 = obj11 | 4;
				if ((nint)obj17 == 4)
				{
					// not recovered: Unmanaged memory load: [3CD7768]
					object obj18 = 0;
					object obj19 = obj;
					object obj20 = obj18;
					// not recovered: Unmanaged memory load: [v228 @ X8_v14+98]
					object obj21 = 0;
					// not recovered: Unmanaged memory load: [v256 @ X0_v12+98]
					object obj22 = 0;
					// not recovered: Unmanaged memory load: [v230 @ X8_v15+58]
					nint num = 0;
					// not recovered: Unmanaged memory load: [v247 @ X8_v16+18]
					if ((DateTime)num != (DateTime)0)
					{
						DateTime utcNow = DateTime.UtcNow;
						object obj23 = obj;
						// not recovered: Unmanaged memory load: [v283 @ X8_v17+98]
						object obj24 = 0;
					}
				}
				return;
			}
			goto IL_01e2;
		}
		OutOfMemoryException ex3 = new OutOfMemoryException();
		goto IL_01d4;
		IL_01d4:
		ex2 = new NullReferenceException();
		goto IL_01e2;
		IL_01e2:
		// not recovered: Method not found @186C100
		if ((nint)_Canon == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj6 = 1;
		}
		else
		{
			if ((nint)_Canon != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj25 = default;
			ex = (NullReferenceException)obj25;
		}
		obj11 = 0;
		goto IL_0307;
	}

	[AsyncStateMachine(typeof(_003CStartLogin_003Ed__82))]
	[Token(Token = "0x600132E")]
	[Address(RVA = "0x1A74D80", Offset = "0x1A70D80", Length = "0xB4")]
	private unsafe static Task StartLogin()
	{
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
		_003CStartLogin_003Ed__82 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->Start(ref stateMachine);
		AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->Task;
	}

	[Token(Token = "0x600132F")]
	[Address(RVA = "0x1A757C0", Offset = "0x1A717C0", Length = "0x38")]
	private static Task<Session> DevLogin()
	{
		// not recovered: Method not found @18338E0
		InvalidOperationException ex = new InvalidOperationException();
		// not recovered: Method not found @18338E0
		return (Task<Session>)(object)new ArgumentNullException();
	}

	[Token(Token = "0x6001330")]
	[Address(RVA = "0x1A757F8", Offset = "0x1A717F8", Length = "0x1D4")]
	private static void Use(Session _1)
	{
		// not recovered: Unmanaged memory load: [3CD88F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v72 @ X0_v5+98]
		object obj3 = 0;
		_ = _1.token;
		// not recovered: Unmanaged memory load: [v72 @ X0_v5+98]
		object obj4 = (nint)0 + (nint)64;
		// not recovered: Method not found @1833880
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v81 @ X8_v7+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v64 @ X8_v8+80]
		nint num = 0;
		// not recovered: Unmanaged memory load: [v64 @ X8_v8+88]
		((HashSet<System.__Canon>)num).UnionWith((IEnumerable<System.__Canon>)0);
		object obj7 = obj;
		// not recovered: Unmanaged memory load: [v143 @ X8_v9+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [3CD7768]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v65 @ X8_v10+78]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [v65 @ X8_v10+88]
		((HashSet<System.__Canon>)num2).ExceptWith((IEnumerable<System.__Canon>)0);
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime2 = default;
		DateTime dateTime = dateTime2.AddSeconds(_1.newFor);
		object obj10 = obj;
		object obj11 = obj9;
		// not recovered: Unmanaged memory load: [v163 @ X8_v13+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v115 @ X10_v1+98]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [v163 @ X8_v13+98]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [v165 @ X9_v7+18]
		_ = 0;
		// not recovered: Unmanaged memory load: [v115 @ X10_v1+98]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [v163 @ X8_v13+98]
		object obj16 = 0;
		// not recovered: Unmanaged memory load: [v168 @ X9_v9+18]
		_ = 0;
		// not recovered: Unmanaged memory load: [v115 @ X10_v1+98]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [v163 @ X8_v13+98]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [v170 @ X9_v11+18]
		_ = 0;
		if (_1.beatEvery >= 1)
		{
			DateTime utcNow2 = DateTime.UtcNow;
			DateTime dateTime3 = dateTime2.AddSeconds(_1.beatEvery);
			object obj19 = obj;
			// not recovered: Unmanaged memory load: [v191 @ X9_v14+98]
			object obj20 = 0;
			bool isEditor = Application.isEditor;
			bool flag = !isEditor;
			object obj21 = !flag;
			if (obj21 == null)
			{
				PlanScan();
			}
		}
	}

	[Token(Token = "0x6001331")]
	[Address(RVA = "0x1A759CC", Offset = "0x1A719CC", Length = "0xB8")]
	private static void PlanScan()
	{
		// not recovered: Unmanaged memory load: [3CD88F0]
		object obj = 0;
		DateTime utcNow = DateTime.UtcNow;
		float num = UnityEngine.Random.Range(30f, 90f);
		DateTime dateTime2 = default;
		DateTime dateTime = dateTime2.AddSeconds(num);
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v66 @ X8_v6+98]
		object obj3 = 0;
		PlanPeek();
	}

	[Token(Token = "0x6001332")]
	[Address(RVA = "0x1A75A84", Offset = "0x1A71A84", Length = "0xB0")]
	private static void PlanPeek()
	{
		// not recovered: Unmanaged memory load: [3CD88F0]
		object obj = 0;
		DateTime utcNow = DateTime.UtcNow;
		float num = UnityEngine.Random.Range(4f, 12f);
		DateTime dateTime2 = default;
		DateTime dateTime = dateTime2.AddSeconds(num);
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v65 @ X8_v5+98]
		object obj3 = 0;
	}

	[AsyncStateMachine(typeof(_003CPeek_003Ed__87))]
	[Token(Token = "0x6001333")]
	[Address(RVA = "0x1A75B34", Offset = "0x1A71B34", Length = "0xB0")]
	private unsafe static Task Peek()
	{
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
		_003CPeek_003Ed__87 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->Start(ref stateMachine);
		AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->Task;
	}

	[Token(Token = "0x6001334")]
	[Address(RVA = "0x1A75BE4", Offset = "0x1A71BE4", Length = "0x264")]
	private unsafe static void Keep(List<string> _1)
	{
		bool flag = _1 == null;
		System.__Canon _Canon2 = default;
		System.__Canon _Canon = _Canon2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		object obj = 66646016;
		object obj4 = default;
		object obj5 = default;
		List<System.__Canon>.Enumerator enumerator3 = default;
		object obj13 = default;
		NullReferenceException ex = default;
		List<System.__Canon>.Enumerator enumerator4;
		NullReferenceException ex2;
		nint num = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			obj = 0;
			// not recovered: Unmanaged memory load: [3CD7D98]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CD7D38]
			object obj3 = 0;
			List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_1).GetEnumerator();
			obj4 = 0;
			obj5 = 0;
			while (enumerator.MoveNext())
			{
				object obj6 = obj;
				bool flag2 = obj4 == null;
				object obj7 = !flag2;
				if (obj7 == null)
				{
					obj4 = 1;
				}
				// not recovered: Unmanaged memory load: [v231 @ X0_v50+98]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v94 @ X8_v24+80]
				if ((nint)0 == 0)
				{
					goto IL_026c;
				}
				object obj9 = obj2;
				// not recovered: Unmanaged memory load: [v94 @ X8_v24+80]
				bool flag3 = ((HashSet<System.__Canon>)0).Contains(_Canon2);
				bool flag4 = !flag3;
				object obj10 = !flag4;
				if (obj10 != null)
				{
					continue;
				}
				object obj11 = obj;
				// not recovered: Unmanaged memory load: [v338 @ X8_v25+98]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v185 @ X8_v26+78]
				bool flag5 = (nint)0 == 0;
				_Canon = null;
				enumerator = enumerator3;
				obj13 = 0;
				enumerator4 = enumerator3;
				num = (nint)_Canon2;
				ex = (NullReferenceException)(&enumerator);
				if (!flag5)
				{
					obj9 = obj3;
					// not recovered: Unmanaged memory load: [v185 @ X8_v26+78]
					bool flag6 = ((HashSet<System.__Canon>)0).Add(_Canon2);
					obj5 = flag6 | obj5;
					continue;
				}
				goto IL_02c3;
			}
			// not recovered: Method not found @277284C
			_Canon = null;
			enumerator = enumerator3;
			obj13 = 0;
			enumerator4 = enumerator3;
			num = unchecked((nint)null);
			ex = (NullReferenceException)(&enumerator);
			ex2 = (NullReferenceException)(&enumerator);
			goto IL_01b9;
		}
		goto IL_02a6;
		IL_026c:
		NullReferenceException ex3 = new NullReferenceException();
		_Canon = null;
		enumerator = enumerator3;
		obj13 = 0;
		enumerator4 = enumerator3;
		num = unchecked((nint)null);
		ex = (NullReferenceException)(&enumerator);
		goto IL_02a6;
		IL_02a6:
		ex2 = new NullReferenceException();
		goto IL_02b4;
		IL_02b4:
		// not recovered: Method not found @186C100
		goto IL_02c3;
		IL_01b9:
		bool flag7 = _Canon == null;
		object obj14 = !flag7;
		if (obj14 == null)
		{
			object obj15 = obj5 & 1;
			if (obj15 != null)
			{
				object obj16 = obj;
				bool flag8 = obj4 == null;
				object obj17 = !flag8;
				if (obj17 == null)
				{
				}
				// not recovered: Unmanaged memory load: [3CD7768]
				object obj18 = 0;
				// not recovered: Unmanaged memory load: [v342 @ X0_v27+98]
				object obj19 = 0;
				object obj20 = obj18;
				// not recovered: Unmanaged memory load: [v390 @ X8_v14+98]
				object obj21 = 0;
				// not recovered: Unmanaged memory load: [v293 @ X9_v6+58]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v303 @ X8_v15+18]
				if ((DateTime)num2 != (DateTime)0)
				{
					DateTime utcNow = DateTime.UtcNow;
					object obj22 = obj;
					// not recovered: Unmanaged memory load: [v397 @ X8_v16+98]
					object obj23 = 0;
				}
			}
			return;
		}
		goto IL_02b4;
		IL_0499:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_02c3:
		NullReferenceException ex4 = new NullReferenceException();
		object obj24;
		NullReferenceException ex5;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			_Canon = (System.__Canon)1;
			obj24 = obj13;
		}
		else
		{
			bool flag9 = num != 1;
			ex5 = ex4;
			if (flag9)
			{
				goto IL_0499;
			}
			// not recovered: Method not found @3AE3D70
			object obj25 = default;
			obj24 = obj25;
			// not recovered: Method not found @3AE3D80
			obj13 = obj25;
		}
		// not recovered: Method not found @277284C
		bool flag10 = obj24 == null;
		num = unchecked((nint)null);
		ex2 = ex;
		if (flag10)
		{
			goto IL_01b9;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex5 = (NullReferenceException)(object)ex6;
		goto IL_0499;
	}

	[AsyncStateMachine(typeof(_003CLightScan_003Ed__89))]
	[Token(Token = "0x6001335")]
	[Address(RVA = "0x1A75E48", Offset = "0x1A71E48", Length = "0xB0")]
	private unsafe static Task LightScan()
	{
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
		_003CLightScan_003Ed__89 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->Start(ref stateMachine);
		AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->Task;
	}

	[AsyncStateMachine(typeof(_003CPing_003Ed__90))]
	[Token(Token = "0x6001336")]
	[Address(RVA = "0x1A75EF8", Offset = "0x1A71EF8", Length = "0xB0")]
	private unsafe static Task Ping()
	{
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
		_003CPing_003Ed__90 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->Start(ref stateMachine);
		AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->Task;
	}

	[AsyncStateMachine(typeof(_003CProve_003Ed__91))]
	[Token(Token = "0x6001337")]
	[Address(RVA = "0x1A75FA8", Offset = "0x1A71FA8", Length = "0xC8")]
	private unsafe static Task<Proof> Prove()
	{
		// not recovered: Method not found @22DEB64
		_003CProve_003Ed__91 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<Proof>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x6001338")]
	[Address(RVA = "0x1A76070", Offset = "0x1A72070", Length = "0x334")]
	private unsafe static string Bind(string _1, string _2, string _3)
	{
		SHA384 sHA = SHA384.Create();
		Encoding uTF = Encoding.UTF8;
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		string[] array = default;
		bool flag = array == null;
		char c = '\u0004';
		object obj2 = 0;
		OutOfMemoryException ex = null;
		string text = _1;
		if (flag)
		{
			goto IL_054e;
		}
		bool flag2 = array.Length == 0;
		string text2 = (string)4;
		obj2 = 0;
		ex = null;
		text = _1;
		if (flag2)
		{
			goto IL_0564;
		}
		object obj3 = array + 32;
		obj3 = _1;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD88F0]
		text = (string)0;
		object obj4 = array.Length & 0xFFFFFFFEL;
		bool flag3 = obj4 == null;
		text2 = _1;
		obj2 = 0;
		ex = null;
		if (flag3)
		{
			goto IL_0572;
		}
		nint num = (nint)text;
		// not recovered: Unmanaged memory load: [v238 @ X8_v30 (Il2CppClass<System.String>)+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v240 @ X8_v31+48]
		text2 = (string)0;
		object obj6 = array + 40;
		// not recovered: Unmanaged memory load: [v240 @ X8_v31+48]
		obj6 = 0;
		// not recovered: Method not found @1833880
		bool flag4 = array.Length < 2;
		object obj7 = !flag4;
		object obj8 = array.Length - 2;
		bool flag5 = obj8 == null;
		object obj9 = ~obj7;
		object obj10 = obj9 | flag5;
		obj2 = 0;
		ex = null;
		if (obj10 != null)
		{
			goto IL_0580;
		}
		object obj11 = array + 48;
		obj11 = _2;
		// not recovered: Method not found @1833880
		object obj12 = array.Length & 0xFFFFFFFCL;
		bool flag6 = obj12 == null;
		text2 = _2;
		obj2 = 0;
		ex = null;
		if (flag6)
		{
			goto IL_058e;
		}
		object obj13 = array + 56;
		string text3 = default;
		obj13 = text3;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD8B18]
		object separator = 0;
		string text4 = string.Join((string)separator, array);
		bool flag7 = uTF == null;
		text3 = null;
		text2 = text4;
		obj2 = 0;
		ex = null;
		if (flag7)
		{
			goto IL_059c;
		}
		nint num2 = (nint)uTF;
		// not recovered: Unmanaged memory load: [v333 @ X8_v36 (Il2CppClass<System.Text.Encoding>)+240]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [v333 @ X8_v36 (Il2CppClass<System.Text.Encoding>)+248]
		text3 = (string)0;
		// not recovered: Indirect call: [v333 @ X8_v36 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
		bool flag8 = sHA == null;
		byte[] array2 = default;
		text2 = (string)(object)array2;
		obj2 = 0;
		ex = null;
		if (flag8)
		{
			goto IL_05aa;
		}
		byte[] inArray = sHA.ComputeHash(array2);
		string text5 = Convert.ToBase64String(inArray);
		bool flag9 = text5 == null;
		text3 = null;
		text2 = null;
		obj2 = 0;
		ex = null;
		if (flag9)
		{
			goto IL_05b8;
		}
		string text6 = text5.Replace('+', '-');
		bool flag10 = text6 == null;
		nint num3 = unchecked((nint)null);
		text3 = (string)45;
		text2 = (string)43;
		obj2 = 0;
		ex = null;
		if (flag10)
		{
			goto IL_05c6;
		}
		string text7 = text6.Replace('/', '_');
		num3 = unchecked((nint)null);
		char c2 = '_';
		c = '/';
		obj2 = 0;
		ex = null;
		string result = text7;
		goto IL_073a;
		IL_0580:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		goto IL_058e;
		IL_0564:
		IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
		goto IL_0572;
		IL_04b0:
		// not recovered: Method not found @186D9C8
		text3 = null;
		goto IL_06f8;
		IL_06f8:
		// not recovered: Unmanaged memory load: [v611 @ X0_v15+8]
		c = '\0';
		// not recovered: Indirect call: [v611 @ X0_v15] (should have been resolved before IL gen)
		goto IL_06ac;
		IL_06ac:
		bool flag11 = ex == null;
		object obj15 = !flag11;
		if (obj15 == null)
		{
			bool flag12 = obj2 == null;
			object obj16 = !flag12;
			OutOfMemoryException ex4 = ex;
			if (obj16 == null)
			{
				return result;
			}
		}
		else
		{
			OutOfMemoryException ex4 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		goto IL_054e;
		IL_0572:
		IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
		goto IL_0580;
		IL_058e:
		IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
		goto IL_059c;
		IL_059c:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_05aa;
		IL_054e:
		NullReferenceException ex8 = new NullReferenceException();
		text2 = (string)c;
		goto IL_0564;
		IL_073a:
		object obj18 = default;
		object obj17 = (object)(&obj18);
		object obj19 = obj17;
		bool flag13 = obj17 == null;
		text3 = (string)c2;
		if (flag13)
		{
			goto IL_06ac;
		}
		object obj20 = obj19;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj21 = 0;
		// not recovered: Unmanaged memory load: [v490 @ X8_v11+126]
		obj14 = 0;
		// not recovered: Unmanaged memory load: [v490 @ X8_v11+126]
		if ((nint)0 == 0)
		{
			goto IL_04b0;
		}
		// not recovered: Unmanaged memory load: [v490 @ X8_v11+90]
		object obj22 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v586 @ X10_v9-8]
			if (0 == (nint)obj21)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v490 @ X8_v11+126]
			obj14 = -1;
			obj21 = obj22 + 16;
			bool flag14 = (nint)obj14 != 1;
			obj22 = obj21;
			if (flag14)
			{
				continue;
			}
			goto IL_04b0;
		}
		obj14 = obj22;
		object obj23 = obj20 + obj22;
		object obj24 = obj23 + 304;
		obj21 = obj22;
		text3 = (string)c2;
		goto IL_06f8;
		IL_05aa:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_05b8;
		IL_05b8:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_05c6;
		IL_05c6:
		NullReferenceException ex11 = new NullReferenceException();
		if ((nint)text2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj2 = 1;
		}
		else
		{
			if ((nint)text2 != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				string result2 = default;
				return result2;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj25 = default;
			ex = (OutOfMemoryException)obj25;
		}
		c2 = (char)(int)text3;
		c = (char)(int)text2;
		result = null;
		goto IL_073a;
	}

	[AsyncStateMachine(typeof(_003CCall_003Ed__93<>))]
	[Token(Token = "0x6001339")]
	[Address(RVA = "0x1E8C768", Offset = "0x1E88768", Length = "0xD8")]
	private unsafe static Task<T> Call<T>(string _1, object _2)
	{
		// not recovered: Method not found @22DEB64
		_003CCall_003Ed__93<System.__Canon> stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<T>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[AsyncStateMachine(typeof(_003CBeat_003Ed__94))]
	[Token(Token = "0x600133A")]
	[Address(RVA = "0x1A763A4", Offset = "0x1A723A4", Length = "0xB4")]
	private unsafe static Task Beat()
	{
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
		_003CBeat_003Ed__94 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->Start(ref stateMachine);
		AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->Task;
	}

	[AsyncStateMachine(typeof(_003CRecover_003Ed__95))]
	[Token(Token = "0x600133B")]
	[Address(RVA = "0x1A76458", Offset = "0x1A72458", Length = "0xC4")]
	private unsafe static Task Recover(ApiException _1)
	{
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
		_003CRecover_003Ed__95 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->Start(ref stateMachine);
		AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->Task;
	}

	[AsyncStateMachine(typeof(_003CUpdate_003Ed__96))]
	[Token(Token = "0x600133C")]
	[Address(RVA = "0x1A7651C", Offset = "0x1A7251C", Length = "0x60")]
	private unsafe void Update()
	{
		AsyncVoidMethodBuilder asyncVoidMethodBuilder = AsyncVoidMethodBuilder.Create();
		_003CUpdate_003Ed__96 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->Start(ref stateMachine);
	}

	[Token(Token = "0x600133D")]
	[Address(RVA = "0x1A7657C", Offset = "0x1A7257C", Length = "0x8")]
	public Guard()
	{
	}

	[Token(Token = "0x600133E")]
	[Address(RVA = "0x1A76584", Offset = "0x1A72584", Length = "0x1DC")]
	static Guard()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD88F0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD7DD0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj4 = 0;
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v56 @ X8_v3+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v56 @ X8_v3+98]
		object obj7 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		object obj8 = obj2;
		// not recovered: Unmanaged memory load: [v65 @ X8_v5+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v65 @ X8_v5+98]
		object obj10 = (nint)0 + (nint)32;
		// not recovered: Method not found @1833880
		HashSet<System.__Canon> hashSet = new HashSet<System.__Canon>();
		hashSet._002Ector();
		object obj11 = obj2;
		// not recovered: Unmanaged memory load: [v84 @ X8_v7+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v84 @ X8_v7+98]
		object obj13 = (nint)0 + (nint)120;
		// not recovered: Method not found @1833880
		HashSet<System.__Canon> hashSet2 = new HashSet<System.__Canon>();
		object obj14 = obj2;
		// not recovered: Unmanaged memory load: [v96 @ X8_v9+98]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [v96 @ X8_v9+98]
		object obj16 = (nint)0 + (nint)128;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj17 = obj2;
		// not recovered: Unmanaged memory load: [v106 @ X8_v11+98]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [v106 @ X8_v11+98]
		object obj19 = (nint)0 + (nint)136;
		// not recovered: Method not found @1833880
		HashSet<System.__Canon> hashSet3 = new HashSet<System.__Canon>();
		object obj20 = obj2;
		// not recovered: Unmanaged memory load: [v116 @ X8_v13+98]
		object obj21 = 0;
		// not recovered: Unmanaged memory load: [v116 @ X8_v13+98]
		object obj22 = (nint)0 + (nint)144;
		// not recovered: Method not found @1833880
		object obj23 = obj2;
		// not recovered: Unmanaged memory load: [v122 @ X8_v15+98]
		object obj24 = 0;
		// not recovered: Unmanaged memory load: [v122 @ X8_v15+98]
		object obj25 = (nint)0 + (nint)152;
		// not recovered: Method not found @1833880
		object obj26 = obj2;
		// not recovered: Unmanaged memory load: [v128 @ X8_v17+98]
		object obj27 = 0;
		// not recovered: Unmanaged memory load: [v128 @ X8_v17+98]
		object obj28 = (nint)0 + (nint)168;
		// not recovered: Method not found @1833880
	}
}
