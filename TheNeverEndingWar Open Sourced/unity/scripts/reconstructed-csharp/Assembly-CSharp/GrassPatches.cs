using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000015")]
public class GrassPatches : MonoBehaviour
{
	[Token(Token = "0x4000150")]
	[FieldOffset(Offset = "0x20")]
	public Renderer[] patches;

	[Token(Token = "0x4000151")]
	[FieldOffset(Offset = "0x28")]
	public float checkEvery = 0.2f;

	[Token(Token = "0x4000152")]
	[FieldOffset(Offset = "0x2C")]
	public float range;

	[Token(Token = "0x4000153")]
	[FieldOffset(Offset = "0x30")]
	private float _0024sziHoG;

	[Token(Token = "0x60000B1")]
	[Address(RVA = "0x193AD38", Offset = "0x1936D38", Length = "0x208")]
	private void Update()
	{
		float time = Time.time;
		if (time < _0024sziHoG || patches == null)
		{
			return;
		}
		float time2 = Time.time;
		float num = (_0024sziHoG = time2 + checkEvery);
		Camera main = Camera.main;
		if (!main)
		{
			return;
		}
		Transform _ = main.transform;
		Vector3 vector = Drones._0024ToTwhx(_);
		bool flag = HeadsetSettings._0024TuhcKq;
		double num3;
		if (range > 0f)
		{
			bool flag2 = !flag;
			object obj = !flag2;
			object obj2 = ~obj;
			double num2 = ((obj2 != null) ? 1.0 : 0.75);
			num3 = (double)range * num2;
		}
		else
		{
			bool flag3 = !flag;
			object obj3 = !flag3;
			num3 = 22.0;
			if (obj3 == null)
			{
				bool flag4 = HeadsetSettings._0024ZMneaX;
				bool flag5 = !flag4;
				object obj4 = !flag5;
				object obj5 = ~obj4;
				num3 = ((obj5 != null) ? 1112014848.0 : 66.0);
			}
		}
		Renderer[] array = patches;
		if (array.Length < 1)
		{
			return;
		}
		double num4 = num3 * num3;
		object obj6 = array.Length & 0xFFFFFFFFL;
		object obj7 = array + 32;
		Bounds bounds = (Bounds)0;
		object obj8 = 0;
		Vector3 point = default;
		Bounds bounds3 = default;
		while (true)
		{
			bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
			object obj9 = !flag6;
			if (obj9 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v91 @ X22_v4+v274 @ X21_v5*8]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [v91 @ X22_v4+v274 @ X21_v5*8]
				Bounds bounds2 = ((Renderer)0).bounds;
				float num5 = bounds.Internal_SqrDistance(in point);
				float num6 = num5 - (float)num4;
				bool flag7 = num6 < 0f;
				bool flag8 = num6 == 0f;
				object obj10 = (double)num5 ^ num4;
				object obj11 = num5 ^ num6;
				object obj12 = obj10 & obj11;
				bool flag9 = (nint)obj12 < 0;
				bool flag10 = flag7 == flag9;
				object obj13 = !flag8;
				object obj14 = flag10 & obj13;
				// not recovered: Unmanaged memory load: [v91 @ X22_v4+v274 @ X21_v5*8]
				bool forceRenderingOff = ((Renderer)0).forceRenderingOff;
				bool flag11 = (nint)obj14 == (forceRenderingOff ? 1 : 0);
				bounds = bounds3;
				point = (Vector3)num;
				if (!flag11)
				{
					float num7 = num5 - (float)num4;
					bool flag12 = num7 < 0f;
					bool flag13 = num7 == 0f;
					object obj15 = (double)num5 ^ num4;
					object obj16 = num5 ^ num7;
					object obj17 = obj15 & obj16;
					bool flag14 = (nint)obj17 < 0;
					bool flag15 = flag12 == flag14;
					obj13 = !flag13;
					bool forceRenderingOff2 = (byte)((flag15 & obj13) ? 1 : 0) != 0;
					// not recovered: Unmanaged memory load: [v91 @ X22_v4+v274 @ X21_v5*8]
					((Renderer)0).forceRenderingOff = forceRenderingOff2;
					bounds = bounds3;
					point = (Vector3)num;
				}
			}
			obj6 = array.Length;
			obj8++;
			if ((nint)obj8 >= array.Length)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x60000B2")]
	[Address(RVA = "0x193B088", Offset = "0x1937088", Length = "0x14")]
	public GrassPatches()
	{
	}
}
