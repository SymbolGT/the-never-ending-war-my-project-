using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000195")]
public class Grenades : MonoBehaviour
{
	[Token(Token = "0x2000196")]
	private class _0024lWtfSR
	{
		[Token(Token = "0x4001017")]
		[FieldOffset(Offset = "0x10")]
		public Grenade _0024XqtKHJ;

		[Token(Token = "0x4001018")]
		[FieldOffset(Offset = "0x18")]
		public float _0024rEnTFh;

		[Token(Token = "0x4001019")]
		[FieldOffset(Offset = "0x1C")]
		public bool _0024mglqKL;

		[Token(Token = "0x6000CEE")]
		[Address(RVA = "0x19AE270", Offset = "0x19AA270", Length = "0x8")]
		public _0024lWtfSR()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000FEC")]
	private static Grenades _0024BaXUJC;

	[Token(Token = "0x4000FED")]
	public const byte _0024XgFnJz = 17;

	[Token(Token = "0x4000FEE")]
	public const byte _0024PDQUiV = 18;

	[Token(Token = "0x4000FEF")]
	public const byte _0024UTzBHu = 39;

	[Token(Token = "0x4000FF0")]
	[FieldOffset(Offset = "0x20")]
	public Grenade grenadePrefab;

	[Token(Token = "0x4000FF1")]
	[FieldOffset(Offset = "0x28")]
	public GameObject explosionPrefab;

	[Token(Token = "0x4000FF2")]
	[FieldOffset(Offset = "0x30")]
	public GameObject scorchPrefab;

	[Token(Token = "0x4000FF3")]
	[FieldOffset(Offset = "0x38")]
	public int maxScorches;

	[Token(Token = "0x4000FF4")]
	[FieldOffset(Offset = "0x40")]
	public AudioClip explosionClip;

	[Token(Token = "0x4000FF5")]
	[FieldOffset(Offset = "0x48")]
	public int perLife;

	[Token(Token = "0x4000FF6")]
	[FieldOffset(Offset = "0x4C")]
	public float fuse;

	[Token(Token = "0x4000FF7")]
	[FieldOffset(Offset = "0x50")]
	public float radius;

	[Token(Token = "0x4000FF8")]
	[FieldOffset(Offset = "0x54")]
	public float damage;

	[Token(Token = "0x4000FF9")]
	[FieldOffset(Offset = "0x58")]
	public float throwBoost;

	[Token(Token = "0x4000FFA")]
	[FieldOffset(Offset = "0x5C")]
	public float maxThrow;

	[Token(Token = "0x4000FFB")]
	[FieldOffset(Offset = "0x60")]
	public float explosionVolume;

	[Token(Token = "0x4000FFC")]
	[FieldOffset(Offset = "0x64")]
	public float flashRange;

	[Token(Token = "0x4000FFD")]
	[FieldOffset(Offset = "0x68")]
	public float flashIntensity;

	[Token(Token = "0x4000FFE")]
	[FieldOffset(Offset = "0x6C")]
	public float fireRoom;

	[Token(Token = "0x4000FFF")]
	[FieldOffset(Offset = "0x70")]
	private int _0024SXcpBQ;

	[Token(Token = "0x4001000")]
	[FieldOffset(Offset = "0x78")]
	private readonly Dictionary<string, _0024lWtfSR> _0024tRPqjr;

	[Token(Token = "0x4001001")]
	[FieldOffset(Offset = "0x80")]
	private readonly List<Grenade> _0024SiGtmZ;

	[Token(Token = "0x4001002")]
	[FieldOffset(Offset = "0x88")]
	private readonly Queue<GameObject> _0024vNOBie;

	[Token(Token = "0x4001003")]
	[FieldOffset(Offset = "0x90")]
	private readonly List<string> _0024bpjWMs;

	[Token(Token = "0x4001004")]
	[FieldOffset(Offset = "0x98")]
	private readonly byte[] _0024RJUPpw;

	[Token(Token = "0x4001005")]
	[FieldOffset(Offset = "0xA0")]
	private int _0024aPKuAz;

	[Token(Token = "0x4001006")]
	[FieldOffset(Offset = "0xA4")]
	private int _0024gciTKv;

	[Token(Token = "0x4001007")]
	[FieldOffset(Offset = "0xA8")]
	private Grenade _0024elugrl;

	[Token(Token = "0x4001008")]
	[FieldOffset(Offset = "0xB0")]
	private int _0024SuGiOe;

	[Token(Token = "0x4001009")]
	[FieldOffset(Offset = "0xB8")]
	private AudioSource _0024RgLFox;

	[Token(Token = "0x400100A")]
	[FieldOffset(Offset = "0xC0")]
	public float pinReach;

	[Token(Token = "0x400100B")]
	[FieldOffset(Offset = "0xC4")]
	public float pinPull;

	[Token(Token = "0x400100C")]
	[FieldOffset(Offset = "0xC8")]
	private bool _0024WyWdBd;

	[Token(Token = "0x400100D")]
	[FieldOffset(Offset = "0xCC")]
	private Vector3 _0024AyXGxH;

	[Token(Token = "0x400100E")]
	[FieldOffset(Offset = "0xD8")]
	private Transform _0024HlIbhX;

	[Token(Token = "0x400100F")]
	[FieldOffset(Offset = "0xE0")]
	private Vector3 _0024euhMKs;

	[Token(Token = "0x4001010")]
	[FieldOffset(Offset = "0xEC")]
	private int _0024vSPAss;

	[Token(Token = "0x4001011")]
	[FieldOffset(Offset = "0xF0")]
	public float chestReach;

	[Token(Token = "0x4001012")]
	[FieldOffset(Offset = "0xF4")]
	public float bumpRange;

	[Token(Token = "0x4001013")]
	[FieldOffset(Offset = "0xF8")]
	private Grenade _0024GmWiny;

	[Token(Token = "0x4001014")]
	[FieldOffset(Offset = "0x100")]
	private float _0024kVuhMs;

	[Token(Token = "0x4001015")]
	[FieldOffset(Offset = "0x104")]
	private float _0024TJShAY;

	[Token(Token = "0x4001016")]
	[FieldOffset(Offset = "0x108")]
	private readonly Dictionary<string, Grenade> _0024hsXKQI;

	[Token(Token = "0x1700019F")]
	public static Grenades _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CC1")]
		[Address(RVA = "0x19A97D4", Offset = "0x19A57D4", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD5418]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (Grenades)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CC2")]
		[Address(RVA = "0x19A981C", Offset = "0x19A581C", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD5418]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001A0")]
	public int _0024TuhcKq
	{
		[Token(Token = "0x6000CC3")]
		[Address(RVA = "0x19A9874", Offset = "0x19A5874", Length = "0x28")]
		get
		{
			if (Loadout._0024WGppCI)
			{
				return 0;
			}
			return _0024SXcpBQ;
		}
		[Token(Token = "0x6000CC4")]
		[Address(RVA = "0x19A989C", Offset = "0x19A589C", Length = "0x8")]
		private set
		{
			_0024SXcpBQ = value;
		}
	}

	[Token(Token = "0x170001A1")]
	private static GorillaBodyRig _0024RNniif
	{
		[Token(Token = "0x6000CD3")]
		[Address(RVA = "0x19ACBE0", Offset = "0x19A8BE0", Length = "0x10C")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v63 @ X0_v6+98]
			object obj3 = 0;
			bool flag = (UnityEngine.Object)obj3;
			bool flag2 = !flag;
			GorillaBodyRig result = null;
			if (!flag2)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v113 @ X0_v14+98]
				object obj5 = 0;
				object obj6 = obj5;
				if (obj5 == null)
				{
					return (GorillaBodyRig)(object)new NullReferenceException();
				}
				// not recovered: Unmanaged memory load: [v89 @ X8_v14+40]
				result = (GorillaBodyRig)0;
			}
			return result;
		}
	}

	[Token(Token = "0x6000CC5")]
	[Address(RVA = "0x19A98A4", Offset = "0x19A58A4", Length = "0x64")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD5418]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v36 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		_0024SXcpBQ = perLife;
	}

	[Token(Token = "0x6000CC6")]
	[Address(RVA = "0x19A9908", Offset = "0x19A5908", Length = "0x108")]
	private void Start()
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD63C8]
		object obj2 = 0;
		GameObject gameObject = new GameObject((string)obj2);
		Transform transform = gameObject.transform;
		Transform parent = base.transform;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj3 = 0;
		transform.SetParent(parent, worldPositionStays: false);
		// not recovered: Method not found @1E8AC94
		object obj4 = this + 184;
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
		((AudioSource)obj4).playOnAwake = false;
		((AudioSource)obj4).spatialBlend = 0f;
	}

	[Token(Token = "0x6000CC7")]
	[Address(RVA = "0x19A9A10", Offset = "0x19A5A10", Length = "0x5D8")]
	private void LateUpdate()
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v79 @ X0_v6+98]
		object obj4 = 0;
		UnityEngine.Object obj5 = (UnityEngine.Object)obj4;
		object obj6 = obj3;
		// not recovered: Unmanaged memory load: [v109 @ X0_v10+98]
		object obj7 = 0;
		UnityEngine.Object obj8 = (UnityEngine.Object)obj7;
		_0024PfbHKe();
		_0024NkCgHN();
		if (!(UnityEngine.Object)obj4 || !(UnityEngine.Object)obj7)
		{
			return;
		}
		int num;
		if (obj7 != null)
		{
			// not recovered: Unmanaged memory load: [v113 @ X20_v4 (UnityEngine.Object)+118]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v113 @ X20_v4 (UnityEngine.Object)+118]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v401 @ X8_v16+20]
				if ((nint)0 == 0)
				{
					return;
				}
				_0024lcAupU((GunHands)obj7);
				GunHands _ = default;
				_0024KhuAhM((WarNet)obj4, _);
				if (Loadout._0024WGppCI)
				{
					if ((bool)_0024elugrl)
					{
						WarNet warNet = null;
						goto IL_028e;
					}
					return;
				}
				if (Traitors._0024RNniif)
				{
					_0024DGyoOY();
					_0024SXcpBQ = 0;
					_0024aPKuAz = -1;
					return;
				}
				if (obj4 != null)
				{
					// not recovered: Unmanaged memory load: [v84 @ X21_v3 (UnityEngine.Object)+128]
					bool flag = (nint)0 == _0024aPKuAz;
					WarNet warNet = (WarNet)obj4;
					if (flag)
					{
						goto IL_0269;
					}
					// not recovered: Unmanaged memory load: [v84 @ X21_v3 (UnityEngine.Object)+128]
					_0024aPKuAz = 0;
					// not recovered: Unmanaged memory load: [3CD4C20]
					object obj10 = 0;
					object obj11 = obj10;
					// not recovered: Unmanaged memory load: [v572 @ X8_v57+98]
					object obj12 = 0;
					if (!(UnityEngine.Object)obj12)
					{
						warNet = null;
						num = 0;
						goto IL_0ba9;
					}
					object obj13 = obj10;
					// not recovered: Unmanaged memory load: [v598 @ X8_v64+98]
					object obj14 = 0;
					if (obj14 != null)
					{
						Loadout.Kit kit = ((Loadout)obj14)._0024IVYkWz;
						if (kit != null)
						{
							num = kit.extraGrenades;
							warNet = null;
							goto IL_0ba9;
						}
					}
				}
			}
		}
		goto IL_0add;
		IL_0ba9:
		int num2 = num + perLife;
		_0024SXcpBQ = num2;
		_0024DGyoOY();
		goto IL_0269;
		IL_0269:
		// not recovered: Unmanaged memory load: [v84 @ X21_v3 (UnityEngine.Object)+E0]
		if ((nint)0 == 0)
		{
			// not recovered: Method not found @19B713C
			object obj16 = default;
			object obj15 = obj16 & 0x80000000L;
			bool flag2 = obj15 == null;
			object obj17 = !flag2;
			if (obj17 == null)
			{
				// not recovered: Method not found @19B718C
				object obj19 = default;
				object obj18 = obj19 & 1;
				bool flag3 = obj18 == null;
				object obj20 = !flag3;
				if (obj20 == null)
				{
					bool flag4 = SpawnShield._0024TuhcKq;
					bool flag5 = !flag4;
					object obj21 = !flag5;
					if (obj21 == null)
					{
						bool flag6 = Drones._0024TuhcKq;
						bool flag7 = !flag6;
						object obj22 = !flag7;
						if (obj22 == null)
						{
							// not recovered: Unmanaged memory load: [3CD48C0]
							object obj23 = 0;
							object obj24 = obj23;
							// not recovered: Unmanaged memory load: [v649 @ X8_v34+98]
							object obj25 = 0;
							bool flag8 = obj25 == null;
							object obj26 = !flag8;
							if (obj26 == null && !Vehicles._0024WGppCI)
							{
								int num3 = (int)(_0024gciTKv & 0x80000000L);
								bool flag9 = num3 == 0;
								object obj27 = !flag9;
								if (obj27 == null)
								{
									// not recovered: Unmanaged memory load: [v113 @ X20_v4 (UnityEngine.Object)+118]
									object obj28 = 0;
									// not recovered: Unmanaged memory load: [v113 @ X20_v4 (UnityEngine.Object)+118]
									if ((nint)0 != 0)
									{
										int num4 = _0024gciTKv;
										// not recovered: Unmanaged memory load: [v470 @ X9_v17+18]
										bool flag10 = (nint)num4 < (nint)0;
										object obj29 = !flag10;
										if (obj29 != null)
										{
											goto IL_0aeb;
										}
										// not recovered: Unmanaged memory load: [v113 @ X20_v4 (UnityEngine.Object)+118]
										object obj30 = (nint)0 + (nint)_0024gciTKv;
										// not recovered: Unmanaged memory load: [v663 @ X8_v48+20]
										GunHands._0024ZSYPRu obj31 = (GunHands._0024ZSYPRu)0;
										// not recovered: Unmanaged memory load: [v663 @ X8_v48+20]
										_0024IXnskD((GunHands._0024ZSYPRu)0);
										if ((bool)_0024elugrl)
										{
											Grenade grenade = _0024elugrl;
											if ((object)_0024elugrl == null)
											{
												goto IL_0add;
											}
											bool flag11 = (byte)(~(grenade._0024ZQzLCc ? 1u : 0u)) != 0;
											object obj32 = !flag11;
											if (obj32 == null)
											{
												// not recovered: Unmanaged memory load: [v113 @ X20_v4 (UnityEngine.Object)+118]
												object obj33 = 0;
												// not recovered: Unmanaged memory load: [v113 @ X20_v4 (UnityEngine.Object)+118]
												if ((nint)0 == 0)
												{
													goto IL_0add;
												}
												object obj34 = 1 - _0024gciTKv;
												// not recovered: Unmanaged memory load: [v507 @ X8_v53+18]
												bool flag12 = (nint)obj34 < 0;
												object obj35 = !flag12;
												if (obj35 != null)
												{
													goto IL_0aeb;
												}
												// not recovered: Unmanaged memory load: [v113 @ X20_v4 (UnityEngine.Object)+118]
												object obj36 = 0 + obj34;
												// not recovered: Unmanaged memory load: [v663 @ X8_v48+20]
												nint num5 = 0;
												// not recovered: Unmanaged memory load: [v685 @ X8_v54+20]
												_0024KVQWef((GunHands._0024ZSYPRu)num5, (GunHands._0024ZSYPRu)0);
											}
										}
										// not recovered: Unmanaged memory load: [v663 @ X8_v48+20]
										if ((nint)0 != 0)
										{
											bool flag13 = (byte)(~(obj31._0024xpHPVU ? 1u : 0u)) != 0;
											object obj37 = !flag13;
											if (obj37 == null)
											{
												// not recovered: Unmanaged memory load: [v663 @ X8_v48+20]
												_0024biOWFT((GunHands._0024ZSYPRu)0);
											}
											return;
										}
									}
								}
								else if ((bool)_0024GmWiny)
								{
									object obj38 = 1;
									int num6 = 0;
									while (true)
									{
										// not recovered: Unmanaged memory load: [v113 @ X20_v4 (UnityEngine.Object)+118]
										object obj39 = 0;
										// not recovered: Unmanaged memory load: [v113 @ X20_v4 (UnityEngine.Object)+118]
										if ((nint)0 == 0)
										{
											break;
										}
										int num7 = num6;
										// not recovered: Unmanaged memory load: [v509 @ X8_v45+18]
										bool flag14 = (nint)num7 < (nint)0;
										object obj40 = !flag14;
										if (obj40 == null)
										{
											// not recovered: Unmanaged memory load: [v113 @ X20_v4 (UnityEngine.Object)+118]
											object obj41 = (nint)0 + (nint)num6;
											// not recovered: Unmanaged memory load: [v510 @ X8_v46+20]
											GunHands._0024ZSYPRu obj42 = (GunHands._0024ZSYPRu)0;
											// not recovered: Unmanaged memory load: [v510 @ X8_v46+20]
											if ((nint)0 == 0)
											{
												break;
											}
											if (~(obj42._0024MKQlql ? 1u : 0u) == 0)
											{
												// not recovered: Unmanaged memory load: [v510 @ X8_v46+20]
												if (((GunHands._0024ZSYPRu)0)._0024ZMneaX)
												{
													float time = Time.time;
													Vector3 vector = (Vector3)(time - _0024kVuhMs);
													Vector3 vector2 = vector;
													// not recovered: Unmanaged memory load: [A1DE08]
													bool flag15 = vector2 < (object)0;
													bool flag16 = false;
													if (!flag15)
													{
														vector = obj42._0024qEJIHU;
														// not recovered: Unmanaged memory load: [v154 @ X22_v14 (GunHands+$ZSYPRu)+108]
														float num8 = 0f;
														// not recovered: Unmanaged memory load: [v154 @ X22_v14 (GunHands+$ZSYPRu)+10C]
														object obj43 = 0;
														flag16 = _0024vNvTqs(obj42._0024qEJIHU);
														bool flag17 = !flag16;
														object obj44 = !flag17;
														if (obj44 != null)
														{
															_0024VfYQfi(num6);
															return;
														}
													}
												}
											}
											object obj45 = obj38 & 1;
											bool flag18 = obj45 == null;
											object obj46 = !flag18;
											obj38 = 0;
											num6 = 1;
											if (obj46 == null)
											{
												return;
											}
											continue;
										}
										goto IL_0aeb;
									}
								}
								else
								{
									bool flag19 = Loadout._0024WGppCI;
									bool flag20 = !flag19;
									object obj47 = !flag20;
									if (obj47 != null || _0024SXcpBQ < 1 || !grenadePrefab)
									{
										return;
									}
									object obj48 = 1;
									int num9 = 0;
									while (true)
									{
										// not recovered: Unmanaged memory load: [v113 @ X20_v4 (UnityEngine.Object)+118]
										object obj49 = 0;
										// not recovered: Unmanaged memory load: [v113 @ X20_v4 (UnityEngine.Object)+118]
										if ((nint)0 == 0)
										{
											break;
										}
										int num10 = num9;
										// not recovered: Unmanaged memory load: [v511 @ X8_v40+18]
										bool flag21 = (nint)num10 < (nint)0;
										object obj50 = !flag21;
										if (obj50 == null)
										{
											// not recovered: Unmanaged memory load: [v113 @ X20_v4 (UnityEngine.Object)+118]
											object obj51 = (nint)0 + (nint)num9;
											// not recovered: Unmanaged memory load: [v512 @ X8_v41+20]
											GunHands._0024ZSYPRu obj52 = (GunHands._0024ZSYPRu)0;
											// not recovered: Unmanaged memory load: [v512 @ X8_v41+20]
											if ((nint)0 == 0)
											{
												break;
											}
											if (~(obj52._0024MKQlql ? 1u : 0u) == 0)
											{
												// not recovered: Unmanaged memory load: [v512 @ X8_v41+20]
												if (((GunHands._0024ZSYPRu)0)._0024ZMneaX)
												{
													// not recovered: Unmanaged memory load: [v155 @ X22_v11 (GunHands+$ZSYPRu)+108]
													float num8 = 0f;
													// not recovered: Unmanaged memory load: [v155 @ X22_v11 (GunHands+$ZSYPRu)+10C]
													object obj43 = 0;
													bool flag22 = ((GunHands)obj7)._0024qIXNks(obj52._0024qEJIHU);
													bool flag23 = !flag22;
													object obj53 = !flag23;
													if (obj53 != null)
													{
														_0024mqMOzy(num9);
														return;
													}
												}
											}
											object obj54 = obj48 & 1;
											bool flag24 = obj54 == null;
											object obj55 = !flag24;
											obj48 = 0;
											num9 = 1;
											if (obj55 == null)
											{
												return;
											}
											continue;
										}
										goto IL_0aeb;
									}
								}
								goto IL_0add;
							}
						}
					}
					object obj56 = this + 168;
					if ((bool)(UnityEngine.Object)obj56)
					{
						if (obj56 == null)
						{
							goto IL_0add;
						}
						GameObject obj57 = ((Component)obj56).gameObject;
						UnityEngine.Object.Destroy(obj57);
					}
					_0024elugrl = null;
					// not recovered: Method not found @1833880
					_0024WyWdBd = false;
					_0024gciTKv = -1;
					return;
				}
			}
		}
		goto IL_028e;
		IL_028e:
		_0024DGyoOY();
		return;
		IL_0add:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0aeb;
		IL_0aeb:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000CC8")]
	[Address(RVA = "0x19AC09C", Offset = "0x19A809C", Length = "0x15C")]
	private bool _0024BwgEKz(GunHands._0024ZSYPRu _1)
	{
		if ((object)_0024elugrl != null)
		{
			Vector3 vector = _0024elugrl._0024OrCBuW;
			if (_1 != null)
			{
				object obj2 = default;
				object obj = _1._0024qEJIHU - obj2;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+108]
				object obj4 = default;
				object obj3 = 0 - obj4;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
				object obj6 = default;
				object obj5 = 0 - obj6;
				object obj7 = obj * obj;
				object obj8 = obj3 * obj3;
				object obj9 = obj7 + obj8;
				object obj10 = obj5 * obj5;
				object obj11 = obj10 + obj9;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)pinReach))
				{
					return true;
				}
				Vector3 vector2 = GorillaBodyRig._0024MDzDwd(_1._0024hlTGix, null);
				object obj12 = obj11 - obj2;
				float num = pinReach - (float)obj4;
				object obj13 = obj5 - obj6;
				object obj14 = obj12 * obj12;
				float num2 = num * num;
				float num3 = (float)obj14 + num2;
				object obj15 = obj13 * obj13;
				float num4 = (float)obj15 + num3;
				float num5 = pinReach;
				// not recovered: Unmanaged memory load: [A1DF48]
				float num6 = num5 * 0f;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				float num7 = num4 - num6;
				return num7 < 0f;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000CC9")]
	[Address(RVA = "0x19AC1F8", Offset = "0x19A81F8", Length = "0xD4")]
	public bool _0024qQkqzt(GunHands._0024ZSYPRu _1)
	{
		if ((bool)_0024elugrl)
		{
			Grenade grenade = _0024elugrl;
			if ((object)_0024elugrl == null)
			{
				goto IL_0133;
			}
			bool flag = (byte)(~(grenade._0024ZQzLCc ? 1u : 0u)) != 0;
			object obj = !flag;
			if (obj == null)
			{
				if (_1 == null)
				{
					goto IL_0133;
				}
				if (_1._0024hlTGix != _0024gciTKv && _1._0024ZMneaX)
				{
					if (~(_0024WyWdBd ? 1u : 0u) == 0)
					{
						return true;
					}
					return _0024BwgEKz(_1);
				}
			}
		}
		return false;
		IL_0133:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000CCA")]
	[Address(RVA = "0x19AC2CC", Offset = "0x19A82CC", Length = "0xD0")]
	public bool _0024vAXoGm(out Vector3 _1)
	{
		object obj3 = default;
		if ((bool)_0024elugrl)
		{
			if ((object)_0024elugrl == null)
			{
				goto IL_00e9;
			}
			Vector3 vector = _0024elugrl._0024OrCBuW;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v57 @ X8_v11+98]
			obj3 = 0;
		}
		_1.x = (float)obj3;
		// not recovered: Unmanaged memory load: [v58 @ X8_v12+4]
		_1.y = 0f;
		// not recovered: Unmanaged memory load: [v58 @ X8_v12+8]
		_1.z = 0f;
		if ((bool)_0024elugrl)
		{
			Grenade grenade = _0024elugrl;
			if ((object)_0024elugrl != null)
			{
				return !grenade._0024ZQzLCc;
			}
			goto IL_00e9;
		}
		return false;
		IL_00e9:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000CCB")]
	[Address(RVA = "0x19AB62C", Offset = "0x19A762C", Length = "0x420")]
	private void _0024KVQWef(GunHands._0024ZSYPRu _1, GunHands._0024ZSYPRu _2)
	{
		object obj = _2 + 260;
		if (~(_0024WyWdBd ? 1u : 0u) == 0)
		{
			bool flag = (byte)(~(_2._0024xpHPVU ? 1u : 0u)) != 0;
			object obj2 = !flag;
			Grenade grenade;
			Vector3 _7;
			if (obj2 != null || ~(_2._0024Sksjvb ? 1u : 0u) == 0)
			{
				object obj3 = _1 + 260;
				double num = (double)obj3;
				// not recovered: Unmanaged memory load: [_2 @ X2 (GunHands+$ZSYPRu)+10C]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
				object obj4 = num2 - 0;
				double num3 = (double)obj - (double)obj3;
				double num4 = num3 - (double)_0024AyXGxH;
				// not recovered: Unmanaged memory load: [this @ X0 (Grenades)+D4]
				object obj5 = obj4 - 0;
				double num5 = num4 * num4;
				object obj6 = obj5 * obj5;
				// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
				double num6 = num5 + (double)obj6;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				if (!(num6 < (double)pinPull))
				{
					_0024WyWdBd = false;
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					// not recovered: Unmanaged memory load: [A1DC98]
					object obj7 = obj5 * 0;
					Vector3 _3 = (Vector3)(num4 * num6);
					_0024elugrl._0024JtrjvR(_3);
					object obj8 = this + 216;
					bool flag2 = (UnityEngine.Object)obj8;
					bool flag3 = !flag2;
					object obj10 = default;
					object obj9 = obj10;
					if (!flag3)
					{
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj11 = 0;
						object obj12 = obj11;
						// not recovered: Unmanaged memory load: [v403 @ X8_v45+98]
						object obj13 = 0;
						_3 = (Vector3)obj13;
						// not recovered: Unmanaged memory load: [v404 @ X8_v46+4]
						obj9 = 0;
						// not recovered: Unmanaged memory load: [v404 @ X8_v46+8]
						obj7 = 0;
						Grenade._0024JyNecR((Transform)obj8, (Vector3)obj13, 4f);
						num = 4.0;
					}
					Transform transform = _0024elugrl._0024zGZDxA();
					_0024HlIbhX = transform;
					// not recovered: Method not found @1833880
					_0024vSPAss = _2._0024hlTGix;
					if ((bool)_0024HlIbhX)
					{
						Quaternion rotation = default;
						Quaternion quaternion = Quaternion.Internal_Inverse(in rotation);
						Vector3 position = ((Transform)obj8).position;
						// not recovered: Unmanaged memory load: [v54 @ X24_v1+24]
						Vector3 vector = 0 - _2._0024qEJIHU;
						// not recovered: Unmanaged memory load: [v54 @ X24_v1+24]
						Vector3 vector2 = (Quaternion)0 * vector;
						// not recovered: Unmanaged memory load: [v54 @ X24_v1+24]
						_0024euhMKs = (Vector3)0;
					}
					// not recovered: Unmanaged memory load: [3CD63E8]
					object _4 = 0;
					AudioClip clip = _0024JmxsHp._0024syCyPo((string)_4);
					AudioSource audioSource = _0024RgLFox;
					// not recovered: Unmanaged memory load: [A1DF48]
					audioSource.PlayOneShot(clip, 0f);
					int _5 = _2._0024hlTGix;
					// not recovered: Unmanaged memory load: [A1D90C]
					nint num7 = 0;
					// not recovered: Unmanaged memory load: [A1D99C]
					GunHands._0024HuNPDX(_5, num7, 0f);
					int _6 = _1._0024hlTGix;
					// not recovered: Unmanaged memory load: [A1DE08]
					nint num8 = 0;
					// not recovered: Unmanaged memory load: [A1E014]
					GunHands._0024HuNPDX(_6, num8, 0f);
					return;
				}
				grenade = _0024elugrl;
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				_7 = (Vector3)(num4 * num6);
			}
			else
			{
				grenade = _0024elugrl;
				_0024WyWdBd = false;
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj14 = 0;
				object obj15 = obj14;
				// not recovered: Unmanaged memory load: [v330 @ X8_v54+98]
				object obj16 = 0;
				_7 = (Vector3)obj16;
			}
			grenade._0024JtrjvR(_7);
		}
		else
		{
			bool flag4 = (byte)(~(_2._0024MKQlql ? 1u : 0u)) != 0;
			object obj17 = !flag4;
			if ((obj17 != null || ~(_2._0024mlgUtU ? 1u : 0u) == 0) && _2._0024ZMneaX && _0024BwgEKz(_2))
			{
				_0024WyWdBd = true;
				object obj18 = _1 + 260;
				Vector3 vector3 = (Vector3)(obj - obj18);
				// not recovered: Unmanaged memory load: [_2 @ X2 (GunHands+$ZSYPRu)+10C]
				nint num9 = 0;
				// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+10C]
				object obj19 = num9 - 0;
				_0024AyXGxH = vector3;
				int _8 = _2._0024hlTGix;
				// not recovered: Unmanaged memory load: [A1DE44]
				GunHands._0024HuNPDX(_8, 0.25f, 0f);
			}
		}
	}

	[Token(Token = "0x6000CCC")]
	[Address(RVA = "0x19AA6C8", Offset = "0x19A66C8", Length = "0x160")]
	private void _0024lcAupU(GunHands _1)
	{
		object obj = this + 216;
		if (!(UnityEngine.Object)obj)
		{
			return;
		}
		if ((object)_1 != null)
		{
			GunHands._0024ZSYPRu[] hands = _1.hands;
			if (_1.hands != null)
			{
				bool flag = _0024vSPAss < hands.Length;
				object obj2 = !flag;
				if (obj2 != null)
				{
					goto IL_01f1;
				}
				object obj3 = _1.hands + _0024vSPAss;
				// not recovered: Unmanaged memory load: [v217 @ X8_v7+20]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v217 @ X8_v7+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v129 @ X8_v8+28]
					bool flag2 = (nint)0 == 0;
					object obj5 = !flag2;
					if (obj5 == null)
					{
						// not recovered: Unmanaged memory load: [v129 @ X8_v8+2B]
						if ((nint)0 == 0)
						{
							object _2 = obj;
							// not recovered: Unmanaged memory load: [v129 @ X8_v8+11C]
							Grenade._0024JyNecR((Transform)_2, (Vector3)0, 4f);
							obj = 0;
							// not recovered: Method not found @1833880
							return;
						}
					}
					// not recovered: Unmanaged memory load: [v129 @ X8_v8+128]
					Vector3 vector = (Quaternion)0 * _0024euhMKs;
					if ((object)_0024HlIbhX != null)
					{
						// not recovered: Unmanaged memory load: [v129 @ X8_v8+104]
						nint num = 0;
						// not recovered: Unmanaged memory load: [v129 @ X8_v8+128]
						Vector3 position = (Vector3)(num + 0);
						_0024HlIbhX.position = position;
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01f1;
		IL_01f1:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000CCD")]
	[Address(RVA = "0x19AC39C", Offset = "0x19A839C", Length = "0xF0")]
	public void _0024fqBpSw()
	{
		// not recovered: Unmanaged memory load: [3CD4C20]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v56 @ X8_v5+98]
		object obj3 = 0;
		int num;
		if (!(UnityEngine.Object)obj3)
		{
			num = 0;
		}
		else
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v79 @ X8_v12+98]
			object obj5 = 0;
			Loadout.Kit kit = ((Loadout)obj5)._0024IVYkWz;
			num = kit.extraGrenades;
		}
		int num2 = num + perLife;
		_0024SXcpBQ = num2;
	}

	[Token(Token = "0x6000CCE")]
	[Address(RVA = "0x19AB1A4", Offset = "0x19A71A4", Length = "0x220")]
	private void _0024mqMOzy(int _1)
	{
		_0024gciTKv = _1;
		_0024WyWdBd = false;
		// not recovered: Unmanaged memory load: [3CD63D8]
		object obj = 0;
		// not recovered: Method not found @1F3ACEC
		object obj2 = this + 168;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		if (obj2 != null)
		{
			((Grenade)obj2)._0024jFwhUY();
			if (obj2 != null)
			{
				// not recovered: Unmanaged memory load: [3CD51F0]
				object obj4 = 0;
				// not recovered: Method not found @1E46204
				object obj5 = default;
				if (obj5 != null)
				{
					// not recovered: Unmanaged memory load: [v132 @ X0_v14+18]
					object obj6 = 0;
					// not recovered: Unmanaged memory load: [v132 @ X0_v14+18]
					if ((nint)0 < (nint)1)
					{
						goto IL_0179;
					}
					object obj7 = obj5 + 32;
					object obj8 = 0;
					while (true)
					{
						bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
						object obj9 = !flag;
						if (obj9 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v87 @ X23_v5+v154 @ X22_v13*8]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v87 @ X23_v5+v154 @ X22_v13*8]
							((Renderer)0).shadowCastingMode = ShadowCastingMode.Off;
							// not recovered: Unmanaged memory load: [v132 @ X0_v14+18]
							obj6 = 0;
							obj8++;
							object obj10 = obj8;
							// not recovered: Unmanaged memory load: [v132 @ X0_v14+18]
							if ((nint)obj10 < 0)
							{
								continue;
							}
							goto IL_0179;
						}
						goto IL_02d6;
					}
					goto IL_02e4;
				}
			}
		}
		goto IL_02d6;
		IL_02e4:
		throw new IndexOutOfRangeException();
		IL_0179:
		// not recovered: Unmanaged memory load: [3CD63E0]
		object _2 = 0;
		AudioClip clip = _0024JmxsHp._0024syCyPo((string)_2);
		if ((object)_0024RgLFox != null)
		{
			// not recovered: Unmanaged memory load: [3CD54E0]
			object obj11 = 0;
			AudioSource audioSource = _0024RgLFox;
			// not recovered: Unmanaged memory load: [A1DF48]
			audioSource.PlayOneShot(clip, 0f);
			// not recovered: Unmanaged memory load: [A1DE08]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1DBBC]
			GunHands._0024HuNPDX(_1, num, 0f);
			object obj12 = obj11;
			// not recovered: Unmanaged memory load: [v135 @ X0_v26+98]
			object obj13 = 0;
			object obj14 = obj13;
			if (obj13 != null)
			{
				// not recovered: Unmanaged memory load: [v147 @ X8_v20+118]
				object obj15 = 0;
				// not recovered: Unmanaged memory load: [v147 @ X8_v20+118]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v148 @ X8_v21+18]
					bool flag2 = (nint)0 < (nint)_1;
					object obj16 = !flag2;
					// not recovered: Unmanaged memory load: [v148 @ X8_v21+18]
					object obj17 = -_1;
					bool flag3 = obj17 == null;
					object obj18 = ~obj16;
					object obj19 = obj18 | flag3;
					if (obj19 == null)
					{
						// not recovered: Unmanaged memory load: [v147 @ X8_v20+118]
						object obj20 = (nint)0 + (nint)_1;
						// not recovered: Unmanaged memory load: [v219 @ X8_v22+20]
						_0024IXnskD((GunHands._0024ZSYPRu)0);
						return;
					}
					goto IL_02e4;
				}
			}
		}
		goto IL_02d6;
		IL_02d6:
		NullReferenceException ex = new NullReferenceException();
		goto IL_02e4;
	}

	[Token(Token = "0x6000CCF")]
	[Address(RVA = "0x19AB3C4", Offset = "0x19A73C4", Length = "0x268")]
	private void _0024IXnskD(GunHands._0024ZSYPRu _1)
	{
		if ((bool)_0024elugrl)
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v261 @ X0_v11+98]
			object obj3 = 0;
			bool flag = (UnityEngine.Object)obj3;
			bool flag2 = !flag;
			UnityEngine.Object obj4 = null;
			if (!flag2)
			{
				object obj5 = obj;
				// not recovered: Unmanaged memory load: [v274 @ X0_v29+98]
				object obj6 = 0;
				object obj7 = obj6;
				// not recovered: Unmanaged memory load: [v278 @ X8_v19+40]
				obj4 = (UnityEngine.Object)0;
			}
			Vector3 position;
			if ((bool)obj4)
			{
				bool _2 = _1._0024hlTGix == 0;
				Vector3 vector = ((GorillaBodyRig)obj4)._0024AursQd(_2);
				Vector3 vector2 = default;
				position = vector2;
			}
			else
			{
				position = _1._0024qEJIHU;
			}
			Transform transform = _0024elugrl.transform;
			Vector3 euler = default;
			Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
			// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+134]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1C6D8]
			object obj8 = num * 0;
			object obj10 = default;
			object obj9 = _1._0024vrBHiy * obj10;
			// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+130]
			object obj12 = default;
			object obj11 = 0 * obj12;
			object obj13 = obj8 + obj9;
			// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+12C]
			object obj15 = default;
			object obj14 = 0 * obj15;
			object obj16 = obj14 + obj13;
			Quaternion rotation = (Quaternion)(obj16 - obj11);
			transform.SetPositionAndRotation(position, rotation);
		}
	}

	[Token(Token = "0x6000CD0")]
	[Address(RVA = "0x19AADF8", Offset = "0x19A6DF8", Length = "0x144")]
	private void _0024DGyoOY()
	{
		object obj = this + 168;
		if (!(UnityEngine.Object)obj)
		{
			goto IL_0142;
		}
		Component component = (Component)obj;
		if (obj != null)
		{
			// not recovered: Unmanaged memory load: [v57 @ X0_v9 (UnityEngine.Component)+30]
			if ((nint)0 == 0)
			{
				GameObject obj2 = ((Component)obj).gameObject;
				UnityEngine.Object.Destroy(obj2);
				goto IL_0142;
			}
			// not recovered: Unmanaged memory load: [3CD54E0]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v110 @ X0_v19+98]
			object obj5 = 0;
			object obj6 = obj5;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [v114 @ X8_v14+118]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v114 @ X8_v14+118]
				if ((nint)0 != 0)
				{
					int num = _0024gciTKv;
					// not recovered: Unmanaged memory load: [v115 @ X8_v15+18]
					bool flag = (nint)num < (nint)0;
					object obj8 = !flag;
					if (obj8 == null)
					{
						// not recovered: Unmanaged memory load: [v114 @ X8_v14+118]
						object obj9 = (nint)0 + (nint)_0024gciTKv;
						// not recovered: Unmanaged memory load: [v102 @ X8_v16+20]
						_0024biOWFT((GunHands._0024ZSYPRu)0);
						goto IL_0142;
					}
					goto IL_017c;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_017c;
		IL_0142:
		_0024elugrl = null;
		// not recovered: Method not found @1833880
		_0024WyWdBd = false;
		_0024gciTKv = -1;
		return;
		IL_017c:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000CD1")]
	[Address(RVA = "0x19ABA4C", Offset = "0x19A7A4C", Length = "0x650")]
	private void _0024biOWFT(GunHands._0024ZSYPRu _1)
	{
		object obj = this + 168;
		UnityEngine.Object obj2 = (UnityEngine.Object)obj;
		obj = 0;
		// not recovered: Method not found @1833880
		_ = 0;
		_ = 4294967295L;
		if (!(UnityEngine.Object)obj)
		{
			return;
		}
		object obj5;
		object obj6;
		object obj7;
		if (obj != null)
		{
			// not recovered: Unmanaged memory load: [v64 @ X20_v2 (UnityEngine.Object)+30]
			if ((nint)0 != 0)
			{
				if (_0024dGSFdj((Grenade)obj, _1))
				{
					_0024uzOcGG((Grenade)obj);
					return;
				}
				int num = ((!Loadout._0024WGppCI) ? _0024SXcpBQ : 0);
				int num2 = num - 1;
				_0024SXcpBQ = num2;
				if (!Vehicles._0024RDPaOs)
				{
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj3 = 0;
					object obj4 = obj3;
					// not recovered: Unmanaged memory load: [v499 @ X8_v56+98]
					obj5 = 0;
					// not recovered: Unmanaged memory load: [v499 @ X8_v56+98]
					obj6 = (nint)0 + (nint)4;
					// not recovered: Unmanaged memory load: [v499 @ X8_v56+98]
					obj7 = (nint)0 + (nint)8;
					goto IL_0844;
				}
				// not recovered: Unmanaged memory load: [3CD55F8]
				object obj8 = 0;
				object obj9 = obj8;
				// not recovered: Unmanaged memory load: [v510 @ X8_v62+98]
				object obj10 = 0;
				object obj11 = obj10;
				if (obj10 != null)
				{
					// not recovered: Unmanaged memory load: [v304 @ X8_v64+90]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v304 @ X8_v64+90]
						obj5 = (nint)0 + (nint)220;
						// not recovered: Unmanaged memory load: [v304 @ X8_v64+90]
						obj6 = (nint)0 + (nint)224;
						// not recovered: Unmanaged memory load: [v304 @ X8_v64+90]
						obj7 = (nint)0 + (nint)228;
						goto IL_0844;
					}
				}
			}
			else
			{
				GameObject obj12 = ((Component)obj).gameObject;
				UnityEngine.Object.Destroy(obj12);
				// not recovered: Unmanaged memory load: [3CD63E0]
				object _2 = 0;
				AudioClip clip = _0024JmxsHp._0024syCyPo((string)_2);
				if ((object)_0024RgLFox != null)
				{
					_0024RgLFox.PlayOneShot(clip, 0.5f);
					return;
				}
			}
		}
		goto IL_0769;
		IL_0777:
		throw new IndexOutOfRangeException();
		IL_0844:
		if (_1 != null)
		{
			object obj13 = _1._0024XMoqKF - obj5;
			// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+120]
			object obj14 = 0 - obj6;
			// not recovered: Unmanaged memory load: [_1 @ X1 (GunHands+$ZSYPRu)+124]
			double num3 = 0.0 - (double)obj7;
			float num4 = (float)obj13 * throwBoost;
			float num5 = (float)obj14 * throwBoost;
			float num6 = (float)num3 * throwBoost;
			float num7 = num4 * num4;
			float num8 = num5 * num5;
			float num9 = num7 + num8;
			float num10 = num6 * num6;
			float num11 = num10 + num9;
			float num12 = maxThrow * maxThrow;
			if (num11 > num12)
			{
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				num10 = num4 / num12;
				float num13 = num5 / num12;
				num4 = maxThrow * num10;
				num12 = num6 / num12;
				num5 = maxThrow * num13;
				num6 = maxThrow * num12;
				num3 = num13;
			}
			// not recovered: Unmanaged memory load: [3CD48B8]
			object obj15 = 0;
			object obj16 = obj15;
			// not recovered: Unmanaged memory load: [v572 @ X8_v24+98]
			object obj17 = 0;
			bool flag = (UnityEngine.Object)obj17;
			bool flag2 = !flag;
			UnityEngine.Object obj18 = null;
			if (!flag2)
			{
				if (obj17 == null)
				{
					goto IL_0769;
				}
				// not recovered: Unmanaged memory load: [3CD5390]
				object obj19 = 0;
				// not recovered: Method not found @1E45870
				UnityEngine.Object obj20 = default;
				obj18 = obj20;
			}
			float num14 = (float)obj5 + num4;
			float num15 = (float)obj6 + num5;
			float num16 = (float)obj7 + num6;
			bool flag3 = obj18;
			bool flag4 = !flag3;
			double num17 = num10;
			double num18 = num12;
			Vector3 vector = (Vector3)num14;
			double num19 = num16;
			double num20 = num15;
			if (!flag4)
			{
				bool flag5 = Vehicles._0024RDPaOs;
				bool flag6 = !flag5;
				object obj21 = !flag6;
				num17 = num10;
				num18 = num12;
				vector = (Vector3)num14;
				num19 = num16;
				num20 = num15;
				if (obj21 == null)
				{
					if ((object)obj18 == null)
					{
						goto IL_0769;
					}
					Vector3 linearVelocity = ((Rigidbody)obj18).linearVelocity;
					num18 = (double)num12 * 0.5;
					num17 = (double)num10 * 0.5;
					num3 *= 0.5;
					double num21 = (double)num14 + num18;
					num20 = (double)num15 + num17;
					num19 = (double)num16 + num3;
					vector = (Vector3)num21;
				}
			}
			Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
			object obj22 = _0024SuGiOe + 1;
			object obj23 = obj22 * 2155905153L;
			double num22 = num18 * 8.0;
			double num23 = num17 * 8.0;
			double num24 = num3 * 8.0;
			object obj24 = obj23 >> 32;
			object obj25 = obj24 + obj22;
			object obj26 = obj25 >> 7;
			object obj27 = obj26 + obj25;
			object obj28 = obj27 - obj27;
			int num25 = (int)(obj22 + obj28);
			_0024SuGiOe = num25;
			string text = _0024QeoCGI();
			object obj29 = obj + 56;
			obj29 = text;
			// not recovered: Method not found @1833880
			((Grenade)obj)._0024zfiBVV(vector, (Vector3)num22, fuse);
			List<System.__Canon> list = (List<System.__Canon>)(object)_0024SiGtmZ;
			if (_0024SiGtmZ != null)
			{
				System.__Canon[] items = list._items;
				int version = list._version + 1;
				list._version = version;
				if (list._items != null)
				{
					bool flag7 = list._size < items.Length;
					object obj30 = !flag7;
					if (obj30 == null)
					{
						int size = list._size + 1;
						list._size = size;
						bool flag8 = list._size < items.Length;
						object obj31 = !flag8;
						if (obj31 != null)
						{
							goto IL_0777;
						}
						object obj32 = list._items + list._size;
						object obj33 = obj32 + 32;
						obj33 = obj;
						// not recovered: Method not found @1833880
					}
					else
					{
						((List<System.__Canon>)(object)_0024SiGtmZ).AddWithResize((System.__Canon)obj);
					}
					// not recovered: Unmanaged memory load: [3CD54F8]
					object _3 = 0;
					AudioClip clip2 = _0024JmxsHp._0024syCyPo((string)_3);
					if ((object)_0024RgLFox != null)
					{
						AudioSource audioSource = _0024RgLFox;
						// not recovered: Unmanaged memory load: [A1D90C]
						audioSource.PlayOneShot(clip2, 0f);
						// not recovered: Unmanaged memory load: [3CD4C58]
						object obj34 = 0;
						object obj35 = obj34;
						// not recovered: Unmanaged memory load: [v685 @ X0_v55+98]
						object obj36 = 0;
						if (!(UnityEngine.Object)obj36)
						{
							return;
						}
						if (_0024RJUPpw != null)
						{
							byte[] array = default;
							array[0] = 17;
							if (_0024RJUPpw != null)
							{
								// not recovered: Unmanaged memory load: [v64 @ X20_v2 (UnityEngine.Object)+40]
								byte[] array2 = default;
								array2[1] = 0;
								Transform transform = ((Component)obj).transform;
								if ((object)transform != null)
								{
									Vector3 position = transform.position;
									byte[] _4 = _0024RJUPpw;
									// not recovered: Unmanaged memory load: [A1D90C]
									int _5 = default;
									_0024HcQjCV(_4, ref _5, (Vector3)0);
									_0024HcQjCV(_0024RJUPpw, ref _5, vector);
									_0024HcQjCV(_0024RJUPpw, ref _5, (Vector3)num22);
									_0024HwLdYm(_0024RJUPpw, ref _5, fuse);
									if (obj36 != null)
									{
										((PlayerNetwork)obj36)._0024JyIUcS(_0024RJUPpw, _5, true);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_0769;
		IL_0769:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0777;
	}

	[Token(Token = "0x6000CD2")]
	[Address(RVA = "0x19AC928", Offset = "0x19A8928", Length = "0x2B8")]
	private static bool _0024SSeWKq(GorillaBodyRig _1, out Vector3 _2, out Quaternion _3)
	{
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v61 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4D50]
		object obj4 = 0;
		_2.x = (float)obj3;
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [v62 @ X8_v4+8]
		_2.z = 0f;
		// not recovered: Unmanaged memory load: [v66 @ X8_v5+98]
		object obj6 = 0;
		_3.x = (float)obj6;
		if ((bool)_1)
		{
			if ((object)_1 != null)
			{
				if (!_1.leftUpper || !_1.rightUpper || !_1.headBone)
				{
					goto IL_0321;
				}
				if ((object)_1.rightUpper != null)
				{
					Vector3 position = _1.rightUpper.position;
					if ((object)_1.leftUpper != null)
					{
						Vector3 position2 = _1.leftUpper.position;
						if ((object)_1.rightUpper != null)
						{
							Vector3 position3 = _1.rightUpper.position;
							if ((object)_1.leftUpper != null)
							{
								float num = (float)obj6 - (float)obj6;
								// not recovered: Unmanaged memory load: [v62 @ X8_v4+8]
								float num2 = 0f;
								// not recovered: Unmanaged memory load: [v62 @ X8_v4+8]
								float num3 = num2 - 0f;
								object obj8 = default;
								object obj7 = obj8 - obj8;
								Vector3 position4 = _1.leftUpper.position;
								object obj9 = obj;
								// not recovered: Unmanaged memory load: [v339 @ X8_v10+98]
								object obj10 = 0;
								// not recovered: Unmanaged memory load: [v340 @ X8_v11+18]
								object obj11 = obj7 * 0;
								float num4 = num3;
								// not recovered: Unmanaged memory load: [v340 @ X8_v11+18]
								float num5 = num4 * 0f;
								float num6 = num3;
								// not recovered: Unmanaged memory load: [v340 @ X8_v11+20]
								float num7 = num6 * 0f;
								// not recovered: Unmanaged memory load: [v340 @ X8_v11+1C]
								object obj12 = obj7 * 0;
								float num8 = num;
								// not recovered: Unmanaged memory load: [v340 @ X8_v11+20]
								float num9 = num8 * 0f;
								float num10 = num7 - (float)obj12;
								float num11 = num;
								// not recovered: Unmanaged memory load: [v340 @ X8_v11+1C]
								float num12 = num11 * 0f;
								float num13 = (float)obj11 - num9;
								float num14 = num12 - num5;
								float num15 = num10 * num10;
								float num16 = num13 * num13;
								float num17 = num15 + num16;
								float num18 = num14 * num14;
								float num19 = num18 + num17;
								// not recovered: Unmanaged memory load: [A1DF14]
								if (num19 < 0f)
								{
									goto IL_0321;
								}
								object obj13 = obj8 + obj8;
								double num20 = (double)obj13 * 0.5;
								// not recovered: Method not found @198C864
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								object obj14 = obj;
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								// not recovered: Unmanaged memory load: [v364 @ X8_v15+98]
								object obj15 = 0;
								object obj16 = default;
								float num21 = (float)obj16;
								// not recovered: Unmanaged memory load: [v62 @ X8_v4+8]
								float num22 = num21 * 0f;
								float num23 = (float)obj6 + (float)obj6;
								float num24 = num14;
								// not recovered: Unmanaged memory load: [A1DD3C]
								float num25 = num24 * 0f;
								float num26 = num23 * 63f;
								// not recovered: Unmanaged memory load: [v370 @ X8_v16+24]
								float num27 = 0f;
								// not recovered: Unmanaged memory load: [A1DF14]
								float num28 = num27 * 0f;
								float num29 = num26 + num22;
								// not recovered: Unmanaged memory load: [v370 @ X8_v16+2C]
								nint num30 = 0;
								// not recovered: Unmanaged memory load: [A1DB10]
								object obj17 = num30 * 0;
								double num31 = num20 + (double)num25;
								float x = num29 + num28;
								double num32 = num31 + (double)obj17;
								_2.x = x;
								object obj18 = obj;
								_2.z = (float)num32;
								// not recovered: Unmanaged memory load: [v384 @ X8_v17+98]
								object obj19 = 0;
								Vector3 forward = default;
								Vector3 upwards = default;
								Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
								// not recovered: Unmanaged memory load: [v267 @ X8_v18+18]
								_3.x = 0f;
								// not recovered: Unmanaged memory load: [v267 @ X8_v18+20]
								_3.y = 0f;
								_3.z = num28;
								_3.w = num14;
								return true;
							}
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_0321;
		IL_0321:
		return false;
	}

	[Token(Token = "0x6000CD4")]
	[Address(RVA = "0x19AC48C", Offset = "0x19A848C", Length = "0x184")]
	private bool _0024dGSFdj(Grenade _1, GunHands._0024ZSYPRu _2)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v72 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = _0024GmWiny;
		bool flag2 = !flag;
		object obj5 = !flag2;
		if (obj5 == null && (bool)(UnityEngine.Object)obj3)
		{
			if (obj3 == null)
			{
				goto IL_0231;
			}
			// not recovered: Unmanaged memory load: [v78 @ X22_v3 (UnityEngine.Object)+E0]
			bool flag3 = (nint)0 == 0;
			object obj6 = !flag3;
			if (obj6 == null)
			{
				bool flag4 = Vehicles._0024RDPaOs;
				bool flag5 = !flag4;
				object obj7 = !flag5;
				if (obj7 == null)
				{
					GorillaBodyRig _3 = _0024RNniif;
					if (_0024SSeWKq(_3, out var _, out var _))
					{
						if ((object)_1 != null)
						{
							Transform transform = _1.transform;
							if ((object)transform != null)
							{
								Vector3 position = transform.position;
								// not recovered: Method not found @1963D4C
								object obj8 = default;
								if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)chestReach))
								{
									goto IL_0223;
								}
								if (_2 != null)
								{
									object obj9 = _2 + 284;
									// not recovered: Method not found @194AC94
									double num = (double)obj8 - 2.0;
									return num < 0.0;
								}
							}
						}
						goto IL_0231;
					}
				}
			}
		}
		goto IL_0223;
		IL_0223:
		return false;
		IL_0231:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000CD5")]
	[Address(RVA = "0x19ACCEC", Offset = "0x19A8CEC", Length = "0x120")]
	public bool _0024jtsSfy(out Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v43 @ X8_v5+98]
		object obj3 = 0;
		_1.x = (float)obj3;
		// not recovered: Unmanaged memory load: [v44 @ X8_v6+8]
		_1.z = 0f;
		if ((bool)_0024elugrl)
		{
			Grenade grenade = _0024elugrl;
			if ((object)_0024elugrl == null)
			{
				goto IL_01c7;
			}
			if (~(grenade._0024ZQzLCc ? 1u : 0u) == 0)
			{
				bool flag = _0024GmWiny;
				bool flag2 = !flag;
				object obj4 = !flag2;
				if (obj4 == null)
				{
					bool flag3 = Vehicles._0024RDPaOs;
					bool flag4 = !flag3;
					object obj5 = !flag4;
					if (obj5 == null)
					{
						GorillaBodyRig _2 = _0024RNniif;
						if (_0024SSeWKq(_2, out _1, out var _))
						{
							if ((object)_0024elugrl != null)
							{
								Transform transform = _0024elugrl.transform;
								if ((object)transform != null)
								{
									Vector3 position = transform.position;
									// not recovered: Method not found @1963D4C
									float num = (float)obj3;
									// not recovered: Unmanaged memory load: [A1DF18]
									float num2 = num - 0f;
									return num2 < 0f;
								}
							}
							goto IL_01c7;
						}
					}
				}
			}
		}
		return false;
		IL_01c7:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000CD6")]
	[Address(RVA = "0x19AAF3C", Offset = "0x19A6F3C", Length = "0x130")]
	public bool _0024vNvTqs(Vector3 _1)
	{
		if ((bool)_0024GmWiny)
		{
			if ((object)_0024GmWiny != null)
			{
				Transform transform = _0024GmWiny.transform;
				if ((object)transform != null)
				{
					Vector3 position = transform.position;
					object obj = _1 - _1;
					object obj3 = default;
					object obj2 = obj3 - obj3;
					object obj5 = default;
					object obj4 = obj5 - obj5;
					object obj6 = obj * obj;
					object obj7 = obj2 * obj2;
					object obj8 = obj6 + obj7;
					object obj9 = obj4 * obj4;
					object obj10 = obj9 + obj8;
					float num = chestReach;
					// not recovered: Unmanaged memory load: [A1DBC4]
					float num2 = num * 0f;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					float num3 = (float)obj10 - num2;
					return num3 < 0f;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	[Token(Token = "0x6000CD7")]
	[Address(RVA = "0x19AC610", Offset = "0x19A8610", Length = "0x144")]
	private void _0024uzOcGG(Grenade _1)
	{
		object obj = this + 248;
		obj = _1;
		// not recovered: Method not found @1833880
		float time = Time.time;
		int num = (int)((!Loadout._0024WGppCI) ? (_0024SXcpBQ - 1) : 4294967295L);
		_0024SXcpBQ = num;
		// not recovered: Unmanaged memory load: [3CD63F8]
		object _2 = 0;
		AudioClip clip = _0024JmxsHp._0024syCyPo((string)_2);
		AudioSource audioSource = _0024RgLFox;
		// not recovered: Unmanaged memory load: [A1D960]
		audioSource.PlayOneShot(clip, 0f);
		// not recovered: Unmanaged memory load: [A1DFE0]
		GunHands._0024HuNPDX(0, 0.5f, 0f);
		// not recovered: Unmanaged memory load: [A1DFE0]
		GunHands._0024HuNPDX(1, 0.5f, 0f);
		_0024NdfVvM(_1: true);
	}

	[Token(Token = "0x6000CD8")]
	[Address(RVA = "0x19AB06C", Offset = "0x19A706C", Length = "0x138")]
	private void _0024VfYQfi(int _1)
	{
		object obj = this + 248;
		object obj2 = this + 168;
		obj2 = obj;
		// not recovered: Method not found @1833880
		obj = 0;
		// not recovered: Method not found @1833880
		_ = 0;
		int num = (Loadout._0024WGppCI ? 1 : (_0024SXcpBQ + 1));
		_0024SXcpBQ = num;
		// not recovered: Unmanaged memory load: [3CD54F8]
		object _2 = 0;
		AudioClip clip = _0024JmxsHp._0024syCyPo((string)_2);
		AudioSource audioSource = _0024RgLFox;
		// not recovered: Unmanaged memory load: [A1D90C]
		audioSource.PlayOneShot(clip, 0f);
		// not recovered: Unmanaged memory load: [A1DF3C]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [A1DBBC]
		GunHands._0024HuNPDX(_1, num2, 0f);
		_0024NdfVvM(_1: false);
	}

	[Token(Token = "0x6000CD9")]
	[Address(RVA = "0x19ACE0C", Offset = "0x19A8E0C", Length = "0x148")]
	private void _0024NdfVvM(bool _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		float time = Time.time;
		float num = time + 3f;
		_0024TJShAY = num;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v71 @ X0_v7+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		if (_0024RJUPpw != null)
		{
			byte[] array = default;
			array[0] = 39;
			if (_0024RJUPpw != null)
			{
				byte[] array2 = default;
				array2[1] = (_1 ? ((byte)1) : ((byte)0));
				if (obj3 != null)
				{
					((PlayerNetwork)obj3)._0024JyIUcS(_0024RJUPpw, 2, true);
					return;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000CDA")]
	[Address(RVA = "0x19AA828", Offset = "0x19A6828", Length = "0x5D0")]
	private unsafe void _0024KhuAhM(WarNet _1, GunHands _2)
	{
		bool flag = _0024hsXKQI == null;
		Quaternion _3 = (Quaternion)0;
		Vector3 _4 = (Vector3)0;
		Quaternion _5 = (Quaternion)0;
		Vector3 _6 = (Vector3)0;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		Vector3 vector = (Vector3)0;
		WarNet warNet = _1;
		object obj3 = default;
		string text2 = default;
		string text3;
		object obj12 = default;
		NullReferenceException ex2 = default;
		NullReferenceException ex3;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD47C0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj2 = 0;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024hsXKQI).GetEnumerator();
			_5 = (Quaternion)0;
			_6 = (Vector3)0;
			obj3 = 0;
			object obj4 = 0;
			string text = text2;
			object obj5 = 0;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = default;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = enumerator4;
			Vector3 vector2 = default;
			NullReferenceException ex = (NullReferenceException)(&vector2);
			UnityEngine.Object obj8 = default;
			object obj19 = default;
			object obj21 = default;
			string text4 = default;
			while (enumerator.MoveNext())
			{
				bool flag2 = obj3 == null;
				object obj6 = !flag2;
				if (obj6 == null)
				{
					object obj7 = obj;
					// not recovered: Unmanaged memory load: [v535 @ X0_v132+DC]
					ex = (NullReferenceException)0;
					obj3 = 1;
				}
				bool flag3 = obj8;
				bool flag4 = !flag3;
				UnityEngine.Object obj9 = obj8;
				if (flag4)
				{
					continue;
				}
				bool flag5 = obj5 == null;
				object obj10 = !flag5;
				if (obj10 == null)
				{
					obj5 = 1;
				}
				object obj11 = obj2;
				// not recovered: Unmanaged memory load: [v765 @ X0_v104+98]
				ex = (NullReferenceException)0;
				RemotePlayer remotePlayer;
				if ((bool)(UnityEngine.Object)(object)ex)
				{
					bool flag6 = ex == null;
					_3 = (Quaternion)0;
					_4 = (Vector3)0;
					remotePlayer = (RemotePlayer)(object)ex;
					obj9 = obj8;
					text3 = null;
					obj12 = 0;
					enumerator = enumerator4;
					vector = (Vector3)enumerator3;
					warNet = null;
					ex2 = (NullReferenceException)(&vector2);
					if (flag6)
					{
						goto IL_098a;
					}
					RemotePlayer remotePlayer2 = ((PlayerNetwork)(object)ex)._0024AynqvE(text2);
					remotePlayer = remotePlayer2;
					GunHands gunHands = null;
				}
				else
				{
					remotePlayer = null;
				}
				bool flag7 = remotePlayer;
				bool flag8 = !flag7;
				warNet = null;
				if (!flag8)
				{
					bool flag9 = obj4 == null;
					object obj13 = !flag9;
					if (obj13 == null)
					{
						// not recovered: Unmanaged memory load: [3CD48B0]
						object obj14 = 0;
						object obj15 = obj14;
						// not recovered: Unmanaged memory load: [v937 @ X0_v120+DC]
						ex = (NullReferenceException)0;
						obj4 = 1;
					}
					bool flag10 = WarNet._0024GBSkKC(text2);
					bool flag11 = !flag10;
					object obj16 = !flag11;
					warNet = null;
					if (obj16 == null)
					{
						bool flag12 = (object)remotePlayer == null;
						_3 = (Quaternion)0;
						_4 = (Vector3)0;
						obj9 = obj8;
						text3 = null;
						obj12 = 0;
						enumerator = enumerator4;
						vector = (Vector3)enumerator3;
						warNet = null;
						ex2 = (NullReferenceException)(&vector2);
						if (flag12)
						{
							goto IL_0998;
						}
						bool flag13 = _0024SSeWKq(remotePlayer.rig, out _6, out _5);
						bool flag14 = !flag13;
						GunHands gunHands = (GunHands)(&_5);
						warNet = (WarNet)(&_6);
						if (!flag14)
						{
							bool flag15 = (object)obj8 == null;
							_3 = (Quaternion)0;
							_4 = (Vector3)0;
							gunHands = (GunHands)(&_5);
							obj9 = obj8;
							text3 = null;
							obj12 = 0;
							enumerator = enumerator4;
							vector = (Vector3)enumerator3;
							warNet = (WarNet)(&_6);
							ex2 = (NullReferenceException)(&vector2);
							if (flag15)
							{
								goto IL_09a6;
							}
							Transform transform = ((Component)obj8).transform;
							bool flag16 = (object)transform == null;
							_3 = (Quaternion)0;
							_4 = (Vector3)0;
							gunHands = (GunHands)(&_5);
							obj9 = obj8;
							text3 = null;
							obj12 = 0;
							enumerator = enumerator4;
							vector = (Vector3)enumerator3;
							warNet = null;
							ex2 = (NullReferenceException)(&vector2);
							if (!flag16)
							{
								transform.SetPositionAndRotation(_6, _5);
								object obj17 = 0;
								object obj18 = obj19;
								Quaternion quaternion = _5;
								object obj20 = obj21;
								object obj22 = 0;
								gunHands = (GunHands)(&_5);
								obj9 = obj8;
								text = text4;
								enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)_6;
								continue;
							}
							goto IL_09b4;
						}
					}
				}
				bool flag17 = (object)obj8 == null;
				_3 = (Quaternion)0;
				_4 = (Vector3)0;
				obj9 = obj8;
				text3 = null;
				obj12 = 0;
				enumerator = enumerator4;
				vector = (Vector3)enumerator3;
				ex2 = (NullReferenceException)(&vector2);
				if (!flag17)
				{
					GameObject obj23 = ((Component)obj8).gameObject;
					UnityEngine.Object.Destroy(obj23);
					obj9 = obj8;
					continue;
				}
				goto IL_097c;
			}
			// not recovered: Method not found @27AFA94
			_3 = (Quaternion)0;
			_4 = (Vector3)0;
			text3 = null;
			obj12 = 0;
			vector = (Vector3)enumerator3;
			warNet = null;
			ex2 = (NullReferenceException)(&vector2);
			ex3 = (NullReferenceException)(&vector2);
			goto IL_04ca;
		}
		goto IL_0957;
		IL_0965:
		// not recovered: Method not found @186C100
		text3 = text2;
		goto IL_097c;
		IL_098a:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_0998;
		IL_097c:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_098a;
		IL_09b4:
		NullReferenceException ex6 = new NullReferenceException();
		object obj24;
		NullReferenceException ex7;
		if ((nint)warNet == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			text3 = (string)1;
			obj24 = obj12;
		}
		else
		{
			bool flag18 = (nint)warNet != 1;
			ex7 = ex6;
			if (flag18)
			{
				goto IL_0c34;
			}
			// not recovered: Method not found @3AE3D70
			object obj25 = default;
			obj24 = obj25;
			// not recovered: Method not found @3AE3D80
			obj12 = obj25;
		}
		// not recovered: Method not found @27AFA94
		bool flag19 = obj24 == null;
		warNet = null;
		ex3 = ex2;
		if (flag19)
		{
			goto IL_04ca;
		}
		OutOfMemoryException ex8 = new OutOfMemoryException();
		warNet = null;
		ex7 = (NullReferenceException)(object)ex8;
		goto IL_0c34;
		IL_0c34:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0957:
		ex3 = new NullReferenceException();
		goto IL_0965;
		IL_04ca:
		bool flag20 = text3 == null;
		object obj26 = !flag20;
		text2 = text3;
		if (obj26 == null)
		{
			object obj27 = this + 248;
			UnityEngine.Object obj9 = (UnityEngine.Object)obj27;
			bool flag21 = obj3 == null;
			object obj28 = !flag21;
			if (obj28 == null)
			{
			}
			if (!obj9)
			{
				return;
			}
			bool flag22 = (object)_1 == null;
			text2 = text3;
			warNet = null;
			if (!flag22)
			{
				bool flag23 = (byte)(~(_1._0024nperMt ? 1u : 0u)) != 0;
				warNet = null;
				if (flag23)
				{
					// not recovered: Unmanaged memory load: [3CD48A0]
					obj9 = (UnityEngine.Object)0;
					nint num = (nint)obj9;
					// not recovered: Unmanaged memory load: [v850 @ X0_v42 (Il2CppClass<UnityEngine.Object>)+98]
					object obj29 = 0;
					// not recovered: Unmanaged memory load: [v925 @ X8_v22+10]
					object obj30 = 0 & 0x80000000L;
					bool flag24 = obj30 == null;
					object obj31 = !flag24;
					warNet = null;
					if (obj31 == null)
					{
						bool flag25 = Traitors._0024RNniif;
						bool flag26 = !flag25;
						object obj32 = !flag26;
						warNet = null;
						if (obj32 == null)
						{
							// not recovered: Unmanaged memory load: [3CD54E0]
							obj9 = (UnityEngine.Object)0;
							nint num2 = (nint)obj9;
							// not recovered: Unmanaged memory load: [v852 @ X0_v49 (Il2CppClass<UnityEngine.Object>)+98]
							object obj33 = 0;
							// not recovered: Unmanaged memory load: [v977 @ X8_v28+8]
							bool flag27 = (nint)0 == 0;
							object obj34 = !flag27;
							warNet = null;
							if (obj34 == null)
							{
								bool flag28 = SpawnShield._0024TuhcKq;
								bool flag29 = !flag28;
								object obj35 = !flag29;
								warNet = null;
								if (obj35 == null)
								{
									bool flag30 = Vehicles._0024RDPaOs;
									bool flag31 = !flag30;
									object obj36 = !flag31;
									warNet = null;
									if (obj36 == null)
									{
										bool flag32 = _1._0024dqzlqp != _0024aPKuAz;
										warNet = null;
										if (!flag32)
										{
											GorillaBodyRig _7 = _0024RNniif;
											bool flag33 = _0024SSeWKq(_7, out _4, out _3);
											bool flag34 = !flag33;
											GunHands gunHands = (GunHands)(&_3);
											warNet = (WarNet)(&_4);
											if (!flag34)
											{
												bool flag35 = obj27 == null;
												gunHands = (GunHands)(&_3);
												text2 = text3;
												warNet = (WarNet)(&_4);
												if (!flag35)
												{
													Transform transform2 = ((Component)obj27).transform;
													bool flag36 = (object)transform2 == null;
													gunHands = (GunHands)(&_3);
													text2 = text3;
													warNet = null;
													if (!flag36)
													{
														transform2.SetPositionAndRotation(_4, _3);
														float time = Time.time;
														bool flag37 = time < _0024TJShAY;
														warNet = null;
														if (!flag37)
														{
															_0024NdfVvM(_1: true);
															warNet = (WarNet)1;
														}
														float time2 = Time.time;
														float num3 = time2 - _0024kVuhMs;
														if ((double)num3 < 0.5 || !_0024tHdztJ(_4))
														{
															return;
														}
														bool flag38 = obj27 == null;
														object obj17 = 0;
														object obj37 = default;
														object obj18 = obj37;
														Quaternion quaternion = _3;
														object obj38 = default;
														object obj20 = obj38;
														object obj22 = 0;
														gunHands = (GunHands)(&_3);
														text2 = text3;
														string text5 = default;
														string text = text5;
														vector = _4;
														if (!flag38)
														{
															GameObject obj39 = ((Component)obj27).gameObject;
															UnityEngine.Object.Destroy(obj39);
															_0024GmWiny = null;
															// not recovered: Method not found @1833880
															_0024NdfVvM(_1: false);
															_0024mrOedJ(_4);
															return;
														}
													}
												}
												goto IL_0957;
											}
										}
									}
								}
							}
						}
					}
				}
				bool flag39 = obj27 == null;
				text2 = text3;
				if (!flag39)
				{
					GameObject obj40 = ((Component)obj27).gameObject;
					UnityEngine.Object.Destroy(obj40);
					_0024GmWiny = null;
					// not recovered: Method not found @1833880
					_0024NdfVvM(_1: false);
					return;
				}
			}
			goto IL_0957;
		}
		goto IL_0965;
		IL_09a6:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_09b4;
		IL_0998:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_09a6;
	}

	[Token(Token = "0x6000CDB")]
	[Address(RVA = "0x19ACF54", Offset = "0x19A8F54", Length = "0x6F8")]
	private unsafe bool _0024tHdztJ(Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD5520]
		bool flag = false;
		bool value = ((bool*)(flag ? 1 : 0))->m_value;
		// not recovered: Unmanaged memory load: [v76 @ X0_v3 (System.Boolean)+98]
		object obj = 0;
		bool flag2 = obj == null;
		float num2 = default;
		float num = num2;
		float num4 = default;
		double num3 = num4;
		Vector3 vector = _1;
		UnityEngine.Object obj6 = default;
		object obj9 = default;
		List<System.__Canon>.Enumerator enumerator3 = default;
		nint num6 = default;
		if (!flag2)
		{
			// not recovered: Unmanaged memory load: [3CD47C0]
			string text = (string)0;
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)obj).GetEnumerator();
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj2 = 0;
			num = num2;
			object obj3 = 0;
			List<System.__Canon>.Enumerator enumerator2 = enumerator3;
			object obj4 = 10604544;
			List<System.__Canon>.Enumerator enumerator4 = default;
			while (true)
			{
				bool flag3 = enumerator4.MoveNext();
				object obj11;
				if (flag3)
				{
					bool flag4 = obj3 == null;
					object obj5 = !flag4;
					if (obj5 == null)
					{
						nint num5 = (nint)text;
						// not recovered: Unmanaged memory load: [v392 @ X0_v110 (Il2CppClass<System.String>)+DC]
						obj4 = 0;
						obj3 = 1;
					}
					if (!obj6)
					{
						continue;
					}
					UnityEngine.Object obj8;
					if ((object)obj6 != null)
					{
						bool flag5 = ((TestDummy)obj6)._0024ZMneaX;
						bool flag6 = !flag5;
						object obj7 = !flag6;
						if (obj7 != null)
						{
							continue;
						}
						Transform transform = ((Component)obj6).transform;
						bool flag7 = (object)transform == null;
						obj8 = null;
						obj9 = 0;
						num6 = unchecked((nint)null);
						enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator4);
						if (!flag7)
						{
							Vector3 position = transform.position;
							object obj10 = obj2;
							// not recovered: Unmanaged memory load: [v559 @ stack_-A8_v2 (UnityEngine.Object)+2C]
							double num7 = 0.0;
							// not recovered: Unmanaged memory load: [v1129 @ X8_v62+98]
							obj4 = 0;
							// not recovered: Unmanaged memory load: [v348 @ X8_v61+1C]
							double num8 = 0.0;
							// not recovered: Unmanaged memory load: [v559 @ stack_-A8_v2 (UnityEngine.Object)+2C]
							double num9 = num8 * 0.0;
							double num10 = num9;
							// not recovered: Unmanaged memory load: [A1D90C]
							double num11 = num10 * 0.0;
							num4 += (float)num11;
							// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
							float num12 = num4;
							// not recovered: Unmanaged memory load: [A1D998]
							if (!(num12 < 0f))
							{
								continue;
							}
							// not recovered: Unmanaged memory load: [v348 @ X8_v61+18]
							num11 = 0.0;
							// not recovered: Unmanaged memory load: [v559 @ stack_-A8_v2 (UnityEngine.Object)+2C]
							double num13 = 0.0;
							// not recovered: Unmanaged memory load: [v348 @ X8_v61+20]
							double num14 = num13 * 0.0;
							// not recovered: Unmanaged memory load: [v559 @ stack_-A8_v2 (UnityEngine.Object)+2C]
							double num15 = 0.0;
							// not recovered: Unmanaged memory load: [v348 @ X8_v61+18]
							double num16 = num15 * 0.0;
							double num17 = num14;
							// not recovered: Unmanaged memory load: [A1D90C]
							double num18 = num17 * 0.0;
							double num19 = num16;
							// not recovered: Unmanaged memory load: [A1D90C]
							num7 = num19 * 0.0;
							float num20 = num + (float)num18;
							double num21 = (double)enumerator2 + num7;
							num = bumpRange;
							double num22 = (double)_1 - num21;
							float num23 = num2 - num20;
							double num24 = num22 * num22;
							float num25 = num23 * num23;
							enumerator2 = (List<System.__Canon>.Enumerator)((double)num25 + num24);
							num4 = bumpRange * bumpRange;
							if (enumerator2 >= (object)num4)
							{
								continue;
							}
							vector = (Vector3)enumerator2;
							obj11 = 4;
							goto IL_0fef;
						}
					}
					else
					{
						NullReferenceException ex = new NullReferenceException();
						obj8 = null;
						obj9 = 0;
						num6 = unchecked((nint)null);
						enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator4);
						NullReferenceException ex2 = new NullReferenceException();
						NullReferenceException ex3 = new NullReferenceException();
					}
					NullReferenceException ex4 = new NullReferenceException();
					vector = (Vector3)enumerator2;
					NullReferenceException ex5 = new NullReferenceException();
					num3 = num4;
					obj6 = obj8;
					flag = flag3;
					break;
				}
				vector = (Vector3)enumerator2;
				obj11 = 5;
				goto IL_0fef;
				IL_0fef:
				// not recovered: Method not found @277284C
				num6 = unchecked((nint)null);
				enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator4);
				object obj12 = (object)(&enumerator4);
				goto IL_0f39;
			}
		}
		NullReferenceException ex6 = new NullReferenceException();
		NullReferenceException ex7 = new NullReferenceException();
		NullReferenceException ex8;
		if (num6 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj6 = (UnityEngine.Object)1;
		}
		else
		{
			bool flag8 = num6 != 1;
			ex8 = ex7;
			if (flag8)
			{
				goto IL_128a;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj13 = default;
			obj9 = obj13;
		}
		num4 = (float)num3;
		object obj14 = 0;
		object obj15 = enumerator3;
		if (enumerator3 != (List<System.__Canon>.Enumerator)(object)0)
		{
			object obj16 = obj15;
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj17 = 0;
			// not recovered: Unmanaged memory load: [v897 @ X8_v10+126]
			object obj18 = 0;
			// not recovered: Unmanaged memory load: [v897 @ X8_v10+126]
			if ((nint)0 == 0)
			{
				goto IL_0e8d;
			}
			// not recovered: Unmanaged memory load: [v897 @ X8_v10+90]
			object obj19 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1094 @ X10_v10-8]
				if (0 == (nint)obj17)
				{
					break;
				}
				obj18--;
				obj19 += 16;
				if ((nint)obj18 != 1)
				{
					continue;
				}
				goto IL_0e8d;
			}
			object obj20 = obj16 + obj19;
			object obj21 = obj20 + 304;
			goto IL_12bd;
		}
		goto IL_1361;
		IL_1361:
		bool flag9 = obj9 == null;
		object obj22 = !flag9;
		num3 = num4;
		if (obj22 == null)
		{
			bool flag10 = (object)obj6 == null;
			object obj23 = !flag10;
			object obj12 = obj9;
			if (obj23 == null)
			{
				object obj24 = obj14 & 1;
				bool flag11 = obj24 == null;
				object obj25 = !flag11;
				if (obj25 == null)
				{
					flag = false;
				}
				return flag;
			}
			goto IL_0f39;
		}
		goto IL_0f50;
		IL_128a:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_12bd:
		// not recovered: Unmanaged memory load: [v1124 @ X0_v14+8]
		num6 = 0;
		// not recovered: Indirect call: [v1124 @ X0_v14] (should have been resolved before IL gen)
		goto IL_1361;
		IL_0f50:
		OutOfMemoryException ex9 = new OutOfMemoryException();
		ex8 = (NullReferenceException)(object)ex9;
		goto IL_128a;
		IL_0f39:
		// not recovered: Method not found @186C100
		num3 = num4;
		goto IL_0f50;
		IL_0e8d:
		// not recovered: Method not found @186D9C8
		object obj26 = 0;
		goto IL_12bd;
	}

	[Token(Token = "0x6000CDC")]
	[Address(RVA = "0x19AD7D8", Offset = "0x19A97D8", Length = "0x44")]
	private bool _0024ShfDgI(Vector3 _1, Vector3 _2)
	{
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		// not recovered: Unmanaged memory load: [A1D998]
		object obj = default;
		if ((nint)obj < 0)
		{
			object obj2 = _1 - _2;
			object obj4 = default;
			object obj5 = default;
			object obj3 = obj4 - obj5;
			object obj6 = obj2 * obj2;
			object obj7 = obj3 * obj3;
			object obj8 = obj6 + obj7;
			float num = bumpRange * bumpRange;
			float num2 = (float)obj8 - num;
			return num2 < 0f;
		}
		return false;
	}

	[Token(Token = "0x6000CDD")]
	[Address(RVA = "0x19AD81C", Offset = "0x19A981C", Length = "0x17C")]
	private void _0024hcGdgG(string _1, bool _2)
	{
		bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024hsXKQI).TryGetValue((System.__Canon)(object)_1, out System.__Canon value);
		if (_2)
		{
			bool flag2 = (UnityEngine.Object)(object)value;
			bool flag3 = !flag2;
			object obj = !flag3;
			if (obj == null && (bool)grenadePrefab)
			{
				// not recovered: Unmanaged memory load: [3CD63D8]
				object obj2 = 0;
				// not recovered: Method not found @1F3ACEC
				Grenade grenade = default;
				grenade._0024jFwhUY();
				grenade._0024QJlLSZ();
				((Dictionary<System.__Canon, System.__Canon>)(object)_0024hsXKQI)[(System.__Canon)(object)_1] = (System.__Canon)(object)grenade;
			}
		}
		else
		{
			if ((bool)(UnityEngine.Object)(object)value)
			{
				GameObject obj3 = ((Component)(object)value).gameObject;
				UnityEngine.Object.Destroy(obj3);
			}
			bool flag4 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024hsXKQI).Remove((System.__Canon)(object)_1);
		}
	}

	[Token(Token = "0x6000CDE")]
	[Address(RVA = "0x19AC754", Offset = "0x19A8754", Length = "0xE0")]
	private static string _0024QeoCGI()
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

	[Token(Token = "0x6000CDF")]
	[Address(RVA = "0x19A9FE8", Offset = "0x19A5FE8", Length = "0x26C")]
	private void _0024PfbHKe()
	{
		List<Grenade> list = _0024SiGtmZ;
		if (_0024SiGtmZ != null)
		{
			int num = list._size;
			if (list._size < 1)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD47C0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj2 = 0;
			object obj3 = 0;
			object obj4 = 0;
			int _ = default;
			while (_0024SiGtmZ != null)
			{
				num--;
				System.__Canon _Canon = ((List<System.__Canon>)(object)_0024SiGtmZ)[num];
				bool flag = obj3 == null;
				object obj5 = !flag;
				if (obj5 == null)
				{
					object obj6 = obj;
					// not recovered: Unmanaged memory load: [v385 @ X0_v38+DC]
					list = (List<Grenade>)0;
					obj3 = 1;
				}
				if ((bool)(UnityEngine.Object)(object)_Canon)
				{
					if (_Canon == null)
					{
						break;
					}
					float time = Time.time;
					float num2 = time;
					// not recovered: Unmanaged memory load: [v382 @ X0_v9 (System.__Canon)+50]
					float num3 = num2 - 0f;
					// not recovered: Unmanaged memory load: [v382 @ X0_v9 (System.__Canon)+34]
					float num4 = 0f - num3;
					if (!(num4 > 0f))
					{
						Transform transform = ((Component)(object)_Canon).transform;
						if ((object)transform == null)
						{
							break;
						}
						Vector3 position = transform.position;
						if (_0024SiGtmZ == null)
						{
							break;
						}
						((List<System.__Canon>)(object)_0024SiGtmZ).RemoveAt(num);
						GameObject obj7 = ((Component)(object)_Canon).gameObject;
						UnityEngine.Object.Destroy(obj7);
						// not recovered: Unmanaged memory load: [v382 @ X0_v9 (System.__Canon)+38]
						_0024vzitZb((Vector3)num4, (string)0, 1f, -1);
						bool flag2 = obj4 == null;
						object obj8 = !flag2;
						if (obj8 == null)
						{
							obj4 = 1;
						}
						object obj9 = obj2;
						// not recovered: Unmanaged memory load: [v458 @ X0_v26+98]
						list = (List<Grenade>)0;
						if ((bool)(UnityEngine.Object)(object)list)
						{
							byte[] array = _0024RJUPpw;
							if (_0024RJUPpw == null)
							{
								break;
							}
							array[0] = 18;
							list = (List<Grenade>)(object)_0024RJUPpw;
							if (_0024RJUPpw == null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v382 @ X0_v9 (System.__Canon)+40]
							int num5 = 0;
							_0024HcQjCV(_0024RJUPpw, ref _, (Vector3)num4);
							if (list == null)
							{
								break;
							}
							((PlayerNetwork)(object)list)._0024JyIUcS(_0024RJUPpw, _, true);
						}
					}
				}
				else
				{
					if (_0024SiGtmZ == null)
					{
						break;
					}
					((List<System.__Canon>)(object)_0024SiGtmZ).RemoveAt(num);
				}
				if (num <= 0)
				{
					return;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000CE0")]
	[Address(RVA = "0x19AA254", Offset = "0x19A6254", Length = "0x474")]
	private unsafe void _0024NkCgHN()
	{
		bool flag = _0024tRPqjr == null;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		float num = 0f;
		System.__Canon _Canon2 = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = default;
		System.__Canon _Canon3;
		object obj7 = default;
		NullReferenceException ex = default;
		object obj19;
		nint num2 = default;
		NullReferenceException ex2;
		if (!flag)
		{
			// not recovered: Method not found @26BEC84
			object obj = default;
			if (obj == null)
			{
				return;
			}
			List<string> list = _0024bpjWMs;
			bool flag2 = _0024bpjWMs == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			num = 0f;
			num2 = unchecked((nint)null);
			if (!flag2)
			{
				int size = list._size;
				int version = list._version + 1;
				list._size = 0;
				list._version = version;
				bool flag3 = list._size < 1;
				num2 = unchecked((nint)null);
				if (!flag3)
				{
					Array.Clear(list._items, 0, list._size);
					num2 = unchecked((nint)null);
				}
				bool flag4 = _0024tRPqjr == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				num = 0f;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [3CD4DA8]
					object obj2 = 0;
					Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024tRPqjr).GetEnumerator();
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj3 = 0;
					object obj4 = 0;
					System.__Canon _Canon = _Canon2;
					enumerator3 = enumerator4;
					object obj5 = default;
					object obj8 = default;
					while (enumerator.MoveNext())
					{
						num = Time.time;
						if (obj5 == null)
						{
							goto IL_07c4;
						}
						// not recovered: Unmanaged memory load: [v747 @ stack_-78+18]
						_Canon = (System.__Canon)0;
						float num3 = num;
						// not recovered: Unmanaged memory load: [v747 @ stack_-78+18]
						bool flag5 = num3 < 0f;
						enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num;
						if (flag5)
						{
							continue;
						}
						bool flag6 = obj4 == null;
						object obj6 = !flag6;
						if (obj6 == null)
						{
							obj4 = 1;
						}
						// not recovered: Unmanaged memory load: [v747 @ stack_-78+10]
						System.__Canon _Canon4;
						Vector3 vector;
						string text;
						if ((bool)(UnityEngine.Object)0)
						{
							// not recovered: Unmanaged memory load: [v747 @ stack_-78+10]
							bool flag7 = (nint)0 == 0;
							// not recovered: Unmanaged memory load: [v747 @ stack_-78+10]
							text = (string)0;
							_Canon3 = null;
							enumerator = enumerator4;
							obj7 = 0;
							ex = (NullReferenceException)(&enumerator);
							num2 = unchecked((nint)null);
							if (flag7)
							{
								goto IL_085a;
							}
							// not recovered: Unmanaged memory load: [v747 @ stack_-78+10]
							Transform transform = ((Component)0).transform;
							bool flag8 = (object)transform == null;
							// not recovered: Unmanaged memory load: [v747 @ stack_-78+10]
							text = (string)0;
							_Canon3 = null;
							enumerator = enumerator4;
							obj7 = 0;
							ex = (NullReferenceException)(&enumerator);
							num2 = unchecked((nint)null);
							if (flag8)
							{
								goto IL_0868;
							}
							Vector3 position = transform.position;
							obj8 = obj8;
							_Canon4 = _Canon;
							vector = (Vector3)num;
						}
						else
						{
							object obj9 = obj3;
							// not recovered: Unmanaged memory load: [v840 @ X8_v30+98]
							object obj10 = 0;
							vector = (Vector3)obj10;
							// not recovered: Unmanaged memory load: [v841 @ X8_v31+4]
							_Canon4 = (System.__Canon)0;
							// not recovered: Unmanaged memory load: [v841 @ X8_v31+8]
							obj8 = 0;
						}
						// not recovered: Unmanaged memory load: [v747 @ stack_-78+10]
						bool flag9 = (UnityEngine.Object)0;
						// not recovered: Unmanaged memory load: [v747 @ stack_-78+10]
						UnityEngine.Object obj11 = (UnityEngine.Object)0;
						if (flag9)
						{
							// not recovered: Unmanaged memory load: [v747 @ stack_-78+10]
							bool flag10 = (nint)0 == 0;
							// not recovered: Unmanaged memory load: [v747 @ stack_-78+10]
							text = (string)0;
							_Canon3 = null;
							enumerator = enumerator4;
							obj7 = 0;
							ex = (NullReferenceException)(&enumerator);
							num2 = unchecked((nint)null);
							if (flag10)
							{
								goto IL_083e;
							}
							// not recovered: Unmanaged memory load: [v528 @ X0_v63 (UnityEngine.Object)+38]
							text = (string)0;
						}
						else
						{
							text = null;
						}
						// not recovered: Unmanaged memory load: [v747 @ stack_-78+10]
						bool flag11 = (UnityEngine.Object)0;
						bool flag12 = !flag11;
						enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num;
						num2 = unchecked((nint)null);
						if (!flag12)
						{
							// not recovered: Unmanaged memory load: [v747 @ stack_-78+10]
							bool flag13 = (nint)0 == 0;
							_Canon3 = null;
							enumerator = enumerator4;
							obj7 = 0;
							ex = (NullReferenceException)(&enumerator);
							num2 = unchecked((nint)null);
							if (flag13)
							{
								goto IL_084c;
							}
							// not recovered: Unmanaged memory load: [v747 @ stack_-78+10]
							GameObject obj12 = ((Component)0).gameObject;
							UnityEngine.Object.Destroy(obj12);
							_0024vzitZb(vector, text, 1f, -1);
							_Canon = _Canon4;
							enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)vector;
							size = -1;
							num2 = (nint)text;
						}
						List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024bpjWMs;
						bool flag14 = _0024bpjWMs == null;
						_Canon3 = null;
						enumerator = enumerator4;
						obj7 = 0;
						num = (float)enumerator3;
						ex = (NullReferenceException)(&enumerator);
						if (!flag14)
						{
							System.__Canon[] items = list2._items;
							object obj13 = obj2;
							int version2 = list2._version + 1;
							list2._version = version2;
							bool flag15 = list2._items == null;
							_Canon3 = null;
							enumerator = enumerator4;
							obj7 = 0;
							num = (float)enumerator3;
							ex = (NullReferenceException)(&enumerator);
							if (!flag15)
							{
								version2 = list2._size;
								bool flag16 = list2._size < items.Length;
								object obj14 = !flag16;
								if (obj14 == null)
								{
									int size2 = list2._size + 1;
									list2._size = size2;
									bool flag17 = list2._size < items.Length;
									object obj15 = !flag17;
									_Canon3 = null;
									enumerator = enumerator4;
									obj7 = 0;
									ex = (NullReferenceException)(&enumerator);
									if (obj15 == null)
									{
										object obj16 = list2._items + list2._size;
										object obj17 = obj16 + 32;
										obj17 = _Canon2;
										// not recovered: Method not found @1833880
										continue;
									}
									goto IL_087e;
								}
								// not recovered: Unmanaged memory load: [v280 @ X9_v17+38]
								object obj18 = 0;
								// not recovered: Unmanaged memory load: [v724 @ X8_v29+58]
								size = 0;
								((List<System.__Canon>)(object)_0024bpjWMs).AddWithResize(_Canon2);
								continue;
							}
						}
						goto IL_0821;
					}
					// not recovered: Method not found @27AFA94
					_Canon3 = null;
					enumerator = enumerator4;
					obj7 = 0;
					ex = (NullReferenceException)(&enumerator);
					num2 = unchecked((nint)null);
					ex2 = (NullReferenceException)(&enumerator);
					obj19 = 10;
					goto IL_0af7;
				}
			}
		}
		goto IL_080b;
		IL_083e:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_084c;
		IL_082f:
		// not recovered: Method not found @186C100
		goto IL_083e;
		IL_087e:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		object obj20;
		IndexOutOfRangeException ex5;
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			_Canon3 = (System.__Canon)1;
			obj20 = obj7;
		}
		else
		{
			bool flag18 = num2 != 1;
			ex5 = ex4;
			if (flag18)
			{
				goto IL_0ad4;
			}
			// not recovered: Method not found @3AE3D70
			object obj21 = default;
			obj20 = obj21;
			// not recovered: Method not found @3AE3D80
			obj7 = obj21;
		}
		// not recovered: Method not found @27AFA94
		bool flag19 = obj20 == null;
		object obj22 = !flag19;
		if (obj22 == null)
		{
			num2 = unchecked((nint)null);
			ex2 = ex;
			obj19 = 0;
			goto IL_0af7;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		num2 = unchecked((nint)null);
		ex5 = (IndexOutOfRangeException)(object)ex6;
		goto IL_0ad4;
		IL_080b:
		NullReferenceException ex7 = new NullReferenceException();
		_Canon3 = _Canon2;
		goto IL_0821;
		IL_0821:
		ex2 = new NullReferenceException();
		goto IL_082f;
		IL_07f5:
		NullReferenceException ex8 = new NullReferenceException();
		System.__Canon _Canon5;
		_Canon2 = _Canon5;
		goto IL_080b;
		IL_0ad4:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0af7:
		bool flag20 = _Canon3 == null;
		object obj23 = !flag20;
		num = (float)enumerator3;
		if (obj23 == null)
		{
			if ((nint)obj19 != 10)
			{
				bool flag21 = obj19 == null;
				object obj24 = !flag21;
				if (obj24 != null)
				{
					return;
				}
			}
			bool flag22 = _0024bpjWMs == null;
			_Canon2 = _Canon3;
			num = (float)enumerator3;
			if (flag22)
			{
				goto IL_080b;
			}
			List<System.__Canon>.Enumerator enumerator5 = ((List<System.__Canon>)(object)_0024bpjWMs).GetEnumerator();
			// not recovered: Unmanaged memory load: [3CD63D0]
			object obj25 = 0;
			List<System.__Canon>.Enumerator enumerator6 = default;
			while (enumerator6.MoveNext())
			{
				bool flag23 = _0024tRPqjr == null;
				_Canon5 = null;
				obj7 = 0;
				num = (float)enumerator3;
				ex = (NullReferenceException)(&enumerator6);
				num2 = unchecked((nint)null);
				if (!flag23)
				{
					int size = (int)obj25;
					bool flag24 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024tRPqjr).Remove((System.__Canon)null);
					continue;
				}
				goto IL_07f5;
			}
			// not recovered: Method not found @277284C
			_Canon3 = null;
			obj7 = 0;
			num = (float)enumerator3;
			ex = (NullReferenceException)(&enumerator6);
			num2 = unchecked((nint)null);
			ex2 = (NullReferenceException)(&enumerator6);
		}
		goto IL_082f;
		IL_0868:
		NullReferenceException ex9 = new NullReferenceException();
		enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num;
		goto IL_087e;
		IL_07c4:
		NullReferenceException ex10 = new NullReferenceException();
		_Canon5 = null;
		enumerator = enumerator4;
		obj7 = 0;
		ex = (NullReferenceException)(&enumerator);
		num2 = unchecked((nint)null);
		goto IL_07f5;
		IL_085a:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_0868;
		IL_084c:
		NullReferenceException ex12 = new NullReferenceException();
		goto IL_085a;
	}

	[Token(Token = "0x6000CE1")]
	[Address(RVA = "0x19ADC4C", Offset = "0x19A9C4C", Length = "0x550")]
	public void _0024vtNQVp(string _1, byte[] _2, int _3)
	{
		string key;
		Vector3 vector2 = default;
		double num3;
		Grenade grenade = default;
		string key2;
		if (_2 != null)
		{
			int _5 = default;
			int num = default;
			if (_2[0] != 17)
			{
				if (_2[0] != 18)
				{
					if (_2[0] == 39 && _3 >= 2)
					{
						object obj = _2[1] - 1;
						bool _4 = obj == null;
						_0024hcGdgG(_1, _4);
					}
					return;
				}
				if (_3 < 14)
				{
					return;
				}
				Vector3 vector = _0024BctpaZ(_2, ref _5);
				string text = num.ToString();
				// not recovered: Unmanaged memory load: [3CD5F98]
				object obj2 = 0;
				key = _1 + (string)obj2 + text;
				if (_0024tRPqjr != null)
				{
					if (!((Dictionary<System.__Canon, System.__Canon>)(object)_0024tRPqjr).TryGetValue((System.__Canon)(object)key, out System.__Canon value))
					{
						if (_0024uJNaVh._0024GeBMpQ(_1, vector2, 90f))
						{
							bool flag = Minefield._0024vPtqoV(vector2);
							bool flag2 = !flag;
							object obj3 = !flag2;
							if (obj3 != null || _0024uJNaVh._0024uZnmHc(_1))
							{
								goto IL_0753;
							}
							return;
						}
						return;
					}
					if (value != null)
					{
						// not recovered: Unmanaged memory load: [v100 @ stack_-88_v5 (System.__Canon)+10]
						if (!(UnityEngine.Object)0)
						{
							goto IL_0243;
						}
						if (value != null)
						{
							// not recovered: Unmanaged memory load: [v100 @ stack_-88_v5 (System.__Canon)+10]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v100 @ stack_-88_v5 (System.__Canon)+10]
								GameObject obj4 = ((Component)0).gameObject;
								UnityEngine.Object.Destroy(obj4);
								goto IL_0243;
							}
						}
					}
				}
			}
			else
			{
				if (_3 < 42 || !grenadePrefab)
				{
					return;
				}
				Vector3 vector3 = _0024BctpaZ(_2, ref _5);
				Vector3 vector4 = _0024BctpaZ(_2, ref _5);
				Vector3 vector5 = _0024BctpaZ(_2, ref _5);
				float num2 = _0024hbDqkQ(_2, ref _5);
				bool flag3 = num2 < 0f;
				num3 = 0.0;
				if (!flag3)
				{
					bool flag4 = !((double)num2 > 12.0);
					num3 = num2;
					if (!flag4)
					{
						num3 = 12.0;
					}
				}
				if (!_0024uJNaVh._0024GeBMpQ(_1, vector2, 25f) || !_0024uJNaVh._0024uZnmHc(_1))
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CD4D50]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v671 @ X8_v16+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [3CD6428]
				object obj8 = 0;
				// not recovered: Method not found @1F3AF14
				if ((object)grenade != null)
				{
					object obj9 = grenade + 56;
					obj9 = _1;
					// not recovered: Method not found @1833880
					grenade._0024lyJEQS = _2[1];
					grenade._0024GpYhQV = true;
					grenade._0024QJlLSZ();
					grenade._0024zfiBVV(vector2, vector2, (float)num3);
					string text2 = num.ToString();
					// not recovered: Unmanaged memory load: [3CD5F98]
					object obj10 = 0;
					key2 = _1 + (string)obj10 + text2;
					if (_0024tRPqjr != null)
					{
						// not recovered: Unmanaged memory load: [3CD6418]
						object obj11 = 0;
						if (!((Dictionary<System.__Canon, System.__Canon>)(object)_0024tRPqjr).TryGetValue((System.__Canon)(object)key2, out System.__Canon value2))
						{
							goto IL_05f2;
						}
						if (value2 != null)
						{
							// not recovered: Unmanaged memory load: [v69 @ stack_-80_v5 (System.__Canon)+10]
							if (!(UnityEngine.Object)0)
							{
								goto IL_05f2;
							}
							if (value2 != null)
							{
								// not recovered: Unmanaged memory load: [v69 @ stack_-80_v5 (System.__Canon)+10]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v69 @ stack_-80_v5 (System.__Canon)+10]
									GameObject obj12 = ((Component)0).gameObject;
									UnityEngine.Object.Destroy(obj12);
									goto IL_05f2;
								}
							}
						}
					}
				}
			}
		}
		goto IL_0779;
		IL_0243:
		if (_0024tRPqjr != null)
		{
			bool flag5 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024tRPqjr).Remove((System.__Canon)(object)key);
			goto IL_0753;
		}
		goto IL_0779;
		IL_05f2:
		// not recovered: Unmanaged memory load: [3CD6430]
		object obj13 = 0;
		object obj14 = new object();
		if (obj14 != null)
		{
			object obj15 = obj14 + 16;
			obj15 = grenade;
			// not recovered: Method not found @1833880
			float time = Time.time;
			double num4 = num3 + (double)time;
			double num5 = num4 + 1.5;
			if (_0024tRPqjr != null)
			{
				((Dictionary<System.__Canon, System.__Canon>)(object)_0024tRPqjr)[(System.__Canon)(object)key2] = (System.__Canon)obj14;
				return;
			}
		}
		goto IL_0779;
		IL_0779:
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
		IL_0753:
		_0024vzitZb(vector2, _1, 1f, -1);
	}

	[Token(Token = "0x6000CE2")]
	[Address(RVA = "0x19AE278", Offset = "0x19AA278", Length = "0x204")]
	public void _0024oIdQbG(Transform _1)
	{
		if (!explosionPrefab || !_1)
		{
			return;
		}
		GameObject gameObject = default;
		if ((object)_1 != null)
		{
			Vector3 position = _1.position;
			Vector3 forward = _1.forward;
			// not recovered: Unmanaged memory load: [3CD4D50]
			object obj = 0;
			object obj2 = default;
			double num = (double)obj2 * 2.5;
			object obj3 = obj;
			// not recovered: Unmanaged memory load: [v293 @ X8_v9+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CD6440]
			object obj5 = 0;
			double num2 = (double)obj2 + num;
			// not recovered: Method not found @1F3AF14
			if ((object)gameObject != null)
			{
				Transform transform = gameObject.transform;
				if ((object)transform != null)
				{
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj6 = 0;
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					object obj7 = obj6;
					// not recovered: Unmanaged memory load: [v300 @ X8_v13+98]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v302 @ X8_v14+C]
					Vector3 localScale = (Vector3)(0 * num2);
					transform.localScale = localScale;
					// not recovered: Unmanaged memory load: [3CD6438]
					object obj9 = 0;
					// not recovered: Method not found @1E8B618
					object obj10 = default;
					if (obj10 != null)
					{
						// not recovered: Unmanaged memory load: [v262 @ X0_v21+18]
						object obj11 = 0;
						// not recovered: Unmanaged memory load: [v262 @ X0_v21+18]
						if ((nint)0 < (nint)1)
						{
							goto IL_02b3;
						}
						object obj12 = obj10 + 32;
						object obj13 = 0;
						ParticleSystem.LightsModule lightsModule = default;
						while (true)
						{
							bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11);
							object obj14 = !flag;
							if (obj14 != null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v278 @ X22_v7+v276 @ X21_v10*8]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v278 @ X22_v7+v276 @ X21_v10*8]
								ParticleSystem.LightsModule lights = ((ParticleSystem)0).lights;
								lightsModule.enabled = false;
								// not recovered: Unmanaged memory load: [v262 @ X0_v21+18]
								obj11 = 0;
								obj13++;
								object obj15 = obj13;
								// not recovered: Unmanaged memory load: [v262 @ X0_v21+18]
								if ((nint)obj15 < 0)
								{
									continue;
								}
								goto IL_02b3;
							}
							goto IL_02cb;
						}
						goto IL_02d9;
					}
				}
			}
		}
		goto IL_02cb;
		IL_02cb:
		NullReferenceException ex = new NullReferenceException();
		goto IL_02d9;
		IL_02d9:
		throw new IndexOutOfRangeException();
		IL_02b3:
		UnityEngine.Object.Destroy(gameObject, 1f);
	}

	[Token(Token = "0x6000CE3")]
	[Address(RVA = "0x19AD64C", Offset = "0x19A964C", Length = "0x18C")]
	public void _0024mrOedJ(Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		string _2 = _0024QeoCGI();
		_0024vzitZb(_1, _2, 1f, -1);
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v81 @ X0_v8+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		if (_0024RJUPpw != null)
		{
			byte[] array = default;
			array[0] = 18;
			if (_0024RJUPpw != null)
			{
				byte[] array2 = default;
				array2[1] = 255;
				int _3 = default;
				_0024HcQjCV(_0024RJUPpw, ref _3, _1);
				if (obj3 != null)
				{
					((PlayerNetwork)obj3)._0024JyIUcS(_0024RJUPpw, _3, true);
					return;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000CE4")]
	[Address(RVA = "0x19AD998", Offset = "0x19A9998", Length = "0x2B4")]
	public void _0024vzitZb(Vector3 _1, string _2, float _3 = 1f, int _4 = -1)
	{
		Minefield._0024cxPApg(_1);
		_0024GaJVSw(_1, _3);
		_0024uJNaVh._0024oyNJyG(_1, radius);
		Collider[] array = Physics.OverlapSphere(_1, radius, -261, QueryTriggerInteraction.Ignore);
		if (array == null)
		{
			goto IL_0235;
		}
		object obj = array.Length;
		if (array.Length >= 1)
		{
			object obj2 = 0;
			object obj3 = 0;
			while (true)
			{
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
				object obj4 = !flag;
				if (obj4 != null)
				{
					break;
				}
				object obj5 = (object)array + obj2;
				// not recovered: Unmanaged memory load: [v189 @ X8_v14+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v189 @ X8_v14+20]
					Rigidbody attachedRigidbody = ((Collider)0).attachedRigidbody;
					bool flag2 = obj3 == null;
					object obj6 = !flag2;
					if (obj6 == null)
					{
						obj3 = 1;
					}
					if ((bool)attachedRigidbody)
					{
						if ((object)attachedRigidbody == null)
						{
							goto IL_0235;
						}
						bool isKinematic = attachedRigidbody.isKinematic;
						bool flag3 = !isKinematic;
						object obj7 = !flag3;
						if (obj7 == null)
						{
							float explosionRadius = radius;
							// not recovered: Unmanaged memory load: [A1D90C]
							attachedRigidbody.AddExplosionForce(12f, _1, explosionRadius, 0f, ForceMode.Impulse);
						}
					}
					obj = array.Length;
					obj2++;
					if ((nint)obj2 < array.Length)
					{
						continue;
					}
					goto IL_01db;
				}
				goto IL_0235;
			}
			goto IL_0243;
		}
		goto IL_01db;
		IL_01db:
		WarCorpse._0024fJNimQ(_1, radius);
		WarNet._0024DmMfRY(_2, _1, radius, damage);
		Vehicles._0024lugBig(_2, _1, radius, damage, _4);
		_0024jGStAE(_1);
		return;
		IL_0235:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0243;
		IL_0243:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000CE5")]
	[Address(RVA = "0x19AE47C", Offset = "0x19AA47C", Length = "0x5F4")]
	public void _0024GaJVSw(Vector3 _1, float _2)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6448]
		object obj2 = 0;
		_0024MsqrlU(_1, _2);
		_0024yytmMM(_1);
		GameObject gameObject = new GameObject((string)obj2);
		gameObject._002Ector((string)obj2);
		// not recovered: Unmanaged memory load: [3CD6458]
		object obj3 = 0;
		// not recovered: Method not found @1E8AC94
		Component component = default;
		Transform transform = component.transform;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj4 = 0;
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [v298 @ X8_v6+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v299 @ X8_v7+18]
		double num = 0.0 * 0.5;
		Vector3 position = _1 + num;
		transform.position = position;
		((Light)component).type = LightType.Point;
		((Light)component).color = (Color)1.0;
		float num2 = (((Light)component).range = flashRange * _2);
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		float num4 = (((Light)component).intensity = num2 * flashIntensity);
		((Light)component).renderMode = LightRenderMode.ForceVertex;
		((Light)component).shadows = LightShadows.None;
		GameObject gameObject2 = component.gameObject;
		// not recovered: Unmanaged memory load: [3CD6450]
		object obj7 = 0;
		// not recovered: Method not found @1E8AC94
		if ((bool)explosionClip)
		{
			Camera main = Camera.main;
			object obj8 = default;
			GameObject gameObject3 = new GameObject((string)obj8);
			// not recovered: Unmanaged memory load: [3CD6460]
			obj8 = 0;
			Transform transform2 = gameObject3.transform;
			transform2.position = _1;
			// not recovered: Unmanaged memory load: [3CD4888]
			object obj9 = 0;
			// not recovered: Method not found @1E8AC94
			AudioSource audioSource = default;
			audioSource.clip = explosionClip;
			audioSource.spatialBlend = 1f;
			audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
			float minDistance = _2 * 6f;
			audioSource.minDistance = minDistance;
			audioSource.maxDistance = 500f;
			audioSource.dopplerLevel = 0f;
			audioSource.volume = explosionVolume;
			// not recovered: Unmanaged memory load: [A1DCFC]
			nint num6 = 0;
			// not recovered: Unmanaged memory load: [A1E02C]
			float num7 = UnityEngine.Random.Range(num6, 0f);
			float num8 = _2 + -1f;
			float num9 = num8;
			// not recovered: Unmanaged memory load: [A1DEB0]
			float num10 = num9 * 0f;
			float num11 = num10 + 1f;
			float pitch = num7 / num11;
			audioSource.pitch = pitch;
			Acoustics._0024ZYTqWZ(audioSource);
			bool flag = main;
			bool flag2 = !flag;
			float num12 = 0f;
			if (!flag2)
			{
				Transform transform3 = main.transform;
				Vector3 position2 = transform3.position;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
				// not recovered: Unmanaged memory load: [A1DEB0]
				num12 = 0f;
			}
			audioSource.PlayDelayed(num12);
			float length = explosionClip.length;
			float num13 = num12 + length;
			num4 = num13 + 0.5f;
			UnityEngine.Object.Destroy(gameObject3, num4);
		}
		object obj10 = 6;
		object obj11 = 0;
		object obj12 = 0;
		Vector3 _4 = default;
		do
		{
			Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
			object obj13 = obj4;
			// not recovered: Unmanaged memory load: [v427 @ X8_v15+98]
			object obj14 = 0;
			bool flag3 = obj11 == null;
			object obj15 = !flag3;
			if (obj15 == null)
			{
				obj11 = 1;
			}
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			// not recovered: Unmanaged memory load: [v432 @ X8_v16+18]
			nint num14 = 0;
			// not recovered: Unmanaged memory load: [A1DB10]
			object obj16 = num14 * 0;
			Vector3 origin = _1 + obj16;
			float maxDistance = radius * 0.5f;
			if (Physics.Raycast(origin, (Vector3)num4, out var hitInfo, maxDistance, 1, QueryTriggerInteraction.Ignore))
			{
				Collider collider = hitInfo.collider;
				bool flag4 = obj12 == null;
				object obj17 = !flag4;
				if (obj17 == null)
				{
					obj12 = 1;
				}
				Surface _3 = GunFX._0024OAQeyG(collider);
				GunFX._0024XwbUjA((Vector3)hitInfo, _4, _3);
				num4 = (float)hitInfo;
			}
			obj10--;
		}
		while ((nint)obj10 != 1);
	}

	[Token(Token = "0x6000CE6")]
	[Address(RVA = "0x19AEE4C", Offset = "0x19AAE4C", Length = "0x590")]
	public unsafe void _0024MsqrlU(Vector3 _1, float _2)
	{
		if (!explosionPrefab)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4D50]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v94 @ X8_v7+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD6440]
		object obj4 = 0;
		Vector3 vector = (Vector3)obj3;
		// not recovered: Unmanaged memory load: [v95 @ X8_v8+4]
		object obj5 = 0;
		object obj6 = obj4;
		// not recovered: Unmanaged memory load: [v95 @ X8_v8+8]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v95 @ X8_v8+C]
		float num = 0f;
		// not recovered: Method not found @1F3AF14
		GameObject gameObject = default;
		bool flag = (object)gameObject == null;
		IEnumerator enumerator = null;
		GameObject obj8 = explosionPrefab;
		Vector3 vector3 = default;
		Vector3 vector2 = vector3;
		Vector3 vector5 = default;
		Vector3 vector4 = vector5;
		float num3 = default;
		float num2 = num3;
		float num4 = _2;
		object obj40 = default;
		OutOfMemoryException ex5 = default;
		object obj43;
		QueryTriggerInteraction queryTriggerInteraction;
		object obj41;
		object obj27 = default;
		if (!flag)
		{
			Transform transform = gameObject.transform;
			bool flag2 = (object)transform == null;
			enumerator = null;
			obj6 = 0;
			obj8 = gameObject;
			vector2 = vector3;
			vector4 = vector5;
			num2 = num3;
			num4 = _2;
			if (!flag2)
			{
				Vector3 localScale = transform.localScale;
				Vector3 localScale2 = vector3 * _2;
				transform.localScale = localScale2;
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj9 = 0;
				object obj10 = obj9;
				// not recovered: Unmanaged memory load: [v509 @ X8_v24+98]
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [v510 @ X8_v25+18]
				nint num5 = 0;
				// not recovered: Unmanaged memory load: [A1DB10]
				object obj12 = num5 * 0;
				// not recovered: Unmanaged memory load: [v510 @ X8_v25+1C]
				nint num6 = 0;
				// not recovered: Unmanaged memory load: [A1DB10]
				object obj13 = num6 * 0;
				// not recovered: Unmanaged memory load: [v510 @ X8_v25+20]
				nint num7 = 0;
				// not recovered: Unmanaged memory load: [A1DB10]
				object obj14 = num7 * 0;
				// not recovered: Unmanaged memory load: [3CD48D8]
				object obj15 = 0;
				num4 = fireRoom * _2;
				object obj16 = obj15;
				vector2 = vector3 + obj12;
				vector4 = vector5 + obj13;
				float num8 = num3 + (float)obj14;
				// not recovered: Unmanaged memory load: [v519 @ X0_v42+DC]
				obj4 = 0;
				Vector3 origin = vector2;
				// not recovered: Unmanaged memory load: [v510 @ X8_v25+24]
				bool flag3 = Physics.Raycast(origin, (Vector3)0, out var _, num4, 1, QueryTriggerInteraction.Ignore);
				object obj17 = obj9;
				// not recovered: Unmanaged memory load: [v544 @ X8_v26+98]
				object obj18 = 0;
				Vector3 vector6;
				if (flag3)
				{
					// not recovered: Unmanaged memory load: [v413 @ X8_v27+20]
					num3 = 0f;
					object obj19 = default;
					float num9 = num4 - (float)obj19;
					// not recovered: Unmanaged memory load: [v413 @ X8_v27+18]
					object obj20 = default;
					vector5 = (Vector3)(0 * obj20);
					// not recovered: Unmanaged memory load: [v413 @ X8_v27+20]
					num2 = 0f * num9;
					vector6 = vector5;
					vector3 = (Vector3)num9;
				}
				else
				{
					vector3 = (Vector3)obj18;
					// not recovered: Unmanaged memory load: [v413 @ X8_v27+8]
					num2 = 0f;
					vector6 = (Vector3)obj18;
					num3 = num8;
					vector5 = vector4;
				}
				Transform transform2 = gameObject.transform;
				bool flag4 = (object)transform2 == null;
				enumerator = null;
				object obj21 = 0;
				queryTriggerInteraction = QueryTriggerInteraction.Ignore;
				num = num4;
				// not recovered: Unmanaged memory load: [v510 @ X8_v25+2C]
				obj7 = 0;
				// not recovered: Unmanaged memory load: [v510 @ X8_v25+28]
				obj5 = 0;
				// not recovered: Unmanaged memory load: [v510 @ X8_v25+24]
				vector = (Vector3)0;
				obj6 = 0;
				obj8 = gameObject;
				if (!flag4)
				{
					Vector3 position = transform2.position;
					num3 = num2 + num3;
					vector3 = vector6 + vector3;
					Vector3 vector7 = default;
					vector5 = vector7 + vector5;
					transform2.position = vector3;
					Transform transform3 = gameObject.transform;
					bool flag5 = (object)transform3 == null;
					enumerator = null;
					obj21 = 0;
					queryTriggerInteraction = QueryTriggerInteraction.Ignore;
					num = num4;
					// not recovered: Unmanaged memory load: [v510 @ X8_v25+2C]
					obj7 = 0;
					// not recovered: Unmanaged memory load: [v510 @ X8_v25+28]
					obj5 = 0;
					vector = vector6;
					obj6 = 0;
					obj8 = gameObject;
					if (!flag5)
					{
						IEnumerator enumerator2 = transform3.GetEnumerator();
						bool flag6 = enumerator2 == null;
						queryTriggerInteraction = QueryTriggerInteraction.Ignore;
						vector = vector6;
						object obj22 = default;
						obj4 = (object)(&obj22);
						if (flag6)
						{
							goto IL_08f3;
						}
						// not recovered: Unmanaged memory load: [3CD4D10]
						object obj23 = 0;
						// not recovered: Unmanaged memory load: [3CD4D20]
						object obj24 = 0;
						// not recovered: Unmanaged memory load: [3CD6468]
						object obj25 = 0;
						object obj26 = obj27;
						QueryTriggerInteraction queryTriggerInteraction2 = QueryTriggerInteraction.Ignore;
						Vector3 vector8 = vector6;
						float num10 = num3;
						Vector3 vector9 = vector5;
						Vector3 vector10 = vector3;
						IEnumerator enumerator3 = enumerator2;
						Transform transform4 = default;
						object obj36 = default;
						object obj42;
						while (true)
						{
							nint num11 = (nint)enumerator3;
							// not recovered: Unmanaged memory load: [v806 @ X8_v32 (Il2CppClass<System.Collections.IEnumerator>)+126]
							obj4 = 0;
							// not recovered: Unmanaged memory load: [v806 @ X8_v32 (Il2CppClass<System.Collections.IEnumerator>)+126]
							if ((nint)0 == 0)
							{
								goto IL_0549;
							}
							// not recovered: Unmanaged memory load: [v806 @ X8_v32 (Il2CppClass<System.Collections.IEnumerator>)+90]
							object obj28 = (nint)0 + (nint)8;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v867 @ X10_v30-8]
								if (0 == (nint)obj23)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v806 @ X8_v32 (Il2CppClass<System.Collections.IEnumerator>)+126]
								obj4 = -1;
								obj26 = obj28 + 16;
								bool flag7 = (nint)obj4 != 1;
								obj28 = obj26;
								if (flag7)
								{
									continue;
								}
								goto IL_0549;
							}
							obj4 = obj28;
							object obj29 = num11 + obj28;
							object obj30 = obj29 + 304;
							obj26 = obj28;
							queryTriggerInteraction = queryTriggerInteraction2;
							goto IL_0d09;
							IL_065a:
							// not recovered: Method not found @186D9C8
							queryTriggerInteraction = QueryTriggerInteraction.Ignore;
							goto IL_0d9b;
							IL_0d9b:
							// not recovered: Unmanaged memory load: [v999 @ X0_v64+8]
							obj6 = 0;
							// not recovered: Indirect call: [v999 @ X0_v64] (should have been resolved before IL gen)
							if ((object)transform4 != null)
							{
								obj6 = obj24;
								nint num12 = (nint)transform4;
								// not recovered: Unmanaged memory load: [v1006 @ X8_v41 (Il2CppClass<UnityEngine.Transform>)+128]
								obj26 = 0;
								// not recovered: Unmanaged memory load: [v294 @ X1_v10+128]
								obj4 = 0;
								// not recovered: Unmanaged memory load: [v1006 @ X8_v41 (Il2CppClass<UnityEngine.Transform>)+128]
								nint num13 = 0;
								// not recovered: Unmanaged memory load: [v294 @ X1_v10+128]
								bool flag8 = num13 < 0;
								object obj31 = !flag8;
								object obj32 = ~obj31;
								if (obj32 == null)
								{
									// not recovered: Unmanaged memory load: [v1006 @ X8_v41 (Il2CppClass<UnityEngine.Transform>)+A8]
									nint num14 = 0;
									// not recovered: Unmanaged memory load: [v294 @ X1_v10+128]
									object obj33 = num14 + 0;
									// not recovered: Unmanaged memory load: [v1030 @ X8_v44-8]
									if (0 == (nint)obj6)
									{
										Vector3 position2 = transform4.position;
										vector5 = vector9 - vector7;
										num3 = num10 - num2;
										vector3 = (transform4.position = vector10 - vector6);
										if (HeadsetSettings._0024TuhcKq)
										{
											string text = transform4.name;
											bool flag9 = text == (string)obj25;
											bool flag10 = !flag9;
											queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
											if (!flag10)
											{
												GameObject gameObject2 = transform4.gameObject;
												bool flag11 = (object)gameObject2 == null;
												queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
												vector8 = vector6;
												num10 = num3;
												vector9 = vector5;
												vector10 = vector3;
												obj6 = 0;
												if (flag11)
												{
													goto IL_0b06;
												}
												gameObject2.SetActive(value: false);
												queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
											}
										}
										bool flag12 = enumerator2 == null;
										object obj34 = !flag12;
										obj27 = obj26;
										vector = vector6;
										queryTriggerInteraction2 = queryTriggerInteraction;
										vector8 = vector6;
										num10 = num3;
										vector9 = vector5;
										vector10 = vector3;
										enumerator3 = enumerator2;
										if (obj34 != null)
										{
											continue;
										}
										goto IL_08f3;
									}
								}
								InvalidCastException ex = new InvalidCastException();
							}
							NullReferenceException ex2 = new NullReferenceException();
							goto IL_0af8;
							IL_0af8:
							NullReferenceException ex3 = new NullReferenceException();
							goto IL_0b06;
							IL_0549:
							// not recovered: Method not found @186D9C8
							queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
							goto IL_0d09;
							IL_0d09:
							// not recovered: Unmanaged memory load: [v882 @ X0_v57+8]
							obj6 = 0;
							// not recovered: Indirect call: [v882 @ X0_v57] (should have been resolved before IL gen)
							object obj35 = obj36 & 1;
							bool flag13 = obj35 == null;
							obj27 = obj26;
							vector = vector8;
							num3 = num10;
							vector5 = vector9;
							vector3 = vector10;
							if (flag13)
							{
								break;
							}
							if (enumerator2 == null)
							{
								goto IL_0af8;
							}
							nint num15 = (nint)enumerator2;
							// not recovered: Unmanaged memory load: [v888 @ X8_v37 (Il2CppClass<System.Collections.IEnumerator>)+126]
							obj4 = 0;
							// not recovered: Unmanaged memory load: [v888 @ X8_v37 (Il2CppClass<System.Collections.IEnumerator>)+126]
							if ((nint)0 == 0)
							{
								goto IL_065a;
							}
							// not recovered: Unmanaged memory load: [v888 @ X8_v37 (Il2CppClass<System.Collections.IEnumerator>)+90]
							object obj37 = (nint)0 + (nint)8;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v972 @ X10_v25-8]
								if (0 == (nint)obj23)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v888 @ X8_v37 (Il2CppClass<System.Collections.IEnumerator>)+126]
								obj4 = -1;
								obj26 = obj37 + 16;
								bool flag14 = (nint)obj4 != 1;
								obj37 = obj26;
								if (flag14)
								{
									continue;
								}
								goto IL_065a;
							}
							obj4 = obj37 + 1;
							object obj38 = num15 + obj4;
							object obj39 = obj38 + 304;
							obj26 = obj37;
							goto IL_0d9b;
							IL_0b06:
							NullReferenceException ex4 = new NullReferenceException();
							obj27 = obj26;
							obj40 = 0;
							ex5 = null;
							obj41 = (object)(&obj22);
							obj42 = (object)(&enumerator);
							obj21 = 0;
							num = num4;
							// not recovered: Unmanaged memory load: [v510 @ X8_v25+2C]
							obj7 = 0;
							// not recovered: Unmanaged memory load: [v510 @ X8_v25+28]
							obj5 = 0;
							vector = vector8;
							num3 = num10;
							vector5 = vector9;
							vector3 = vector10;
							obj8 = gameObject;
							goto IL_0b93;
						}
						obj40 = 0;
						ex5 = null;
						obj41 = (object)(&obj22);
						obj42 = (object)(&enumerator);
						obj21 = 0;
						num = num4;
						// not recovered: Unmanaged memory load: [v510 @ X8_v25+2C]
						obj7 = 0;
						// not recovered: Unmanaged memory load: [v510 @ X8_v25+28]
						obj5 = 0;
						obj8 = gameObject;
						obj43 = 7;
						goto IL_0e9d;
					}
				}
			}
		}
		goto IL_0b93;
		IL_0a07:
		// not recovered: Method not found @186D9C8
		queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
		goto IL_0e5b;
		IL_0e5b:
		// not recovered: Unmanaged memory load: [v725 @ X0_v15+8]
		obj6 = 0;
		// not recovered: Indirect call: [v725 @ X0_v15] (should have been resolved before IL gen)
		goto IL_0e0f;
		IL_0ba1:
		OutOfMemoryException ex6 = new OutOfMemoryException();
		goto IL_0baf;
		IL_08f3:
		throw new NullReferenceException();
		IL_0e9d:
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj44 = 0;
		obj6 = obj44;
		// not recovered: Method not found @1833984
		object obj45 = default;
		obj41 = obj45;
		if (obj45 == null)
		{
			goto IL_0e0f;
		}
		object obj46 = obj45;
		// not recovered: Unmanaged memory load: [v642 @ X8_v14+126]
		obj4 = 0;
		// not recovered: Unmanaged memory load: [v642 @ X8_v14+126]
		if ((nint)0 == 0)
		{
			goto IL_0a07;
		}
		// not recovered: Unmanaged memory load: [v642 @ X8_v14+90]
		object obj47 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v707 @ X10_v8-8]
			if (0 == (nint)obj44)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v642 @ X8_v14+126]
			obj4 = -1;
			obj27 = obj47 + 16;
			bool flag15 = (nint)obj4 != 1;
			obj47 = obj27;
			if (flag15)
			{
				continue;
			}
			goto IL_0a07;
		}
		obj4 = obj47;
		object obj48 = obj46 + obj47;
		object obj49 = obj48 + 304;
		obj27 = obj47;
		goto IL_0e5b;
		IL_0baf:
		// not recovered: Method not found @186C100
		if ((nint)obj6 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj40 = 1;
		}
		else
		{
			if ((nint)obj6 != 1)
			{
				// not recovered: Method not found @15D4910
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj50 = default;
			ex5 = (OutOfMemoryException)obj50;
		}
		obj43 = 0;
		goto IL_0e9d;
		IL_0b93:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_0ba1;
		IL_0e0f:
		bool flag16 = ex5 == null;
		object obj51 = !flag16;
		if (obj51 != null)
		{
			goto IL_0ba1;
		}
		bool flag17 = obj40 == null;
		object obj52 = !flag17;
		ex6 = ex5;
		if (obj52 == null)
		{
			if ((nint)obj43 != 7)
			{
				bool flag18 = obj43 == null;
				object obj53 = !flag18;
				if (obj53 != null)
				{
					return;
				}
			}
			UnityEngine.Object.Destroy(obj8, 9f);
			return;
		}
		goto IL_0baf;
	}

	[Token(Token = "0x6000CE7")]
	[Address(RVA = "0x19AF3DC", Offset = "0x19AB3DC", Length = "0x55C")]
	private void _0024yytmMM(Vector3 _1)
	{
		if (!scorchPrefab)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v95 @ X8_v5+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v97 @ X8_v6+18]
		float num = 0f;
		// not recovered: Unmanaged memory load: [A1DF3C]
		float num2 = num * 0f;
		Vector3 origin = _1 + num2;
		// not recovered: Unmanaged memory load: [v97 @ X8_v6+24]
		if (!Physics.Raycast(origin, (Vector3)0, out var hitInfo, 2f, 1, QueryTriggerInteraction.Ignore))
		{
			return;
		}
		// not recovered: Unmanaged memory load: [A1D90C]
		if ((nint)0 < (nint)0)
		{
			return;
		}
		object obj4 = obj;
		object obj6 = default;
		object obj5 = 0 - obj6;
		// not recovered: Unmanaged memory load: [v309 @ X8_v8+98]
		object obj7 = 0;
		Vector3 upwards = default;
		Vector3 forward = default;
		Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
		float num3 = UnityEngine.Random.Range(0f, 360f);
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v330 @ X8_v11+98]
		object obj9 = 0;
		Quaternion quaternion2 = Quaternion.Internal_AngleAxis(num3, in forward);
		// not recovered: Unmanaged memory load: [v97 @ X8_v6+24]
		float num4 = 0f * num3;
		// not recovered: Unmanaged memory load: [v315 @ X8_v9+20]
		nint num5 = 0;
		// not recovered: Unmanaged memory load: [v97 @ X8_v6+24]
		object obj10 = num5 * 0;
		// not recovered: Unmanaged memory load: [v97 @ X8_v6+24]
		nint num6 = 0;
		// not recovered: Unmanaged memory load: [v333 @ X8_v12+48]
		object obj11 = num6 * 0;
		// not recovered: Unmanaged memory load: [v315 @ X8_v9+18]
		nint num7 = 0;
		// not recovered: Unmanaged memory load: [v97 @ X8_v6+24]
		object obj12 = num7 * 0;
		// not recovered: Unmanaged memory load: [v97 @ X8_v6+24]
		nint num8 = 0;
		// not recovered: Unmanaged memory load: [v333 @ X8_v12+50]
		object obj13 = num8 * 0;
		// not recovered: Unmanaged memory load: [v97 @ X8_v6+24]
		object obj14 = obj5 * 0;
		// not recovered: Unmanaged memory load: [v97 @ X8_v6+24]
		nint num9 = 0;
		// not recovered: Unmanaged memory load: [v97 @ X8_v6+24]
		object obj15 = num9 * 0;
		// not recovered: Unmanaged memory load: [v315 @ X8_v9+20]
		float num10 = 0f * num3;
		float num11 = num4 + (float)obj10;
		// not recovered: Unmanaged memory load: [v315 @ X8_v9+18]
		nint num12 = 0;
		// not recovered: Unmanaged memory load: [v333 @ X8_v12+50]
		object obj16 = num12 * 0;
		// not recovered: Unmanaged memory load: [v315 @ X8_v9+20]
		nint num13 = 0;
		// not recovered: Unmanaged memory load: [v333 @ X8_v12+50]
		object obj17 = num13 * 0;
		object obj18 = obj11 + obj12;
		float num14 = (float)obj5 * num3;
		// not recovered: Unmanaged memory load: [v315 @ X8_v9+18]
		float num15 = 0f * num3;
		object obj19 = obj13 + obj14;
		// not recovered: Unmanaged memory load: [v315 @ X8_v9+20]
		nint num16 = 0;
		// not recovered: Unmanaged memory load: [v333 @ X8_v12+48]
		object obj20 = num16 * 0;
		// not recovered: Unmanaged memory load: [v333 @ X8_v12+50]
		object obj21 = obj5 * 0;
		float num17 = (float)obj15 - num10;
		// not recovered: Unmanaged memory load: [v315 @ X8_v9+18]
		nint num18 = 0;
		// not recovered: Unmanaged memory load: [v333 @ X8_v12+48]
		object obj22 = num18 * 0;
		// not recovered: Unmanaged memory load: [v333 @ X8_v12+48]
		object obj23 = obj5 * 0;
		float num19 = (float)obj16 + num11;
		float num20 = num14 + (float)obj18;
		object obj24 = obj20 + obj19;
		float num21 = num17 - (float)obj22;
		float num22 = num19 - (float)obj23;
		float num23 = num20 - (float)obj17;
		float num24 = (float)obj24 - num15;
		float num25 = num21 - (float)obj21;
		// not recovered: Unmanaged memory load: [A1DC74]
		float num26 = UnityEngine.Random.Range(3f, 0f);
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		float num27 = num26;
		// not recovered: Unmanaged memory load: [v333 @ X8_v12+48]
		forward = (Vector3)0;
		System.__Canon _Canon = null;
		float num38 = default;
		object obj30 = default;
		UnityEngine.Object obj35 = default;
		while (true)
		{
			object obj25 = obj;
			// not recovered: Unmanaged memory load: [v415 @ X8_v18+98]
			object obj26 = 0;
			float num28 = (float)_Canon * 1.1190927E+09f;
			Quaternion quaternion3 = Quaternion.Internal_AngleAxis(num28, in forward);
			float num29 = num25 * num28;
			float num30 = num22 * num21;
			object obj27 = obj;
			// not recovered: Unmanaged memory load: [v425 @ X8_v20+98]
			object obj28 = 0;
			float num31 = num29 + num30;
			float num32 = num23;
			// not recovered: Unmanaged memory load: [v418 @ X8_v19+50]
			float num33 = num32 * 0f;
			float num34 = num24;
			// not recovered: Unmanaged memory load: [v418 @ X8_v19+48]
			float num35 = num34 * 0f;
			float num36 = num33 + num31;
			Quaternion quaternion4 = (Quaternion)(num36 - num35);
			// not recovered: Unmanaged memory load: [v272 @ X8_v21+3C]
			Vector3 vector = quaternion4 * (Vector3)0;
			float num37 = (float)quaternion4 * num38;
			float num39 = num37;
			// not recovered: Unmanaged memory load: [v97 @ X8_v6+28]
			float num40 = num39 * 0f;
			float num41 = (float)hitInfo + num40;
			object obj29 = obj30 * 0;
			Vector3 vector2 = (Vector3)(0 - obj30);
			Vector3 origin2 = (Vector3)(num41 + obj29);
			// not recovered: Unmanaged memory load: [A1DF3C]
			float num43;
			if (Physics.Raycast(origin2, vector2, out var _, 0f, 1, QueryTriggerInteraction.Ignore))
			{
				float num42 = num38;
				num43 = num27;
			}
			else
			{
				float num42 = num27 * 0.5f;
				float num44 = num42;
				// not recovered: Unmanaged memory load: [A1D960]
				if (num44 < 0f)
				{
					break;
				}
				num43 = num42;
				_Canon = (System.__Canon)4294967295L;
			}
			System.__Canon _Canon2 = (System.__Canon)(_Canon + 1);
			bool flag = (nint)_Canon < 3;
			num27 = num43;
			// not recovered: Unmanaged memory load: [v418 @ X8_v19+48]
			forward = (Vector3)0;
			num21 = (float)vector2;
			_Canon = _Canon2;
			if (flag)
			{
				continue;
			}
			Queue<GameObject> queue = _0024vNOBie;
			bool flag2 = _0024vNOBie == null;
			float num45 = num43;
			UnityEngine.Object obj31;
			if (!flag2)
			{
				Queue<GameObject> queue2 = _0024vNOBie;
				obj31 = null;
				while (true)
				{
					queue = (Queue<GameObject>)queue2._size;
					flag = queue2._size < maxScorches;
					num45 = num43;
					if (!flag)
					{
						bool flag3 = obj31;
						bool flag4 = !flag3;
						object obj32 = !flag4;
						num45 = num43;
						if (obj32 == null)
						{
							bool flag5 = _0024vNOBie == null;
							num45 = num43;
							_Canon2 = (System.__Canon)(object)obj31;
							if (flag5)
							{
								break;
							}
							System.__Canon _Canon3 = ((Queue<System.__Canon>)(object)_0024vNOBie).Dequeue();
							queue = _0024vNOBie;
							bool flag6 = _0024vNOBie == null;
							object obj33 = !flag6;
							num45 = num43;
							_Canon2 = _Canon3;
							queue2 = _0024vNOBie;
							obj31 = (UnityEngine.Object)(object)_Canon3;
							if (obj33 == null)
							{
								break;
							}
							continue;
						}
					}
					bool flag7 = obj31;
					bool flag8 = !flag7;
					object obj34 = !flag8;
					if (obj34 == null)
					{
						// not recovered: Unmanaged memory load: [3CD5098]
						queue = (Queue<GameObject>)0;
						// not recovered: Method not found @1F3ACEC
						obj31 = obj35;
					}
					bool flag9 = (object)obj31 == null;
					_Canon2 = (System.__Canon)(object)obj31;
					if (flag9)
					{
						break;
					}
					Transform transform = ((GameObject)obj31).transform;
					bool flag10 = (object)transform == null;
					_Canon2 = (System.__Canon)(object)obj31;
					if (flag10)
					{
						break;
					}
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					float num46 = (float)obj30 * num45;
					Vector3 vector3 = (Vector3)(hitInfo + num46);
					transform.SetPositionAndRotation(vector3, (Quaternion)num22);
					Transform transform2 = ((GameObject)obj31).transform;
					bool flag11 = (object)transform2 == null;
					num45 = (float)vector3;
					queue = (Queue<GameObject>)10604544;
					_Canon2 = (System.__Canon)(object)obj31;
					if (flag11)
					{
						break;
					}
					object obj36 = obj;
					// not recovered: Unmanaged memory load: [v617 @ X8_v28+98]
					queue = (Queue<GameObject>)0;
					float num42 = num43 * (float)queue._array;
					float num47 = num43;
					// not recovered: Unmanaged memory load: [v559 @ X8_v24 (System.Collections.Generic.Queue`1<UnityEngine.GameObject>)+C]
					Vector3 vector4 = (transform2.localScale = (Vector3)(num47 * 0));
					bool flag12 = _0024vNOBie == null;
					num45 = (float)vector4;
					_Canon2 = (System.__Canon)(object)obj31;
					if (flag12)
					{
						break;
					}
					((Queue<System.__Canon>)(object)_0024vNOBie).Enqueue((System.__Canon)(object)obj31);
					return;
				}
			}
			obj31 = (UnityEngine.Object)(object)_Canon2;
			throw new NullReferenceException();
		}
	}

	[Token(Token = "0x6000CE8")]
	[Address(RVA = "0x19AEA70", Offset = "0x19AAA70", Length = "0x3DC")]
	private void _0024jGStAE(Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD5520]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v82 @ X0_v3+98]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v85 @ X8_v5+18]
		int num = 0;
		// not recovered: Unmanaged memory load: [v85 @ X8_v5+18]
		if ((nint)0 < (nint)1)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj5 = 0;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		float num3 = default;
		float num2 = num3;
		object obj6 = 0;
		object obj7 = 0;
		double num4 = 1.0;
		// not recovered: Unmanaged memory load: [A1DBB4]
		float num5 = 0f;
		object obj15 = default;
		object obj17 = default;
		Vector3 vector2 = default;
		object obj29 = default;
		object obj30 = default;
		float num25 = default;
		do
		{
			object obj8 = obj;
			// not recovered: Unmanaged memory load: [v359 @ X8_v12+98]
			object obj9 = 0;
			num--;
			System.__Canon _Canon = ((List<System.__Canon>)obj9)[num];
			bool flag = obj6 == null;
			object obj10 = !flag;
			if (obj10 == null)
			{
				obj6 = 1;
			}
			if (!(UnityEngine.Object)(object)_Canon)
			{
				continue;
			}
			bool flag2 = ((TestDummy)(object)_Canon)._0024ZMneaX;
			bool flag3 = !flag2;
			object obj11 = !flag3;
			if (obj11 != null)
			{
				continue;
			}
			Transform transform = ((Component)(object)_Canon).transform;
			Vector3 position = transform.position;
			object obj12 = obj5;
			// not recovered: Unmanaged memory load: [v524 @ X8_v16+98]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [v527 @ X8_v17+18]
			object obj14 = 0 * obj15;
			// not recovered: Unmanaged memory load: [v527 @ X8_v17+20]
			nint num6 = 0;
			// not recovered: Unmanaged memory load: [v416 @ X0_v9 (System.__Canon)+2C]
			object obj16 = num6 * 0;
			float num7 = (float)obj14 * (float)obj17;
			// not recovered: Unmanaged memory load: [A1D90C]
			object obj18 = obj16 * 0;
			float num8 = num5 + num7;
			float num9 = num2 + (float)obj18;
			float num10 = num8 - (float)_1;
			float num11 = num9 - num3;
			float num12 = num10 * num10;
			Vector3 vector = (Vector3)(num11 * num11);
			// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
			num5 = (float)vector + num12;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			bool flag4 = vector2 >= (object)radius;
			num2 = num7;
			if (flag4)
			{
				continue;
			}
			Vector3 vector3 = vector2;
			// not recovered: Unmanaged memory load: [A1DE08]
			double num16;
			if (vector3 > (object)0)
			{
				bool flag5 = obj7 == null;
				object obj19 = !flag5;
				Vector3 vector4 = (Vector3)num8;
				if (obj19 == null)
				{
					vector4 = (Vector3)num8;
					obj7 = 1;
				}
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				float num13 = num10;
				// not recovered: Unmanaged memory load: [A1DE08]
				float num14 = num13 / 0f;
				float num15 = num14 * 0f;
				Vector3 start = _1 + num15;
				bool flag6 = Physics.Linecast(start, vector4, 1, QueryTriggerInteraction.Ignore);
				bool flag7 = !flag6;
				object obj20 = !flag7;
				object obj21 = ~obj20;
				num16 = ((obj21 != null) ? 1.0 : 0.25);
				num8 = (float)vector4;
				num4 = 1.0;
			}
			else
			{
				num16 = 1.0;
			}
			float num17 = (float)vector2 / radius;
			vector = (Vector3)(1.0 - (double)num17);
			float num18 = (float)vector * damage;
			num2 = (float)vector * num18;
			num5 = num2 * (float)num16;
			if (!((double)num5 < num4))
			{
				Vector3 vector5 = vector2;
				// not recovered: Unmanaged memory load: [A1DBB4]
				float num20;
				if (vector5 > (object)0)
				{
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					float num19 = num10;
					// not recovered: Unmanaged memory load: [A1DBB4]
					num20 = num19 / 0f;
				}
				else
				{
					object obj22 = obj5;
					// not recovered: Unmanaged memory load: [v663 @ X8_v24+98]
					object obj23 = 0;
					// not recovered: Unmanaged memory load: [v664 @ X8_v25+18]
					num20 = 0f;
				}
				if (vector < (object)0 || vector > (object)num4)
				{
				}
				object obj24 = obj5;
				// not recovered: Unmanaged memory load: [v705 @ X8_v21+98]
				object obj25 = 0;
				// not recovered: Unmanaged memory load: [v707 @ X8_v22+18]
				nint num21 = 0;
				// not recovered: Unmanaged memory load: [v707 @ X8_v22+18]
				object obj26 = num21 + 0;
				// not recovered: Unmanaged memory load: [v707 @ X8_v22+20]
				nint num22 = 0;
				// not recovered: Unmanaged memory load: [v707 @ X8_v22+20]
				object obj27 = num22 + 0;
				object obj28 = obj26 * obj29;
				float num23 = num20 * (float)obj30;
				vector2 = vector * obj27;
				vector = (Vector3)(num23 + obj28);
				float num24 = num5 - 1.1080827E+09f;
				bool flag8 = num24 < 0f;
				bool flag9 = num24 == 0f;
				object obj31 = num5 ^ 0x420C0000;
				object obj32 = num5 ^ num24;
				object obj33 = obj31 & obj32;
				bool flag10 = (nint)obj33 < 0;
				bool flag11 = flag8 == flag10;
				object obj34 = !flag9;
				bool _2 = (byte)((flag11 & obj34) ? 1 : 0) != 0;
				((TestDummy)(object)_Canon)._0024szNFds(num5, vector, false, _2, false);
				num2 = num25;
			}
		}
		while (num > 0);
	}

	[Token(Token = "0x6000CE9")]
	[Address(RVA = "0x19AC880", Offset = "0x19A8880", Length = "0xA8")]
	private static void _0024HwLdYm(byte[] _1, ref int _2, float _3)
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

	[Token(Token = "0x6000CEA")]
	[Address(RVA = "0x19AE1F0", Offset = "0x19AA1F0", Length = "0x80")]
	private static float _0024hbDqkQ(byte[] _1, ref int _2)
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

	[Token(Token = "0x6000CEB")]
	[Address(RVA = "0x19AC834", Offset = "0x19A8834", Length = "0x4C")]
	private static void _0024HcQjCV(byte[] _1, ref int _2, Vector3 _3)
	{
		_0024HwLdYm(_1, ref _2, (float)_3);
		float _4 = default;
		_0024HwLdYm(_1, ref _2, _4);
		float _5 = default;
		_0024HwLdYm(_1, ref _2, _5);
	}

	[Token(Token = "0x6000CEC")]
	[Address(RVA = "0x19AE19C", Offset = "0x19AA19C", Length = "0x54")]
	private static Vector3 _0024BctpaZ(byte[] _1, ref int _2)
	{
		float num = _0024hbDqkQ(_1, ref _2);
		float num2 = _0024hbDqkQ(_1, ref _2);
		float num3 = _0024hbDqkQ(_1, ref _2);
		return (Vector3)_1;
	}

	[Token(Token = "0x6000CED")]
	[Address(RVA = "0x19AF938", Offset = "0x19AB938", Length = "0x254")]
	public Grenades()
	{
		// not recovered: Unmanaged memory load: [3CD6480]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6490]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD64A0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj5 = 0;
		maxScorches = 8;
		perLife = 2;
		// not recovered: Unmanaged memory load: [A1F210]
		fuse = 0f;
		// not recovered: Unmanaged memory load: [A1F600]
		maxThrow = 0f;
		fireRoom = 2.2f;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj6 = this + 120;
		obj6 = dictionary;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj7 = this + 128;
		obj7 = list;
		// not recovered: Method not found @1833880
		Queue<System.__Canon> queue = new Queue<System.__Canon>();
		object obj8 = this + 136;
		obj8 = queue;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj9 = this + 144;
		obj9 = list2;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj10 = this + 152;
		object obj11 = default;
		obj10 = obj11;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [A1CBE0]
		pinReach = 0f;
		// not recovered: Unmanaged memory load: [3CD64B8]
		object obj12 = 0;
		_0024aPKuAz = -1;
		// not recovered: Unmanaged memory load: [A1CBE8]
		chestReach = 0f;
		Dictionary<System.__Canon, System.__Canon> dictionary2 = new Dictionary<System.__Canon, System.__Canon>();
		object obj13 = this + 264;
		_0024hsXKQI = (Dictionary<string, Grenade>)(object)dictionary2;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
