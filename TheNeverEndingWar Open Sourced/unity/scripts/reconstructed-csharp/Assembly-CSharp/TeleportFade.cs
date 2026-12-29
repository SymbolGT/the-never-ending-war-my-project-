using System;
using System.Collections;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x200013B")]
public static class TeleportFade
{
	[Token(Token = "0x200013D")]
	public class _0024SB
	{
	}

	[Token(Token = "0x4000A92")]
	private static bool _0024blHoAi;

	[Token(Token = "0x4000A93")]
	private static float _0024Zybrvz;

	[Token(Token = "0x4000A94")]
	private static GameObject _0024UxWygq;

	[Token(Token = "0x4000A95")]
	private static Material _0024zbRmXe;

	[Token(Token = "0x1700011B")]
	public static bool _0024ZMneaX
	{
		[Token(Token = "0x600089C")]
		[Address(RVA = "0x1B09978", Offset = "0x1B05978", Length = "0x70")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDB6B8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			object obj3 = 0;
			if (obj3 != null)
			{
				float time = Time.time;
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v42 @ X8_v7+98]
				object obj5 = 0;
				float num = time;
				// not recovered: Unmanaged memory load: [v43 @ X8_v8+4]
				float num2 = num - 0f;
				return num2 < 0f;
			}
			return false;
		}
		[Token(Token = "0x600089D")]
		[Address(RVA = "0x1B099E8", Offset = "0x1B059E8", Length = "0x50")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CDB6B8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x600089E")]
	[Address(RVA = "0x1B09A38", Offset = "0x1B05A38", Length = "0x9C")]
	private static void ResetState()
	{
		// not recovered: Unmanaged memory load: [3CDB6B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v45 @ X8_v5+98]
		object obj3 = 0;
		obj3 = 0;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v48 @ X8_v7+98]
		object obj5 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v48 @ X8_v7+98]
		object obj6 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		object obj7 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v9+98]
		object obj8 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v53 @ X8_v9+98]
		object obj9 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600089F")]
	[Address(RVA = "0x1B09AD4", Offset = "0x1B05AD4", Length = "0x15C")]
	public static bool _0024guBqTB(Player _1, Collider _2, float _3)
	{
		if ((bool)_1 && (bool)_2)
		{
			if ((object)_1 != null && (object)_1.headCollider != null)
			{
				float radius = _1.headCollider.radius;
				Transform transform = _1.headCollider.transform;
				if ((object)transform != null)
				{
					Vector3 lossyScale = transform.lossyScale;
					Transform transform2 = _1.headCollider.transform;
					if ((object)transform2 != null)
					{
						float num = radius * radius;
						Vector3 position = transform2.position;
						float _4 = num + _3;
						bool flag = _0024tMAzhJ(_2, (Vector3)radius, _4);
						bool flag2 = !flag;
						object obj = !flag2;
						if (obj != null)
						{
							goto IL_020b;
						}
						if ((object)_1.leftHandFollower != null)
						{
							Vector3 position2 = _1.leftHandFollower.position;
							float _5 = _1.minimumRaycastDistance + _3;
							if (_0024tMAzhJ(_2, (Vector3)radius, _5))
							{
								goto IL_020b;
							}
							if ((object)_1.rightHandFollower != null)
							{
								Vector3 position3 = _1.rightHandFollower.position;
								return _0024tMAzhJ(_2, (Vector3)radius, _5);
							}
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
		IL_020b:
		return true;
	}

	[Token(Token = "0x60008A0")]
	[Address(RVA = "0x1B09C30", Offset = "0x1B05C30", Length = "0x68")]
	private static bool _0024tMAzhJ(Collider _1, Vector3 _2, float _3)
	{
		if ((object)_1 != null)
		{
			Vector3 vector = _1.ClosestPoint(_2);
			object obj = _2 - _2;
			object obj3 = default;
			object obj2 = obj3 - obj3;
			object obj5 = default;
			object obj4 = obj5 - obj5;
			object obj6 = obj * obj;
			object obj7 = obj2 * obj2;
			object obj8 = obj6 + obj7;
			object obj9 = obj4 * obj4;
			object obj10 = obj9 + obj8;
			float num = _3 * _3;
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num);
			object obj11 = !flag;
			float num2 = (float)obj10 - num;
			bool flag2 = num2 == 0f;
			object obj12 = ~obj11;
			return (byte)((obj12 | flag2) ? 1 : 0) != 0;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[IteratorStateMachine(typeof(_0024SB))]
	[Token(Token = "0x60008A1")]
	[Address(RVA = "0x1B09C98", Offset = "0x1B05C98", Length = "0xAC")]
	public static IEnumerator _0024XAUKMp(Material _1, float _2, float _3, float _4, Action _5)
	{
		// not recovered: Unmanaged memory load: [3CDB6C0]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 48;
		obj3 = _1;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 56;
		obj4 = _5;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x60008A2")]
	[Address(RVA = "0x1B09D6C", Offset = "0x1B05D6C", Length = "0x1E4")]
	public static void _0024etepaz()
	{
		// not recovered: Unmanaged memory load: [3CDB6C8]
		object obj = 0;
		// not recovered: Method not found @1F3AAEC
		object obj2 = default;
		if (obj2 == null)
		{
			goto IL_03f6;
		}
		// not recovered: Unmanaged memory load: [v51 @ X0_v5+18]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v51 @ X0_v5+18]
		if ((nint)0 < (nint)1)
		{
			goto IL_00f5;
		}
		object obj4 = obj2 + 32;
		object obj5 = 0;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
			object obj6 = !flag;
			if (obj6 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v73 @ X21_v11+v198 @ X20_v19*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v73 @ X21_v11+v198 @ X20_v19*8]
				((DayNightAtmosphere)0)._0024TuhcKq();
				// not recovered: Unmanaged memory load: [v51 @ X0_v5+18]
				obj3 = 0;
				obj5++;
				object obj7 = obj5;
				// not recovered: Unmanaged memory load: [v51 @ X0_v5+18]
				if ((nint)obj7 < 0)
				{
					continue;
				}
				goto IL_00f5;
			}
			goto IL_03f6;
		}
		goto IL_0404;
		IL_00f5:
		// not recovered: Unmanaged memory load: [3CDB6D0]
		object obj8 = 0;
		// not recovered: Method not found @1F3AAEC
		object obj9 = default;
		if (obj9 == null)
		{
			goto IL_03f6;
		}
		// not recovered: Unmanaged memory load: [v171 @ X0_v12+18]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v171 @ X0_v12+18]
		if ((nint)0 < (nint)1)
		{
			goto IL_01f5;
		}
		object obj11 = obj9 + 32;
		object obj12 = 0;
		while (true)
		{
			bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10);
			object obj13 = !flag2;
			if (obj13 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v75 @ X21_v10+v200 @ X20_v16*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v75 @ X21_v10+v200 @ X20_v16*8]
				((PersonalLight)0)._0024gzKoHw();
				// not recovered: Unmanaged memory load: [v171 @ X0_v12+18]
				obj10 = 0;
				obj12++;
				object obj14 = obj12;
				// not recovered: Unmanaged memory load: [v171 @ X0_v12+18]
				if ((nint)obj14 < 0)
				{
					continue;
				}
				goto IL_01f5;
			}
			goto IL_03f6;
		}
		goto IL_0404;
		IL_03f6:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0404;
		IL_0404:
		throw new IndexOutOfRangeException();
		IL_01f5:
		// not recovered: Unmanaged memory load: [3CDB6D8]
		object obj15 = 0;
		// not recovered: Method not found @1F3AAEC
		object obj16 = default;
		if (obj16 == null)
		{
			goto IL_03f6;
		}
		// not recovered: Unmanaged memory load: [v173 @ X0_v15+18]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [v173 @ X0_v15+18]
		if ((nint)0 < (nint)1)
		{
			goto IL_02f5;
		}
		object obj18 = obj16 + 32;
		object obj19 = 0;
		while (true)
		{
			bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17);
			object obj20 = !flag3;
			if (obj20 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v77 @ X21_v9+v202 @ X20_v13*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v77 @ X21_v9+v202 @ X20_v13*8]
				((WindAmbience)0)._0024yfyhXf();
				// not recovered: Unmanaged memory load: [v173 @ X0_v15+18]
				obj17 = 0;
				obj19++;
				object obj21 = obj19;
				// not recovered: Unmanaged memory load: [v173 @ X0_v15+18]
				if ((nint)obj21 < 0)
				{
					continue;
				}
				goto IL_02f5;
			}
			goto IL_03f6;
		}
		goto IL_0404;
		IL_02f5:
		// not recovered: Unmanaged memory load: [3CDB6E0]
		object obj22 = 0;
		// not recovered: Method not found @1F3AAEC
		object obj23 = default;
		if (obj23 == null)
		{
			goto IL_03f6;
		}
		// not recovered: Unmanaged memory load: [v175 @ X0_v18+18]
		object obj24 = 0;
		// not recovered: Unmanaged memory load: [v175 @ X0_v18+18]
		if ((nint)0 < (nint)1)
		{
			return;
		}
		object obj25 = obj23 + 32;
		object obj26 = 0;
		while (true)
		{
			bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj26) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj24);
			object obj27 = !flag4;
			if (obj27 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v79 @ X21_v8+v204 @ X20_v10*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v79 @ X21_v8+v204 @ X20_v10*8]
				((ZoneMusic)0)._0024CLBzCD();
				// not recovered: Unmanaged memory load: [v175 @ X0_v18+18]
				obj24 = 0;
				obj26++;
				object obj28 = obj26;
				// not recovered: Unmanaged memory load: [v175 @ X0_v18+18]
				if ((nint)obj28 >= 0)
				{
					return;
				}
				continue;
			}
			goto IL_03f6;
		}
		goto IL_0404;
	}

	[Token(Token = "0x60008A3")]
	[Address(RVA = "0x1B09F50", Offset = "0x1B05F50", Length = "0x1D4")]
	public static void _0024TMDkee(Player _1, Vector3 _2, float _3)
	{
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v67 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v100 @ X8_v16+98]
			object obj5 = 0;
			((Vehicles)obj5)._0024YoYunR(false);
		}
		Transform transform = _1.headCollider.transform;
		Vector3 eulerAngles = transform.eulerAngles;
		object obj6 = default;
		float num = _3 - (float)obj6;
		float num2 = num / 1.13587E+09f;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		float num3 = num2 * 1.13587E+09f;
		float num4 = num - num3;
		bool flag = num4 < 0f;
		float num5 = 0f;
		if (!flag)
		{
			bool flag2 = num4 > 1.13587E+09f;
			float num6 = 1.13587E+09f;
			if (!flag2)
			{
				bool flag3 = !(num4 > 1.1274813E+09f);
				num6 = num4;
				num5 = num4;
				if (flag3)
				{
					goto IL_01d0;
				}
			}
			num5 = num6 + 3.2833536E+09f;
		}
		goto IL_01d0;
		IL_01d0:
		_1._0024twLbfk(num5);
		Transform transform2 = _1.headCollider.transform;
		Vector3 position = transform2.position;
		Transform transform3 = _1.transform;
		Vector3 position2 = transform3.position;
		Vector3 _4 = _2 - num5;
		_1._0024YsWynl(_4);
	}

	[Token(Token = "0x60008A4")]
	[Address(RVA = "0x1B0A124", Offset = "0x1B06124", Length = "0x2B8")]
	private static void _0024QfFnvh(Material _1)
	{
		// not recovered: Unmanaged memory load: [3CDB6B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v43 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v45 @ X8_v4+8]
		bool flag = (UnityEngine.Object)0;
		bool flag2 = !flag;
		object obj4 = !flag2;
		if (obj4 == null && (bool)_1)
		{
			Camera main = Camera.main;
			if ((bool)main)
			{
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
				object obj5 = obj;
				// not recovered: Unmanaged memory load: [v136 @ X8_v5+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v136 @ X8_v5+98]
				object obj7 = (nint)0 + (nint)8;
				// not recovered: Method not found @1833880
				object obj8 = obj;
				// not recovered: Unmanaged memory load: [v142 @ X8_v7+98]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [3CD48E0]
				object obj10 = 0;
				// not recovered: Method not found @1E8AD04
				UnityEngine.Object obj11 = default;
				UnityEngine.Object.DestroyImmediate(obj11);
				object obj12 = obj;
				// not recovered: Unmanaged memory load: [v196 @ X8_v12+98]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [3CDB6E8]
				object name = 0;
				// not recovered: Unmanaged memory load: [v187 @ X8_v13+8]
				((UnityEngine.Object)0).name = (string)name;
				object obj14 = obj;
				// not recovered: Unmanaged memory load: [v199 @ X8_v16+98]
				object obj15 = 0;
				// not recovered: Unmanaged memory load: [v188 @ X8_v17+8]
				Transform transform = ((GameObject)0).transform;
				Camera main2 = Camera.main;
				Transform transform2 = main2.transform;
				transform.SetParent(transform2, worldPositionStays: false);
				object obj16 = obj;
				// not recovered: Unmanaged memory load: [v203 @ X8_v18+98]
				object obj17 = 0;
				// not recovered: Unmanaged memory load: [v189 @ X8_v19+8]
				Transform transform3 = ((GameObject)0).transform;
				transform3.localPosition = (Vector3)0;
				object obj18 = obj;
				// not recovered: Unmanaged memory load: [v205 @ X8_v21+98]
				object obj19 = 0;
				// not recovered: Unmanaged memory load: [v190 @ X8_v22+8]
				Transform transform4 = ((GameObject)0).transform;
				// not recovered: Unmanaged memory load: [A1D90C]
				transform4.localScale = (Vector3)0;
				object obj20 = obj;
				// not recovered: Unmanaged memory load: [v207 @ X8_v24+98]
				object obj21 = 0;
				// not recovered: Unmanaged memory load: [3CD48E8]
				object obj22 = 0;
				// not recovered: Method not found @1E8AD04
				// not recovered: Unmanaged memory load: [3CD4810]
				object obj23 = 0;
				Material material = new Material(_1);
				object obj24 = obj;
				// not recovered: Unmanaged memory load: [v218 @ X8_v31+98]
				object obj25 = 0;
				// not recovered: Unmanaged memory load: [v218 @ X8_v31+98]
				object obj26 = (nint)0 + (nint)16;
				// not recovered: Method not found @1833880
				object obj27 = obj;
				// not recovered: Unmanaged memory load: [v220 @ X8_v33+98]
				object obj28 = 0;
				// not recovered: Unmanaged memory load: [v118 @ X8_v34+10]
				Renderer renderer = default;
				renderer.sharedMaterial = (Material)0;
				renderer.shadowCastingMode = ShadowCastingMode.Off;
				renderer.receiveShadows = false;
				_0024EUDAfR(0f);
			}
		}
	}

	[Token(Token = "0x60008A5")]
	[Address(RVA = "0x1B0A3DC", Offset = "0x1B063DC", Length = "0x130")]
	private static void _0024EUDAfR(float _1)
	{
		// not recovered: Unmanaged memory load: [3CDB6B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v45 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v47 @ X8_v4+10]
		if (!(UnityEngine.Object)0)
		{
			return;
		}
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v61 @ X8_v6+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v63 @ X8_v7+8]
		if (!(UnityEngine.Object)0)
		{
			return;
		}
		bool flag = _1 < 0f;
		double num = 0.0;
		if (!flag)
		{
			bool flag2 = !((double)_1 > 1.0);
			num = _1;
			if (!flag2)
			{
				num = 1.0;
			}
		}
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v182 @ X8_v8+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v183 @ X8_v9+10]
		((Material)0).color = (Color)0;
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v194 @ X8_v11+98]
		object obj9 = 0;
		double num2 = num;
		// not recovered: Unmanaged memory load: [A1DFD4]
		double num3 = num2 - 0.0;
		bool flag3 = num3 < 0.0;
		bool flag4 = num3 == 0.0;
		double num4 = num;
		// not recovered: Unmanaged memory load: [A1DFD4]
		object obj10 = num4 ^ 0;
		object obj11 = num ^ num3;
		object obj12 = obj10 & obj11;
		bool flag5 = (nint)obj12 < 0;
		bool flag6 = flag3 == flag5;
		object obj13 = !flag4;
		bool active = (byte)((flag6 & obj13) ? 1 : 0) != 0;
		// not recovered: Unmanaged memory load: [v193 @ X8_v12+8]
		((GameObject)0).SetActive(active);
	}
}
