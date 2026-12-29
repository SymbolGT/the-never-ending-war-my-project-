using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x20001ED")]
public class Rockets : MonoBehaviour
{
	[Token(Token = "0x20001EE")]
	private class _0024qRXzKN
	{
		[Token(Token = "0x4001499")]
		[FieldOffset(Offset = "0x10")]
		public int _0024gwwJbU;

		[Token(Token = "0x400149A")]
		[FieldOffset(Offset = "0x18")]
		public string _0024ISJPNn;

		[Token(Token = "0x400149B")]
		[FieldOffset(Offset = "0x20")]
		public bool _0024XsECSC;

		[Token(Token = "0x400149C")]
		[FieldOffset(Offset = "0x28")]
		public Transform _0024aVLouD;

		[Token(Token = "0x400149D")]
		[FieldOffset(Offset = "0x30")]
		public Vector3 _0024WzTuqf;

		[Token(Token = "0x400149E")]
		[FieldOffset(Offset = "0x3C")]
		public Vector3 _0024Zroskz;

		[Token(Token = "0x400149F")]
		[FieldOffset(Offset = "0x48")]
		public float _0024LtTKQx;

		[Token(Token = "0x40014A0")]
		[FieldOffset(Offset = "0x4C")]
		public float _0024ExfWZm = -1f;

		[Token(Token = "0x40014A1")]
		[FieldOffset(Offset = "0x50")]
		public float _0024mlxcUD;

		[Token(Token = "0x40014A2")]
		[FieldOffset(Offset = "0x54")]
		public bool _0024YjyhkT;

		[Token(Token = "0x40014A3")]
		[FieldOffset(Offset = "0x58")]
		public int _0024bfLYEV = -1;

		[Token(Token = "0x6001041")]
		[Address(RVA = "0x1A06D6C", Offset = "0x1A02D6C", Length = "0x18")]
		public _0024qRXzKN()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x400148A")]
	private static Rockets _0024PImDKY;

	[Token(Token = "0x400148B")]
	public const byte _0024tHCxUZ = 19;

	[Token(Token = "0x400148C")]
	[FieldOffset(Offset = "0x20")]
	public GameObject rocketModel;

	[Token(Token = "0x400148D")]
	[FieldOffset(Offset = "0x28")]
	public GameObject shellModel;

	[Token(Token = "0x400148E")]
	[FieldOffset(Offset = "0x30")]
	public AudioClip launchClip;

	[Token(Token = "0x400148F")]
	[FieldOffset(Offset = "0x38")]
	public AudioClip flyClip;

	[Token(Token = "0x4001490")]
	[FieldOffset(Offset = "0x40")]
	public float speed;

	[Token(Token = "0x4001491")]
	[FieldOffset(Offset = "0x44")]
	public float gravity;

	[Token(Token = "0x4001492")]
	[FieldOffset(Offset = "0x48")]
	public float life;

	[Token(Token = "0x4001493")]
	[FieldOffset(Offset = "0x4C")]
	public float armTime;

	[Token(Token = "0x4001494")]
	[FieldOffset(Offset = "0x50")]
	public float shellAbove;

	[Token(Token = "0x4001495")]
	[FieldOffset(Offset = "0x58")]
	private readonly List<_0024qRXzKN> _0024RVeAib;

	[Token(Token = "0x4001496")]
	[FieldOffset(Offset = "0x60")]
	private readonly byte[] _0024PpDPNJ;

	[Token(Token = "0x4001497")]
	[FieldOffset(Offset = "0x68")]
	public float puffSpacing;

	[Token(Token = "0x4001498")]
	[FieldOffset(Offset = "0x6C")]
	private int _0024vLSIhy;

	[Token(Token = "0x1700022B")]
	public static Rockets _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600102E")]
		[Address(RVA = "0x1A05EF0", Offset = "0x1A01EF0", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD64D8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (Rockets)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600102F")]
		[Address(RVA = "0x1A05F38", Offset = "0x1A01F38", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD64D8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001030")]
	[Address(RVA = "0x1A05F90", Offset = "0x1A01F90", Length = "0x58")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD64D8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v36 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6001031")]
	[Address(RVA = "0x1A05FE8", Offset = "0x1A01FE8", Length = "0xFC")]
	public void _0024cLBNqJ(Gun _1)
	{
		if ((bool)_1)
		{
			bool flag = _1.muzzle;
			if (flag)
			{
				((Rockets)flag)._0024gNFNdF(_1);
				Vector3 vector = _1._0024tTYowG();
				Vector3 forward = _1.muzzle.forward;
				Vector3 vector2 = default;
				Vector3 _2 = vector2 * speed;
				_0024izVVWG(vector2, _2);
			}
		}
	}

	[Token(Token = "0x6001032")]
	[Address(RVA = "0x1A062CC", Offset = "0x1A022CC", Length = "0x200")]
	public void _0024izVVWG(Vector3 _1, Vector3 _2)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = _0024vLSIhy + 1;
		int _3 = (_0024vLSIhy = obj2 & 0xFF);
		string _4 = _0024IcJctg();
		_0024PBhzME(_3, _4, _3: false, _1, _2);
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [v97 @ X0_v8+98]
		object obj4 = 0;
		if (!(UnityEngine.Object)obj4)
		{
			return;
		}
		if (_0024PpDPNJ != null)
		{
			byte[] array = default;
			array[0] = 19;
			if (_0024PpDPNJ != null)
			{
				byte[] array2 = default;
				array2[1] = 0;
				byte[] array3 = _0024PpDPNJ;
				if (_0024PpDPNJ != null)
				{
					bool flag = array3.Length < 2;
					object obj5 = !flag;
					object obj6 = array3.Length - 2;
					bool flag2 = obj6 == null;
					object obj7 = ~obj5;
					object obj8 = obj7 | flag2;
					if (obj8 != null)
					{
						goto IL_01b4;
					}
					array3[2] = (byte)_0024vLSIhy;
					int _5 = default;
					_0024qwCzNX(_0024PpDPNJ, ref _5, _1);
					_0024qwCzNX(_0024PpDPNJ, ref _5, _2);
					if (obj4 != null)
					{
						((PlayerNetwork)obj4)._0024JyIUcS(_0024PpDPNJ, _5, true);
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01b4;
		IL_01b4:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001033")]
	[Address(RVA = "0x1A060E4", Offset = "0x1A020E4", Length = "0x1E8")]
	private void _0024gNFNdF(Gun _1)
	{
		bool flag = _1.eject;
		Vector3 vector = default;
		if (flag)
		{
			Vector3 position = _1.eject.position;
			Transform transform = _1.transform;
			Vector3 forward = transform.forward;
			Vector3 _2 = 0 - vector;
			GunFX._0024WUTaxL(vector, _2, 6, 0.25f);
			Vector3 position2 = _1.eject.position;
			Transform transform2 = _1.transform;
			Vector3 forward2 = transform2.forward;
			Vector3 _3 = 0 - vector;
			// not recovered: Unmanaged memory load: [A1DF3C]
			GunFX._0024WUTaxL(vector, _3, 4, 0f);
		}
		Vector3 position3 = _1.muzzle.position;
		Vector3 forward3 = _1.muzzle.forward;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
		}
		// not recovered: Unmanaged memory load: [A1DB10]
		GunFX._0024WUTaxL(vector, vector, 4, 0f);
	}

	[Token(Token = "0x6001034")]
	[Address(RVA = "0x1A06CE4", Offset = "0x1A02CE4", Length = "0x88")]
	public void _0024KOiMAE(Gun _1)
	{
		if ((bool)_1)
		{
			bool flag = _1.muzzle;
			if (flag)
			{
				((Rockets)flag)._0024gNFNdF(_1);
			}
		}
	}

	[Token(Token = "0x6001035")]
	[Address(RVA = "0x1A064CC", Offset = "0x1A024CC", Length = "0xE0")]
	private static string _0024IcJctg()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v61 @ X0_v6+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 != null)
			{
				return ((PlayerNetwork)obj3)._0024RNniif;
			}
			return (string)(object)new NullReferenceException();
		}
		return null;
	}

	[Token(Token = "0x6001036")]
	[Address(RVA = "0x1A065AC", Offset = "0x1A025AC", Length = "0x6EC")]
	private void _0024PBhzME(int _1, string _2, bool _3, Vector3 _4, Vector3 _5)
	{
		// not recovered: Unmanaged memory load: [3CD76B8]
		object obj = 0;
		object obj2 = new object();
		_ = 3212836864L;
		_ = 4294967295L;
		object obj3 = obj2 + 24;
		obj3 = _2;
		// not recovered: Method not found @1833880
		float time = Time.time;
		object obj4 = _5 * _5;
		object obj6 = default;
		object obj5 = obj6 * obj6;
		object obj7 = obj4 + obj5;
		object obj9 = default;
		object obj8 = obj9 * obj9;
		object obj10 = obj8 + obj7;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		float num = (float)obj10 - shellAbove;
		bool flag = num < 0f;
		bool flag2 = num == 0f;
		object obj11 = obj10 ^ shellAbove;
		object obj12 = obj10 ^ num;
		object obj13 = obj11 & obj12;
		bool flag3 = (nint)obj13 < 0;
		bool flag4 = flag == flag3;
		object obj14 = !flag2;
		object obj15 = flag4 & obj14;
		UnityEngine.Object obj16;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)shellAbove))
		{
			obj16 = rocketModel;
		}
		else
		{
			obj16 = ((!shellModel) ? rocketModel : shellModel);
		}
		// not recovered: Unmanaged memory load: [3CD76D0]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj18 = 0;
		if ((bool)obj16)
		{
			// not recovered: Unmanaged memory load: [3CD5098]
			object obj19 = 0;
			// not recovered: Method not found @1F3ACEC
			// not recovered: Unmanaged memory load: [3CD5440]
			object obj20 = 0;
			// not recovered: Method not found @1E8B618
			// not recovered: Unmanaged memory load: [v206 @ X0_v72+18]
			if ((nint)0 < (nint)1)
			{
				goto IL_0295;
			}
			// not recovered: Unmanaged memory load: [v206 @ X0_v72+18]
			object obj21 = 0 & 0xFFFFFFFFL;
			object obj23 = default;
			object obj22 = obj23 + 32;
			object obj24 = 0;
			while (true)
			{
				bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj24) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj21);
				object obj25 = !flag5;
				if (obj25 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v530 @ X26_v11+v552 @ X25_v16*8]
				UnityEngine.Object.Destroy((UnityEngine.Object)0);
				// not recovered: Unmanaged memory load: [v206 @ X0_v72+18]
				obj21 = 0;
				obj24++;
				object obj26 = obj24;
				// not recovered: Unmanaged memory load: [v206 @ X0_v72+18]
				if ((nint)obj26 < 0)
				{
					continue;
				}
				goto IL_0295;
			}
			goto IL_0926;
		}
		GameObject gameObject = new GameObject((string)obj17);
		GameObject gameObject2 = gameObject;
		goto IL_045f;
		IL_045f:
		gameObject2.name = (string)obj17;
		gameObject2.layer = 2;
		Transform transform = gameObject2.transform;
		object obj27 = obj2 + 40;
		obj27 = transform;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj28 = 0;
		object obj29 = obj28;
		// not recovered: Unmanaged memory load: [v629 @ X8_v14+98]
		object obj30 = 0;
		Vector3 forward = default;
		Vector3 upwards = default;
		Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
		// not recovered: Unmanaged memory load: [3CD76C8]
		object obj31 = 0;
		object obj32 = obj27;
		// not recovered: Unmanaged memory load: [v399 @ X8_v15+18]
		((Transform)obj32).SetPositionAndRotation(_4, (Quaternion)0);
		GameObject gameObject3 = new GameObject((string)obj31);
		// not recovered: Unmanaged memory load: [3CD6458]
		object obj33 = 0;
		// not recovered: Method not found @1E8AC94
		Component component = default;
		Transform transform2 = component.transform;
		transform2.SetParent((Transform)obj27, worldPositionStays: false);
		Transform transform3 = component.transform;
		object obj34 = obj28;
		// not recovered: Unmanaged memory load: [v689 @ X8_v18+98]
		object obj35 = 0;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Unmanaged memory load: [v694 @ X8_v19+54]
		Vector3 localPosition = 0 * _4;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj36 = 0;
		transform3.localPosition = localPosition;
		((Light)component).type = LightType.Point;
		((Light)component).color = (Color)1.0;
		((Light)component).range = 5f;
		((Light)component).intensity = 2.5f;
		((Light)component).renderMode = LightRenderMode.ForceVertex;
		((Light)component).shadows = LightShadows.None;
		// not recovered: Method not found @1E8AC94
		AudioSource audioSource = default;
		audioSource.spatialBlend = 1f;
		audioSource.minDistance = 3f;
		audioSource.maxDistance = 120f;
		audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
		// not recovered: Unmanaged memory load: [A1D90C]
		audioSource.dopplerLevel = 0f;
		bool flag6 = launchClip;
		bool flag7 = !flag6;
		object obj37 = 0;
		// not recovered: Unmanaged memory load: [A1D90C]
		double num2 = 0.0;
		if (!flag7)
		{
			// not recovered: Unmanaged memory load: [v71 @ X0_v3 (System.Object)+54]
			bool flag8 = (nint)0 == 0;
			object obj38 = !flag8;
			obj37 = 0;
			// not recovered: Unmanaged memory load: [A1D90C]
			num2 = 0.0;
			if (obj38 == null)
			{
				audioSource.PlayOneShot(launchClip, 1f);
				obj37 = 0;
				num2 = 1.0;
			}
		}
		bool flag9 = flyClip;
		bool flag10 = !flag9;
		float num3 = (float)num2;
		if (!flag10)
		{
			audioSource.clip = flyClip;
			audioSource.loop = true;
			// not recovered: Unmanaged memory load: [A1DF48]
			num3 = 0f;
			// not recovered: Unmanaged memory load: [A1DF48]
			audioSource.volume = 0f;
			audioSource.Play();
			obj37 = 0;
		}
		Acoustics._0024ZYTqWZ(audioSource);
		List<System.__Canon> list = (List<System.__Canon>)(object)_0024RVeAib;
		System.__Canon[] items = list._items;
		int version = list._version + 1;
		list._version = version;
		bool flag11 = list._size < items.Length;
		object obj39 = !flag11;
		if (obj39 == null)
		{
			int size = list._size + 1;
			list._size = size;
			bool flag12 = list._size < items.Length;
			object obj40 = !flag12;
			if (obj40 == null)
			{
				object obj41 = items + list._size;
				object obj42 = obj41 + 32;
				obj42 = obj2;
				// not recovered: Method not found @1833880
				return;
			}
			goto IL_0926;
		}
		list.AddWithResize((System.__Canon)obj2);
		return;
		IL_0295:
		// not recovered: Unmanaged memory load: [3CD5448]
		object obj43 = 0;
		// not recovered: Method not found @1E8B618
		// not recovered: Unmanaged memory load: [v353 @ X0_v75+18]
		if ((nint)0 < (nint)1)
		{
			goto IL_0362;
		}
		// not recovered: Unmanaged memory load: [v353 @ X0_v75+18]
		object obj44 = 0 & 0xFFFFFFFFL;
		object obj46 = default;
		object obj45 = obj46 + 32;
		object obj47 = 0;
		while (true)
		{
			bool flag13 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj47) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj44);
			object obj48 = !flag13;
			if (obj48 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v578 @ X26_v10+v579 @ X25_v13*8]
			UnityEngine.Object.Destroy((UnityEngine.Object)0);
			// not recovered: Unmanaged memory load: [v353 @ X0_v75+18]
			obj44 = 0;
			obj47++;
			object obj49 = obj47;
			// not recovered: Unmanaged memory load: [v353 @ X0_v75+18]
			if ((nint)obj49 < 0)
			{
				continue;
			}
			goto IL_0362;
		}
		goto IL_0926;
		IL_0437:
		GameObject gameObject4 = default;
		gameObject2 = gameObject4;
		goto IL_045f;
		IL_0926:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
		IL_0362:
		// not recovered: Unmanaged memory load: [3CD5450]
		object obj50 = 0;
		// not recovered: Method not found @1E8B618
		// not recovered: Unmanaged memory load: [v354 @ X0_v78+18]
		bool flag14 = (nint)0 < (nint)1;
		gameObject2 = gameObject4;
		if (flag14)
		{
			goto IL_045f;
		}
		// not recovered: Unmanaged memory load: [v354 @ X0_v78+18]
		object obj51 = 0 & 0xFFFFFFFFL;
		object obj53 = default;
		object obj52 = obj53 + 32;
		object obj54 = 0;
		while (true)
		{
			bool flag15 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj54) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj51);
			object obj55 = !flag15;
			if (obj55 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v408 @ X26_v9+v580 @ X25_v10*8]
			UnityEngine.Object.Destroy((UnityEngine.Object)0);
			// not recovered: Unmanaged memory load: [v354 @ X0_v78+18]
			obj51 = 0;
			obj54++;
			object obj56 = obj54;
			// not recovered: Unmanaged memory load: [v354 @ X0_v78+18]
			if ((nint)obj56 < 0)
			{
				continue;
			}
			goto IL_0437;
		}
		goto IL_0926;
	}

	[Token(Token = "0x6001037")]
	[Address(RVA = "0x1A06D84", Offset = "0x1A02D84", Length = "0x4B8")]
	private void Update()
	{
		float deltaTime = Time.deltaTime;
		List<_0024qRXzKN> list = _0024RVeAib;
		int num = list._size;
		if (list._size < 1)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		object obj8 = default;
		object obj10 = default;
		object obj19 = default;
		float num18 = default;
		float num22 = default;
		UnityEngine.Object obj28 = default;
		string text = default;
		UnityEngine.Object obj31 = default;
		object obj34 = default;
		Vector3 forward = default;
		Vector3 upwards = default;
		do
		{
			num--;
			System.__Canon _Canon = ((List<System.__Canon>)(object)_0024RVeAib)[num];
			// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+4C]
			Vector3 vector;
			float num21;
			Vector3 vector3;
			object obj37;
			float num2;
			if ((nint)0 < (nint)0)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+38]
				num2 = 0f;
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+30]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v492 @ X8_v11+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v498 @ X8_v12+24]
				object obj7 = 0 * obj8;
				// not recovered: Unmanaged memory load: [v498 @ X8_v12+2C]
				float num3 = 0f * gravity;
				object obj9 = obj7 * obj10;
				float num4 = deltaTime * num3;
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+3C]
				object obj11 = 0 + obj9;
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+44]
				float num5 = 0f + num4;
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+54]
				object obj12;
				if ((nint)0 != 0)
				{
					obj12 = 1;
				}
				else
				{
					float time = Time.time;
					float num6 = time;
					// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+48]
					float num7 = num6 - 0f;
					float num8 = num7 - armTime;
					bool flag = num8 < 0f;
					bool flag2 = num8 == 0f;
					object obj13 = num7 ^ armTime;
					object obj14 = num7 ^ num8;
					object obj15 = obj13 & obj14;
					bool flag3 = (nint)obj15 < 0;
					bool flag4 = flag == flag3;
					object obj16 = !flag2;
					object obj17 = flag4 & obj16;
					obj12 = obj17;
				}
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+3C]
				object obj18 = 0 * obj19;
				float num9 = deltaTime;
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+44]
				float num10 = num9 * 0f;
				vector = (Vector3)(obj5 + obj18);
				float num11 = num2 + num10;
				float num12 = (float)vector - (float)obj5;
				float num13 = num11 - num2;
				float num14 = num12 * num12;
				float num15 = num13 * num13;
				// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
				float num16 = num14 + num15;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				float num17 = num18;
				// not recovered: Unmanaged memory load: [A1DF14]
				float num19 = num17 - 0f;
				bool flag5 = num19 < 0f;
				bool flag6 = num19 == 0f;
				float num20 = num18;
				// not recovered: Unmanaged memory load: [A1DF14]
				object obj20 = num20 ^ 0;
				object obj21 = num18 ^ num19;
				object obj22 = obj20 & obj21;
				bool flag7 = (nint)obj22 < 0;
				bool flag8 = flag5 == flag7;
				object obj23 = !flag6;
				object obj24 = flag8 & obj23;
				bool flag9 = (int)(~obj24) != 0 || obj12 == null;
				num21 = num18;
				if (flag9)
				{
					goto IL_099d;
				}
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+34]
				obj5 = 0;
				bool flag10 = obj2 == null;
				object obj25 = !flag10;
				num21 = num18;
				if (obj25 == null)
				{
					num21 = num18;
					obj2 = 1;
				}
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				Vector3 vector2 = (Vector3)(num12 / num16);
				num12 = num13 / num21;
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+30]
				WarNet._0024MNrMsc obj26 = WarNet._0024eLFBOr((Vector3)0, vector2, num21);
				if (!(num22 < num18))
				{
					goto IL_08c0;
				}
				bool flag11 = obj3 == null;
				object obj27 = !flag11;
				if (obj27 == null)
				{
					obj3 = 1;
				}
				bool flag12 = obj28;
				bool flag13 = !flag12;
				object obj29 = !flag13;
				if (obj29 == null)
				{
					bool flag14 = text == null;
					object obj30 = !flag14;
					if (obj30 == null)
					{
						bool flag15 = obj31;
						bool flag16 = !flag15;
						object obj32 = !flag16;
						if (obj32 == null)
						{
							object obj33 = obj34 & 1;
							bool flag17 = obj33 == null;
							object obj35 = !flag17;
							if (obj35 == null)
							{
								// not recovered: Unmanaged memory load: [3CD4870]
								obj = 0;
								goto IL_08c0;
							}
						}
					}
				}
				int num23 = Vehicles._0024BcaPPG((Collider)obj28, text);
				float num24 = num22;
				// not recovered: Unmanaged memory load: [A1DD98]
				float num25 = num24 + 0f;
				if (num25 < 0f)
				{
					num25 = 0f;
				}
				// not recovered: Unmanaged memory load: [3CD4870]
				obj = 0;
				object obj36 = vector2 * obj8;
				float num26 = num12 * num25;
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+30]
				vector3 = (Vector3)(obj36 + 0);
				float num27 = num26;
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+38]
				num11 = num27 + 0f;
				obj37 = 1;
				num2 = num22;
				goto IL_09b4;
			}
			// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+20]
			Vector3 _;
			_0024qRXzKN _2;
			bool _3;
			if ((nint)0 != 0)
			{
				float time2 = Time.time;
				float num28 = time2;
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+4C]
				float num29 = num28 - 0f;
				if ((double)num29 > 1.5)
				{
					// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+30]
					_ = (Vector3)0;
					_2 = (_0024qRXzKN)(object)_Canon;
					_3 = false;
					goto IL_0816;
				}
			}
			continue;
			IL_09b4:
			// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+30]
			_0024vcMxji((_0024qRXzKN)(object)_Canon, (Vector3)0, vector3);
			// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+28]
			UnityEngine.Object obj38 = (UnityEngine.Object)0;
			bool flag18 = obj3 == null;
			object obj39 = !flag18;
			if (obj39 == null)
			{
				obj3 = 1;
			}
			if ((bool)obj38)
			{
				object obj40 = obj;
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+30]
				float num11 = 0f;
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+34]
				float num12 = 0f;
				// not recovered: Unmanaged memory load: [v887 @ X8_v22+98]
				object obj41 = 0;
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+28]
				obj38 = (UnityEngine.Object)0;
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+38]
				num2 = 0f;
				Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+28]
				nint num30 = 0;
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+30]
				nint num31 = 0;
				// not recovered: Unmanaged memory load: [v297 @ X8_v23+18]
				((Transform)num30).SetPositionAndRotation((Vector3)num31, (Quaternion)0);
				// not recovered: Unmanaged memory load: [v297 @ X8_v23+18]
				upwards = (Vector3)0;
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+3C]
				forward = (Vector3)0;
				num21 = (float)vector3;
			}
			object obj42 = obj37 & 1;
			bool flag19 = obj42 == null;
			object obj43 = !flag19;
			if (obj43 == null)
			{
				float time3 = Time.time;
				float num32 = time3;
				// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+48]
				float num33 = num32 - 0f;
				bool flag20 = num33 < life;
				num18 = num21;
				if (flag20)
				{
					continue;
				}
			}
			// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+20]
			if ((nint)0 != 0)
			{
				float time4 = Time.time;
				((Rockets)null)._0024JvLxyl((_0024qRXzKN)(object)_Canon);
				num18 = num21;
				continue;
			}
			// not recovered: Unmanaged memory load: [v287 @ X0_v8 (System.__Canon)+30]
			_ = (Vector3)0;
			num18 = num21;
			_2 = (_0024qRXzKN)(object)_Canon;
			_3 = true;
			goto IL_0816;
			IL_099d:
			vector3 = vector;
			obj37 = 0;
			goto IL_09b4;
			IL_08c0:
			num2 = num22;
			goto IL_099d;
			IL_0816:
			_0024EUmYfC(_2, _, _3);
			((List<System.__Canon>)(object)_0024RVeAib).RemoveAt(num);
		}
		while (num > 0);
	}

	[Token(Token = "0x6001038")]
	[Address(RVA = "0x1A074BC", Offset = "0x1A034BC", Length = "0x26C")]
	private void _0024vcMxji(_0024qRXzKN _1, Vector3 _2, Vector3 _3)
	{
		object obj = _3 - _2;
		object obj3 = default;
		object obj4 = default;
		object obj2 = obj3 - obj4;
		object obj5 = obj2 * obj2;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF14]
		object obj6 = default;
		if ((nint)obj6 < 0)
		{
			return;
		}
		Camera main = Camera.main;
		if ((bool)main)
		{
			Transform transform = main.transform;
			Vector3 position = transform.position;
			// not recovered: Unmanaged memory load: [A1DF14]
			object obj7 = 0 - _3;
			object obj9 = default;
			object obj8 = obj5 - obj9;
			object obj10 = obj4 - obj3;
			object obj11 = obj7 * obj7;
			object obj12 = obj8 * obj8;
			object obj13 = obj11 + obj12;
			object obj14 = obj10 * obj10;
			object obj15 = obj14 + obj13;
			if ((nint)obj15 > 1163984896)
			{
				return;
			}
		}
		float num = _1._0024mlxcUD;
		float num2 = _1._0024mlxcUD;
		bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
		double num3 = _1._0024mlxcUD;
		if (!flag)
		{
			object obj16 = obj / obj6;
			// not recovered: Unmanaged memory load: [A1DB10]
			object obj17 = obj16 * 0;
			Vector3 _4 = (Vector3)(0 - obj16);
			object obj18 = 0;
			bool flag3;
			do
			{
				bool flag2 = obj18 == null;
				object obj19 = !flag2;
				if (obj19 == null)
				{
					obj18 = 1;
				}
				float num4 = (float)obj16 * num;
				float num5 = (float)_2 + num4;
				Vector3 _5 = (Vector3)(num5 - obj17);
				GunFX._0024ygNrby(_5, _4);
				double num6 = (double)puffSpacing * 7.0;
				double num7 = (_1._0024YjyhkT ? num6 : ((double)puffSpacing));
				num3 = (double)num + num7;
				flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
				num = (float)num3;
			}
			while (flag3);
		}
		double num8 = num3 - (double)obj6;
		_1._0024mlxcUD = (float)num8;
	}

	[Token(Token = "0x6001039")]
	[Address(RVA = "0x1A07728", Offset = "0x1A03728", Length = "0x1A0")]
	private void _0024JvLxyl(_0024qRXzKN _1)
	{
		if (_1 != null)
		{
			if (!_1._0024aVLouD)
			{
				return;
			}
			if ((object)_1._0024aVLouD != null)
			{
				// not recovered: Unmanaged memory load: [3CD51F0]
				object obj = 0;
				// not recovered: Method not found @1E46204
				object obj2 = default;
				if (obj2 != null)
				{
					// not recovered: Unmanaged memory load: [v130 @ X0_v12+18]
					object obj3 = 0;
					// not recovered: Unmanaged memory load: [v130 @ X0_v12+18]
					if ((nint)0 < (nint)1)
					{
						goto IL_0160;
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
						// not recovered: Unmanaged memory load: [v56 @ X22_v9+v61 @ X21_v12*8]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v56 @ X22_v9+v61 @ X21_v12*8]
							((Renderer)0).enabled = false;
							// not recovered: Unmanaged memory load: [v130 @ X0_v12+18]
							obj3 = 0;
							obj5++;
							object obj7 = obj5;
							// not recovered: Unmanaged memory load: [v130 @ X0_v12+18]
							if ((nint)obj7 < 0)
							{
								continue;
							}
							goto IL_0160;
						}
						goto IL_031a;
					}
					goto IL_0328;
				}
			}
		}
		goto IL_031a;
		IL_0160:
		if ((object)_1._0024aVLouD != null)
		{
			// not recovered: Unmanaged memory load: [3CD76E0]
			object obj8 = 0;
			// not recovered: Method not found @1E46204
			object obj9 = default;
			if (obj9 != null)
			{
				// not recovered: Unmanaged memory load: [v133 @ X0_v15+18]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [v133 @ X0_v15+18]
				if ((nint)0 < (nint)1)
				{
					goto IL_0287;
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
					// not recovered: Unmanaged memory load: [v58 @ X22_v8+v63 @ X21_v9*8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v58 @ X22_v8+v63 @ X21_v9*8]
						((Behaviour)0).enabled = false;
						// not recovered: Unmanaged memory load: [v133 @ X0_v15+18]
						obj10 = 0;
						obj12++;
						object obj14 = obj12;
						// not recovered: Unmanaged memory load: [v133 @ X0_v15+18]
						if ((nint)obj14 < 0)
						{
							continue;
						}
						goto IL_0287;
					}
					goto IL_031a;
				}
				goto IL_0328;
			}
		}
		goto IL_031a;
		IL_0328:
		throw new IndexOutOfRangeException();
		IL_031a:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0328;
		IL_0287:
		if ((object)_1._0024aVLouD != null)
		{
			// not recovered: Unmanaged memory load: [3CD76D8]
			object obj15 = 0;
			// not recovered: Method not found @1E45870
			UnityEngine.Object obj16 = default;
			if (!obj16)
			{
				return;
			}
			if ((object)obj16 != null)
			{
				((AudioSource)obj16).Stop();
				return;
			}
		}
		goto IL_031a;
	}

	[Token(Token = "0x600103A")]
	[Address(RVA = "0x1A0723C", Offset = "0x1A0323C", Length = "0x280")]
	private void _0024EUmYfC(_0024qRXzKN _1, Vector3 _2, bool _3)
	{
		if (_1 != null)
		{
			if ((bool)_1._0024aVLouD)
			{
				if ((object)_1._0024aVLouD == null)
				{
					goto IL_02be;
				}
				GameObject obj = _1._0024aVLouD.gameObject;
				UnityEngine.Object.Destroy(obj);
			}
			// not recovered: Unmanaged memory load: [3CD5418]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v274 @ X8_v10+98]
			object obj4 = 0;
			if ((bool)(UnityEngine.Object)obj4)
			{
				object obj5 = obj2;
				// not recovered: Unmanaged memory load: [v302 @ X8_v26+98]
				object obj6 = 0;
				if (obj6 == null)
				{
					goto IL_02be;
				}
				((Grenades)obj6)._0024vzitZb(_2, _1._0024ISJPNn, 1f, _1._0024bfLYEV);
			}
			if (!_3)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj7 = 0;
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [v329 @ X0_v20+98]
			object obj9 = 0;
			if (!(UnityEngine.Object)obj9)
			{
				return;
			}
			if (_0024PpDPNJ != null)
			{
				byte[] array = default;
				array[0] = 19;
				if (_0024PpDPNJ != null)
				{
					byte[] array2 = default;
					array2[1] = 1;
					byte[] array3 = _0024PpDPNJ;
					if (_0024PpDPNJ != null)
					{
						bool flag = array3.Length < 2;
						object obj10 = !flag;
						object obj11 = array3.Length - 2;
						bool flag2 = obj11 == null;
						object obj12 = ~obj10;
						object obj13 = obj12 | flag2;
						if (obj13 != null)
						{
							goto IL_02cc;
						}
						array3[2] = (byte)_1._0024gwwJbU;
						int _4 = default;
						_0024qwCzNX(_0024PpDPNJ, ref _4, _2);
						byte[] array4 = _0024PpDPNJ;
						if (_0024PpDPNJ != null)
						{
							bool flag3 = _4 < array4.Length;
							object obj14 = !flag3;
							if (obj14 != null)
							{
								goto IL_02cc;
							}
							object obj15 = _0024PpDPNJ + _4;
							object obj16 = _1._0024bfLYEV + 1;
							if (obj9 != null)
							{
								int _5 = _4 + 1;
								((PlayerNetwork)obj9)._0024JyIUcS(_0024PpDPNJ, _5, true);
								return;
							}
						}
					}
				}
			}
		}
		goto IL_02be;
		IL_02cc:
		throw new IndexOutOfRangeException();
		IL_02be:
		NullReferenceException ex = new NullReferenceException();
		goto IL_02cc;
	}

	[Token(Token = "0x600103B")]
	[Address(RVA = "0x1A078C8", Offset = "0x1A038C8", Length = "0x420")]
	public void _0024BFxjrw(string _1, byte[] _2, int _3)
	{
		if (_3 < 3)
		{
			return;
		}
		Vector3 vector3 = default;
		int _6;
		bool flag7;
		if (_2 != null)
		{
			bool flag = _2.Length < 1;
			object obj = !flag;
			object obj2 = _2.Length - 1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 != null)
			{
				goto IL_04c9;
			}
			int _4 = default;
			if (_2[1] == 0)
			{
				bool flag3 = _3 < 27;
				object obj5 = !flag3;
				object obj6 = ~obj5;
				if (obj6 != null)
				{
					return;
				}
				Vector3 vector = _0024QnWkHa(_2, ref _4);
				Vector3 vector2 = _0024QnWkHa(_2, ref _4);
				if (_0024uJNaVh._0024UqTaeL(_1, vector3))
				{
					object obj7 = vector3 * vector3;
					object obj9 = default;
					object obj8 = obj9 * obj9;
					object obj10 = obj7 + obj8;
					object obj12 = default;
					object obj11 = obj12 * obj12;
					object obj13 = obj11 + obj10;
					// not recovered: Unmanaged memory load: [A1DE70]
					bool flag4 = (nint)obj13 <= 0;
					Vector3 _5 = vector3;
					if (!flag4)
					{
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						// not recovered: Unmanaged memory load: [A1DE70]
						object obj14 = vector3 / 0;
						_5 = (Vector3)(obj14 * 1137180672);
					}
					_0024PBhzME(_2[2], _1, _3: true, vector3, _5);
				}
				return;
			}
			bool flag5 = _3 < 15;
			object obj15 = !flag5;
			object obj16 = ~obj15;
			if (obj16 != null)
			{
				return;
			}
			Vector3 vector4 = _0024QnWkHa(_2, ref _4);
			if (_4 < _3)
			{
				bool flag6 = _4 < _2.Length;
				object obj17 = !flag6;
				if (obj17 != null)
				{
					goto IL_04c9;
				}
				object obj18 = _2 + _4;
				// not recovered: Unmanaged memory load: [v501 @ X8_v42+20]
				_6 = (int)(-1);
			}
			else
			{
				_6 = -1;
			}
			if (!_0024uJNaVh._0024XivJNt(_1))
			{
				return;
			}
			flag7 = _0024uJNaVh._0024Idfrvv(_1);
			List<_0024qRXzKN> list = _0024RVeAib;
			if (_0024RVeAib != null)
			{
				int num = list._size;
				if (list._size < 1)
				{
					goto IL_03d0;
				}
				while (_0024RVeAib != null)
				{
					num--;
					System.__Canon _Canon = ((List<System.__Canon>)(object)_0024RVeAib)[num];
					if (_Canon == null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v287 @ X0_v52 (System.__Canon)+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v287 @ X0_v52 (System.__Canon)+18]
						bool flag8 = (string)0 != _1;
						bool flag9 = !flag8;
						object obj19 = !flag9;
						if (obj19 == null)
						{
							// not recovered: Unmanaged memory load: [v287 @ X0_v52 (System.__Canon)+10]
							if ((nint)0 == (int)_2[2])
							{
								_0024EUmYfC((_0024qRXzKN)(object)_Canon, vector3, _3: false);
								if (_0024RVeAib == null)
								{
									break;
								}
								((List<System.__Canon>)(object)_0024RVeAib).RemoveAt(num);
								return;
							}
						}
					}
					if (num > 0)
					{
						continue;
					}
					goto IL_03d0;
				}
			}
		}
		goto IL_04bb;
		IL_03d0:
		if (!flag7 || !_0024uJNaVh._0024GeBMpQ(_1, vector3, 900f))
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD5418]
		object obj20 = 0;
		object obj21 = obj20;
		// not recovered: Unmanaged memory load: [v623 @ X9_v6+98]
		object obj22 = 0;
		if (!(UnityEngine.Object)obj22)
		{
			return;
		}
		object obj23 = obj20;
		// not recovered: Unmanaged memory load: [v644 @ X8_v34+98]
		object obj24 = 0;
		if (obj24 != null)
		{
			((Grenades)obj24)._0024vzitZb(vector3, _1, 1f, _6);
			return;
		}
		goto IL_04bb;
		IL_04c9:
		throw new IndexOutOfRangeException();
		IL_04bb:
		NullReferenceException ex = new NullReferenceException();
		goto IL_04c9;
	}

	[Token(Token = "0x600103C")]
	[Address(RVA = "0x1A06C98", Offset = "0x1A02C98", Length = "0x4C")]
	private static void _0024qwCzNX(byte[] _1, ref int _2, Vector3 _3)
	{
		_0024XErYTL(_1, ref _2, (float)_3);
		float _4 = default;
		_0024XErYTL(_1, ref _2, _4);
		float _5 = default;
		_0024XErYTL(_1, ref _2, _5);
	}

	[Token(Token = "0x600103D")]
	[Address(RVA = "0x1A07D3C", Offset = "0x1A03D3C", Length = "0xA8")]
	private static void _0024XErYTL(byte[] _1, ref int _2, float _3)
	{
		int value = _2.m_value + 1;
		_2.m_value = value;
		bool flag = _2.m_value < _1.Length;
		object obj = !flag;
		if (obj == null)
		{
			object obj2 = _1 + _2.m_value;
			int value2 = _2.m_value + 1;
			_2.m_value = value2;
			bool flag2 = _2.m_value < _1.Length;
			object obj3 = !flag2;
			if (obj3 == null)
			{
				object obj4 = _3 >> 8;
				object obj5 = _1 + _2.m_value;
				int value3 = _2.m_value + 1;
				_2.m_value = value3;
				bool flag3 = _2.m_value < _1.Length;
				object obj6 = !flag3;
				if (obj6 == null)
				{
					object obj7 = _3 >> 16;
					object obj8 = _1 + _2.m_value;
					int value4 = _2.m_value + 1;
					_2.m_value = value4;
					bool flag4 = _2.m_value < _1.Length;
					object obj9 = !flag4;
					if (obj9 == null)
					{
						object obj10 = _3 >> 24;
						object obj11 = _1 + _2.m_value;
						return;
					}
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x600103E")]
	[Address(RVA = "0x1A07CE8", Offset = "0x1A03CE8", Length = "0x54")]
	private static Vector3 _0024QnWkHa(byte[] _1, ref int _2)
	{
		float num = _0024VmJZSz(_1, ref _2);
		float num2 = _0024VmJZSz(_1, ref _2);
		float num3 = _0024VmJZSz(_1, ref _2);
		return (Vector3)_1;
	}

	[Token(Token = "0x600103F")]
	[Address(RVA = "0x1A07DE4", Offset = "0x1A03DE4", Length = "0x80")]
	private static float _0024VmJZSz(byte[] _1, ref int _2)
	{
		bool flag = _2.m_value < _1.Length;
		object obj = !flag;
		if (obj == null)
		{
			object obj2 = _2.m_value + 1;
			bool flag2 = (nint)obj2 < _1.Length;
			object obj3 = !flag2;
			if (obj3 == null)
			{
				object obj4 = _2.m_value + 2;
				bool flag3 = (nint)obj4 < _1.Length;
				object obj5 = !flag3;
				if (obj5 == null)
				{
					object obj6 = _2.m_value + 3;
					bool flag4 = (nint)obj6 < _1.Length;
					object obj7 = !flag4;
					if (obj7 == null)
					{
						object obj8 = (object)_1 + obj2;
						object obj9 = _1 + _2.m_value;
						object obj10 = _1 + 32;
						int value = _2.m_value + 4;
						_2.m_value = value;
						// not recovered: Unmanaged memory load: [v127 @ X12_v4+20]
						nint num = 0;
						// not recovered: Unmanaged memory load: [v126 @ X11_v3+20]
						object obj11 = num | 0;
						// not recovered: Unmanaged memory load: [v105 @ X13_v1+v81 @ X9_v3]
						object obj12 = obj11 | 0;
						// not recovered: Unmanaged memory load: [v105 @ X13_v1+v80 @ X10_v3]
						return obj12 | 0;
					}
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6001040")]
	[Address(RVA = "0x1A07E64", Offset = "0x1A03E64", Length = "0xD8")]
	public Rockets()
	{
		// not recovered: Unmanaged memory load: [3CD76E8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj2 = 0;
		shellAbove = 80f;
		// not recovered: Unmanaged memory load: [A1F240]
		speed = 0f;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj3 = this + 88;
		obj3 = list;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj4 = this + 96;
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
		puffSpacing = 0.45f;
		base._002Ector();
	}
}
