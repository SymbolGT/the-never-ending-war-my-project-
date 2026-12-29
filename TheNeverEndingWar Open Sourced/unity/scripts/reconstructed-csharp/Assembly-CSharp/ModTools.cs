using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR;

[Token(Token = "0x20000A2")]
public class ModTools : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x40005A3")]
	private static ModTools _0024aSYuSp;

	[Token(Token = "0x40005A4")]
	public const byte _0024HszPnz = 56;

	[Token(Token = "0x40005A5")]
	[FieldOffset(Offset = "0x20")]
	public float flySpeed;

	[Token(Token = "0x40005A6")]
	[FieldOffset(Offset = "0x24")]
	public float fastSpeed;

	[Token(Token = "0x40005A7")]
	[FieldOffset(Offset = "0x28")]
	public float reach;

	[Token(Token = "0x40005A8")]
	[FieldOffset(Offset = "0x2C")]
	public float side;

	[CompilerGenerated]
	[Token(Token = "0x40005A9")]
	private static bool _0024tGCUEs;

	[CompilerGenerated]
	[Token(Token = "0x40005AA")]
	private static bool _0024DFEktq;

	[CompilerGenerated]
	[Token(Token = "0x40005AB")]
	private static bool _0024hRzWRd;

	[Token(Token = "0x40005AC")]
	private static float _0024wAjNIO;

	[Token(Token = "0x40005AD")]
	[FieldOffset(Offset = "0x30")]
	private float _0024MmTYkn;

	[Token(Token = "0x40005AE")]
	[FieldOffset(Offset = "0x34")]
	private bool _0024MiTlRS = true;

	[Token(Token = "0x40005AF")]
	[FieldOffset(Offset = "0x38")]
	private LineRenderer _0024wgYzKh;

	[Token(Token = "0x17000097")]
	public static ModTools _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000420")]
		[Address(RVA = "0x1AA2E70", Offset = "0x1A9EE70", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4908]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (ModTools)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000421")]
		[Address(RVA = "0x1AA2EB8", Offset = "0x1A9EEB8", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD4908]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000098")]
	public static bool _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6000422")]
		[Address(RVA = "0x1AA2F10", Offset = "0x1A9EF10", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4908]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v38 @ X8_v4+8]
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000423")]
		[Address(RVA = "0x1AA2F58", Offset = "0x1A9EF58", Length = "0x50")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD4908]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x17000099")]
	public static bool _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x6000424")]
		[Address(RVA = "0x1AA2FA8", Offset = "0x1A9EFA8", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4908]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v38 @ X8_v4+9]
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000425")]
		[Address(RVA = "0x1AA2FF0", Offset = "0x1A9EFF0", Length = "0x50")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD4908]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x1700009A")]
	public static bool _0024rBVOZE
	{
		[CompilerGenerated]
		[Token(Token = "0x6000426")]
		[Address(RVA = "0x1AA3040", Offset = "0x1A9F040", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4908]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v38 @ X8_v4+A]
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000427")]
		[Address(RVA = "0x1AA3088", Offset = "0x1A9F088", Length = "0x50")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD4908]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x6000428")]
	[Address(RVA = "0x1AA30D8", Offset = "0x1A9F0D8", Length = "0xF8")]
	private static void Clear()
	{
		// not recovered: Unmanaged memory load: [3CD4908]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v81 @ X8_v8+98]
		object obj3 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v81 @ X8_v8+98]
		object obj4 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v81 @ X8_v8+98]
		object obj5 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v81 @ X8_v8+98]
		object obj6 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v81 @ X8_v8+98]
		object obj7 = 0;
		obj7 = 0;
		object obj8 = obj;
		// not recovered: Method not found @1833880
		_0024HUXYbN._0024VgCkuR();
	}

	[Token(Token = "0x6000429")]
	[Address(RVA = "0x1AA3230", Offset = "0x1A9F230", Length = "0x58")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD4908]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v36 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600042A")]
	[Address(RVA = "0x1AA3288", Offset = "0x1A9F288", Length = "0x124")]
	private static string _0024gYijfd()
	{
		// not recovered: Unmanaged memory load: [3CD5540]
		object obj = 0;
		if (!_0024RcjOSv._0024TuhcKq)
		{
			return _0024heeIMv._0024GSIWlx(340);
		}
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v80 @ X0_v13+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v82 @ X8_v10+14]
		string result;
		if ((nint)0 != 0)
		{
			result = null;
		}
		else
		{
			result = _0024RcjOSv._0024IsABqP();
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v158 @ X0_v19+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v160 @ X8_v16+14]
			if ((nint)0 != 0)
			{
				result = null;
			}
		}
		return result;
	}

	[Token(Token = "0x600042B")]
	[Address(RVA = "0x1AA33AC", Offset = "0x1A9F3AC", Length = "0x13C")]
	public static string _0024UhIBCd()
	{
		// not recovered: Unmanaged memory load: [3CD4908]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v51 @ X8_v5+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v52 @ X8_v6+8]
		int _;
		if ((nint)0 != 0)
		{
			_0024JnbtnY();
			_ = 349;
		}
		else
		{
			string text = _0024gYijfd();
			if (text != null)
			{
				return text;
			}
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v116 @ X8_v12+98]
			object obj5 = 0;
			int num = 1;
			Rigidbody rigidbody = _0024BPmLtH();
			if ((bool)rigidbody)
			{
				if ((object)rigidbody == null)
				{
					return (string)(object)new NullReferenceException();
				}
				rigidbody.useGravity = false;
			}
			_ = 350;
		}
		return _0024heeIMv._0024GSIWlx(_);
	}

	[Token(Token = "0x600042C")]
	[Address(RVA = "0x1AA36B8", Offset = "0x1A9F6B8", Length = "0x1A0")]
	public static string _0024FfdkAl()
	{
		// not recovered: Unmanaged memory load: [3CD4908]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v68 @ X8_v20+A]
		int _;
		if ((nint)0 == 0)
		{
			string text = _0024gYijfd();
			if (text != null)
			{
				return text;
			}
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v119 @ X8_v11+98]
			object obj5 = 0;
			int num = 1;
			_0024HUXYbN._0024yrPBfJ();
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v144 @ X8_v14+98]
			object obj7 = 0;
			int num2 = 1;
			Rigidbody rigidbody = _0024BPmLtH();
			if ((bool)rigidbody)
			{
				if ((object)rigidbody == null)
				{
					return (string)(object)new NullReferenceException();
				}
				rigidbody.useGravity = false;
			}
			_ = 352;
		}
		else
		{
			int num3 = 0;
			_0024HUXYbN._0024vcoLNW();
			_0024JnbtnY();
			_ = 351;
		}
		return _0024heeIMv._0024GSIWlx(_);
	}

	[Token(Token = "0x600042D")]
	[Address(RVA = "0x1AA3B0C", Offset = "0x1A9FB0C", Length = "0x1E0")]
	public static string _0024aawZRS()
	{
		// not recovered: Unmanaged memory load: [3CD4908]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v76 @ X8_v26+9]
		int _;
		if ((nint)0 == 0)
		{
			if (_0024RcjOSv._0024RNniif)
			{
				string text = _0024gYijfd();
				if (text != null)
				{
					return text;
				}
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v161 @ X8_v15+98]
				object obj5 = 0;
				int num = 1;
				// not recovered: Unmanaged memory load: [v161 @ X8_v15+98]
				object obj6 = 0;
				if ((bool)(UnityEngine.Object)obj6)
				{
					object obj7 = obj;
					// not recovered: Unmanaged memory load: [v186 @ X8_v20+98]
					object obj8 = 0;
					if (obj8 == null)
					{
						return (string)(object)new NullReferenceException();
					}
					int num2 = 1;
				}
				_ = 355;
			}
			else
			{
				_ = 354;
			}
		}
		else
		{
			int num3 = 0;
			_ = 353;
		}
		return _0024heeIMv._0024GSIWlx(_);
	}

	[Token(Token = "0x600042E")]
	[Address(RVA = "0x1AA3CEC", Offset = "0x1A9FCEC", Length = "0xA0")]
	public static void _0024tFTxJd()
	{
		// not recovered: Unmanaged memory load: [3CD4908]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v45 @ X8_v4+98]
		object obj3 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v45 @ X8_v4+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v61 @ X8_v7+A]
		if ((nint)0 != 0)
		{
			_ = 0;
			_0024HUXYbN._0024vcoLNW();
		}
		_0024JnbtnY();
	}

	[Token(Token = "0x600042F")]
	[Address(RVA = "0x1AA34E8", Offset = "0x1A9F4E8", Length = "0xE8")]
	private static void _0024JnbtnY()
	{
		// not recovered: Unmanaged memory load: [3CD4908]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X8_v5+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v80 @ X8_v8+8]
		if ((nint)0 != 0)
		{
			_ = 0;
			Rigidbody rigidbody = _0024BPmLtH();
			if ((bool)rigidbody)
			{
				rigidbody.useGravity = true;
			}
		}
	}

	[Token(Token = "0x6000430")]
	[Address(RVA = "0x1AA35D0", Offset = "0x1A9F5D0", Length = "0xE8")]
	private static Rigidbody _0024BPmLtH()
	{
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return null;
		}
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v80 @ X8_v9+98]
		object obj5 = 0;
		if (obj5 != null)
		{
			// not recovered: Unmanaged memory load: [3CD5390]
			object obj6 = 0;
			// not recovered: Method not found @1E45870
			Rigidbody result = default;
			return result;
		}
		return (Rigidbody)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000431")]
	[Address(RVA = "0x1AA3D8C", Offset = "0x1A9FD8C", Length = "0x2F8")]
	public static string _0024lGrpsN(string _1, string _2)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v80 @ X0_v6+98]
		object obj3 = 0;
		string text2;
		string text3;
		if (!(UnityEngine.Object)obj3)
		{
			bool flag = (UnityEngine.Object)null;
			bool flag2 = !flag;
			object obj4 = !flag2;
			if (obj4 == null)
			{
				goto IL_016b;
			}
		}
		else
		{
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v118 @ X0_v25+98]
			object obj6 = 0;
			if (obj6 != null)
			{
				RemotePlayer remotePlayer = ((PlayerNetwork)obj6)._0024AynqvE(_1);
				if (!remotePlayer)
				{
					goto IL_016b;
				}
				if ((object)remotePlayer != null)
				{
					if (~(remotePlayer._0024wvutya ? 1u : 0u) != 0 || !remotePlayer.head)
					{
						goto IL_016b;
					}
					// not recovered: Unmanaged memory load: [3CD4908]
					object obj7 = 0;
					object obj8 = obj7;
					// not recovered: Unmanaged memory load: [v287 @ X8_v19+98]
					object obj9 = 0;
					if (!(UnityEngine.Object)obj9 || TeleportFade._0024ZMneaX)
					{
						return _0024heeIMv._0024GSIWlx(199);
					}
					string text = _0024gYijfd();
					if (text != null)
					{
						return text;
					}
					if ((object)remotePlayer.head != null)
					{
						Vector3 position = remotePlayer.head.position;
						if ((object)remotePlayer.head != null)
						{
							object obj10 = obj7;
							// not recovered: Unmanaged memory load: [v312 @ X8_v24+98]
							object obj11 = 0;
							Vector3 forward = remotePlayer.head.forward;
							Vector3 vector = default;
							Vector3 _3 = 0 - vector;
							Vector3 vector2 = _0024XxzOTm(vector, _3);
							if (obj11 != null)
							{
								((ModTools)obj11)._0024lKEgox(vector, vector);
								text2 = _0024heeIMv._0024GSIWlx(357);
								text3 = _2;
								goto IL_032a;
							}
						}
					}
				}
			}
		}
		return (string)(object)new NullReferenceException();
		IL_032a:
		return text2 + text3;
		IL_016b:
		string text4 = _0024heeIMv._0024GSIWlx(356);
		text3 = text4;
		text2 = _2;
		goto IL_032a;
	}

	[Token(Token = "0x6000432")]
	[Address(RVA = "0x1AA45F8", Offset = "0x1AA05F8", Length = "0x48C")]
	public static string _0024xGqtiy(string _1, string _2)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v80 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj4 = 0;
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [v102 @ X8_v11+98]
		object obj6 = 0;
		UnityEngine.Object obj7 = (UnityEngine.Object)obj6;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		UnityEngine.Object obj8 = null;
		if (!flag2)
		{
			if (obj3 == null)
			{
				goto IL_057e;
			}
			RemotePlayer remotePlayer = ((PlayerNetwork)obj3)._0024AynqvE(_1);
			obj8 = remotePlayer;
		}
		string text4;
		string text5;
		int _6;
		if (_0024RcjOSv._0024RNniif)
		{
			if ((bool)obj8)
			{
				if ((object)obj8 == null)
				{
					goto IL_057e;
				}
				// not recovered: Unmanaged memory load: [v125 @ X23_v3 (UnityEngine.Object)+B8]
				if ((nint)0 != 0)
				{
					Badge _3 = _0024bBlagq._0024YSajSS(_1);
					Badge _4 = _0024bBlagq._0024ZMneaX;
					if (_0024bBlagq._0024qmAVTv(_3, _4))
					{
						string text = _0024heeIMv._0024GSIWlx(358);
						Badge _5 = _0024bBlagq._0024YSajSS(_1);
						string text2 = _0024bBlagq._0024pBjitE(_5);
						return _2 + text + text2;
					}
					if ((bool)(UnityEngine.Object)obj6)
					{
						float time = Time.time;
						// not recovered: Unmanaged memory load: [3CD4908]
						object obj9 = 0;
						object obj10 = obj9;
						// not recovered: Unmanaged memory load: [v513 @ X8_v33+98]
						object obj11 = 0;
						// not recovered: Unmanaged memory load: [v397 @ X8_v34+C]
						if (!(time < 0f))
						{
							string text3 = _0024gYijfd();
							if (text3 != null)
							{
								return text3;
							}
							float time2 = Time.time;
							object obj12 = obj9;
							// not recovered: Unmanaged memory load: [v519 @ X8_v35+98]
							object obj13 = 0;
							float num = time2 + 1.5f;
							if (obj6 != null)
							{
								// not recovered: Unmanaged memory load: [v105 @ X22_v5 (UnityEngine.Object)+20]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v105 @ X22_v5 (UnityEngine.Object)+20]
									Transform transform = ((Component)0).transform;
									if ((object)transform != null)
									{
										Vector3 position = transform.position;
										Vector3 forward = transform.forward;
										Vector3 vector = _0024XxzOTm((Vector3)num, (Vector3)num);
										// not recovered: Unmanaged memory load: [3CD48C8]
										object obj14 = 0;
										// not recovered: Unknown call target operand: "SzArrayNew"
										Array array = default;
										if (array != null)
										{
											// not recovered: Unmanaged memory load: [v220 @ X0_v57 (System.Array)+18]
											if ((nint)0 != 0)
											{
												// not recovered: Unmanaged memory load: [3CD47E0]
												object obj15 = 0;
												_ = 56;
												// not recovered: Unknown call target operand: "SzArrayNew"
												Array array2 = default;
												if (array2 == null)
												{
													goto IL_057e;
												}
												// not recovered: Unmanaged memory load: [v221 @ X0_v59 (System.Array)+18]
												if ((nint)0 != 0)
												{
													// not recovered: Unmanaged memory load: [v221 @ X0_v59 (System.Array)+18]
													if ((nint)0 != 1)
													{
														// not recovered: Unmanaged memory load: [v221 @ X0_v59 (System.Array)+18]
														bool flag3 = (nint)0 < (nint)2;
														object obj16 = !flag3;
														// not recovered: Unmanaged memory load: [v221 @ X0_v59 (System.Array)+18]
														object obj17 = -2;
														bool flag4 = obj17 == null;
														_ = 1.5;
														object obj18 = ~obj16;
														object obj19 = obj18 | flag4;
														if (obj19 == null)
														{
															Buffer.BlockCopy(array2, 0, array, 1, 12);
															_0024bBlagq._0024lUeiTJ(_1);
															if (obj3 == null)
															{
																goto IL_057e;
															}
															// not recovered: Unmanaged memory load: [v220 @ X0_v57 (System.Array)+18]
															((PlayerNetwork)obj3)._0024QVlDOa(_1, (byte[])array, 0, true);
															text4 = _0024heeIMv._0024GSIWlx(359);
															text5 = _2;
															goto IL_05f8;
														}
													}
												}
											}
											goto IL_058c;
										}
									}
								}
							}
							goto IL_057e;
						}
					}
					_6 = 199;
					goto IL_05e6;
				}
			}
			string text6 = _0024heeIMv._0024GSIWlx(356);
			text5 = text6;
			text4 = _2;
			goto IL_05f8;
		}
		_6 = 354;
		goto IL_05e6;
		IL_058c:
		return (string)(object)new IndexOutOfRangeException();
		IL_057e:
		NullReferenceException ex = new NullReferenceException();
		goto IL_058c;
		IL_05e6:
		return _0024heeIMv._0024GSIWlx(_6);
		IL_05f8:
		return text4 + text5;
	}

	[Token(Token = "0x6000433")]
	[Address(RVA = "0x1AA4C44", Offset = "0x1AA0C44", Length = "0x474")]
	public static void _0024UmpXvX(string _1, byte[] _2, int _3)
	{
		_0024wpUROy._0024VBvPCo(_1);
		if (_3 < 13)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4908]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v211 @ X8_v7+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		Badge _4 = _0024bBlagq._0024YSajSS(_1);
		if (!_0024RcjOSv._0024ZQSKBR(_4))
		{
			return;
		}
		Badge _5 = _0024bBlagq._0024ZMneaX;
		Badge _6 = _0024bBlagq._0024YSajSS(_1);
		bool flag = _0024bBlagq._0024qmAVTv(_5, _6);
		bool flag2 = !flag;
		object obj4 = !flag2;
		if (obj4 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v363 @ X0_v28+98]
		object obj7 = 0;
		UnityEngine.Object obj8 = (UnityEngine.Object)obj7;
		float time = Time.time;
		object obj9 = obj;
		// not recovered: Unmanaged memory load: [v376 @ X8_v22+98]
		object obj10 = 0;
		object obj11 = obj10;
		if (obj10 != null)
		{
			// not recovered: Unmanaged memory load: [v176 @ X8_v24+30]
			if (time < 0f)
			{
				return;
			}
			bool flag3 = TeleportFade._0024ZMneaX;
			bool flag4 = !flag3;
			object obj12 = !flag4;
			if (obj12 != null)
			{
				return;
			}
			// not recovered: Method not found @19B713C
			object obj14 = default;
			object obj13 = obj14 & 0x80000000L;
			bool flag5 = obj13 == null;
			object obj15 = !flag5;
			if (obj15 != null)
			{
				return;
			}
			if ((bool)(UnityEngine.Object)obj7)
			{
				if (obj7 == null)
				{
					goto IL_0462;
				}
				// not recovered: Unmanaged memory load: [v185 @ X21_v11 (UnityEngine.Object)+E0]
				bool flag6 = (nint)0 == 0;
				object obj16 = !flag6;
				if (obj16 != null)
				{
					return;
				}
			}
			// not recovered: Unmanaged memory load: [3CD47E0]
			object obj17 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Array array = default;
			Buffer.BlockCopy(_2, 1, array, 0, 12);
			if (array != null)
			{
				// not recovered: Unmanaged memory load: [v463 @ X0_v44 (System.Array)+18]
				bool flag7 = (nint)0 < (nint)2;
				object obj18 = !flag7;
				// not recovered: Unmanaged memory load: [v463 @ X0_v44 (System.Array)+18]
				object obj19 = -2;
				bool flag8 = obj19 == null;
				object obj20 = ~obj18;
				object obj21 = obj20 | flag8;
				if (obj21 != null)
				{
					goto IL_0470;
				}
				// not recovered: Method not found @1A18DE4
				PlayerNetwork playerNetwork = default;
				if ((object)playerNetwork != null)
				{
					RemotePlayer remotePlayer = playerNetwork._0024AynqvE(_1);
					if (!remotePlayer)
					{
						return;
					}
					// not recovered: Unmanaged memory load: [v463 @ X0_v44 (System.Array)+20]
					if (!_0024uJNaVh._0024GeBMpQ(_1, (Vector3)0, 30f))
					{
						return;
					}
					object obj22 = obj;
					// not recovered: Unmanaged memory load: [v497 @ X8_v42+98]
					object obj23 = 0;
					float time2 = Time.time;
					if (obj23 != null)
					{
						float num = time2 + 1f;
						if ((object)remotePlayer != null && (object)remotePlayer.head != null)
						{
							object obj24 = obj;
							// not recovered: Unmanaged memory load: [v505 @ X8_v46+98]
							object obj25 = 0;
							Vector3 position = remotePlayer.head.position;
							if (obj25 != null)
							{
								// not recovered: Unmanaged memory load: [v463 @ X0_v44 (System.Array)+20]
								((ModTools)obj25)._0024lKEgox((Vector3)0, (Vector3)num);
								string _7 = _0024heeIMv._0024GSIWlx(360);
								ScreenNote._0024EBsKtf(_7, 4f);
								return;
							}
						}
					}
				}
			}
		}
		goto IL_0462;
		IL_0462:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0470;
		IL_0470:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000434")]
	[Address(RVA = "0x1AA40F4", Offset = "0x1AA00F4", Length = "0x320")]
	private static Vector3 _0024XxzOTm(Vector3 _1, Vector3 _2)
	{
		Vector3 vector = default;
		object obj = vector * vector;
		object obj3 = default;
		object obj2 = obj3 * obj3;
		object obj4 = obj + obj2;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [A1DBB4]
		Vector3 vector2;
		Vector3 vector4;
		if ((nint)obj4 <= 0)
		{
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v94 @ X8_v31+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v95 @ X8_v32+48]
			vector2 = (Vector3)0;
		}
		else
		{
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DF8C]
			if ((nint)0 > (nint)0)
			{
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				object obj8 = default;
				Vector3 vector3 = (Vector3)(0 / obj8);
				vector4 = vector3;
				goto IL_0390;
			}
			object obj9 = obj5;
			// not recovered: Unmanaged memory load: [v188 @ X8_v39+98]
			object obj10 = 0;
			vector2 = (Vector3)obj10;
		}
		vector4 = vector2;
		goto IL_0390;
		IL_0390:
		// not recovered: Unmanaged memory load: [3CD4908]
		object obj11 = 0;
		object obj12 = obj11;
		// not recovered: Unmanaged memory load: [v198 @ X8_v8+98]
		object obj13 = 0;
		bool flag = (UnityEngine.Object)obj13;
		object obj14;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [A1DD40]
			obj14 = 0;
		}
		else
		{
			object obj15 = obj11;
			// not recovered: Unmanaged memory load: [v222 @ X8_v25+98]
			object obj16 = 0;
			object obj17 = obj16;
			if (obj16 == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (Vector3)ex;
			}
			// not recovered: Unmanaged memory load: [v224 @ X8_v27+2C]
			obj14 = 0;
		}
		float num = (float)obj14;
		// not recovered: Unmanaged memory load: [A1DB10]
		float maxDistance = num + 0f;
		object obj18 = 0;
		object obj19 = 0;
		Vector3 euler = default;
		while ((nint)obj18 != 8)
		{
			object obj20 = obj18 + 1;
			object obj21 = obj18 & 1;
			bool flag2 = obj21 == null;
			object obj22 = obj20 >> 1;
			object obj23 = !flag2;
			object obj24 = ~obj23;
			object obj25 = ((obj24 != null) ? obj22 : ((object)(0 - obj22)));
			object obj26 = obj25 * 1110704128;
			// not recovered: Unmanaged memory load: [A1DFD0]
			Quaternion quaternion = (Quaternion)(obj26 * 0);
			Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
			Vector3 vector5 = quaternion * vector4;
			bool flag3 = obj19 == null;
			object obj27 = !flag3;
			if (obj27 == null)
			{
				obj19 = 1;
			}
			// not recovered: Unmanaged memory load: [A1DB10]
			flag = Physics.SphereCast(_1, 0f, (Vector3)quaternion, out var _, maxDistance, 1, QueryTriggerInteraction.Ignore);
			bool flag4 = !flag;
			object obj28 = !flag4;
			euler = (Vector3)0;
			obj18 = obj20;
			if (obj28 == null)
			{
				return (Vector3)flag;
			}
		}
		return (Vector3)flag;
	}

	[Token(Token = "0x6000435")]
	[Address(RVA = "0x1AA4414", Offset = "0x1AA0414", Length = "0x1E4")]
	private void _0024lKEgox(Vector3 _1, Vector3 _2)
	{
		// not recovered: Unmanaged memory load: [3CD98A0]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CD48F8]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v185 @ X0_v10+98]
		object obj5 = 0;
		UnityEngine.Object obj6 = (UnityEngine.Object)obj5;
		if ((bool)(UnityEngine.Object)obj5)
		{
			// not recovered: Unmanaged memory load: [v112 @ X21_v6 (UnityEngine.Object)+48]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [3CD4898]
				object obj7 = 0;
				object obj8 = default;
				Action _3 = new Action(obj2, (IntPtr)obj8);
				// not recovered: Unmanaged memory load: [3CD98A8]
				obj8 = 0;
				// not recovered: Unmanaged memory load: [v112 @ X21_v6 (UnityEngine.Object)+48]
				nint num = 0;
				// not recovered: Unmanaged memory load: [A1D9F8]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [A1DCDC]
				IEnumerator routine = TeleportFade._0024XAUKMp((Material)num, num2, 0f, 0.25f, _3);
				Coroutine coroutine = StartCoroutine(routine);
			}
		}
	}

	[Token(Token = "0x6000436")]
	[Address(RVA = "0x1AA50C0", Offset = "0x1AA10C0", Length = "0x340")]
	private unsafe void FixedUpdate()
	{
		// not recovered: Unmanaged memory load: [3CD4908]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v69 @ X8_v7+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v70 @ X8_v8+8]
		if ((nint)0 == 0)
		{
			return;
		}
		Rigidbody rigidbody = _0024BPmLtH();
		Camera main = Camera.main;
		if (!rigidbody || !main)
		{
			return;
		}
		bool flag = TeleportFade._0024ZMneaX;
		bool flag2 = !flag;
		object obj4 = !flag2;
		if (obj4 != null)
		{
			return;
		}
		rigidbody.useGravity = false;
		InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
		// not recovered: Unmanaged memory load: [3CD5B30]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v305 @ X8_v13+98]
		object obj7 = 0;
		InputDevice inputDevice = default;
		bool isValid = inputDevice.isValid;
		bool flag3 = !isValid;
		Vector2 value = (Vector2)obj7;
		float value2 = 0f;
		object obj8 = 0;
		if (!flag3)
		{
			// not recovered: Unmanaged memory load: [3CD4B50]
			object obj9 = 0;
			object obj10 = obj9;
			// not recovered: Unmanaged memory load: [v334 @ X0_v41+98]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v336 @ X8_v27+88]
			bool flag4 = inputDevice.TryGetFeatureValue((InputFeatureUsage<Vector2>)0, out value);
			object obj12 = obj9;
			// not recovered: Unmanaged memory load: [v354 @ X8_v28+98]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [v329 @ X8_v29+78]
			bool flag5 = inputDevice.TryGetFeatureValue((InputFeatureUsage<float>)0, out value2);
			obj8 = (object)(&value2);
		}
		Vector2 vector = value * value;
		// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		Vector2 vector2 = vector;
		// not recovered: Unmanaged memory load: [A1DAC0]
		if (vector2 < (object)0)
		{
			object obj14 = obj5;
			// not recovered: Unmanaged memory load: [v360 @ X8_v23+98]
			object obj15 = 0;
			vector = (Vector2)obj15;
			value = (Vector2)obj15;
		}
		Transform transform = main.transform;
		Vector3 forward = transform.forward;
		Transform transform2 = main.transform;
		object obj17 = default;
		object obj18 = default;
		object obj16 = obj17 * obj18;
		object obj19 = vector * obj18;
		Vector3 right = transform2.right;
		object obj20 = vector * value;
		bool flag6 = 0 < 0;
		object obj21 = obj17 * value;
		object obj22 = obj19 + obj20;
		object obj23 = obj16 + obj21;
		double num = 0.0;
		if (!flag6)
		{
			bool flag7 = !(0.0 > 1.0);
			num = 0.0;
			if (!flag7)
			{
				num = 1.0;
			}
		}
		float num2 = fastSpeed - flySpeed;
		double num3 = (double)num2 * num;
		double num4 = (double)flySpeed + num3;
		double num5 = (double)obj22 * num4;
		Vector3 linearVelocity = rigidbody.linearVelocity;
		float fixedDeltaTime = Time.fixedDeltaTime;
		float num6 = fixedDeltaTime * -10f;
		// not recovered: Method not found @3AE3DA0
		double num7 = 1.0 - (double)num6;
		bool flag8 = num7 < 0.0;
		double num8 = 0.0;
		if (!flag8)
		{
			bool flag9 = !(num7 > 1.0);
			num8 = num7;
			if (!flag9)
			{
				num8 = 1.0;
			}
		}
		double num9 = num5 - (double)obj22;
		double num10 = num9 * num8;
		Vector3 linearVelocity2 = (Vector3)(obj22 + num10);
		rigidbody.linearVelocity = linearVelocity2;
	}

	[Token(Token = "0x6000437")]
	[Address(RVA = "0x1AA5400", Offset = "0x1AA1400", Length = "0x580")]
	private void LateUpdate()
	{
		// not recovered: Unmanaged memory load: [3CD4908]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v79 @ X8_v5+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v145 @ X8_v56+8]
		bool flag = (nint)0 == 0;
		object obj5 = !flag;
		if (obj5 == null)
		{
			// not recovered: Unmanaged memory load: [v145 @ X8_v56+9]
			bool flag2 = (nint)0 == 0;
			object obj6 = !flag2;
			if (obj6 == null)
			{
				// not recovered: Unmanaged memory load: [v145 @ X8_v56+A]
				if ((nint)0 == 0)
				{
					goto IL_052b;
				}
			}
		}
		// not recovered: Unmanaged memory load: [3CD5540]
		object obj7 = 0;
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v148 @ X0_v73+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v150 @ X8_v52+14]
		bool flag3 = (nint)0 == 0;
		object obj10 = !flag3;
		if (obj10 == null)
		{
			_0024tFTxJd();
		}
		goto IL_052b;
		IL_052b:
		object obj11 = obj4;
		// not recovered: Unmanaged memory load: [v184 @ X0_v8+98]
		object obj12 = 0;
		UnityEngine.Object obj13 = (UnityEngine.Object)obj12;
		bool flag4 = (UnityEngine.Object)obj12;
		bool flag5 = !flag4;
		UnityEngine.Object obj14 = null;
		if (!flag5)
		{
			if (obj12 != null)
			{
				// not recovered: Unmanaged memory load: [v189 @ X22_v5 (UnityEngine.Object)+118]
				object obj15 = 0;
				// not recovered: Unmanaged memory load: [v189 @ X22_v5 (UnityEngine.Object)+118]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v226 @ X8_v43+28]
					object obj16 = 0;
					// not recovered: Unmanaged memory load: [v226 @ X8_v43+28]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v222 @ X8_v44+20]
						obj14 = (UnityEngine.Object)0;
					}
					else
					{
						obj14 = null;
					}
					goto IL_0716;
				}
			}
			goto IL_04af;
		}
		goto IL_0716;
		IL_0716:
		object obj17 = obj;
		// not recovered: Unmanaged memory load: [v305 @ X8_v16+98]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [v306 @ X8_v17+9]
		if ((nint)0 != 0 && (bool)obj14)
		{
			bool flag6 = _0024wgYzKh;
			bool flag7 = !flag6;
			object obj19 = !flag7;
			if (obj19 == null)
			{
				_0024laihAs();
			}
			if ((object)obj14 != null)
			{
				Vector3 position = ((Transform)obj14).position;
				Vector3 forward = ((Transform)obj14).forward;
				bool flag8 = Physics.Raycast((Vector3)0, (Vector3)0, out var hitInfo, reach, 1, QueryTriggerInteraction.Ignore);
				if ((object)_0024wgYzKh != null)
				{
					_0024wgYzKh.enabled = true;
					if ((object)_0024wgYzKh != null)
					{
						_0024wgYzKh.SetPosition(0, (Vector3)0);
						Vector3 position2;
						if (flag8)
						{
							position2 = (Vector3)hitInfo;
						}
						else
						{
							double num = 0.0 * 30.0;
							position2 = (Vector3)num;
						}
						if ((object)_0024wgYzKh != null)
						{
							_0024wgYzKh.SetPosition(1, position2);
							InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
							InputDevice inputDevice = default;
							bool isValid = inputDevice.isValid;
							bool flag9 = !isValid;
							bool flag10 = false;
							if (!flag9)
							{
								// not recovered: Unmanaged memory load: [3CD4B50]
								object obj20 = 0;
								object obj21 = obj20;
								// not recovered: Unmanaged memory load: [v629 @ X0_v40+98]
								object obj22 = 0;
								// not recovered: Unmanaged memory load: [v631 @ X8_v26+78]
								bool flag11 = inputDevice.TryGetFeatureValue((InputFeatureUsage<float>)0, out var value);
								float num2 = value;
								// not recovered: Unmanaged memory load: [A1DF48]
								if (num2 > 0f)
								{
									bool flag12 = !_0024MiTlRS;
									object obj23 = !flag12;
									object obj24 = !flag8;
									object obj25 = obj23 | obj24;
									object obj26 = obj25 & 1;
									bool flag13 = obj26 == null;
									object obj27 = !flag13;
									if (obj27 != null || TeleportFade._0024ZMneaX)
									{
										flag10 = true;
									}
									else
									{
										// not recovered: Unmanaged memory load: [3CD4870]
										object obj28 = 0;
										double num3;
										if (0.0 > 0.5)
										{
											object obj29 = obj28;
											// not recovered: Unmanaged memory load: [v655 @ X8_v38+98]
											object obj30 = 0;
											// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
											// not recovered: Unmanaged memory load: [v658 @ X8_v39+18]
											num3 = 0.0 * 0.5;
										}
										else
										{
											object obj31 = obj28;
											// not recovered: Unmanaged memory load: [v665 @ X8_v35+98]
											object obj32 = 0;
											// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
											// not recovered: Unmanaged memory load: [v672 @ X8_v36+18]
											nint num4 = 0;
											// not recovered: Unmanaged memory load: [A1C568]
											object obj33 = num4 * 0;
											// not recovered: Unmanaged memory load: [A1CBF8]
											object obj35 = default;
											object obj34 = obj35 * 0;
											num3 = (double)obj33 + (double)obj34;
										}
										Vector3 vector = (Vector3)(hitInfo + num3);
										_0024lKEgox(vector, vector);
										// not recovered: Unmanaged memory load: [A1DF3C]
										nint num5 = 0;
										// not recovered: Unmanaged memory load: [A1DBBC]
										GunHands._0024HuNPDX(1, num5, 0f);
										flag10 = true;
									}
								}
								else
								{
									flag10 = false;
								}
							}
							_0024MiTlRS = flag10;
							return;
						}
					}
				}
			}
		}
		else
		{
			if (!_0024wgYzKh)
			{
				return;
			}
			if ((object)_0024wgYzKh != null)
			{
				_0024wgYzKh.enabled = false;
				return;
			}
		}
		goto IL_04af;
		IL_04af:
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000438")]
	[Address(RVA = "0x1AA5980", Offset = "0x1AA1980", Length = "0x1F8")]
	private void _0024laihAs()
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		string text = _0024heeIMv._0024GSIWlx(361);
		GameObject gameObject = new GameObject(text);
		// not recovered: Unmanaged memory load: [3CD6098]
		object obj2 = 0;
		// not recovered: Method not found @1E8AC94
		object obj3 = this + 56;
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		Transform transform = ((Component)obj3).transform;
		Transform parent = base.transform;
		transform.SetParent(parent, worldPositionStays: false);
		((LineRenderer)obj3).positionCount = 2;
		((LineRenderer)obj3).useWorldSpace = true;
		// not recovered: Unmanaged memory load: [3CD4810]
		object obj5 = 0;
		object obj6 = obj3;
		// not recovered: Unmanaged memory load: [A1DA40]
		((LineRenderer)obj6).widthMultiplier = 0f;
		string text2 = _0024heeIMv._0024GSIWlx(362);
		Shader shader = Shader.Find(text2);
		Material material = new Material(shader);
		// not recovered: Unmanaged memory load: [A1DF3C]
		material.color = (Color)0;
		((Renderer)obj3).sharedMaterial = material;
		((Renderer)obj3).shadowCastingMode = ShadowCastingMode.Off;
		((Renderer)obj3).receiveShadows = false;
	}

	[Token(Token = "0x6000439")]
	[Address(RVA = "0x1AA5B78", Offset = "0x1AA1B78", Length = "0x1C")]
	public ModTools()
	{
		// not recovered: Unmanaged memory load: [A218F0]
		flySpeed = 0f;
		base._002Ector();
	}
}
