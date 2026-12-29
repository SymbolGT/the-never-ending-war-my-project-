using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x200015C")]
public class Artillery : MonoBehaviour
{
	[Token(Token = "0x200015D")]
	private class _0024usrZCm
	{
		[Token(Token = "0x4000D28")]
		[FieldOffset(Offset = "0x10")]
		public Vector3 _0024qLWGcg;

		[Token(Token = "0x4000D29")]
		[FieldOffset(Offset = "0x1C")]
		public Vector3 _0024NhEsqW;

		[Token(Token = "0x4000D2A")]
		[FieldOffset(Offset = "0x28")]
		public float _0024HSTTyt;

		[Token(Token = "0x4000D2B")]
		[FieldOffset(Offset = "0x30")]
		public Transform _0024vYLvtw;

		[Token(Token = "0x4000D2C")]
		[FieldOffset(Offset = "0x38")]
		public float _0024HwjBVt;

		[Token(Token = "0x4000D2D")]
		[FieldOffset(Offset = "0x3C")]
		public bool _0024uSNNkm;

		[Token(Token = "0x6000A8C")]
		[Address(RVA = "0x1952500", Offset = "0x194E500", Length = "0x8")]
		public _0024usrZCm()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000D14")]
	private static Artillery _0024ddnJzU;

	[Token(Token = "0x4000D15")]
	public const byte _0024Qtdrdv = 29;

	[Token(Token = "0x4000D16")]
	[FieldOffset(Offset = "0x20")]
	public int map;

	[Token(Token = "0x4000D17")]
	[FieldOffset(Offset = "0x24")]
	public Vector2 area;

	[Token(Token = "0x4000D18")]
	[FieldOffset(Offset = "0x30")]
	public Transform[] keepClear;

	[Token(Token = "0x4000D19")]
	[FieldOffset(Offset = "0x38")]
	public float clearRadius;

	[Token(Token = "0x4000D1A")]
	[FieldOffset(Offset = "0x3C")]
	public float playerGap;

	[Token(Token = "0x4000D1B")]
	[FieldOffset(Offset = "0x40")]
	public Vector2 wait;

	[Range(0f, 1f)]
	[Token(Token = "0x4000D1C")]
	[FieldOffset(Offset = "0x48")]
	public float barrageChance;

	[Range(0f, 1f)]
	[Token(Token = "0x4000D1D")]
	[FieldOffset(Offset = "0x4C")]
	public float nearChance;

	[Token(Token = "0x4000D1E")]
	[FieldOffset(Offset = "0x50")]
	public float fallTime;

	[Token(Token = "0x4000D1F")]
	[FieldOffset(Offset = "0x58")]
	public GameObject shell;

	[Token(Token = "0x4000D20")]
	[FieldOffset(Offset = "0x60")]
	public float shellScale;

	[Token(Token = "0x4000D21")]
	[FieldOffset(Offset = "0x68")]
	public AudioClip incoming;

	[Token(Token = "0x4000D22")]
	[FieldOffset(Offset = "0x70")]
	private readonly List<_0024usrZCm> _0024VQBqbi;

	[Token(Token = "0x4000D23")]
	[FieldOffset(Offset = "0x78")]
	private readonly List<Vector3> _0024QYlhGE;

	[Token(Token = "0x4000D24")]
	[FieldOffset(Offset = "0x80")]
	private readonly byte[] _0024YMVHCf;

	[Token(Token = "0x4000D25")]
	[FieldOffset(Offset = "0x88")]
	private float _0024eyLNwS;

	[Token(Token = "0x4000D26")]
	[FieldOffset(Offset = "0x8C")]
	private int _0024QXPqKD;

	[Token(Token = "0x4000D27")]
	[FieldOffset(Offset = "0x90")]
	private Vector3 _0024ZpljxV;

	[Token(Token = "0x17000159")]
	public static Artillery _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000A7B")]
		[Address(RVA = "0x1950568", Offset = "0x194C568", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD5408]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (Artillery)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000A7C")]
		[Address(RVA = "0x19505B0", Offset = "0x194C5B0", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD5408]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000A7D")]
	[Address(RVA = "0x1950608", Offset = "0x194C608", Length = "0x58")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD5408]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v36 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000A7E")]
	[Address(RVA = "0x1950660", Offset = "0x194C660", Length = "0x1AC")]
	private void Update()
	{
		// not recovered: Unmanaged memory load: [3CD4900]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v51 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if ((bool)(UnityEngine.Object)obj3)
		{
			// not recovered: Unmanaged memory load: [v54 @ X20_v4 (UnityEngine.Object)+110]
			if ((nint)0 == 1)
			{
				// not recovered: Unmanaged memory load: [v54 @ X20_v4 (UnityEngine.Object)+114]
				if ((nint)0 == map && !TrainingGrounds._0024TuhcKq)
				{
					// not recovered: Unmanaged memory load: [3CD5408]
					object obj5 = 0;
					object obj6 = obj5;
					// not recovered: Unmanaged memory load: [v233 @ X9_v5+98]
					object obj7 = 0;
					obj7 = this;
					object obj8 = obj5;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v54 @ X20_v4 (UnityEngine.Object)+130]
					if ((nint)0 != 0)
					{
						float time = Time.time;
						if (!(time < _0024eyLNwS))
						{
							_0024napNkl();
						}
					}
					List<_0024usrZCm> list = _0024VQBqbi;
					int num = list._size;
					if (list._size < 1)
					{
						return;
					}
					do
					{
						num--;
						System.__Canon _ = ((List<System.__Canon>)(object)_0024VQBqbi)[num];
						if (_0024VrwhlT((_0024usrZCm)(object)_))
						{
							((List<System.__Canon>)(object)_0024VQBqbi).RemoveAt(num);
						}
					}
					while (num > 0);
					return;
				}
			}
		}
		float time2 = Time.time;
		_0024QXPqKD = 0;
		float num2 = time2;
		// not recovered: Unmanaged memory load: [this @ X0 (Artillery)+44]
		float num3 = num2 + 0f;
		_0024eyLNwS = num3;
		_0024hyCpkj();
	}

	[Token(Token = "0x6000A7F")]
	[Address(RVA = "0x19509D4", Offset = "0x194C9D4", Length = "0x17C")]
	private void _0024napNkl()
	{
		int num = _0024QXPqKD - 1;
		Vector3 _2;
		if (num >= 1)
		{
			_0024QXPqKD = num;
			float time = Time.time;
			// not recovered: Unmanaged memory load: [A1DF3C]
			float num2 = UnityEngine.Random.Range(0f, 1f);
			float num3 = (_0024eyLNwS = time + num2);
			Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
			Vector2 value = default;
			Vector2 vector = Vector2.Normalize(in value);
			float num4 = UnityEngine.Random.Range(6f, 13f);
			float num5 = num3 * num4;
			Vector3 _ = _0024ZpljxV + num5;
			if (_0024ZbVkDS(_, out _2))
			{
				_0024ojipiM(_2);
			}
			return;
		}
		float time2 = Time.time;
		Vector2 vector2 = wait;
		// not recovered: Unmanaged memory load: [this @ X0 (Artillery)+44]
		float num6 = UnityEngine.Random.Range((float)vector2, 0f);
		Vector3 vector3 = (Vector3)(time2 + num6);
		_0024eyLNwS = (float)vector3;
		object obj = 12;
		while (true)
		{
			Vector3 vector4 = _0024WPzQBP();
			bool flag = _0024ZbVkDS(vector3, out _2);
			bool flag2 = !flag;
			object obj2 = !flag2;
			if (obj2 != null)
			{
				break;
			}
			obj--;
			if ((nint)obj == 1)
			{
				return;
			}
		}
		_0024ojipiM(_2);
		float value2 = UnityEngine.Random.value;
		if (value2 < barrageChance)
		{
			_0024ZpljxV = _2;
			int num9 = 0;
			_0024QXPqKD = 2;
			float time3 = Time.time;
			float num7 = time3;
			// not recovered: Unmanaged memory load: [A1DF48]
			float num8 = num7 + 0f;
			_0024eyLNwS = num8;
		}
	}

	[Token(Token = "0x6000A80")]
	[Address(RVA = "0x195176C", Offset = "0x194D76C", Length = "0x52C")]
	private unsafe void _0024yOQOcO()
	{
		List<Vector3> list = _0024QYlhGE;
		Vector3 item = default;
		nint num = default;
		if (_0024QYlhGE != null)
		{
			// not recovered: Unmanaged memory load: [v43 @ X8_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
			object obj = (nint)0 + (nint)1;
			_ = 0;
			// not recovered: Unmanaged memory load: [3CD48B8]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v175 @ X8_v24+98]
			object obj4 = 0;
			UnityEngine.Object obj5 = (UnityEngine.Object)obj4;
			if (!(UnityEngine.Object)obj4)
			{
				goto IL_02af;
			}
			bool flag = obj4 == null;
			num = unchecked((nint)null);
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [v158 @ X20_v12 (UnityEngine.Object)+20]
				bool flag2 = (nint)0 == 0;
				num = unchecked((nint)null);
				if (!flag2)
				{
					List<Vector3> list2 = _0024QYlhGE;
					// not recovered: Unmanaged memory load: [v158 @ X20_v12 (UnityEngine.Object)+20]
					Transform transform = ((Component)0).transform;
					bool flag3 = (object)transform == null;
					num = unchecked((nint)null);
					if (!flag3)
					{
						Vector3 position = transform.position;
						bool flag4 = _0024QYlhGE == null;
						num = unchecked((nint)null);
						if (!flag4)
						{
							// not recovered: Unmanaged memory load: [v159 @ X20_v29 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
							object obj6 = 0;
							// not recovered: Unmanaged memory load: [v159 @ X20_v29 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
							object obj7 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v159 @ X20_v29 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
							bool flag5 = (nint)0 == 0;
							num = unchecked((nint)null);
							if (!flag5)
							{
								// not recovered: Unmanaged memory load: [v159 @ X20_v29 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
								nint num2 = 0;
								// not recovered: Unmanaged memory load: [v154 @ X8_v56+18]
								bool flag6 = num2 < 0;
								object obj8 = !flag6;
								// not recovered: Unmanaged memory load: [v159 @ X20_v29 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
								nint num3 = 0;
								// not recovered: Unmanaged memory load: [v154 @ X8_v56+18]
								object obj9 = num3 - 0;
								bool flag7 = obj9 == null;
								if (obj8 == null)
								{
									// not recovered: Unmanaged memory load: [v159 @ X20_v29 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
									object obj10 = (nint)0 + (nint)1;
									// not recovered: Unmanaged memory load: [v159 @ X20_v29 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
									nint num4 = 0;
									// not recovered: Unmanaged memory load: [v154 @ X8_v56+18]
									bool flag8 = num4 < 0;
									obj8 = !flag8;
									// not recovered: Unmanaged memory load: [v159 @ X20_v29 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
									nint num5 = 0;
									// not recovered: Unmanaged memory load: [v154 @ X8_v56+18]
									obj9 = num5 - 0;
									flag7 = obj9 == null;
									num = unchecked((nint)null);
									if (obj8 != null)
									{
										goto IL_0a93;
									}
									// not recovered: Unmanaged memory load: [v159 @ X20_v29 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
									object obj11 = (nint)0 * (nint)12;
									// not recovered: Unmanaged memory load: [v159 @ X20_v29 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
									object obj12 = 0 + obj11;
								}
								else
								{
									_0024QYlhGE.AddWithResize(item);
								}
								goto IL_02af;
							}
						}
					}
				}
			}
		}
		goto IL_0a69;
		IL_0a93:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		object obj13 = default;
		OutOfMemoryException ex3 = default;
		IndexOutOfRangeException ex2;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj13 = 1;
		}
		else
		{
			bool flag9 = num != 1;
			ex2 = ex;
			if (flag9)
			{
				goto IL_0f21;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj14 = default;
			ex3 = (OutOfMemoryException)obj14;
		}
		goto IL_0b31;
		IL_0a29:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_0a37;
		IL_041d:
		// not recovered: Method not found @186D9C8
		object obj15 = 0;
		goto IL_0d59;
		IL_0d59:
		// not recovered: Unmanaged memory load: [v730 @ X0_v48+8]
		num = 0;
		// not recovered: Indirect call: [v730 @ X0_v48] (should have been resolved before IL gen)
		object obj16 = default;
		if (obj16 == null)
		{
			goto IL_0a1b;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [3CD5438]
		object obj19 = 0;
		object obj20 = obj15;
		object obj21 = obj16;
		bool flag11 = default;
		UnityEngine.Object obj28 = default;
		object obj29 = default;
		object obj30 = default;
		object obj40 = default;
		while (true)
		{
			object obj22 = obj21;
			// not recovered: Unmanaged memory load: [v798 @ X8_v41+126]
			object obj23 = 0;
			// not recovered: Unmanaged memory load: [v798 @ X8_v41+126]
			if ((nint)0 == 0)
			{
				goto IL_0555;
			}
			// not recovered: Unmanaged memory load: [v798 @ X8_v41+90]
			object obj24 = (nint)0 + (nint)8;
			bool flag10 = flag11;
			object obj25;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v893 @ X10_v41-8]
				bool flag12 = 0 < (nint)obj17;
				object obj8 = !flag12;
				// not recovered: Unmanaged memory load: [v893 @ X10_v41-8]
				object obj9 = 0 - obj17;
				// not recovered: Unmanaged memory load: [v893 @ X10_v41-8]
				if (0 == (nint)obj17)
				{
					break;
				}
				obj23--;
				bool flag13 = (nint)obj23 < 1;
				obj8 = !flag13;
				obj9 = obj23 - 1;
				bool flag7 = obj9 == null;
				obj25 = obj24 + 16;
				flag11 = (nint)obj23 != 1;
				flag10 = flag11;
				obj24 = obj25;
				if (flag11)
				{
					continue;
				}
				goto IL_0555;
			}
			object obj26 = obj22 + obj24;
			object obj27 = obj26 + 304;
			obj15 = obj20;
			flag11 = flag10;
			obj25 = obj24;
			goto IL_0df0;
			IL_0eab:
			// not recovered: Indirect call: [v974 @ X0_v63] (should have been resolved before IL gen)
			bool flag14 = obj28;
			bool flag15 = !flag14;
			num = unchecked((nint)null);
			if (!flag15)
			{
				bool flag16 = (object)obj28 == null;
				num = unchecked((nint)null);
				if (flag16)
				{
					goto IL_0a37;
				}
				// not recovered: Unmanaged memory load: [v978 @ X0_v65 (UnityEngine.Object)+B8]
				bool flag17 = (nint)0 == 0;
				num = unchecked((nint)null);
				if (!flag17)
				{
					// not recovered: Unmanaged memory load: [v978 @ X0_v65 (UnityEngine.Object)+38]
					bool flag18 = (UnityEngine.Object)0;
					bool flag19 = !flag18;
					num = unchecked((nint)null);
					if (!flag19)
					{
						// not recovered: Unmanaged memory load: [v978 @ X0_v65 (UnityEngine.Object)+38]
						bool flag20 = (nint)0 == 0;
						obj29 = (object)(&obj30);
						ex3 = null;
						obj13 = 0;
						num = unchecked((nint)null);
						if (!flag20)
						{
							List<Vector3> list3 = _0024QYlhGE;
							// not recovered: Unmanaged memory load: [v978 @ X0_v65 (UnityEngine.Object)+38]
							Vector3 position2 = ((Transform)0).position;
							bool flag21 = _0024QYlhGE == null;
							num = unchecked((nint)null);
							if (!flag21)
							{
								// not recovered: Unmanaged memory load: [v274 @ X20_v28 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
								object obj31 = 0;
								object obj32 = obj19;
								// not recovered: Unmanaged memory load: [v274 @ X20_v28 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
								object obj33 = (nint)0 + (nint)1;
								// not recovered: Unmanaged memory load: [v274 @ X20_v28 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
								bool flag22 = (nint)0 == 0;
								num = unchecked((nint)null);
								if (!flag22)
								{
									// not recovered: Unmanaged memory load: [v274 @ X20_v28 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
									obj25 = 0;
									// not recovered: Unmanaged memory load: [v274 @ X20_v28 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
									nint num6 = 0;
									// not recovered: Unmanaged memory load: [v272 @ X8_v49+18]
									bool flag23 = num6 < 0;
									object obj8 = !flag23;
									// not recovered: Unmanaged memory load: [v274 @ X20_v28 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
									nint num7 = 0;
									// not recovered: Unmanaged memory load: [v272 @ X8_v49+18]
									object obj9 = num7 - 0;
									bool flag7 = obj9 == null;
									if (obj8 == null)
									{
										// not recovered: Unmanaged memory load: [v274 @ X20_v28 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
										object obj34 = (nint)0 + (nint)1;
										// not recovered: Unmanaged memory load: [v274 @ X20_v28 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
										nint num8 = 0;
										// not recovered: Unmanaged memory load: [v272 @ X8_v49+18]
										bool flag24 = num8 < 0;
										obj8 = !flag24;
										// not recovered: Unmanaged memory load: [v274 @ X20_v28 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
										nint num9 = 0;
										// not recovered: Unmanaged memory load: [v272 @ X8_v49+18]
										obj9 = num9 - 0;
										flag7 = obj9 == null;
										obj29 = (object)(&obj30);
										ex3 = null;
										obj13 = 0;
										num = unchecked((nint)null);
										if (obj8 != null)
										{
											goto IL_0a85;
										}
										// not recovered: Unmanaged memory load: [v274 @ X20_v28 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
										object obj35 = (nint)0 * (nint)12;
										// not recovered: Unmanaged memory load: [v274 @ X20_v28 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
										object obj36 = 0 + obj35;
										num = unchecked((nint)null);
									}
									else
									{
										// not recovered: Unmanaged memory load: [v905 @ X9_v31+38]
										object obj37 = 0;
										// not recovered: Unmanaged memory load: [v996 @ X8_v50+58]
										num = 0;
										_0024QYlhGE.AddWithResize(item);
									}
									goto IL_09e3;
								}
							}
							goto IL_0a45;
						}
						goto IL_0a77;
					}
				}
			}
			goto IL_09e3;
			IL_09e3:
			bool flag25 = obj16 == null;
			object obj38 = !flag25;
			obj20 = obj15;
			obj21 = obj16;
			if (obj38 != null)
			{
				continue;
			}
			goto IL_0a1b;
			IL_06aa:
			// not recovered: Method not found @186D9C8
			obj15 = 0;
			goto IL_0eab;
			IL_0555:
			// not recovered: Method not found @186D9C8
			obj15 = 0;
			goto IL_0df0;
			IL_0df0:
			// not recovered: Unmanaged memory load: [v912 @ X0_v60+8]
			num = 0;
			// not recovered: Indirect call: [v912 @ X0_v60] (should have been resolved before IL gen)
			object obj39 = obj40 & 1;
			bool flag26 = obj39 == null;
			obj29 = (object)(&obj30);
			ex3 = null;
			obj13 = 0;
			if (flag26)
			{
				break;
			}
			if (obj16 == null)
			{
				goto IL_0a29;
			}
			object obj41 = obj16;
			// not recovered: Unmanaged memory load: [v916 @ X8_v44+126]
			object obj42 = 0;
			// not recovered: Unmanaged memory load: [v916 @ X8_v44+126]
			if ((nint)0 == 0)
			{
				goto IL_06aa;
			}
			// not recovered: Unmanaged memory load: [v916 @ X8_v44+90]
			object obj43 = (nint)0 + (nint)8;
			bool flag27 = flag11;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v959 @ X10_v36-8]
				bool flag28 = 0 < (nint)obj18;
				object obj8 = !flag28;
				// not recovered: Unmanaged memory load: [v959 @ X10_v36-8]
				object obj9 = 0 - obj18;
				// not recovered: Unmanaged memory load: [v959 @ X10_v36-8]
				if (0 == (nint)obj18)
				{
					break;
				}
				obj42--;
				bool flag29 = (nint)obj42 < 1;
				obj8 = !flag29;
				obj9 = obj42 - 1;
				bool flag7 = obj9 == null;
				obj25 = obj43 + 16;
				flag11 = (nint)obj42 != 1;
				flag27 = flag11;
				obj43 = obj25;
				if (flag11)
				{
					continue;
				}
				goto IL_06aa;
			}
			object obj44 = obj41 + obj43;
			object obj45 = obj44 + 304;
			flag11 = flag27;
			obj25 = obj43;
			goto IL_0eab;
		}
		goto IL_0b31;
		IL_0b31:
		object obj46 = obj29;
		if (obj29 == null)
		{
			goto IL_0f44;
		}
		object obj47 = obj46;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj48 = 0;
		// not recovered: Unmanaged memory load: [v568 @ X8_v11+126]
		object obj49 = 0;
		// not recovered: Unmanaged memory load: [v568 @ X8_v11+126]
		if ((nint)0 == 0)
		{
			goto IL_0bfa;
		}
		// not recovered: Unmanaged memory load: [v568 @ X8_v11+90]
		object obj50 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v673 @ X10_v11-8]
			if (0 == (nint)obj48)
			{
				break;
			}
			obj49--;
			obj50 += 16;
			if ((nint)obj49 != 1)
			{
				continue;
			}
			goto IL_0bfa;
		}
		object obj51 = obj47 + obj50;
		object obj52 = obj51 + 304;
		goto IL_0f90;
		IL_0a45:
		NullReferenceException ex5 = new NullReferenceException();
		obj29 = (object)(&obj30);
		ex3 = null;
		obj13 = 0;
		goto IL_0a69;
		IL_0a1b:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0a29;
		IL_0f90:
		// not recovered: Unmanaged memory load: [v710 @ X0_v15+8]
		num = 0;
		// not recovered: Indirect call: [v710 @ X0_v15] (should have been resolved before IL gen)
		goto IL_0f44;
		IL_0f44:
		bool flag30 = ex3 == null;
		object obj53 = !flag30;
		if (obj53 == null)
		{
			bool flag31 = obj13 == null;
			object obj54 = !flag31;
			OutOfMemoryException ex7 = ex3;
			if (obj54 == null)
			{
				return;
			}
		}
		else
		{
			OutOfMemoryException ex7 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		IndexOutOfRangeException ex8 = default;
		ex2 = ex8;
		goto IL_0f21;
		IL_0a37:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_0a45;
		IL_02af:
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj55 = 0;
		object obj56 = obj55;
		// not recovered: Unmanaged memory load: [v388 @ X0_v45+98]
		object obj57 = 0;
		UnityEngine.Object obj58 = (UnityEngine.Object)obj57;
		if (!(UnityEngine.Object)obj57)
		{
			return;
		}
		bool flag32 = obj57 == null;
		num = unchecked((nint)null);
		if (!flag32)
		{
			// not recovered: Unmanaged memory load: [v160 @ X20_v16 (UnityEngine.Object)+50]
			object obj59 = 0;
			// not recovered: Unmanaged memory load: [v160 @ X20_v16 (UnityEngine.Object)+50]
			bool flag33 = (nint)0 == 0;
			num = unchecked((nint)null);
			if (!flag33)
			{
				object obj60 = obj59;
				// not recovered: Unmanaged memory load: [3CD5130]
				object obj25 = 0;
				// not recovered: Unmanaged memory load: [v596 @ X8_v32+126]
				object obj61 = 0;
				// not recovered: Unmanaged memory load: [v596 @ X8_v32+126]
				if ((nint)0 == 0)
				{
					goto IL_041d;
				}
				// not recovered: Unmanaged memory load: [v596 @ X8_v32+90]
				object obj62 = (nint)0 + (nint)8;
				bool flag34 = flag11;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v695 @ X10_v46-8]
					bool flag35 = 0 < (nint)obj25;
					object obj8 = !flag35;
					// not recovered: Unmanaged memory load: [v695 @ X10_v46-8]
					object obj9 = 0 - obj25;
					// not recovered: Unmanaged memory load: [v695 @ X10_v46-8]
					if (0 == (nint)obj25)
					{
						break;
					}
					obj61--;
					bool flag36 = (nint)obj61 < 1;
					obj8 = !flag36;
					obj9 = obj61 - 1;
					bool flag7 = obj9 == null;
					obj25 = obj62 + 16;
					flag11 = (nint)obj61 != 1;
					flag34 = flag11;
					obj62 = obj25;
					if (flag11)
					{
						continue;
					}
					goto IL_041d;
				}
				object obj63 = obj60 + obj62;
				object obj64 = obj63 + 304;
				flag11 = flag34;
				obj25 = obj62;
				goto IL_0d59;
			}
		}
		goto IL_0a69;
		IL_0bfa:
		// not recovered: Method not found @186D9C8
		obj15 = 0;
		goto IL_0f90;
		IL_0f21:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0a69:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_0a77;
		IL_0a77:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_0a85;
		IL_0a85:
		IndexOutOfRangeException ex12 = new IndexOutOfRangeException();
		goto IL_0a93;
	}

	[Token(Token = "0x6000A81")]
	[Address(RVA = "0x1951634", Offset = "0x194D634", Length = "0x138")]
	private Vector3 _0024WPzQBP()
	{
		_0024yOQOcO();
		List<Vector3> list = _0024QYlhGE;
		if (_0024QYlhGE != null)
		{
			// not recovered: Unmanaged memory load: [v17 @ X8_v1 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
			if ((nint)0 >= (nint)1)
			{
				float value = UnityEngine.Random.value;
				if (value < nearChance)
				{
					Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
					Vector2 value2 = default;
					Vector2 vector = Vector2.Normalize(in value2);
					float minInclusive = playerGap + 2f;
					float num = UnityEngine.Random.Range(minInclusive, 26f);
					List<Vector3> list2 = _0024QYlhGE;
					if (_0024QYlhGE != null)
					{
						// not recovered: Unmanaged memory load: [v99 @ X19_v5 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						int index = UnityEngine.Random.Range(0, 0);
						return _0024QYlhGE[index];
					}
					goto IL_01a2;
				}
			}
			Transform transform = base.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				float num2 = UnityEngine.Random.Range(-0.5f, 0.5f);
				float num3 = UnityEngine.Random.Range(-0.5f, 0.5f);
				return (Vector3)0;
			}
		}
		goto IL_01a2;
		IL_01a2:
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	[Token(Token = "0x6000A82")]
	[Address(RVA = "0x1951084", Offset = "0x194D084", Length = "0x374")]
	private unsafe bool _0024ZbVkDS(Vector3 _1, out Vector3 _2)
	{
		_2.x = (float)_1;
		double num = default;
		_2.y = (float)num;
		float num2 = default;
		_2.z = num2;
		bool flag = (object)this == null;
		List<Vector3>.Enumerator enumerator = (List<Vector3>.Enumerator)0;
		double num3 = num;
		ref Vector3 reference = ref _2;
		if (!flag)
		{
			Transform transform = base.transform;
			bool flag2 = (object)transform == null;
			enumerator = (List<Vector3>.Enumerator)0;
			num3 = num;
			reference = ref *(Vector3*)null;
			if (!flag2)
			{
				Vector3 position = transform.position;
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				double num4 = (double)area * 0.5;
				if (!(0.0 > num4))
				{
					// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
					// not recovered: Unmanaged memory load: [this @ X0 (Artillery)+28]
					enumerator = (List<Vector3>.Enumerator)(0 * 0.5);
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2) <= System.Runtime.CompilerServices.Unsafe.As<List<Vector3>.Enumerator, UIntPtr>(ref enumerator))
					{
						Transform[] array = keepClear;
						bool flag3 = keepClear == null;
						num3 = 0.5;
						reference = ref *(Vector3*)null;
						if (flag3)
						{
							goto IL_05d3;
						}
						bool flag4 = array.Length < 1;
						num3 = 0.5;
						reference = ref *(Vector3*)null;
						if (flag4)
						{
							goto IL_0325;
						}
						object obj = array.Length & 0xFFFFFFFFL;
						object obj2 = keepClear + 32;
						float num6 = default;
						float num5 = num6;
						double num8 = default;
						double num7 = num8;
						object obj3 = 0;
						object obj4 = 0;
						Vector3 vector = (Vector3)enumerator;
						double num9 = num4;
						double num10 = 0.5;
						ref Vector3 reference2 = ref *(Vector3*)null;
						while (true)
						{
							bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
							object obj5 = !flag5;
							num6 = num5;
							num8 = num7;
							object obj6 = obj3;
							enumerator = (List<Vector3>.Enumerator)vector;
							num4 = num9;
							num3 = num10;
							reference = ref reference2;
							if (obj5 != null)
							{
								break;
							}
							bool flag6 = obj4 == null;
							object obj7 = !flag6;
							if (obj7 == null)
							{
								obj4 = 1;
							}
							// not recovered: Unmanaged memory load: [v97 @ X26_v7+v99 @ X23_v10*8]
							bool flag7 = (UnityEngine.Object)0;
							bool flag8 = !flag7;
							enumerator = (List<Vector3>.Enumerator)vector;
							reference = ref *(Vector3*)null;
							if (!flag8)
							{
								// not recovered: Unmanaged memory load: [v97 @ X26_v7+v99 @ X23_v10*8]
								bool flag9 = (nint)0 == 0;
								num6 = num5;
								num8 = num7;
								obj6 = obj3;
								enumerator = (List<Vector3>.Enumerator)vector;
								num4 = num9;
								num3 = num10;
								reference = ref *(Vector3*)null;
								if (flag9)
								{
									goto IL_05d3;
								}
								// not recovered: Unmanaged memory load: [v97 @ X26_v7+v99 @ X23_v10*8]
								Vector3 position2 = ((Transform)0).position;
								float num11 = _0024tVfZFE(vector, _1);
								num10 = clearRadius;
								bool flag10 = num11 < clearRadius;
								num5 = num2;
								num7 = num;
								enumerator = (List<Vector3>.Enumerator)num11;
								num9 = (double)_1;
								reference = ref *(Vector3*)null;
								if (flag10)
								{
									goto IL_05c5;
								}
							}
							obj = array.Length;
							obj6 = obj3 + 1;
							bool flag11 = (nint)obj6 < array.Length;
							num6 = num5;
							num8 = num7;
							num4 = num9;
							num3 = num10;
							obj3 = obj6;
							vector = (Vector3)enumerator;
							reference2 = ref reference;
							if (flag11)
							{
								continue;
							}
							goto IL_0325;
						}
						goto IL_05e1;
					}
				}
				goto IL_05c5;
			}
		}
		goto IL_05d3;
		IL_0854:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_05d3:
		NullReferenceException ex = new NullReferenceException();
		goto IL_05e1;
		IL_05ef:
		// not recovered: Method not found @186C100
		object obj8 = default;
		object obj9;
		object obj10 = default;
		OutOfMemoryException ex2;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) == (void*)2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj8 = 1;
			obj9 = obj10;
		}
		else
		{
			bool flag12 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != (void*)1;
			OutOfMemoryException ex3 = default;
			ex2 = ex3;
			if (flag12)
			{
				goto IL_0854;
			}
			// not recovered: Method not found @3AE3D70
			object obj11 = default;
			obj9 = obj11;
			// not recovered: Method not found @3AE3D80
			obj10 = obj11;
		}
		// not recovered: Method not found @277284C
		bool flag13 = obj9 == null;
		reference = ref *(Vector3*)null;
		IndexOutOfRangeException ex5 = default;
		IndexOutOfRangeException ex4 = ex5;
		if (flag13)
		{
			goto IL_040f;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		reference = ref *(Vector3*)null;
		ex2 = ex6;
		goto IL_0854;
		IL_05c5:
		return false;
		IL_040f:
		bool flag14 = obj8 == null;
		object obj12 = !flag14;
		if (obj12 == null)
		{
			if ((nint)obj9 != 10)
			{
				bool flag15 = obj9 == null;
				object obj13 = !flag15;
				if (obj13 != null)
				{
					goto IL_05c5;
				}
			}
			Transform transform2 = base.transform;
			bool flag16 = (object)transform2 == null;
			reference = ref *(Vector3*)null;
			if (!flag16)
			{
				Vector3 position3 = transform2.position;
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj14 = 0;
				object obj15 = obj14;
				// not recovered: Unmanaged memory load: [v320 @ X10_v3+98]
				object obj16 = 0;
				// not recovered: Unmanaged memory load: [v721 @ X8_v15+24]
				if (Physics.Raycast(_1, (Vector3)0, out var hitInfo, 90f, 1, QueryTriggerInteraction.Ignore))
				{
					object obj17 = obj14;
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					// not recovered: Unmanaged memory load: [v728 @ X8_v17+98]
					object obj18 = 0;
					// not recovered: Unmanaged memory load: [v439 @ X8_v18+18]
					object obj19 = 0 * _1;
					// not recovered: Unmanaged memory load: [v439 @ X8_v18+20]
					nint num12 = 0;
					// not recovered: Unmanaged memory load: [A1DDC8]
					object obj20 = num12 * 0;
					float x = (float)hitInfo + (float)obj19;
					object obj21 = default;
					float z = (float)obj21 + (float)obj20;
					_2.x = x;
					_2.z = z;
					return true;
				}
				goto IL_05c5;
			}
			goto IL_05d3;
		}
		goto IL_05ef;
		IL_05e1:
		ex4 = new IndexOutOfRangeException();
		goto IL_05ef;
		IL_0325:
		_0024yOQOcO();
		if (_0024QYlhGE != null)
		{
			List<Vector3>.Enumerator enumerator2 = _0024QYlhGE.GetEnumerator();
			float num13 = num2;
			List<Vector3>.Enumerator enumerator3 = default;
			float num15 = default;
			while (true)
			{
				if (enumerator3.MoveNext())
				{
					float num14 = _0024tVfZFE((Vector3)0, _1);
					num3 = playerGap;
					bool flag17 = !(num14 < playerGap);
					num13 = num15;
					float num6 = num2;
					double num8 = num;
					enumerator = (List<Vector3>.Enumerator)num14;
					double num4 = (double)_1;
					if (!flag17)
					{
						num13 = num15;
						num6 = num2;
						num8 = num;
						enumerator = (List<Vector3>.Enumerator)num14;
						num4 = (double)_1;
						obj9 = 9;
						break;
					}
					continue;
				}
				obj9 = 10;
				break;
			}
			// not recovered: Method not found @277284C
			obj8 = 0;
			obj10 = 0;
			ex5 = (IndexOutOfRangeException)(&enumerator3);
			reference = ref *(Vector3*)null;
			ex4 = (IndexOutOfRangeException)(&enumerator3);
			goto IL_040f;
		}
		goto IL_05d3;
	}

	[Token(Token = "0x6000A83")]
	[Address(RVA = "0x1951C98", Offset = "0x194DC98", Length = "0x94")]
	private static float _0024tVfZFE(Vector3 _1, Vector3 _2)
	{
		object obj = _1 - _2;
		object obj3 = default;
		object obj2 = obj3 - obj3;
		object obj5 = default;
		object obj6 = default;
		object obj4 = obj5 - obj6;
		object obj7 = obj * obj;
		object obj8 = obj2 * obj2;
		object obj9 = obj7 + obj8;
		object obj10 = obj4 * obj4;
		float result = (float)obj10 + (float)obj9;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		return result;
	}

	[Token(Token = "0x6000A84")]
	[Address(RVA = "0x19513F8", Offset = "0x194D3F8", Length = "0x23C")]
	private void _0024ojipiM(Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		_0024mRyAYo(_1);
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v77 @ X0_v7+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj4 = 0;
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [v96 @ X8_v11+98]
		object obj6 = 0;
		if (!(UnityEngine.Object)obj3 || !(UnityEngine.Object)obj6)
		{
			return;
		}
		bool flag = obj6 == null;
		Vector3 vector = _1;
		Array array = null;
		if (!flag)
		{
			if (!((RoomManager)obj6)._0024WGppCI)
			{
				return;
			}
			byte[] array2 = _0024YMVHCf;
			bool flag2 = _0024YMVHCf == null;
			vector = _1;
			array = null;
			if (!flag2)
			{
				array2[0] = 0;
				object obj7 = 0;
				array = null;
				float num2 = default;
				Vector3 vector2 = default;
				string message = default;
				while (true)
				{
					bool flag3 = obj7 == null;
					float num = (float)_1;
					if (!flag3)
					{
						bool flag4 = (nint)obj7 == 2;
						num = num2;
						if (!flag4)
						{
							bool flag5 = (nint)obj7 != 1;
							num = (float)vector2;
							vector = vector2;
							if (flag5)
							{
								// not recovered: Method not found @18338E0
								IndexOutOfRangeException ex = new IndexOutOfRangeException(message);
								// not recovered: Method not found @18338E0
								// not recovered: Method not found @18338E0
								ArgumentNullException ex2 = new ArgumentNullException();
								throw new IndexOutOfRangeException();
							}
						}
					}
					byte[] bytes = BitConverter.GetBytes(num);
					bool flag6 = bytes == null;
					vector = (Vector3)num;
					if (flag6)
					{
						break;
					}
					array = _0024YMVHCf;
					bytes.CopyTo(_0024YMVHCf, 1);
					obj7++;
					int num3 = 1 + 4;
					bool flag7 = (nint)obj7 != 3;
					object obj8 = 0;
					int num4 = 1;
					if (!flag7)
					{
						bool flag8 = obj3 == null;
						obj8 = 0;
						num4 = num3;
						vector = (Vector3)num;
						if (flag8)
						{
							break;
						}
						((PlayerNetwork)obj3)._0024JyIUcS(_0024YMVHCf, 13, true);
						return;
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000A85")]
	[Address(RVA = "0x1952124", Offset = "0x194E124", Length = "0x254")]
	public void _0024flsIum(string _1, byte[] _2, int _3)
	{
		if (_3 < 13)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4900]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v76 @ X8_v8+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = TrainingGrounds._0024TuhcKq;
		bool flag2 = !flag;
		object obj5 = !flag2;
		if (obj5 != null || !(UnityEngine.Object)obj3)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v78 @ X22_v4 (UnityEngine.Object)+110]
		if ((nint)0 != 1)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v78 @ X22_v4 (UnityEngine.Object)+114]
		if ((nint)0 != map)
		{
			return;
		}
		float num = BitConverter.ToSingle(_2, 1);
		float num2 = BitConverter.ToSingle(_2, 5);
		float num3 = BitConverter.ToSingle(_2, 9);
		if (_0024CPGheW((Vector3)num))
		{
			if (!_0024HyMXIl._0024Laneqt(_1))
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD48B8]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v324 @ X8_v21+98]
			object obj8 = 0;
			UnityEngine.Object obj9 = (UnityEngine.Object)obj8;
			if ((bool)(UnityEngine.Object)obj8)
			{
				// not recovered: Unmanaged memory load: [v157 @ X20_v7 (UnityEngine.Object)+20]
				Transform transform = ((Component)0).transform;
				Vector3 position = transform.position;
				float num4 = _0024tVfZFE((Vector3)num, (Vector3)num);
				double num5 = (double)playerGap * 0.5;
				if ((double)num4 < num5)
				{
					return;
				}
			}
			_0024mRyAYo((Vector3)num);
		}
		else
		{
			_0024HyMXIl._0024xbHAUU(_1);
		}
	}

	[Token(Token = "0x6000A86")]
	[Address(RVA = "0x1952378", Offset = "0x194E378", Length = "0x188")]
	private bool _0024CPGheW(Vector3 _1)
	{
		if ((object)this != null)
		{
			Transform transform = base.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				double num = (double)area * 0.5;
				double num2 = num + 1.0;
				bool flag = _1 < (object)num2;
				object obj = !flag;
				double num3 = (double)_1 - num2;
				bool flag2 = num3 == 0.0;
				object obj2 = !flag2;
				object obj3 = obj & obj2;
				if (obj3 == null)
				{
					// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
					double num5 = default;
					double num4 = num5 - num5;
					// not recovered: Unmanaged memory load: [this @ X0 (Artillery)+28]
					double num6 = 0.0 * 0.5;
					double num7 = num6 + 1.0;
					double num8 = default;
					bool flag3 = num8 < num7;
					object obj4 = !flag3;
					double num9 = num8 - num7;
					bool flag4 = num9 == 0.0;
					object obj5 = ~obj4;
					object obj6 = obj5 | flag4;
					object obj7 = ~obj6;
					bool flag5;
					bool flag6;
					bool flag7;
					if (obj7 == null)
					{
						double num10 = num4 - 194.0;
						flag5 = num10 < 0.0;
						flag6 = num10 == 0.0;
						object obj8 = num4 ^ 0xC2;
						object obj9 = num4 ^ num10;
						object obj10 = obj8 & obj9;
						flag7 = (nint)obj10 < 0;
					}
					else
					{
						flag7 = false;
						flag6 = true;
						flag5 = false;
					}
					bool flag8 = flag5 == flag7;
					object obj11 = !flag6;
					object obj12 = flag8 & obj11;
					object obj13 = ~obj12;
					bool flag9;
					if (obj13 == null)
					{
						double num11 = num4 - 1115160576.0;
						flag9 = num11 < 0.0;
					}
					else
					{
						flag9 = false;
					}
					if (flag9)
					{
						Transform[] array = keepClear;
						if (keepClear == null)
						{
							goto IL_03dd;
						}
						if (array.Length < 1)
						{
							goto IL_03cf;
						}
						object obj14 = array.Length & 0xFFFFFFFFL;
						object obj15 = keepClear + 32;
						object obj16 = 0;
						object obj17 = 0;
						Vector3 _2 = (Vector3)1115160576;
						while (true)
						{
							bool flag10 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj16) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14);
							object obj18 = !flag10;
							if (obj18 != null)
							{
								break;
							}
							bool flag11 = obj17 == null;
							object obj19 = !flag11;
							if (obj19 == null)
							{
								obj17 = 1;
							}
							// not recovered: Unmanaged memory load: [v63 @ X25_v7+v65 @ X22_v8*8]
							if ((bool)(UnityEngine.Object)0)
							{
								// not recovered: Unmanaged memory load: [v63 @ X25_v7+v65 @ X22_v8*8]
								if ((nint)0 == 0)
								{
									goto IL_03dd;
								}
								// not recovered: Unmanaged memory load: [v63 @ X25_v7+v65 @ X22_v8*8]
								Vector3 position2 = ((Transform)0).position;
								float num12 = _0024tVfZFE(_2, _1);
								num4 = (double)clearRadius + -1.0;
								bool flag12 = (double)num12 < num4;
								_2 = (Vector3)num12;
								if (flag12)
								{
									goto IL_0238;
								}
							}
							obj14 = array.Length;
							obj16++;
							if ((nint)obj16 < array.Length)
							{
								continue;
							}
							goto IL_03cf;
						}
						goto IL_03eb;
					}
				}
				goto IL_0238;
			}
		}
		goto IL_03dd;
		IL_03cf:
		return true;
		IL_03dd:
		NullReferenceException ex = new NullReferenceException();
		goto IL_03eb;
		IL_03eb:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
		IL_0238:
		return false;
	}

	[Token(Token = "0x6000A87")]
	[Address(RVA = "0x1951D2C", Offset = "0x194DD2C", Length = "0x3F8")]
	private void _0024mRyAYo(Vector3 _1)
	{
		List<_0024usrZCm> list = _0024VQBqbi;
		if (list._size > 8)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD5460]
		object obj = 0;
		object obj2 = new object();
		double num = (double)_1 + 26.0;
		object obj4 = default;
		object obj3 = obj4 + 1118437376;
		object obj6 = default;
		object obj5 = obj6 + 1108869120;
		float time = Time.time;
		if ((bool)shell)
		{
			// not recovered: Unmanaged memory load: [3CD5098]
			object obj7 = 0;
			// not recovered: Method not found @1F3ACEC
			// not recovered: Unmanaged memory load: [3CD5448]
			object obj8 = 0;
			// not recovered: Method not found @1E8B618
			// not recovered: Unmanaged memory load: [v182 @ X0_v20+18]
			if ((nint)0 < (nint)1)
			{
				goto IL_01bf;
			}
			// not recovered: Unmanaged memory load: [v182 @ X0_v20+18]
			object obj9 = 0 & 0xFFFFFFFFL;
			object obj11 = default;
			object obj10 = obj11 + 32;
			object obj12 = 0;
			while (true)
			{
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9);
				object obj13 = !flag;
				if (obj13 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v364 @ X24_v9+v367 @ X23_v14*8]
				UnityEngine.Object.Destroy((UnityEngine.Object)0);
				// not recovered: Unmanaged memory load: [v182 @ X0_v20+18]
				obj9 = 0;
				obj12++;
				object obj14 = obj12;
				// not recovered: Unmanaged memory load: [v182 @ X0_v20+18]
				if ((nint)obj14 < 0)
				{
					continue;
				}
				goto IL_01bf;
			}
		}
		else
		{
			List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024VQBqbi;
			System.__Canon[] items = list2._items;
			int version = list2._version + 1;
			list2._version = version;
			bool flag2 = list2._size < items.Length;
			object obj15 = !flag2;
			if (obj15 != null)
			{
				list2.AddWithResize((System.__Canon)obj2);
				return;
			}
			int size = list2._size + 1;
			list2._size = size;
			bool flag3 = list2._size < items.Length;
			object obj16 = !flag3;
			if (obj16 == null)
			{
				object obj17 = items + list2._size;
				object obj18 = obj17 + 32;
				obj18 = obj2;
				// not recovered: Method not found @1833880
				return;
			}
		}
		goto IL_0501;
		IL_0359:
		// not recovered: Unmanaged memory load: [3CD5468]
		object obj19 = 0;
		UnityEngine.Object obj20 = default;
		obj20.name = (string)obj19;
		Transform transform = ((GameObject)obj20).transform;
		object obj21 = obj2 + 48;
		obj21 = transform;
		// not recovered: Method not found @1833880
		Vector3 localScale = ((Transform)obj21).localScale;
		Vector3 localScale2 = (Vector3)(time * shellScale);
		float num2 = (float)obj3 * shellScale;
		((Transform)obj21).localScale = localScale2;
		// not recovered: Method not found @3AE3BD8
		return;
		IL_0501:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
		IL_01bf:
		// not recovered: Unmanaged memory load: [3CD5440]
		object obj22 = 0;
		// not recovered: Method not found @1E8B618
		// not recovered: Unmanaged memory load: [v183 @ X0_v23+18]
		if ((nint)0 < (nint)1)
		{
			goto IL_028c;
		}
		// not recovered: Unmanaged memory load: [v183 @ X0_v23+18]
		object obj23 = 0 & 0xFFFFFFFFL;
		object obj25 = default;
		object obj24 = obj25 + 32;
		object obj26 = 0;
		while (true)
		{
			bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj26) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj23);
			object obj27 = !flag4;
			if (obj27 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v365 @ X24_v8+v368 @ X23_v11*8]
			UnityEngine.Object.Destroy((UnityEngine.Object)0);
			// not recovered: Unmanaged memory load: [v183 @ X0_v23+18]
			obj23 = 0;
			obj26++;
			object obj28 = obj26;
			// not recovered: Unmanaged memory load: [v183 @ X0_v23+18]
			if ((nint)obj28 < 0)
			{
				continue;
			}
			goto IL_028c;
		}
		goto IL_0501;
		IL_028c:
		// not recovered: Unmanaged memory load: [3CD5450]
		object obj29 = 0;
		// not recovered: Method not found @1E8B618
		// not recovered: Unmanaged memory load: [v184 @ X0_v26+18]
		if ((nint)0 < (nint)1)
		{
			goto IL_0359;
		}
		// not recovered: Unmanaged memory load: [v184 @ X0_v26+18]
		object obj30 = 0 & 0xFFFFFFFFL;
		object obj32 = default;
		object obj31 = obj32 + 32;
		object obj33 = 0;
		while (true)
		{
			bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj33) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj30);
			object obj34 = !flag5;
			if (obj34 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v366 @ X24_v7+v369 @ X23_v8*8]
			UnityEngine.Object.Destroy((UnityEngine.Object)0);
			// not recovered: Unmanaged memory load: [v184 @ X0_v26+18]
			obj30 = 0;
			obj33++;
			object obj35 = obj33;
			// not recovered: Unmanaged memory load: [v184 @ X0_v26+18]
			if ((nint)obj35 < 0)
			{
				continue;
			}
			goto IL_0359;
		}
		goto IL_0501;
	}

	[Token(Token = "0x6000A88")]
	[Address(RVA = "0x1950B50", Offset = "0x194CB50", Length = "0x534")]
	private bool _0024VrwhlT(_0024usrZCm _1)
	{
		float time = Time.time;
		float num2;
		object obj2;
		object obj19;
		Vector3 vector;
		object obj18;
		if (_1 != null)
		{
			float num = time - _1._0024HSTTyt;
			num2 = num / fallTime;
			bool flag = (byte)(~(_1._0024uSNNkm ? 1u : 0u)) != 0;
			object obj = !flag;
			obj2 = 0;
			if (obj == null)
			{
				// not recovered: Unmanaged memory load: [A1DF18]
				bool flag2 = !(num2 > 0f);
				obj2 = 0;
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj3 = 0;
					_1._0024uSNNkm = true;
					object obj4 = obj3;
					// not recovered: Unmanaged memory load: [v262 @ X8_v49+98]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [v263 @ X8_v50+18]
					object obj6 = (nint)0 * (nint)0;
					Vector3 _2 = _1._0024NhEsqW + obj6;
					// not recovered: Unmanaged memory load: [A1DD4C]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [A1DE10]
					float _3 = UnityEngine.Random.Range(num3, 0f);
					AudioClip _4 = incoming;
					// not recovered: Unmanaged memory load: [A1D790]
					GunFX._0024kVGREa(_4, _2, 0f, _3, 5f, 60f);
					obj2 = 1;
				}
			}
			if (!((double)num2 < 1.0))
			{
				if ((bool)_1._0024vYLvtw)
				{
					if ((object)_1._0024vYLvtw == null)
					{
						goto IL_04ad;
					}
					GameObject obj7 = _1._0024vYLvtw.gameObject;
					UnityEngine.Object.Destroy(obj7);
				}
				// not recovered: Unmanaged memory load: [3CD5418]
				object obj8 = 0;
				object obj9 = obj8;
				// not recovered: Unmanaged memory load: [v436 @ X8_v33+98]
				object obj10 = 0;
				if ((bool)(UnityEngine.Object)obj10)
				{
					// not recovered: Unmanaged memory load: [3CD5410]
					object _5 = 0;
					WarNet._0024eQZcph((string)_5);
					object obj11 = obj8;
					// not recovered: Unmanaged memory load: [v589 @ X8_v42+98]
					object obj12 = 0;
					if (obj12 == null)
					{
						goto IL_04ad;
					}
					((Grenades)obj12)._0024vzitZb(_1._0024NhEsqW, (string)null, 1f, -1);
					WarNet._0024eQZcph(null);
				}
				goto IL_0479;
			}
			object obj14 = default;
			if (num2 < 0f || !((double)num2 > 1.0))
			{
				object obj13 = _1._0024NhEsqW - _1._0024qLWGcg;
				object obj15 = default;
				obj14 = obj13 * obj15;
			}
			Vector3 position = _1._0024qLWGcg + obj14;
			if ((bool)_1._0024vYLvtw)
			{
				if ((object)_1._0024vYLvtw == null)
				{
					goto IL_04ad;
				}
				_1._0024vYLvtw.position = position;
			}
			// not recovered: Unmanaged memory load: [3CD47E8]
			object obj16 = 0;
			object obj17 = obj16;
			// not recovered: Unmanaged memory load: [v463 @ X0_v14+DC]
			if ((nint)0 != 0)
			{
			}
			// not recovered: Unmanaged memory load: [_1 @ X1 (Artillery+$usrZCm)+14]
			obj18 = 0;
			// not recovered: Unmanaged memory load: [_1 @ X1 (Artillery+$usrZCm)+18]
			vector = (Vector3)0;
			Camera main = Camera.main;
			if (!main)
			{
				obj19 = 1;
				goto IL_0614;
			}
			if ((object)main != null)
			{
				Transform transform = main.transform;
				if ((object)transform != null)
				{
					Vector3 position2 = transform.position;
					// not recovered: Unmanaged memory load: [_1 @ X1 (Artillery+$usrZCm)+18]
					float num4 = _0024tVfZFE((Vector3)0, _1._0024NhEsqW);
					float num5 = num4 - 1.1133256E+09f;
					bool flag3 = num5 < 0f;
					object obj20 = !flag3;
					obj19 = obj20;
					goto IL_0614;
				}
			}
		}
		goto IL_04ad;
		IL_0479:
		float num6 = num2 - 1f;
		bool flag4 = num6 < 0f;
		return !flag4;
		IL_0614:
		object obj21 = _1._0024qLWGcg - _1._0024NhEsqW;
		object obj22 = obj18;
		// not recovered: Unmanaged memory load: [_1 @ X1 (Artillery+$usrZCm)+20]
		object obj23 = obj22 - 0;
		Vector3 vector2 = vector;
		// not recovered: Unmanaged memory load: [_1 @ X1 (Artillery+$usrZCm)+24]
		object obj24 = vector2 - 0;
		object obj25 = obj21 * obj21;
		object obj26 = obj23 * obj23;
		object obj27 = obj24 * obj24;
		object obj28 = obj25 + obj26;
		Vector3 vector3 = (Vector3)(obj27 + obj28);
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		float num7 = (float)vector3 + 194f;
		float num8 = _1._0024HwjBVt - num7;
		bool flag5 = num8 < 0f;
		bool flag6 = num8 == 0f;
		object obj29 = _1._0024HwjBVt ^ num7;
		object obj30 = _1._0024HwjBVt ^ num8;
		object obj31 = obj29 & obj30;
		bool flag7 = (nint)obj31 < 0;
		bool flag8 = flag5 == flag7;
		object obj32 = !flag6;
		object obj33 = flag8 & obj32;
		object obj34 = ~obj33;
		float num9 = (_1._0024HwjBVt = ((obj34 != null) ? num7 : _1._0024HwjBVt));
		float num10 = num9;
		// not recovered: Unmanaged memory load: [_1 @ X1 (Artillery+$usrZCm)+20]
		if (num10 < 0f)
		{
			object obj35 = _1._0024qLWGcg - _1._0024NhEsqW;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			Vector3 vector4 = obj35 / _1._0024NhEsqW;
			object obj40 = default;
			bool flag12;
			do
			{
				object obj36 = obj19 & 1;
				bool flag9 = obj36 == null;
				object obj37 = !flag9;
				if (obj37 == null)
				{
					vector = _1._0024qLWGcg;
					// not recovered: Unmanaged memory load: [_1 @ X1 (Artillery+$usrZCm)+18]
					obj18 = 0;
					bool flag10 = obj2 == null;
					object obj38 = !flag10;
					if (obj38 == null)
					{
						obj2 = 1;
					}
					object obj39 = vector4 * obj40;
					vector3 = vector - obj39;
					GunFX._0024ygNrby(vector3, vector4);
					num9 = _1._0024HwjBVt;
					bool flag11 = false;
				}
				float num11 = num9;
				// not recovered: Unmanaged memory load: [A1DCE0]
				num9 = num11 + 0f;
				float num12 = num9;
				// not recovered: Unmanaged memory load: [_1 @ X1 (Artillery+$usrZCm)+20]
				flag12 = num12 < 0f;
				_1._0024HwjBVt = num9;
			}
			while (flag12);
		}
		goto IL_0479;
		IL_04ad:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000A89")]
	[Address(RVA = "0x195080C", Offset = "0x194C80C", Length = "0x1C8")]
	private unsafe void _0024hyCpkj()
	{
		bool flag = _0024VQBqbi == null;
		object obj2 = default;
		object obj = obj2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		object obj6 = default;
		NullReferenceException ex3 = default;
		nint num = default;
		NullReferenceException ex4;
		if (!flag)
		{
			List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024VQBqbi).GetEnumerator();
			object obj3 = 0;
			List<System.__Canon>.Enumerator enumerator3 = default;
			List<System.__Canon>.Enumerator enumerator4;
			while (enumerator.MoveNext())
			{
				if (obj2 != null)
				{
					bool flag2 = obj3 == null;
					object obj4 = !flag2;
					if (obj4 == null)
					{
						obj3 = 1;
					}
					// not recovered: Unmanaged memory load: [v84 @ stack_-58+30]
					if (!(UnityEngine.Object)0)
					{
						continue;
					}
					// not recovered: Unmanaged memory load: [v84 @ stack_-58+30]
					bool flag3 = (nint)0 == 0;
					num = unchecked((nint)null);
					if (!flag3)
					{
						// not recovered: Unmanaged memory load: [v84 @ stack_-58+30]
						GameObject obj5 = ((Component)0).gameObject;
						UnityEngine.Object.Destroy(obj5);
						continue;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
					num = unchecked((nint)null);
				}
				NullReferenceException ex2 = new NullReferenceException();
				obj = 0;
				enumerator = enumerator3;
				obj6 = 0;
				enumerator4 = enumerator3;
				ex3 = (NullReferenceException)(&enumerator);
				goto IL_0225;
			}
			// not recovered: Method not found @277284C
			obj = 0;
			enumerator = enumerator3;
			obj6 = 0;
			enumerator4 = enumerator3;
			num = unchecked((nint)null);
			ex3 = (NullReferenceException)(&enumerator);
			ex4 = (NullReferenceException)(&enumerator);
			goto IL_0116;
		}
		goto IL_0225;
		IL_0116:
		bool flag4 = obj == null;
		object obj7 = !flag4;
		if (obj7 == null)
		{
			List<_0024usrZCm> list = _0024VQBqbi;
			if (_0024VQBqbi != null)
			{
				int version = list._version + 1;
				list._size = 0;
				list._version = version;
				if (list._size >= 1)
				{
					Array.Clear(list._items, 0, list._size);
				}
				return;
			}
			goto IL_0225;
		}
		goto IL_0233;
		IL_03c4:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0233:
		// not recovered: Method not found @186C100
		object obj8;
		OutOfMemoryException ex5;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj8 = obj6;
		}
		else
		{
			bool flag5 = num != 1;
			OutOfMemoryException ex6 = default;
			ex5 = ex6;
			if (flag5)
			{
				goto IL_03c4;
			}
			// not recovered: Method not found @3AE3D70
			object obj9 = default;
			obj8 = obj9;
			// not recovered: Method not found @3AE3D80
			obj6 = obj9;
		}
		// not recovered: Method not found @277284C
		bool flag6 = obj8 == null;
		num = unchecked((nint)null);
		ex4 = ex3;
		if (flag6)
		{
			goto IL_0116;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex5 = ex7;
		goto IL_03c4;
		IL_0225:
		ex4 = new NullReferenceException();
		goto IL_0233;
	}

	[Token(Token = "0x6000A8A")]
	[Address(RVA = "0x1952508", Offset = "0x194E508", Length = "0x5C")]
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = (Color)1.0;
		Transform transform = base.transform;
		Vector3 position = transform.position;
		Gizmos.DrawWireCube((Vector3)1.0, area);
	}

	[Token(Token = "0x6000A8B")]
	[Address(RVA = "0x1952564", Offset = "0x194E564", Length = "0x154")]
	public Artillery()
	{
		// not recovered: Unmanaged memory load: [3CD5478]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5488]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [A1C4B8]
		map = 0;
		// not recovered: Unmanaged memory load: [A1D568]
		clearRadius = 0f;
		// not recovered: Unmanaged memory load: [A1D5F8]
		wait = (Vector2)0;
		_ = 1125515264;
		fallTime = 1.5f;
		// not recovered: Unmanaged memory load: [A1D4A8]
		barrageChance = 0f;
		shellScale = 2.4f;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj4 = this + 112;
		obj4 = list;
		// not recovered: Method not found @1833880
		List<Vector3> list2 = new List<Vector3>();
		object obj5 = this + 120;
		obj5 = list2;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj6 = this + 128;
		object obj7 = default;
		obj6 = obj7;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
