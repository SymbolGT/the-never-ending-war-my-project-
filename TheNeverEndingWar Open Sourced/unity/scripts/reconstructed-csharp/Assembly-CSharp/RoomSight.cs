using System;
using UnityEngine;

[Token(Token = "0x200010C")]
public class RoomSight : MonoBehaviour
{
	[Token(Token = "0x400091A")]
	[FieldOffset(Offset = "0x20")]
	public Renderer[] things;

	[Token(Token = "0x400091B")]
	[FieldOffset(Offset = "0x28")]
	public TextAsset sight;

	[Token(Token = "0x400091C")]
	[FieldOffset(Offset = "0x30")]
	public MapVisibility map;

	[Token(Token = "0x400091D")]
	[FieldOffset(Offset = "0x38")]
	private byte[] _0024ZKHIiM;

	[Token(Token = "0x400091E")]
	[FieldOffset(Offset = "0x40")]
	private Vector2 _0024dRVEBr;

	[Token(Token = "0x400091F")]
	[FieldOffset(Offset = "0x48")]
	private float _0024AJGGWq;

	[Token(Token = "0x4000920")]
	[FieldOffset(Offset = "0x4C")]
	private int _0024GTwJdK;

	[Token(Token = "0x4000921")]
	[FieldOffset(Offset = "0x50")]
	private int _0024nkFrFH;

	[Token(Token = "0x4000922")]
	[FieldOffset(Offset = "0x54")]
	private int _0024IEcbQo;

	[Token(Token = "0x4000923")]
	[FieldOffset(Offset = "0x58")]
	private int _0024jWKMbC = -1;

	[Token(Token = "0x4000924")]
	private const int _0024vLOAfE = 20;

	[Token(Token = "0x6000768")]
	[Address(RVA = "0x1AF002C", Offset = "0x1AEC02C", Length = "0x128")]
	private void OnEnable()
	{
		_0024jWKMbC = -1;
		if ((bool)sight)
		{
			byte[] bytes = sight.bytes;
			object obj = this + 56;
			obj = bytes;
			// not recovered: Method not found @1833880
			float num = BitConverter.ToSingle((byte[])obj, 0);
			float num2 = BitConverter.ToSingle((byte[])obj, 4);
			float num3 = BitConverter.ToSingle((byte[])obj, 8);
			int num4 = BitConverter.ToInt32((byte[])obj, 12);
			int num5 = BitConverter.ToInt32((byte[])obj, 16);
			// not recovered: Unmanaged memory load: [v103 @ X20_v8-18]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v118 @ X8_v8+18]
			object obj3 = (nint)0 + (nint)7;
			// not recovered: Unmanaged memory load: [v118 @ X8_v8+18]
			object obj4 = (nint)0 + (nint)14;
			bool flag = (nint)obj3 < 0;
			object obj5 = obj3 ^ obj3;
			object obj6 = obj3 & obj5;
			bool flag2 = (nint)obj6 < 0;
			bool flag3 = flag == flag2;
			object obj7 = !flag3;
			object obj8 = ~obj7;
			if (obj8 != null)
			{
				obj4 = obj3;
			}
			int num6 = obj4 >> 3;
			_0024IEcbQo = num6;
		}
	}

	[Token(Token = "0x6000769")]
	[Address(RVA = "0x1AF0154", Offset = "0x1AEC154", Length = "0x8")]
	private void OnDisable()
	{
		_0024yzwmjp(-1);
	}

	[Token(Token = "0x600076A")]
	[Address(RVA = "0x1AF02C4", Offset = "0x1AEC2C4", Length = "0xE4")]
	private void LateUpdate()
	{
		Camera main = Camera.main;
		if (!main || _0024ZKHIiM == null)
		{
			return;
		}
		int num;
		if ((bool)map)
		{
			MapVisibility mapVisibility = map;
			if (~(mapVisibility._0024dYuzVA ? 1u : 0u) == 0)
			{
				num = -1;
				goto IL_010b;
			}
		}
		Transform _ = main.transform;
		Vector3 vector = Drones._0024ToTwhx(_);
		Vector3 _2 = default;
		int num2 = _0024eUJaqJ(_2);
		num = num2;
		goto IL_010b;
		IL_010b:
		if (num != _0024jWKMbC)
		{
			_0024yzwmjp(num);
		}
	}

	[Token(Token = "0x600076B")]
	[Address(RVA = "0x1AF03A8", Offset = "0x1AEC3A8", Length = "0x138")]
	private int _0024eUJaqJ(Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD47E8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X0_v2+DC]
		if ((nint)0 != 0)
		{
		}
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		object obj3 = _1 | _1;
		object obj4 = obj3 & 0x80000000L;
		bool flag = obj4 == null;
		object obj5 = !flag;
		if (obj5 == null && _1 < (object)_0024GTwJdK && _1 < (object)_0024nkFrFH)
		{
			byte[] array = _0024ZKHIiM;
			if (_0024ZKHIiM != null)
			{
				object obj6 = _0024GTwJdK * _1;
				int num = (int)(_1 + obj6);
				object obj7 = num * _0024IEcbQo;
				object obj8 = num + obj7;
				object obj9 = obj8 + 20;
				bool flag2 = (nint)obj9 < array.Length;
				object obj10 = !flag2;
				if (obj10 == null)
				{
					object obj11 = (object)_0024ZKHIiM + obj9;
					// not recovered: Unmanaged memory load: [v233 @ X9_v6+20]
					if ((nint)0 == 1)
					{
						return num;
					}
					return -1;
				}
			}
			else
			{
				NullReferenceException ex = new NullReferenceException();
			}
			IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
			return (int)ex2;
		}
		return -1;
	}

	[Token(Token = "0x600076C")]
	[Address(RVA = "0x1AF015C", Offset = "0x1AEC15C", Length = "0x168")]
	private void _0024yzwmjp(int _1)
	{
		Renderer[] array = things;
		_0024jWKMbC = _1;
		if (things == null)
		{
			return;
		}
		object obj = _1 * _0024IEcbQo;
		object obj2 = _1 + obj;
		object obj3 = obj2 + 21;
		object obj4 = 4;
		object obj5 = 0;
		while (true)
		{
			object obj6 = obj4 - 4;
			if ((nint)obj6 >= array.Length)
			{
				return;
			}
			bool flag = (nint)obj6 < array.Length;
			object obj7 = !flag;
			if (obj7 != null)
			{
				break;
			}
			bool flag2 = obj5 == null;
			object obj8 = !flag2;
			if (obj8 == null)
			{
				obj5 = 1;
			}
			// not recovered: Unmanaged memory load: [v124 @ X8_v5 (UnityEngine.Renderer[])+v107 @ X24_v4*8]
			if ((bool)(UnityEngine.Object)0)
			{
				int num = (int)(_1 & 0x80000000L);
				bool flag3 = num == 0;
				object obj9 = !flag3;
				bool flag5;
				if (obj9 == null)
				{
					byte[] array2 = _0024ZKHIiM;
					object obj10 = obj3 + obj6;
					bool flag4 = (nint)obj10 < array2.Length;
					object obj11 = !flag4;
					if (obj11 != null)
					{
						break;
					}
					object obj12 = (object)array2 + obj10;
					object obj13 = obj6 & 7;
					// not recovered: Unmanaged memory load: [v312 @ X8_v16+20]
					object obj14 = ~(nint)0;
					object obj15 = obj14 >> (int)obj13;
					flag5 = (byte)(obj15 & 1) != 0;
				}
				else
				{
					flag5 = false;
				}
				Renderer[] array3 = things;
				bool flag6 = (nint)obj6 < array3.Length;
				object obj16 = !flag6;
				if (obj16 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v257 @ X8_v12 (UnityEngine.Renderer[])+v107 @ X24_v4*8]
				bool forceRenderingOff = ((Renderer)0).forceRenderingOff;
				if (flag5 != forceRenderingOff)
				{
					Renderer[] array4 = things;
					bool flag7 = (nint)obj6 < array4.Length;
					object obj17 = !flag7;
					if (obj17 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v258 @ X8_v14 (UnityEngine.Renderer[])+v107 @ X24_v4*8]
					((Renderer)0).forceRenderingOff = flag5;
				}
			}
			array = things;
			obj4++;
			bool flag8 = things == null;
			object obj18 = !flag8;
			if (obj18 == null)
			{
				throw new NullReferenceException();
			}
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600076D")]
	[Address(RVA = "0x1AF04E0", Offset = "0x1AEC4E0", Length = "0x10")]
	public RoomSight()
	{
	}
}
