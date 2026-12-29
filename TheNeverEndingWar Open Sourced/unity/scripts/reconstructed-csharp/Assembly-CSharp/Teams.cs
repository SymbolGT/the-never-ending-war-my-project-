using System;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using UnityEngine;

[Token(Token = "0x2000206")]
public class Teams : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000207")]
	public class Side
	{
		[Token(Token = "0x4001588")]
		[FieldOffset(Offset = "0x10")]
		public string title;

		[Token(Token = "0x4001589")]
		[FieldOffset(Offset = "0x18")]
		public GorillaBodyRig rig;

		[Token(Token = "0x400158A")]
		[FieldOffset(Offset = "0x20")]
		public Transform[] spawns;

		[Token(Token = "0x400158B")]
		[FieldOffset(Offset = "0x28")]
		public BoxCollider safeZone;

		[Token(Token = "0x400158C")]
		[FieldOffset(Offset = "0x30")]
		public Color color;

		[NonSerialized]
		[Token(Token = "0x400158D")]
		[FieldOffset(Offset = "0x40")]
		public GameObject template;

		[Token(Token = "0x6001103")]
		[Address(RVA = "0x1A1BC5C", Offset = "0x1A17C5C", Length = "0x60")]
		public Side()
		{
			// not recovered: Unmanaged memory load: [3CD4A68]
			object obj = 0;
			object obj2 = this + 16;
			obj2 = obj;
			// not recovered: Method not found @1833880
			color = (Color)0;
			base._002Ector();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x400157D")]
	private static Teams _0024TFCOls;

	[CompilerGenerated]
	[Token(Token = "0x400157E")]
	private static Action<int> _0024PNnzJi;

	[Token(Token = "0x400157F")]
	[FieldOffset(Offset = "0x20")]
	public Side[] sides;

	[Token(Token = "0x4001580")]
	[FieldOffset(Offset = "0x28")]
	public float enemyPush;

	[Token(Token = "0x4001581")]
	[FieldOffset(Offset = "0x2C")]
	public float spawnSpread;

	[Token(Token = "0x4001582")]
	[FieldOffset(Offset = "0x30")]
	public int barrierLayer;

	[Token(Token = "0x4001583")]
	[FieldOffset(Offset = "0x38")]
	public GameObject[] baseWalls;

	[CompilerGenerated]
	[Token(Token = "0x4001584")]
	private static int _0024rrbueJ;

	[Token(Token = "0x4001585")]
	[FieldOffset(Offset = "0x40")]
	private GorillaBodyRig _0024TuHsai;

	[Token(Token = "0x4001586")]
	[FieldOffset(Offset = "0x48")]
	private float _0024gQKioV;

	[Token(Token = "0x4001587")]
	[FieldOffset(Offset = "0x4C")]
	private bool _0024bHthax;

	[Token(Token = "0x17000240")]
	public static Teams _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x60010EA")]
		[Address(RVA = "0x1A19694", Offset = "0x1A15694", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			return (Teams)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60010EB")]
		[Address(RVA = "0x1A196EC", Offset = "0x1A156EC", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000241")]
	public static int _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x60010EE")]
		[Address(RVA = "0x1A1993C", Offset = "0x1A1593C", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+10]
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60010EF")]
		[Address(RVA = "0x1A19994", Offset = "0x1A15994", Length = "0x5C")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x17000242")]
	public GorillaBodyRig _0024RNniif
	{
		[Token(Token = "0x60010F0")]
		[Address(RVA = "0x1A199F0", Offset = "0x1A159F0", Length = "0x8")]
		get
		{
			return _0024TuHsai;
		}
	}

	[Token(Token = "0x17000243")]
	public bool _0024rBVOZE
	{
		[Token(Token = "0x60010F1")]
		[Address(RVA = "0x1A199F8", Offset = "0x1A159F8", Length = "0x24")]
		get
		{
			float time = Time.time;
			float num = time - _0024gQKioV;
			return num < 0f;
		}
	}

	[Token(Token = "0x14000003")]
	public static event Action<int> _0024RDPaOs
	{
		[CompilerGenerated]
		[Token(Token = "0x60010EC")]
		[Address(RVA = "0x1A19754", Offset = "0x1A15754", Length = "0xF4")]
		add
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD7950]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v4+8]
			Delegate obj5 = (Delegate)0;
			object obj7 = default;
			Delegate obj13 = default;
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
				// not recovered: Unmanaged memory load: [v101 @ X8_v6+98]
				object obj11 = (nint)0 + (nint)8;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj12 = (((object)obj13 != obj5) ? obj13 : obj5);
				// not recovered: Unmanaged memory load: [v101 @ X8_v6+98]
				object obj14 = (nint)0 + (nint)8;
				// not recovered: Method not found @1835088
				bool flag2 = (object)obj12 != obj5;
				obj5 = obj12;
				if (!flag2)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x60010ED")]
		[Address(RVA = "0x1A19848", Offset = "0x1A15848", Length = "0xF4")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD7950]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v4+8]
			Delegate obj5 = (Delegate)0;
			object obj7 = default;
			Delegate obj13 = default;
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
				// not recovered: Unmanaged memory load: [v101 @ X8_v6+98]
				object obj11 = (nint)0 + (nint)8;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj12 = (((object)obj13 != obj5) ? obj13 : obj5);
				// not recovered: Unmanaged memory load: [v101 @ X8_v6+98]
				object obj14 = (nint)0 + (nint)8;
				// not recovered: Method not found @1835088
				bool flag2 = (object)obj12 != obj5;
				obj5 = obj12;
				if (!flag2)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[Token(Token = "0x60010F2")]
	[Address(RVA = "0x1A19A1C", Offset = "0x1A15A1C", Length = "0x4EC")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v85 @ X0_v6+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v116 @ X0_v11+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CD48D8]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [3CD7958]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [3CD5068]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [3CD5948]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [3CD5060]
		object obj11 = 0;
		_ = 4294967295L;
		object obj12 = 0;
		int num = 0;
		int num2;
		do
		{
			num2 = barrierLayer;
			bool flag = obj12 == null;
			object obj13 = !flag;
			if (obj13 == null)
			{
				object obj14 = obj7;
				// not recovered: Unmanaged memory load: [v181 @ X0_v85+DC]
				obj6 = 0;
				obj12 = 1;
			}
			Physics.IgnoreLayerCollision(num2, num, ignore: true);
			num++;
			bool flag2 = num < 32;
			object obj15 = !flag2;
		}
		while (num != 32);
		Side[] array = sides;
		bool flag3 = sides == null;
		bool flag4 = true;
		if (!flag3)
		{
			object obj17 = default;
			object obj16 = obj17;
			bool flag5 = true;
			object obj18 = 0;
			object obj19 = 0;
			object obj20 = obj12;
			int num3 = num2;
			Side[] array2 = sides;
			object obj28 = default;
			object obj29 = default;
			object obj38;
			int num4 = default;
			do
			{
				bool flag6 = (nint)obj19 < array2.Length;
				object obj15 = !flag6;
				bool flag7 = (nint)obj19 >= array2.Length;
				obj17 = obj16;
				flag4 = flag5;
				obj7 = obj18;
				object obj21 = obj19;
				obj12 = obj20;
				array = array2;
				object obj27;
				if (!flag7)
				{
					bool flag8 = (nint)obj19 < array2.Length;
					obj15 = !flag8;
					if (obj15 != null)
					{
						goto IL_0d50;
					}
					array = (Side[])(object)((object)array2 + obj19);
					Side side = array[0];
					if (array[0] != null)
					{
						num2 = (int)side.rig;
						bool flag9 = obj18 == null;
						object obj22 = !flag9;
						if (obj22 == null)
						{
							// not recovered: Unmanaged memory load: [3CD47C0]
							object obj23 = 0;
							object obj24 = obj23;
							// not recovered: Unmanaged memory load: [v523 @ X0_v81+DC]
							array = (Side[])0;
							obj18 = 1;
						}
						bool flag10 = (UnityEngine.Object)num2;
						bool flag11 = !flag10;
						num3 = (flag10 ? 1 : 0);
						if (!flag11)
						{
							bool flag12 = (object)side.rig == null;
							obj17 = obj16;
							flag4 = flag5;
							obj7 = obj18;
							obj21 = obj19;
							obj12 = obj20;
							if (flag12)
							{
								break;
							}
							GameObject gameObject = side.rig.gameObject;
							bool flag13 = (object)gameObject == null;
							obj17 = obj16;
							flag4 = flag5;
							obj7 = obj18;
							obj21 = obj19;
							obj12 = obj20;
							if (flag13)
							{
								break;
							}
							if (gameObject.activeSelf)
							{
								bool flag14 = _0024TuHsai;
								bool flag15 = !flag14;
								object obj25 = !flag15;
								if (obj25 == null)
								{
									object obj26 = this + 64;
									_0024TuHsai = side.rig;
									// not recovered: Method not found @1833880
								}
							}
							bool flag16 = (object)side.rig == null;
							obj17 = obj16;
							flag4 = flag5;
							obj7 = obj18;
							obj21 = obj19;
							obj12 = obj20;
							if (flag16)
							{
								break;
							}
							GameObject gameObject2 = side.rig.gameObject;
							// not recovered: Unmanaged memory load: [3CD5098]
							array = (Side[])0;
							// not recovered: Method not found @1F3ACEC
							obj27 = array[0] + 64;
							obj27 = obj28;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v404 @ X20_v18-30]
							string text = (string)0 + (string)obj8;
							bool flag17 = obj27 == null;
							obj17 = obj16;
							flag4 = false;
							obj7 = obj18;
							obj21 = obj19;
							obj12 = obj20;
							if (flag17)
							{
								break;
							}
							((UnityEngine.Object)obj27).name = text;
							bool flag18 = obj27 == null;
							obj17 = obj16;
							flag4 = false;
							obj7 = obj18;
							obj21 = obj19;
							obj12 = obj20;
							if (flag18)
							{
								break;
							}
							((GameObject)obj27).SetActive(false);
							bool flag19 = obj27 == null;
							obj17 = obj16;
							flag4 = false;
							obj7 = obj18;
							obj21 = obj19;
							obj12 = obj20;
							if (flag19)
							{
								break;
							}
							flag4 = (byte)(int)obj9 != 0;
							// not recovered: Method not found @1E8B618
							bool flag20 = obj29 == null;
							obj17 = obj16;
							obj7 = obj18;
							obj21 = obj19;
							obj12 = obj20;
							if (flag20)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v354 @ X0_v65+18]
							array = (Side[])0;
							// not recovered: Unmanaged memory load: [v354 @ X0_v65+18]
							bool flag21 = (nint)0 < (nint)1;
							obj15 = !flag21;
							// not recovered: Unmanaged memory load: [v354 @ X0_v65+18]
							flag7 = (nint)0 < (nint)1;
							if (flag7)
							{
								goto IL_06bd;
							}
							obj17 = obj29 + 32;
							bool flag22 = (byte)(int)obj9 != 0;
							bool flag23 = flag7;
							obj12 = 0;
							// not recovered: Unmanaged memory load: [v354 @ X0_v65+18]
							Side[] array3 = (Side[])0;
							while (true)
							{
								bool flag24 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) < System.Runtime.CompilerServices.Unsafe.As<Side[], UIntPtr>(ref array3);
								obj15 = !flag24;
								if (obj15 != null)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v210 @ X24_v2+v345 @ X22_v5*8]
								bool flag25 = (nint)0 == 0;
								flag4 = flag22;
								obj7 = obj18;
								obj21 = obj19;
								flag7 = flag23;
								array = array3;
								if (flag25)
								{
									goto end_IL_106f;
								}
								// not recovered: Unmanaged memory load: [v210 @ X24_v2+v345 @ X22_v5*8]
								GameObject gameObject3 = ((Component)0).gameObject;
								bool flag26 = (object)gameObject3 == null;
								flag4 = flag22;
								obj7 = obj18;
								obj21 = obj19;
								flag7 = flag23;
								array = array3;
								if (flag26)
								{
									goto end_IL_106f;
								}
								gameObject3.layer = 0;
								// not recovered: Unmanaged memory load: [v354 @ X0_v65+18]
								array = (Side[])0;
								obj20 = obj12 + 1;
								object obj30 = obj20;
								// not recovered: Unmanaged memory load: [v354 @ X0_v65+18]
								bool flag27 = (nint)obj30 < 0;
								obj15 = !flag27;
								object obj31 = obj20;
								// not recovered: Unmanaged memory load: [v354 @ X0_v65+18]
								flag7 = (nint)obj31 < 0;
								obj16 = obj17;
								flag4 = false;
								flag22 = false;
								flag23 = flag7;
								obj12 = obj20;
								// not recovered: Unmanaged memory load: [v354 @ X0_v65+18]
								array3 = (Side[])0;
								if (flag7)
								{
									continue;
								}
								goto IL_06bd;
							}
							goto IL_0d50;
						}
					}
					goto IL_0e09;
				}
				UnityEngine.Object obj32 = _0024TuHsai;
				bool flag28 = obj7 == null;
				object obj33 = !flag28;
				if (obj33 == null)
				{
					// not recovered: Unmanaged memory load: [3CD47C0]
					object obj34 = 0;
					object obj35 = obj34;
					// not recovered: Unmanaged memory load: [v455 @ X0_v41+DC]
					array = (Side[])0;
					obj7 = 1;
				}
				bool flag29 = obj32;
				Side[] array4 = sides;
				bool flag30 = !flag29;
				object obj36 = !flag30;
				if (obj36 == null)
				{
					if (sides == null)
					{
						break;
					}
					if (array4.Length != 0)
					{
						array = (Side[])(object)array4[0];
						if (array4[0] != null)
						{
							object obj37 = this + 64;
							_0024TuHsai = (GorillaBodyRig)array.Length;
							// not recovered: Method not found @1833880
							array4 = sides;
							goto IL_0f4c;
						}
					}
					goto IL_0ab6;
				}
				goto IL_0f4c;
				IL_0e09:
				array = sides;
				obj21 = obj19 + 1;
				bool flag31 = sides == null;
				obj38 = !flag31;
				obj17 = obj16;
				flag4 = flag5;
				obj7 = obj18;
				obj12 = obj20;
				obj19 = obj21;
				array2 = sides;
				continue;
				IL_08ea:
				bool flag32 = obj27 == null;
				obj17 = obj16;
				obj7 = obj18;
				obj21 = obj19;
				obj12 = obj20;
				if (flag32)
				{
					break;
				}
				// not recovered: Method not found @1E8AD04
				bool flag33 = num3 == 0;
				obj17 = obj16;
				obj7 = obj18;
				obj21 = obj19;
				obj12 = obj20;
				if (flag33)
				{
					break;
				}
				_ = 0;
				_ = 0;
				_ = 0;
				flag5 = flag4;
				num2 = num4;
				goto IL_0e09;
				IL_0f4c:
				if (array4 == null)
				{
					break;
				}
				goto IL_0ab6;
				IL_06bd:
				bool flag34 = obj27 == null;
				obj17 = obj16;
				obj7 = obj18;
				obj21 = obj19;
				obj12 = obj20;
				if (flag34)
				{
					break;
				}
				flag4 = (byte)(int)obj10 != 0;
				// not recovered: Method not found @1E8B618
				bool flag35 = num4 == 0;
				obj17 = obj16;
				obj7 = obj18;
				obj21 = obj19;
				obj12 = obj20;
				if (flag35)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v358 @ X0_v68 (System.Int32)+18]
				array = (Side[])0;
				// not recovered: Unmanaged memory load: [v358 @ X0_v68 (System.Int32)+18]
				bool flag36 = (nint)0 < (nint)1;
				obj15 = !flag36;
				// not recovered: Unmanaged memory load: [v358 @ X0_v68 (System.Int32)+18]
				flag7 = (nint)0 < (nint)1;
				if (flag7)
				{
					goto IL_08ea;
				}
				obj17 = num4 + 32;
				bool flag37 = (byte)(int)obj10 != 0;
				bool flag38 = flag7;
				obj12 = 0;
				// not recovered: Unmanaged memory load: [v358 @ X0_v68 (System.Int32)+18]
				Side[] array5 = (Side[])0;
				while (true)
				{
					bool flag39 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) < System.Runtime.CompilerServices.Unsafe.As<Side[], UIntPtr>(ref array5);
					obj15 = !flag39;
					if (obj15 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v210 @ X24_v2+v345 @ X22_v5*8]
					bool flag40 = (nint)0 == 0;
					flag4 = flag37;
					obj7 = obj18;
					obj21 = obj19;
					flag7 = flag38;
					array = array5;
					if (flag40)
					{
						goto end_IL_106f;
					}
					// not recovered: Unmanaged memory load: [v210 @ X24_v2+v345 @ X22_v5*8]
					((Renderer)0).allowOcclusionWhenDynamic = false;
					// not recovered: Unmanaged memory load: [v358 @ X0_v68 (System.Int32)+18]
					array = (Side[])0;
					obj20 = obj12 + 1;
					object obj39 = obj20;
					// not recovered: Unmanaged memory load: [v358 @ X0_v68 (System.Int32)+18]
					bool flag41 = (nint)obj39 < 0;
					obj15 = !flag41;
					object obj40 = obj20;
					// not recovered: Unmanaged memory load: [v358 @ X0_v68 (System.Int32)+18]
					flag7 = (nint)obj40 < 0;
					obj16 = obj17;
					flag4 = false;
					flag37 = false;
					flag38 = flag7;
					obj12 = obj20;
					// not recovered: Unmanaged memory load: [v358 @ X0_v68 (System.Int32)+18]
					array5 = (Side[])0;
					if (flag7)
					{
						continue;
					}
					goto IL_08ea;
				}
				goto IL_0d50;
				IL_0ab6:
				if (array4.Length < 1)
				{
					return;
				}
				array = (Side[])(array4.Length & 0xFFFFFFFFL);
				obj8 = array4 + 32;
				obj17 = 0;
				while (true)
				{
					bool flag42 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17) < System.Runtime.CompilerServices.Unsafe.As<Side[], UIntPtr>(ref array);
					obj15 = !flag42;
					if (obj15 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v201 @ X25_v4+v210 @ X24_v2*8]
					obj9 = 0;
					// not recovered: Unmanaged memory load: [v201 @ X25_v4+v210 @ X24_v2*8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v198 @ X26_v4+18]
						obj32 = (UnityEngine.Object)0;
						bool flag43 = obj7 == null;
						object obj41 = !flag43;
						if (obj41 == null)
						{
							// not recovered: Unmanaged memory load: [3CD47C0]
							object obj42 = 0;
							object obj43 = obj42;
							// not recovered: Unmanaged memory load: [v657 @ X0_v36+DC]
							array = (Side[])0;
							obj7 = 1;
						}
						if ((bool)obj32)
						{
							// not recovered: Unmanaged memory load: [v198 @ X26_v4+18]
							flag29 = (UnityEngine.Object)0 != _0024TuHsai;
							bool flag44 = !flag29;
							flag4 = false;
							if (!flag44)
							{
								// not recovered: Unmanaged memory load: [v198 @ X26_v4+18]
								bool flag45 = (nint)0 == 0;
								flag4 = false;
								if (flag45)
								{
									goto end_IL_106f;
								}
								// not recovered: Unmanaged memory load: [v198 @ X26_v4+18]
								GameObject gameObject4 = ((Component)0).gameObject;
								bool flag46 = (object)gameObject4 == null;
								flag4 = false;
								if (flag46)
								{
									goto end_IL_106f;
								}
								flag29 = gameObject4.activeSelf;
								bool flag47 = !flag29;
								flag4 = false;
								if (!flag47)
								{
									// not recovered: Unmanaged memory load: [v198 @ X26_v4+18]
									bool flag48 = (nint)0 == 0;
									flag4 = false;
									if (flag48)
									{
										goto end_IL_106f;
									}
									// not recovered: Unmanaged memory load: [v198 @ X26_v4+18]
									GameObject gameObject5 = ((Component)0).gameObject;
									bool flag49 = (object)gameObject5 == null;
									flag4 = false;
									if (flag49)
									{
										goto end_IL_106f;
									}
									gameObject5.SetActive(value: false);
									flag4 = false;
									flag29 = (byte)(int)gameObject5 != 0;
								}
							}
						}
					}
					array = (Side[])array4.Length;
					obj17++;
					if ((nint)obj17 >= array4.Length)
					{
						return;
					}
				}
				goto IL_0d50;
				IL_0d50:
				throw new IndexOutOfRangeException();
				continue;
				end_IL_106f:
				break;
			}
			while (obj38 != null);
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x60010F3")]
	[Address(RVA = "0x1A19F08", Offset = "0x1A15F08", Length = "0x70")]
	public GameObject _0024pGJhbq(int _1)
	{
		Side[] array = sides;
		int num = (int)(_1 & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		int num2;
		if (obj == null)
		{
			if (sides != null)
			{
				if (array.Length <= _1)
				{
					goto IL_00f5;
				}
				object obj2 = sides + _1;
				// not recovered: Unmanaged memory load: [v61 @ X9_v6+20]
				num2 = (((nint)0 != 0) ? _1 : 0);
				goto IL_01b5;
			}
		}
		else if (sides != null)
		{
			goto IL_00f5;
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_019d;
		IL_01b5:
		if (array.Length != 0)
		{
			bool flag2 = num2 < array.Length;
			object obj3 = !flag2;
			if (obj3 != null)
			{
				goto IL_019d;
			}
			object obj4 = sides + num2;
			// not recovered: Unmanaged memory load: [v157 @ X8_v4+20]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v157 @ X8_v4+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v127 @ X8_v5+40]
				return (GameObject)0;
			}
		}
		return null;
		IL_00f5:
		num2 = 0;
		goto IL_01b5;
		IL_019d:
		return (GameObject)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x60010F4")]
	[Address(RVA = "0x1A19F78", Offset = "0x1A15F78", Length = "0x118")]
	public static string _0024MVTLNc(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		// not recovered: Method not found @3AE3BF8
		string result = default;
		return result;
	}

	[Token(Token = "0x60010F5")]
	[Address(RVA = "0x1A19568", Offset = "0x1A15568", Length = "0x118")]
	public static Color _0024puazkm(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v64 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		Color color = (Color)(bool)(UnityEngine.Object)obj3;
		int num = (int)(_1 & 0x80000000L);
		bool flag = num == 0;
		object obj5 = !flag;
		if (obj5 == null)
		{
			object obj6 = color & 1;
			if (obj6 != null)
			{
				if (obj3 != null)
				{
					// not recovered: Unmanaged memory load: [v69 @ X20_v3 (UnityEngine.Object)+20]
					object obj7 = 0;
					// not recovered: Unmanaged memory load: [v69 @ X20_v3 (UnityEngine.Object)+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v133 @ X8_v10+18]
						if ((nint)0 > (nint)_1)
						{
							// not recovered: Unmanaged memory load: [v69 @ X20_v3 (UnityEngine.Object)+20]
							object obj8 = (nint)0 + (nint)_1;
							// not recovered: Unmanaged memory load: [v179 @ X8_v11+20]
							if ((nint)0 == 0)
							{
								goto IL_0144;
							}
						}
						goto IL_0164;
					}
				}
				goto IL_0144;
			}
		}
		goto IL_0164;
		IL_0164:
		return color;
		IL_0144:
		NullReferenceException ex = new NullReferenceException();
		return (Color)ex;
	}

	[Token(Token = "0x60010F6")]
	[Address(RVA = "0x1A1A090", Offset = "0x1A16090", Length = "0x118")]
	public static int _0024ZLvRZY(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v64 @ X0_v6+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		UnityEngine.Object obj4 = null;
		if (!flag2)
		{
			bool flag3 = string.IsNullOrEmpty(_1);
			bool flag4 = !flag3;
			object obj5 = !flag4;
			obj4 = null;
			if (obj5 == null)
			{
				if (obj3 == null)
				{
					goto IL_0102;
				}
				RemotePlayer remotePlayer = ((PlayerNetwork)obj3)._0024AynqvE(_1);
				obj4 = remotePlayer;
			}
		}
		if ((bool)obj4)
		{
			if ((object)obj4 != null)
			{
				// not recovered: Unmanaged memory load: [v93 @ X21_v6 (UnityEngine.Object)+100]
				return 0;
			}
			goto IL_0102;
		}
		return -1;
		IL_0102:
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x60010F7")]
	[Address(RVA = "0x1A1A1A8", Offset = "0x1A161A8", Length = "0xE8")]
	public static bool _0024pbHbyH(string _1)
	{
		bool flag = Traitors._0024RNniif;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj2 = 0;
			string _2 = default;
			int num = _0024ZLvRZY(_2);
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v129 @ X0_v14+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v114 @ X8_v9+10]
			object obj5 = 0 & 0x80000000L;
			bool flag3 = obj5 == null;
			object obj6 = !flag3;
			if (obj6 == null)
			{
				// not recovered: Unmanaged memory load: [v129 @ X0_v14+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v131 @ X8_v14+10]
				object obj8 = (nint)num - (nint)0;
				return obj8 == null;
			}
		}
		return false;
	}

	[Token(Token = "0x60010F8")]
	[Address(RVA = "0x1A1A290", Offset = "0x1A16290", Length = "0x178")]
	public bool _0024Mxemte(int _1, Vector3 _2)
	{
		int num = (int)(_1 & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		if (obj == null)
		{
			Side[] array = sides;
			if (sides == null)
			{
				goto IL_03b5;
			}
			if (array.Length > _1)
			{
				object obj2 = sides + _1;
				// not recovered: Unmanaged memory load: [v229 @ X8_v8+20]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v229 @ X8_v8+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v136 @ X8_v9+28]
					if ((bool)(UnityEngine.Object)0)
					{
						Side[] array2 = sides;
						if (sides != null)
						{
							bool flag2 = array2.Length < _1;
							object obj4 = !flag2;
							object obj5 = array2.Length - _1;
							bool flag3 = obj5 == null;
							object obj6 = ~obj4;
							object obj7 = obj6 | flag3;
							if (obj7 != null)
							{
								goto IL_03c3;
							}
							object obj8 = sides + _1;
							// not recovered: Unmanaged memory load: [v287 @ X8_v11+20]
							object obj9 = 0;
							// not recovered: Unmanaged memory load: [v287 @ X8_v11+20]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v135 @ X8_v12+28]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v135 @ X8_v12+28]
									Transform transform = ((Component)0).transform;
									if ((object)transform != null)
									{
										Vector3 vector = transform.InverseTransformPoint(_2);
										// not recovered: Unmanaged memory load: [v135 @ X8_v12+28]
										Vector3 center = ((BoxCollider)0).center;
										// not recovered: Unmanaged memory load: [v135 @ X8_v12+28]
										Vector3 size = ((BoxCollider)0).size;
										// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
										double num2 = (double)_2 * 0.5;
										object obj10 = default;
										bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2);
										object obj11 = !flag4;
										double num3 = (double)obj10 - num2;
										bool flag5 = num3 == 0.0;
										object obj12 = !flag5;
										object obj13 = obj11 & obj12;
										if (obj13 == null)
										{
											object obj14 = default;
											double num4 = (double)obj14 * 0.5;
											// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
											bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num4);
											object obj15 = !flag6;
											double num5 = (double)obj14 - num4;
											bool flag7 = num5 == 0.0;
											object obj16 = ~obj15;
											object obj17 = obj16 | flag7;
											if (obj17 != null)
											{
												object obj19 = default;
												object obj18 = obj19 - obj19;
												double num6 = (double)obj19 * 0.5;
												// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
												bool flag8 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num6);
												object obj20 = !flag8;
												double num7 = (double)obj18 - num6;
												bool flag9 = num7 == 0.0;
												object obj21 = ~obj20;
												return (byte)((obj21 | flag9) ? 1 : 0) != 0;
											}
										}
										goto IL_0321;
									}
								}
							}
						}
						goto IL_03b5;
					}
				}
			}
		}
		goto IL_0321;
		IL_03b5:
		NullReferenceException ex = new NullReferenceException();
		goto IL_03c3;
		IL_03c3:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
		IL_0321:
		return false;
	}

	[Token(Token = "0x60010F9")]
	[Address(RVA = "0x1A1A408", Offset = "0x1A16408", Length = "0x198")]
	public static bool _0024vcDYkx(int _1, Vector3 _2)
	{
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v78 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = (UnityEngine.Object)obj3;
		int num = (int)(_1 & 0x80000000L);
		bool flag2 = num == 0;
		object obj5 = !flag2;
		bool result = false;
		if (obj5 == null)
		{
			bool flag3 = !flag;
			result = false;
			if (!flag3)
			{
				// not recovered: Unmanaged memory load: [v83 @ X20_v3 (UnityEngine.Object)+20]
				object obj6 = 0;
				bool flag4 = false;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					// not recovered: Unmanaged memory load: [v233 @ X8_v16+18]
					if ((nint)num3 < (nint)0)
					{
						if (_1 != num2)
						{
							flag4 = ((Teams)obj3)._0024Mxemte(num2, _2);
							bool flag5 = !flag4;
							object obj7 = !flag5;
							if (obj7 != null)
							{
								result = true;
								break;
							}
						}
						// not recovered: Unmanaged memory load: [v83 @ X20_v3 (UnityEngine.Object)+20]
						obj6 = 0;
						num2++;
						// not recovered: Unmanaged memory load: [v83 @ X20_v3 (UnityEngine.Object)+20]
						bool flag6 = (nint)0 == 0;
						object obj8 = !flag6;
						if (obj8 == null)
						{
							throw new NullReferenceException();
						}
						continue;
					}
					result = KeepOut._0024lyJEQS(_1, _2, out var _);
					break;
				}
			}
		}
		return result;
	}

	[Token(Token = "0x60010FA")]
	[Address(RVA = "0x1A1A5A0", Offset = "0x1A165A0", Length = "0x21C")]
	public static bool _0024UkJxAf()
	{
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v69 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj4 = 0;
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [v86 @ X8_v11+98]
		object obj6 = 0;
		UnityEngine.Object obj7 = (UnityEngine.Object)obj6;
		bool flag = MapVote._0024TuhcKq;
		bool flag2 = !flag;
		object obj8 = !flag2;
		if (obj8 == null)
		{
			bool flag3 = Traitors._0024rBVOZE;
			bool flag4 = !flag3;
			object obj9 = !flag4;
			if (obj9 == null)
			{
				// not recovered: Unmanaged memory load: [3CD5540]
				object obj10 = 0;
				object obj11 = obj10;
				// not recovered: Unmanaged memory load: [v101 @ X0_v18+98]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v173 @ X8_v19+14]
				if ((nint)0 == 0)
				{
					if (!(UnityEngine.Object)obj3 || !(UnityEngine.Object)obj6 || Traitors._0024RNniif)
					{
						return false;
					}
					bool flag5 = SpawnShield._0024TuhcKq;
					bool flag6 = !flag5;
					object obj13 = !flag6;
					if (obj13 == null)
					{
						// not recovered: Method not found @19B713C
						object obj15 = default;
						object obj14 = obj15 & 0x80000000L;
						bool flag7 = obj14 == null;
						object obj16 = !flag7;
						if (obj16 == null)
						{
							// not recovered: Method not found @19B713C
							if (obj6 != null)
							{
								// not recovered: Unmanaged memory load: [v88 @ X20_v4 (UnityEngine.Object)+20]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v88 @ X20_v4 (UnityEngine.Object)+20]
									Transform transform = ((Component)0).transform;
									if ((object)transform != null)
									{
										Vector3 position = transform.position;
										int _ = default;
										Vector3 _2 = default;
										if (obj3 != null)
										{
											return ((Teams)obj3)._0024Mxemte(_, _2);
										}
									}
								}
							}
							NullReferenceException ex = new NullReferenceException();
							return (byte)(int)ex != 0;
						}
					}
				}
			}
		}
		return true;
	}

	[Token(Token = "0x60010FB")]
	[Address(RVA = "0x1A1A83C", Offset = "0x1A1683C", Length = "0x1E8")]
	public static bool _0024sHvKvU(RemotePlayer _1)
	{
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v68 @ X0_v6+98]
		object obj3 = 0;
		if (!MapVote._0024TuhcKq)
		{
			if ((bool)_1)
			{
				if ((object)_1 == null)
				{
					goto IL_0312;
				}
				bool flag = _0024RcjOSv._0024csWoWS(_1.Id);
				bool flag2 = !flag;
				object obj4 = !flag2;
				if (obj4 != null)
				{
					goto IL_001a;
				}
			}
			if (!Traitors._0024RNniif)
			{
				if ((bool)(UnityEngine.Object)obj3 && (bool)_1)
				{
					if ((object)_1 == null)
					{
						goto IL_0312;
					}
					if ((bool)_1.head)
					{
						bool flag3 = SpawnShield._0024ldFdUo(_1.Id);
						bool flag4 = !flag3;
						object obj5 = !flag4;
						if (obj5 == null)
						{
							int num = (int)(_1._0024JArvWr & 0x80000000L);
							bool flag5 = num == 0;
							object obj6 = !flag5;
							if (obj6 == null)
							{
								if ((object)_1.head != null)
								{
									Vector3 position = _1.head.position;
									Vector3 _2 = default;
									if (obj3 != null)
									{
										return ((Teams)obj3)._0024Mxemte(_1._0024JArvWr, _2);
									}
								}
								goto IL_0312;
							}
						}
						goto IL_001a;
					}
				}
				return false;
			}
			if ((bool)_1)
			{
				if ((object)_1 == null)
				{
					goto IL_0312;
				}
				int num2 = (int)(_1._0024JArvWr & 0x80000000L);
				bool flag6 = num2 == 0;
				object obj7 = !flag6;
				if (obj7 == null)
				{
					return Traitors._0024JcZzpy(_1.Id);
				}
			}
		}
		goto IL_001a;
		IL_0312:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_001a:
		return true;
	}

	[Token(Token = "0x60010FC")]
	[Address(RVA = "0x1A1AAA8", Offset = "0x1A16AA8", Length = "0x70")]
	public Transform _0024iyJeqF(int _1)
	{
		int num = (int)(_1 & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		if (obj == null)
		{
			Side[] array = sides;
			if (sides == null)
			{
				NullReferenceException ex = new NullReferenceException();
				goto IL_01ad;
			}
			if (array.Length > _1)
			{
				object obj2 = sides + _1;
				// not recovered: Unmanaged memory load: [v100 @ X8_v5+20]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v100 @ X8_v5+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v47 @ X8_v6+20]
					object obj4 = 0;
					// not recovered: Unmanaged memory load: [v47 @ X8_v6+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v14 @ X19_v5+18]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v14 @ X19_v5+18]
							int num2 = UnityEngine.Random.Range(0, 0);
							// not recovered: Unmanaged memory load: [v14 @ X19_v5+18]
							bool flag2 = (nint)num2 < (nint)0;
							object obj5 = !flag2;
							if (obj5 == null)
							{
								// not recovered: Unmanaged memory load: [v47 @ X8_v6+20]
								object obj6 = (nint)0 + (nint)num2;
								// not recovered: Unmanaged memory load: [v96 @ X8_v8+20]
								return (Transform)0;
							}
							goto IL_01ad;
						}
					}
				}
			}
		}
		return null;
		IL_01ad:
		return (Transform)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x60010FD")]
	[Address(RVA = "0x1A1AB18", Offset = "0x1A16B18", Length = "0x384")]
	public Vector3 _0024FBQaWr(Transform _1)
	{
		bool flag = _1;
		object obj;
		float num;
		float num2;
		double num3;
		if (flag)
		{
			if ((object)_1 != null)
			{
				Vector3 position = _1.position;
				// not recovered: Unmanaged memory load: [3CD4870]
				obj = 0;
				// not recovered: Unmanaged memory load: [3CD4C58]
				object obj2 = 0;
				object obj3 = obj;
				// not recovered: Unmanaged memory load: [v274 @ X8_v10+98]
				object obj4 = 0;
				object obj5 = obj2;
				// not recovered: Unmanaged memory load: [v336 @ X0_v15+98]
				object obj6 = 0;
				num = spawnSpread;
				UnityEngine.Object obj7 = (UnityEngine.Object)obj6;
				bool flag2 = (UnityEngine.Object)obj6;
				bool flag3 = !flag2;
				object obj8 = !flag3;
				object obj9 = ~obj8;
				num2 = ((obj9 != null) ? 0f : spawnSpread);
				bool flag4 = !flag2;
				num3 = 1.0;
				if (flag4)
				{
					goto IL_0583;
				}
				if (obj6 != null)
				{
					// not recovered: Unmanaged memory load: [v148 @ X21_v7 (UnityEngine.Object)+50]
					object obj10 = 0;
					// not recovered: Unmanaged memory load: [v148 @ X21_v7 (UnityEngine.Object)+50]
					if ((nint)0 != 0)
					{
						object obj11 = obj10;
						// not recovered: Unmanaged memory load: [3CD4E90]
						object obj12 = 0;
						// not recovered: Unmanaged memory load: [v432 @ X8_v29+126]
						object obj13 = 0;
						// not recovered: Unmanaged memory load: [v432 @ X8_v29+126]
						if ((nint)0 == 0)
						{
							goto IL_01ae;
						}
						// not recovered: Unmanaged memory load: [v432 @ X8_v29+90]
						object obj14 = (nint)0 + (nint)8;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v493 @ X10_v9-8]
							if (0 == (nint)obj12)
							{
								break;
							}
							obj13--;
							obj14 += 16;
							if ((nint)obj13 != 1)
							{
								continue;
							}
							goto IL_01ae;
						}
						object obj15 = obj11 + obj14;
						object obj16 = obj15 + 304;
						goto IL_040b;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
		return (Vector3)flag;
		IL_01ae:
		// not recovered: Method not found @186D9C8
		goto IL_040b;
		IL_040b:
		// not recovered: Indirect call: [v532 @ X0_v35] (should have been resolved before IL gen)
		object obj17 = default;
		double num4 = (double)obj17 + 1.0;
		num = num2;
		num3 = num4;
		goto IL_0583;
		IL_0583:
		double num5 = num3 / 18.0;
		// not recovered: Unmanaged memory load: [v276 @ X8_v11+18]
		nint num6 = 0;
		// not recovered: Unmanaged memory load: [A1DF48]
		object obj18 = num6 * 0;
		// not recovered: Unmanaged memory load: [v276 @ X8_v11+1C]
		nint num7 = 0;
		// not recovered: Unmanaged memory load: [A1DF48]
		object obj19 = num7 * 0;
		object obj20 = default;
		Vector3 vector = (Vector3)(obj20 + obj18);
		object obj21 = default;
		double num8 = (double)obj21 + (double)obj19;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		bool flag5 = num5 < 1.0;
		double num9 = 1.0;
		if (!flag5)
		{
			// not recovered: Unmanaged memory load: [A1D98C]
			bool flag6 = !(num5 > 0.0);
			num9 = num5;
			if (!flag6)
			{
				// not recovered: Unmanaged memory load: [A1D98C]
				num9 = 0.0;
			}
		}
		double num10 = (double)num * num9;
		// not recovered: Unmanaged memory load: [3CD48D8]
		object obj22 = 0;
		Vector3 vector2 = (Vector3)0;
		object obj23 = 10;
		object obj24 = 0;
		object obj25 = 10604544;
		bool flag12;
		while (true)
		{
			Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
			bool flag7 = obj24 == null;
			object obj26 = !flag7;
			if (obj26 == null)
			{
				object obj27 = obj22;
				// not recovered: Unmanaged memory load: [v509 @ X0_v32+DC]
				obj25 = 0;
				obj24 = 1;
			}
			double num11 = num10 * (double)vector2;
			double num12 = (double)vector + num11;
			// not recovered: Unmanaged memory load: [A1DC34]
			bool flag8 = Physics.CheckSphere((Vector3)num12, 0f, 1, QueryTriggerInteraction.Ignore);
			bool flag9 = !flag8;
			object obj28 = !flag9;
			if (obj28 == null)
			{
				bool flag10 = Physics.Linecast(vector, (Vector3)num12, 1, QueryTriggerInteraction.Ignore);
				bool flag11 = !flag10;
				object obj29 = !flag11;
				double num13 = num8;
				vector2 = vector;
				if (obj29 == null)
				{
					object obj30 = obj;
					// not recovered: Unmanaged memory load: [v560 @ X8_v23+98]
					obj25 = 0;
					// not recovered: Unmanaged memory load: [v250 @ X8_v22+28]
					num13 = 0.0;
					// not recovered: Unmanaged memory load: [v250 @ X8_v22+2C]
					double num14 = 0.0;
					// not recovered: Unmanaged memory load: [v250 @ X8_v22+24]
					flag12 = Physics.Raycast((Vector3)num12, (Vector3)0, 3f, 1, QueryTriggerInteraction.Ignore);
					bool flag13 = !flag12;
					object obj31 = !flag13;
					double num15 = 3.0;
					vector2 = (Vector3)num12;
					if (obj31 != null)
					{
						break;
					}
				}
			}
			obj23--;
			if ((nint)obj23 == 1)
			{
				return _1.position;
			}
		}
		return (Vector3)flag12;
	}

	[Token(Token = "0x60010FE")]
	[Address(RVA = "0x1A1AE9C", Offset = "0x1A16E9C", Length = "0x564")]
	public void _0024IBRtwS(int _1)
	{
		int num = (int)(_1 & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		if (obj != null)
		{
			return;
		}
		Side[] array = sides;
		bool flag4;
		object obj14;
		UnityEngine.Object obj16;
		object obj10;
		int num2;
		if (sides != null)
		{
			if (array.Length <= _1)
			{
				return;
			}
			object obj2 = sides + _1;
			// not recovered: Unmanaged memory load: [v325 @ X8_v7+20]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v325 @ X8_v7+20]
			if ((nint)0 == 0)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v116 @ X8_v8+18]
			if (!(UnityEngine.Object)0)
			{
				return;
			}
			Side[] array2 = sides;
			if (sides != null)
			{
				bool flag2 = array2.Length < _1;
				object obj4 = !flag2;
				object obj5 = array2.Length - _1;
				bool flag3 = obj5 == null;
				object obj6 = ~obj4;
				object obj7 = obj6 | flag3;
				if (obj7 != null)
				{
					goto IL_095d;
				}
				object obj8 = sides + _1;
				// not recovered: Unmanaged memory load: [v349 @ X8_v10+20]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v349 @ X8_v10+20]
				if ((nint)0 != 0)
				{
					obj10 = this + 64;
					// not recovered: Unmanaged memory load: [v246 @ X8_v11+18]
					flag4 = (UnityEngine.Object)0 != (UnityEngine.Object)obj10;
					bool flag5 = !flag4;
					num2 = 0;
					if (flag5)
					{
						goto IL_086e;
					}
					UnityEngine.Object obj11 = (UnityEngine.Object)obj10;
					// not recovered: Unmanaged memory load: [3CD4C10]
					object obj12 = 0;
					object obj13 = obj12;
					// not recovered: Unmanaged memory load: [v381 @ X8_v33+98]
					obj14 = 0;
					UnityEngine.Object obj15 = (UnityEngine.Object)obj14;
					bool flag6 = (UnityEngine.Object)obj14;
					bool flag7 = !flag6;
					obj16 = null;
					if (!flag7)
					{
						if (obj14 == null)
						{
							goto IL_094f;
						}
						// not recovered: Unmanaged memory load: [v146 @ X22_v11 (UnityEngine.Object)+58]
						obj16 = (UnityEngine.Object)0;
					}
					if ((bool)(UnityEngine.Object)obj10)
					{
						if (obj10 != null)
						{
							// not recovered: Unmanaged memory load: [v246 @ X8_v11+18]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v144 @ X25_v7 (UnityEngine.Object)+1FC]
								_ = 0;
								GameObject gameObject = ((Component)obj10).gameObject;
								if ((object)gameObject != null)
								{
									gameObject.SetActive(value: false);
									goto IL_02ce;
								}
							}
						}
					}
					else
					{
						// not recovered: Unmanaged memory load: [v246 @ X8_v11+18]
						if ((nint)0 != 0)
						{
							goto IL_02ce;
						}
					}
				}
			}
		}
		goto IL_094f;
		IL_0a27:
		// not recovered: Unmanaged memory load: [3CD4C18]
		object obj17 = 0;
		object obj18 = obj17;
		// not recovered: Unmanaged memory load: [v551 @ X8_v47+98]
		object obj19 = 0;
		if ((bool)(UnityEngine.Object)obj19)
		{
			object obj20 = obj17;
			// not recovered: Unmanaged memory load: [v587 @ X8_v61+98]
			object obj21 = 0;
			if (obj21 == null)
			{
				goto IL_094f;
			}
			// not recovered: Unmanaged memory load: [v246 @ X8_v11+18]
			((Helmets)obj21)._0024irqLsO((GorillaBodyRig)0);
			num2 = 0;
		}
		// not recovered: Unmanaged memory load: [3CD7960]
		object obj22 = 0;
		UnityEngine.Object obj23 = (UnityEngine.Object)obj22;
		// not recovered: Method not found @1F3AAEC
		object obj24 = default;
		if (obj24 == null)
		{
			goto IL_094f;
		}
		// not recovered: Unmanaged memory load: [v220 @ X0_v81+18]
		object obj25 = 0;
		// not recovered: Unmanaged memory load: [v220 @ X0_v81+18]
		if ((nint)0 >= (nint)1)
		{
			object obj26 = obj24 + 32;
			object obj27 = 0;
			while (true)
			{
				bool flag8 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj27) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj25);
				object obj28 = !flag8;
				if (obj28 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v260 @ X24_v10+v141 @ X23_v14*8]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v260 @ X24_v10+v141 @ X23_v14*8]
					object obj29 = (nint)0 + (nint)32;
					// not recovered: Unmanaged memory load: [v246 @ X8_v11+18]
					obj29 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v220 @ X0_v81+18]
					obj25 = 0;
					obj27++;
					object obj30 = obj27;
					// not recovered: Unmanaged memory load: [v220 @ X0_v81+18]
					bool flag9 = (nint)obj30 < 0;
					// not recovered: Unmanaged memory load: [v246 @ X8_v11+18]
					obj23 = (UnityEngine.Object)0;
					if (flag9)
					{
						continue;
					}
					goto IL_07eb;
				}
				goto IL_094f;
			}
			goto IL_095d;
		}
		goto IL_07eb;
		IL_094f:
		NullReferenceException ex = new NullReferenceException();
		goto IL_095d;
		IL_02ce:
		// not recovered: Unmanaged memory load: [v246 @ X8_v11+18]
		GameObject gameObject2 = ((Component)0).gameObject;
		Transform transform;
		if ((object)gameObject2 != null)
		{
			gameObject2.SetActive(value: true);
			bool flag10 = (UnityEngine.Object)obj10;
			bool flag11 = !flag10;
			num2 = 0;
			if (!flag11)
			{
				// not recovered: Unmanaged memory load: [v246 @ X8_v11+18]
				((GorillaBodyRig)0)._0024zgWaJj((GorillaBodyRig)obj10);
				num2 = 0;
			}
			// not recovered: Unmanaged memory load: [v246 @ X8_v11+18]
			obj10 = 0;
			// not recovered: Method not found @1833880
			// not recovered: Method not found @1A18DE4
			UnityEngine.Object obj31 = default;
			bool flag12 = obj31;
			bool flag13 = !flag12;
			UnityEngine.Object obj32 = null;
			if (!flag13)
			{
				// not recovered: Method not found @1A18DE4
				object obj33 = default;
				if (obj33 == null)
				{
					goto IL_094f;
				}
				object obj34 = obj33 + 40;
				// not recovered: Unmanaged memory load: [v246 @ X8_v11+18]
				obj34 = 0;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v246 @ X8_v11+18]
				obj32 = (UnityEngine.Object)0;
			}
			// not recovered: Method not found @1A3DBBC
			UnityEngine.Object obj35 = default;
			bool flag14 = obj35;
			bool flag15 = !flag14;
			GorillaBodyRig gorillaBodyRig = null;
			if (!flag15)
			{
				// not recovered: Method not found @1A3DBBC
				PlayerColor playerColor = default;
				if ((object)playerColor == null)
				{
					goto IL_094f;
				}
				// not recovered: Unmanaged memory load: [v246 @ X8_v11+18]
				playerColor._0024XHzwHJ((GorillaBodyRig)0);
				num2 = 0;
				// not recovered: Unmanaged memory load: [v246 @ X8_v11+18]
				gorillaBodyRig = (GorillaBodyRig)0;
			}
			// not recovered: Method not found @1963E98
			UnityEngine.Object obj36 = default;
			if ((bool)obj36)
			{
				// not recovered: Method not found @1963E98
				GunHands gunHands = default;
				if ((object)gunHands == null)
				{
					goto IL_094f;
				}
				// not recovered: Unmanaged memory load: [v246 @ X8_v11+18]
				gunHands._0024EBqgRg((GorillaBodyRig)0);
				num2 = 0;
			}
			if (!(UnityEngine.Object)obj14)
			{
				goto IL_0a27;
			}
			if ((bool)obj16)
			{
				if (obj14 != null)
				{
					((VestArmor)obj14)._0024CbLaza((Transform)obj16, -1);
					// not recovered: Unmanaged memory load: [v246 @ X8_v11+18]
					transform = VestArmor._0024ghyaHj((GorillaBodyRig)0);
					num2 = -1;
					goto IL_0634;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [v246 @ X8_v11+18]
				transform = VestArmor._0024ghyaHj((GorillaBodyRig)0);
				if (obj14 != null)
				{
					goto IL_0634;
				}
			}
		}
		goto IL_094f;
		IL_07eb:
		// not recovered: Method not found @1A3DC0C
		UnityEngine.Object obj37 = default;
		if ((bool)obj37)
		{
			// not recovered: Method not found @1A3DC0C
			GameMenu gameMenu = default;
			if ((object)gameMenu == null)
			{
				goto IL_094f;
			}
			// not recovered: Unmanaged memory load: [v246 @ X8_v11+18]
			gameMenu._0024wjLWwa((GorillaBodyRig)0);
			num2 = 0;
		}
		goto IL_086e;
		IL_0634:
		object obj38 = obj14 + 88;
		obj38 = transform;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v146 @ X22_v11 (UnityEngine.Object)+94]
		num2 = 0;
		object _2 = obj38;
		// not recovered: Unmanaged memory load: [v146 @ X22_v11 (UnityEngine.Object)+94]
		((VestArmor)obj14)._0024CbLaza((Transform)_2, 0);
		goto IL_0a27;
		IL_095d:
		throw new IndexOutOfRangeException();
		IL_086e:
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj39 = 0;
		object obj40 = obj39;
		// not recovered: Unmanaged memory load: [v405 @ X0_v18+98]
		object obj41 = 0;
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj42 = 0;
		bool flag16 = !flag4;
		object obj43 = !flag16;
		if (obj43 == null)
		{
		}
		object obj44 = obj42;
		// not recovered: Unmanaged memory load: [v442 @ X0_v22+98]
		object obj45 = 0;
		if ((bool)(UnityEngine.Object)obj45)
		{
			// not recovered: Method not found @1A18DE4
			PlayerNetwork playerNetwork = default;
			if ((object)playerNetwork == null)
			{
				goto IL_094f;
			}
			playerNetwork._0024fquoLd();
		}
		object obj46 = obj39;
		// not recovered: Unmanaged memory load: [v454 @ X8_v23+98]
		object obj47 = 0;
		// not recovered: Unmanaged memory load: [v455 @ X8_v24+8]
		object obj48 = 0;
		// not recovered: Unmanaged memory load: [v455 @ X8_v24+8]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v117 @ X8_v25+40]
			object obj49 = 0;
			// not recovered: Unmanaged memory load: [v117 @ X8_v25+28]
			object obj50 = 0;
			// not recovered: Unmanaged memory load: [v117 @ X8_v25+18]
			object obj51 = 0;
			// not recovered: Indirect jump: v268 @ X3_v1 (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x60010FF")]
	[Address(RVA = "0x1A1B608", Offset = "0x1A17608", Length = "0xEC")]
	private void _0024qEJIHU()
	{
		bool flag = Traitors._0024RNniif;
		if (_0024bHthax == flag)
		{
			return;
		}
		GameObject[] array = baseWalls;
		if (baseWalls == null)
		{
			return;
		}
		_0024bHthax = flag;
		if (array.Length < 1)
		{
			return;
		}
		object obj = array.Length & 0xFFFFFFFFL;
		object obj2 = baseWalls + 32;
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj5 = !flag2;
			if (obj5 != null)
			{
				break;
			}
			bool flag3 = obj3 == null;
			object obj6 = !flag3;
			if (obj6 == null)
			{
				obj3 = 1;
			}
			// not recovered: Unmanaged memory load: [v63 @ X24_v3+v127 @ X22_v4*8]
			if ((bool)(UnityEngine.Object)0)
			{
				bool active = (byte)((flag ? 1u : 0u) ^ 1u) != 0;
				// not recovered: Unmanaged memory load: [v63 @ X24_v3+v127 @ X22_v4*8]
				((GameObject)0).SetActive(active);
			}
			obj = array.Length;
			obj4++;
			if ((nint)obj4 >= array.Length)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6001100")]
	[Address(RVA = "0x1A1B6F4", Offset = "0x1A176F4", Length = "0x4A4")]
	private void Update()
	{
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj = 0;
		_0024qEJIHU();
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj2 = 0;
		object obj3 = obj;
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v92 @ X0_v4+DC]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v93 @ X8_v7+98]
		object obj6 = 0;
		UnityEngine.Object obj7 = (UnityEngine.Object)obj6;
		if (!(UnityEngine.Object)obj6)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj8 = 0;
		object obj9 = obj8;
		// not recovered: Unmanaged memory load: [v212 @ X0_v13+98]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v345 @ X8_v14+10]
		object obj11 = 0 & 0x80000000L;
		bool flag = obj11 == null;
		object obj12 = !flag;
		if (obj12 != null)
		{
			return;
		}
		bool flag2 = TeleportFade._0024ZMneaX;
		bool flag3 = !flag2;
		object obj13 = !flag3;
		if (obj13 != null)
		{
			return;
		}
		bool flag4 = Traitors._0024RNniif;
		bool flag5 = !flag4;
		object obj14 = !flag5;
		if (obj14 != null)
		{
			return;
		}
		// not recovered: Method not found @19A2EBC
		object obj16 = default;
		object obj15 = obj16 & 1;
		bool flag6 = obj15 == null;
		object obj17 = !flag6;
		if (obj17 != null)
		{
			return;
		}
		bool flag7 = obj6 == null;
		float num2 = default;
		float num = num2;
		double num4 = default;
		double num3 = num4;
		Vector3 vector2 = default;
		Vector3 vector = vector2;
		int num5 = 0;
		if (!flag7)
		{
			// not recovered: Unmanaged memory load: [v96 @ X20_v4 (UnityEngine.Object)+20]
			bool flag8 = (nint)0 == 0;
			num = num2;
			num3 = num4;
			vector = vector2;
			num5 = 0;
			if (!flag8)
			{
				// not recovered: Unmanaged memory load: [v96 @ X20_v4 (UnityEngine.Object)+20]
				Transform transform = ((Component)0).transform;
				bool flag9 = (object)transform == null;
				num = num2;
				num3 = num4;
				vector = vector2;
				num5 = 0;
				if (!flag9)
				{
					Vector3 position = transform.position;
					Side[] array = sides;
					bool flag10 = sides == null;
					num = num2;
					num3 = num4;
					vector = vector2;
					num5 = 0;
					if (!flag10)
					{
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj18 = 0;
						float num7 = default;
						float num6 = num7;
						float num9 = default;
						float num8 = num9;
						float num11 = default;
						float num10 = num11;
						Component component2 = default;
						Component component = component2;
						float num12 = num2;
						double num13 = num4;
						Vector3 vector3 = vector2;
						int num14 = 0;
						object obj19 = 10604544;
						int num15 = 0;
						UnityEngine.Object obj22 = default;
						object obj23 = default;
						int _2 = default;
						object obj26 = default;
						object obj27 = default;
						object obj34;
						do
						{
							bool flag11 = num14 < array.Length;
							object obj20 = !flag11;
							float num16 = (float)num14 - (float)array.Length;
							bool flag12 = num16 == 0f;
							bool flag13 = num14 >= array.Length;
							num7 = num6;
							num9 = num8;
							num11 = num10;
							component2 = component;
							num = num12;
							num3 = num13;
							vector = vector3;
							int num17 = num14;
							Vector3 _ = vector2;
							obj5 = obj19;
							num5 = num15;
							if (flag13)
							{
								bool flag14 = MapVote._0024TuhcKq;
								bool flag15 = !flag14;
								object obj21 = !flag15;
								if (obj21 != null)
								{
									return;
								}
								// not recovered: Method not found @1939EC8
								if ((bool)obj22)
								{
									// not recovered: Method not found @1939EC8
									bool flag16 = obj23 == null;
									num5 = 0;
									if (flag16)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v217 @ X0_v41+E0]
									bool flag17 = (nint)0 == 0;
									object obj24 = !flag17;
									if (obj24 != null)
									{
										return;
									}
								}
								// not recovered: Method not found @19B713C
								if (KeepOut._0024lyJEQS(_2, _, out var _3))
								{
									object obj25 = _3 * obj26;
									float deltaTime = Time.deltaTime;
									Vector3 _4 = (Vector3)(obj25 * obj27);
									((Player)obj6)._0024YsWynl(_4);
									float time = Time.time;
									float num18 = time + 1.5f;
									_0024gQKioV = num18;
								}
								return;
							}
							object obj28 = obj8;
							// not recovered: Unmanaged memory load: [v537 @ X0_v51+98]
							object obj29 = 0;
							int num19 = num14;
							// not recovered: Unmanaged memory load: [v539 @ X8_v34+10]
							bool flag18 = (nint)num19 < (nint)0;
							obj20 = !flag18;
							float num20 = num14;
							// not recovered: Unmanaged memory load: [v539 @ X8_v34+10]
							num16 = num20 - 0f;
							int num21 = num14;
							// not recovered: Unmanaged memory load: [v539 @ X8_v34+10]
							if ((nint)num21 != 0)
							{
								bool flag19 = _0024Mxemte(num14, vector2);
								bool flag20 = !flag19;
								num12 = num2;
								num13 = num4;
								vector3 = vector2;
								num15 = num14;
								if (!flag20)
								{
									Side[] array2 = sides;
									bool flag21 = sides == null;
									num7 = num6;
									num9 = num8;
									num11 = num10;
									component2 = component;
									num = num2;
									num3 = num4;
									vector = vector2;
									num17 = num14;
									_ = vector2;
									obj5 = obj19;
									num5 = num14;
									if (flag21)
									{
										break;
									}
									obj5 = array2.Length;
									bool flag22 = num14 < array2.Length;
									obj20 = !flag22;
									num16 = (float)num14 - (float)array2.Length;
									flag12 = num16 == 0f;
									if (obj20 != null)
									{
										throw new IndexOutOfRangeException();
									}
									object obj30 = sides + num14;
									// not recovered: Unmanaged memory load: [v587 @ X8_v39+20]
									object obj31 = 0;
									// not recovered: Unmanaged memory load: [v587 @ X8_v39+20]
									bool flag23 = (nint)0 == 0;
									num7 = num6;
									num9 = num8;
									num11 = num10;
									component2 = component;
									num = num2;
									num3 = num4;
									vector = vector2;
									num17 = num14;
									_ = vector2;
									num5 = num14;
									if (flag23)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v466 @ X8_v40+28]
									component2 = (Component)0;
									// not recovered: Unmanaged memory load: [v466 @ X8_v40+28]
									bool flag24 = (nint)0 == 0;
									num7 = num6;
									num9 = num8;
									num11 = num10;
									num = num2;
									num3 = num4;
									vector = vector2;
									num17 = num14;
									_ = vector2;
									num5 = num14;
									if (flag24)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v466 @ X8_v40+28]
									Transform transform2 = ((Component)0).transform;
									// not recovered: Unmanaged memory load: [v466 @ X8_v40+28]
									Vector3 center = ((BoxCollider)0).center;
									bool flag25 = (object)transform2 == null;
									num7 = num6;
									num9 = num8;
									num11 = num10;
									num = num2;
									num3 = num4;
									vector = vector2;
									num17 = num14;
									_ = vector2;
									num5 = 0;
									if (flag25)
									{
										break;
									}
									Vector3 vector4 = transform2.TransformPoint(vector2);
									num11 = (float)vector2 - (float)vector2;
									num9 = num2 - num2;
									float num22 = num11 * num11;
									num3 = (double)num9 * (double)num9;
									vector = (Vector3)((double)num22 + num3);
									Vector3 vector5 = vector;
									// not recovered: Unmanaged memory load: [A1DBB4]
									bool flag26 = vector5 < (object)0;
									obj20 = !flag26;
									float num23 = (float)vector;
									// not recovered: Unmanaged memory load: [A1DBB4]
									num16 = num23 - 0f;
									flag12 = num16 == 0f;
									Vector3 vector6 = vector;
									// not recovered: Unmanaged memory load: [A1DBB4]
									if (vector6 < (object)0)
									{
										// not recovered: Unmanaged memory load: [v466 @ X8_v40+28]
										Transform transform3 = ((Component)0).transform;
										bool flag27 = (object)transform3 == null;
										num7 = num6;
										num = num2;
										num17 = num14;
										_ = vector2;
										num5 = 0;
										if (flag27)
										{
											break;
										}
										Vector3 forward = transform3.forward;
										num11 = (float)(0 - vector);
										num9 = 0f - num2;
									}
									// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
									// not recovered: Unmanaged memory load: [A1DF8C]
									bool flag28 = num2 < 0f;
									obj20 = !flag28;
									float num24 = num2;
									// not recovered: Unmanaged memory load: [A1DF8C]
									num16 = num24 - 0f;
									flag12 = num16 == 0f;
									// not recovered: Unmanaged memory load: [A1DF8C]
									float num25;
									float num26;
									if (num2 > 0f)
									{
										num25 = num11 / num2;
										num26 = num9 / num2;
									}
									else
									{
										object obj32 = obj18;
										// not recovered: Unmanaged memory load: [v631 @ X8_v44+98]
										object obj33 = 0;
										num25 = (float)obj33;
										// not recovered: Unmanaged memory load: [v632 @ X8_v45+8]
										num26 = 0f;
									}
									num8 = num25 * enemyPush;
									num10 = num26 * enemyPush;
									float deltaTime2 = Time.deltaTime;
									num6 = num8 * deltaTime2;
									num12 = num10 * deltaTime2;
									((Player)obj6)._0024YsWynl((Vector3)num6);
									float time2 = Time.time;
									vector3 = (Vector3)((double)time2 + 1.5);
									_0024gQKioV = (float)vector3;
									component = component2;
									num13 = 1.5;
									obj19 = obj5;
									num15 = 0;
								}
							}
							array = sides;
							num17 = num14 + 1;
							bool flag29 = sides == null;
							obj34 = !flag29;
							num7 = num6;
							num9 = num8;
							num11 = num10;
							component2 = component;
							num = num12;
							num3 = num13;
							vector = vector3;
							_ = vector2;
							obj5 = obj19;
							num5 = num15;
							num14 = num17;
						}
						while (obj34 != null);
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x6001101")]
	[Address(RVA = "0x1A1BB98", Offset = "0x1A17B98", Length = "0x78")]
	public Teams()
	{
		// not recovered: Unmanaged memory load: [3CD7970]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj2 = this + 32;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		barrierLayer = 9;
		// not recovered: Unmanaged memory load: [A1C448]
		enemyPush = 0f;
		base._002Ector();
	}

	[Token(Token = "0x6001102")]
	[Address(RVA = "0x1A1BC10", Offset = "0x1A17C10", Length = "0x4C")]
	static Teams()
	{
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		_ = 4294967295L;
	}
}
