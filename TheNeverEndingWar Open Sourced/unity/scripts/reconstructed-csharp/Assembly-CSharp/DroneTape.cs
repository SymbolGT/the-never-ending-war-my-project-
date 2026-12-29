using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000183")]
public class DroneTape : MonoBehaviour
{
	[Token(Token = "0x4000F0A")]
	[FieldOffset(Offset = "0x20")]
	public Material[] looks;

	[Token(Token = "0x4000F0B")]
	[FieldOffset(Offset = "0x28")]
	private Gun _0024ppypiO;

	[Token(Token = "0x4000F0C")]
	[FieldOffset(Offset = "0x30")]
	private int _0024iqETLW = -1;

	[Token(Token = "0x4000F0D")]
	[FieldOffset(Offset = "0x34")]
	private float _0024yYgBtS;

	[Token(Token = "0x6000BF6")]
	[Address(RVA = "0x19945C0", Offset = "0x19905C0", Length = "0x9C")]
	private void OnEnable()
	{
		object obj = this + 40;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CD5388]
			object obj3 = 0;
			// not recovered: Method not found @1E45870
			Gun gun = default;
			_0024ppypiO = gun;
			// not recovered: Method not found @1833880
		}
		_0024yYgBtS = 0f;
	}

	[Token(Token = "0x6000BF7")]
	[Address(RVA = "0x199465C", Offset = "0x199065C", Length = "0x54")]
	private void Update()
	{
		float time = Time.time;
		if (!(time < _0024yYgBtS))
		{
			float time2 = Time.time;
			float num = time2;
			// not recovered: Unmanaged memory load: [A1DE08]
			float num2 = num + 0f;
			_0024yYgBtS = num2;
			int _ = _0024QnbVNa();
			_0024znzSio(_);
		}
	}

	[Token(Token = "0x6000BF8")]
	[Address(RVA = "0x19946B0", Offset = "0x19906B0", Length = "0x15C")]
	private int _0024QnbVNa()
	{
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		if ((bool)_0024ppypiO)
		{
			if ((object)_0024ppypiO != null)
			{
				bool flag = _0024ppypiO._0024BJlIFZ;
				bool flag2 = !flag;
				object obj2 = !flag2;
				if (obj2 != null)
				{
					goto IL_0213;
				}
				Gun gun = _0024ppypiO;
				if ((object)_0024ppypiO != null)
				{
					if (~(gun._0024PjesxR ? 1u : 0u) == 0)
					{
						goto IL_0213;
					}
					if (gun._0024CsvEfN != null)
					{
						return Teams._0024ZLvRZY(gun._0024CsvEfN);
					}
					if (!gun._0024iVIMjA)
					{
						goto IL_01ee;
					}
					// not recovered: Unmanaged memory load: [3F8F028]
					object obj3 = 0;
					// not recovered: Unmanaged memory load: [3F8F028]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v84 @ X8_v15+2B0]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v84 @ X8_v15+2B0]
							if (((Rigidbody)0).isKinematic)
							{
								return _0024lYbnUx();
							}
							goto IL_01ee;
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
		goto IL_0213;
		IL_01ee:
		return -1;
		IL_0213:
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v140 @ X0_v12+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v142 @ X8_v10+10]
		return 0;
	}

	[Token(Token = "0x6000BF9")]
	[Address(RVA = "0x1994940", Offset = "0x1990940", Length = "0x1D4")]
	private int _0024lYbnUx()
	{
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v76 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		int result;
		if ((bool)(UnityEngine.Object)obj3)
		{
			// not recovered: Unmanaged memory load: [v81 @ X20_v3 (UnityEngine.Object)+20]
			object obj5 = 0;
			Vector3 vector = (Vector3)2139095039;
			int num = 0;
			result = -1;
			object obj9 = default;
			object obj10 = default;
			Vector3 vector2 = default;
			while (true)
			{
				int num2 = num;
				// not recovered: Unmanaged memory load: [v253 @ X8_v12+18]
				if ((nint)num2 >= (nint)0)
				{
					break;
				}
				int num3 = num;
				// not recovered: Unmanaged memory load: [v253 @ X8_v12+18]
				bool flag = (nint)num3 < (nint)0;
				object obj6 = !flag;
				if (obj6 == null)
				{
					object obj7 = obj5 + num;
					// not recovered: Unmanaged memory load: [v214 @ X8_v13+20]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v214 @ X8_v13+20]
					bool flag2 = (nint)0 == 0;
					obj9 = obj9;
					obj10 = obj10;
					vector2 = vector2;
					if (!flag2)
					{
						// not recovered: Unmanaged memory load: [v171 @ X22_v6+28]
						bool flag3 = (UnityEngine.Object)0;
						bool flag4 = !flag3;
						obj9 = obj9;
						obj10 = obj10;
						vector2 = vector2;
						if (!flag4)
						{
							// not recovered: Unmanaged memory load: [v171 @ X22_v6+28]
							Transform transform = ((Component)0).transform;
							// not recovered: Unmanaged memory load: [v171 @ X22_v6+28]
							Vector3 center = ((BoxCollider)0).center;
							Vector3 vector3 = transform.TransformPoint(vector2);
							Transform transform2 = base.transform;
							Vector3 position = transform2.position;
							object obj11 = vector2 - vector2;
							object obj12 = obj10 - obj10;
							obj9 -= obj9;
							object obj13 = obj11 * obj11;
							object obj14 = obj12 * obj12;
							object obj15 = obj13 + obj14;
							obj10 = obj9 * obj9;
							vector2 = (Vector3)(obj10 + obj15);
							bool flag5 = vector2 >= vector;
							flag3 = (byte)(int)position != 0;
							if (!flag5)
							{
								vector = vector2;
								flag3 = (byte)(int)position != 0;
								result = num;
							}
						}
					}
					// not recovered: Unmanaged memory load: [v81 @ X20_v3 (UnityEngine.Object)+20]
					obj5 = 0;
					num++;
					// not recovered: Unmanaged memory load: [v81 @ X20_v3 (UnityEngine.Object)+20]
					bool flag6 = (nint)0 == 0;
					object obj16 = !flag6;
					if (obj16 == null)
					{
						throw new NullReferenceException();
					}
					continue;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				return (int)ex;
			}
		}
		else
		{
			result = -1;
		}
		return result;
	}

	[Token(Token = "0x6000BFA")]
	[Address(RVA = "0x199480C", Offset = "0x199080C", Length = "0x134")]
	public void _0024znzSio(int _1)
	{
		int num = (int)(_1 & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		if (obj != null || _0024iqETLW == _1)
		{
			return;
		}
		Material[] array = looks;
		if (looks == null || array.Length <= _1)
		{
			return;
		}
		object obj2 = looks + _1;
		// not recovered: Unmanaged memory load: [v134 @ X8_v6+20]
		if (!(UnityEngine.Object)0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD5988]
		object obj3 = 0;
		_0024iqETLW = _1;
		// not recovered: Method not found @1E46280
		object obj4 = default;
		if (obj4 == null)
		{
			goto IL_025f;
		}
		// not recovered: Unmanaged memory load: [v125 @ X0_v8+18]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v125 @ X0_v8+18]
		if ((nint)0 < (nint)1)
		{
			return;
		}
		object obj6 = obj4 + 32;
		object obj7 = 0;
		while (true)
		{
			bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5);
			object obj8 = !flag2;
			if (obj8 != null)
			{
				break;
			}
			Material[] array2 = looks;
			if (looks != null)
			{
				bool flag3 = array2.Length < _1;
				object obj9 = !flag3;
				object obj10 = array2.Length - _1;
				bool flag4 = obj10 == null;
				object obj11 = ~obj9;
				object obj12 = obj11 | flag4;
				if (obj12 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v60 @ X24_v5+v207 @ X22_v6*8]
				if ((nint)0 != 0)
				{
					object obj13 = looks + _1;
					// not recovered: Unmanaged memory load: [v60 @ X24_v5+v207 @ X22_v6*8]
					nint num2 = 0;
					// not recovered: Unmanaged memory load: [v264 @ X8_v14+20]
					((Renderer)num2).sharedMaterial = (Material)0;
					// not recovered: Unmanaged memory load: [v125 @ X0_v8+18]
					obj5 = 0;
					obj7++;
					object obj14 = obj7;
					// not recovered: Unmanaged memory load: [v125 @ X0_v8+18]
					if ((nint)obj14 >= 0)
					{
						return;
					}
					continue;
				}
			}
			goto IL_025f;
		}
		goto IL_026d;
		IL_025f:
		NullReferenceException ex = new NullReferenceException();
		goto IL_026d;
		IL_026d:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000BFB")]
	[Address(RVA = "0x1994B14", Offset = "0x1990B14", Length = "0x10")]
	public DroneTape()
	{
	}
}
