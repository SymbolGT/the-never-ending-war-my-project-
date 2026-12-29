using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x200020B")]
public class TownPing : MonoBehaviour
{
	[Token(Token = "0x40015B1")]
	[FieldOffset(Offset = "0x20")]
	public Material glow;

	[Token(Token = "0x40015B2")]
	[FieldOffset(Offset = "0x28")]
	public float every;

	[Token(Token = "0x40015B3")]
	[FieldOffset(Offset = "0x2C")]
	public float lasts;

	[Token(Token = "0x40015B4")]
	[FieldOffset(Offset = "0x30")]
	public int flashes;

	[Token(Token = "0x40015B5")]
	[FieldOffset(Offset = "0x34")]
	public Color color;

	[Token(Token = "0x40015B6")]
	[FieldOffset(Offset = "0x48")]
	public AudioClip beep;

	[Range(0f, 1f)]
	[Token(Token = "0x40015B7")]
	[FieldOffset(Offset = "0x50")]
	public float beepVolume;

	[Token(Token = "0x40015B8")]
	private const string _0024bfYimS = "Ping";

	[Token(Token = "0x40015B9")]
	[FieldOffset(Offset = "0x58")]
	private readonly List<GameObject> _0024fduHHB;

	[Token(Token = "0x40015BA")]
	[FieldOffset(Offset = "0x60")]
	private Material _0024pwaFyX;

	[Token(Token = "0x40015BB")]
	[FieldOffset(Offset = "0x68")]
	private int _0024pbAmlB;

	[Token(Token = "0x40015BC")]
	[FieldOffset(Offset = "0x6C")]
	private float _0024pSQPsv;

	[Token(Token = "0x40015BD")]
	[FieldOffset(Offset = "0x70")]
	private AudioSource _0024NWdPmK;

	[Token(Token = "0x6001122")]
	[Address(RVA = "0x1A1EE44", Offset = "0x1A1AE44", Length = "0xA8")]
	private void Start()
	{
		GameObject gameObject = base.gameObject;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj = 0;
		// not recovered: Method not found @1E8AC94
		object obj2 = this + 112;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		((AudioSource)obj2).playOnAwake = false;
		((AudioSource)obj2).spatialBlend = 0f;
		((AudioSource)obj2).bypassReverbZones = true;
	}

	[Token(Token = "0x6001123")]
	[Address(RVA = "0x1A1EEEC", Offset = "0x1A1AEEC", Length = "0x2A4")]
	private void Update()
	{
		// not recovered: Unmanaged memory load: [3CD6238]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v59 @ X8_v7+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4900]
		object obj4 = 0;
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [v74 @ X8_v10+98]
		object obj6 = 0;
		Material material;
		Color color;
		if ((bool)(UnityEngine.Object)obj6)
		{
			object obj7 = obj4;
			// not recovered: Unmanaged memory load: [v97 @ X8_v16+98]
			object obj8 = 0;
			float num = ((MapVote)obj8)._0024WGppCI;
			if (Traitors._0024RNniif && !(num < 0f))
			{
				Traitors.Role role = ((Traitors)obj3)._0024RDPaOs;
				object obj9 = role & (Traitors.Role)0xFF;
				if ((nint)obj9 == 2)
				{
					// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
					if (_0024pbAmlB >= 1 && !(num < 1f) && num < (float)_0024pbAmlB)
					{
						_0024UJkoAc((Traitors)obj3);
					}
					List<GameObject> list = _0024fduHHB;
					_0024pbAmlB = (int)num;
					if (list._size == 0)
					{
						return;
					}
					float time = Time.time;
					float num2 = time - _0024pSQPsv;
					if (num2 > lasts)
					{
						goto IL_035b;
					}
					float num3 = num2 * (float)flashes;
					float num4 = num3 / lasts;
					// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
					float num5 = num4 - lasts;
					if (num5 < 0f)
					{
						material = _0024pwaFyX;
						color = this.color;
					}
					else
					{
						Material material2;
						Color color2;
						if ((double)num5 > 1.0)
						{
							material2 = _0024pwaFyX;
							color2 = this.color;
						}
						else
						{
							material2 = _0024pwaFyX;
							// not recovered: Unmanaged memory load: [A1D90C]
							bool flag = num5 < 0f;
							color2 = this.color;
							color = this.color;
							material = _0024pwaFyX;
							if (flag)
							{
								goto IL_02f9;
							}
						}
						color = color2;
						material = material2;
					}
					goto IL_02f9;
				}
			}
		}
		else
		{
			bool flag2 = Traitors._0024RNniif;
		}
		_0024pbAmlB = 0;
		goto IL_035b;
		IL_02f9:
		material.color = color;
		return;
		IL_035b:
		_0024VjcOwg();
	}

	[Token(Token = "0x6001124")]
	[Address(RVA = "0x1A1F384", Offset = "0x1A1B384", Length = "0x6C8")]
	private unsafe void _0024UJkoAc(Traitors _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		_0024VjcOwg();
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v95 @ X0_v7+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v97 @ X8_v7+DC]
		object obj6 = 0;
		UnityEngine.Object obj7 = (UnityEngine.Object)obj5;
		if (!(UnityEngine.Object)obj5 || !glow)
		{
			return;
		}
		Renderer renderer = (Renderer)(this + 96);
		bool flag = renderer;
		bool flag2 = !flag;
		object obj8 = !flag2;
		Material material = null;
		Material material4;
		nint num = default;
		Material material2 = default;
		if (obj8 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4810]
			object obj9 = 0;
			material2 = glow;
			Material material3 = (_0024pwaFyX = new Material(glow));
			// not recovered: Method not found @1833880
			material4 = material3;
			num = unchecked((nint)null);
			material = material3;
		}
		float time = Time.time;
		_0024pSQPsv = time;
		bool flag3 = obj5 == null;
		object obj10 = 0;
		string text = (string)(object)material;
		bool flag6 = default;
		object obj14 = default;
		if (!flag3)
		{
			// not recovered: Unmanaged memory load: [v100 @ X21_v3 (UnityEngine.Object)+50]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v100 @ X21_v3 (UnityEngine.Object)+50]
			bool flag4 = (nint)0 == 0;
			obj10 = 0;
			text = (string)(object)material;
			if (!flag4)
			{
				object obj12 = obj11;
				// not recovered: Unmanaged memory load: [3CD5130]
				obj6 = 0;
				// not recovered: Unmanaged memory load: [v409 @ X8_v35+126]
				obj5 = 0;
				// not recovered: Unmanaged memory load: [v409 @ X8_v35+126]
				if ((nint)0 == 0)
				{
					goto IL_0281;
				}
				// not recovered: Unmanaged memory load: [v409 @ X8_v35+90]
				object obj13 = (nint)0 + (nint)8;
				bool flag5 = flag6;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v570 @ X10_v53-8]
					obj14 = 0;
					// not recovered: Unmanaged memory load: [v570 @ X10_v53-8]
					object obj15 = 0 - obj6;
					// not recovered: Unmanaged memory load: [v570 @ X10_v53-8]
					if (0 == (nint)obj6)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v409 @ X8_v35+126]
					obj5 = -1;
					obj15 = obj5 - 1;
					bool flag7 = obj15 == null;
					obj6 = obj13 + 16;
					flag6 = (nint)obj5 != 1;
					flag5 = flag6;
					obj13 = obj6;
					if (flag6)
					{
						continue;
					}
					goto IL_0281;
				}
				obj5 = obj13;
				object obj16 = obj12 + obj13;
				object obj17 = obj16 + 304;
				flag6 = flag5;
				obj6 = obj13;
				goto IL_12be;
			}
		}
		goto IL_1136;
		IL_1193:
		NullReferenceException ex = new NullReferenceException();
		goto IL_11a1;
		IL_11a1:
		NullReferenceException ex2 = new NullReferenceException();
		System.__Canon _Canon;
		object obj18 = default;
		OutOfMemoryException ex3 = default;
		if ((nint)_Canon == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj18 = 1;
		}
		else
		{
			if ((nint)_Canon != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj19 = default;
			ex3 = (OutOfMemoryException)obj19;
		}
		object obj20 = 0;
		goto IL_1565;
		IL_14d7:
		bool flag8 = ex3 == null;
		object obj21 = !flag8;
		if (obj21 != null)
		{
			goto IL_1168;
		}
		bool flag9 = obj18 == null;
		object obj22 = !flag9;
		OutOfMemoryException ex4 = ex3;
		if (obj22 == null)
		{
			if ((nint)obj20 != 10)
			{
				bool flag10 = obj20 == null;
				object obj23 = !flag10;
				if (obj23 != null)
				{
					return;
				}
			}
			List<GameObject> list = _0024fduHHB;
			bool flag11 = _0024fduHHB == null;
			text = (string)(object)_Canon;
			if (!flag11)
			{
				if (list._size == 0)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [A1DDC8]
				GunHands._0024HuNPDX(0, 0.25f, 0f);
				// not recovered: Unmanaged memory load: [A1DDC8]
				GunHands._0024HuNPDX(1, 0.25f, 0f);
				if (!beep)
				{
					return;
				}
				bool flag12 = (object)_0024NWdPmK == null;
				time = 0.25f;
				text = null;
				if (!flag12)
				{
					_0024NWdPmK.PlayOneShot(beep, beepVolume);
					return;
				}
			}
			goto IL_1136;
		}
		goto IL_1176;
		IL_1185:
		IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
		goto IL_1193;
		IL_1523:
		// not recovered: Unmanaged memory load: [v1108 @ X0_v29+8]
		_Canon = (System.__Canon)0;
		// not recovered: Indirect call: [v1108 @ X0_v29] (should have been resolved before IL gen)
		goto IL_14d7;
		IL_1168:
		ex4 = new OutOfMemoryException();
		goto IL_1176;
		IL_0ef6:
		// not recovered: Method not found @186D9C8
		num = unchecked((nint)null);
		goto IL_1523;
		IL_1136:
		NullReferenceException ex6 = new NullReferenceException();
		_Canon = (System.__Canon)(object)text;
		goto IL_114c;
		IL_0e0b:
		throw new NullReferenceException();
		IL_1176:
		// not recovered: Method not found @186C100
		goto IL_1185;
		IL_0281:
		// not recovered: Method not found @186D9C8
		num = unchecked((nint)null);
		goto IL_12be;
		IL_12be:
		// not recovered: Unmanaged memory load: [v642 @ X0_v63+8]
		text = (string)0;
		// not recovered: Indirect call: [v642 @ X0_v63] (should have been resolved before IL gen)
		object obj24 = default;
		if (obj24 == null)
		{
			goto IL_0e0b;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		material4 = (Material)0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj25 = 0;
		// not recovered: Unmanaged memory load: [3CD7858]
		object obj26 = 0;
		// not recovered: Unmanaged memory load: [3CD5610]
		object obj27 = 0;
		// not recovered: Unmanaged memory load: [3CD6A08]
		object obj28 = 0;
		object obj29 = obj14;
		object obj31 = default;
		object obj30 = obj31;
		object obj32 = obj6;
		nint num2 = num;
		Material material5 = material2;
		object obj33 = obj24;
		Renderer renderer2 = renderer;
		UnityEngine.Object obj38 = default;
		object obj39 = default;
		object obj43 = default;
		UnityEngine.Object obj48 = default;
		object obj59 = default;
		while (true)
		{
			object obj34 = obj33;
			// not recovered: Unmanaged memory load: [v804 @ X8_v42+126]
			obj5 = 0;
			// not recovered: Unmanaged memory load: [v804 @ X8_v42+126]
			if ((nint)0 == 0)
			{
				goto IL_03f5;
			}
			// not recovered: Unmanaged memory load: [v804 @ X8_v42+90]
			object obj35 = (nint)0 + (nint)8;
			bool flag13 = flag6;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v989 @ X10_v48-8]
				obj29 = 0;
				// not recovered: Unmanaged memory load: [v989 @ X10_v48-8]
				object obj15 = 0 - material4;
				// not recovered: Unmanaged memory load: [v989 @ X10_v48-8]
				if (0 == (nint)material4)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v804 @ X8_v42+126]
				obj5 = -1;
				obj15 = obj5 - 1;
				bool flag7 = obj15 == null;
				obj32 = obj35 + 16;
				flag6 = (nint)obj5 != 1;
				flag13 = flag6;
				obj35 = obj32;
				if (flag6)
				{
					continue;
				}
				goto IL_03f5;
			}
			obj5 = obj35;
			object obj36 = obj34 + obj35;
			object obj37 = obj36 + 304;
			flag6 = flag13;
			obj32 = obj35;
			num = num2;
			goto IL_1345;
			IL_053e:
			// not recovered: Method not found @186D9C8
			num = unchecked((nint)null);
			goto IL_13fa;
			IL_13fa:
			// not recovered: Indirect call: [v1234 @ X0_v84] (should have been resolved before IL gen)
			bool flag14 = obj38;
			bool flag15 = !flag14;
			text = null;
			if (!flag15)
			{
				bool flag16 = (object)obj38 == null;
				text = null;
				if (flag16)
				{
					goto IL_10d2;
				}
				// not recovered: Unmanaged memory load: [v1238 @ X0_v86 (UnityEngine.Object)+B8]
				bool flag17 = (nint)0 == 0;
				text = null;
				if (!flag17)
				{
					// not recovered: Unmanaged memory load: [v1238 @ X0_v86 (UnityEngine.Object)+60]
					bool flag18 = (UnityEngine.Object)0;
					bool flag19 = !flag18;
					text = null;
					if (!flag19)
					{
						// not recovered: Unmanaged memory load: [v1238 @ X0_v86 (UnityEngine.Object)+60]
						bool flag20 = (nint)0 == 0;
						text = null;
						if (flag20)
						{
							goto IL_10fc;
						}
						// not recovered: Unmanaged memory load: [v1238 @ X0_v86 (UnityEngine.Object)+60]
						GameObject gameObject = ((Component)0).gameObject;
						bool flag21 = (object)gameObject == null;
						text = null;
						if (flag21)
						{
							goto IL_110a;
						}
						bool activeSelf = gameObject.activeSelf;
						bool flag22 = !activeSelf;
						text = null;
						if (!flag22)
						{
							bool flag23 = (object)_1 == null;
							obj39 = (object)(&obj10);
							obj10 = obj24;
							ex3 = null;
							obj18 = 0;
							obj14 = obj29;
							obj31 = obj30;
							obj6 = obj32;
							material2 = material5;
							_Canon = null;
							if (flag23)
							{
								goto IL_114c;
							}
							// not recovered: Unmanaged memory load: [v1238 @ X0_v86 (UnityEngine.Object)+20]
							text = (string)0;
							// not recovered: Unmanaged memory load: [v1238 @ X0_v86 (UnityEngine.Object)+20]
							Traitors._0024vUpSgj obj40 = _1._0024BDThnj((string)0);
							if (obj40 != null)
							{
								bool flag24 = (byte)(~(obj40._0024AYlJEB ? 1u : 0u)) != 0;
								object obj41 = !flag24;
								if (obj41 == null)
								{
									object obj42 = (int)obj40._0024ERgGZO & 0xFFFFFFFDL;
									object obj15 = obj42 - 1;
									bool flag7 = obj15 == null;
									flag6 = (nint)obj42 != 1;
									if (!flag6)
									{
										// not recovered: Unmanaged memory load: [v1238 @ X0_v86 (UnityEngine.Object)+60]
										bool flag25 = (nint)0 == 0;
										obj39 = (object)(&obj10);
										obj10 = obj24;
										ex3 = null;
										obj18 = 0;
										obj14 = obj29;
										obj31 = obj30;
										obj6 = obj32;
										material2 = material5;
										// not recovered: Unmanaged memory load: [v1238 @ X0_v86 (UnityEngine.Object)+20]
										_Canon = (System.__Canon)0;
										if (flag25)
										{
											goto IL_1193;
										}
										_Canon = (System.__Canon)obj26;
										// not recovered: Method not found @1E46204
										bool flag26 = obj43 == null;
										obj39 = (object)(&obj10);
										obj10 = obj24;
										ex3 = null;
										obj18 = 0;
										obj14 = obj29;
										obj31 = obj30;
										obj6 = obj32;
										material2 = material5;
										if (flag26)
										{
											goto IL_11a1;
										}
										// not recovered: Unmanaged memory load: [v974 @ X0_v97+18]
										object obj44 = 0;
										// not recovered: Unmanaged memory load: [v974 @ X0_v97+18]
										obj15 = -1;
										flag7 = obj15 == null;
										// not recovered: Unmanaged memory load: [v974 @ X0_v97+18]
										flag6 = (nint)0 < (nint)1;
										text = (string)obj26;
										if (!flag6)
										{
											obj14 = obj29;
											obj31 = 0;
											object obj45 = obj5;
											obj6 = obj32;
											nint num3 = num;
											material2 = material5;
											Renderer renderer3 = renderer2;
											while (true)
											{
												bool flag27 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj31) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj44);
												object obj46 = !flag27;
												obj29 = obj14;
												obj30 = obj31;
												obj5 = obj45;
												obj32 = obj6;
												num = num3;
												material5 = material2;
												text = (string)(object)_Canon;
												renderer2 = renderer3;
												if (obj46 != null)
												{
													break;
												}
												object obj47 = obj43 + obj31;
												// not recovered: Unmanaged memory load: [v551 @ X8_v60+20]
												renderer2 = (Renderer)0;
												// not recovered: Unmanaged memory load: [v551 @ X8_v60+20]
												bool flag28 = (nint)0 == 0;
												obj29 = obj14;
												obj30 = obj31;
												obj5 = obj45;
												obj32 = obj6;
												num = num3;
												material5 = material2;
												text = (string)(object)_Canon;
												if (!flag28)
												{
													// not recovered: Unmanaged memory load: [v551 @ X8_v60+20]
													bool flag29 = ((Renderer)0).enabled;
													bool flag30 = !flag29;
													text = null;
													if (!flag30)
													{
														// not recovered: Unmanaged memory load: [v551 @ X8_v60+20]
														Mesh sharedMesh = ((SkinnedMeshRenderer)0).sharedMesh;
														bool flag31 = sharedMesh;
														bool flag32 = !flag31;
														text = null;
														if (!flag32)
														{
															// not recovered: Method not found @1E45870
															bool flag33 = obj48;
															bool flag34 = !flag33;
															object obj49 = !flag34;
															text = null;
															if (obj49 == null)
															{
																material2 = (Material)(object)_0024fduHHB;
																// not recovered: Unmanaged memory load: [v551 @ X8_v60+20]
																GameObject gameObject2 = _0024EeLiDX((SkinnedMeshRenderer)0);
																bool flag35 = _0024fduHHB == null;
																obj39 = (object)(&obj10);
																obj10 = obj24;
																ex3 = null;
																obj18 = 0;
																obj5 = obj45;
																num = num3;
																_Canon = (System.__Canon)(object)gameObject2;
																if (!flag35)
																{
																	IntPtr cachedPtr = ((UnityEngine.Object)material2).m_CachedPtr;
																	obj5 = obj28;
																	// not recovered: Unmanaged memory load: [v1322 @ X23_v22 (UnityEngine.Material)+1C]
																	obj6 = (nint)0 + (nint)1;
																	bool flag36 = ((UnityEngine.Object)material2).m_CachedPtr == (IntPtr)0;
																	obj39 = (object)(&obj10);
																	obj10 = obj24;
																	ex3 = null;
																	obj18 = 0;
																	num = num3;
																	_Canon = (System.__Canon)(object)gameObject2;
																	if (!flag36)
																	{
																		// not recovered: Unmanaged memory load: [v1322 @ X23_v22 (UnityEngine.Material)+18]
																		obj6 = 0;
																		// not recovered: Unmanaged memory load: [v552 @ X8_v63 (System.IntPtr)+18]
																		obj14 = 0;
																		// not recovered: Unmanaged memory load: [v1322 @ X23_v22 (UnityEngine.Material)+18]
																		nint num4 = 0;
																		// not recovered: Unmanaged memory load: [v552 @ X8_v63 (System.IntPtr)+18]
																		bool flag37 = num4 < 0;
																		object obj50 = !flag37;
																		if (obj50 == null)
																		{
																			// not recovered: Unmanaged memory load: [v1322 @ X23_v22 (UnityEngine.Material)+18]
																			object obj51 = (nint)0 + (nint)1;
																			// not recovered: Unmanaged memory load: [v552 @ X8_v63 (System.IntPtr)+18]
																			obj5 = 0;
																			// not recovered: Unmanaged memory load: [v1322 @ X23_v22 (UnityEngine.Material)+18]
																			nint num5 = 0;
																			// not recovered: Unmanaged memory load: [v552 @ X8_v63 (System.IntPtr)+18]
																			bool flag38 = num5 < 0;
																			object obj52 = !flag38;
																			obj39 = (object)(&obj10);
																			obj10 = obj24;
																			ex3 = null;
																			obj18 = 0;
																			num = num3;
																			_Canon = (System.__Canon)(object)gameObject2;
																			if (obj52 != null)
																			{
																				goto IL_1185;
																			}
																			IntPtr cachedPtr2 = ((UnityEngine.Object)material2).m_CachedPtr;
																			// not recovered: Unmanaged memory load: [v1322 @ X23_v22 (UnityEngine.Material)+18]
																			object obj53 = (nint)cachedPtr2 + 0;
																			object obj54 = obj53 + 32;
																			obj54 = gameObject2;
																			// not recovered: Method not found @1833880
																			// not recovered: Unmanaged memory load: [v552 @ X8_v63 (System.IntPtr)+18]
																			obj45 = 0;
																			text = (string)(object)gameObject2;
																		}
																		else
																		{
																			// not recovered: Unmanaged memory load: [v382 @ X9_v26+38]
																			object obj55 = 0;
																			// not recovered: Unmanaged memory load: [v1398 @ X8_v64+58]
																			num3 = 0;
																			((List<System.__Canon>)(object)_0024fduHHB).AddWithResize((System.__Canon)(object)gameObject2);
																			obj45 = obj28;
																			text = (string)(object)gameObject2;
																		}
																		goto IL_0d06;
																	}
																}
																goto IL_115a;
															}
														}
													}
													goto IL_0d06;
												}
												goto IL_10e0;
												IL_0d06:
												// not recovered: Unmanaged memory load: [v974 @ X0_v97+18]
												obj44 = 0;
												obj30 = obj31 + 1;
												object obj56 = obj30;
												// not recovered: Unmanaged memory load: [v974 @ X0_v97+18]
												obj15 = obj56 - 0;
												flag7 = obj15 == null;
												object obj57 = obj30;
												// not recovered: Unmanaged memory load: [v974 @ X0_v97+18]
												flag6 = (nint)obj57 < 0;
												obj29 = obj14;
												obj5 = obj45;
												obj32 = obj6;
												num = num3;
												material5 = material2;
												obj31 = obj30;
												_Canon = (System.__Canon)(object)text;
												renderer3 = renderer2;
												if (flag6)
												{
													continue;
												}
												goto IL_0db3;
											}
											goto IL_10ee;
										}
									}
								}
							}
						}
					}
				}
			}
			goto IL_0db3;
			IL_110a:
			NullReferenceException ex7 = new NullReferenceException();
			obj39 = (object)(&obj10);
			ex3 = null;
			obj18 = 0;
			obj6 = obj32;
			goto IL_1136;
			IL_03f5:
			// not recovered: Method not found @186D9C8
			num = unchecked((nint)null);
			goto IL_1345;
			IL_1345:
			// not recovered: Unmanaged memory load: [v1028 @ X0_v70+8]
			text = (string)0;
			// not recovered: Indirect call: [v1028 @ X0_v70] (should have been resolved before IL gen)
			object obj58 = obj59 & 1;
			bool flag39 = obj58 == null;
			obj14 = obj29;
			obj31 = obj30;
			obj6 = obj32;
			material2 = material5;
			if (flag39)
			{
				break;
			}
			if (obj24 != null)
			{
				object obj60 = obj24;
				// not recovered: Unmanaged memory load: [v1099 @ X8_v50+126]
				obj5 = 0;
				// not recovered: Unmanaged memory load: [v1099 @ X8_v50+126]
				if ((nint)0 == 0)
				{
					goto IL_053e;
				}
				// not recovered: Unmanaged memory load: [v1099 @ X8_v50+90]
				object obj61 = (nint)0 + (nint)8;
				bool flag40 = flag6;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v1188 @ X10_v43-8]
					obj29 = 0;
					// not recovered: Unmanaged memory load: [v1188 @ X10_v43-8]
					object obj15 = 0 - obj25;
					// not recovered: Unmanaged memory load: [v1188 @ X10_v43-8]
					if (0 == (nint)obj25)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v1099 @ X8_v50+126]
					obj5 = -1;
					obj15 = obj5 - 1;
					bool flag7 = obj15 == null;
					obj32 = obj61 + 16;
					flag6 = (nint)obj5 != 1;
					flag40 = flag6;
					obj61 = obj32;
					if (flag6)
					{
						continue;
					}
					goto IL_053e;
				}
				obj5 = obj61;
				object obj62 = obj60 + obj61;
				object obj63 = obj62 + 304;
				flag6 = flag40;
				obj32 = obj61;
				goto IL_13fa;
			}
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_10d2;
			IL_0db3:
			bool flag41 = obj24 == null;
			object obj64 = !flag41;
			obj14 = obj29;
			obj31 = obj30;
			obj6 = obj32;
			material2 = material5;
			num2 = num;
			obj33 = obj24;
			if (obj64 != null)
			{
				continue;
			}
			goto IL_0e0b;
			IL_10d2:
			NullReferenceException ex9 = new NullReferenceException();
			goto IL_10e0;
			IL_10e0:
			NullReferenceException ex10 = new NullReferenceException();
			goto IL_10ee;
			IL_10ee:
			IndexOutOfRangeException ex11 = new IndexOutOfRangeException();
			goto IL_10fc;
			IL_10fc:
			NullReferenceException ex12 = new NullReferenceException();
			goto IL_110a;
		}
		obj39 = (object)(&obj10);
		ex3 = null;
		obj18 = 0;
		_Canon = (System.__Canon)(object)text;
		obj20 = 10;
		goto IL_1565;
		IL_1565:
		object obj65 = obj39;
		if (obj39 == null)
		{
			goto IL_14d7;
		}
		object obj66 = obj65;
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj6 = 0;
		// not recovered: Unmanaged memory load: [v1000 @ X8_v20+126]
		obj5 = 0;
		// not recovered: Unmanaged memory load: [v1000 @ X8_v20+126]
		if ((nint)0 == 0)
		{
			goto IL_0ef6;
		}
		// not recovered: Unmanaged memory load: [v1000 @ X8_v20+90]
		object obj67 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v1085 @ X10_v11-8]
			if (0 == (nint)obj6)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v1000 @ X8_v20+126]
			obj5 = -1;
			obj6 = obj67 + 16;
			bool flag42 = (nint)obj5 != 1;
			obj67 = obj6;
			if (flag42)
			{
				continue;
			}
			goto IL_0ef6;
		}
		obj5 = obj67;
		object obj68 = obj66 + obj67;
		object obj69 = obj68 + 304;
		obj6 = obj67;
		goto IL_1523;
		IL_115a:
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_1168;
		IL_114c:
		NullReferenceException ex14 = new NullReferenceException();
		goto IL_115a;
	}

	[Token(Token = "0x6001125")]
	[Address(RVA = "0x1A1FA80", Offset = "0x1A1BA80", Length = "0x1BC")]
	private unsafe GameObject _0024EeLiDX(SkinnedMeshRenderer _1)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD79C8]
		object obj2 = 0;
		GameObject gameObject = new GameObject((string)obj2);
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)_1 != null)
			{
				Transform transform2 = _1.transform;
				if ((object)transform2 != null)
				{
					Transform parent = transform2.parent;
					if ((object)transform != null)
					{
						// not recovered: Unmanaged memory load: [3CD5820]
						object obj3 = 0;
						transform.SetParent(parent, worldPositionStays: false);
						// not recovered: Method not found @1E8AC94
						Mesh sharedMesh = _1.sharedMesh;
						SkinnedMeshRenderer skinnedMeshRenderer = default;
						if ((object)skinnedMeshRenderer != null)
						{
							skinnedMeshRenderer.sharedMesh = sharedMesh;
							Transform[] bones = _1.bones;
							skinnedMeshRenderer.bones = bones;
							Transform rootBone = _1.rootBone;
							skinnedMeshRenderer.rootBone = rootBone;
							Bounds localBounds = _1.localBounds;
							object obj4 = default;
							skinnedMeshRenderer.localBounds = (Bounds)(&obj4);
							skinnedMeshRenderer.sharedMaterial = _0024pwaFyX;
							skinnedMeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
							skinnedMeshRenderer.receiveShadows = false;
							skinnedMeshRenderer.allowOcclusionWhenDynamic = false;
							return gameObject;
						}
					}
				}
			}
		}
		return (GameObject)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001126")]
	[Address(RVA = "0x1A1F1C8", Offset = "0x1A1B1C8", Length = "0x1BC")]
	private unsafe void _0024VjcOwg()
	{
		List<System.__Canon> list = (List<System.__Canon>)(object)_0024fduHHB;
		if (_0024fduHHB == null)
		{
			goto IL_01b3;
		}
		if (list._size == 0)
		{
			return;
		}
		List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)_0024fduHHB).GetEnumerator();
		object obj = 0;
		List<System.__Canon>.Enumerator enumerator2 = default;
		UnityEngine.Object obj3 = default;
		while (enumerator2.MoveNext())
		{
			bool flag = obj == null;
			object obj2 = !flag;
			if (obj2 == null)
			{
				obj = 1;
			}
			if ((bool)obj3)
			{
				UnityEngine.Object.Destroy(obj3);
			}
		}
		// not recovered: Method not found @277284C
		object obj4 = 0;
		List<System.__Canon>.Enumerator enumerator3 = default;
		enumerator2 = enumerator3;
		obj3 = null;
		nint num = unchecked((nint)null);
		NullReferenceException ex = (NullReferenceException)(&enumerator2);
		NullReferenceException ex2 = (NullReferenceException)(&enumerator2);
		object obj5 = 5;
		goto IL_037e;
		IL_037e:
		bool flag2 = (object)obj3 == null;
		object obj6 = !flag2;
		if (obj6 == null)
		{
			if ((nint)obj5 != 5)
			{
				bool flag3 = obj5 == null;
				object obj7 = !flag3;
				if (obj7 != null)
				{
					return;
				}
			}
			List<GameObject> list2 = _0024fduHHB;
			if (_0024fduHHB != null)
			{
				int version = list2._version + 1;
				list2._size = 0;
				list2._version = version;
				if (list2._size >= 1)
				{
					Array.Clear(list2._items, 0, list2._size);
				}
				return;
			}
			goto IL_01b3;
		}
		goto IL_01c1;
		IL_01b3:
		ex2 = new NullReferenceException();
		goto IL_01c1;
		IL_01c1:
		// not recovered: Method not found @186C100
		object obj8;
		OutOfMemoryException ex3;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj3 = (UnityEngine.Object)1;
			obj8 = obj4;
		}
		else
		{
			bool flag4 = num != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag4)
			{
				goto IL_035b;
			}
			// not recovered: Method not found @3AE3D70
			object obj9 = default;
			obj8 = obj9;
			// not recovered: Method not found @3AE3D80
			obj4 = obj9;
		}
		// not recovered: Method not found @277284C
		bool flag5 = obj8 == null;
		object obj10 = !flag5;
		if (obj10 == null)
		{
			num = unchecked((nint)null);
			ex2 = ex;
			obj5 = 0;
			goto IL_037e;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex3 = ex5;
		goto IL_035b;
		IL_035b:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x6001127")]
	[Address(RVA = "0x1A1FC3C", Offset = "0x1A1BC3C", Length = "0x124")]
	public static void _0024tzKinL(GorillaBodyRig _1)
	{
		if ((object)_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD5618]
			object obj = 0;
			// not recovered: Method not found @1E46280
			object obj2 = default;
			if (obj2 != null)
			{
				// not recovered: Unmanaged memory load: [v52 @ X0_v7+18]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v52 @ X0_v7+18]
				if ((nint)0 < (nint)1)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CD79C8]
				object obj4 = 0;
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
					object obj7 = !flag;
					if (obj7 != null)
					{
						break;
					}
					object obj8 = obj2 + obj5;
					// not recovered: Unmanaged memory load: [v98 @ X8_v10+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v98 @ X8_v10+20]
						string text = ((UnityEngine.Object)0).name;
						if (text == (string)obj4)
						{
							// not recovered: Unmanaged memory load: [v98 @ X8_v10+20]
							GameObject obj9 = ((Component)0).gameObject;
							bool flag2 = obj6 == null;
							object obj10 = !flag2;
							if (obj10 == null)
							{
								obj6 = 1;
							}
							UnityEngine.Object.DestroyImmediate(obj9);
						}
						// not recovered: Unmanaged memory load: [v52 @ X0_v7+18]
						obj3 = 0;
						obj5++;
						object obj11 = obj5;
						// not recovered: Unmanaged memory load: [v52 @ X0_v7+18]
						if ((nint)obj11 >= 0)
						{
							return;
						}
						continue;
					}
					goto IL_01a5;
				}
				goto IL_01b3;
			}
		}
		goto IL_01a5;
		IL_01b3:
		throw new IndexOutOfRangeException();
		IL_01a5:
		NullReferenceException ex = new NullReferenceException();
		goto IL_01b3;
	}

	[Token(Token = "0x6001128")]
	[Address(RVA = "0x1A1FD60", Offset = "0x1A1BD60", Length = "0xB4")]
	public TownPing()
	{
		// not recovered: Unmanaged memory load: [3CD6AB0]
		object obj = 0;
		flashes = 5;
		// not recovered: Unmanaged memory load: [A1C5E8]
		every = 0f;
		// not recovered: Unmanaged memory load: [A1EB10]
		color = (Color)0;
		beepVolume = 0.35f;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj2 = this + 88;
		obj2 = list;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
