using System;
using UnityEngine;

[RequireComponent(typeof(Light))]
[Token(Token = "0x2000105")]
public class PersonalLight : MonoBehaviour
{
	[Token(Token = "0x40008F4")]
	[FieldOffset(Offset = "0x20")]
	public float intensity;

	[Token(Token = "0x40008F5")]
	[FieldOffset(Offset = "0x24")]
	public float fadeSpeed;

	[Token(Token = "0x40008F6")]
	[FieldOffset(Offset = "0x28")]
	public bool onlyInDarkAreas = true;

	[Token(Token = "0x40008F7")]
	[FieldOffset(Offset = "0x30")]
	private Light _0024nuqtXv;

	[Token(Token = "0x40008F8")]
	[FieldOffset(Offset = "0x38")]
	private NightZone[] _0024BcfdfY;

	[Token(Token = "0x40008F9")]
	[FieldOffset(Offset = "0x40")]
	private float _0024muBdLj;

	[Token(Token = "0x600073C")]
	[Address(RVA = "0x1AEDA88", Offset = "0x1AE9A88", Length = "0x14C")]
	public static PersonalLight _0024OVNgyJ(Transform _1)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDA8C0]
		object obj2 = 0;
		GameObject gameObject = new GameObject((string)obj2);
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)transform != null)
			{
				transform.SetParent(_1, worldPositionStays: false);
				Transform transform2 = gameObject.transform;
				if ((object)transform2 != null)
				{
					// not recovered: Unmanaged memory load: [3CD6458]
					object obj3 = 0;
					transform2.localPosition = (Vector3)0;
					// not recovered: Method not found @1E8AC94
					Light light = default;
					if ((object)light != null)
					{
						// not recovered: Unmanaged memory load: [3CDA8C8]
						object obj4 = 0;
						light.type = LightType.Point;
						light.range = 7f;
						light.color = (Color)1.0;
						// not recovered: Method not found @1E8AC94
						PersonalLight result = default;
						return result;
					}
				}
			}
		}
		return (PersonalLight)(object)new NullReferenceException();
	}

	[Token(Token = "0x600073D")]
	[Address(RVA = "0x1AEDBD4", Offset = "0x1AE9BD4", Length = "0xB0")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD5D48]
		object obj = 0;
		// not recovered: Method not found @1E45870
		object obj2 = this + 48;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		((Light)obj2).renderMode = LightRenderMode.ForceVertex;
		((Light)obj2).shadows = LightShadows.None;
		((Light)obj2).intensity = 0f;
		((Behaviour)obj2).enabled = false;
	}

	[Token(Token = "0x600073E")]
	[Address(RVA = "0x1AEDC84", Offset = "0x1AE9C84", Length = "0x7C")]
	private void Start()
	{
		// not recovered: Unmanaged memory load: [3CDA8D0]
		object obj = 0;
		// not recovered: Method not found @1F3AAEC
		object obj2 = this + 56;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600073F")]
	[Address(RVA = "0x1AEDD00", Offset = "0x1AE9D00", Length = "0x68")]
	public void _0024gzKoHw()
	{
		bool flag = _0024iYkSOG();
		bool flag2 = !flag;
		object obj = !flag2;
		object obj2 = ~obj;
		double num = ((obj2 != null) ? 0.0 : 1.0);
		_0024muBdLj = (float)num;
		float num2 = (float)num * intensity;
		_0024nuqtXv.intensity = num2;
		float num3 = _0024muBdLj;
		// not recovered: Unmanaged memory load: [A1DFD4]
		float num4 = num3 - 0f;
		bool flag3 = num4 < 0f;
		bool flag4 = num4 == 0f;
		float num5 = _0024muBdLj;
		// not recovered: Unmanaged memory load: [A1DFD4]
		object obj3 = num5 ^ 0;
		object obj4 = _0024muBdLj ^ num4;
		object obj5 = obj3 & obj4;
		bool flag5 = (nint)obj5 < 0;
		bool flag6 = flag3 == flag5;
		object obj6 = !flag4;
		bool flag7 = (byte)((flag6 & obj6) ? 1 : 0) != 0;
		_0024nuqtXv.enabled = flag7;
	}

	[Token(Token = "0x6000740")]
	[Address(RVA = "0x1AEDD68", Offset = "0x1AE9D68", Length = "0x168")]
	private bool _0024iYkSOG()
	{
		bool result;
		if (~(onlyInDarkAreas ? 1u : 0u) == 0)
		{
			if (_0024BcfdfY != null)
			{
				Transform transform = base.transform;
				Vector3 position = transform.position;
				NightZone[] array = _0024BcfdfY;
				object obj = 4;
				object obj2 = 0;
				Vector3 _ = default;
				while (true)
				{
					object obj3 = obj - 4;
					object obj4 = obj3 - array.Length;
					bool flag = (nint)obj4 < 0;
					object obj5 = obj3 ^ array.Length;
					object obj6 = obj3 ^ obj4;
					object obj7 = obj5 & obj6;
					bool flag2 = (nint)obj7 < 0;
					bool flag3 = flag == flag2;
					bool flag4 = !flag3;
					bool flag5 = (nint)obj3 >= array.Length;
					result = flag4;
					if (flag5)
					{
						break;
					}
					bool flag6 = (nint)obj3 < array.Length;
					object obj8 = !flag6;
					if (obj8 == null)
					{
						bool flag7 = obj2 == null;
						object obj9 = !flag7;
						if (obj9 == null)
						{
							obj2 = 1;
						}
						// not recovered: Unmanaged memory load: [v187 @ X8_v9 (NightZone[])+v165 @ X24_v6*8]
						if ((bool)(UnityEngine.Object)0)
						{
							NightZone[] array2 = _0024BcfdfY;
							bool flag8 = (nint)obj3 < array2.Length;
							object obj10 = !flag8;
							if (obj10 != null)
							{
								goto IL_021e;
							}
							// not recovered: Unmanaged memory load: [v295 @ X8_v14 (NightZone[])+v165 @ X24_v6*8]
							if (((Behaviour)0).isActiveAndEnabled)
							{
								NightZone[] array3 = _0024BcfdfY;
								bool flag9 = (nint)obj3 < array3.Length;
								object obj11 = !flag9;
								if (obj11 != null)
								{
									goto IL_021e;
								}
								// not recovered: Unmanaged memory load: [v188 @ X8_v15 (NightZone[])+v165 @ X24_v6*8]
								bool flag10 = ((NightZone)0)._0024ODghCo(_);
								bool flag11 = !flag10;
								object obj12 = !flag11;
								result = flag4;
								if (obj12 != null)
								{
									break;
								}
							}
						}
						array = _0024BcfdfY;
						obj++;
						bool flag12 = _0024BcfdfY == null;
						object obj13 = !flag12;
						if (obj13 == null)
						{
							throw new NullReferenceException();
						}
						continue;
					}
					goto IL_021e;
					IL_021e:
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					return (byte)(int)ex != 0;
				}
			}
			else
			{
				result = false;
			}
		}
		else
		{
			result = true;
		}
		return result;
	}

	[Token(Token = "0x6000741")]
	[Address(RVA = "0x1AEDED0", Offset = "0x1AE9ED0", Length = "0xAC")]
	private void Update()
	{
		bool flag = _0024iYkSOG();
		float deltaTime = Time.deltaTime;
		bool flag2 = !flag;
		float num = deltaTime * fadeSpeed;
		float num2 = deltaTime * fadeSpeed;
		float num3 = 0f - num2;
		object obj = !flag2;
		object obj2 = ~obj;
		double num4 = ((obj2 != null) ? 0.0 : 1.0);
		double num5 = num4 - (double)_0024muBdLj;
		bool flag3 = num5 < 0.0;
		object obj3 = num5 ^ num5;
		object obj4 = num5 & obj3;
		bool flag4 = (nint)obj4 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag5 = flag3 == flag4;
		object obj5 = !flag5;
		object obj6 = ~obj5;
		if (obj6 != null)
		{
			num3 = num;
		}
		bool flag6 = num5 < (double)num;
		object obj7 = !flag6;
		double num6 = num5 - (double)num;
		bool flag7 = num6 == 0.0;
		float num7 = _0024muBdLj + num3;
		object obj8 = !flag7;
		object obj9 = obj7 & obj8;
		object obj10 = ~obj9;
		double num8 = ((obj10 != null) ? num4 : ((double)num7));
		_0024muBdLj = (float)num8;
		float num9 = (float)num8 * intensity;
		_0024nuqtXv.intensity = num9;
		float num10 = _0024muBdLj;
		// not recovered: Unmanaged memory load: [A1DFD4]
		float num11 = num10 - 0f;
		bool flag8 = num11 < 0f;
		bool flag9 = num11 == 0f;
		float num12 = _0024muBdLj;
		// not recovered: Unmanaged memory load: [A1DFD4]
		object obj11 = num12 ^ 0;
		object obj12 = _0024muBdLj ^ num11;
		object obj13 = obj11 & obj12;
		bool flag10 = (nint)obj13 < 0;
		bool flag11 = flag8 == flag10;
		object obj14 = !flag9;
		bool flag12 = (byte)((flag11 & obj14) ? 1 : 0) != 0;
		_0024nuqtXv.enabled = flag12;
	}

	[Token(Token = "0x6000742")]
	[Address(RVA = "0x1AEDF7C", Offset = "0x1AE9F7C", Length = "0x1C")]
	public PersonalLight()
	{
		// not recovered: Unmanaged memory load: [A1CA10]
		intensity = 0f;
		base._002Ector();
	}
}
