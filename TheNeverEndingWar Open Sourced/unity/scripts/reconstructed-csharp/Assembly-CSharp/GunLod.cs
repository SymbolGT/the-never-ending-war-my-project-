using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x20001AA")]
public class GunLod : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20001AB")]
	public class Part
	{
		[Token(Token = "0x4001257")]
		[FieldOffset(Offset = "0x10")]
		public MeshFilter filter;

		[Token(Token = "0x4001258")]
		[FieldOffset(Offset = "0x18")]
		public Mesh near;

		[Token(Token = "0x4001259")]
		[FieldOffset(Offset = "0x20")]
		public Mesh far;

		[Token(Token = "0x400125A")]
		[FieldOffset(Offset = "0x28")]
		public Mesh best;

		[Token(Token = "0x6000E65")]
		[Address(RVA = "0x19DF7E0", Offset = "0x19DB7E0", Length = "0x8")]
		public Part()
		{
		}
	}

	[Token(Token = "0x400124D")]
	[FieldOffset(Offset = "0x20")]
	public MeshFilter target;

	[Token(Token = "0x400124E")]
	[FieldOffset(Offset = "0x28")]
	public Mesh near;

	[Token(Token = "0x400124F")]
	[FieldOffset(Offset = "0x30")]
	public Mesh far;

	[Token(Token = "0x4001250")]
	[FieldOffset(Offset = "0x38")]
	public float distance;

	[Token(Token = "0x4001251")]
	[FieldOffset(Offset = "0x3C")]
	public float close;

	[Token(Token = "0x4001252")]
	[FieldOffset(Offset = "0x40")]
	public float checkEvery = 0.25f;

	[Token(Token = "0x4001253")]
	[FieldOffset(Offset = "0x48")]
	public Part[] parts;

	[Token(Token = "0x4001254")]
	[FieldOffset(Offset = "0x50")]
	public GameObject[] details;

	[Token(Token = "0x4001255")]
	[FieldOffset(Offset = "0x58")]
	private float _0024lLWtUp;

	[Token(Token = "0x4001256")]
	[FieldOffset(Offset = "0x5C")]
	private int _0024uwqcCi = 1;

	[Token(Token = "0x6000E62")]
	[Address(RVA = "0x19DF400", Offset = "0x19DB400", Length = "0x3C")]
	private void OnEnable()
	{
		float time = Time.time;
		float num = UnityEngine.Random.Range(0f, checkEvery);
		float num2 = time + num;
		_0024lLWtUp = num2;
	}

	[Token(Token = "0x6000E63")]
	[Address(RVA = "0x19DF43C", Offset = "0x19DB43C", Length = "0x380")]
	private void Update()
	{
		float time = Time.time;
		if (time < _0024lLWtUp)
		{
			return;
		}
		float time2 = Time.time;
		float num = time2 + checkEvery;
		_0024lLWtUp = num;
		Camera main = Camera.main;
		if (!main)
		{
			return;
		}
		int num5;
		int num8;
		if ((object)main != null)
		{
			Transform transform = main.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				Transform transform2 = base.transform;
				if ((object)transform2 != null)
				{
					Vector3 position2 = transform2.position;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					bool flag = HeadsetSettings._0024TuhcKq;
					float num2 = distance;
					bool flag2 = !flag;
					float num3 = distance;
					// not recovered: Unmanaged memory load: [A1DCE0]
					float num4 = num3 * 0f;
					object obj = !flag2;
					object obj2 = ~obj;
					if (obj2 != null)
					{
						num2 = num4;
					}
					num5 = _0024uwqcCi;
					float num6 = num2;
					// not recovered: Unmanaged memory load: [A1D7FC]
					float num7 = num6 + 0f;
					if (_0024uwqcCi == 2)
					{
						num2 = num7;
					}
					object obj3 = default;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2))
					{
						num8 = 2;
					}
					else
					{
						bool flag3 = HeadsetSettings._0024TuhcKq;
						num5 = _0024uwqcCi;
						bool flag4 = !flag3;
						object obj4 = !flag4;
						if (obj4 == null)
						{
							float num9 = close;
							float num10 = close;
							// not recovered: Unmanaged memory load: [A1DE08]
							float num11 = num10 + 0f;
							if (_0024uwqcCi == 0)
							{
								num9 = num11;
							}
							if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num9))
							{
								num8 = 0;
								goto IL_078d;
							}
						}
						num8 = 1;
					}
					goto IL_078d;
				}
			}
		}
		goto IL_06ea;
		IL_059d:
		GameObject[] array = details;
		if (details == null || array.Length < 1)
		{
			return;
		}
		object obj5 = array.Length & 0xFFFFFFFFL;
		object obj6 = details + 32;
		object obj7 = 0;
		while (true)
		{
			bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5);
			object obj8 = !flag5;
			if (obj8 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v79 @ X23_v6+v299 @ X22_v7*8]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [v79 @ X23_v6+v299 @ X22_v7*8]
				if ((nint)0 == 0)
				{
					goto IL_06ea;
				}
				object obj9 = _0024uwqcCi - 2;
				bool flag6 = obj9 == null;
				bool active = !flag6;
				// not recovered: Unmanaged memory load: [v79 @ X23_v6+v299 @ X22_v7*8]
				((GameObject)0).SetActive(active);
			}
			obj5 = array.Length;
			obj7++;
			if ((nint)obj7 >= array.Length)
			{
				return;
			}
		}
		goto IL_06f8;
		IL_078d:
		if (num8 == num5)
		{
			return;
		}
		_0024uwqcCi = num8;
		if ((bool)target && (bool)near && (bool)far)
		{
			if ((object)target == null)
			{
				goto IL_06ea;
			}
			if (_0024uwqcCi == 2)
			{
				object obj10 = 48;
			}
			else
			{
				object obj10 = 40;
			}
			MeshFilter meshFilter = target;
			// not recovered: Unmanaged memory load: [this @ X0 (GunLod)+v555 @ X8_v33]
			meshFilter.sharedMesh = (Mesh)0;
		}
		Part[] array2 = parts;
		if (parts != null)
		{
			object obj11 = array2.Length;
			if (array2.Length >= 1)
			{
				object obj12 = parts + 32;
				object obj13 = 0;
				MeshFilter meshFilter2 = (MeshFilter)66646016;
				while (true)
				{
					bool flag7 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11);
					object obj14 = !flag7;
					if (obj14 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v296 @ X23_v7+v298 @ X22_v10*8]
					object obj15 = 0;
					// not recovered: Unmanaged memory load: [v296 @ X23_v7+v298 @ X22_v10*8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v293 @ X24_v7+10]
						if ((bool)(UnityEngine.Object)0)
						{
							// not recovered: Unmanaged memory load: [v296 @ X23_v7+v298 @ X22_v10*8]
							object obj16 = (nint)0 + (nint)24;
							if ((bool)(UnityEngine.Object)obj16)
							{
								// not recovered: Unmanaged memory load: [v296 @ X23_v7+v298 @ X22_v10*8]
								object obj17 = (nint)0 + (nint)32;
								if ((bool)(UnityEngine.Object)obj17)
								{
									// not recovered: Unmanaged memory load: [v293 @ X24_v7+10]
									meshFilter2 = (MeshFilter)0;
									if (_0024uwqcCi != 2)
									{
										bool flag8 = _0024uwqcCi == 0;
										object obj18 = !flag8;
										if (obj18 == null)
										{
											// not recovered: Unmanaged memory load: [v296 @ X23_v7+v298 @ X22_v10*8]
											object obj19 = (nint)0 + (nint)40;
											bool flag9 = (UnityEngine.Object)obj19;
											bool flag10 = !flag9;
											object obj20 = !flag10;
											obj17 = (((int)(~obj20) != 0) ? obj16 : obj19);
										}
										else
										{
											obj17 = obj16;
										}
									}
									if ((object)meshFilter2 == null)
									{
										goto IL_06ea;
									}
									meshFilter2.sharedMesh = (Mesh)obj17;
								}
							}
						}
						obj11 = array2.Length;
						obj13++;
						if ((nint)obj13 < array2.Length)
						{
							continue;
						}
						goto IL_059d;
					}
					goto IL_06ea;
				}
				goto IL_06f8;
			}
		}
		goto IL_059d;
		IL_06ea:
		NullReferenceException ex = new NullReferenceException();
		goto IL_06f8;
		IL_06f8:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E64")]
	[Address(RVA = "0x19DF7BC", Offset = "0x19DB7BC", Length = "0x24")]
	public GunLod()
	{
		// not recovered: Unmanaged memory load: [A1D698]
		distance = 0f;
		base._002Ector();
	}
}
