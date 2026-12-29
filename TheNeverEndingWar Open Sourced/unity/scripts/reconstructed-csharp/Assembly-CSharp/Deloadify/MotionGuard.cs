using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Deloadify;

[Token(Token = "0x200027D")]
public class MotionGuard : MonoBehaviour
{
	[Token(Token = "0x40018BE")]
	private const float Step = 0.1f;

	[Token(Token = "0x40018BF")]
	private const int ClipSize = 60;

	[Header("Speed")]
	[Token(Token = "0x40018C0")]
	[FieldOffset(Offset = "0x20")]
	public Transform tracked;

	[Token(Token = "0x40018C1")]
	[FieldOffset(Offset = "0x28")]
	public float maxSpeed;

	[Token(Token = "0x40018C2")]
	[FieldOffset(Offset = "0x2C")]
	public int hitsToReport;

	[Token(Token = "0x40018C3")]
	[FieldOffset(Offset = "0x30")]
	public float hitSeconds;

	[Header("Teleport")]
	[Token(Token = "0x40018C4")]
	[FieldOffset(Offset = "0x34")]
	public float maxJump;

	[Token(Token = "0x40018C5")]
	[FieldOffset(Offset = "0x38")]
	public int jumpsToReport;

	[Token(Token = "0x40018C6")]
	[FieldOffset(Offset = "0x3C")]
	public float jumpSeconds;

	[Token(Token = "0x40018C7")]
	[FieldOffset(Offset = "0x40")]
	public Transform[] respawns;

	[Token(Token = "0x40018C8")]
	[FieldOffset(Offset = "0x48")]
	public float respawnRadius;

	[Header("Long arms (0 is off)")]
	[Token(Token = "0x40018C9")]
	[FieldOffset(Offset = "0x50")]
	public Transform head;

	[Token(Token = "0x40018CA")]
	[FieldOffset(Offset = "0x58")]
	public Transform leftHand;

	[Token(Token = "0x40018CB")]
	[FieldOffset(Offset = "0x60")]
	public Transform rightHand;

	[Token(Token = "0x40018CC")]
	[FieldOffset(Offset = "0x68")]
	public float maxReach;

	[Header("Fly and noclip (needs layers)")]
	[Token(Token = "0x40018CD")]
	[FieldOffset(Offset = "0x6C")]
	public LayerMask ground;

	[Token(Token = "0x40018CE")]
	[FieldOffset(Offset = "0x70")]
	public float maxHeight;

	[Token(Token = "0x40018CF")]
	[FieldOffset(Offset = "0x74")]
	public float maxAirSeconds;

	[Token(Token = "0x40018D0")]
	[FieldOffset(Offset = "0x78")]
	public LayerMask walls;

	[Token(Token = "0x40018D1")]
	private static readonly Dictionary<string, MotionGuard> players;

	[Token(Token = "0x40018D2")]
	[FieldOffset(Offset = "0x80")]
	private readonly List<Vector4> path;

	[Token(Token = "0x40018D3")]
	[FieldOffset(Offset = "0x88")]
	private readonly Tally speeding;

	[Token(Token = "0x40018D4")]
	[FieldOffset(Offset = "0x90")]
	private readonly Tally jumping;

	[Token(Token = "0x40018D5")]
	[FieldOffset(Offset = "0x98")]
	private readonly Tally reaching;

	[Token(Token = "0x40018D6")]
	[FieldOffset(Offset = "0xA0")]
	private readonly Tally flying;

	[Token(Token = "0x40018D7")]
	[FieldOffset(Offset = "0xA8")]
	private readonly Tally clipping;

	[Token(Token = "0x40018D8")]
	[FieldOffset(Offset = "0xB0")]
	private string playerId;

	[Token(Token = "0x40018D9")]
	[FieldOffset(Offset = "0xB8")]
	private Vector3 last;

	[Token(Token = "0x40018DA")]
	[FieldOffset(Offset = "0xC4")]
	private float lastTime;

	[Token(Token = "0x40018DB")]
	[FieldOffset(Offset = "0xC8")]
	private Vector3 secondStart;

	[Token(Token = "0x40018DC")]
	[FieldOffset(Offset = "0xD4")]
	private float secondTime;

	[Token(Token = "0x40018DD")]
	[FieldOffset(Offset = "0xD8")]
	private float moved;

	[Token(Token = "0x40018DE")]
	[FieldOffset(Offset = "0xDC")]
	private float airTime;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x600137A")]
	[Address(RVA = "0x1A7D6B8", Offset = "0x1A796B8", Length = "0x64")]
	private static void Clear()
	{
		// not recovered: Unmanaged memory load: [3CD8E70]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Method not found @26BF84C
	}

	[Token(Token = "0x600137B")]
	[Address(RVA = "0x1A7D71C", Offset = "0x1A7971C", Length = "0xF0")]
	internal static Transform Find(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD8E70]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v48 @ X0_v3+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			Transform result;
			if (((Dictionary<System.__Canon, System.__Canon>)obj3).TryGetValue((System.__Canon)(object)_1, out System.__Canon value))
			{
				bool flag = (UnityEngine.Object)(object)value != null;
				bool flag2 = !flag;
				result = null;
				if (!flag2)
				{
					if (value == null)
					{
						goto IL_00b9;
					}
					// not recovered: Unmanaged memory load: [v57 @ stack_-28_v3 (System.__Canon)+20]
					result = (Transform)0;
				}
			}
			else
			{
				result = null;
			}
			return result;
		}
		goto IL_00b9;
		IL_00b9:
		return (Transform)(object)new NullReferenceException();
	}

	[Token(Token = "0x600137C")]
	[Address(RVA = "0x1A7D80C", Offset = "0x1A7980C", Length = "0xD0")]
	private void OnEnable()
	{
		object obj = this + 32;
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj2 = 0;
		if ((UnityEngine.Object)obj == null)
		{
			Transform transform = base.transform;
			tracked = transform;
			// not recovered: Method not found @1833880
		}
		if (playerId != (string)obj2)
		{
			Watch(playerId);
		}
	}

	[Token(Token = "0x600137D")]
	[Address(RVA = "0x1A7D8DC", Offset = "0x1A798DC", Length = "0x120")]
	public void Watch(string _1)
	{
		object obj = this + 32;
		// not recovered: Unmanaged memory load: [3CD8E70]
		object obj2 = 0;
		if ((UnityEngine.Object)obj == null)
		{
			Transform transform = base.transform;
			tracked = transform;
			// not recovered: Method not found @1833880
		}
		Forget();
		object obj3 = this + 176;
		obj3 = _1;
		// not recovered: Method not found @1833880
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v84 @ X0_v12+98]
		object obj5 = 0;
		((Dictionary<System.__Canon, System.__Canon>)obj5)[(System.__Canon)(object)_1] = (System.__Canon)(object)this;
		List<Vector4> list = path;
		// not recovered: Unmanaged memory load: [v100 @ X8_v9 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+1C]
		object obj6 = (nint)0 + (nint)1;
		_ = 0;
		Restart();
	}

	[Token(Token = "0x600137E")]
	[Address(RVA = "0x1A7D9FC", Offset = "0x1A799FC", Length = "0x104")]
	private void Forget()
	{
		// not recovered: Unmanaged memory load: [3CD8E70]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v48 @ X0_v3+98]
		object obj3 = 0;
		if (((Dictionary<System.__Canon, System.__Canon>)obj3).TryGetValue((System.__Canon)(object)playerId, out System.__Canon value) && (UnityEngine.Object)(object)value == this)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v119 @ X8_v12+98]
			object obj5 = 0;
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)obj5).Remove((System.__Canon)(object)playerId);
		}
	}

	[Token(Token = "0x600137F")]
	[Address(RVA = "0x1A7DB48", Offset = "0x1A79B48", Length = "0x4")]
	private void OnDisable()
	{
		Forget();
	}

	[Token(Token = "0x6001380")]
	[Address(RVA = "0x1A7DB00", Offset = "0x1A79B00", Length = "0x48")]
	private void Restart()
	{
		Vector3 position = tracked.position;
		Vector3 vector = default;
		secondStart = vector;
		last = vector;
		float time = Time.time;
		moved = 0f;
		secondTime = time;
		lastTime = time;
	}

	[Token(Token = "0x6001381")]
	[Address(RVA = "0x1A7DB4C", Offset = "0x1A79B4C", Length = "0x390")]
	private void Update()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		float time = Time.time;
		if (playerId == (string)obj)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD88F0]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v291 @ X0_v9+98]
		object obj4 = 0;
		string text = playerId;
		// not recovered: Unmanaged memory load: [v155 @ X8_v7+8]
		bool flag = text == (string)0;
		bool flag2 = !flag;
		object obj5 = !flag2;
		if (obj5 != null)
		{
			return;
		}
		float num = time - lastTime;
		// not recovered: Unmanaged memory load: [A1DDC8]
		if (num < 0f)
		{
			return;
		}
		Tally tally;
		float time3;
		int num8;
		if ((object)tracked != null)
		{
			Vector3 position = tracked.position;
			List<Vector4> list = path;
			if (path != null)
			{
				// not recovered: Unmanaged memory load: [v359 @ X20_v7 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
				if ((nint)0 == 60)
				{
					path.RemoveAt(0);
					list = path;
					float time2 = Time.time;
					bool flag3 = path == null;
					object obj6 = !flag3;
					if (obj6 == null)
					{
						goto IL_0540;
					}
				}
				else
				{
					float time2 = Time.time;
				}
				// not recovered: Unmanaged memory load: [v359 @ X20_v7 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+10]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v359 @ X20_v7 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+1C]
				object obj8 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v359 @ X20_v7 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+10]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v359 @ X20_v7 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
					nint num2 = 0;
					// not recovered: Unmanaged memory load: [v355 @ X8_v12+18]
					bool flag4 = num2 < 0;
					object obj9 = !flag4;
					if (obj9 == null)
					{
						// not recovered: Unmanaged memory load: [v359 @ X20_v7 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
						object obj10 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v359 @ X20_v7 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
						nint num3 = 0;
						// not recovered: Unmanaged memory load: [v355 @ X8_v12+18]
						bool flag5 = num3 < 0;
						object obj11 = !flag5;
						if (obj11 != null)
						{
							goto IL_054e;
						}
						// not recovered: Unmanaged memory load: [v359 @ X20_v7 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+10]
						nint num4 = 0;
						// not recovered: Unmanaged memory load: [v359 @ X20_v7 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
						object obj12 = num4 + 0;
						// not recovered: Unmanaged memory load: [A1DDC8]
						int num10 = 0;
					}
					else
					{
						List<Vector4> list2 = list;
						// not recovered: Unmanaged memory load: [A1DDC8]
						list2.AddWithResize((Vector4)0);
					}
					// not recovered: Unmanaged memory load: [A1DDC8]
					object obj13 = 0 - last;
					// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.MotionGuard)+BC]
					object obj15 = default;
					object obj14 = obj15 - 0;
					// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.MotionGuard)+C0]
					object obj17 = default;
					object obj16 = obj17 - 0;
					object obj18 = obj13 * obj13;
					object obj19 = obj14 * obj14;
					object obj20 = obj18 + obj19;
					object obj21 = obj16 * obj16;
					object obj22 = obj21 + obj20;
					float num5 = num * maxSpeed;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					float num6 = maxJump + num5;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj22) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num6))
					{
						// not recovered: Unmanaged memory load: [A1DDC8]
						bool flag6 = IsRespawn((Vector3)0);
						bool flag7 = !flag6;
						object obj23 = !flag7;
						if (obj23 == null)
						{
							tally = jumping;
							time3 = Time.time;
							if (jumping == null)
							{
								goto IL_0540;
							}
							float num7 = time3 - tally.last;
							if (!((double)num7 < 0.5))
							{
								num8 = tally.hits;
								if (tally.hits != 0)
								{
									float num9 = time3 - tally.first;
									if (!(num9 > jumpSeconds))
									{
										goto IL_05a0;
									}
								}
								tally.first = time3;
								num8 = 0;
								goto IL_05a0;
							}
						}
						goto IL_04bb;
					}
					// not recovered: Unmanaged memory load: [A1DDC8]
					CheckWalls((Vector3)0);
					// not recovered: Unmanaged memory load: [A1DDC8]
					CheckAir((Vector3)0, num);
					CheckReach();
					// not recovered: Unmanaged memory load: [A1DDC8]
					CheckSpeed((Vector3)0);
					// not recovered: Unmanaged memory load: [A1DDC8]
					last = (Vector3)0;
					float time4 = Time.time;
					lastTime = time4;
					return;
				}
			}
		}
		goto IL_0540;
		IL_054e:
		throw new IndexOutOfRangeException();
		IL_05a0:
		object obj24 = num8 + 1;
		tally.last = time3;
		int hits = (((nint)obj24 < jumpsToReport) ? (num8 + 1) : 0);
		tally.hits = hits;
		if ((nint)obj24 >= jumpsToReport)
		{
			// not recovered: Unmanaged memory load: [3CD8E90]
			object _ = 0;
			Report((string)_);
		}
		goto IL_04bb;
		IL_0540:
		NullReferenceException ex = new NullReferenceException();
		goto IL_054e;
		IL_04bb:
		Restart();
	}

	[Token(Token = "0x6001382")]
	[Address(RVA = "0x1A7DEDC", Offset = "0x1A79EDC", Length = "0x188")]
	private bool IsRespawn(Vector3 _1)
	{
		Transform[] array = respawns;
		object obj5;
		if (respawns != null)
		{
			bool flag = array.Length < 0;
			bool flag2 = array.Length == 0;
			object obj = array.Length ^ array.Length;
			object obj2 = array.Length & obj;
			bool flag3 = (nint)obj2 < 0;
			bool flag4 = flag == flag3;
			object obj3 = !flag2;
			object obj4 = flag4 & obj3;
			bool flag5 = array.Length < 1;
			obj5 = obj4;
			if (flag5)
			{
				goto IL_032f;
			}
			object obj6 = array.Length & 0xFFFFFFFFL;
			object obj7 = respawns + 32;
			object obj9 = default;
			object obj8 = obj9;
			float num2 = default;
			float num = num2;
			Vector3 vector = _1;
			object obj10 = 0;
			object obj11 = 0;
			object obj12 = obj4;
			while (true)
			{
				bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
				object obj13 = !flag6;
				if (obj13 == null)
				{
					bool flag7 = obj11 == null;
					object obj14 = !flag7;
					if (obj14 == null)
					{
						obj11 = 1;
					}
					// not recovered: Unmanaged memory load: [v120 @ X27_v4+v122 @ X24_v5*8]
					bool flag8 = (UnityEngine.Object)0 != null;
					bool flag9 = !flag8;
					object obj15 = obj8;
					float num3 = num;
					Vector3 vector2 = vector;
					if (!flag9)
					{
						// not recovered: Unmanaged memory load: [v120 @ X27_v4+v122 @ X24_v5*8]
						if ((nint)0 == 0)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v120 @ X27_v4+v122 @ X24_v5*8]
						Vector3 position = ((Transform)0).position;
						object obj16 = vector - _1;
						float num4 = num - num2;
						obj15 = obj8 - obj9;
						object obj17 = obj16 * obj16;
						float num5 = num4 * num4;
						float num6 = (float)obj17 + num5;
						object obj18 = obj15 * obj15;
						vector2 = (Vector3)(obj18 + num6);
						num3 = respawnRadius;
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						bool flag10 = vector2 < (object)respawnRadius;
						object obj19 = !flag10;
						float num7 = (float)vector2 - respawnRadius;
						bool flag11 = num7 == 0f;
						object obj20 = ~obj19;
						object obj21 = obj20 | flag11;
						obj5 = obj12;
						if (obj21 != null)
						{
							goto IL_032f;
						}
					}
					obj6 = array.Length;
					obj10++;
					object obj22 = obj10 - array.Length;
					bool flag12 = (nint)obj22 < 0;
					object obj23 = obj10 ^ array.Length;
					object obj24 = obj10 ^ obj22;
					object obj25 = obj23 & obj24;
					bool flag13 = (nint)obj25 < 0;
					bool flag14 = flag12 == flag13;
					object obj26 = !flag14;
					bool flag15 = (nint)obj10 < array.Length;
					obj5 = obj26;
					obj8 = obj15;
					num = num3;
					vector = vector2;
					obj12 = obj26;
					if (flag15)
					{
						continue;
					}
					goto IL_032f;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				break;
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		return (byte)(int)ex2 != 0;
		IL_032f:
		return (byte)(obj5 & 1) != 0;
	}

	[Token(Token = "0x6001383")]
	[Address(RVA = "0x1A7E59C", Offset = "0x1A7A59C", Length = "0x214")]
	private void CheckSpeed(Vector3 _1)
	{
		object obj = _1 - last;
		// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.MotionGuard)+BC]
		object obj3 = default;
		object obj2 = obj3 - 0;
		// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.MotionGuard)+C0]
		object obj5 = default;
		object obj4 = obj5 - 0;
		object obj6 = obj * obj;
		object obj7 = obj2 * obj2;
		object obj8 = obj6 + obj7;
		object obj9 = obj4 * obj4;
		object obj10 = obj9 + obj8;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		float num = moved + (float)obj10;
		moved = num;
		float time = Time.time;
		float num2 = time - secondTime;
		if ((double)num2 < 1.0)
		{
			return;
		}
		object obj11 = _1 - secondStart;
		// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.MotionGuard)+CC]
		object obj12 = obj3 - 0;
		// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.MotionGuard)+D0]
		object obj13 = obj5 - 0;
		secondStart = _1;
		object obj14 = obj11 * obj11;
		object obj15 = obj12 * obj12;
		object obj16 = obj13 * obj13;
		object obj17 = obj14 + obj15;
		double num3 = (double)obj16 + (double)obj17;
		moved = 0f;
		double num4 = (double)moved / 1.5;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		double num5 = num3 - num4;
		bool flag = num5 < 0.0;
		bool flag2 = num5 == 0.0;
		object obj18 = num3 ^ num4;
		object obj19 = num3 ^ num5;
		object obj20 = obj18 & obj19;
		bool flag3 = (nint)obj20 < 0;
		bool flag4 = flag == flag3;
		object obj21 = !flag2;
		object obj22 = flag4 & obj21;
		object obj23 = ~obj22;
		double num6 = ((obj23 != null) ? num4 : num3);
		float time2 = Time.time;
		double num7 = num6 / (double)num2;
		secondTime = time2;
		if (!(num7 > (double)maxSpeed))
		{
			return;
		}
		Tally tally = speeding;
		float time3 = Time.time;
		float num8 = time3 - tally.last;
		if (num8 < 0f)
		{
			return;
		}
		int num9 = tally.hits;
		if (tally.hits != 0)
		{
			float num10 = time3 - tally.first;
			if (!(num10 > hitSeconds))
			{
				goto IL_03ae;
			}
		}
		tally.first = time3;
		num9 = 0;
		goto IL_03ae;
		IL_03ae:
		object obj24 = num9 + 1;
		tally.last = time3;
		int hits = (((nint)obj24 < hitsToReport) ? (num9 + 1) : 0);
		tally.hits = hits;
		if ((nint)obj24 >= hitsToReport)
		{
			// not recovered: Unmanaged memory load: [3CD8EB8]
			object _2 = 0;
			Report((string)_2);
		}
	}

	[Token(Token = "0x6001384")]
	[Address(RVA = "0x1A7E474", Offset = "0x1A7A474", Length = "0x128")]
	private void CheckReach()
	{
		bool flag = maxReach < 0f;
		object obj = !flag;
		bool flag2 = maxReach == 0f;
		object obj2 = ~obj;
		object obj3 = obj2 | flag2;
		if (obj3 != null)
		{
			return;
		}
		bool flag3 = head == null;
		bool flag4 = !flag3;
		object obj4 = !flag4;
		if (obj4 != null)
		{
			return;
		}
		bool flag5 = IsLong(leftHand);
		bool flag6 = !flag5;
		object obj5 = !flag6;
		if (obj5 == null && !IsLong(rightHand))
		{
			return;
		}
		Tally tally = reaching;
		float time = Time.time;
		float num = time - tally.last;
		if ((double)num < 1.0)
		{
			return;
		}
		if (tally.hits != 0)
		{
			float num2 = time - tally.first;
			if (!((double)num2 > 30.0))
			{
				object obj6 = tally.hits + 1;
				tally.last = time;
				object obj7 = obj6 - 4;
				bool flag7 = (nint)obj7 < 0;
				bool flag8 = obj7 == null;
				object obj8 = obj6 ^ 4;
				object obj9 = obj6 ^ obj7;
				object obj10 = obj8 & obj9;
				bool flag9 = (nint)obj10 < 0;
				bool flag10 = flag7 == flag9;
				object obj11 = !flag8;
				object obj12 = flag10 & obj11;
				object obj13 = ~obj12;
				int hits = ((obj13 != null) ? (tally.hits + 1) : 0);
				tally.hits = hits;
				if ((nint)obj6 >= 5)
				{
					// not recovered: Unmanaged memory load: [3CD8EB0]
					object _ = 0;
					Report((string)_);
				}
				return;
			}
		}
		tally.first = time;
		tally.last = time;
		tally.hits = 1;
	}

	[Token(Token = "0x6001385")]
	[Address(RVA = "0x1A7E7B0", Offset = "0x1A7A7B0", Length = "0x134")]
	private bool IsLong(Transform _1)
	{
		if (_1 != null)
		{
			if ((object)head != null)
			{
				Vector3 position = head.position;
				if ((object)_1 != null)
				{
					Vector3 position2 = _1.position;
					object obj2 = default;
					object obj = obj2 - obj2;
					object obj4 = default;
					object obj3 = obj4 - obj4;
					object obj6 = default;
					object obj5 = obj6 - obj6;
					object obj7 = obj * obj;
					object obj8 = obj3 * obj3;
					object obj9 = obj7 + obj8;
					object obj10 = obj5 * obj5;
					object obj11 = obj10 + obj9;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					float num = (float)obj11 - maxReach;
					bool flag = num < 0f;
					bool flag2 = num == 0f;
					object obj12 = obj11 ^ maxReach;
					object obj13 = obj11 ^ num;
					object obj14 = obj12 & obj13;
					bool flag3 = (nint)obj14 < 0;
					bool flag4 = flag == flag3;
					object obj15 = !flag2;
					return (byte)((flag4 & obj15) ? 1 : 0) != 0;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	[Token(Token = "0x6001386")]
	[Address(RVA = "0x1A7E2C0", Offset = "0x1A7A2C0", Length = "0x1B4")]
	private void CheckAir(Vector3 _1, float _2)
	{
		if (ground == (LayerMask)(object)0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.MotionGuard)+BC]
		object obj2 = default;
		object obj = obj2 - 0;
		float num = (float)obj / _2;
		if (!((double)num < -1.0))
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v212 @ X8_v7+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v192 @ X8_v8+24]
			if (!Physics.Raycast(_1, (Vector3)0, maxHeight, (int)ground, QueryTriggerInteraction.Ignore))
			{
				float num2 = airTime + _2;
				bool flag = num2 < maxAirSeconds;
				airTime = num2;
				if (flag)
				{
					return;
				}
				Tally tally = flying;
				airTime = 0f;
				float time = Time.time;
				float num3 = time - tally.last;
				if (num3 < 0f)
				{
					return;
				}
				if (tally.hits != 0)
				{
					float num4 = time - tally.first;
					if (!(num4 > 1.1230249E+09f))
					{
						object obj6 = tally.hits + 1;
						tally.last = time;
						object obj7 = obj6 - 1;
						bool flag2 = (nint)obj7 < 0;
						bool flag3 = obj7 == null;
						object obj8 = obj6 ^ 1;
						object obj9 = obj6 ^ obj7;
						object obj10 = obj8 & obj9;
						bool flag4 = (nint)obj10 < 0;
						bool flag5 = flag2 == flag4;
						object obj11 = !flag3;
						object obj12 = flag5 & obj11;
						object obj13 = ~obj12;
						int hits = ((obj13 != null) ? (tally.hits + 1) : 0);
						tally.hits = hits;
						if ((nint)obj6 >= 2)
						{
							// not recovered: Unmanaged memory load: [3CD8EA8]
							object _3 = 0;
							Report((string)_3);
						}
						return;
					}
				}
				tally.first = time;
				tally.last = time;
				tally.hits = 1;
				return;
			}
		}
		airTime = 0f;
	}

	[Token(Token = "0x6001387")]
	[Address(RVA = "0x1A7E16C", Offset = "0x1A7A16C", Length = "0x154")]
	private void CheckWalls(Vector3 _1)
	{
		if (walls == (LayerMask)(object)0 || !Physics.Linecast(last, _1, (int)walls, QueryTriggerInteraction.Ignore))
		{
			return;
		}
		Tally tally = clipping;
		float time = Time.time;
		float num = time - tally.last;
		if ((double)num < 1.0)
		{
			return;
		}
		if (tally.hits != 0)
		{
			float num2 = time - tally.first;
			if (!(num2 > 1.1146363E+09f))
			{
				object obj = tally.hits + 1;
				tally.last = time;
				object obj2 = obj - 3;
				bool flag = (nint)obj2 < 0;
				bool flag2 = obj2 == null;
				object obj3 = obj ^ 3;
				object obj4 = obj ^ obj2;
				object obj5 = obj3 & obj4;
				bool flag3 = (nint)obj5 < 0;
				bool flag4 = flag == flag3;
				object obj6 = !flag2;
				object obj7 = flag4 & obj6;
				object obj8 = ~obj7;
				int hits = ((obj8 != null) ? (tally.hits + 1) : 0);
				tally.hits = hits;
				if ((nint)obj >= 4)
				{
					// not recovered: Unmanaged memory load: [3CD8EA0]
					object _2 = 0;
					Report((string)_2);
				}
				return;
			}
		}
		tally.first = time;
		tally.last = time;
		tally.hits = 1;
	}

	[Token(Token = "0x6001388")]
	[Address(RVA = "0x1A7E0BC", Offset = "0x1A7A0BC", Length = "0xB0")]
	private void Report(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD8E98]
		object value = 0;
		if (!playerId.StartsWith((string)value))
		{
			float[] clip = GetClip();
			Guard.Report(playerId, _1, clip);
		}
	}

	[Token(Token = "0x6001389")]
	[Address(RVA = "0x1A7E8E4", Offset = "0x1A7A8E4", Length = "0x1C4")]
	private float[] GetClip()
	{
		List<Vector4> list = path;
		bool flag = path == null;
		float[] array = (float[])66646016;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD47E0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v47 @ X8_v3 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
			object obj2 = (nint)0 << 2;
			// not recovered: Unknown call target operand: "SzArrayNew"
			bool flag2 = path == null;
			array = (float[])66646016;
			if (!flag2)
			{
				object obj3 = 3;
				object obj4 = 0;
				int num = 0;
				List<Vector4> list2 = path;
				float[] array2 = default;
				float _ = default;
				float _2 = default;
				float _3 = default;
				object obj16 = default;
				while (true)
				{
					int num2 = num;
					// not recovered: Unmanaged memory load: [v208 @ X8_v8 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
					bool flag3 = (nint)num2 >= (nint)0;
					array = array2;
					if (!flag3)
					{
						Vector4 vector = list2[num];
						bool flag4 = obj4 == null;
						object obj5 = !flag4;
						if (obj5 == null)
						{
							obj4 = 1;
						}
						float num3 = Round(_);
						bool flag5 = array2 == null;
						array = array2;
						if (flag5)
						{
							break;
						}
						object obj6 = obj3 - 3;
						bool flag6 = (nint)obj6 < array2.Length;
						object obj7 = !flag6;
						if (obj7 == null)
						{
							object obj8 = (object)array2 + obj6;
							bool flag7 = path == null;
							array = array2;
							if (flag7)
							{
								break;
							}
							Vector4 vector2 = path[num];
							object obj9 = obj3 - 2;
							bool flag8 = (nint)obj9 < array2.Length;
							object obj10 = !flag8;
							if (obj10 == null)
							{
								float num4 = Round(_2);
								object obj11 = (object)array2 + obj9;
								bool flag9 = path == null;
								array = array2;
								if (flag9)
								{
									break;
								}
								Vector4 vector3 = path[num];
								object obj12 = obj3 - 1;
								bool flag10 = (nint)obj12 < array2.Length;
								object obj13 = !flag10;
								if (obj13 == null)
								{
									float num5 = Round(_3);
									object obj14 = (object)array2 + obj12;
									bool flag11 = path == null;
									array = array2;
									if (flag11)
									{
										break;
									}
									Vector4 vector4 = path[num];
									bool flag12 = path == null;
									array = array2;
									if (flag12)
									{
										break;
									}
									Vector4 vector5 = path[0];
									bool flag13 = (nint)obj3 < array2.Length;
									object obj15 = !flag13;
									if (obj15 == null)
									{
										float _4 = (float)obj16 - (float)obj16;
										_ = Round(_4);
										object obj17 = (object)array2 + obj3;
										num++;
										obj3 += 4;
										list2 = path;
										bool flag14 = path == null;
										object obj18 = !flag14;
										array = array2;
										if (obj18 == null)
										{
											break;
										}
										continue;
									}
								}
							}
						}
						return (float[])(object)new IndexOutOfRangeException();
					}
					return array;
				}
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x600138A")]
	[Address(RVA = "0x1A7EAA8", Offset = "0x1A7AAA8", Length = "0xA8")]
	private static float Round(float _1)
	{
		float num = _1 * 1.1204035E+09f;
		// not recovered: Method not found @3AE3D50
		double num2;
		float num3;
		float num4 = default;
		if (num < 0f)
		{
			if ((double)num == -0.5)
			{
				num2 = -1.0;
				num3 = num4;
				goto IL_010f;
			}
			num3 = num + -0.5f;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
		}
		else
		{
			if ((double)num == 0.5)
			{
				num2 = 1.0;
				num3 = num4;
				goto IL_010f;
			}
			num3 = num + 0.5f;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		}
		goto IL_0159;
		IL_010f:
		double num5 = (double)num3 + num2;
		object obj = num3 & 1;
		bool flag = obj == null;
		object obj2 = !flag;
		if (obj2 != null)
		{
			num3 = (float)num5;
		}
		goto IL_0159;
		IL_0159:
		return num3 / 1.1204035E+09f;
	}

	[Token(Token = "0x600138B")]
	[Address(RVA = "0x1A7EB50", Offset = "0x1A7AB50", Length = "0x21C")]
	public MotionGuard()
	{
		// not recovered: Unmanaged memory load: [3CD4D18]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD61C8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD8EC8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj4 = 0;
		maxSpeed = 15f;
		// not recovered: Unmanaged memory load: [A1CE20]
		hitSeconds = 0f;
		jumpsToReport = 3;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj5 = this + 64;
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
		respawnRadius = 3f;
		LayerMask layerMask = 0;
		ground = layerMask;
		maxHeight = 0f;
		walls = 0;
		List<Vector4> list = new List<Vector4>();
		object obj7 = this + 128;
		obj7 = list;
		// not recovered: Method not found @1833880
		object obj8 = new object();
		_ = 4286578687L;
		object obj9 = this + 136;
		obj9 = obj8;
		// not recovered: Method not found @1833880
		object obj10 = new object();
		_ = 4286578687L;
		object obj11 = this + 144;
		obj11 = obj10;
		// not recovered: Method not found @1833880
		object obj12 = new object();
		_ = 4286578687L;
		object obj13 = this + 152;
		obj13 = obj12;
		// not recovered: Method not found @1833880
		object obj14 = new object();
		_ = 4286578687L;
		object obj15 = this + 160;
		obj15 = obj14;
		// not recovered: Method not found @1833880
		object obj16 = new object();
		_ = 4286578687L;
		object obj17 = this + 168;
		obj17 = obj16;
		// not recovered: Method not found @1833880
		object obj18 = this + 176;
		obj18 = obj4;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Token(Token = "0x600138C")]
	[Address(RVA = "0x1A7ED7C", Offset = "0x1A7AD7C", Length = "0x98")]
	static MotionGuard()
	{
		// not recovered: Unmanaged memory load: [3CD8ED0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8E70]
		object obj2 = 0;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v53 @ X8_v3+98]
		object obj4 = 0;
		obj4 = dictionary;
		object obj5 = obj2;
		// not recovered: Method not found @1833880
	}
}
