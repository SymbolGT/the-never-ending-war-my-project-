using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

[Token(Token = "0x2000051")]
public class _0024uJNaVh : MonoBehaviour
{
	[Token(Token = "0x2000052")]
	private class _0024MmuTVa
	{
		[Token(Token = "0x400037A")]
		[FieldOffset(Offset = "0x10")]
		public float _0024RzEwUY;

		[Token(Token = "0x400037B")]
		[FieldOffset(Offset = "0x14")]
		public int _0024PeIsvq;

		[Token(Token = "0x400037C")]
		[FieldOffset(Offset = "0x18")]
		public int _0024theTnG;

		[Token(Token = "0x400037D")]
		[FieldOffset(Offset = "0x1C")]
		public float _0024PUtzuD;

		[Token(Token = "0x400037E")]
		[FieldOffset(Offset = "0x20")]
		public float _0024tpvgvN;

		[Token(Token = "0x400037F")]
		[FieldOffset(Offset = "0x28")]
		public readonly Queue<float> _0024sHEBWy;

		[Token(Token = "0x4000380")]
		[FieldOffset(Offset = "0x30")]
		public int _0024kfYswv;

		[Token(Token = "0x4000381")]
		[FieldOffset(Offset = "0x34")]
		public int _0024EPwTJp;

		[Token(Token = "0x4000382")]
		[FieldOffset(Offset = "0x38")]
		public float _0024zRtdKq;

		[Token(Token = "0x4000383")]
		[FieldOffset(Offset = "0x3C")]
		public bool _0024SdLlLJ;

		[Token(Token = "0x4000384")]
		[FieldOffset(Offset = "0x40")]
		public Vector3 _0024KTldah;

		[Token(Token = "0x4000385")]
		[FieldOffset(Offset = "0x4C")]
		public float _0024BJFEMe;

		[Token(Token = "0x4000386")]
		[FieldOffset(Offset = "0x50")]
		public float _0024dIAnCT;

		[Token(Token = "0x4000387")]
		[FieldOffset(Offset = "0x54")]
		public float _0024Fbhvuo;

		[Token(Token = "0x4000388")]
		[FieldOffset(Offset = "0x58")]
		public float _0024ZQSKBR;

		[Token(Token = "0x4000389")]
		[FieldOffset(Offset = "0x5C")]
		public float _0024hIVQEO;

		[Token(Token = "0x400038A")]
		[FieldOffset(Offset = "0x60")]
		public readonly Queue<float> _0024UuqLes;

		[Token(Token = "0x400038B")]
		[FieldOffset(Offset = "0x68")]
		public float _0024RKJSJK;

		[Token(Token = "0x400038C")]
		[FieldOffset(Offset = "0x6C")]
		public float _0024csWoWS;

		[Token(Token = "0x400038D")]
		[FieldOffset(Offset = "0x70")]
		public int _0024IsABqP;

		[Token(Token = "0x400038E")]
		[FieldOffset(Offset = "0x74")]
		public float _0024lHOhuS;

		[Token(Token = "0x400038F")]
		[FieldOffset(Offset = "0x78")]
		public int _0024hnCNAB;

		[Token(Token = "0x4000390")]
		[FieldOffset(Offset = "0x80")]
		public readonly HashSet<int> _0024iTMjVi;

		[Token(Token = "0x4000391")]
		[FieldOffset(Offset = "0x88")]
		public float _0024czhMSA;

		[Token(Token = "0x4000392")]
		[FieldOffset(Offset = "0x8C")]
		public float _0024fsTMOS;

		[Token(Token = "0x4000393")]
		[FieldOffset(Offset = "0x90")]
		public int _0024WPgqUP;

		[Token(Token = "0x4000394")]
		[FieldOffset(Offset = "0x94")]
		public int _0024uYiaAI;

		[Token(Token = "0x4000395")]
		[FieldOffset(Offset = "0x98")]
		public float _0024qeYWVp;

		[Token(Token = "0x4000396")]
		[FieldOffset(Offset = "0x9C")]
		public float _0024VFmWEa;

		[Token(Token = "0x4000397")]
		[FieldOffset(Offset = "0xA0")]
		public float _0024biTkPu;

		[Token(Token = "0x4000398")]
		[FieldOffset(Offset = "0xA4")]
		public float _0024bmvldY;

		[Token(Token = "0x4000399")]
		[FieldOffset(Offset = "0xA8")]
		public float _0024blBopk;

		[Token(Token = "0x400039A")]
		[FieldOffset(Offset = "0xAC")]
		public float _0024WacPPb;

		[Token(Token = "0x400039B")]
		[FieldOffset(Offset = "0xB0")]
		public float _0024RVtRlD;

		[Token(Token = "0x400039C")]
		[FieldOffset(Offset = "0xB4")]
		public float _0024tfbrBs;

		[Token(Token = "0x400039D")]
		[FieldOffset(Offset = "0xB8")]
		public float _0024qLkSfO;

		[Token(Token = "0x400039E")]
		[FieldOffset(Offset = "0xBC")]
		public int _0024xxCeAt;

		[Token(Token = "0x400039F")]
		[FieldOffset(Offset = "0xC0")]
		public int _0024qFcyka;

		[Token(Token = "0x40003A0")]
		[FieldOffset(Offset = "0xC4")]
		public float _0024ZmDfdE;

		[Token(Token = "0x40003A1")]
		[FieldOffset(Offset = "0xC8")]
		public int _0024ViynPM;

		[Token(Token = "0x40003A2")]
		[FieldOffset(Offset = "0xCC")]
		public int _0024CRrKtC;

		[Token(Token = "0x40003A3")]
		[FieldOffset(Offset = "0xD0")]
		public int _0024VxtMcU;

		[Token(Token = "0x40003A4")]
		[FieldOffset(Offset = "0xD4")]
		public int _0024WPzEMS;

		[Token(Token = "0x40003A5")]
		[FieldOffset(Offset = "0xD8")]
		public float _0024jTZxIO;

		[Token(Token = "0x40003A6")]
		[FieldOffset(Offset = "0xDC")]
		public float _0024OUHOBr;

		[Token(Token = "0x40003A7")]
		[FieldOffset(Offset = "0xE0")]
		public float _0024GZxftN;

		[Token(Token = "0x40003A8")]
		[FieldOffset(Offset = "0xE4")]
		public int _0024ovhaTF;

		[Token(Token = "0x40003A9")]
		[FieldOffset(Offset = "0xE8")]
		public readonly List<Vector4> _0024BqaEbo;

		[Token(Token = "0x40003AA")]
		[FieldOffset(Offset = "0xF0")]
		public int _0024DgfXEd;

		[Token(Token = "0x40003AB")]
		[FieldOffset(Offset = "0xF4")]
		public float _0024MAfaHi;

		[Token(Token = "0x40003AC")]
		[FieldOffset(Offset = "0xF8")]
		public float _0024uIEqQZ;

		[Token(Token = "0x40003AD")]
		[FieldOffset(Offset = "0x100")]
		public byte[] _0024LvtIoJ;

		[Token(Token = "0x40003AE")]
		[FieldOffset(Offset = "0x108")]
		public float _0024SrGHFB;

		[Token(Token = "0x40003AF")]
		[FieldOffset(Offset = "0x10C")]
		public int _0024YcqAwe;

		[Token(Token = "0x40003B0")]
		[FieldOffset(Offset = "0x110")]
		public int _0024MKmtxA;

		[Token(Token = "0x40003B1")]
		[FieldOffset(Offset = "0x114")]
		public bool _0024PFnPyi;

		[Token(Token = "0x40003B2")]
		[FieldOffset(Offset = "0x115")]
		public bool _0024nUjIOe;

		[Token(Token = "0x600026E")]
		[Address(RVA = "0x1A83048", Offset = "0x1A7F048", Length = "0x1C0")]
		public _0024MmuTVa()
		{
			// not recovered: Unmanaged memory load: [3CD6DD0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD9138]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CD61C8]
			object obj3 = 0;
			_0024tpvgvN = -99f;
			Queue<float> queue = new Queue<float>();
			object obj4 = this + 40;
			obj4 = queue;
			// not recovered: Method not found @1833880
			_0024Fbhvuo = -1f;
			// not recovered: Unmanaged memory load: [A1CA00]
			_0024BJFEMe = 0f;
			Queue<float> queue2 = new Queue<float>();
			object obj5 = this + 96;
			obj5 = queue2;
			// not recovered: Method not found @1833880
			_0024RKJSJK = 40f;
			HashSet<int> hashSet = new HashSet<int>();
			object obj6 = this + 128;
			obj6 = hashSet;
			// not recovered: Method not found @1833880
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			_0024qeYWVp = 24f;
			_0024qLkSfO = -1f;
			_0024biTkPu = 8f;
			_0024ZmDfdE = 0f / 0f;
			float num = default;
			_0024blBopk = num;
			_0024jTZxIO = num;
			_0024GZxftN = -99f;
			List<Vector4> list = new List<Vector4>();
			object obj7 = this + 232;
			obj7 = list;
			// not recovered: Method not found @1833880
			_0024MAfaHi = num;
			_0024SrGHFB = -1f;
			base._002Ector();
		}
	}

	[Serializable]
	[Token(Token = "0x2000053")]
	private class Shelf
	{
		[Token(Token = "0x40003B3")]
		[FieldOffset(Offset = "0x10")]
		public List<string> seen;

		[Token(Token = "0x40003B4")]
		[FieldOffset(Offset = "0x18")]
		public List<string> shared;

		[Token(Token = "0x600026F")]
		[Address(RVA = "0x1A83208", Offset = "0x1A7F208", Length = "0xAC")]
		public Shelf()
		{
			// not recovered: Unmanaged memory load: [3CD4DC0]
			object obj = 0;
			List<System.__Canon> list = new List<System.__Canon>();
			object obj2 = this + 16;
			obj2 = list;
			// not recovered: Method not found @1833880
			List<System.__Canon> list2 = new List<System.__Canon>();
			object obj3 = this + 24;
			obj3 = list2;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000054")]
	private sealed class _0024qDEMvH
	{
		[Token(Token = "0x40003B5")]
		[FieldOffset(Offset = "0x10")]
		public bool _0024FIccXD;

		[Token(Token = "0x40003B6")]
		[FieldOffset(Offset = "0x18")]
		public string _0024FLKLdI;

		[Token(Token = "0x6000270")]
		[Address(RVA = "0x1A832B4", Offset = "0x1A7F2B4", Length = "0x8")]
		public _0024qDEMvH()
		{
		}

		[Token(Token = "0x6000271")]
		[Address(RVA = "0x1A832BC", Offset = "0x1A7F2BC", Length = "0x80")]
		internal int _0024fVcQAF()
		{
			if (~(_0024FIccXD ? 1u : 0u) == 0)
			{
				return _0024kTHItz(_0024FLKLdI);
			}
			return _0024TtycBS(_0024FLKLdI);
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000055")]
	private sealed class _0024uBvLSj
	{
		[Token(Token = "0x40003B7")]
		[FieldOffset(Offset = "0x10")]
		public string _0024AOQyTb;

		[Token(Token = "0x40003B8")]
		[FieldOffset(Offset = "0x18")]
		public string _0024FOjMfN;

		[Token(Token = "0x6000272")]
		[Address(RVA = "0x1A8333C", Offset = "0x1A7F33C", Length = "0x8")]
		public _0024uBvLSj()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000056")]
	private sealed class _0024ZVQcOC
	{
		[Token(Token = "0x40003B9")]
		[FieldOffset(Offset = "0x10")]
		public string _0024UjZiQz;

		[Token(Token = "0x40003BA")]
		[FieldOffset(Offset = "0x18")]
		public byte[] _0024WQeBcw;

		[Token(Token = "0x40003BB")]
		[FieldOffset(Offset = "0x20")]
		public ulong _0024KocBSN;

		[Token(Token = "0x40003BC")]
		[FieldOffset(Offset = "0x28")]
		public ulong _0024QBgJeZ;

		[Token(Token = "0x40003BD")]
		[FieldOffset(Offset = "0x30")]
		public byte[] _0024rnTKEk;

		[Token(Token = "0x40003BE")]
		[FieldOffset(Offset = "0x38")]
		public bool _0024zzQLcQ;

		[Token(Token = "0x40003BF")]
		[FieldOffset(Offset = "0x39")]
		public byte _0024zGsTDB;

		[Token(Token = "0x40003C0")]
		[FieldOffset(Offset = "0x3A")]
		public byte _0024WQHbqZ;

		[Token(Token = "0x40003C1")]
		[FieldOffset(Offset = "0x40")]
		public _0024uBvLSj _0024UPgDUx;

		[Token(Token = "0x6000273")]
		[Address(RVA = "0x1A83344", Offset = "0x1A7F344", Length = "0x8")]
		public _0024ZVQcOC()
		{
		}

		[Token(Token = "0x6000274")]
		[Address(RVA = "0x1A8334C", Offset = "0x1A7F34C", Length = "0x320")]
		internal void _0024hMCeOk()
		{
			// not recovered: Unmanaged memory load: [3CD9148]
			object obj = 0;
			object obj2 = new object();
			bool flag = obj2 == null;
			byte[] array = null;
			_0024ZVQcOC obj5;
			if (!flag)
			{
				object obj3 = obj2 + 24;
				obj3 = this;
				// not recovered: Method not found @1833880
				_0024uBvLSj obj4 = _0024UPgDUx;
				bool flag2 = _0024UPgDUx == null;
				obj5 = this;
				if (flag2)
				{
					goto IL_06ab;
				}
				// not recovered: Unmanaged memory load: [3CD60A8]
				object obj6 = 0;
				byte[] src = _0024Sdpjic(_0024UjZiQz, _0024WQeBcw, _0024KocBSN, _0024QBgJeZ, obj4._0024AOQyTb, obj4._0024FOjMfN);
				byte[] array2 = _0024rnTKEk;
				bool flag3 = _0024rnTKEk == null;
				object obj7 = 0;
				string text = obj4._0024FOjMfN;
				string text2 = obj4._0024AOQyTb;
				ulong num = _0024QBgJeZ;
				ulong num2 = _0024KocBSN;
				array = _0024WQeBcw;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CD48C8]
					object obj8 = 0;
					object obj9 = array2.Length + 52;
					// not recovered: Unknown call target operand: "SzArrayNew"
					object obj10 = obj2 + 16;
					byte[] array3 = default;
					obj10 = array3;
					// not recovered: Method not found @1833880
					object obj11 = obj10;
					bool flag4 = obj10 == null;
					obj7 = 0;
					text = obj4._0024FOjMfN;
					text2 = obj4._0024AOQyTb;
					num = _0024QBgJeZ;
					num2 = _0024KocBSN;
					array = array3;
					if (!flag4)
					{
						// not recovered: Unmanaged memory load: [v183 @ X8_v13+18]
						bool flag5 = (nint)0 == 0;
						obj7 = 0;
						text = obj4._0024FOjMfN;
						text2 = obj4._0024AOQyTb;
						num = _0024QBgJeZ;
						num2 = _0024KocBSN;
						obj5 = (_0024ZVQcOC)(object)array3;
						if (flag5)
						{
							goto IL_069d;
						}
						_ = 57;
						object obj12 = obj10;
						if (!_0024zzQLcQ)
						{
							object obj13 = 1 + 1;
						}
						else
						{
							object obj13 = 1;
						}
						bool flag6 = obj10 == null;
						obj7 = 0;
						text = obj4._0024FOjMfN;
						text2 = obj4._0024AOQyTb;
						num = _0024QBgJeZ;
						num2 = _0024KocBSN;
						array = array3;
						if (!flag6)
						{
							// not recovered: Unmanaged memory load: [v187 @ X8_v14+18]
							object obj14 = 0 & 0xFFFFFFFEL;
							bool flag7 = obj14 == null;
							obj7 = 0;
							text = obj4._0024FOjMfN;
							text2 = obj4._0024AOQyTb;
							num = _0024QBgJeZ;
							num2 = _0024KocBSN;
							obj5 = (_0024ZVQcOC)(object)array3;
							if (flag7)
							{
								goto IL_069d;
							}
							byte[] bytes = BitConverter.GetBytes(_0024KocBSN);
							Buffer.BlockCopy(bytes, 0, (Array)obj10, 2, 8);
							byte[] bytes2 = BitConverter.GetBytes(_0024QBgJeZ);
							Buffer.BlockCopy(bytes2, 0, (Array)obj10, 10, 8);
							Buffer.BlockCopy(src, 0, (Array)obj10, 18, 32);
							object obj15 = obj10;
							bool flag8 = obj10 == null;
							obj7 = 0;
							text = null;
							text2 = (string)32;
							num = 18uL;
							num2 = (ulong)(long)obj10;
							array = null;
							if (!flag8)
							{
								// not recovered: Unmanaged memory load: [v184 @ X8_v15+18]
								bool flag9 = (nint)0 < (nint)50;
								object obj16 = !flag9;
								// not recovered: Unmanaged memory load: [v184 @ X8_v15+18]
								object obj17 = -50;
								bool flag10 = obj17 == null;
								object obj18 = ~obj16;
								object obj19 = obj18 | flag10;
								obj7 = 0;
								text = null;
								text2 = (string)32;
								num = 18uL;
								num2 = (ulong)(long)obj10;
								obj5 = null;
								if (obj19 != null)
								{
									goto IL_069d;
								}
								_ = _0024zGsTDB;
								object obj20 = obj10;
								bool flag11 = obj10 == null;
								obj7 = 0;
								text = null;
								text2 = (string)32;
								num = 18uL;
								num2 = (ulong)(long)obj10;
								array = null;
								if (!flag11)
								{
									// not recovered: Unmanaged memory load: [v185 @ X8_v16+18]
									bool flag12 = (nint)0 < (nint)51;
									object obj21 = !flag12;
									// not recovered: Unmanaged memory load: [v185 @ X8_v16+18]
									object obj22 = -51;
									bool flag13 = obj22 == null;
									object obj23 = ~obj21;
									object obj24 = obj23 | flag13;
									obj7 = 0;
									text = null;
									text2 = (string)32;
									num = 18uL;
									num2 = (ulong)(long)obj10;
									obj5 = null;
									if (obj24 != null)
									{
										goto IL_069d;
									}
									_ = _0024WQHbqZ;
									Array array4 = _0024rnTKEk;
									bool flag14 = _0024rnTKEk == null;
									obj7 = 0;
									text = null;
									text2 = (string)32;
									num = 18uL;
									num2 = (ulong)(long)obj10;
									array = null;
									if (!flag14)
									{
										// not recovered: Unmanaged memory load: [3CD4898]
										object obj25 = 0;
										// not recovered: Unmanaged memory load: [3CD9158]
										object obj26 = 0;
										byte[] src2 = _0024rnTKEk;
										// not recovered: Unmanaged memory load: [v52 @ X0_v3 (System.Object)+10]
										nint num3 = 0;
										// not recovered: Unmanaged memory load: [v171 @ X0_v39 (System.Array)+18]
										Buffer.BlockCopy(src2, 0, (Array)num3, 52, 0);
										object obj27 = obj6;
										// not recovered: Unmanaged memory load: [v410 @ X8_v17+98]
										object obj28 = 0;
										Action item = new Action(obj2, (IntPtr)obj26);
										// not recovered: Unmanaged memory load: [v186 @ X8_v18+70]
										bool flag15 = (nint)0 == 0;
										obj7 = 0;
										text = null;
										// not recovered: Unmanaged memory load: [v171 @ X0_v39 (System.Array)+18]
										text2 = (string)0;
										num = 0uL;
										num2 = (ulong)(long)obj26;
										array = (byte[])obj2;
										if (!flag15)
										{
											// not recovered: Unmanaged memory load: [v186 @ X8_v18+70]
											((ConcurrentQueue<System.__Canon>)0).Enqueue((System.__Canon)(object)item);
											return;
										}
									}
								}
							}
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			obj5 = (_0024ZVQcOC)(object)array;
			goto IL_069d;
			IL_069d:
			IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
			goto IL_06ab;
			IL_06ab:
			NullReferenceException ex3 = new NullReferenceException();
			bool flag16 = (nint)obj5 != 1;
			NullReferenceException ex4 = ex3;
			if (!flag16)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj29 = 0;
				object obj31 = default;
				object obj30 = obj31;
				// not recovered: Method not found @1834088
				object obj33 = default;
				object obj32 = obj33 & 1;
				if (obj32 != null)
				{
					// not recovered: Method not found @3AE3D80
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj34 = obj31;
				obj5 = (_0024ZVQcOC)(61775872 + 568);
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				ulong num2 = 0uL;
				NullReferenceException ex5 = default;
				ex4 = ex5;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000058")]
	private sealed class _0024kBgssc
	{
		[Token(Token = "0x40003C4")]
		[FieldOffset(Offset = "0x10")]
		public string _0024vSYdDC;

		[Token(Token = "0x40003C5")]
		[FieldOffset(Offset = "0x18")]
		public byte[] _0024qUHsks;

		[Token(Token = "0x40003C6")]
		[FieldOffset(Offset = "0x20")]
		public ulong _0024hOVAJR;

		[Token(Token = "0x40003C7")]
		[FieldOffset(Offset = "0x28")]
		public ulong _0024EOmVto;

		[Token(Token = "0x40003C8")]
		[FieldOffset(Offset = "0x30")]
		public _0024MmuTVa _0024jHRuhy;

		[Token(Token = "0x40003C9")]
		[FieldOffset(Offset = "0x38")]
		public byte[] _0024lmzpvA;

		[Token(Token = "0x40003CA")]
		[FieldOffset(Offset = "0x40")]
		public bool _0024SkboVY;

		[Token(Token = "0x40003CB")]
		[FieldOffset(Offset = "0x48")]
		public _0024uBvLSj _0024yZAruT;

		[Token(Token = "0x6000277")]
		[Address(RVA = "0x1A837B8", Offset = "0x1A7F7B8", Length = "0x8")]
		public _0024kBgssc()
		{
		}

		[Token(Token = "0x6000278")]
		[Address(RVA = "0x1A837C0", Offset = "0x1A7F7C0", Length = "0x210")]
		internal void _0024rCZjHl()
		{
			// not recovered: Unmanaged memory load: [3CD9160]
			object obj = 0;
			object obj2 = new object();
			bool flag = obj2 == null;
			object obj3 = null;
			if (flag)
			{
				goto IL_0180;
			}
			// not recovered: Unmanaged memory load: [3CD60A8]
			object obj4 = 0;
			object obj5 = obj2 + 24;
			obj5 = this;
			// not recovered: Method not found @1833880
			object obj6 = obj2 + 16;
			obj6 = 0;
			// not recovered: Method not found @1833880
			_0024uBvLSj obj7 = _0024yZAruT;
			bool flag2 = _0024yZAruT == null;
			obj3 = null;
			if (!flag2)
			{
				byte[] array = _0024Sdpjic(_0024vSYdDC, _0024qUHsks, _0024hOVAJR, _0024EOmVto, obj7._0024FOjMfN, obj7._0024AOQyTb);
				obj6 = array;
				// not recovered: Method not found @1833880
				goto IL_00e5;
			}
			goto IL_018e;
			IL_0180:
			NullReferenceException ex = new NullReferenceException();
			goto IL_018e;
			IL_018e:
			NullReferenceException ex2 = new NullReferenceException();
			bool flag3 = (nint)obj3 != 1;
			NullReferenceException ex3 = ex2;
			nint num;
			if (!flag3)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj8 = 0;
				object obj10 = default;
				object obj9 = obj10;
				// not recovered: Method not found @1834088
				object obj12 = default;
				object obj11 = obj12 & 1;
				if (obj11 != null)
				{
					// not recovered: Method not found @3AE3D80
					goto IL_00e5;
				}
				// not recovered: Method not found @3AE3E10
				object obj13 = obj10;
				obj3 = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				num = 0;
				NullReferenceException ex4 = default;
				ex3 = ex4;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_00e5:
			object obj14 = obj4;
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj15 = 0;
			// not recovered: Unmanaged memory load: [v244 @ X8_v11+98]
			object obj16 = 0;
			// not recovered: Unmanaged memory load: [3CD9168]
			object obj17 = 0;
			Action item = new Action(obj2, (IntPtr)obj17);
			num = (nint)obj17;
			// not recovered: Unmanaged memory load: [v130 @ X8_v12+70]
			bool flag4 = (nint)0 == 0;
			obj3 = obj2;
			if (!flag4)
			{
				// not recovered: Unmanaged memory load: [v130 @ X8_v12+70]
				((ConcurrentQueue<System.__Canon>)0).Enqueue((System.__Canon)(object)item);
				return;
			}
			goto IL_0180;
		}
	}

	[Token(Token = "0x400034E")]
	private static readonly byte[] _0024DxMduA;

	[Token(Token = "0x400034F")]
	private static readonly byte[] _0024hxCJyg;

	[Token(Token = "0x4000350")]
	private static readonly string[] _0024NyhMvM;

	[Token(Token = "0x4000351")]
	public static readonly string[] _0024yXFdpR;

	[Token(Token = "0x4000352")]
	public static readonly string _0024GxksJU;

	[Token(Token = "0x4000353")]
	public static readonly string _0024npUFsC;

	[Token(Token = "0x4000354")]
	public static readonly string _0024uuKyEx;

	[Token(Token = "0x4000355")]
	private static readonly string _0024dvhxDD;

	[Token(Token = "0x4000356")]
	private static readonly string _0024TMGaXf;

	[Token(Token = "0x4000357")]
	private static readonly string _0024fLeGBP;

	[Token(Token = "0x4000358")]
	private static readonly string _0024xOzkaq;

	[Token(Token = "0x4000359")]
	public const byte _0024AYenUS = 57;

	[Token(Token = "0x400035A")]
	private const byte _0024XmUPWV = 255;

	[Token(Token = "0x400035B")]
	private const int _0024fmrOJf = 52;

	[Token(Token = "0x400035C")]
	private const int _0024tXQzEP = 5;

	[Token(Token = "0x400035D")]
	private static readonly Dictionary<string, ulong> _0024pfjtYa;

	[Token(Token = "0x400035E")]
	private static readonly Dictionary<string, ulong> _0024PxGouu;

	[Token(Token = "0x400035F")]
	private static readonly Dictionary<string, float> _0024LhXjto;

	[Token(Token = "0x4000360")]
	private static readonly ConcurrentQueue<Action> _0024GFwdLQ;

	[Token(Token = "0x4000361")]
	private static string _0024sHDBSi;

	[Token(Token = "0x4000362")]
	private static byte[] _0024rjYukK;

	[Token(Token = "0x4000363")]
	private static bool _0024LpKyPe;

	[Token(Token = "0x4000364")]
	private static bool _0024AgqTEF;

	[Token(Token = "0x4000365")]
	private static _0024uJNaVh _0024BzjHma;

	[Token(Token = "0x4000366")]
	private static readonly Dictionary<string, _0024MmuTVa> _0024ROHXVq;

	[Token(Token = "0x4000367")]
	private const int _0024OlbZWb = 6;

	[Token(Token = "0x4000368")]
	private const int _0024yQfXow = 10;

	[Token(Token = "0x4000369")]
	private const int _0024FBhnQU = 10;

	[Token(Token = "0x400036A")]
	private static readonly Queue<Vector3> _0024lREQNm;

	[Token(Token = "0x400036B")]
	[FieldOffset(Offset = "0x20")]
	private float _0024wxKxiN;

	[Token(Token = "0x400036C")]
	[FieldOffset(Offset = "0x24")]
	private float _0024NoumCn;

	[Token(Token = "0x400036D")]
	[FieldOffset(Offset = "0x28")]
	private Task<int> _0024jkGHfV;

	[Token(Token = "0x400036E")]
	[FieldOffset(Offset = "0x30")]
	private int _0024VZBShi;

	[Token(Token = "0x400036F")]
	private const int _0024wTyKFh = 4096;

	[Token(Token = "0x4000370")]
	private static byte[] _0024btzCWI;

	[Token(Token = "0x4000371")]
	private static readonly HashSet<ulong> _0024gBEMuS;

	[Token(Token = "0x4000372")]
	private const string _0024zkzHNj = "";

	[Token(Token = "0x4000373")]
	private const int _0024LzKpyf = 4;

	[Token(Token = "0x4000374")]
	private static Shelf _0024QFsBRu;

	[Token(Token = "0x4000375")]
	private static ulong _0024WOsIow;

	[Token(Token = "0x4000376")]
	private static bool _0024CJAbDF;

	[Token(Token = "0x4000377")]
	private static ulong _0024QbrEcw;

	[Token(Token = "0x4000378")]
	private static float _0024bBUvTt;

	[Token(Token = "0x4000379")]
	private const int _0024KfdsNz = 513;

	[Token(Token = "0x17000041")]
	public static bool _0024ZMneaX
	{
		[Token(Token = "0x6000229")]
		[Address(RVA = "0x1A4E040", Offset = "0x1A4A040", Length = "0xC4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD60A8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v44 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v46 @ X8_v4+89]
			bool flag = (nint)0 == 0;
			object obj4 = !flag;
			if (obj4 != null || _0024rLwSEC._0024OrCBuW)
			{
				return true;
			}
			return _0024SQNFQT._0024vnTxuA;
		}
	}

	[Token(Token = "0x17000042")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x600022A")]
		[Address(RVA = "0x1A4E104", Offset = "0x1A4A104", Length = "0x94")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD60A8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v45 @ X8_v4+89]
			if ((nint)0 != 0)
			{
				return false;
			}
			return _0024rLwSEC._0024IVYkWz;
		}
	}

	[Token(Token = "0x17000043")]
	public static bool _0024RNniif
	{
		[Token(Token = "0x600022B")]
		[Address(RVA = "0x1A4E198", Offset = "0x1A4A198", Length = "0xC4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD60A8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v44 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v46 @ X8_v4+88]
			bool flag = (nint)0 == 0;
			object obj4 = !flag;
			if (obj4 != null || Application.isEditor)
			{
				return true;
			}
			return Debug.isDebugBuild;
		}
	}

	[Token(Token = "0x17000044")]
	public static ulong _0024rBVOZE
	{
		[Token(Token = "0x6000241")]
		[Address(RVA = "0x1A48460", Offset = "0x1A44460", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD60A8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v45 @ X8_v4+C8]
			ulong result;
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v45 @ X8_v4+C0]
				result = 0uL;
			}
			else
			{
				_ = 1;
				RuntimePlatform platform = Application.platform;
				bool flag = platform != RuntimePlatform.Android;
				result = 0uL;
				if (!flag)
				{
					result = _0024ypMWgh();
				}
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v101 @ X8_v7+98]
				object obj5 = 0;
			}
			return result;
		}
	}

	[Token(Token = "0x17000045")]
	private static bool _0024RDPaOs
	{
		[Token(Token = "0x6000244")]
		[Address(RVA = "0x1A52780", Offset = "0x1A4E780", Length = "0x68")]
		get
		{
			bool flag = (byte)_0024bBlagq._0024ZMneaX != 0;
			if (flag)
			{
				return flag;
			}
			Badge _ = _0024bBlagq._0024ZMneaX;
			return _0024bBlagq._0024pBMqOa(_);
		}
	}

	[Token(Token = "0x17000046")]
	public static ulong _0024yOjqiO
	{
		[Token(Token = "0x6000245")]
		[Address(RVA = "0x1A480EC", Offset = "0x1A440EC", Length = "0x110")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD60A8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v44 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v46 @ X8_v4+D0]
			ulong result = 0uL;
			// not recovered: Unmanaged memory load: [v46 @ X8_v4+D0]
			bool flag = (nint)0 == 0;
			object obj4 = !flag;
			if (obj4 == null)
			{
				string deviceUniqueIdentifier = SystemInfo.deviceUniqueIdentifier;
				string text = _0024heeIMv._0024GSIWlx(81);
				bool flag2 = deviceUniqueIdentifier == text;
				bool flag3 = !flag2;
				object obj5 = !flag3;
				result = 0uL;
				if (obj5 == null)
				{
					string text2 = _0024heeIMv._0024GSIWlx(82);
					string _ = text2 + deviceUniqueIdentifier;
					result = _0024CCyOOM._0024qMpZIU(_);
					object obj6 = obj;
					// not recovered: Unmanaged memory load: [v106 @ X8_v13+98]
					object obj7 = 0;
				}
			}
			return result;
		}
	}

	[Token(Token = "0x6000227")]
	[Address(RVA = "0x1A4DE34", Offset = "0x1A49E34", Length = "0x114")]
	public static string[] _0024UiEzog(params string[] _1)
	{
		string[] array = default;
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD4B68]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			if (_1.Length < 1)
			{
				goto IL_0142;
			}
			object obj2 = _1.Length & 0xFFFFFFFFL;
			object obj3 = array + 32;
			object obj4 = _1 + 32;
			object obj5 = 0;
			object obj6 = 0;
			while (true)
			{
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2);
				object obj7 = !flag;
				if (obj7 == null)
				{
					bool flag2 = obj5 == null;
					object obj8 = !flag2;
					if (obj8 == null)
					{
						obj5 = 1;
					}
					string text = _0024LysFVa((string)obj4);
					if (array == null)
					{
						break;
					}
					bool flag3 = (nint)obj6 < array.Length;
					object obj9 = !flag3;
					if (obj9 == null)
					{
						obj3 = text;
						// not recovered: Method not found @1833880
						obj2 = _1.Length;
						obj6++;
						obj4 += 8;
						if ((nint)obj6 < _1.Length)
						{
							continue;
						}
						goto IL_0142;
					}
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				break;
			}
		}
		return (string[])(object)new NullReferenceException();
		IL_0142:
		return array;
	}

	[Token(Token = "0x6000228")]
	[Address(RVA = "0x1A4DF48", Offset = "0x1A49F48", Length = "0xF8")]
	public static string _0024LysFVa(string _1)
	{
		byte[] array = Convert.FromBase64String(_1);
		char[] array2 = default;
		if (array != null)
		{
			// not recovered: Unmanaged memory load: [3CD5F70]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			if (array.Length < 1)
			{
				goto IL_0173;
			}
			object obj2 = array.Length & 0xFFFFFFFFL;
			object obj3 = array + 32;
			object obj4 = array2 + 32;
			object obj5 = 0;
			while (true)
			{
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2);
				object obj6 = !flag;
				if (obj6 == null)
				{
					if (array2 == null)
					{
						break;
					}
					bool flag2 = (nint)obj5 < array2.Length;
					object obj7 = !flag2;
					if (obj7 == null)
					{
						object obj8 = obj5 << 3;
						object obj9 = obj8 - obj5;
						object obj10 = obj9 + 90;
						object obj11 = obj10 & 0xFF;
						// not recovered: Unmanaged memory load: [v103 @ X9_v4+v113 @ X8_v9]
						object obj12 = 0 ^ obj11;
						obj5++;
						obj2 = array.Length;
						if ((nint)obj5 < array.Length)
						{
							continue;
						}
						goto IL_0173;
					}
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				break;
			}
		}
		return (string)(object)new NullReferenceException();
		IL_0173:
		return ((string)null).CreateString(array2);
	}

	[Token(Token = "0x600022C")]
	[Address(RVA = "0x1A4E25C", Offset = "0x1A4A25C", Length = "0x16C")]
	public static void _0024lIihLt()
	{
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
		object obj3 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
		object obj4 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
		object obj5 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
		object obj6 = 0;
		// not recovered: Method not found @26BF84C
		_0024HyMXIl._0024zBkPrj();
		object obj7 = obj;
		// not recovered: Unmanaged memory load: [v100 @ X8_v10+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v72 @ X8_v11+A0]
		((Queue<Vector3>)0).Clear();
		object obj9 = obj;
		// not recovered: Unmanaged memory load: [v101 @ X8_v12+98]
		object obj10 = 0;
		// not recovered: Method not found @26BF84C
		object obj11 = obj;
		// not recovered: Unmanaged memory load: [v102 @ X8_v14+98]
		object obj12 = 0;
		// not recovered: Method not found @26BF84C
		object obj13 = obj;
		// not recovered: Unmanaged memory load: [v104 @ X8_v16+98]
		object obj14 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v104 @ X8_v16+98]
		object obj15 = (nint)0 + (nint)184;
		// not recovered: Method not found @1833880
		object obj16 = obj;
		// not recovered: Unmanaged memory load: [v109 @ X8_v18+98]
		object obj17 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v109 @ X8_v18+98]
		object obj18 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v109 @ X8_v18+98]
		object obj19 = 0;
		// not recovered: Method not found @26BF84C
		object obj20 = obj;
		// not recovered: Unmanaged memory load: [v112 @ X8_v20+98]
		object obj21 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v112 @ X8_v20+98]
		object obj22 = (nint)0 + (nint)120;
		// not recovered: Method not found @1833880
		object obj23 = obj;
		// not recovered: Unmanaged memory load: [v118 @ X8_v22+98]
		object obj24 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v118 @ X8_v22+98]
		object obj25 = (nint)0 + (nint)128;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600022D")]
	[Address(RVA = "0x1A4E3C8", Offset = "0x1A4A3C8", Length = "0x168")]
	public static void _0024BEGnyL()
	{
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v48 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v51 @ X9_v1+90]
		bool flag = (UnityEngine.Object)0;
		bool flag2 = !flag;
		object obj4 = !flag2;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4940]
			object obj5 = 0;
			string text = _0024heeIMv._0024GSIWlx(68);
			GameObject gameObject = new GameObject(text);
			// not recovered: Unmanaged memory load: [3CD8260]
			object obj6 = 0;
			// not recovered: Method not found @1E8AC94
			object obj7 = obj;
			// not recovered: Unmanaged memory load: [v135 @ X8_v13+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v135 @ X8_v13+98]
			object obj9 = (nint)0 + (nint)144;
			// not recovered: Method not found @1833880
			object obj10 = obj;
			// not recovered: Unmanaged memory load: [v139 @ X8_v15+98]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v134 @ X8_v16+90]
			GameObject target = ((Component)0).gameObject;
			UnityEngine.Object.DontDestroyOnLoad(target);
			ulong num = _0024rBVOZE;
			object obj12 = obj;
			// not recovered: Unmanaged memory load: [v142 @ X8_v17+98]
			object obj13 = 0;
		}
	}

	[Token(Token = "0x600022E")]
	[Address(RVA = "0x1A4E530", Offset = "0x1A4A530", Length = "0x3D8")]
	private void Update()
	{
		// not recovered: Unmanaged memory load: [3CD8268]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj2 = 0;
		_0024qDEMvH obj3 = new _0024qDEMvH();
		float unscaledTime = Time.unscaledTime;
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		object obj12;
		if ((double)unscaledDeltaTime > 0.25)
		{
			object obj4 = obj2;
			// not recovered: Unmanaged memory load: [v92 @ X0_v73+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v95 @ X8_v42+D8]
			double num = 0.0;
			unscaledDeltaTime = unscaledTime + 6f;
			// not recovered: Unmanaged memory load: [v95 @ X8_v42+D8]
			float num2 = 0f - unscaledDeltaTime;
			bool flag = num2 < 0f;
			bool flag2 = num2 == 0f;
			// not recovered: Unmanaged memory load: [v95 @ X8_v42+D8]
			object obj6 = 0 ^ unscaledDeltaTime;
			// not recovered: Unmanaged memory load: [v95 @ X8_v42+D8]
			object obj7 = 0 ^ num2;
			object obj8 = obj6 & obj7;
			bool flag3 = (nint)obj8 < 0;
			bool flag4 = flag == flag3;
			object obj9 = !flag2;
			object obj10 = flag4 & obj9;
			object obj11 = ~obj10;
			if (obj11 == null)
			{
				// not recovered: Unmanaged memory load: [v95 @ X8_v42+D8]
				unscaledDeltaTime = 0f;
			}
			obj12 = 1;
		}
		else
		{
			double num = 0.25;
			obj12 = 0;
		}
		while (true)
		{
			object obj13 = obj2;
			bool flag5 = obj12 == null;
			object obj14 = !flag5;
			if (obj14 == null)
			{
				obj12 = 1;
			}
			// not recovered: Unmanaged memory load: [v157 @ X0_v69+98]
			object obj15 = 0;
			// not recovered: Unmanaged memory load: [v161 @ X8_v5+70]
			bool flag6 = ((ConcurrentQueue<System.__Canon>)0).TryDequeue(out var _);
			bool flag7 = !flag6;
			object obj16 = !flag7;
			if (obj16 != null)
			{
				// not recovered: Indirect call: [v119 @ stack_-38_v4 (System.__Canon)+18] (should have been resolved before IL gen)
				continue;
			}
			break;
		}
		float num3 = _0024NoumCn;
		if (!(unscaledTime < _0024NoumCn))
		{
			float num4 = unscaledTime;
			// not recovered: Unmanaged memory load: [A1DB10]
			num3 = num4 + 0f;
			_0024NoumCn = num3;
			_0024oTOArn();
		}
		_0024YabRqe();
		bool flag8 = _0024ZMneaX;
		bool flag9 = !flag8;
		object obj17 = !flag9;
		if (obj17 != null)
		{
			return;
		}
		bool isEditor = Application.isEditor;
		bool flag10 = !isEditor;
		object obj18 = !flag10;
		if (obj18 != null)
		{
			return;
		}
		bool isDebugBuild = Debug.isDebugBuild;
		bool flag11 = !isDebugBuild;
		object obj19 = !flag11;
		if (obj19 != null)
		{
			return;
		}
		object obj20 = this + 40;
		if (obj20 != null)
		{
			if (!((Task)obj20).IsCompleted)
			{
				return;
			}
			TaskStatus status = ((Task)obj20).Status;
			int num5;
			object obj21;
			bool flag14;
			if (status == TaskStatus.RanToCompletion)
			{
				int result2 = ((Task<int>)obj20).Result;
				obj20 = 0;
				// not recovered: Method not found @1833880
				bool flag12 = result2 < 1;
				num5 = result2;
				if (!flag12)
				{
					int num6 = _0024VZBShi + result2;
					obj21 = obj2;
					_0024VZBShi = num6;
					bool flag13 = num6 <= 1;
					flag14 = false;
					if (!flag13)
					{
						// not recovered: Unmanaged memory load: [v461 @ X8_v32+98]
						object obj22 = 0;
						_ = 1;
						flag14 = false;
					}
					goto IL_0624;
				}
			}
			else
			{
				obj20 = 0;
				// not recovered: Method not found @1833880
				num5 = 0;
			}
			obj21 = obj2;
			bool flag15 = num5 == 0;
			_0024VZBShi = 0;
			flag14 = flag15;
			goto IL_0624;
		}
		if (unscaledTime < _0024wxKxiN)
		{
			return;
		}
		// not recovered: Method not found @1A5803C
		UnityEngine.Object obj23 = default;
		if ((bool)obj23)
		{
			// not recovered: Method not found @1A5803C
			// not recovered: Unmanaged memory load: [v220 @ X0_v49+D8]
			bool flag16 = (nint)0 == 0;
			object obj24 = !flag16;
			if (obj24 != null)
			{
				return;
			}
		}
		string dataPath = Application.dataPath;
		object obj25 = obj3 + 24;
		obj25 = dataPath;
		// not recovered: Method not found @1833880
		RuntimePlatform platform = Application.platform;
		object obj26 = platform - 11;
		bool flag17 = obj26 == null;
		// not recovered: Unmanaged memory load: [3CD8270]
		object obj27 = 0;
		obj3._0024FIccXD = flag17;
		object obj28 = default;
		Func<int> function = new Func<int>(obj3, (IntPtr)obj28);
		// not recovered: Unmanaged memory load: [3CD8280]
		obj28 = 0;
		Task<int> task = Task.Run(function);
		obj20 = task;
		// not recovered: Method not found @1833880
		return;
		IL_0624:
		// not recovered: Unmanaged memory load: [v461 @ X8_v32+98]
		object obj29 = 0;
		float num7 = unscaledTime + 2f;
		_0024wxKxiN = num7;
	}

	[Token(Token = "0x600022F")]
	[Address(RVA = "0x1A4F7AC", Offset = "0x1A4B7AC", Length = "0x5B4")]
	private unsafe static int _0024kTHItz(string _1)
	{
		string value = _0024heeIMv._0024GSIWlx(0);
		bool flag6;
		object obj4 = default;
		bool flag9 = default;
		object obj8;
		object obj5;
		object obj7;
		object obj2;
		int num;
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD60A8]
			object obj = 0;
			bool flag = _1.EndsWith(value);
			bool flag2 = !flag;
			obj2 = 0;
			int num2 = default;
			byte[] array;
			bool flag8;
			object obj3;
			if (!flag2)
			{
				bool flag3 = File.Exists(_1);
				bool flag4 = !flag3;
				obj2 = 0;
				if (!flag4)
				{
					array = _0024yugFFa(_1);
					bool flag5 = array == null;
					bool flag7 = default;
					flag6 = flag7;
					flag8 = flag9;
					obj3 = obj4;
					num = num2;
					object obj6 = default;
					obj5 = obj6;
					obj7 = 0;
					obj8 = obj;
					if (!flag5)
					{
						bool flag10 = _0024qIXcOe(array);
						bool flag11 = !flag10;
						object obj9 = !flag11;
						flag6 = flag7;
						flag8 = flag9;
						obj3 = obj4;
						num = num2;
						obj5 = obj6;
						obj7 = 0;
						array = (byte[])flag10;
						obj8 = obj;
						if (obj9 == null)
						{
							return 2;
						}
					}
					goto IL_02a4;
				}
			}
			array = (byte[])obj;
			flag6 = true;
			flag8 = flag9;
			obj3 = obj4;
			num = num2;
			obj5 = 1;
			obj7 = obj2;
			obj8 = obj;
			goto IL_02a4;
		}
		NullReferenceException ex = new NullReferenceException();
		obj4 = -1;
		flag9 = obj4 == null;
		IEnumerable<string> enumerable = null;
		obj5 = 1;
		object obj10 = 0;
		NullReferenceException ex2 = ex;
		obj8 = 66646016;
		goto IL_0bb5;
		IL_0a87:
		object obj11;
		int num4;
		bool flag12;
		string text;
		if ((nint)obj11 == 1)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Unmanaged memory load: [3CD4FE8]
			object obj12 = 0;
			int num3 = default;
			num = ((int*)num3)->m_value;
			text = (string)((int*)num)->m_value;
			// not recovered: Method not found @1834088
			object obj14 = default;
			object obj13 = obj14 & 1;
			flag12 = obj13 == null;
			num4 = num3;
			if (!flag12)
			{
				// not recovered: Method not found @3AE3D80
				return 0;
			}
			goto IL_0b6d;
		}
		goto IL_0bb5;
		IL_0bb5:
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		obj11 = obj10;
		NullReferenceException ex3 = default;
		ex2 = ex3;
		goto IL_0a87;
		IL_0b6d:
		// not recovered: Method not found @3AE3E10
		object obj15 = ((int*)num4)->m_value;
		obj10 = 61775872 + 568;
		// not recovered: Method not found @3AE3E20
		obj2 = 0;
		// not recovered: Method not found @15D4AE8
		obj11 = obj10;
		NullReferenceException ex4 = default;
		ex2 = ex4;
		goto IL_0a87;
		IL_0918:
		throw new NullReferenceException();
		IL_0c7b:
		// not recovered: Unmanaged memory load: [v506 @ X0_v34+8]
		text = (string)0;
		// not recovered: Indirect call: [v506 @ X0_v34] (should have been resolved before IL gen)
		IEnumerable<string> enumerable2 = default;
		object obj18;
		IEnumerable<string> enumerable5;
		if (enumerable2 != null)
		{
			// not recovered: Unmanaged memory load: [3CD4D10]
			object obj16 = 0;
			// not recovered: Unmanaged memory load: [3CD82A8]
			obj5 = 0;
			object obj17 = obj18;
			object obj19 = obj7;
			IEnumerable<string> enumerable3 = enumerable2;
			IEnumerable<string> enumerable4 = default;
			object obj29 = default;
			while (true)
			{
				nint num5 = (nint)enumerable3;
				// not recovered: Unmanaged memory load: [v585 @ X8_v33 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
				num = 0;
				// not recovered: Unmanaged memory load: [v585 @ X8_v33 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
				if ((nint)0 == 0)
				{
					goto IL_05a3;
				}
				// not recovered: Unmanaged memory load: [v585 @ X8_v33 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+90]
				object obj20 = (nint)0 + (nint)8;
				bool flag13 = flag6;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v692 @ X10_v35-8]
					object obj3 = 0 - obj16;
					// not recovered: Unmanaged memory load: [v692 @ X10_v35-8]
					if (0 == (nint)obj16)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v585 @ X8_v33 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
					num = (int)(-1);
					obj3 = num - 1;
					bool flag8 = obj3 == null;
					obj17 = obj20 + 16;
					flag6 = num != 1;
					flag13 = flag6;
					obj20 = obj17;
					if (flag6)
					{
						continue;
					}
					goto IL_05a3;
				}
				num = (int)obj20;
				object obj21 = num5 + obj20;
				object obj22 = obj21 + 304;
				flag6 = flag13;
				obj17 = obj20;
				goto IL_0cf3;
				IL_06f0:
				// not recovered: Method not found @186D9C8
				obj19 = 0;
				goto IL_0d79;
				IL_0d79:
				// not recovered: Unmanaged memory load: [v888 @ X0_v60+8]
				text = (string)0;
				// not recovered: Indirect call: [v888 @ X0_v60] (should have been resolved before IL gen)
				if (enumerable4 != null)
				{
					object obj23 = obj8;
					// not recovered: Unmanaged memory load: [v892 @ X8_v41+98]
					object obj24 = 0;
					// not recovered: Unmanaged memory load: [v560 @ X8_v42+30]
					string text2 = (string)0;
					// not recovered: Unmanaged memory load: [v560 @ X8_v42+30]
					bool flag14 = ((string)(object)enumerable4).StartsWith((string)0);
					bool flag15 = !flag14;
					obj19 = 0;
					if (!flag15)
					{
						string text3 = ((string)(object)enumerable4).Substring(10);
						flag12 = text3 == null;
						obj19 = 0;
						text = (string)10;
						enumerable5 = enumerable4;
						if (flag12)
						{
							goto IL_08f8;
						}
						string text4 = text3.Trim();
						string text5 = _0024heeIMv._0024GSIWlx(70);
						bool flag16 = text4 != text5;
						bool flag17 = !flag16;
						object obj25 = !flag17;
						obj19 = 0;
						text2 = text5;
						obj18 = obj17;
						obj7 = 0;
						text = text5;
						if (obj25 != null)
						{
							num4 = 1;
							goto IL_0ded;
						}
					}
					bool flag18 = enumerable2 == null;
					object obj26 = !flag18;
					obj18 = obj17;
					obj7 = obj19;
					text = text2;
					enumerable3 = enumerable2;
					if (obj26 == null)
					{
						break;
					}
					continue;
				}
				NullReferenceException ex5 = new NullReferenceException();
				enumerable5 = enumerable4;
				goto IL_08ea;
				IL_08f8:
				NullReferenceException ex6 = new NullReferenceException();
				object obj27 = (object)(&enumerable);
				obj7 = obj19;
				goto IL_0918;
				IL_05a3:
				// not recovered: Method not found @186D9C8
				obj19 = 0;
				goto IL_0cf3;
				IL_0cf3:
				// not recovered: Unmanaged memory load: [v734 @ X0_v53+8]
				text = (string)0;
				// not recovered: Indirect call: [v734 @ X0_v53] (should have been resolved before IL gen)
				object obj28 = obj29 & 1;
				if (obj28 != null)
				{
					flag12 = enumerable2 == null;
					enumerable5 = enumerable2;
					if (flag12)
					{
						goto IL_08ea;
					}
					nint num6 = (nint)enumerable2;
					// not recovered: Unmanaged memory load: [v793 @ X8_v38 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
					num = 0;
					// not recovered: Unmanaged memory load: [v793 @ X8_v38 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
					if ((nint)0 == 0)
					{
						goto IL_06f0;
					}
					// not recovered: Unmanaged memory load: [v793 @ X8_v38 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+90]
					object obj30 = (nint)0 + (nint)8;
					bool flag19 = flag6;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v873 @ X10_v30-8]
						object obj3 = 0 - obj5;
						// not recovered: Unmanaged memory load: [v873 @ X10_v30-8]
						if (0 == (nint)obj5)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v793 @ X8_v38 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
						num = (int)(-1);
						obj3 = num - 1;
						bool flag8 = obj3 == null;
						obj17 = obj30 + 16;
						flag6 = num != 1;
						flag19 = flag6;
						obj30 = obj17;
						if (flag6)
						{
							continue;
						}
						goto IL_06f0;
					}
					num = (int)obj30;
					object obj31 = num6 + obj30;
					object obj32 = obj31 + 304;
					flag6 = flag19;
					obj17 = obj30;
					goto IL_0d79;
				}
				obj18 = obj17;
				obj7 = obj19;
				num4 = 0;
				goto IL_0ded;
				IL_0b35:
				OutOfMemoryException ex7 = new OutOfMemoryException();
				flag12 = true;
				// not recovered: Method not found @186C100
				obj27 = (object)(&enumerable);
				obj2 = obj7;
				goto IL_0b6d;
				IL_0e3e:
				// not recovered: Unmanaged memory load: [v826 @ X0_v43+8]
				text = (string)0;
				// not recovered: Indirect call: [v826 @ X0_v43] (should have been resolved before IL gen)
				goto IL_0b35;
				IL_0ded:
				object obj33 = (object)(&enumerable);
				object obj34 = obj33;
				if (obj33 != null)
				{
					object obj35 = obj34;
					// not recovered: Unmanaged memory load: [3CD4D08]
					obj18 = 0;
					// not recovered: Unmanaged memory load: [v704 @ X8_v26+126]
					num = 0;
					// not recovered: Unmanaged memory load: [v704 @ X8_v26+126]
					if ((nint)0 == 0)
					{
						goto IL_0a2f;
					}
					// not recovered: Unmanaged memory load: [v704 @ X8_v26+90]
					object obj36 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v781 @ X10_v18-8]
						if (0 == (nint)obj18)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v704 @ X8_v26+126]
						num = (int)(-1);
						obj18 = obj36 + 16;
						bool flag20 = num != 1;
						obj36 = obj18;
						if (flag20)
						{
							continue;
						}
						goto IL_0a2f;
					}
					num = (int)obj36;
					object obj37 = obj35 + obj36;
					object obj38 = obj37 + 304;
					goto IL_0e3e;
				}
				goto IL_0b35;
				IL_0a2f:
				// not recovered: Method not found @186D9C8
				obj7 = 0;
				goto IL_0e3e;
				IL_08ea:
				NullReferenceException ex8 = new NullReferenceException();
				goto IL_08f8;
			}
		}
		throw new NullReferenceException();
		IL_047a:
		// not recovered: Method not found @186D9C8
		obj7 = 0;
		goto IL_0c7b;
		IL_02a4:
		if (_0024GHvoEV())
		{
			return 1;
		}
		object obj39 = obj8;
		// not recovered: Unmanaged memory load: [v229 @ X8_v13+98]
		object obj40 = 0;
		// not recovered: Unmanaged memory load: [v230 @ X8_v14+28]
		IEnumerable<string> enumerable6 = File.ReadLines((string)0);
		flag12 = enumerable6 == null;
		enumerable = null;
		text = null;
		enumerable5 = enumerable6;
		if (flag12)
		{
			goto IL_0918;
		}
		nint num7 = (nint)enumerable6;
		// not recovered: Unmanaged memory load: [3CD82A0]
		obj18 = 0;
		// not recovered: Unmanaged memory load: [v340 @ X8_v17 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
		num = 0;
		// not recovered: Unmanaged memory load: [v340 @ X8_v17 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
		if ((nint)0 == 0)
		{
			goto IL_047a;
		}
		// not recovered: Unmanaged memory load: [v340 @ X8_v17 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+90]
		object obj41 = (nint)0 + (nint)8;
		bool flag21 = flag6;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v444 @ X10_v40-8]
			object obj3 = 0 - obj18;
			// not recovered: Unmanaged memory load: [v444 @ X10_v40-8]
			if (0 == (nint)obj18)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v340 @ X8_v17 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
			num = (int)(-1);
			obj3 = num - 1;
			bool flag8 = obj3 == null;
			obj18 = obj41 + 16;
			flag6 = num != 1;
			flag21 = flag6;
			obj41 = obj18;
			if (flag6)
			{
				continue;
			}
			goto IL_047a;
		}
		num = (int)obj41;
		object obj42 = num7 + obj41;
		object obj43 = obj42 + 304;
		flag6 = flag21;
		obj18 = obj41;
		goto IL_0c7b;
	}

	[Token(Token = "0x6000230")]
	[Address(RVA = "0x1A50AF0", Offset = "0x1A4CAF0", Length = "0x218")]
	private unsafe static int _0024SbkLrr(string _1, ref byte[] _2)
	{
		// not recovered: Unmanaged memory load: [3CD82B0]
		object obj = 0;
		FileStream fileStream = new FileStream(_1, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 4096);
		byte[] array = _2;
		bool flag = _2 == null;
		FileShare fileShare = FileShare.ReadWrite;
		FileAccess fileAccess = FileAccess.Read;
		FileMode fileMode = FileMode.Open;
		if (flag)
		{
			goto IL_01de;
		}
		// not recovered: Unmanaged memory load: [3CD82D0]
		object obj2 = 0;
		FileShare fileShare2 = FileShare.ReadWrite;
		FileAccess fileAccess2 = FileAccess.Read;
		FileMode fileMode2 = FileMode.Open;
		byte[] array2 = _2;
		FileMode fileMode3 = (FileMode)0;
		object obj3 = default;
		object obj4;
		OutOfMemoryException ex;
		while (true)
		{
			if (fileMode3 == (FileMode)array2.Length)
			{
				int newSize = (int)fileMode3 << 1;
				fileMode2 = (FileMode)obj2;
				Array.Resize(ref _2, newSize);
				array2 = _2;
				bool flag2 = _2 == null;
				fileShare = fileShare2;
				fileAccess = fileAccess2;
				fileMode = (FileMode)obj2;
				array = _2;
				if (flag2)
				{
					break;
				}
			}
			bool flag3 = fileStream == null;
			fileShare = fileShare2;
			fileAccess = fileAccess2;
			fileMode = fileMode2;
			array = array2;
			if (flag3)
			{
				goto IL_01ec;
			}
			nint num = (nint)fileStream;
			// not recovered: Unmanaged memory load: [v115 @ X8_v22 (Il2CppClass<System.IO.FileStream>)+358]
			fileShare = FileShare.None;
			fileAccess = (FileAccess)(array2.Length - fileMode3);
			// not recovered: Indirect call: [v115 @ X8_v22 (Il2CppClass<System.IO.FileStream>)+350] (should have been resolved before IL gen)
			bool flag4 = (nint)obj3 <= 0;
			obj4 = 0;
			ex = null;
			fileMode = fileMode3;
			if (!flag4)
			{
				array = _2;
				FileMode fileMode4 = (FileMode)(obj3 + fileMode3);
				bool flag5 = _2 == null;
				object obj5 = !flag5;
				fileMode = fileMode3;
				// not recovered: Unmanaged memory load: [v115 @ X8_v22 (Il2CppClass<System.IO.FileStream>)+358]
				fileShare2 = FileShare.None;
				fileAccess2 = fileAccess;
				fileMode2 = fileMode3;
				array2 = _2;
				fileMode3 = fileMode4;
				if (obj5 != null)
				{
					continue;
				}
				goto IL_01de;
			}
			goto IL_0468;
		}
		goto IL_01fa;
		IL_01fa:
		NullReferenceException ex2 = new NullReferenceException();
		NullReferenceException ex3;
		if ((nint)array == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj4 = 1;
			ex = null;
		}
		else
		{
			bool flag6 = (nint)array != 1;
			ex3 = ex2;
			if (flag6)
			{
				goto IL_04b6;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj4 = 0;
			object obj6 = default;
			ex = (OutOfMemoryException)obj6;
		}
		array2 = array;
		fileMode3 = (FileMode)0;
		goto IL_0468;
		IL_0468:
		object obj8 = default;
		object obj7 = (object)(&obj8);
		object obj9 = obj7;
		if (obj7 != null)
		{
			object obj10 = obj9;
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v256 @ X8_v10+126]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v256 @ X8_v10+126]
			if ((nint)0 == 0)
			{
				goto IL_0360;
			}
			// not recovered: Unmanaged memory load: [v256 @ X8_v10+90]
			object obj13 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v388 @ X10_v10-8]
				if (0 == (nint)obj11)
				{
					break;
				}
				obj12--;
				obj13 += 16;
				if ((nint)obj12 != 1)
				{
					continue;
				}
				goto IL_0360;
			}
			object obj14 = obj10 + obj13;
			object obj15 = obj14 + 304;
			goto IL_04fd;
		}
		goto IL_051c;
		IL_04b6:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		int result = default;
		return result;
		IL_051c:
		bool flag7 = ex == null;
		object obj16 = !flag7;
		if (obj16 == null)
		{
			bool flag8 = obj4 == null;
			object obj17 = !flag8;
			OutOfMemoryException ex4 = ex;
			if (obj17 == null)
			{
				return (int)fileMode3;
			}
		}
		else
		{
			OutOfMemoryException ex4 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		array = array2;
		NullReferenceException ex5 = default;
		ex3 = ex5;
		goto IL_04b6;
		IL_0360:
		// not recovered: Method not found @186D9C8
		fileMode = (FileMode)0;
		goto IL_04fd;
		IL_04fd:
		// not recovered: Unmanaged memory load: [v415 @ X0_v17+8]
		array2 = (byte[])0;
		// not recovered: Indirect call: [v415 @ X0_v17] (should have been resolved before IL gen)
		goto IL_051c;
		IL_01de:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_01ec;
		IL_01ec:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_01fa;
	}

	[Token(Token = "0x6000231")]
	[Address(RVA = "0x1A50778", Offset = "0x1A4C778", Length = "0x378")]
	private unsafe static bool _0024GHvoEV()
	{
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v62 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v62 @ X0_v3+98]
		ref byte[] _ = ref *(byte[]*)((nint)0 + (nint)168);
		// not recovered: Unmanaged memory load: [v64 @ X8_v4+20]
		int num = _0024SbkLrr((string)0, ref _);
		if (num >= 1)
		{
			int num2 = 0;
			object obj4 = 0;
			bool flag13;
			string text = default;
			do
			{
				IL_0814:
				object obj5 = obj;
				int count = num - num2;
				// not recovered: Unmanaged memory load: [v223 @ X8_v8+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v229 @ X8_v9+A8]
				int num3 = Array.IndexOf((byte[])0, (byte)10, num2, count);
				object obj7 = obj;
				bool flag = num3 < 0;
				int num4 = num3 ^ num3;
				int num5 = num3 & num4;
				bool flag2 = num5 < 0;
				bool flag3 = flag == flag2;
				object obj8 = !flag3;
				object obj9 = ~obj8;
				int num6 = ((obj9 != null) ? num3 : num);
				// not recovered: Unmanaged memory load: [v292 @ X8_v10+98]
				object obj10 = 0;
				int count2 = num6 - num2;
				int num7 = num6 + 1;
				// not recovered: Unmanaged memory load: [v372 @ X8_v11+A8]
				int num8 = Array.IndexOf((byte[])0, (byte)47, num2, count2);
				int num9 = (int)(num8 & 0x80000000L);
				bool flag4 = num9 == 0;
				object obj11 = !flag4;
				bool flag10;
				object obj18;
				nint num12;
				if (obj11 == null)
				{
					object obj12 = obj;
					int count3 = num8 - num2;
					// not recovered: Unmanaged memory load: [v379 @ X8_v13+98]
					object obj13 = 0;
					// not recovered: Unmanaged memory load: [v385 @ X8_v14+A8]
					int num10 = Array.IndexOf((byte[])0, (byte)32, num2, count3);
					int num11 = (int)(num10 & 0x80000000L);
					bool flag5 = num11 == 0;
					object obj14 = !flag5;
					if (obj14 == null)
					{
						object obj15 = num10 + 4;
						if ((nint)obj15 < num8)
						{
							object obj16 = obj;
							// not recovered: Unmanaged memory load: [v419 @ X8_v16+98]
							object obj17 = 0;
							// not recovered: Unmanaged memory load: [v420 @ X8_v17+A8]
							num12 = 0;
							// not recovered: Unmanaged memory load: [v420 @ X8_v17+A8]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v116 @ X9_v4 (Il2CppClass<System.Text.Encoding>)+18]
								obj18 = 0;
								object obj19 = num10 + 1;
								// not recovered: Unmanaged memory load: [v116 @ X9_v4 (Il2CppClass<System.Text.Encoding>)+18]
								bool flag6 = (nint)obj19 < 0;
								object obj20 = !flag6;
								if (obj20 == null)
								{
									// not recovered: Unmanaged memory load: [v420 @ X8_v17+A8]
									object obj21 = 0 + obj19;
									// not recovered: Unmanaged memory load: [v469 @ X11_v8+20]
									if ((nint)0 != 114)
									{
										goto IL_02ca;
									}
									object obj22 = num10 + 2;
									// not recovered: Unmanaged memory load: [v116 @ X9_v4 (Il2CppClass<System.Text.Encoding>)+18]
									bool flag7 = (nint)obj22 < 0;
									object obj23 = !flag7;
									if (obj23 == null)
									{
										// not recovered: Unmanaged memory load: [v420 @ X8_v17+A8]
										object obj24 = 0 + obj22;
										// not recovered: Unmanaged memory load: [v538 @ X11_v20+20]
										if ((nint)0 != 45)
										{
											goto IL_02ca;
										}
										object obj25 = num10 + 3;
										// not recovered: Unmanaged memory load: [v116 @ X9_v4 (Il2CppClass<System.Text.Encoding>)+18]
										bool flag8 = (nint)obj25 < 0;
										object obj26 = !flag8;
										if (obj26 == null)
										{
											// not recovered: Unmanaged memory load: [v420 @ X8_v17+A8]
											object obj27 = 0 + obj25;
											// not recovered: Unmanaged memory load: [v577 @ X11_v23+20]
											object obj28 = -120;
											bool flag9 = obj28 == null;
											flag10 = flag9;
											goto IL_0747;
										}
									}
								}
								goto IL_0697;
							}
							goto IL_06a5;
						}
					}
				}
				goto IL_0410;
				IL_05f2:
				object obj29 = obj;
				// not recovered: Unmanaged memory load: [v671 @ X8_v26+98]
				object obj30 = 0;
				// not recovered: Unmanaged memory load: [v468 @ X8_v27+B0]
				ulong num13;
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v468 @ X8_v27+B0]
					bool flag11 = ((HashSet<ulong>)0).Add(num13);
					bool flag12 = num7 < num;
					num2 = num7;
					if (!flag12)
					{
						return false;
					}
					goto IL_0814;
				}
				goto IL_06a5;
				IL_0689:
				return true;
				IL_0697:
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				goto IL_06a5;
				IL_0410:
				flag13 = num7 < num;
				num2 = num7;
				continue;
				IL_02ca:
				flag10 = false;
				goto IL_0747;
				IL_0747:
				num13 = (flag10 ? 7809847782465536322uL : 14695981039346656037uL);
				object obj31 = num6 - num8;
				bool flag14 = num6 <= num8;
				ulong num14 = 7809847782465536322uL;
				if (flag14)
				{
					goto IL_03b4;
				}
				object obj32 = num12 + num8;
				obj18 -= num8;
				bool flag15 = (nint)obj18 < num8;
				object obj33 = !flag15;
				int num15 = ~num8;
				object obj34 = ~obj33;
				object obj35 = ~obj34;
				if (obj35 == null)
				{
					obj18 = 0;
				}
				nint num16 = num6 - num8;
				num14 = (ulong)(num6 + num15);
				object obj36 = obj32 + 32;
				while (true)
				{
					bool flag16 = (long)obj18 < (long)num14;
					object obj37 = !flag16;
					object obj38 = obj18 - num14;
					bool flag17 = obj38 == null;
					object obj39 = ~obj37;
					object obj40 = obj39 | flag17;
					if (obj40 != null)
					{
						break;
					}
					num12 = num16 - 1;
					long num17 = (long)(num13 ^ obj36);
					num13 = (ulong)(num17 * 1099511628211L);
					if (num12 != 1)
					{
						continue;
					}
					goto IL_03b4;
				}
				goto IL_0697;
				IL_03b4:
				// not recovered: Unmanaged memory load: [v420 @ X8_v17+B0]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v420 @ X8_v17+B0]
					if (((HashSet<ulong>)0).Contains(num13))
					{
						goto IL_0410;
					}
					Encoding uTF = Encoding.UTF8;
					if (uTF != null)
					{
						object obj41 = obj;
						num12 = (nint)uTF;
						// not recovered: Unmanaged memory load: [v640 @ X8_v21+98]
						object obj42 = 0;
						// not recovered: Indirect call: [v116 @ X9_v4 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
						bool flag18 = _0024yqfnEs(text);
						bool flag19 = !flag18;
						object obj43 = !flag19;
						if (obj43 == null)
						{
							if (flag10)
							{
								bool flag20 = obj4 == null;
								object obj44 = !flag20;
								if (obj44 == null)
								{
									obj4 = 1;
								}
								string value = _0024heeIMv._0024GSIWlx(71);
								if (text == null)
								{
									goto IL_06a5;
								}
								if (text.EndsWith(value))
								{
									object obj45 = obj;
									// not recovered: Unmanaged memory load: [v691 @ X8_v32+98]
									object obj46 = 0;
									// not recovered: Unmanaged memory load: [v659 @ X8_v33+38]
									bool flag21 = text.Contains((string)0);
									bool flag22 = !flag21;
									object obj47 = !flag22;
									if (obj47 == null)
									{
										object obj48 = obj;
										// not recovered: Unmanaged memory load: [v695 @ X8_v34+98]
										object obj49 = 0;
										// not recovered: Unmanaged memory load: [v660 @ X8_v35+40]
										bool flag23 = text.Contains((string)0);
										bool flag24 = !flag23;
										object obj50 = !flag24;
										if (obj50 == null)
										{
											goto IL_05f2;
										}
									}
									goto IL_0689;
								}
							}
							goto IL_05f2;
						}
						goto IL_0689;
					}
				}
				goto IL_06a5;
				IL_06a5:
				NullReferenceException ex2 = new NullReferenceException();
				return (byte)(int)ex2 != 0;
			}
			while (flag13);
		}
		return false;
	}

	[Token(Token = "0x6000232")]
	[Address(RVA = "0x1A50DE8", Offset = "0x1A4CDE8", Length = "0x440")]
	private unsafe static int _0024TtycBS(string _1)
	{
		string directoryName = Path.GetDirectoryName(_1);
		IEnumerable<string> enumerable = Directory.EnumerateFileSystemEntries(directoryName);
		bool flag = enumerable == null;
		string text = null;
		if (flag)
		{
			goto IL_053d;
		}
		nint num = (nint)enumerable;
		// not recovered: Unmanaged memory load: [3CD82A0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v72 @ X8_v12 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [v72 @ X8_v12 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
		if ((nint)0 == 0)
		{
			goto IL_0126;
		}
		// not recovered: Unmanaged memory load: [v72 @ X8_v12 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+90]
		object obj3 = (nint)0 + (nint)8;
		bool flag3 = default;
		bool flag2 = flag3;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v189 @ X10_v33-8]
			object obj4 = 0 - obj;
			// not recovered: Unmanaged memory load: [v189 @ X10_v33-8]
			if (0 == (nint)obj)
			{
				break;
			}
			obj2--;
			obj4 = obj2 - 1;
			bool flag4 = obj4 == null;
			obj = obj3 + 16;
			flag3 = (nint)obj2 != 1;
			flag2 = flag3;
			obj3 = obj;
			if (flag3)
			{
				continue;
			}
			goto IL_0126;
		}
		object obj5 = num + obj3;
		object obj6 = obj5 + 304;
		flag3 = flag2;
		obj = obj3;
		goto IL_078e;
		IL_09e3:
		string text2;
		object obj13 = default;
		NullReferenceException ex;
		if ((nint)text2 == 1)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Unmanaged memory load: [3CD4FE8]
			object obj7 = 0;
			object obj9 = default;
			object obj8 = obj9;
			// not recovered: Method not found @1834088
			object obj11 = default;
			object obj10 = obj11 & 1;
			if (obj10 != null)
			{
				// not recovered: Method not found @3AE3D80
				return 0;
			}
			// not recovered: Method not found @3AE3E10
			object obj12 = obj9;
			text = (string)(61775872 + 568);
			// not recovered: Method not found @3AE3E20
			// not recovered: Method not found @3AE3D80
			obj13 = 0;
			NullReferenceException ex2 = default;
			ex = ex2;
		}
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		int result = default;
		return result;
		IL_0126:
		// not recovered: Method not found @186D9C8
		obj13 = 0;
		goto IL_078e;
		IL_078e:
		// not recovered: Unmanaged memory load: [v218 @ X0_v25+8]
		text = (string)0;
		// not recovered: Indirect call: [v218 @ X0_v25] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [3CD82A8]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj16 = 0;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj17 = 0;
		object obj18 = 0;
		object obj19 = default;
		object obj26 = default;
		string path = default;
		NullReferenceException ex5 = default;
		object obj42 = default;
		while (true)
		{
			if (obj19 != null)
			{
				object obj20 = obj19;
				// not recovered: Unmanaged memory load: [v347 @ X8_v19+126]
				object obj21 = 0;
				// not recovered: Unmanaged memory load: [v347 @ X8_v19+126]
				if ((nint)0 == 0)
				{
					goto IL_023e;
				}
				// not recovered: Unmanaged memory load: [v347 @ X8_v19+90]
				object obj22 = (nint)0 + (nint)8;
				bool flag5 = flag3;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v437 @ X10_v28-8]
					object obj4 = 0 - obj14;
					// not recovered: Unmanaged memory load: [v437 @ X10_v28-8]
					if (0 == (nint)obj14)
					{
						break;
					}
					obj21--;
					obj4 = obj21 - 1;
					bool flag4 = obj4 == null;
					obj = obj22 + 16;
					flag3 = (nint)obj21 != 1;
					flag5 = flag3;
					obj22 = obj;
					if (flag3)
					{
						continue;
					}
					goto IL_023e;
				}
				object obj23 = obj20 + obj22;
				object obj24 = obj23 + 304;
				flag3 = flag5;
				obj = obj22;
				goto IL_0837;
			}
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_0521;
			IL_0954:
			object obj25 = (object)(&obj26);
			object obj27 = obj25;
			if (obj25 != null)
			{
				object obj28 = obj27;
				// not recovered: Unmanaged memory load: [v597 @ X8_v27+126]
				object obj29 = 0;
				// not recovered: Unmanaged memory load: [v597 @ X8_v27+126]
				if ((nint)0 == 0)
				{
					goto IL_05ed;
				}
				// not recovered: Unmanaged memory load: [v597 @ X8_v27+90]
				object obj30 = (nint)0 + (nint)8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v694 @ X10_v17-8]
					if (0 == (nint)obj17)
					{
						break;
					}
					obj29--;
					obj30 += 16;
					if ((nint)obj29 != 1)
					{
						continue;
					}
					goto IL_05ed;
				}
				object obj31 = obj28 + obj30;
				object obj32 = obj31 + 304;
				goto IL_09c4;
			}
			goto IL_0634;
			IL_08bc:
			// not recovered: Indirect call: [v678 @ X0_v51] (should have been resolved before IL gen)
			string fileName = Path.GetFileName(path);
			bool flag6 = fileName == null;
			text = null;
			if (flag6)
			{
				goto IL_052f;
			}
			string text3 = fileName.ToLowerInvariant();
			bool flag7 = obj18 == null;
			object obj33 = !flag7;
			if (obj33 == null)
			{
				obj18 = 1;
			}
			bool flag8 = _0024yqfnEs(text3);
			bool flag9 = !flag8;
			object obj34 = !flag9;
			object obj35 = obj13;
			string text4 = null;
			if (obj34 == null)
			{
				object obj36 = obj16;
				// not recovered: Unmanaged memory load: [v733 @ X8_v36+98]
				object obj37 = 0;
				// not recovered: Unmanaged memory load: [v734 @ X8_v37+48]
				text4 = (string)0;
				// not recovered: Unmanaged memory load: [v734 @ X8_v37+48]
				bool flag10 = text3 == (string)0;
				bool flag11 = !flag10;
				object obj38 = !flag11;
				obj35 = 0;
				if (obj38 == null)
				{
					object obj39 = obj16;
					// not recovered: Unmanaged memory load: [v742 @ X8_v38+98]
					object obj40 = 0;
					// not recovered: Unmanaged memory load: [v324 @ X8_v39+50]
					text4 = (string)0;
					// not recovered: Unmanaged memory load: [v324 @ X8_v39+50]
					bool flag12 = text3 == (string)0;
					bool flag13 = !flag12;
					obj35 = 0;
					obj13 = 0;
					// not recovered: Unmanaged memory load: [v324 @ X8_v39+50]
					text = (string)0;
					if (flag13)
					{
						continue;
					}
				}
			}
			obj13 = obj35;
			text = text4;
			int num2 = 2;
			goto IL_0954;
			IL_0634:
			OutOfMemoryException ex4 = new OutOfMemoryException();
			// not recovered: Method not found @186C100
			// not recovered: Method not found @15D4AE8
			text2 = text;
			ex = ex5;
			break;
			IL_0521:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_052f;
			IL_023e:
			// not recovered: Method not found @186D9C8
			obj13 = 0;
			goto IL_0837;
			IL_0837:
			// not recovered: Unmanaged memory load: [v518 @ X0_v34+8]
			text = (string)0;
			// not recovered: Indirect call: [v518 @ X0_v34] (should have been resolved before IL gen)
			object obj41 = obj42 & 1;
			if (obj41 != null)
			{
				if (obj19 == null)
				{
					goto IL_0521;
				}
				object obj43 = obj19;
				// not recovered: Unmanaged memory load: [v539 @ X8_v31+126]
				object obj44 = 0;
				// not recovered: Unmanaged memory load: [v539 @ X8_v31+126]
				if ((nint)0 == 0)
				{
					goto IL_0373;
				}
				// not recovered: Unmanaged memory load: [v539 @ X8_v31+90]
				object obj45 = (nint)0 + (nint)8;
				bool flag14 = flag3;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v633 @ X10_v23-8]
					object obj4 = 0 - obj15;
					// not recovered: Unmanaged memory load: [v633 @ X10_v23-8]
					if (0 == (nint)obj15)
					{
						break;
					}
					obj44--;
					obj4 = obj44 - 1;
					bool flag4 = obj4 == null;
					obj = obj45 + 16;
					flag3 = (nint)obj44 != 1;
					flag14 = flag3;
					obj45 = obj;
					if (flag3)
					{
						continue;
					}
					goto IL_0373;
				}
				object obj46 = obj43 + obj45;
				object obj47 = obj46 + 304;
				flag3 = flag14;
				obj = obj45;
				goto IL_08bc;
			}
			num2 = 0;
			goto IL_0954;
			IL_0373:
			// not recovered: Method not found @186D9C8
			obj13 = 0;
			goto IL_08bc;
			IL_09c4:
			// not recovered: Unmanaged memory load: [v710 @ X0_v45+8]
			text = (string)0;
			// not recovered: Indirect call: [v710 @ X0_v45] (should have been resolved before IL gen)
			goto IL_0634;
			IL_052f:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_053d;
			IL_05ed:
			// not recovered: Method not found @186D9C8
			obj13 = 0;
			goto IL_09c4;
		}
		goto IL_09e3;
		IL_053d:
		NullReferenceException ex8 = new NullReferenceException();
		text2 = text;
		ex = ex8;
		goto IL_09e3;
	}

	[Token(Token = "0x6000233")]
	[Address(RVA = "0x1A50D08", Offset = "0x1A4CD08", Length = "0xE0")]
	private static bool _0024yqfnEs(string _1)
	{
		object obj9;
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD60A8]
			object obj = 0;
			string text = _1.ToLowerInvariant();
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v131 @ X8_v6+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v97 @ X8_v7+10]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v97 @ X8_v7+10]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v101 @ X20_v6+18]
				bool flag = (nint)0 < (nint)0;
				// not recovered: Unmanaged memory load: [v101 @ X20_v6+18]
				bool flag2 = (nint)0 == 0;
				// not recovered: Unmanaged memory load: [v101 @ X20_v6+18]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v101 @ X20_v6+18]
				object obj5 = num ^ 0;
				// not recovered: Unmanaged memory load: [v101 @ X20_v6+18]
				object obj6 = 0 & obj5;
				bool flag3 = (nint)obj6 < 0;
				bool flag4 = flag == flag3;
				object obj7 = !flag2;
				object obj8 = flag4 & obj7;
				// not recovered: Unmanaged memory load: [v101 @ X20_v6+18]
				bool flag5 = (nint)0 < (nint)1;
				obj9 = obj8;
				if (flag5)
				{
					goto IL_026a;
				}
				// not recovered: Unmanaged memory load: [v101 @ X20_v6+18]
				object obj10 = 0 & 0xFFFFFFFFL;
				// not recovered: Unmanaged memory load: [v97 @ X8_v7+10]
				object obj11 = (nint)0 + (nint)32;
				object obj12 = 0;
				object obj13 = obj8;
				while (true)
				{
					bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10);
					object obj14 = !flag6;
					if (obj14 != null)
					{
						break;
					}
					if (text != null)
					{
						// not recovered: Unmanaged memory load: [v49 @ X23_v5+v51 @ X22_v6*8]
						bool flag7 = text.Contains((string)0);
						bool flag8 = !flag7;
						object obj15 = !flag8;
						obj9 = obj13;
						if (obj15 == null)
						{
							// not recovered: Unmanaged memory load: [v101 @ X20_v6+18]
							obj10 = 0;
							obj12++;
							object obj16 = obj12;
							// not recovered: Unmanaged memory load: [v101 @ X20_v6+18]
							object obj17 = obj16 - 0;
							bool flag9 = (nint)obj17 < 0;
							object obj18 = obj12;
							// not recovered: Unmanaged memory load: [v101 @ X20_v6+18]
							object obj19 = obj18 ^ 0;
							object obj20 = obj12 ^ obj17;
							object obj21 = obj19 & obj20;
							bool flag10 = (nint)obj21 < 0;
							bool flag11 = flag9 == flag10;
							object obj22 = !flag11;
							object obj23 = obj12;
							// not recovered: Unmanaged memory load: [v101 @ X20_v6+18]
							bool flag12 = (nint)obj23 < 0;
							obj9 = obj22;
							obj13 = obj22;
							if (flag12)
							{
								continue;
							}
						}
						goto IL_026a;
					}
					goto IL_027d;
				}
				goto IL_028b;
			}
		}
		goto IL_027d;
		IL_028b:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
		IL_026a:
		return (byte)(obj9 & 1) != 0;
		IL_027d:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_028b;
	}

	[Token(Token = "0x6000234")]
	[Address(RVA = "0x1A506F0", Offset = "0x1A4C6F0", Length = "0x88")]
	public static bool _0024qIXcOe(byte[] _1)
	{
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
		object _2 = 0;
		if (_0024jZFQRy(_1, (byte[])_2))
		{
			return true;
		}
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [v56 @ X8_v5+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v60 @ X8_v6+8]
		return _0024jZFQRy(_1, (byte[])0);
	}

	[Token(Token = "0x6000235")]
	[Address(RVA = "0x1A51228", Offset = "0x1A4D228", Length = "0xA0")]
	private static bool _0024jZFQRy(byte[] _1, byte[] _2)
	{
		if (_1 != null && _2 != null)
		{
			if (_1.Length != _2.Length)
			{
				return false;
			}
			object obj = _1.Length - 1;
			if (_1.Length < 1)
			{
				return true;
			}
			bool flag = (nint)obj < _1.Length;
			object obj2 = !flag;
			object obj3 = _1.Length & 0xFFFFFFFFL;
			object obj4 = _1 + 32;
			object obj5 = ~obj2;
			object obj6 = ~obj5;
			if (obj6 != null)
			{
				obj = _1.Length;
			}
			object obj7 = _2 + 32;
			object obj8 = 0;
			object obj9 = 0;
			while ((nint)obj != _1.Length)
			{
				object obj10 = obj8 * 37;
				object obj11 = 91 + obj10;
				obj8++;
				// not recovered: Unmanaged memory load: [v26 @ X12_v3+v32 @ X10_v4]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v13 @ X14_v3+v32 @ X10_v4]
				object obj12 = num ^ 0;
				object obj13 = obj11 & 0xFF;
				object obj14 = obj12 ^ obj13;
				obj9 |= obj14;
				if (obj3 == obj8)
				{
					return obj9 == null;
				}
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		NullReferenceException ex2 = new NullReferenceException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x6000236")]
	[Address(RVA = "0x1A4FD60", Offset = "0x1A4BD60", Length = "0x990")]
	public unsafe static byte[] _0024yugFFa(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD82B0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD82B8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj3 = 0;
		FileStream fileStream = new FileStream(_1, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		BinaryReader binaryReader = new BinaryReader(fileStream);
		binaryReader._002Ector(fileStream);
		bool flag = fileStream == null;
		SHA256 sHA = null;
		object obj4 = 0;
		OutOfMemoryException ex = null;
		object obj6 = default;
		object obj5 = (object)(&obj6);
		object obj7 = 0;
		OutOfMemoryException ex2 = null;
		object obj8 = 0;
		Stream stream = fileStream;
		uint num = 66646016u;
		if (flag)
		{
			goto IL_1cd9;
		}
		nint num2 = (nint)fileStream;
		// not recovered: Unmanaged memory load: [v91 @ X8_v57 (Il2CppClass<System.IO.FileStream>)+1E0]
		nint num3 = 0;
		// not recovered: Indirect call: [v91 @ X8_v57 (Il2CppClass<System.IO.FileStream>)+1E0] (should have been resolved before IL gen)
		long val = default;
		long num4 = Math.Min(val, 66000L);
		bool flag2 = fileStream == null;
		sHA = null;
		obj4 = 0;
		ex = null;
		obj5 = (object)(&obj6);
		obj7 = 0;
		ex2 = null;
		obj8 = 0;
		stream = (Stream)66000;
		num = 66646016u;
		if (flag2)
		{
			goto IL_1ce7;
		}
		nint num5 = (nint)fileStream;
		// not recovered: Indirect call: [v312 @ X8_v61 (Il2CppClass<System.IO.FileStream>)+1E0] (should have been resolved before IL gen)
		nint num6 = (nint)fileStream;
		object obj9 = default;
		stream = (Stream)(obj9 - num4);
		// not recovered: Unmanaged memory load: [v307 @ X8_v62 (Il2CppClass<System.IO.FileStream>)+200]
		num3 = 0;
		// not recovered: Unmanaged memory load: [v307 @ X8_v62 (Il2CppClass<System.IO.FileStream>)+208]
		obj8 = 0;
		// not recovered: Indirect call: [v307 @ X8_v62 (Il2CppClass<System.IO.FileStream>)+200] (should have been resolved before IL gen)
		bool flag3 = binaryReader == null;
		sHA = null;
		obj4 = 0;
		ex = null;
		obj5 = (object)(&obj6);
		obj7 = 0;
		ex2 = null;
		num = 66646016u;
		if (flag3)
		{
			goto IL_1cf5;
		}
		nint num7 = (nint)binaryReader;
		// not recovered: Unmanaged memory load: [v363 @ X8_v63 (Il2CppClass<System.IO.BinaryReader>)+2C0]
		num3 = 0;
		// not recovered: Unmanaged memory load: [v363 @ X8_v63 (Il2CppClass<System.IO.BinaryReader>)+2C8]
		obj8 = 0;
		// not recovered: Indirect call: [v363 @ X8_v63 (Il2CppClass<System.IO.BinaryReader>)+2C0] (should have been resolved before IL gen)
		byte[] array = default;
		bool flag4 = array == null;
		sHA = null;
		obj4 = 0;
		ex = null;
		obj5 = (object)(&obj6);
		obj7 = 0;
		ex2 = null;
		stream = (Stream)num4;
		num = 66646016u;
		object obj11;
		object obj12;
		object obj13;
		object obj16;
		object obj17 = default;
		object obj18;
		object obj30 = default;
		object obj31 = default;
		object obj32 = default;
		object obj34 = default;
		long num9;
		uint num12 = default;
		object obj41;
		uint num17;
		long num8;
		if (!flag4)
		{
			num3 = array.Length - 22;
			bool flag5 = array.Length < 22;
			sHA = null;
			num8 = num4;
			if (!flag5)
			{
				object obj10 = array + num3;
				obj11 = 4294967296L + num3;
				obj12 = 8589934592L + num3;
				obj13 = 12884901888L + num3;
				object obj14 = array.Length & 0xFFFFFFFFL;
				object obj15 = obj10 + 32;
				obj16 = obj17;
				obj18 = 0;
				while (true)
				{
					object obj19 = num3 + obj18;
					bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14);
					object obj20 = !flag6;
					if (obj20 == null)
					{
						// not recovered: Unmanaged memory load: [v735 @ X15_v2+v2479 @ X10_v53]
						if ((nint)0 == 80)
						{
							object obj21 = num3 + obj18;
							obj19 = obj21 + 1;
							bool flag7 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14);
							object obj22 = !flag7;
							if (obj22 != null)
							{
								goto IL_1c27;
							}
							object obj23 = (object)array + obj11;
							// not recovered: Unmanaged memory load: [v1128 @ X17_v45+20]
							if ((nint)0 == 75)
							{
								object obj24 = num3 + obj18;
								obj19 = obj24 + 2;
								bool flag8 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14);
								object obj25 = !flag8;
								if (obj25 != null)
								{
									goto IL_1c35;
								}
								object obj26 = (object)array + obj12;
								// not recovered: Unmanaged memory load: [v1314 @ X17_v49+20]
								if ((nint)0 == 5)
								{
									object obj27 = num3 + obj18;
									obj19 = obj27 + 3;
									bool flag9 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14);
									object obj28 = !flag9;
									if (obj28 != null)
									{
										goto IL_1c43;
									}
									object obj29 = (object)array + obj13;
									// not recovered: Unmanaged memory load: [v1587 @ X17_v53+20]
									obj19 = 0;
									// not recovered: Unmanaged memory load: [v1587 @ X17_v53+20]
									if ((nint)0 == 6)
									{
										break;
									}
								}
							}
						}
						obj30 = obj18 - 1;
						obj31 = obj11 + -4294967296L;
						obj32 = obj12 + -4294967296L;
						object obj33 = num3 + obj30;
						obj34 = obj13 + -4294967296L;
						obj19 = obj33 + 1;
						bool flag10 = obj19 == null;
						obj17 = !flag10;
						bool flag11 = (nint)obj19 > 0;
						sHA = null;
						num8 = num4;
						obj16 = obj17;
						obj18 = obj30;
						obj13 = obj34;
						obj12 = obj32;
						obj11 = obj31;
						if (flag11)
						{
							continue;
						}
						goto IL_0572;
					}
					IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
					goto IL_1c27;
					IL_1c27:
					IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
					goto IL_1c35;
					IL_1c43:
					IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
					sHA = null;
					obj4 = 0;
					ex = null;
					obj5 = (object)(&obj6);
					obj7 = 0;
					ex2 = null;
					num9 = num4;
					num = 66646016u;
					goto IL_1c8c;
					IL_1c35:
					IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
					goto IL_1c43;
				}
				object obj35 = array.Length + obj18;
				int num10 = obj35 - 6;
				uint num11 = BitConverter.ToUInt32(array, num10);
				bool flag12 = fileStream == null;
				sHA = null;
				obj17 = obj16;
				obj30 = obj18;
				obj34 = obj13;
				obj32 = obj12;
				obj31 = obj11;
				obj4 = 0;
				ex = null;
				obj5 = (object)(&obj6);
				obj7 = 0;
				ex2 = null;
				obj8 = 0;
				stream = (Stream)num10;
				num = 66646016u;
				if (flag12)
				{
					goto IL_1d82;
				}
				num3 = (nint)fileStream;
				Stream stream2 = (Stream)(num11 - 24);
				// not recovered: Unmanaged memory load: [v800 @ X9_v74 (Il2CppClass<System.IO.FileStream>)+208]
				obj8 = 0;
				// not recovered: Indirect call: [v800 @ X9_v74 (Il2CppClass<System.IO.FileStream>)+200] (should have been resolved before IL gen)
				bool flag13 = binaryReader == null;
				sHA = null;
				num12 = num11;
				obj17 = obj16;
				obj30 = obj18;
				obj34 = obj13;
				obj32 = obj12;
				obj31 = obj11;
				obj4 = 0;
				ex = null;
				obj5 = (object)(&obj6);
				obj7 = 0;
				ex2 = null;
				stream = stream2;
				num = 66646016u;
				if (flag13)
				{
					goto IL_1d90;
				}
				nint num13 = (nint)binaryReader;
				// not recovered: Unmanaged memory load: [v1661 @ X8_v69 (Il2CppClass<System.IO.BinaryReader>)+248]
				stream = (Stream)0;
				// not recovered: Unmanaged memory load: [v1661 @ X8_v69 (Il2CppClass<System.IO.BinaryReader>)+240]
				num3 = 0;
				// not recovered: Indirect call: [v1661 @ X8_v69 (Il2CppClass<System.IO.BinaryReader>)+240] (should have been resolved before IL gen)
				bool flag14 = binaryReader == null;
				sHA = null;
				num12 = num11;
				obj17 = obj16;
				obj30 = obj18;
				obj34 = obj13;
				obj32 = obj12;
				obj31 = obj11;
				obj4 = 0;
				ex = null;
				obj5 = (object)(&obj6);
				obj7 = 0;
				ex2 = null;
				num = 66646016u;
				if (flag14)
				{
					goto IL_1d9e;
				}
				nint num14 = (nint)binaryReader;
				// not recovered: Unmanaged memory load: [v1960 @ X8_v70 (Il2CppClass<System.IO.BinaryReader>)+248]
				num8 = 0L;
				// not recovered: Unmanaged memory load: [v1960 @ X8_v70 (Il2CppClass<System.IO.BinaryReader>)+240]
				num3 = 0;
				// not recovered: Indirect call: [v1960 @ X8_v70 (Il2CppClass<System.IO.BinaryReader>)+240] (should have been resolved before IL gen)
				object obj36 = default;
				bool flag15 = (long)obj36 != 2334950737559900225L;
				sHA = null;
				num12 = num11;
				obj17 = obj16;
				obj30 = obj18;
				obj34 = obj13;
				obj32 = obj12;
				obj31 = obj11;
				if (!flag15)
				{
					bool flag16 = binaryReader == null;
					sHA = null;
					num12 = num11;
					obj17 = obj16;
					obj30 = obj18;
					obj34 = obj13;
					obj32 = obj12;
					obj31 = obj11;
					obj4 = 0;
					ex = null;
					obj5 = (object)(&obj6);
					obj7 = 0;
					ex2 = null;
					// not recovered: Unmanaged memory load: [v1960 @ X8_v70 (Il2CppClass<System.IO.BinaryReader>)+248]
					stream = (Stream)0;
					num = 66646016u;
					if (flag16)
					{
						goto IL_1dac;
					}
					nint num15 = (nint)binaryReader;
					// not recovered: Unmanaged memory load: [v2061 @ X8_v75 (Il2CppClass<System.IO.BinaryReader>)+248]
					num8 = 0L;
					// not recovered: Indirect call: [v2061 @ X8_v75 (Il2CppClass<System.IO.BinaryReader>)+240] (should have been resolved before IL gen)
					object obj38 = default;
					object obj37 = obj38 + -16777217;
					bool flag17 = (nint)obj37 < -16777216;
					object obj39 = !flag17;
					object obj40 = ~obj39;
					sHA = null;
					num12 = num11;
					obj17 = obj16;
					obj30 = obj18;
					obj34 = obj13;
					obj32 = obj12;
					obj31 = obj11;
					num3 = -16777216;
					obj4 = 0;
					ex = null;
					obj5 = (object)(&obj6);
					obj7 = 0;
					ex2 = null;
					obj41 = 7;
					num = 0u;
					if (obj40 == null)
					{
						object obj42 = default;
						bool flag18 = (long)obj42 != 3617552046287187010L;
						sHA = null;
						num12 = num11;
						obj17 = obj16;
						obj30 = obj18;
						obj34 = obj13;
						obj32 = obj12;
						obj31 = obj11;
						num3 = -16777216;
						obj4 = 0;
						ex = null;
						obj5 = (object)(&obj6);
						obj7 = 0;
						ex2 = null;
						obj41 = 7;
						num = 0u;
						if (!flag18)
						{
							bool flag19 = fileStream == null;
							sHA = null;
							num12 = num11;
							obj17 = obj16;
							obj30 = obj18;
							obj34 = obj13;
							obj32 = obj12;
							obj31 = obj11;
							num3 = -16777216;
							obj4 = 0;
							ex = null;
							obj5 = (object)(&obj6);
							obj7 = 0;
							ex2 = null;
							// not recovered: Unmanaged memory load: [v2061 @ X8_v75 (Il2CppClass<System.IO.BinaryReader>)+248]
							stream = (Stream)0;
							num = 0u;
							if (!flag19)
							{
								nint num16 = (nint)fileStream;
								num8 = num11 - obj38;
								// not recovered: Unmanaged memory load: [v2210 @ X8_v82 (Il2CppClass<System.IO.FileStream>)+200]
								num3 = 0;
								// not recovered: Unmanaged memory load: [v2210 @ X8_v82 (Il2CppClass<System.IO.FileStream>)+208]
								obj8 = 0;
								// not recovered: Indirect call: [v2210 @ X8_v82 (Il2CppClass<System.IO.FileStream>)+200] (should have been resolved before IL gen)
								sHA = null;
								num17 = 0u;
								stream = (Stream)num8;
								num = num17;
								object obj43 = default;
								object obj44 = default;
								object obj45 = default;
								object obj46 = default;
								object obj48 = default;
								while (true)
								{
									bool flag20 = fileStream == null;
									num12 = num17;
									obj17 = obj16;
									obj30 = obj18;
									obj34 = obj13;
									obj32 = obj12;
									obj31 = obj11;
									obj4 = 0;
									ex = null;
									obj5 = (object)(&obj6);
									obj7 = 0;
									ex2 = null;
									if (flag20)
									{
										break;
									}
									nint num18 = (nint)fileStream;
									// not recovered: Unmanaged memory load: [v1123 @ X8_v85 (Il2CppClass<System.IO.FileStream>)+1F0]
									num3 = 0;
									// not recovered: Unmanaged memory load: [v1123 @ X8_v85 (Il2CppClass<System.IO.FileStream>)+1F8]
									stream = (Stream)0;
									// not recovered: Indirect call: [v1123 @ X8_v85 (Il2CppClass<System.IO.FileStream>)+1F0] (should have been resolved before IL gen)
									if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj43) >= System.Runtime.CompilerServices.Unsafe.As<Stream, UIntPtr>(ref stream2))
									{
										goto IL_1bcb;
									}
									bool flag21 = binaryReader == null;
									num12 = num17;
									obj17 = obj16;
									obj30 = obj18;
									obj34 = obj13;
									obj32 = obj12;
									obj31 = obj11;
									obj4 = 0;
									ex = null;
									obj5 = (object)(&obj6);
									obj7 = 0;
									ex2 = null;
									if (flag21)
									{
										goto IL_1d58;
									}
									nint num19 = (nint)binaryReader;
									// not recovered: Unmanaged memory load: [v981 @ X8_v86 (Il2CppClass<System.IO.BinaryReader>)+248]
									stream = (Stream)0;
									// not recovered: Unmanaged memory load: [v981 @ X8_v86 (Il2CppClass<System.IO.BinaryReader>)+240]
									num3 = 0;
									// not recovered: Indirect call: [v981 @ X8_v86 (Il2CppClass<System.IO.BinaryReader>)+240] (should have been resolved before IL gen)
									bool flag22 = fileStream == null;
									num12 = num17;
									obj17 = obj16;
									obj30 = obj18;
									obj34 = obj13;
									obj32 = obj12;
									obj31 = obj11;
									obj4 = 0;
									ex = null;
									obj5 = (object)(&obj6);
									obj7 = 0;
									ex2 = null;
									if (flag22)
									{
										goto IL_1d4a;
									}
									nint num20 = (nint)fileStream;
									// not recovered: Unmanaged memory load: [v897 @ X8_v87 (Il2CppClass<System.IO.FileStream>)+1F0]
									num3 = 0;
									// not recovered: Unmanaged memory load: [v897 @ X8_v87 (Il2CppClass<System.IO.FileStream>)+1F8]
									stream = (Stream)0;
									// not recovered: Indirect call: [v897 @ X8_v87 (Il2CppClass<System.IO.FileStream>)+1F0] (should have been resolved before IL gen)
									bool flag23 = binaryReader == null;
									num12 = num17;
									obj17 = obj16;
									obj30 = obj18;
									obj34 = obj13;
									obj32 = obj12;
									obj31 = obj11;
									obj4 = 0;
									ex = null;
									obj5 = (object)(&obj6);
									obj7 = 0;
									ex2 = null;
									if (flag23)
									{
										goto IL_1d3c;
									}
									nint num21 = (nint)binaryReader;
									// not recovered: Unmanaged memory load: [v1232 @ X8_v88 (Il2CppClass<System.IO.BinaryReader>)+238]
									stream = (Stream)0;
									// not recovered: Unmanaged memory load: [v1232 @ X8_v88 (Il2CppClass<System.IO.BinaryReader>)+230]
									num3 = 0;
									// not recovered: Indirect call: [v1232 @ X8_v88 (Il2CppClass<System.IO.BinaryReader>)+230] (should have been resolved before IL gen)
									if ((long)obj44 == 4031998144L || (nint)obj44 == 1896449818)
									{
										goto IL_1304;
									}
									bool flag24 = fileStream == null;
									num12 = num17;
									obj17 = obj16;
									obj30 = obj18;
									obj34 = obj13;
									obj32 = obj12;
									obj31 = obj11;
									obj4 = 0;
									ex = null;
									obj5 = (object)(&obj6);
									obj7 = 0;
									ex2 = null;
									if (flag24)
									{
										goto IL_1d66;
									}
									nint num22 = (nint)fileStream;
									// not recovered: Unmanaged memory load: [v830 @ X8_v106 (Il2CppClass<System.IO.FileStream>)+1F0]
									num3 = 0;
									// not recovered: Indirect call: [v830 @ X8_v106 (Il2CppClass<System.IO.FileStream>)+1F0] (should have been resolved before IL gen)
									num8 = (long)(obj45 + obj46);
									object obj47 = num8 - stream2;
									bool flag25 = obj47 == null;
									obj17 = !flag25;
									bool flag26 = num8 > (long)stream2;
									num12 = num17;
									obj30 = obj18;
									obj34 = obj13;
									obj32 = obj12;
									obj31 = obj11;
									obj4 = 0;
									ex = null;
									obj5 = (object)(&obj6);
									obj7 = 0;
									ex2 = null;
									obj41 = 7;
									num = 0u;
									if (!flag26)
									{
										bool flag27 = num8 <= (long)obj48;
										num12 = num17;
										obj30 = obj18;
										obj34 = obj13;
										obj32 = obj12;
										obj31 = obj11;
										obj4 = 0;
										ex = null;
										obj5 = (object)(&obj6);
										obj7 = 0;
										ex2 = null;
										obj41 = 7;
										num = 0u;
										if (!flag27)
										{
											bool flag28 = fileStream == null;
											num12 = num17;
											obj30 = obj18;
											obj34 = obj13;
											obj32 = obj12;
											obj31 = obj11;
											obj4 = 0;
											ex = null;
											obj5 = (object)(&obj6);
											obj7 = 0;
											ex2 = null;
											stream = (Stream)num8;
											num = 0u;
											if (!flag28)
											{
												nint num23 = (nint)fileStream;
												// not recovered: Unmanaged memory load: [v2332 @ X8_v107 (Il2CppClass<System.IO.FileStream>)+200]
												num3 = 0;
												// not recovered: Unmanaged memory load: [v2332 @ X8_v107 (Il2CppClass<System.IO.FileStream>)+208]
												obj8 = 0;
												// not recovered: Indirect call: [v2332 @ X8_v107 (Il2CppClass<System.IO.FileStream>)+200] (should have been resolved before IL gen)
												obj16 = obj17;
												stream = (Stream)num8;
												num = 0u;
												continue;
											}
											goto IL_1d74;
										}
									}
									goto IL_20aa;
								}
								goto IL_1d2e;
							}
							goto IL_1dba;
						}
					}
					goto IL_20aa;
				}
			}
			goto IL_0572;
		}
		goto IL_1d03;
		IL_0651:
		// not recovered: Method not found @186D9C8
		obj8 = 0;
		goto IL_2038;
		IL_22cb:
		obj17 = obj16;
		obj30 = obj18;
		obj34 = obj13;
		obj32 = obj12;
		obj31 = obj11;
		num = num12;
		goto IL_20aa;
		IL_1fdc:
		bool flag29 = ex == null;
		object obj49 = !flag29;
		if (obj49 != null)
		{
			goto IL_1d11;
		}
		bool flag30 = obj4 == null;
		object obj50 = !flag30;
		OutOfMemoryException ex7 = ex;
		if (obj50 != null)
		{
			goto IL_1d1f;
		}
		byte[] result = (((nint)obj41 != 7) ? null : ((byte[])num));
		goto IL_2323;
		IL_2038:
		// not recovered: Unmanaged memory load: [v1264 @ X0_v21+8]
		stream = (Stream)0;
		// not recovered: Indirect call: [v1264 @ X0_v21] (should have been resolved before IL gen)
		goto IL_1fdc;
		IL_1cf5:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_1d03;
		IL_1d03:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_1d11;
		IL_1dac:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_1dba;
		IL_1e1c:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_1e2a;
		IL_1e0e:
		NullReferenceException ex12 = new NullReferenceException();
		goto IL_1e1c;
		IL_1d9e:
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_1dac;
		IL_1e00:
		NullReferenceException ex14 = new NullReferenceException();
		goto IL_1e0e;
		IL_1df2:
		NullReferenceException ex15 = new NullReferenceException();
		goto IL_1e00;
		IL_1d90:
		NullReferenceException ex16 = new NullReferenceException();
		goto IL_1d9e;
		IL_1de4:
		NullReferenceException ex17 = new NullReferenceException();
		goto IL_1df2;
		IL_1dd6:
		NullReferenceException ex18 = new NullReferenceException();
		goto IL_1de4;
		IL_1d82:
		NullReferenceException ex19 = new NullReferenceException();
		goto IL_1d90;
		IL_1dc8:
		NullReferenceException ex20 = new NullReferenceException();
		goto IL_1dd6;
		IL_1d1f:
		// not recovered: Method not found @186C100
		goto IL_1d2e;
		IL_1d11:
		ex7 = new OutOfMemoryException();
		goto IL_1d1f;
		IL_2323:
		object obj52 = default;
		object obj51 = (object)(&obj52);
		object obj53 = obj51;
		bool flag31 = obj51 == null;
		num9 = (long)stream;
		if (!flag31)
		{
			object obj54 = obj53;
			// not recovered: Unmanaged memory load: [v1516 @ X8_v9+126]
			num3 = 0;
			// not recovered: Unmanaged memory load: [v1516 @ X8_v9+126]
			if ((nint)0 == 0)
			{
				goto IL_07a4;
			}
			// not recovered: Unmanaged memory load: [v1516 @ X8_v9+90]
			object obj55 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1669 @ X10_v7-8]
				obj31 = 0;
				// not recovered: Unmanaged memory load: [v1669 @ X10_v7-8]
				if (0 == (nint)obj3)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v1516 @ X8_v9+126]
				num3 = -1;
				obj30 = obj55 + 16;
				bool flag32 = num3 != 1;
				obj55 = obj30;
				if (flag32)
				{
					continue;
				}
				goto IL_07a4;
			}
			num3 = (nint)obj55;
			object obj56 = obj54 + obj55;
			object obj57 = obj56 + 304;
			obj30 = obj55;
			goto IL_208b;
		}
		goto IL_2358;
		IL_194d:
		// not recovered: Method not found @186D9C8
		obj8 = 0;
		goto IL_2200;
		IL_2200:
		// not recovered: Unmanaged memory load: [v2553 @ X0_v173+8]
		num8 = 0L;
		// not recovered: Indirect call: [v2553 @ X0_v173] (should have been resolved before IL gen)
		goto IL_214c;
		IL_214c:
		object obj58 = (object)(&sHA);
		SHA256 sHA2;
		sHA = sHA2;
		num12 = 0u;
		obj17 = obj16;
		obj30 = obj18;
		obj34 = obj13;
		obj32 = obj12;
		obj31 = obj11;
		obj4 = 0;
		ex = null;
		obj5 = (object)(&obj6);
		obj7 = 0;
		ex2 = null;
		stream = (Stream)num8;
		byte[] array2;
		num = (uint)(int)array2;
		goto IL_1e2a;
		IL_208b:
		// not recovered: Unmanaged memory load: [v1748 @ X0_v11+8]
		num9 = 0L;
		// not recovered: Indirect call: [v1748 @ X0_v11] (should have been resolved before IL gen)
		goto IL_2358;
		IL_1d58:
		NullReferenceException ex21 = new NullReferenceException();
		goto IL_1d66;
		IL_1d3c:
		NullReferenceException ex22 = new NullReferenceException();
		goto IL_1d4a;
		IL_2234:
		// not recovered: Method not found @15D4AE8
		if ((nint)stream == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj4 = 1;
		}
		else
		{
			if ((nint)stream != 1)
			{
				// not recovered: Method not found @15D4AE8
				if ((nint)stream == 2)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					obj7 = 1;
				}
				else
				{
					if ((nint)stream != 1)
					{
						// not recovered: Method not found @15D4AE8
						// not recovered: Method not found @1924FDC
						// not recovered: Method not found @15D4904
						byte[] result2 = default;
						return result2;
					}
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					object obj59 = default;
					ex2 = (OutOfMemoryException)obj59;
				}
				result = null;
				goto IL_2323;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj60 = default;
			ex = (OutOfMemoryException)obj60;
		}
		obj16 = obj17;
		obj18 = obj30;
		obj13 = obj34;
		obj12 = obj32;
		obj11 = obj31;
		num8 = (long)stream;
		obj41 = 0;
		goto IL_22cb;
		IL_1d2e:
		NullReferenceException ex23 = new NullReferenceException();
		goto IL_1d3c;
		IL_1bcb:
		num12 = num17;
		obj4 = 0;
		ex = null;
		obj5 = (object)(&obj6);
		obj7 = 0;
		ex2 = null;
		// not recovered: Unmanaged memory load: [v1123 @ X8_v85 (Il2CppClass<System.IO.FileStream>)+1F8]
		num8 = 0L;
		obj41 = 17;
		goto IL_22cb;
		IL_1d4a:
		NullReferenceException ex24 = new NullReferenceException();
		goto IL_1d58;
		IL_1d74:
		NullReferenceException ex25 = new NullReferenceException();
		goto IL_1d82;
		IL_07a4:
		// not recovered: Method not found @186D9C8
		obj8 = 0;
		goto IL_208b;
		IL_2358:
		bool flag33 = ex2 == null;
		object obj61 = !flag33;
		obj16 = obj17;
		obj18 = obj30;
		obj13 = obj34;
		obj12 = obj32;
		obj11 = obj31;
		if (obj61 != null)
		{
			goto IL_1c8c;
		}
		bool flag34 = obj7 == null;
		object obj62 = !flag34;
		obj16 = obj17;
		obj18 = obj30;
		obj13 = obj34;
		obj12 = obj32;
		obj11 = obj31;
		stream = (Stream)num9;
		OutOfMemoryException ex26 = ex2;
		if (obj62 == null)
		{
			return result;
		}
		goto IL_1ca2;
		IL_1c8c:
		ex26 = new OutOfMemoryException();
		stream = (Stream)num9;
		goto IL_1ca2;
		IL_1304:
		bool flag35 = binaryReader == null;
		num12 = num17;
		obj17 = obj16;
		obj30 = obj18;
		obj34 = obj13;
		obj32 = obj12;
		obj31 = obj11;
		obj4 = 0;
		ex = null;
		obj5 = (object)(&obj6);
		obj7 = 0;
		ex2 = null;
		if (flag35)
		{
			goto IL_1e1c;
		}
		nint num24 = (nint)binaryReader;
		// not recovered: Unmanaged memory load: [v2160 @ X8_v89 (Il2CppClass<System.IO.BinaryReader>)+228]
		stream = (Stream)0;
		// not recovered: Unmanaged memory load: [v2160 @ X8_v89 (Il2CppClass<System.IO.BinaryReader>)+220]
		num3 = 0;
		// not recovered: Indirect call: [v2160 @ X8_v89 (Il2CppClass<System.IO.BinaryReader>)+220] (should have been resolved before IL gen)
		bool flag36 = binaryReader == null;
		num12 = num17;
		obj17 = obj16;
		obj30 = obj18;
		obj34 = obj13;
		obj32 = obj12;
		obj31 = obj11;
		obj4 = 0;
		ex = null;
		obj5 = (object)(&obj6);
		obj7 = 0;
		ex2 = null;
		if (flag36)
		{
			goto IL_1e0e;
		}
		nint num25 = (nint)binaryReader;
		// not recovered: Unmanaged memory load: [v2108 @ X8_v90 (Il2CppClass<System.IO.BinaryReader>)+228]
		stream = (Stream)0;
		// not recovered: Unmanaged memory load: [v2108 @ X8_v90 (Il2CppClass<System.IO.BinaryReader>)+220]
		num3 = 0;
		// not recovered: Indirect call: [v2108 @ X8_v90 (Il2CppClass<System.IO.BinaryReader>)+220] (should have been resolved before IL gen)
		bool flag37 = binaryReader == null;
		num12 = num17;
		obj17 = obj16;
		obj30 = obj18;
		obj34 = obj13;
		obj32 = obj12;
		obj31 = obj11;
		obj4 = 0;
		ex = null;
		obj5 = (object)(&obj6);
		obj7 = 0;
		ex2 = null;
		if (flag37)
		{
			goto IL_1e00;
		}
		nint num26 = (nint)binaryReader;
		// not recovered: Unmanaged memory load: [v2056 @ X8_v91 (Il2CppClass<System.IO.BinaryReader>)+228]
		stream = (Stream)0;
		// not recovered: Unmanaged memory load: [v2056 @ X8_v91 (Il2CppClass<System.IO.BinaryReader>)+220]
		num3 = 0;
		// not recovered: Indirect call: [v2056 @ X8_v91 (Il2CppClass<System.IO.BinaryReader>)+220] (should have been resolved before IL gen)
		bool flag38 = binaryReader == null;
		num12 = num17;
		obj17 = obj16;
		obj30 = obj18;
		obj34 = obj13;
		obj32 = obj12;
		obj31 = obj11;
		obj4 = 0;
		ex = null;
		obj5 = (object)(&obj6);
		obj7 = 0;
		ex2 = null;
		if (flag38)
		{
			goto IL_1df2;
		}
		nint num27 = (nint)binaryReader;
		// not recovered: Unmanaged memory load: [v2008 @ X8_v92 (Il2CppClass<System.IO.BinaryReader>)+228]
		stream = (Stream)0;
		// not recovered: Unmanaged memory load: [v2008 @ X8_v92 (Il2CppClass<System.IO.BinaryReader>)+220]
		num3 = 0;
		// not recovered: Indirect call: [v2008 @ X8_v92 (Il2CppClass<System.IO.BinaryReader>)+220] (should have been resolved before IL gen)
		bool flag39 = fileStream == null;
		num12 = num17;
		obj17 = obj16;
		obj30 = obj18;
		obj34 = obj13;
		obj32 = obj12;
		obj31 = obj11;
		obj4 = 0;
		ex = null;
		obj5 = (object)(&obj6);
		obj7 = 0;
		ex2 = null;
		if (flag39)
		{
			goto IL_1de4;
		}
		nint num28 = (nint)fileStream;
		// not recovered: Indirect call: [v2454 @ X8_v93 (Il2CppClass<System.IO.FileStream>)+1F0] (should have been resolved before IL gen)
		nint num29 = (nint)fileStream;
		object obj63 = default;
		object obj64 = default;
		stream = (Stream)(object)(obj63 + obj64);
		// not recovered: Unmanaged memory load: [v1955 @ X8_v94 (Il2CppClass<System.IO.FileStream>)+200]
		num3 = 0;
		// not recovered: Unmanaged memory load: [v1955 @ X8_v94 (Il2CppClass<System.IO.FileStream>)+208]
		obj8 = 0;
		// not recovered: Indirect call: [v1955 @ X8_v94 (Il2CppClass<System.IO.FileStream>)+200] (should have been resolved before IL gen)
		bool flag40 = binaryReader == null;
		num12 = num17;
		obj17 = obj16;
		obj30 = obj18;
		obj34 = obj13;
		obj32 = obj12;
		obj31 = obj11;
		obj4 = 0;
		ex = null;
		obj5 = (object)(&obj6);
		obj7 = 0;
		ex2 = null;
		if (flag40)
		{
			goto IL_1dd6;
		}
		nint num30 = (nint)binaryReader;
		// not recovered: Unmanaged memory load: [v1905 @ X8_v95 (Il2CppClass<System.IO.BinaryReader>)+228]
		stream = (Stream)0;
		// not recovered: Unmanaged memory load: [v1905 @ X8_v95 (Il2CppClass<System.IO.BinaryReader>)+220]
		num3 = 0;
		// not recovered: Indirect call: [v1905 @ X8_v95 (Il2CppClass<System.IO.BinaryReader>)+220] (should have been resolved before IL gen)
		bool flag41 = binaryReader == null;
		num12 = num17;
		obj17 = obj16;
		obj30 = obj18;
		obj34 = obj13;
		obj32 = obj12;
		obj31 = obj11;
		obj4 = 0;
		ex = null;
		obj5 = (object)(&obj6);
		obj7 = 0;
		ex2 = null;
		if (flag41)
		{
			goto IL_1dc8;
		}
		nint num31 = (nint)binaryReader;
		// not recovered: Unmanaged memory load: [v2462 @ X8_v96 (Il2CppClass<System.IO.BinaryReader>)+228]
		num8 = 0L;
		// not recovered: Unmanaged memory load: [v2462 @ X8_v96 (Il2CppClass<System.IO.BinaryReader>)+220]
		num3 = 0;
		// not recovered: Indirect call: [v2462 @ X8_v96 (Il2CppClass<System.IO.BinaryReader>)+220] (should have been resolved before IL gen)
		object obj66 = default;
		object obj65 = obj66 - 1;
		bool flag42 = (nint)obj65 < 65536;
		object obj67 = !flag42;
		num12 = num17;
		obj17 = obj16;
		obj30 = obj18;
		obj34 = obj13;
		obj32 = obj12;
		obj31 = obj11;
		if (obj67 != null)
		{
			goto IL_0572;
		}
		sHA2 = SHA256.Create();
		if (binaryReader != null)
		{
			nint num32 = (nint)binaryReader;
			// not recovered: Unmanaged memory load: [v2351 @ X8_v98 (Il2CppClass<System.IO.BinaryReader>)+2C0]
			num3 = 0;
			// not recovered: Unmanaged memory load: [v2351 @ X8_v98 (Il2CppClass<System.IO.BinaryReader>)+2C8]
			obj8 = 0;
			// not recovered: Indirect call: [v2351 @ X8_v98 (Il2CppClass<System.IO.BinaryReader>)+2C0] (should have been resolved before IL gen)
			byte[] array3 = default;
			if (sHA2 != null)
			{
				array2 = sHA2.ComputeHash(array3);
				object obj68 = (object)(&sHA);
				object obj69 = obj68;
				bool flag43 = obj68 == null;
				obj8 = 0;
				num8 = (long)array3;
				if (flag43)
				{
					goto IL_214c;
				}
				object obj70 = obj69;
				// not recovered: Unmanaged memory load: [v2474 @ X8_v102+126]
				num3 = 0;
				// not recovered: Unmanaged memory load: [v2474 @ X8_v102+126]
				if ((nint)0 == 0)
				{
					goto IL_194d;
				}
				// not recovered: Unmanaged memory load: [v2474 @ X8_v102+90]
				object obj71 = (nint)0 + (nint)8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v2528 @ X10_v57-8]
					obj11 = 0;
					// not recovered: Unmanaged memory load: [v2528 @ X10_v57-8]
					if (0 == (nint)obj3)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v2474 @ X8_v102+126]
					num3 = -1;
					obj18 = obj71 + 16;
					bool flag44 = num3 != 1;
					obj71 = obj18;
					if (flag44)
					{
						continue;
					}
					goto IL_194d;
				}
				num3 = (nint)obj71;
				object obj72 = obj70 + obj71;
				object obj73 = obj72 + 304;
				obj18 = obj71;
				obj8 = 0;
				goto IL_2200;
			}
			NullReferenceException ex27 = new NullReferenceException();
			obj58 = (object)(&sHA);
			sHA = sHA2;
			num12 = num17;
			obj17 = obj16;
			obj30 = obj18;
			obj34 = obj13;
			obj32 = obj12;
			obj31 = obj11;
			obj4 = 0;
			ex = null;
			obj5 = (object)(&obj6);
			obj7 = 0;
			ex2 = null;
			stream = (Stream)(object)array3;
		}
		else
		{
			NullReferenceException ex27 = new NullReferenceException();
			obj58 = (object)(&sHA);
			sHA = sHA2;
			num12 = num17;
			obj17 = obj16;
			obj30 = obj18;
			obj34 = obj13;
			obj32 = obj12;
			obj31 = obj11;
			obj4 = 0;
			ex = null;
			obj5 = (object)(&obj6);
			obj7 = 0;
			ex2 = null;
			// not recovered: Unmanaged memory load: [v2462 @ X8_v96 (Il2CppClass<System.IO.BinaryReader>)+228]
			stream = (Stream)0;
		}
		goto IL_2234;
		IL_1e2a:
		OutOfMemoryException ex28 = new OutOfMemoryException();
		// not recovered: Method not found @186C100
		goto IL_2234;
		IL_1dba:
		NullReferenceException ex29 = new NullReferenceException();
		goto IL_1dc8;
		IL_0572:
		obj4 = 0;
		ex = null;
		obj5 = (object)(&obj6);
		obj7 = 0;
		ex2 = null;
		obj41 = 7;
		num = 0u;
		goto IL_20aa;
		IL_20aa:
		object obj74 = obj5;
		bool flag45 = obj5 == null;
		stream = (Stream)num8;
		if (flag45)
		{
			goto IL_1fdc;
		}
		object obj75 = obj74;
		// not recovered: Unmanaged memory load: [v915 @ X8_v18+126]
		num3 = 0;
		// not recovered: Unmanaged memory load: [v915 @ X8_v18+126]
		if ((nint)0 == 0)
		{
			goto IL_0651;
		}
		// not recovered: Unmanaged memory load: [v915 @ X8_v18+90]
		object obj76 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v1152 @ X10_v16-8]
			obj31 = 0;
			// not recovered: Unmanaged memory load: [v1152 @ X10_v16-8]
			if (0 == (nint)obj3)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v915 @ X8_v18+126]
			num3 = -1;
			obj30 = obj76 + 16;
			bool flag46 = num3 != 1;
			obj76 = obj30;
			if (flag46)
			{
				continue;
			}
			goto IL_0651;
		}
		num3 = (nint)obj76;
		object obj77 = obj75 + obj76;
		object obj78 = obj77 + 304;
		obj30 = obj76;
		goto IL_2038;
		IL_1d66:
		NullReferenceException ex30 = new NullReferenceException();
		goto IL_1d74;
		IL_1ca2:
		// not recovered: Method not found @186C100
		obj17 = obj16;
		obj30 = obj18;
		obj34 = obj13;
		obj32 = obj12;
		obj31 = obj11;
		goto IL_1cd9;
		IL_1cd9:
		NullReferenceException ex31 = new NullReferenceException();
		goto IL_1ce7;
		IL_1ce7:
		NullReferenceException ex32 = new NullReferenceException();
		goto IL_1cf5;
	}

	[Token(Token = "0x6000237")]
	[Address(RVA = "0x1A512C8", Offset = "0x1A4D2C8", Length = "0x100")]
	private static _0024MmuTVa _0024QCdQyw(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v48 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v50 @ X8_v4+98]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v50 @ X8_v4+98]
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)_1, out var _);
			bool flag2 = !flag;
			object obj4 = !flag2;
			_0024MmuTVa obj8 = default;
			if (obj4 == null)
			{
				object obj5 = obj;
				// not recovered: Unmanaged memory load: [v88 @ X8_v9+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3CD82E8]
				object obj7 = 0;
				obj8 = new _0024MmuTVa();
				// not recovered: Unmanaged memory load: [v77 @ X8_v10+98]
				if ((nint)0 == 0)
				{
					goto IL_00db;
				}
				// not recovered: Unmanaged memory load: [v77 @ X8_v10+98]
				((Dictionary<System.__Canon, System.__Canon>)0)[(System.__Canon)(object)_1] = (System.__Canon)(object)obj8;
			}
			return obj8;
		}
		goto IL_00db;
		IL_00db:
		return (_0024MmuTVa)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000238")]
	[Address(RVA = "0x1A513C8", Offset = "0x1A4D3C8", Length = "0xE8")]
	public static bool _0024YrXLtI(string _1)
	{
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD60A8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v94 @ X0_v6+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v96 @ X8_v6+98]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v96 @ X8_v6+98]
				if (!((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)_1, out var value))
				{
					goto IL_013c;
				}
				if (value != null)
				{
					// not recovered: Unmanaged memory load: [v80 @ stack_-18_v5 (System.__Canon)+3C]
					if ((nint)0 != 0)
					{
						return true;
					}
					// not recovered: Unmanaged memory load: [v80 @ stack_-18_v5 (System.__Canon)+34]
					if ((nint)0 < (nint)3)
					{
						goto IL_013c;
					}
					float time = Time.time;
					if (value != null)
					{
						float num = time;
						// not recovered: Unmanaged memory load: [v80 @ stack_-18_v5 (System.__Canon)+38]
						float num2 = num - 0f;
						float num3 = num2 - 1.1422925E+09f;
						return num3 < 0f;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_013c;
		IL_013c:
		return false;
	}

	[Token(Token = "0x6000239")]
	[Address(RVA = "0x1A514B0", Offset = "0x1A4D4B0", Length = "0x158")]
	public static bool _0024lHhBwU(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD8258]
		object obj = 0;
		object obj2 = obj;
		bool flag = _1 == null;
		object obj3 = 0;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v66 @ X0_v6+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v70 @ X9_v2+61]
			bool flag2 = (nint)0 == 0;
			obj3 = 0;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD60A8]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v187 @ X0_v10+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v189 @ X8_v10+98]
				if ((nint)0 == 0)
				{
					goto IL_017e;
				}
				// not recovered: Unmanaged memory load: [v189 @ X8_v10+98]
				if (((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)_1, out var value))
				{
					if (value == null)
					{
						goto IL_017e;
					}
					// not recovered: Unmanaged memory load: [v120 @ stack_-28_v4 (System.__Canon)+34]
					if ((nint)0 >= (nint)10)
					{
						float time = Time.time;
						if (value == null)
						{
							goto IL_017e;
						}
						float num = time;
						// not recovered: Unmanaged memory load: [v120 @ stack_-28_v4 (System.__Canon)+38]
						float num2 = num - 0f;
						if (num2 < 1.1339039E+09f)
						{
							bool flag3 = _0024KTqrBt(_1);
							obj3 = (flag3 ? 1 : 0) ^ 1;
							goto IL_019e;
						}
					}
				}
				obj3 = 0;
			}
		}
		goto IL_019e;
		IL_019e:
		return (byte)(obj3 & 1) != 0;
		IL_017e:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600023A")]
	[Address(RVA = "0x1A51608", Offset = "0x1A4D608", Length = "0x6C")]
	private static bool _0024KTqrBt(string _1)
	{
		bool flag = (byte)_0024bBlagq._0024YSajSS(_1) != 0;
		if (flag)
		{
			return flag;
		}
		return _0024bBlagq._0024pBMqOa(flag ? Badge.Owner : Badge.None);
	}

	[Token(Token = "0x600023B")]
	[Address(RVA = "0x1A51674", Offset = "0x1A4D674", Length = "0x1BC")]
	private static Shelf _0024pTPjmf()
	{
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v44 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v46 @ X8_v4+B8]
		Shelf result = (Shelf)0;
		// not recovered: Unmanaged memory load: [v46 @ X8_v4+B8]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 == null)
		{
			string key = _0024heeIMv._0024GSIWlx(72);
			string defaultValue = _0024heeIMv._0024GSIWlx(21);
			string json = PlayerPrefs.GetString(key, defaultValue);
			System.__Canon _Canon = JsonUtility.FromJson<System.__Canon>(json);
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v101 @ X8_v11+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v101 @ X8_v11+98]
			object obj7 = (nint)0 + (nint)184;
			// not recovered: Method not found @1833880
			object obj8 = obj;
			// not recovered: Unmanaged memory load: [v104 @ X8_v13+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v75 @ X8_v14+B8]
			result = (Shelf)0;
			// not recovered: Unmanaged memory load: [v75 @ X8_v14+B8]
			bool flag2 = (nint)0 == 0;
			object obj10 = !flag2;
			if (obj10 == null)
			{
				// not recovered: Unmanaged memory load: [3CD82F8]
				object obj11 = 0;
				Shelf shelf = new Shelf();
				object obj12 = obj;
				// not recovered: Unmanaged memory load: [v111 @ X8_v17+98]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [v111 @ X8_v17+98]
				object obj14 = (nint)0 + (nint)184;
				// not recovered: Method not found @1833880
				result = shelf;
			}
		}
		return result;
	}

	[Token(Token = "0x600023C")]
	[Address(RVA = "0x1A48514", Offset = "0x1A44514", Length = "0xD0")]
	public static bool _0024TDCwLj(ulong _1)
	{
		Shelf shelf = _0024pTPjmf();
		if (shelf != null)
		{
			string text = _0024heeIMv._0024GSIWlx(35);
			ulong num = default;
			string item = num.ToString(text);
			if (shelf.shared != null)
			{
				return ((List<System.__Canon>)(object)shelf.shared).Contains((System.__Canon)(object)item);
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600023D")]
	[Address(RVA = "0x1A51830", Offset = "0x1A4D830", Length = "0xD8")]
	private static uint _0024dSNovf(ulong _1)
	{
		if (_1 != 0)
		{
			string text = _0024heeIMv._0024GSIWlx(73);
			string text2 = _0024heeIMv._0024GSIWlx(35);
			ulong num = default;
			string text3 = num.ToString(text2);
			string _2 = text + text3;
			ulong num2 = _0024CCyOOM._0024qMpZIU(_2);
			return (uint)(num2 & 0xFFFFFF);
		}
		return 0u;
	}

	[Token(Token = "0x600023E")]
	[Address(RVA = "0x1A51908", Offset = "0x1A4D908", Length = "0x1B0")]
	private static void _0024JebzBu(ulong _1)
	{
		if (_1 == 0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj = 0;
		ulong _2 = _0024rBVOZE;
		uint num = _0024dSNovf(_2);
		if ((ulong)(int)num != _1)
		{
			return;
		}
		ulong _3 = _0024rBVOZE;
		bool flag = _0024TDCwLj(_3);
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 != null)
		{
			return;
		}
		Shelf shelf = _0024pTPjmf();
		if (shelf != null)
		{
			List<string> shared = shelf.shared;
			ulong num2 = _0024rBVOZE;
			string text = _0024heeIMv._0024GSIWlx(35);
			ulong num3 = default;
			string text2 = num3.ToString(text);
			if (shelf.shared != null)
			{
				string[] items = shared._items;
				int version = shared._version + 1;
				shared._version = version;
				if (shared._items != null)
				{
					bool flag3 = shared._size < items.Length;
					object obj3 = !flag3;
					if (obj3 == null)
					{
						int size = shared._size + 1;
						shared._size = size;
						bool flag4 = shared._size < items.Length;
						object obj4 = !flag4;
						if (obj4 != null)
						{
							goto IL_02aa;
						}
						object obj5 = shared._items + shared._size;
						object obj6 = obj5 + 32;
						obj6 = text2;
						// not recovered: Method not found @1833880
					}
					else
					{
						((List<System.__Canon>)(object)shelf.shared).AddWithResize((System.__Canon)(object)text2);
					}
					string key = _0024heeIMv._0024GSIWlx(72);
					object obj7 = obj;
					// not recovered: Unmanaged memory load: [v235 @ X8_v13+98]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v237 @ X8_v14+B8]
					string value = JsonUtility.ToJson(0);
					PlayerPrefs.SetString(key, value);
					Saves._0024BwxHZw();
					return;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_02aa;
		IL_02aa:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600023F")]
	[Address(RVA = "0x1A51AB8", Offset = "0x1A4DAB8", Length = "0x48C")]
	private unsafe static void _0024flITlU(string _1, ulong _2)
	{
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v69 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v71 @ X8_v4+60]
		bool flag = (nint)0 == 0;
		Dictionary<System.__Canon, ulong>.Enumerator enumerator = (Dictionary<System.__Canon, ulong>.Enumerator)0;
		Dictionary<System.__Canon, ulong>.Enumerator enumerator2 = (Dictionary<System.__Canon, ulong>.Enumerator)0;
		Dictionary<System.__Canon, ulong>.Enumerator enumerator3 = (Dictionary<System.__Canon, ulong>.Enumerator)0;
		ulong num = _2;
		string text = _1;
		UnityEngine.Object obj4 = (UnityEngine.Object)66646016;
		bool flag4 = default;
		string text2 = default;
		string text3;
		object obj18 = default;
		NullReferenceException ex = default;
		string text5;
		object obj19;
		NullReferenceException ex2;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD8300]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v71 @ X8_v4+60]
			((Dictionary<System.__Canon, ulong>)0)[(System.__Canon)(object)_1] = _2;
			if (_2 == 0)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v540 @ X0_v59+98]
			object obj8 = 0;
			obj4 = (UnityEngine.Object)obj8;
			ulong num2 = _0024rBVOZE;
			object obj9 = obj;
			// not recovered: Unmanaged memory load: [v544 @ X8_v41+98]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v191 @ X8_v42+60]
			bool flag2 = (nint)0 == 0;
			enumerator = (Dictionary<System.__Canon, ulong>.Enumerator)0;
			enumerator2 = (Dictionary<System.__Canon, ulong>.Enumerator)0;
			enumerator3 = (Dictionary<System.__Canon, ulong>.Enumerator)0;
			nint num3 = (nint)_2;
			num = (ulong)(long)_1;
			text = _1;
			if (!flag2)
			{
				object obj11 = num2 - _2;
				bool flag3 = obj11 == null;
				// not recovered: Unmanaged memory load: [v191 @ X8_v42+60]
				Dictionary<System.__Canon, ulong>.Enumerator enumerator4 = ((Dictionary<System.__Canon, ulong>)0).GetEnumerator();
				flag4 = flag3;
				object obj12 = 0;
				Dictionary<System.__Canon, ulong>.Enumerator enumerator5 = default;
				enumerator3 = enumerator5;
				ulong num4 = _2;
				object obj14 = default;
				string text4;
				while (enumerator2.MoveNext())
				{
					bool flag5 = text2 != _1;
					object obj13 = obj14 - _2;
					bool flag6 = obj13 == null;
					object obj15 = flag5 & flag6;
					object obj16 = obj15 & 1;
					bool flag7 = obj16 == null;
					num4 = 0uL;
					if (flag7)
					{
						continue;
					}
					bool flag8 = obj12 == null;
					object obj17 = !flag8;
					if (obj17 == null)
					{
						obj12 = 1;
					}
					bool flag9 = obj4;
					bool flag10 = !flag9;
					num4 = 0uL;
					if (flag10)
					{
						continue;
					}
					bool flag11 = (object)obj4 == null;
					text3 = null;
					obj18 = 0;
					enumerator = (Dictionary<System.__Canon, ulong>.Enumerator)text2;
					enumerator2 = enumerator5;
					text4 = text2;
					ex = (NullReferenceException)(&enumerator2);
					num3 = unchecked((nint)null);
					num = 0uL;
					text = _1;
					if (!flag11)
					{
						RemotePlayer remotePlayer = ((PlayerNetwork)obj4)._0024AynqvE(text2);
						bool flag12 = remotePlayer;
						bool flag13 = !flag12;
						num4 = 0uL;
						if (!flag13)
						{
							float num5 = ((PlayerNetwork)obj4)._0024sSclBt(text2);
							bool flag14 = !((double)num5 < 1.0);
							enumerator3 = (Dictionary<System.__Canon, ulong>.Enumerator)num5;
							num4 = 0uL;
							if (!flag14)
							{
								flag4 = true;
								enumerator3 = (Dictionary<System.__Canon, ulong>.Enumerator)num5;
								num4 = 0uL;
							}
						}
						continue;
					}
					goto IL_0692;
				}
				// not recovered: Method not found @27AFA94
				text3 = null;
				obj18 = 0;
				text5 = text2;
				enumerator2 = enumerator5;
				text4 = text2;
				ex = (NullReferenceException)(&enumerator2);
				num3 = (nint)num4;
				num = 0uL;
				ex2 = (NullReferenceException)(&enumerator2);
				text = _1;
				obj19 = 5;
				goto IL_08a8;
			}
		}
		goto IL_066d;
		IL_066d:
		ex2 = new NullReferenceException();
		goto IL_067b;
		IL_0885:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_08a8:
		bool flag15 = text3 == null;
		object obj20 = !flag15;
		text2 = text3;
		enumerator = (Dictionary<System.__Canon, ulong>.Enumerator)text5;
		if (obj20 == null)
		{
			if ((nint)obj19 != 5)
			{
				bool flag16 = obj19 == null;
				object obj21 = !flag16;
				if (obj21 != null)
				{
					return;
				}
			}
			string text6 = _0024heeIMv._0024GSIWlx(35);
			ulong num6 = default;
			string text7 = num6.ToString(text6);
			Shelf shelf = _0024pTPjmf();
			object obj22;
			nint num3;
			if (flag4)
			{
				bool flag17 = shelf == null;
				text2 = text3;
				enumerator = (Dictionary<System.__Canon, ulong>.Enumerator)text5;
				num3 = unchecked((nint)null);
				num = (ulong)(long)text6;
				if (flag17)
				{
					goto IL_066d;
				}
				obj22 = shelf + 24;
			}
			else
			{
				bool flag18 = shelf == null;
				text2 = text3;
				enumerator = (Dictionary<System.__Canon, ulong>.Enumerator)text5;
				num3 = unchecked((nint)null);
				num = (ulong)(long)text6;
				if (flag18)
				{
					goto IL_066d;
				}
				obj22 = shelf + 16;
			}
			text = (string)obj22;
			bool flag19 = obj22 == null;
			text2 = text3;
			enumerator = (Dictionary<System.__Canon, ulong>.Enumerator)text5;
			num3 = unchecked((nint)null);
			num = (ulong)(long)text6;
			if (!flag19)
			{
				// not recovered: Unmanaged memory load: [3CD4DB0]
				object obj23 = 0;
				num3 = (nint)obj23;
				bool flag20 = ((List<System.__Canon>)obj22).Contains((System.__Canon)(object)text7);
				bool flag21 = !flag20;
				object obj24 = !flag21;
				if (obj24 != null)
				{
					return;
				}
				object obj25;
				if (flag4)
				{
					// not recovered: Unmanaged memory load: [v490 @ X20_v4 (System.String)+18]
					obj25 = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [v490 @ X20_v4 (System.String)+18]
					obj25 = 0;
					// not recovered: Unmanaged memory load: [v490 @ X20_v4 (System.String)+18]
					if ((nint)0 > (nint)7)
					{
						return;
					}
				}
				int stringLength = text._stringLength;
				// not recovered: Unmanaged memory load: [v490 @ X20_v4 (System.String)+1C]
				object obj26 = (nint)0 + (nint)1;
				bool flag22 = text._stringLength == 0;
				text2 = text3;
				enumerator = (Dictionary<System.__Canon, ulong>.Enumerator)text5;
				num = (ulong)(long)text7;
				if (!flag22)
				{
					// not recovered: Unmanaged memory load: [v165 @ X9_v3 (System.Int32)+18]
					obj26 = 0;
					object obj27 = obj25;
					// not recovered: Unmanaged memory load: [v165 @ X9_v3 (System.Int32)+18]
					bool flag23 = (nint)obj27 < 0;
					object obj28 = !flag23;
					if (obj28 == null)
					{
						object obj29 = obj25 + 1;
						object obj30 = obj25;
						// not recovered: Unmanaged memory load: [v165 @ X9_v3 (System.Int32)+18]
						bool flag24 = (nint)obj30 < 0;
						object obj31 = !flag24;
						num = (ulong)(long)text7;
						if (obj31 != null)
						{
							goto IL_06a8;
						}
						object obj32 = text._stringLength + obj25;
						object obj33 = obj32 + 32;
						obj33 = text7;
						// not recovered: Method not found @1833880
					}
					else
					{
						((List<System.__Canon>)(object)text).AddWithResize((System.__Canon)(object)text7);
					}
					string key = _0024heeIMv._0024GSIWlx(72);
					object obj34 = obj;
					// not recovered: Unmanaged memory load: [v753 @ X8_v14+98]
					object obj35 = 0;
					// not recovered: Unmanaged memory load: [v755 @ X8_v15+B8]
					string value = JsonUtility.ToJson(0);
					PlayerPrefs.SetString(key, value);
					Saves._0024BwxHZw();
					return;
				}
			}
			goto IL_066d;
		}
		goto IL_067b;
		IL_067b:
		// not recovered: Method not found @186C100
		text3 = text2;
		goto IL_0692;
		IL_0692:
		NullReferenceException ex3 = new NullReferenceException();
		text5 = (string)enumerator;
		goto IL_06a8;
		IL_06a8:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		object obj36;
		IndexOutOfRangeException ex5;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			text3 = (string)1;
			obj36 = obj18;
		}
		else
		{
			bool flag25 = num != 1;
			ex5 = ex4;
			if (flag25)
			{
				goto IL_0885;
			}
			// not recovered: Method not found @3AE3D70
			object obj37 = default;
			obj36 = obj37;
			// not recovered: Method not found @3AE3D80
			obj18 = obj37;
		}
		// not recovered: Method not found @27AFA94
		bool flag26 = obj36 == null;
		object obj38 = !flag26;
		if (obj38 == null)
		{
			num = 0uL;
			ex2 = ex;
			obj19 = 0;
			goto IL_08a8;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		num = 0uL;
		ex5 = (IndexOutOfRangeException)(object)ex6;
		goto IL_0885;
	}

	[Token(Token = "0x6000240")]
	[Address(RVA = "0x1A47AB0", Offset = "0x1A43AB0", Length = "0x108")]
	public static ulong _0024FBVmFq(string _1)
	{
		object obj;
		ulong value;
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD60A8]
			obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v49 @ X0_v5+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v51 @ X8_v5+60]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v51 @ X8_v5+60]
				if (!((Dictionary<System.__Canon, ulong>)0).TryGetValue((System.__Canon)(object)_1, out value) || value == 0)
				{
					goto IL_011b;
				}
				Shelf shelf = _0024pTPjmf();
				if (shelf != null)
				{
					List<string> seen = shelf.seen;
					if (shelf.seen != null)
					{
						if (seen._size < 4 || _0024TDCwLj(value))
						{
							goto IL_011b;
						}
						return value;
					}
				}
			}
			goto IL_01dc;
		}
		return 0uL;
		IL_011b:
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v182 @ X8_v8+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v152 @ X8_v9+58]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v152 @ X8_v9+58]
			bool flag = ((Dictionary<System.__Canon, ulong>)0).TryGetValue((System.__Canon)(object)_1, out value);
			bool flag2 = !flag;
			object obj6 = !flag2;
			object obj7 = ~obj6;
			if (obj7 == null)
			{
				return value;
			}
			return 0uL;
		}
		goto IL_01dc;
		IL_01dc:
		NullReferenceException ex = new NullReferenceException();
		return (ulong)(long)ex;
	}

	[Token(Token = "0x6000242")]
	[Address(RVA = "0x1A51F44", Offset = "0x1A4DF44", Length = "0x6B4")]
	private unsafe static ulong _0024ypMWgh()
	{
		string className = _0024heeIMv._0024GSIWlx(74);
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [3CD8310]
		object obj2 = 0;
		// not recovered: Method not found @1833988
		object[] array = default;
		bool flag = array == null;
		AndroidJavaObject androidJavaObject = null;
		AndroidJavaObject androidJavaObject2 = null;
		nint num = unchecked((nint)(-1301668207276963122L));
		string text = (string)(&num);
		nint num2 = 1;
		nint num3 = unchecked((nint)(-1301668207276963122L));
		object[] array3 = default;
		IndexOutOfRangeException ex = default;
		string text2;
		ArgumentNullException ex4 = default;
		string text4;
		object[] array5;
		object obj13;
		ulong num9;
		ArgumentNullException ex5 = default;
		string text7;
		ArgumentNullException ex2 = default;
		string text3;
		if (!flag)
		{
			object obj3 = default;
			bool flag2 = obj3 == null;
			text = (string)(&num);
			if (!flag2)
			{
				num3 = (nint)array;
				// not recovered: Unmanaged memory load: [v867 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
				text = (string)0;
				// not recovered: Method not found @1833984
				flag = ex == null;
				androidJavaObject = null;
				androidJavaObject2 = null;
				num = unchecked((nint)(-1301668207276963122L));
				// not recovered: Unmanaged memory load: [v867 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
				text2 = (string)0;
				num2 = 1;
				if (flag)
				{
					goto IL_0ae5;
				}
			}
			num3 = array.Length;
			flag = array.Length == 0;
			androidJavaObject = null;
			androidJavaObject2 = null;
			num = unchecked((nint)(-1301668207276963122L));
			num2 = 1;
			if (flag)
			{
				goto IL_0a5d;
			}
			object obj4 = array + 32;
			obj4 = obj3;
			// not recovered: Method not found @1833880
			// not recovered: Method not found @1833988
			object obj5 = default;
			bool flag3 = obj5 == null;
			nint num4 = default;
			text = (string)(&num4);
			if (!flag3)
			{
				num3 = (nint)array;
				// not recovered: Unmanaged memory load: [v867 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
				text = (string)0;
				// not recovered: Method not found @1833984
				flag = ex2 == null;
				androidJavaObject = null;
				androidJavaObject2 = null;
				num = unchecked((nint)(-1301668207276963122L));
				// not recovered: Unmanaged memory load: [v867 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
				text3 = (string)0;
				num2 = 1;
				if (flag)
				{
					goto IL_0b02;
				}
			}
			num3 = array.Length;
			flag = (byte)(array.Length & 0xFFFFFFFEL) != 0;
			bool flag4 = !flag;
			androidJavaObject = null;
			androidJavaObject2 = null;
			num = unchecked((nint)(-1301668207276963122L));
			num2 = 1;
			if (flag4)
			{
				goto IL_0a6b;
			}
			object obj6 = array + 40;
			obj6 = obj5;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD7348]
			object obj7 = 0;
			AndroidJavaObject androidJavaObject3 = new AndroidJavaObject(className, array);
			// not recovered: Unmanaged memory load: [3CD4D08]
			obj2 = 0;
			num2 = 1;
			num3 = (nint)(&androidJavaObject2);
			string className2 = _0024heeIMv._0024GSIWlx(75);
			// not recovered: Unknown call target operand: "SzArrayNew"
			object[] array2 = default;
			flag = array2 == null;
			androidJavaObject = null;
			bool flag5 = false;
			IndexOutOfRangeException ex3 = null;
			nint num5 = 1;
			androidJavaObject2 = androidJavaObject3;
			object obj8 = 0;
			array3 = array;
			num4 = (nint)(&androidJavaObject2);
			num = unchecked((nint)(-1301668207276963122L));
			text = (string)1;
			if (flag)
			{
				goto IL_0a79;
			}
			bool flag6 = androidJavaObject3 == null;
			text = (string)1;
			if (!flag6)
			{
				num3 = (nint)array2;
				// not recovered: Unmanaged memory load: [v867 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
				text = (string)0;
				// not recovered: Method not found @1833984
				flag = ex4 == null;
				androidJavaObject = null;
				flag5 = false;
				ex3 = null;
				num5 = 1;
				androidJavaObject2 = androidJavaObject3;
				obj8 = 0;
				array3 = array;
				num4 = (nint)(&androidJavaObject2);
				num = unchecked((nint)(-1301668207276963122L));
				// not recovered: Unmanaged memory load: [v867 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
				text4 = (string)0;
				if (flag)
				{
					goto IL_0b1f;
				}
			}
			num3 = array2.Length;
			flag = array2.Length == 0;
			androidJavaObject = null;
			flag5 = false;
			ex3 = null;
			num5 = 1;
			androidJavaObject2 = androidJavaObject3;
			obj8 = 0;
			array3 = array;
			num4 = (nint)(&androidJavaObject2);
			num = unchecked((nint)(-1301668207276963122L));
			if (flag)
			{
				goto IL_0a95;
			}
			object obj9 = array2 + 32;
			obj9 = androidJavaObject3;
			// not recovered: Method not found @1833880
			AndroidJavaObject androidJavaObject4 = new AndroidJavaObject(className2, array2);
			bool flag7 = num2 == 0;
			object obj10 = !flag7;
			num3 = num2;
			if (obj10 == null)
			{
				num2 = 1;
				num3 = 1;
			}
			string text5 = _0024heeIMv._0024GSIWlx(76);
			// not recovered: Unknown call target operand: "SzArrayNew"
			string text6 = _0024heeIMv._0024GSIWlx(0);
			object[] array4 = default;
			flag = array4 == null;
			text = null;
			nint num6;
			OutOfMemoryException ex6;
			nint num7;
			if (!flag)
			{
				bool flag8 = text6 == null;
				text = null;
				if (!flag8)
				{
					num3 = (nint)array4;
					// not recovered: Unmanaged memory load: [v867 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
					text = (string)0;
					// not recovered: Method not found @1833984
					flag = ex5 == null;
					num6 = unchecked((nint)null);
					ex6 = null;
					num7 = (nint)(&androidJavaObject);
					androidJavaObject = androidJavaObject4;
					flag5 = false;
					ex3 = null;
					num5 = (nint)(&num2);
					androidJavaObject2 = androidJavaObject3;
					obj8 = 0;
					array3 = array2;
					num4 = (nint)(&androidJavaObject2);
					num = (nint)(&androidJavaObject);
					// not recovered: Unmanaged memory load: [v867 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
					text7 = (string)0;
					if (flag)
					{
						goto IL_0b3c;
					}
				}
				num3 = array4.Length;
				flag = array4.Length == 0;
				num6 = unchecked((nint)null);
				ex6 = null;
				num7 = (nint)(&androidJavaObject);
				androidJavaObject = androidJavaObject4;
				flag5 = false;
				ex3 = null;
				num5 = (nint)(&num2);
				androidJavaObject2 = androidJavaObject3;
				obj8 = 0;
				array3 = array2;
				num4 = (nint)(&androidJavaObject2);
				num = (nint)(&androidJavaObject);
				if (flag)
				{
					goto IL_0acf;
				}
				object obj11 = array4 + 32;
				obj11 = text6;
				// not recovered: Method not found @1833880
				flag = androidJavaObject4 == null;
				text = text6;
				if (!flag)
				{
					// not recovered: Unmanaged memory load: [3CD8308]
					object obj12 = 0;
					obj8 = obj12;
					System.__Canon _ = androidJavaObject4.Call<System.__Canon>(text5, array4);
					ulong num8 = _0024IqQYAu((sbyte[])(object)_);
					num6 = unchecked((nint)null);
					ex6 = null;
					num7 = (nint)(&androidJavaObject);
					androidJavaObject = androidJavaObject4;
					flag5 = false;
					ex3 = null;
					num5 = (nint)(&num2);
					androidJavaObject2 = androidJavaObject3;
					array5 = array4;
					num4 = (nint)(&androidJavaObject2);
					obj13 = 2;
					num = (nint)(&androidJavaObject);
					text = text5;
					num9 = num8;
					goto IL_101c;
				}
			}
			NullReferenceException ex7 = new NullReferenceException();
			num6 = unchecked((nint)null);
			ex6 = null;
			num7 = (nint)(&androidJavaObject);
			androidJavaObject = androidJavaObject4;
			flag5 = false;
			ex3 = null;
			num5 = (nint)(&num2);
			androidJavaObject2 = androidJavaObject3;
			obj8 = 0;
			array3 = array2;
			num4 = (nint)(&androidJavaObject2);
			num = (nint)(&androidJavaObject);
		}
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_0a5d;
		IL_0acf:
		ex = new IndexOutOfRangeException();
		text2 = text;
		goto IL_0ae5;
		IL_0b02:
		// not recovered: Method not found @1833D8C
		ex4 = new ArgumentNullException();
		text4 = null;
		goto IL_0b1f;
		IL_0a95:
		IndexOutOfRangeException ex9 = new IndexOutOfRangeException();
		// not recovered: Method not found @186C100
		OutOfMemoryException ex10 = new OutOfMemoryException();
		// not recovered: Method not found @186C100
		goto IL_0acf;
		IL_0b3c:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex11 = new ArgumentNullException();
		text = null;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
		}
		else
		{
			if ((nint)text != 1)
			{
				throw new ArgumentNullException();
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
		}
		array5 = array3;
		obj13 = 0;
		num9 = 0uL;
		goto IL_101c;
		IL_101c:
		throw new ArgumentNullException();
		IL_0b1f:
		// not recovered: Method not found @1833D8C
		ex5 = new ArgumentNullException();
		text7 = null;
		goto IL_0b3c;
		IL_0ae5:
		// not recovered: Method not found @1833D8C
		ex2 = new ArgumentNullException();
		text3 = null;
		goto IL_0b02;
		IL_0a79:
		NullReferenceException ex12 = new NullReferenceException();
		OutOfMemoryException ex13 = new OutOfMemoryException();
		goto IL_0a95;
		IL_0a6b:
		IndexOutOfRangeException ex14 = new IndexOutOfRangeException();
		goto IL_0a79;
		IL_0a5d:
		IndexOutOfRangeException ex15 = new IndexOutOfRangeException();
		goto IL_0a6b;
	}

	[Token(Token = "0x6000243")]
	[Address(RVA = "0x1A525F8", Offset = "0x1A4E5F8", Length = "0x188")]
	private static ulong _0024IqQYAu(sbyte[] _1)
	{
		if (_1 != null && _1.Length >= 8)
		{
			string value = _0024heeIMv._0024GSIWlx(79);
			// not recovered: Unmanaged memory load: [3CD6F20]
			object obj = 0;
			StringBuilder stringBuilder = new StringBuilder(value);
			if (_1.Length >= 1)
			{
				object obj2 = _1.Length & 0xFFFFFFFFL;
				object obj3 = _1 + 32;
				object obj4 = 1;
				object obj5 = 0;
				byte b = default;
				while (true)
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2);
					object obj6 = !flag;
					if (obj6 == null)
					{
						string text = _0024heeIMv._0024GSIWlx(80);
						string value2 = b.ToString(text);
						if (stringBuilder != null)
						{
							// not recovered: Unmanaged memory load: [v70 @ X23_v4+v190 @ X21_v6]
							object obj7 = -_1[0];
							bool flag2 = obj7 == null;
							obj4 &= flag2;
							StringBuilder stringBuilder2 = stringBuilder.Append(value2);
							obj2 = _1.Length;
							obj5++;
							if ((nint)obj5 >= _1.Length)
							{
								break;
							}
							continue;
						}
						NullReferenceException ex = new NullReferenceException();
					}
					IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
					return (ulong)(long)ex2;
				}
				object obj8 = obj4 & 1;
				if (obj8 == null)
				{
					nint num = (nint)stringBuilder;
					// not recovered: Indirect call: [v268 @ X8_v17 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)
					string _2 = default;
					return _0024CCyOOM._0024qMpZIU(_2);
				}
			}
		}
		return 0uL;
	}

	[Token(Token = "0x6000246")]
	[Address(RVA = "0x1A527E8", Offset = "0x1A4E7E8", Length = "0x314")]
	private unsafe static void _0024UrODZB(RemotePlayer _1, _0024MmuTVa _2, float _3)
	{
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v54 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v56 @ X8_v4+78]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		_0024MmuTVa obj5 = _2;
		if (obj4 == null)
		{
			RuntimePlatform platform = Application.platform;
			if (platform == RuntimePlatform.Android)
			{
				string dataPath = Application.dataPath;
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v401 @ X8_v37+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v401 @ X8_v37+98]
				object obj8 = (nint)0 + (nint)120;
				// not recovered: Method not found @1833880
				obj5 = (_0024MmuTVa)(object)dataPath;
			}
			else
			{
				bool flag2 = _0024RDPaOs;
				bool flag3 = !flag2;
				obj5 = _2;
				if (flag3)
				{
					return;
				}
			}
		}
		bool flag4 = _2 == null;
		RandomNumberGenerator randomNumberGenerator = null;
		float num = _3;
		if (!flag4)
		{
			bool flag5 = (byte)(~(_2._0024PFnPyi ? 1u : 0u)) != 0;
			object obj9 = !flag5;
			if (obj9 != null)
			{
				return;
			}
			bool flag6 = (byte)(~(_2._0024nUjIOe ? 1u : 0u)) != 0;
			object obj10 = !flag6;
			if (obj10 != null)
			{
				return;
			}
			bool flag7 = (object)_1 == null;
			randomNumberGenerator = null;
			num = _3;
			if (!flag7)
			{
				bool flag8 = _0024KTqrBt(_1.Id);
				bool flag9 = !flag8;
				object obj11 = !flag9;
				if (obj11 != null || ~(_1._0024wvutya ? 1u : 0u) != 0)
				{
					return;
				}
				num = _3 - _1._0024uvolEK;
				if ((double)num < 4.0)
				{
					return;
				}
				// not recovered: Method not found @1A18DE4
				PlayerNetwork playerNetwork = default;
				bool flag10 = (object)playerNetwork == null;
				randomNumberGenerator = null;
				double num2 = 4.0;
				if (!flag10)
				{
					float num3 = playerNetwork._0024sSclBt(_1.Id);
					if (!((double)num3 > 0.5))
					{
						float unscaledTime = Time.unscaledTime;
						object obj12 = obj;
						// not recovered: Unmanaged memory load: [v487 @ X8_v25+98]
						object obj13 = 0;
						// not recovered: Unmanaged memory load: [v275 @ X8_v26+D8]
						num2 = 0.0;
						// not recovered: Unmanaged memory load: [v275 @ X8_v26+D8]
						if (!(unscaledTime < 0f) && !(_2._0024SrGHFB > _3))
						{
							int num4 = _2._0024YcqAwe + 1;
							num = _3 + 8f;
							_2._0024YcqAwe = num4;
							_2._0024SrGHFB = num;
							if (num4 >= 6)
							{
								num = _3 + 20f;
								_2._0024SrGHFB = num;
							}
							bool flag11 = _2._0024LvtIoJ == null;
							object obj14 = !flag11;
							randomNumberGenerator = null;
							nint num5 = unchecked((nint)null);
							if (obj14 != null)
							{
								goto IL_042f;
							}
							// not recovered: Unmanaged memory load: [3CD48C8]
							object obj15 = 0;
							// not recovered: Unknown call target operand: "SzArrayNew"
							_0024MmuTVa obj16 = default;
							_2._0024LvtIoJ = (byte[])(object)obj16;
							object obj17 = _2 + 256;
							// not recovered: Method not found @1833880
							RandomNumberGenerator randomNumberGenerator2 = RandomNumberGenerator.Create();
							bool flag12 = randomNumberGenerator2 == null;
							object obj18 = (object)(&randomNumberGenerator);
							randomNumberGenerator = randomNumberGenerator2;
							num5 = unchecked((nint)null);
							obj5 = obj16;
							if (flag12)
							{
								goto IL_0546;
							}
							nint num6 = (nint)randomNumberGenerator2;
							obj5 = (_0024MmuTVa)(object)_2._0024LvtIoJ;
							// not recovered: Unmanaged memory load: [v468 @ X8_v33 (Il2CppClass<System.Security.Cryptography.RandomNumberGenerator>)+198]
							num5 = 0;
							// not recovered: Indirect call: [v468 @ X8_v33 (Il2CppClass<System.Security.Cryptography.RandomNumberGenerator>)+190] (should have been resolved before IL gen)
							obj18 = (object)(&randomNumberGenerator);
							goto IL_0612;
						}
						return;
					}
					return;
				}
			}
		}
		goto IL_052a;
		IL_042f:
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj19 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		Array array = default;
		bool flag13 = array == null;
		obj5 = (_0024MmuTVa)18;
		if (!flag13)
		{
			// not recovered: Unmanaged memory load: [v184 @ X0_v28 (System.Array)+18]
			bool flag14 = (nint)0 == 0;
			obj5 = (_0024MmuTVa)18;
			if (flag14)
			{
				goto IL_0538;
			}
			_ = 57;
			Buffer.BlockCopy(_2._0024LvtIoJ, 0, array, 2, 16);
			// not recovered: Method not found @1A18DE4
			PlayerNetwork playerNetwork2 = default;
			bool flag15 = (object)playerNetwork2 == null;
			nint num5 = (nint)array;
			obj5 = null;
			if (!flag15)
			{
				string id = _1.Id;
				// not recovered: Unmanaged memory load: [v184 @ X0_v28 (System.Array)+18]
				playerNetwork2._0024QVlDOa(id, (byte[])array, 0, _4: true);
				return;
			}
		}
		goto IL_052a;
		IL_052a:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0538;
		IL_0538:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		goto IL_0546;
		IL_0546:
		NullReferenceException ex3 = new NullReferenceException();
		if ((nint)obj5 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
		}
		else
		{
			if ((nint)obj5 != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
		}
		goto IL_0612;
		IL_0612:
		// not recovered: Method not found @15D4AE8
		goto IL_042f;
	}

	[Token(Token = "0x6000247")]
	[Address(RVA = "0x1A52AFC", Offset = "0x1A4EAFC", Length = "0x1EC")]
	private static void _0024kwYQnd(string _1, _0024MmuTVa _2)
	{
		bool flag = (byte)(~(_2._0024SdLlLJ ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj != null || _0024KTqrBt(_1))
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj2 = 0;
		_2._0024SdLlLJ = true;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v155 @ X0_v13+98]
		object obj4 = 0;
		object _3;
		if ((bool)(UnityEngine.Object)obj4)
		{
			object obj5 = obj2;
			// not recovered: Unmanaged memory load: [v185 @ X0_v27+98]
			object obj6 = 0;
			RemotePlayer remotePlayer = ((PlayerNetwork)obj6)._0024AynqvE(_1);
			if ((bool)remotePlayer)
			{
				_3 = remotePlayer + 40;
				goto IL_014d;
			}
		}
		else
		{
			bool flag2 = (UnityEngine.Object)null;
			bool flag3 = !flag2;
			object obj7 = !flag3;
			if (obj7 != null)
			{
				throw new NullReferenceException();
			}
		}
		// not recovered: Unmanaged memory load: [3CD4A78]
		_3 = 0;
		goto IL_014d;
		IL_014d:
		_0024lPEDlQ._0024eJHNFm(_1, (string)_3, 3, _4: true);
	}

	[Token(Token = "0x6000248")]
	[Address(RVA = "0x1A52CE8", Offset = "0x1A4ECE8", Length = "0x798")]
	public static void _0024Dmcwbi(string _1, byte[] _2, int _3)
	{
		// not recovered: Unmanaged memory load: [3CD8320]
		object obj = 0;
		_0024uBvLSj obj2 = new _0024uBvLSj();
		_0024ZVQcOC obj10;
		uint num6;
		_0024kBgssc obj37;
		object obj38;
		object obj40;
		object obj42;
		if (obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj3 = 0;
			object obj4 = obj2 + 24;
			obj4 = _1;
			// not recovered: Method not found @1833880
			object obj5 = obj3;
			// not recovered: Unmanaged memory load: [v507 @ X0_v15+98]
			object obj6 = 0;
			if (!(UnityEngine.Object)obj6)
			{
				return;
			}
			if (obj6 != null)
			{
				string text = ((PlayerNetwork)obj6)._0024RNniif;
				if (_3 < 2 || text == null)
				{
					return;
				}
				string text2 = ((PlayerNetwork)obj6)._0024RNniif;
				object obj7 = obj2 + 16;
				obj7 = text2;
				// not recovered: Method not found @1833880
				if (_2 != null)
				{
					if (_3 == 18)
					{
						bool flag = _2[1] == 0;
						object obj8 = !flag;
						if (obj8 == null)
						{
							// not recovered: Unmanaged memory load: [3CD8330]
							object obj9 = 0;
							obj10 = new _0024ZVQcOC();
							if (obj10 != null)
							{
								object obj11 = obj10 + 64;
								obj11 = obj2;
								// not recovered: Method not found @1833880
								RuntimePlatform platform = Application.platform;
								if (platform != RuntimePlatform.Android)
								{
									return;
								}
								// not recovered: Unmanaged memory load: [3CD60A8]
								object obj12 = 0;
								object obj13 = obj12;
								object obj14 = obj11;
								if (obj11 != null)
								{
									// not recovered: Unmanaged memory load: [v246 @ X0_v80+98]
									object obj15 = 0;
									// not recovered: Unmanaged memory load: [v117 @ X9_v13+68]
									if ((nint)0 != 0)
									{
										// not recovered: Unmanaged memory load: [3CD5110]
										object obj16 = 0;
										// not recovered: Unmanaged memory load: [v117 @ X9_v13+68]
										nint num = 0;
										// not recovered: Unmanaged memory load: [v279 @ X8_v54+18]
										if (((Dictionary<System.__Canon, float>)num).TryGetValue((System.__Canon)0, out var value))
										{
											float time = Time.time;
											float num2 = time - value;
											if ((double)num2 < 3.0)
											{
												return;
											}
										}
										object obj17 = obj11;
										if (obj11 != null)
										{
											object obj18 = obj12;
											// not recovered: Unmanaged memory load: [v653 @ X9_v16+98]
											object obj19 = 0;
											float time2 = Time.time;
											// not recovered: Unmanaged memory load: [v119 @ X9_v17+68]
											if ((nint)0 != 0)
											{
												// not recovered: Unmanaged memory load: [3CD5128]
												object obj20 = 0;
												// not recovered: Unmanaged memory load: [v119 @ X9_v17+68]
												nint num3 = 0;
												// not recovered: Unmanaged memory load: [v280 @ X8_v55+18]
												((Dictionary<System.__Canon, float>)num3)[(System.__Canon)0] = time2;
												// not recovered: Unmanaged memory load: [3CD48C8]
												object obj21 = 0;
												// not recovered: Unknown call target operand: "SzArrayNew"
												object obj22 = obj10 + 24;
												object obj23 = default;
												obj22 = obj23;
												// not recovered: Method not found @1833880
												Buffer.BlockCopy(_2, 2, (Array)obj22, 0, 16);
												string dataPath = Application.dataPath;
												object obj24 = obj10 + 16;
												obj24 = dataPath;
												// not recovered: Method not found @1833880
												// not recovered: Unmanaged memory load: [v274 @ X19_v10+30]
												object obj25 = 0;
												// not recovered: Unmanaged memory load: [v274 @ X19_v10+30]
												if ((nint)0 != 0)
												{
													// not recovered: Unmanaged memory load: [v281 @ X8_v60+18]
													if (obj10._0024zzQLcQ = _0024KTqrBt((string)0))
													{
														ulong num4 = (obj10._0024KocBSN = _0024yOjqiO);
														bool flag2 = (byte)(~(obj10._0024zzQLcQ ? 1u : 0u)) != 0;
														bool flag3 = (byte)num4 != 0;
														if (!flag2)
														{
															ulong num5 = _0024rBVOZE;
															num6 = (uint)num5;
															goto IL_0d66;
														}
													}
													else
													{
														obj10._0024KocBSN = 0uL;
													}
													ulong _4 = _0024rBVOZE;
													num6 = _0024dSNovf(_4);
													goto IL_0d66;
												}
											}
										}
									}
								}
							}
							goto IL_0cdd;
						}
					}
					object obj26 = _2[1] - 1;
					bool flag4 = (nint)obj26 < 1;
					object obj27 = !flag4;
					object obj28 = obj26 - 1;
					bool flag5 = obj28 == null;
					object obj29 = !flag5;
					object obj30 = obj27 & obj29;
					if (obj30 != null)
					{
						return;
					}
					object obj31 = _3 - 52;
					bool flag6 = (nint)obj31 < 40;
					object obj32 = !flag6;
					object obj33 = obj31 - 40;
					bool flag7 = obj33 == null;
					object obj34 = !flag7;
					object obj35 = obj32 & obj34;
					if (obj35 != null)
					{
						return;
					}
					// not recovered: Unmanaged memory load: [3CD8340]
					object obj36 = 0;
					obj37 = new _0024kBgssc();
					if (obj37 != null)
					{
						obj38 = obj37 + 72;
						obj38 = obj2;
						// not recovered: Method not found @1833880
						object obj39 = obj38;
						if (obj38 != null)
						{
							// not recovered: Unmanaged memory load: [3CD60A8]
							obj40 = 0;
							// not recovered: Unmanaged memory load: [v283 @ X8_v16+18]
							_0024MmuTVa obj41 = _0024QCdQyw((string)0);
							obj42 = obj37 + 48;
							obj42 = obj41;
							// not recovered: Method not found @1833880
							object obj43 = obj42;
							if (obj42 != null)
							{
								// not recovered: Unmanaged memory load: [v284 @ X8_v17+114]
								bool flag8 = (nint)0 == 0;
								object obj44 = !flag8;
								if (obj44 != null)
								{
									return;
								}
								// not recovered: Unmanaged memory load: [v284 @ X8_v17+115]
								bool flag9 = (nint)0 == 0;
								object obj45 = !flag9;
								if (obj45 != null)
								{
									return;
								}
								// not recovered: Unmanaged memory load: [v284 @ X8_v17+100]
								if ((nint)0 == 0)
								{
									return;
								}
								bool flag10 = _0024RDPaOs;
								bool flag11 = !flag10;
								IntPtr intPtr = default;
								int num7 = (int)(nint)intPtr;
								if (!flag11)
								{
									bool flag12 = _2.Length < 51;
									object obj46 = !flag12;
									object obj47 = _2.Length - 51;
									bool flag13 = obj47 == null;
									object obj48 = ~obj46;
									object obj49 = obj48 | flag13;
									if (obj49 != null)
									{
										goto IL_0ceb;
									}
									bool flag14 = _2[51] == 255;
									num7 = (int)(nint)intPtr;
									if (!flag14)
									{
										object obj50 = obj38;
										if (obj38 != null)
										{
											// not recovered: Unmanaged memory load: [v285 @ X8_v41+18]
											RemotePlayer remotePlayer = ((PlayerNetwork)obj6)._0024AynqvE((string)0);
											object obj51 = obj38;
											if (obj38 != null)
											{
												object _5;
												if ((bool)remotePlayer)
												{
													if ((object)remotePlayer == null)
													{
														goto IL_0cdd;
													}
													_5 = remotePlayer + 40;
												}
												else
												{
													// not recovered: Unmanaged memory load: [3CD4A78]
													_5 = 0;
												}
												bool flag15 = _2.Length < 50;
												object obj52 = !flag15;
												object obj53 = _2.Length - 50;
												bool flag16 = obj53 == null;
												object obj54 = ~obj52;
												object obj55 = obj54 | flag16;
												if (obj55 != null)
												{
													goto IL_0ceb;
												}
												Encoding aSCII = Encoding.ASCII;
												if (aSCII != null)
												{
													nint num8 = (nint)aSCII;
													// not recovered: Indirect call: [v677 @ X8_v44 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
													// not recovered: Unmanaged memory load: [v286 @ X8_v42+18]
													string _6 = default;
													_0024WicZmy._0024mxDNAt((string)0, (string)_5, _2[50], _2[51], _6);
													num7 = _2[51];
													goto IL_0a41;
												}
											}
										}
										goto IL_0cdd;
									}
								}
								goto IL_0a41;
							}
						}
					}
				}
			}
		}
		goto IL_0cdd;
		IL_0ceb:
		throw new IndexOutOfRangeException();
		IL_0a41:
		ulong num9 = BitConverter.ToUInt64(_2, 2);
		obj37._0024hOVAJR = num9;
		ulong num10 = BitConverter.ToUInt64(_2, 10);
		obj37._0024EOmVto = num10;
		object obj56 = obj40;
		object obj57 = _2[1] - 2;
		bool flag17 = obj57 == null;
		obj37._0024SkboVY = flag17;
		// not recovered: Unmanaged memory load: [v124 @ X9_v9+98]
		object obj58 = 0;
		// not recovered: Unmanaged memory load: [v700 @ X8_v23+78]
		if ((nint)0 != 0)
		{
			object obj59 = obj42;
			if (obj42 != null)
			{
				_ = 1;
				object obj60 = obj42;
				if (obj42 != null)
				{
					object obj61 = obj37 + 24;
					// not recovered: Unmanaged memory load: [v290 @ X8_v27+100]
					obj61 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD48C8]
					object obj62 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					object obj63 = obj37 + 56;
					object obj64 = default;
					obj63 = obj64;
					// not recovered: Method not found @1833880
					Buffer.BlockCopy(_2, 18, (Array)obj63, 0, 32);
					object obj65 = obj40;
					// not recovered: Unmanaged memory load: [v746 @ X8_v30+98]
					object obj66 = 0;
					object obj67 = obj37 + 16;
					// not recovered: Unmanaged memory load: [v748 @ X8_v31+78]
					obj67 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD4898]
					object obj68 = 0;
					object obj69 = default;
					Action action = new Action(obj37, (IntPtr)obj69);
					// not recovered: Unmanaged memory load: [3CD8338]
					obj69 = 0;
					Task task = Task.Run(action);
					return;
				}
			}
		}
		else
		{
			if (!_0024RDPaOs)
			{
				return;
			}
			object obj70 = obj38;
			if (obj38 != null)
			{
				// not recovered: Unmanaged memory load: [v291 @ X8_v25+18]
				_0024PkmQUD((string)0, obj37._0024jHRuhy, obj37._0024hOVAJR, obj37._0024EOmVto, obj37._0024SkboVY);
				return;
			}
		}
		goto IL_0cdd;
		IL_0cdd:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0ceb;
		IL_0d66:
		obj10._0024QBgJeZ = (ulong)(int)num6;
		// not recovered: Method not found @1A5808C
		byte b = default;
		obj10._0024zGsTDB = b;
		// not recovered: Method not found @1A580DC
		object obj72 = default;
		object obj71 = obj72 & 1;
		byte b2 = default;
		if (obj71 != null)
		{
			// not recovered: Method not found @1A5812C
		}
		else
		{
			b2 = 255;
		}
		obj10._0024WQHbqZ = b2;
		Encoding aSCII2 = Encoding.ASCII;
		// not recovered: Method not found @1A5817C
		if (aSCII2 != null)
		{
			nint num11 = (nint)aSCII2;
			// not recovered: Indirect call: [v798 @ X8_v66 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
			object obj73 = obj10 + 48;
			object obj74 = default;
			obj73 = obj74;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj75 = 0;
			object obj76 = default;
			Action action2 = new Action(obj10, (IntPtr)obj76);
			// not recovered: Unmanaged memory load: [3CD8328]
			obj76 = 0;
			Task task2 = Task.Run(action2);
			return;
		}
		goto IL_0cdd;
	}

	[Token(Token = "0x6000249")]
	[Address(RVA = "0x1A53480", Offset = "0x1A4F480", Length = "0x154")]
	private static void _0024PkmQUD(string _1, _0024MmuTVa _2, ulong _3, ulong _4, bool _5)
	{
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj = 0;
		if (_5)
		{
			_0024JebzBu(_4);
			object obj2 = _2 + 256;
			_2._0024LvtIoJ = null;
			// not recovered: Method not found @1833880
			bool flag;
			if (!_0024RDPaOs || _0024bBlagq._0024WGppCI)
			{
				flag = true;
			}
			else
			{
				object obj3 = _2._0024YcqAwe - 5;
				bool flag2 = (nint)obj3 < 0;
				bool flag3 = obj3 == null;
				int num = _2._0024YcqAwe ^ 5;
				int num2 = _2._0024YcqAwe ^ obj3;
				int num3 = num & num2;
				bool flag4 = num3 < 0;
				bool flag5 = flag2 == flag4;
				object obj4 = !flag3;
				bool flag6 = (byte)((flag5 & obj4) ? 1 : 0) != 0;
				flag = flag6;
			}
			_2._0024PFnPyi = flag;
		}
		else
		{
			_2._0024PFnPyi = true;
			if (_0024RDPaOs)
			{
				object obj5 = obj;
				// not recovered: Unmanaged memory load: [v152 @ X8_v7+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v75 @ X8_v8+58]
				((Dictionary<System.__Canon, ulong>)0)[(System.__Canon)(object)_1] = _3;
				_0024flITlU(_1, _4);
			}
		}
	}

	[Token(Token = "0x600024A")]
	[Address(RVA = "0x1A535D4", Offset = "0x1A4F5D4", Length = "0x118")]
	private static void _0024uaegKH(string _1, _0024MmuTVa _2, ulong _3, ulong _4, byte[] _5, byte[] _6, bool _7)
	{
		_2._0024nUjIOe = false;
		if (_6 != null)
		{
			if (_0024qtQnUy(_5, _6))
			{
				_0024PkmQUD(_1, _2, _3, _4, _7);
				return;
			}
			object obj = _2 + 256;
			_2._0024LvtIoJ = null;
			// not recovered: Method not found @1833880
			if (++_2._0024MKmtxA >= 2)
			{
				_0024kwYQnd(_1, _2);
			}
		}
		else
		{
			_2._0024YcqAwe = 0;
		}
	}

	[Token(Token = "0x600024B")]
	[Address(RVA = "0x1A536EC", Offset = "0x1A4F6EC", Length = "0x70")]
	public static bool _0024qtQnUy(byte[] _1, byte[] _2)
	{
		if (_1 != null && _2 != null)
		{
			if (_1.Length == _2.Length)
			{
				if (_1.Length >= 1)
				{
					object obj = _1.Length & 0xFFFFFFFFL;
					object obj2 = _1 + 32;
					object obj3 = _2 + 32;
					object obj4 = 0;
					object obj5 = default;
					obj3 = obj5;
					object obj6 = default;
					obj2 = obj6;
					object obj7 = default;
					obj4 = obj7;
					object obj8 = default;
					obj = obj8;
					do
					{
						obj2++;
						obj--;
						obj3++;
						object obj9 = obj3 ^ obj2;
						obj4 |= obj9;
					}
					while ((nint)obj != 1);
					return obj4 == null;
				}
				return true;
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600024C")]
	[Address(RVA = "0x1A5375C", Offset = "0x1A4F75C", Length = "0x910")]
	public unsafe static byte[] _0024Sdpjic(string _1, byte[] _2, ulong _3, ulong _4, string _5, string _6)
	{
		// not recovered: Unmanaged memory load: [3CD82B0]
		object obj = 0;
		FileStream fileStream = new FileStream(_1, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		SHA256 sHA = SHA256.Create();
		// not recovered: Unmanaged memory load: [3CD48C8]
		FileStream fileStream2 = (FileStream)0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v111 @ X0_v9+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v113 @ X8_v6+80]
		bool flag = (nint)0 == 0;
		object obj5 = !flag;
		FileMode fileMode = FileMode.Open;
		// not recovered: Unmanaged memory load: [v113 @ X8_v6+80]
		long num = 0L;
		MemoryStream memoryStream = default;
		object obj6;
		NullReferenceException ex;
		object obj7;
		object obj8 = default;
		object obj9;
		OutOfMemoryException ex2;
		FileShare fileShare;
		FileAccess fileAccess;
		FileMode fileMode2;
		byte[] array;
		ulong num3;
		ulong num4;
		long num5;
		long num6;
		object obj10 = default;
		long num2;
		if (obj5 == null)
		{
			bool flag2 = fileStream == null;
			memoryStream = null;
			obj6 = 0;
			ex = null;
			obj7 = (object)(&obj8);
			obj9 = 0;
			ex2 = null;
			fileShare = FileShare.ReadWrite;
			fileAccess = FileAccess.Read;
			fileMode2 = FileMode.Open;
			num2 = 4096L;
			array = _2;
			num3 = _3;
			num4 = _4;
			// not recovered: Unmanaged memory load: [v113 @ X8_v6+80]
			num5 = 0L;
			num6 = 66646016L;
			if (flag2)
			{
				goto IL_199e;
			}
			nint num7 = (nint)fileStream;
			// not recovered: Unmanaged memory load: [v145 @ X8_v89 (Il2CppClass<System.IO.FileStream>)+1E0]
			obj10 = 0;
			// not recovered: Indirect call: [v145 @ X8_v89 (Il2CppClass<System.IO.FileStream>)+1E0] (should have been resolved before IL gen)
			long num9 = default;
			long num8 = Math.Min(num9, 524288L);
			// not recovered: Unknown call target operand: "SzArrayNew"
			bool flag3 = fileStream == null;
			memoryStream = null;
			obj6 = 0;
			ex = null;
			obj7 = (object)(&obj8);
			fileStream2 = fileStream;
			obj9 = 0;
			ex2 = null;
			fileShare = FileShare.ReadWrite;
			fileAccess = FileAccess.Read;
			fileMode2 = (FileMode)0;
			num2 = num8;
			array = _2;
			num3 = _3;
			num4 = _4;
			num5 = num9;
			num6 = num8;
			if (flag3)
			{
				goto IL_19ac;
			}
			nint num10 = (nint)fileStream;
			// not recovered: Indirect call: [v471 @ X8_v93 (Il2CppClass<System.IO.FileStream>)+1E0] (should have been resolved before IL gen)
			nint num11 = (nint)fileStream;
			object obj12 = default;
			object obj11 = obj12 - num8;
			// not recovered: Unmanaged memory load: [v339 @ X8_v94 (Il2CppClass<System.IO.FileStream>)+200]
			obj10 = 0;
			// not recovered: Unmanaged memory load: [v339 @ X8_v94 (Il2CppClass<System.IO.FileStream>)+208]
			fileMode2 = (FileMode)0;
			// not recovered: Indirect call: [v339 @ X8_v94 (Il2CppClass<System.IO.FileStream>)+200] (should have been resolved before IL gen)
			long num12 = default;
			_0024aSAqRA(fileStream, (byte[])num12);
			bool flag4 = sHA == null;
			memoryStream = null;
			obj6 = 0;
			ex = null;
			obj7 = (object)(&obj8);
			fileStream2 = fileStream;
			obj9 = 0;
			ex2 = null;
			fileShare = FileShare.ReadWrite;
			fileAccess = FileAccess.Read;
			num2 = num12;
			array = _2;
			num3 = _3;
			num4 = _4;
			num5 = num12;
			num6 = num8;
			if (flag4)
			{
				goto IL_19ba;
			}
			byte[] array2 = sHA.ComputeHash((byte[])num12);
			object obj13 = obj2;
			// not recovered: Unmanaged memory load: [v633 @ X8_v95+98]
			obj10 = 0;
			// not recovered: Unmanaged memory load: [v633 @ X8_v95+98]
			object obj14 = (nint)0 + (nint)128;
			// not recovered: Method not found @1833880
			fileStream2 = fileStream;
			fileMode = (FileMode)0;
			num = (long)array2;
		}
		// not recovered: Unmanaged memory load: [3CD8348]
		object obj15 = 0;
		MemoryStream memoryStream2 = new MemoryStream();
		bool flag5 = _2 == null;
		object obj16 = 0;
		OutOfMemoryException ex3 = null;
		object obj17 = (object)(&memoryStream);
		memoryStream = memoryStream2;
		object obj18 = 0;
		NullReferenceException ex4 = null;
		obj7 = (object)(&obj8);
		obj9 = 0;
		OutOfMemoryException ex5 = null;
		FileShare fileShare2 = FileShare.ReadWrite;
		FileAccess fileAccess2 = FileAccess.Read;
		byte[] array3 = null;
		byte[] array4 = _2;
		ulong num13 = _3;
		ulong num14 = _4;
		MemoryStream memoryStream3 = memoryStream2;
		if (flag5)
		{
			goto IL_17b4;
		}
		bool flag6 = memoryStream2 == null;
		obj16 = 0;
		ex3 = null;
		obj17 = (object)(&memoryStream);
		memoryStream = memoryStream2;
		obj18 = 0;
		ex4 = null;
		obj7 = (object)(&obj8);
		obj9 = 0;
		ex5 = null;
		fileShare2 = FileShare.ReadWrite;
		fileAccess2 = FileAccess.Read;
		array3 = null;
		array4 = _2;
		num13 = _3;
		num14 = _4;
		memoryStream3 = memoryStream2;
		if (flag6)
		{
			goto IL_17c2;
		}
		nint num15 = (nint)memoryStream2;
		fileAccess2 = (FileAccess)_2.Length;
		// not recovered: Unmanaged memory load: [v421 @ X8_v57 (Il2CppClass<System.IO.MemoryStream>)+380]
		obj10 = 0;
		// not recovered: Unmanaged memory load: [v421 @ X8_v57 (Il2CppClass<System.IO.MemoryStream>)+388]
		fileShare2 = FileShare.None;
		// not recovered: Indirect call: [v421 @ X8_v57 (Il2CppClass<System.IO.MemoryStream>)+380] (should have been resolved before IL gen)
		byte[] bytes = BitConverter.GetBytes(_3);
		bool flag7 = memoryStream2 == null;
		obj16 = 0;
		ex3 = null;
		obj17 = (object)(&memoryStream);
		memoryStream = memoryStream2;
		obj18 = 0;
		ex4 = null;
		obj7 = (object)(&obj8);
		obj9 = 0;
		ex5 = null;
		fileMode = (FileMode)0;
		array3 = bytes;
		array4 = (byte[])(object)memoryStream2;
		num13 = _3;
		num14 = _4;
		memoryStream3 = memoryStream2;
		if (flag7)
		{
			goto IL_17d0;
		}
		nint num16 = (nint)memoryStream2;
		// not recovered: Unmanaged memory load: [v523 @ X8_v58 (Il2CppClass<System.IO.MemoryStream>)+380]
		obj10 = 0;
		// not recovered: Unmanaged memory load: [v523 @ X8_v58 (Il2CppClass<System.IO.MemoryStream>)+388]
		fileShare2 = FileShare.None;
		// not recovered: Indirect call: [v523 @ X8_v58 (Il2CppClass<System.IO.MemoryStream>)+380] (should have been resolved before IL gen)
		byte[] bytes2 = BitConverter.GetBytes(_4);
		bool flag8 = memoryStream2 == null;
		obj16 = 0;
		ex3 = null;
		obj17 = (object)(&memoryStream);
		memoryStream = memoryStream2;
		obj18 = 0;
		ex4 = null;
		obj7 = (object)(&obj8);
		obj9 = 0;
		ex5 = null;
		fileAccess2 = (FileAccess)8;
		fileMode = (FileMode)0;
		array3 = bytes2;
		array4 = (byte[])(object)memoryStream2;
		num13 = (ulong)(long)memoryStream2;
		num14 = _4;
		memoryStream3 = memoryStream2;
		if (flag8)
		{
			goto IL_17de;
		}
		nint num17 = (nint)memoryStream2;
		// not recovered: Unmanaged memory load: [v647 @ X8_v59 (Il2CppClass<System.IO.MemoryStream>)+380]
		obj10 = 0;
		// not recovered: Unmanaged memory load: [v647 @ X8_v59 (Il2CppClass<System.IO.MemoryStream>)+388]
		fileShare2 = FileShare.None;
		// not recovered: Indirect call: [v647 @ X8_v59 (Il2CppClass<System.IO.MemoryStream>)+380] (should have been resolved before IL gen)
		Encoding aSCII = Encoding.ASCII;
		string text = _0024heeIMv._0024GSIWlx(14);
		string text2 = _5 + text + _6;
		bool flag9 = aSCII == null;
		obj16 = 0;
		ex3 = null;
		obj17 = (object)(&memoryStream);
		memoryStream = memoryStream2;
		obj18 = 0;
		ex4 = null;
		obj7 = (object)(&obj8);
		obj9 = 0;
		ex5 = null;
		fileAccess2 = (FileAccess)0;
		fileMode = (FileMode)_6;
		array3 = (byte[])(object)text2;
		array4 = (byte[])(object)memoryStream2;
		num13 = (ulong)(long)memoryStream2;
		num14 = (ulong)(long)aSCII;
		memoryStream3 = memoryStream2;
		if (flag9)
		{
			goto IL_17ec;
		}
		nint num18 = (nint)aSCII;
		// not recovered: Unmanaged memory load: [v781 @ X8_v63 (Il2CppClass<System.Text.Encoding>)+240]
		obj10 = 0;
		// not recovered: Unmanaged memory load: [v781 @ X8_v63 (Il2CppClass<System.Text.Encoding>)+248]
		fileMode = (FileMode)0;
		// not recovered: Indirect call: [v781 @ X8_v63 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
		byte[] array5 = default;
		bool flag10 = array5 == null;
		obj16 = 0;
		ex3 = null;
		obj17 = (object)(&memoryStream);
		memoryStream = memoryStream2;
		obj18 = 0;
		ex4 = null;
		obj7 = (object)(&obj8);
		obj9 = 0;
		ex5 = null;
		fileAccess2 = (FileAccess)0;
		array3 = array5;
		array4 = (byte[])(object)memoryStream2;
		num13 = (ulong)(long)memoryStream2;
		num14 = (ulong)(long)aSCII;
		memoryStream3 = memoryStream2;
		if (flag10)
		{
			goto IL_1808;
		}
		bool flag11 = memoryStream2 == null;
		obj16 = 0;
		ex3 = null;
		obj17 = (object)(&memoryStream);
		memoryStream = memoryStream2;
		obj18 = 0;
		ex4 = null;
		obj7 = (object)(&obj8);
		obj9 = 0;
		ex5 = null;
		fileAccess2 = (FileAccess)0;
		array3 = array5;
		array4 = (byte[])(object)memoryStream2;
		num13 = (ulong)(long)memoryStream2;
		num14 = (ulong)(long)aSCII;
		memoryStream3 = memoryStream2;
		if (flag11)
		{
			goto IL_1825;
		}
		nint num19 = (nint)memoryStream2;
		fileAccess2 = (FileAccess)array5.Length;
		// not recovered: Unmanaged memory load: [v1005 @ X8_v64 (Il2CppClass<System.IO.MemoryStream>)+380]
		obj10 = 0;
		// not recovered: Unmanaged memory load: [v1005 @ X8_v64 (Il2CppClass<System.IO.MemoryStream>)+388]
		fileShare2 = FileShare.None;
		// not recovered: Indirect call: [v1005 @ X8_v64 (Il2CppClass<System.IO.MemoryStream>)+380] (should have been resolved before IL gen)
		bool flag12 = fileStream == null;
		obj16 = 0;
		ex3 = null;
		obj17 = (object)(&memoryStream);
		memoryStream = memoryStream2;
		obj18 = 0;
		ex4 = null;
		obj7 = (object)(&obj8);
		obj9 = 0;
		ex5 = null;
		fileMode = (FileMode)0;
		array3 = array5;
		array4 = (byte[])(object)memoryStream2;
		num13 = (ulong)(long)memoryStream2;
		num14 = (ulong)(long)aSCII;
		memoryStream3 = memoryStream2;
		if (flag12)
		{
			goto IL_1833;
		}
		nint num20 = (nint)fileStream;
		// not recovered: Unmanaged memory load: [v1079 @ X8_v65 (Il2CppClass<System.IO.FileStream>)+1E0]
		obj10 = 0;
		// not recovered: Indirect call: [v1079 @ X8_v65 (Il2CppClass<System.IO.FileStream>)+1E0] (should have been resolved before IL gen)
		long value = default;
		byte[] bytes3 = BitConverter.GetBytes(value);
		bool flag13 = memoryStream2 == null;
		obj16 = 0;
		ex3 = null;
		obj17 = (object)(&memoryStream);
		memoryStream = memoryStream2;
		obj18 = 0;
		ex4 = null;
		obj7 = (object)(&obj8);
		obj9 = 0;
		ex5 = null;
		fileMode = (FileMode)0;
		array3 = bytes3;
		array4 = (byte[])(object)memoryStream2;
		num13 = (ulong)(long)memoryStream2;
		num14 = (ulong)(long)aSCII;
		memoryStream3 = memoryStream2;
		if (flag13)
		{
			goto IL_1841;
		}
		nint num21 = (nint)memoryStream2;
		// not recovered: Unmanaged memory load: [v1198 @ X8_v66 (Il2CppClass<System.IO.MemoryStream>)+380]
		obj10 = 0;
		// not recovered: Unmanaged memory load: [v1198 @ X8_v66 (Il2CppClass<System.IO.MemoryStream>)+388]
		fileShare2 = FileShare.None;
		// not recovered: Indirect call: [v1198 @ X8_v66 (Il2CppClass<System.IO.MemoryStream>)+380] (should have been resolved before IL gen)
		bool flag14 = num == 0;
		obj16 = 0;
		ex3 = null;
		obj17 = (object)(&memoryStream);
		memoryStream = memoryStream2;
		obj18 = 0;
		ex4 = null;
		obj7 = (object)(&obj8);
		obj9 = 0;
		ex5 = null;
		fileAccess2 = (FileAccess)8;
		fileMode = (FileMode)0;
		array3 = bytes3;
		array4 = (byte[])(object)memoryStream2;
		num13 = (ulong)(long)memoryStream2;
		num14 = (ulong)(long)aSCII;
		memoryStream3 = memoryStream2;
		if (flag14)
		{
			goto IL_184f;
		}
		bool flag15 = memoryStream2 == null;
		obj16 = 0;
		ex3 = null;
		obj17 = (object)(&memoryStream);
		memoryStream = memoryStream2;
		obj18 = 0;
		ex4 = null;
		obj7 = (object)(&obj8);
		obj9 = 0;
		ex5 = null;
		fileAccess2 = (FileAccess)8;
		fileMode = (FileMode)0;
		array3 = bytes3;
		array4 = (byte[])(object)memoryStream2;
		num13 = (ulong)(long)memoryStream2;
		num14 = (ulong)(long)aSCII;
		memoryStream3 = memoryStream2;
		if (flag15)
		{
			goto IL_185d;
		}
		nint num22 = (nint)memoryStream2;
		// not recovered: Unmanaged memory load: [v241 @ X25_v8 (System.Int64)+18]
		fileAccess2 = (FileAccess)0;
		// not recovered: Unmanaged memory load: [v1499 @ X8_v67 (Il2CppClass<System.IO.MemoryStream>)+380]
		obj10 = 0;
		// not recovered: Unmanaged memory load: [v1499 @ X8_v67 (Il2CppClass<System.IO.MemoryStream>)+388]
		fileShare2 = FileShare.None;
		// not recovered: Indirect call: [v1499 @ X8_v67 (Il2CppClass<System.IO.MemoryStream>)+380] (should have been resolved before IL gen)
		bool flag16 = memoryStream2 == null;
		obj16 = 0;
		ex3 = null;
		obj17 = (object)(&memoryStream);
		memoryStream = memoryStream2;
		obj18 = 0;
		ex4 = null;
		obj7 = (object)(&obj8);
		obj9 = 0;
		ex5 = null;
		fileMode = (FileMode)0;
		array3 = (byte[])num;
		array4 = (byte[])(object)memoryStream2;
		num13 = (ulong)(long)memoryStream2;
		num14 = (ulong)(long)aSCII;
		memoryStream3 = memoryStream2;
		if (flag16)
		{
			goto IL_186b;
		}
		nint num23 = (nint)memoryStream2;
		// not recovered: Unmanaged memory load: [v1564 @ X8_v68 (Il2CppClass<System.IO.MemoryStream>)+3E0]
		obj10 = 0;
		// not recovered: Indirect call: [v1564 @ X8_v68 (Il2CppClass<System.IO.MemoryStream>)+3E0] (should have been resolved before IL gen)
		bool flag17 = sHA == null;
		obj16 = 0;
		ex3 = null;
		obj17 = (object)(&memoryStream);
		memoryStream = memoryStream2;
		obj18 = 0;
		ex4 = null;
		obj7 = (object)(&obj8);
		obj9 = 0;
		ex5 = null;
		fileMode = (FileMode)0;
		byte[] array6 = default;
		array3 = array6;
		array4 = (byte[])(object)memoryStream2;
		num13 = (ulong)(long)memoryStream2;
		num14 = (ulong)(long)aSCII;
		memoryStream3 = memoryStream2;
		if (flag17)
		{
			goto IL_1879;
		}
		byte[] array7 = sHA.ComputeHash(array6);
		bool flag18 = fileStream == null;
		obj16 = 0;
		ex3 = null;
		obj17 = (object)(&memoryStream);
		memoryStream = memoryStream2;
		obj18 = 0;
		ex4 = null;
		obj7 = (object)(&obj8);
		obj9 = 0;
		ex5 = null;
		fileMode = (FileMode)0;
		array3 = array6;
		array4 = (byte[])(object)memoryStream2;
		num13 = (ulong)(long)memoryStream2;
		num14 = (ulong)(long)aSCII;
		memoryStream3 = memoryStream2;
		if (flag18)
		{
			goto IL_1887;
		}
		nint num24 = (nint)fileStream;
		// not recovered: Unmanaged memory load: [v1763 @ X8_v69 (Il2CppClass<System.IO.FileStream>)+1E0]
		object obj19 = 0;
		// not recovered: Indirect call: [v1763 @ X8_v69 (Il2CppClass<System.IO.FileStream>)+1E0] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [v113 @ X8_v6+80]
		if ((nint)0 != 0)
		{
		}
		object obj20 = default;
		long val = obj20 - 4096;
		long num25 = Math.Max(1L, val);
		num3 = 0uL;
		byte[] array8 = array7;
		byte[] array10 = default;
		byte[] array11;
		object obj23;
		object obj24 = default;
		object obj25;
		object obj26 = default;
		object obj27 = default;
		OutOfMemoryException ex10 = default;
		object obj28 = default;
		FileStream fileStream3;
		object obj29;
		MemoryStream memoryStream4;
		while (true)
		{
			array = (byte[])(num3 & 3);
			int num26 = (object)array << 3;
			ulong num27 = BitConverter.ToUInt64(array8, num26);
			bool flag19 = fileStream == null;
			fileMode2 = (FileMode)0;
			byte[] array9 = (byte[])num26;
			if (!flag19)
			{
				long num28 = (long)num27 / num25;
				object obj21 = num28 * num25;
				object obj22 = num27 - obj21;
				ulong value2 = ((ulong*)(nint)fileStream)->m_value;
				// not recovered: Unmanaged memory load: [v1813 @ X8_v76 (System.UInt64)+200]
				obj19 = 0;
				// not recovered: Unmanaged memory load: [v1813 @ X8_v76 (System.UInt64)+208]
				fileMode2 = (FileMode)0;
				// not recovered: Indirect call: [v1813 @ X8_v76 (System.UInt64)+200] (should have been resolved before IL gen)
				_0024aSAqRA(fileStream, array10);
				bool flag20 = array10 == null;
				array9 = array10;
				if (flag20)
				{
					goto IL_1659;
				}
				if (memoryStream2 != null)
				{
					nint num29 = (nint)memoryStream2;
					fileAccess2 = (FileAccess)array10.Length;
					// not recovered: Unmanaged memory load: [v1748 @ X8_v77 (Il2CppClass<System.IO.MemoryStream>)+380]
					obj19 = 0;
					// not recovered: Unmanaged memory load: [v1748 @ X8_v77 (Il2CppClass<System.IO.MemoryStream>)+388]
					fileShare2 = FileShare.None;
					// not recovered: Indirect call: [v1748 @ X8_v77 (Il2CppClass<System.IO.MemoryStream>)+380] (should have been resolved before IL gen)
					bool flag21 = (nint)array != 3;
					fileMode = (FileMode)0;
					array3 = array10;
					if (!flag21)
					{
						bool flag22 = sHA == null;
						fileMode2 = (FileMode)0;
						array11 = array10;
						if (flag22)
						{
							goto IL_166f;
						}
						byte[] array12 = sHA.ComputeHash(array8);
						fileMode = (FileMode)0;
						array3 = array8;
						array8 = array12;
					}
					num3++;
					if (num3 == 48)
					{
						break;
					}
					continue;
				}
				NullReferenceException ex6 = new NullReferenceException();
				array9 = array10;
			}
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_1659;
			IL_1659:
			NullReferenceException ex8 = new NullReferenceException();
			array11 = array9;
			goto IL_166f;
			IL_166f:
			NullReferenceException ex9 = new NullReferenceException();
			obj23 = obj24;
			obj25 = obj26;
			obj27 = 0;
			ex10 = null;
			obj28 = (object)(&memoryStream);
			obj6 = 0;
			ex = null;
			obj7 = (object)(&obj8);
			fileStream3 = fileStream2;
			obj29 = 0;
			ex2 = null;
			fileShare = fileShare2;
			fileAccess = fileAccess2;
			num4 = (ulong)(long)fileStream;
			num5 = num;
			memoryStream4 = memoryStream2;
			goto IL_16f7;
		}
		bool flag23 = memoryStream2 == null;
		object obj30 = obj24;
		object obj31 = obj26;
		obj16 = 0;
		ex3 = null;
		obj17 = (object)(&memoryStream);
		memoryStream = memoryStream2;
		obj18 = 0;
		ex4 = null;
		obj7 = (object)(&obj8);
		FileStream fileStream4 = fileStream2;
		object obj32 = 0;
		ex5 = null;
		array4 = array;
		num13 = num3;
		num14 = (ulong)(long)fileStream;
		MemoryStream memoryStream5 = memoryStream2;
		if (flag23)
		{
			goto IL_18e2;
		}
		nint num30 = (nint)memoryStream2;
		// not recovered: Unmanaged memory load: [v1762 @ X8_v78 (Il2CppClass<System.IO.MemoryStream>)+3E0]
		obj19 = 0;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj33 = 0;
		// not recovered: Indirect call: [v1762 @ X8_v78 (Il2CppClass<System.IO.MemoryStream>)+3E0] (should have been resolved before IL gen)
		bool flag24 = sHA == null;
		obj30 = obj24;
		obj31 = obj26;
		obj16 = 0;
		ex3 = null;
		obj17 = (object)(&memoryStream);
		memoryStream = memoryStream2;
		obj18 = 0;
		ex4 = null;
		obj7 = (object)(&obj8);
		fileStream4 = fileStream2;
		obj32 = 0;
		ex5 = null;
		byte[] array13 = default;
		array3 = array13;
		array4 = array;
		num13 = num3;
		num14 = (ulong)(long)fileStream;
		memoryStream5 = memoryStream2;
		if (flag24)
		{
			goto IL_18f0;
		}
		byte[] array14 = sHA.ComputeHash(array13);
		object obj34 = (object)(&memoryStream);
		object obj35 = obj34;
		bool flag25 = obj34 == null;
		fileMode = (FileMode)0;
		num2 = (long)array13;
		if (flag25)
		{
			goto IL_1c0d;
		}
		object obj36 = obj35;
		// not recovered: Unmanaged memory load: [v1866 @ X8_v82+126]
		obj19 = 0;
		// not recovered: Unmanaged memory load: [v1866 @ X8_v82+126]
		if ((nint)0 == 0)
		{
			goto IL_119f;
		}
		// not recovered: Unmanaged memory load: [v1866 @ X8_v82+90]
		object obj37 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v1920 @ X10_v47-8]
			obj24 = 0;
			// not recovered: Unmanaged memory load: [v1920 @ X10_v47-8]
			if (0 == (nint)obj33)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v1866 @ X8_v82+126]
			obj19 = -1;
			obj26 = obj37 + 16;
			bool flag26 = (nint)obj19 != 1;
			obj37 = obj26;
			if (flag26)
			{
				continue;
			}
			goto IL_119f;
		}
		obj19 = obj37;
		object obj38 = obj36 + obj37;
		object obj39 = obj38 + 304;
		obj26 = obj37;
		fileMode = (FileMode)0;
		goto IL_1cb8;
		IL_1e16:
		// not recovered: Unmanaged memory load: [v1574 @ X0_v84+8]
		array11 = (byte[])0;
		// not recovered: Indirect call: [v1574 @ X0_v84] (should have been resolved before IL gen)
		goto IL_1dba;
		IL_1dba:
		bool flag27 = ex2 == null;
		object obj40 = !flag27;
		if (obj40 != null)
		{
			goto IL_16f7;
		}
		bool flag28 = obj29 == null;
		object obj41 = !flag28;
		OutOfMemoryException ex11 = ex2;
		byte[] result;
		if (obj41 == null)
		{
			return result;
		}
		goto IL_1705;
		IL_1887:
		NullReferenceException ex12 = new NullReferenceException();
		goto IL_1895;
		IL_1879:
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_1887;
		IL_15b8:
		// not recovered: Method not found @186D9C8
		fileMode2 = (FileMode)0;
		goto IL_1e16;
		IL_119f:
		// not recovered: Method not found @186D9C8
		fileMode = (FileMode)0;
		goto IL_1cb8;
		IL_1cb8:
		// not recovered: Unmanaged memory load: [v1944 @ X0_v162+8]
		num2 = 0L;
		// not recovered: Indirect call: [v1944 @ X0_v162] (should have been resolved before IL gen)
		goto IL_1c0d;
		IL_1c0d:
		obj16 = 0;
		ex3 = null;
		obj17 = (object)(&memoryStream);
		memoryStream = memoryStream2;
		obj10 = obj19;
		obj18 = 0;
		ex4 = null;
		obj7 = (object)(&obj8);
		obj9 = 0;
		ex5 = null;
		array3 = (byte[])num2;
		array4 = array;
		num13 = num3;
		num14 = (ulong)(long)fileStream;
		memoryStream3 = memoryStream2;
		goto IL_1895;
		IL_1895:
		OutOfMemoryException ex14 = new OutOfMemoryException();
		obj30 = obj24;
		obj31 = obj26;
		obj19 = obj10;
		fileStream4 = fileStream2;
		obj32 = obj9;
		memoryStream5 = memoryStream3;
		// not recovered: Method not found @186C100
		goto IL_18e2;
		IL_18e2:
		NullReferenceException ex15 = new NullReferenceException();
		goto IL_18f0;
		IL_18f0:
		NullReferenceException ex16 = new NullReferenceException();
		obj24 = obj30;
		obj26 = obj31;
		obj27 = obj16;
		ex10 = ex3;
		obj28 = obj17;
		obj10 = obj19;
		obj6 = obj18;
		ex = ex4;
		fileStream2 = fileStream4;
		obj9 = obj32;
		ex2 = ex5;
		fileShare = fileShare2;
		fileAccess = fileAccess2;
		fileMode2 = fileMode;
		num2 = (long)array3;
		array = array4;
		num3 = num13;
		num4 = num14;
		num5 = num;
		num6 = (long)memoryStream5;
		goto IL_199e;
		IL_199e:
		NullReferenceException ex17 = new NullReferenceException();
		goto IL_19ac;
		IL_19ac:
		NullReferenceException ex18 = new NullReferenceException();
		goto IL_19ba;
		IL_19ba:
		NullReferenceException ex19 = new NullReferenceException();
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj6 = 1;
		}
		else
		{
			if (num2 != 1)
			{
				// not recovered: Method not found @15D4AE8
				if (num2 == 2)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					// not recovered: Unmanaged memory load: [3CD4D08]
					obj33 = 0;
					obj23 = obj24;
					obj25 = obj26;
					obj19 = obj10;
					fileStream3 = fileStream2;
					obj29 = 1;
					array11 = (byte[])num2;
					result = null;
					memoryStream4 = (MemoryStream)num6;
				}
				else
				{
					if (num2 != 1)
					{
						// not recovered: Method not found @15D4AE8
						// not recovered: Method not found @1924FDC
						// not recovered: Method not found @15D4904
						byte[] result2 = default;
						return result2;
					}
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					// not recovered: Unmanaged memory load: [3CD4D08]
					obj33 = 0;
					obj23 = obj24;
					obj25 = obj26;
					obj19 = obj10;
					fileStream3 = fileStream2;
					obj29 = obj9;
					object obj42 = default;
					ex2 = (OutOfMemoryException)obj42;
					array11 = (byte[])num2;
					result = null;
					memoryStream4 = (MemoryStream)num6;
				}
				goto IL_14e7;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj43 = default;
			ex = (NullReferenceException)obj43;
		}
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj33 = 0;
		byte[] array15 = null;
		memoryStream3 = (MemoryStream)num6;
		object obj44 = obj7;
		bool flag29 = obj7 == null;
		array3 = (byte[])num2;
		if (flag29)
		{
			goto IL_1cd7;
		}
		object obj45 = obj44;
		// not recovered: Unmanaged memory load: [v1010 @ X8_v49+126]
		obj10 = 0;
		// not recovered: Unmanaged memory load: [v1010 @ X8_v49+126]
		if ((nint)0 == 0)
		{
			goto IL_13c7;
		}
		// not recovered: Unmanaged memory load: [v1010 @ X8_v49+90]
		object obj46 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v1204 @ X10_v40-8]
			obj24 = 0;
			// not recovered: Unmanaged memory load: [v1204 @ X10_v40-8]
			if (0 == (nint)obj33)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v1010 @ X8_v49+126]
			obj10 = -1;
			obj26 = obj46 + 16;
			bool flag30 = (nint)obj10 != 1;
			obj46 = obj26;
			if (flag30)
			{
				continue;
			}
			goto IL_13c7;
		}
		obj10 = obj46;
		object obj47 = obj45 + obj46;
		object obj48 = obj47 + 304;
		obj26 = obj46;
		goto IL_1d9b;
		IL_1cd7:
		bool flag31 = ex == null;
		object obj49 = !flag31;
		obj16 = obj27;
		ex3 = ex10;
		obj17 = obj28;
		obj18 = obj6;
		ex4 = ex;
		ex5 = ex2;
		fileShare2 = fileShare;
		fileAccess2 = fileAccess;
		fileMode = fileMode2;
		array4 = array;
		num13 = num3;
		num14 = num4;
		num = num5;
		if (obj49 != null)
		{
			goto IL_17fa;
		}
		bool flag32 = obj6 == null;
		object obj50 = !flag32;
		obj23 = obj24;
		obj25 = obj26;
		obj19 = obj10;
		fileStream3 = fileStream2;
		obj29 = obj9;
		array11 = array3;
		result = array15;
		memoryStream4 = memoryStream3;
		obj16 = obj27;
		ex3 = ex10;
		obj17 = obj28;
		obj18 = obj6;
		ex4 = ex;
		ex5 = ex2;
		fileShare2 = fileShare;
		fileAccess2 = fileAccess;
		fileMode = fileMode2;
		NullReferenceException ex20 = ex;
		array4 = array;
		num13 = num3;
		num14 = num4;
		num = num5;
		if (obj50 == null)
		{
			goto IL_14e7;
		}
		goto IL_1816;
		IL_14e7:
		object obj52 = default;
		object obj51 = (object)(&obj52);
		object obj53 = obj51;
		if (obj51 == null)
		{
			goto IL_1dba;
		}
		object obj54 = obj53;
		// not recovered: Unmanaged memory load: [v1224 @ X8_v41+126]
		obj19 = 0;
		// not recovered: Unmanaged memory load: [v1224 @ X8_v41+126]
		if ((nint)0 == 0)
		{
			goto IL_15b8;
		}
		// not recovered: Unmanaged memory load: [v1224 @ X8_v41+90]
		object obj55 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v1505 @ X10_v32-8]
			obj23 = 0;
			// not recovered: Unmanaged memory load: [v1505 @ X10_v32-8]
			if (0 == (nint)obj33)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v1224 @ X8_v41+126]
			obj19 = -1;
			obj25 = obj55 + 16;
			bool flag33 = (nint)obj19 != 1;
			obj55 = obj25;
			if (flag33)
			{
				continue;
			}
			goto IL_15b8;
		}
		obj19 = obj55;
		object obj56 = obj54 + obj55;
		object obj57 = obj56 + 304;
		obj25 = obj55;
		goto IL_1e16;
		IL_1705:
		// not recovered: Method not found @186C100
		obj24 = obj23;
		obj26 = obj25;
		obj16 = obj27;
		ex3 = ex10;
		obj17 = obj28;
		obj10 = obj19;
		obj18 = obj6;
		ex4 = ex;
		fileStream2 = fileStream3;
		obj9 = obj29;
		ex5 = ex2;
		fileShare2 = fileShare;
		fileAccess2 = fileAccess;
		fileMode = fileMode2;
		array3 = array11;
		array4 = array;
		num13 = num3;
		num14 = num4;
		num = num5;
		memoryStream3 = memoryStream4;
		goto IL_17b4;
		IL_17c2:
		NullReferenceException ex21 = new NullReferenceException();
		goto IL_17d0;
		IL_17b4:
		NullReferenceException ex22 = new NullReferenceException();
		goto IL_17c2;
		IL_17d0:
		NullReferenceException ex23 = new NullReferenceException();
		goto IL_17de;
		IL_16f7:
		ex11 = new OutOfMemoryException();
		goto IL_1705;
		IL_186b:
		NullReferenceException ex24 = new NullReferenceException();
		goto IL_1879;
		IL_185d:
		NullReferenceException ex25 = new NullReferenceException();
		goto IL_186b;
		IL_1816:
		// not recovered: Method not found @186C100
		goto IL_1825;
		IL_1808:
		ex20 = new NullReferenceException();
		goto IL_1816;
		IL_17fa:
		OutOfMemoryException ex26 = new OutOfMemoryException();
		goto IL_1808;
		IL_184f:
		NullReferenceException ex27 = new NullReferenceException();
		goto IL_185d;
		IL_1841:
		NullReferenceException ex28 = new NullReferenceException();
		goto IL_184f;
		IL_17ec:
		NullReferenceException ex29 = new NullReferenceException();
		goto IL_17fa;
		IL_1833:
		NullReferenceException ex30 = new NullReferenceException();
		goto IL_1841;
		IL_1825:
		NullReferenceException ex31 = new NullReferenceException();
		goto IL_1833;
		IL_1d9b:
		// not recovered: Unmanaged memory load: [v1309 @ X0_v93+8]
		array3 = (byte[])0;
		// not recovered: Indirect call: [v1309 @ X0_v93] (should have been resolved before IL gen)
		goto IL_1cd7;
		IL_13c7:
		// not recovered: Method not found @186D9C8
		fileMode2 = (FileMode)0;
		goto IL_1d9b;
		IL_17de:
		NullReferenceException ex32 = new NullReferenceException();
		goto IL_17ec;
	}

	[Token(Token = "0x600024D")]
	[Address(RVA = "0x1A5406C", Offset = "0x1A5006C", Length = "0xB0")]
	private static void _0024aSAqRA(Stream _1, byte[] _2)
	{
		object obj = _2.Length;
		object obj2;
		if (_2.Length >= 1)
		{
			obj2 = 0;
			object obj4 = default;
			do
			{
				nint num = (nint)_1;
				object obj3 = obj - obj2;
				// not recovered: Indirect call: [v120 @ X9_v8 (Il2CppClass<System.IO.Stream>)+350] (should have been resolved before IL gen)
				if ((nint)obj4 > 0)
				{
					obj = _2.Length;
					obj2 = obj4 + obj2;
					continue;
				}
				obj = _2.Length;
				break;
			}
			while ((nint)obj2 < _2.Length);
		}
		else
		{
			obj2 = 0;
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
		{
			return;
		}
		object obj5 = _2 + 32;
		object obj6 = obj2;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
			object obj7 = !flag;
			object obj8 = obj - obj6;
			bool flag2 = obj8 == null;
			object obj9 = ~obj7;
			object obj10 = obj9 | flag2;
			if (obj10 != null)
			{
				break;
			}
			_ = 0;
			obj6++;
			obj = _2.Length;
			if ((nint)obj6 >= _2.Length)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x600024E")]
	[Address(RVA = "0x1A5411C", Offset = "0x1A5011C", Length = "0x2A8")]
	public unsafe static void _0024VKUPwO(string _1, int _2, Vector3 _3, Vector3 _4, float _5)
	{
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj = 0;
		_0024MmuTVa obj2 = _0024QCdQyw(_1);
		bool flag = obj2 == null;
		float num2 = default;
		float num = num2;
		object obj4 = default;
		object obj3 = obj4;
		Vector3 vector = _4;
		object obj9 = default;
		object obj10 = default;
		Queue<Vector3>.Enumerator enumerator3 = default;
		object obj11;
		bool flag9;
		NullReferenceException ex;
		int num3 = default;
		if (!flag)
		{
			obj2._0024ViynPM = num3;
			Camera main = Camera.main;
			if (!main)
			{
				return;
			}
			bool flag2 = (object)main == null;
			num = num2;
			obj3 = obj4;
			vector = _4;
			num3 = 0;
			if (!flag2)
			{
				Transform transform = main.transform;
				bool flag3 = (object)transform == null;
				num = num2;
				obj3 = obj4;
				vector = _4;
				num3 = 0;
				if (!flag3)
				{
					Vector3 position = transform.position;
					bool flag4 = _0024nqusLY((Vector3)0, _3, _4, num2);
					object obj5 = obj;
					// not recovered: Unmanaged memory load: [v380 @ X8_v13+98]
					object obj6 = 0;
					// not recovered: Unmanaged memory load: [v129 @ X8_v14+A0]
					bool flag5 = (nint)0 == 0;
					float num4 = default;
					num = num4;
					object obj7 = default;
					obj3 = obj7;
					vector = _3;
					num3 = 0;
					if (!flag5)
					{
						// not recovered: Unmanaged memory load: [v129 @ X8_v14+A0]
						Queue<Vector3>.Enumerator enumerator = ((Queue<Vector3>)0).GetEnumerator();
						num = num4;
						obj3 = obj7;
						vector = _3;
						bool flag6 = flag4;
						Queue<Vector3>.Enumerator enumerator2 = default;
						while (enumerator2.MoveNext())
						{
							Vector3 current = enumerator2.Current;
							bool flag7 = !flag6;
							object obj8 = !flag7;
							flag6 = true;
							if (obj8 == null)
							{
								bool flag8 = _0024nqusLY((Vector3)0, _3, _4, num2);
								num = num4;
								obj3 = obj7;
								vector = _3;
								flag6 = flag8;
							}
						}
						enumerator2.Dispose();
						obj9 = 0;
						obj10 = 0;
						enumerator3 = (Queue<Vector3>.Enumerator)(&enumerator2);
						num3 = 0;
						ex = (NullReferenceException)(&enumerator2);
						obj11 = 7;
						flag9 = flag6;
						goto IL_04b7;
					}
				}
			}
		}
		ex = new NullReferenceException();
		goto IL_0337;
		IL_0494:
		// not recovered: Method not found @15D5144
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_04b7:
		bool flag10 = obj9 == null;
		object obj12 = !flag10;
		if (obj12 == null)
		{
			if ((nint)obj11 != 7)
			{
				bool flag11 = obj11 == null;
				object obj13 = !flag11;
				if (obj13 != null)
				{
					return;
				}
			}
			if (flag9)
			{
				float time = Time.time;
			}
			return;
		}
		goto IL_0337;
		IL_0337:
		// not recovered: Method not found @186C100
		object obj14;
		OutOfMemoryException ex2;
		if (num3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj9 = 1;
			obj14 = obj10;
		}
		else
		{
			bool flag12 = num3 != 1;
			OutOfMemoryException ex3 = default;
			ex2 = ex3;
			if (flag12)
			{
				goto IL_0494;
			}
			// not recovered: Method not found @3AE3D70
			object obj15 = default;
			obj14 = obj15;
			// not recovered: Method not found @3AE3D80
			obj10 = obj15;
		}
		((Queue<Vector3>.Enumerator*)enumerator3)->Dispose();
		bool flag13 = obj14 == null;
		object obj16 = !flag13;
		if (obj16 == null)
		{
			num3 = 0;
			ex = (NullReferenceException)enumerator3;
			obj11 = 0;
			flag9 = false;
			goto IL_04b7;
		}
		OutOfMemoryException ex4 = new OutOfMemoryException();
		num3 = 0;
		ex2 = ex4;
		goto IL_0494;
	}

	[Token(Token = "0x600024F")]
	[Address(RVA = "0x1A543C4", Offset = "0x1A503C4", Length = "0x140")]
	private static bool _0024nqusLY(Vector3 _1, Vector3 _2, Vector3 _3, float _4)
	{
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v30 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v31 @ X8_v4+24]
		double num = 0.0 * 0.25;
		// not recovered: Unmanaged memory load: [v31 @ X8_v4+28]
		double num2 = 0.0 * 0.25;
		// not recovered: Unmanaged memory load: [v31 @ X8_v4+2C]
		double num3 = 0.0 * 0.25;
		double num4 = (double)_1 + num;
		object obj4 = default;
		double num5 = (double)obj4 + num2;
		object obj5 = default;
		double num6 = (double)obj5 + num3;
		double num7 = num4 - (double)_2;
		object obj6 = default;
		double num8 = num5 - (double)obj6;
		object obj7 = default;
		double num9 = num6 - (double)obj7;
		double num10 = (double)_3 * num7;
		object obj8 = default;
		double num11 = (double)obj8 * num8;
		float num12 = _4 * (float)num9;
		double num13 = num10 + num11;
		float num14 = num12 + (float)num13;
		object obj9 = default;
		double num15 = (double)obj9 + 6.0;
		float num16 = num14 - -3f;
		bool flag = num16 < 0f;
		bool flag2 = num16 == 0f;
		object obj10 = (double)num14 ^ -3.0;
		object obj11 = num14 ^ num16;
		object obj12 = obj10 & obj11;
		bool flag3 = (nint)obj12 < 0;
		bool flag4 = flag == flag3;
		object obj13 = !flag2;
		object obj14 = flag4 & obj13;
		object obj15 = ~obj14;
		bool flag5;
		if (obj15 == null)
		{
			float num17 = num14 - (float)num15;
			flag5 = num17 < 0f;
		}
		else
		{
			flag5 = false;
		}
		if (!flag5)
		{
			return false;
		}
		float num18 = (float)_3 * num14;
		float num19 = (float)obj8 * num14;
		float num20 = _4 * num14;
		double num21 = num7 - (double)num18;
		double num22 = num8 - (double)num19;
		double num23 = num9 - (double)num20;
		double num24 = num21 * num21;
		double num25 = num22 * num22;
		double num26 = num23 * num23;
		double num27 = num24 + num25;
		double num28 = num26 + num27;
		float num29 = ((!(num14 < 0f)) ? num14 : 0f);
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		float num30 = num29;
		// not recovered: Unmanaged memory load: [A1DBBC]
		float num31 = num30 * 0f;
		float num32 = num31;
		// not recovered: Unmanaged memory load: [A1D9A4]
		float num33 = num32 + 0f;
		double num34 = num28 - (double)num33;
		return num34 < 0.0;
	}

	[Token(Token = "0x6000250")]
	[Address(RVA = "0x1A54504", Offset = "0x1A50504", Length = "0x34")]
	private static bool _0024xqmYwJ(_0024MmuTVa _1)
	{
		float time = Time.time;
		if (_1 != null)
		{
			float num = time - _1._0024GZxftN;
			float num2 = num - 1.5f;
			return num2 < 0f;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000251")]
	[Address(RVA = "0x1A54538", Offset = "0x1A50538", Length = "0x2E0")]
	public static bool _0024pzvkLN(string _1, byte[] _2, int _3)
	{
		if (_3 < 1)
		{
			goto IL_06bd;
		}
		string _4 = default;
		_0024MmuTVa obj = _0024QCdQyw(_4);
		float time = Time.time;
		string _5;
		int _6;
		_0024MmuTVa _7;
		bool result;
		if (_2 != null)
		{
			if (_2.Length == 0)
			{
				goto IL_06d9;
			}
			if (obj != null)
			{
				float num = time - obj._0024lHOhuS;
				if ((double)num > 1.0)
				{
					obj._0024lHOhuS = time;
					obj._0024hnCNAB = 1;
				}
				else
				{
					int num2 = ++obj._0024hnCNAB;
					if (num2 >= 701)
					{
						if (num2 == 701)
						{
							bool flag = _0024xqmYwJ(obj);
							bool flag2 = !flag;
							object obj2 = !flag2;
							if (obj2 == null)
							{
								_5 = null;
								_6 = 3;
								_7 = obj;
								goto IL_0709;
							}
						}
						goto IL_06bd;
					}
				}
				bool flag3 = _3 < 3;
				object obj3 = !flag3;
				object obj4 = ~obj3;
				if (obj4 == null)
				{
				}
				if (_2[0] <= 16)
				{
					if (_2[0] != 11)
					{
						bool flag4 = _2[0] != 12;
						result = true;
						if (!flag4)
						{
							float num3 = time - obj._0024blBopk;
							// not recovered: Unmanaged memory load: [A1D994]
							if (num3 < 0f)
							{
								goto IL_06bd;
							}
							obj._0024blBopk = time;
							obj._0024RVtRlD = 0f;
							obj._0024qLkSfO = -1f;
							result = true;
						}
					}
					else
					{
						float num4 = time - obj._0024blBopk;
						if ((double)num4 > 5.0 || !(obj._0024WacPPb < obj._0024blBopk))
						{
							goto IL_06bd;
						}
						obj._0024WacPPb = time;
						result = true;
					}
				}
				else
				{
					if (_2[0] != 25)
					{
						bool flag5 = _2[0] != 17;
						result = true;
						if (flag5)
						{
							goto IL_0704;
						}
					}
					float num5 = time - obj._0024fsTMOS;
					if ((double)num5 > 5.0)
					{
						obj._0024fsTMOS = time;
						obj._0024WPgqUP = 1;
						result = true;
					}
					else
					{
						int num6 = ++obj._0024WPgqUP;
						bool flag6 = num6 < 13;
						result = true;
						if (!flag6)
						{
							if (num6 != 13)
							{
								goto IL_06bd;
							}
							string text = _0024heeIMv._0024GSIWlx(83);
							_5 = text;
							_6 = 3;
							_7 = obj;
							goto IL_0709;
						}
					}
				}
				goto IL_0704;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_06d9;
		IL_06d9:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
		IL_0704:
		return result;
		IL_0709:
		_0024FhlyUt(_4, _7, _6, _5);
		goto IL_06bd;
		IL_06bd:
		result = false;
		goto IL_0704;
	}

	[Token(Token = "0x6000252")]
	[Address(RVA = "0x1A54B0C", Offset = "0x1A50B0C", Length = "0x238")]
	public static void _0024lBmirJ(string _1, float _2)
	{
		if (_1 == null)
		{
			return;
		}
		bool flag = _0024KTqrBt(_1);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v229 @ X0_v11+98]
		object obj4 = 0;
		_0024MmuTVa obj5 = _0024QCdQyw(_1);
		float time = Time.time;
		float num3;
		if ((bool)(UnityEngine.Object)obj4)
		{
			float num = ((PlayerNetwork)obj4)._0024sSclBt(_1);
			// not recovered: Unmanaged memory load: [A1D90C]
			if (!(num > 0f))
			{
				float num2 = time - obj5._0024tfbrBs;
				if (!((double)num2 > 4.0))
				{
					bool flag3 = obj5._0024qLkSfO < 0f;
					// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
					num3 = (obj5._0024RVtRlD = 1.1204035E+09f + obj5._0024RVtRlD);
					obj5._0024tfbrBs = time;
					if (!flag3)
					{
						float num4 = time - obj5._0024qLkSfO;
						if (!((double)num4 < 2.5) && ++obj5._0024xxCeAt >= 6)
						{
							obj5._0024RVtRlD = 0f;
							obj5._0024qLkSfO = -1f;
							string _3 = _0024heeIMv._0024GSIWlx(84);
							_0024FhlyUt(_1, obj5, 3, _3);
						}
						return;
					}
					goto IL_0295;
				}
			}
		}
		obj5._0024qLkSfO = -1f;
		// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
		obj5._0024RVtRlD = 100f;
		obj5._0024tfbrBs = time;
		num3 = 1.1204035E+09f;
		goto IL_0295;
		IL_0295:
		if (!(num3 < 1.1345592E+09f))
		{
			obj5._0024qLkSfO = time;
			obj5._0024xxCeAt = 0;
		}
	}

	[Token(Token = "0x6000253")]
	[Address(RVA = "0x1A54D44", Offset = "0x1A50D44", Length = "0xB8")]
	public static bool _0024UqTaeL(string _1, Vector3 _2)
	{
		_0024MmuTVa obj = _0024QCdQyw(_1);
		bool flag = _0024GeBMpQ(_1, _2, 25f);
		if (flag)
		{
			if (obj == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			object obj2 = obj._0024uYiaAI + 1;
			int num = (((nint)obj2 < 4) ? (obj._0024uYiaAI + 1) : 4);
			obj._0024uYiaAI = num;
		}
		return flag;
	}

	[Token(Token = "0x6000254")]
	[Address(RVA = "0x1A54FCC", Offset = "0x1A50FCC", Length = "0x78")]
	public static bool _0024Idfrvv(string _1)
	{
		_0024MmuTVa obj = _0024QCdQyw(_1);
		if (obj != null)
		{
			int num = obj._0024uYiaAI - 1;
			if (obj._0024uYiaAI >= 1)
			{
				obj._0024uYiaAI = num;
			}
			bool flag = obj._0024uYiaAI < 0;
			bool flag2 = obj._0024uYiaAI == 0;
			int num2 = obj._0024uYiaAI ^ obj._0024uYiaAI;
			int num3 = obj._0024uYiaAI & num2;
			bool flag3 = num3 < 0;
			bool flag4 = flag == flag3;
			object obj2 = !flag2;
			return (byte)((flag4 & obj2) ? 1 : 0) != 0;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000255")]
	[Address(RVA = "0x1A54DFC", Offset = "0x1A50DFC", Length = "0x1D0")]
	public static bool _0024GeBMpQ(string _1, Vector3 _2, float _3)
	{
		object obj2 = default;
		object obj = _2 + obj2;
		object obj4 = default;
		object obj3 = obj4 + obj;
		object obj5 = obj3 >> 23;
		object obj6 = obj5 & 0xFF;
		bool flag = (nint)obj6 < 254;
		object obj7 = !flag;
		object obj8 = obj6 - 254;
		bool flag2 = obj8 == null;
		object obj9 = !flag2;
		object obj10 = obj7 & obj9;
		if (obj10 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj11 = 0;
			object obj12 = obj11;
			// not recovered: Unmanaged memory load: [v204 @ X0_v9+98]
			object obj13 = 0;
			if (!(UnityEngine.Object)obj13)
			{
				bool flag3 = (UnityEngine.Object)null;
				bool flag4 = !flag3;
				object obj14 = !flag4;
				if (obj14 == null)
				{
					goto IL_01ff;
				}
			}
			else
			{
				object obj15 = obj11;
				// not recovered: Unmanaged memory load: [v233 @ X0_v19+98]
				object obj16 = 0;
				if (obj16 != null)
				{
					RemotePlayer remotePlayer = ((PlayerNetwork)obj16)._0024AynqvE(_1);
					if (!remotePlayer)
					{
						goto IL_01ff;
					}
					if ((object)remotePlayer != null)
					{
						if (!remotePlayer.head || ~(remotePlayer._0024wvutya ? 1u : 0u) != 0)
						{
							goto IL_01ff;
						}
						if ((object)remotePlayer.head != null)
						{
							Vector3 position = remotePlayer.head.position;
							object obj17 = obj3 - _2;
							object obj18 = obj2 - obj2;
							object obj19 = obj4 - obj4;
							object obj20 = obj17 * obj17;
							object obj21 = obj18 * obj18;
							object obj22 = obj20 + obj21;
							object obj23 = obj19 * obj19;
							object obj24 = obj23 + obj22;
							float num = _3 * _3;
							float num2 = (float)obj24 - num;
							return num2 < 0f;
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_01ff;
		IL_01ff:
		return false;
	}

	[Token(Token = "0x6000256")]
	[Address(RVA = "0x1A55044", Offset = "0x1A51044", Length = "0xAC")]
	private static bool _0024OGOLgX(Vector3 _1, Vector3 _2)
	{
		bool flag = Physics.Linecast(_1, _2, 1, QueryTriggerInteraction.Ignore);
		object obj = !flag;
		return (byte)(1 & obj) != 0;
	}

	[Token(Token = "0x6000257")]
	[Address(RVA = "0x1A550F0", Offset = "0x1A510F0", Length = "0x2A0")]
	private static bool _0024ZrFgnT(RemotePlayer _1, Vector3 _2)
	{
		// not recovered: Unmanaged memory load: [3CD4D18]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v72 @ X8_v5+98]
		object obj4 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		bool flag = (object)_1 == null;
		Vector3 vector = _2;
		Transform transform = (Transform)3;
		NullReferenceException ex = default;
		if (!flag)
		{
			object obj5 = default;
			bool flag2 = obj5 == null;
			vector = _2;
			transform = (Transform)3;
			if (!flag2)
			{
				bool flag3 = (object)_1.head == null;
				Transform transform2 = (Transform)3;
				if (!flag3)
				{
					object obj6 = obj5;
					// not recovered: Unmanaged memory load: [v243 @ X8_v29+40]
					transform2 = (Transform)0;
					// not recovered: Method not found @1833984
					bool flag4 = ex == null;
					vector = _2;
					// not recovered: Unmanaged memory load: [v243 @ X8_v29+40]
					transform = (Transform)0;
					if (flag4)
					{
						goto IL_05b0;
					}
				}
				// not recovered: Unmanaged memory load: [v77 @ X0_v3+18]
				bool flag5 = (nint)0 == 0;
				vector = _2;
				if (!flag5)
				{
					object obj7 = obj5 + 32;
					obj7 = _1.head;
					// not recovered: Method not found @1833880
					bool flag6 = (object)_1.leftHand == null;
					transform2 = _1.head;
					if (!flag6)
					{
						object obj8 = obj5;
						// not recovered: Unmanaged memory load: [v244 @ X8_v28+40]
						transform2 = (Transform)0;
						// not recovered: Method not found @1833984
						bool flag7 = ex == null;
						vector = _2;
						// not recovered: Unmanaged memory load: [v244 @ X8_v28+40]
						transform = (Transform)0;
						if (flag7)
						{
							goto IL_05b0;
						}
					}
					// not recovered: Unmanaged memory load: [v77 @ X0_v3+18]
					object obj9 = 0 & 0xFFFFFFFEL;
					bool flag8 = obj9 == null;
					vector = _2;
					if (!flag8)
					{
						object obj10 = obj5 + 40;
						obj10 = _1.leftHand;
						// not recovered: Method not found @1833880
						bool flag9 = (object)_1.rightHand == null;
						transform2 = _1.leftHand;
						if (!flag9)
						{
							object obj11 = obj5;
							// not recovered: Unmanaged memory load: [v245 @ X8_v27+40]
							transform2 = (Transform)0;
							// not recovered: Method not found @1833984
							bool flag10 = ex == null;
							vector = _2;
							// not recovered: Unmanaged memory load: [v245 @ X8_v27+40]
							transform = (Transform)0;
							if (flag10)
							{
								goto IL_05b0;
							}
						}
						// not recovered: Unmanaged memory load: [v77 @ X0_v3+18]
						bool flag11 = (nint)0 < (nint)2;
						object obj12 = !flag11;
						// not recovered: Unmanaged memory load: [v77 @ X0_v3+18]
						object obj13 = -2;
						bool flag12 = obj13 == null;
						object obj14 = ~obj12;
						object obj15 = obj14 | flag12;
						vector = _2;
						if (obj15 == null)
						{
							object obj16 = obj5 + 48;
							obj16 = _1.rightHand;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v378 @ X21_v8-18]
							if ((nint)0 < (nint)1)
							{
								goto IL_0570;
							}
							// not recovered: Unmanaged memory load: [v378 @ X21_v8-18]
							object obj17 = 0 & 0xFFFFFFFFL;
							object obj18 = obj5 + 32;
							// not recovered: Unmanaged memory load: [v73 @ X8_v6+24]
							nint num = 0;
							// not recovered: Unmanaged memory load: [A1DC98]
							object obj19 = num * 0;
							// not recovered: Unmanaged memory load: [v73 @ X8_v6+28]
							nint num2 = 0;
							// not recovered: Unmanaged memory load: [A1DC98]
							object obj20 = num2 * 0;
							// not recovered: Unmanaged memory load: [v73 @ X8_v6+2C]
							nint num3 = 0;
							// not recovered: Unmanaged memory load: [A1DC98]
							vector = (Vector3)(num3 * 0);
							Vector3 _3 = _2 + obj19;
							object obj22 = default;
							object obj21 = obj22 + obj20;
							object obj24 = default;
							object obj23 = obj24 + vector;
							object obj25 = 0;
							object obj26 = 0;
							transform2 = _1.rightHand;
							object obj27 = 0;
							while (true)
							{
								bool flag13 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj27) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17);
								object obj28 = !flag13;
								obj24 = obj20;
								if (obj28 != null)
								{
									break;
								}
								bool flag14 = obj25 == null;
								object obj29 = !flag14;
								if (obj29 == null)
								{
									obj25 = 1;
								}
								// not recovered: Unmanaged memory load: [v121 @ X26_v7+v195 @ X21_v13*8]
								bool flag15 = (UnityEngine.Object)0;
								bool flag16 = !flag15;
								transform2 = null;
								if (flag16)
								{
									goto IL_052e;
								}
								// not recovered: Unmanaged memory load: [v121 @ X26_v7+v195 @ X21_v13*8]
								bool flag17 = (nint)0 == 0;
								obj24 = obj20;
								transform = null;
								if (!flag17)
								{
									// not recovered: Unmanaged memory load: [v121 @ X26_v7+v195 @ X21_v13*8]
									Vector3 position = ((Transform)0).position;
									bool flag18 = obj26 == null;
									object obj30 = !flag18;
									if (obj30 == null)
									{
										obj26 = 1;
									}
									bool flag19 = _0024OGOLgX(vector, _2);
									bool flag20 = !flag19;
									object obj31 = !flag20;
									if (obj31 == null)
									{
										// not recovered: Unmanaged memory load: [v121 @ X26_v7+v195 @ X21_v13*8]
										Vector3 position2 = ((Transform)0).position;
										bool flag21 = _0024OGOLgX(vector, _3);
										bool flag22 = !flag21;
										object obj32 = !flag22;
										transform2 = null;
										if (obj32 == null)
										{
											goto IL_052e;
										}
									}
									return true;
								}
								goto IL_05a2;
								IL_052e:
								// not recovered: Unmanaged memory load: [v77 @ X0_v3+18]
								obj17 = 0;
								obj27++;
								object obj33 = obj27;
								// not recovered: Unmanaged memory load: [v77 @ X0_v3+18]
								if ((nint)obj33 < 0)
								{
									continue;
								}
								goto IL_0570;
							}
						}
					}
				}
				IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
				transform = transform2;
			}
		}
		goto IL_05a2;
		IL_0570:
		return false;
		IL_05b0:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		return (byte)(int)ex3 != 0;
		IL_05a2:
		ex = new NullReferenceException();
		goto IL_05b0;
	}

	[Token(Token = "0x6000258")]
	[Address(RVA = "0x1A55390", Offset = "0x1A51390", Length = "0x328")]
	public unsafe static bool _0024zJNzpE(string _1, RemotePlayer _2, Vector3 _3)
	{
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj = 0;
		_0024MmuTVa obj2 = _0024QCdQyw(_1);
		bool flag = Vehicles._0024RDPaOs;
		bool flag2 = !flag;
		object obj3 = !flag2;
		if (obj3 != null)
		{
			goto IL_00a0;
		}
		RemotePlayer remotePlayer = default;
		bool flag3 = (object)remotePlayer == null;
		float num = 0f;
		object obj7;
		float num4;
		object obj8 = default;
		Queue<Vector3>.Enumerator enumerator3 = default;
		bool result;
		Queue<Vector3>.Enumerator enumerator2 = default;
		NullReferenceException ex;
		if (!flag3)
		{
			if (remotePlayer._0024WfroyN != 0)
			{
				goto IL_00a0;
			}
			num = Time.time;
			if (obj2 != null)
			{
				float num2 = num - obj2._0024dIAnCT;
				if (!((double)num2 < 2.0))
				{
					bool flag4 = _0024ZrFgnT(remotePlayer, _3);
					bool flag5 = !flag4;
					object obj4 = !flag5;
					if (obj4 == null)
					{
						object obj5 = obj;
						// not recovered: Unmanaged memory load: [v384 @ X8_v27+98]
						object obj6 = 0;
						// not recovered: Unmanaged memory load: [v124 @ X8_v28+A0]
						bool flag6 = (nint)0 == 0;
						num = (float)_3;
						if (!flag6)
						{
							// not recovered: Unmanaged memory load: [v124 @ X8_v28+A0]
							Queue<Vector3>.Enumerator enumerator = ((Queue<Vector3>)0).GetEnumerator();
							bool flag7;
							Vector3 vector = default;
							while (true)
							{
								flag7 = enumerator2.MoveNext();
								if (flag7)
								{
									Vector3 current = enumerator2.Current;
									if (_0024ZrFgnT(remotePlayer, vector))
									{
										obj7 = 6;
										break;
									}
									continue;
								}
								obj7 = 7;
								break;
							}
							float num3 = default;
							((Queue<Vector3>.Enumerator*)(&num3))->Dispose();
							num4 = 0f;
							obj8 = 0;
							remotePlayer = null;
							enumerator3 = (Queue<Vector3>.Enumerator)(&num3);
							num = (float)vector;
							ex = (NullReferenceException)(&num3);
							result = flag7;
							goto IL_0233;
						}
						goto IL_0464;
					}
				}
				goto IL_00c6;
			}
		}
		goto IL_0464;
		IL_0618:
		return result;
		IL_00c6:
		obj2._0024qFcyka = 0;
		result = true;
		goto IL_0618;
		IL_03d0:
		string _4 = _0024heeIMv._0024GSIWlx(0);
		_0024FhlyUt(_1, obj2, 3, _4);
		int num5 = obj2._0024qFcyka;
		goto IL_061d;
		IL_00a0:
		bool flag8 = obj2 == null;
		num = 0f;
		if (!flag8)
		{
			goto IL_00c6;
		}
		goto IL_0464;
		IL_0464:
		ex = new NullReferenceException();
		enumerator2 = (Queue<Vector3>.Enumerator)0;
		goto IL_047c;
		IL_047c:
		// not recovered: Method not found @186C100
		float num6 = default;
		OutOfMemoryException ex2;
		if ((nint)remotePlayer == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			num6 = 1f;
			obj7 = obj8;
		}
		else
		{
			bool flag9 = (nint)remotePlayer != 1;
			OutOfMemoryException ex3 = default;
			ex2 = ex3;
			if (flag9)
			{
				goto IL_063a;
			}
			// not recovered: Method not found @3AE3D70
			object obj9 = default;
			obj7 = obj9;
			// not recovered: Method not found @3AE3D80
			obj8 = obj9;
		}
		((Queue<Vector3>.Enumerator*)enumerator3)->Dispose();
		bool flag10 = obj7 == null;
		object obj10 = !flag10;
		if (obj10 == null)
		{
			num4 = num6;
			remotePlayer = null;
			ex = (NullReferenceException)enumerator3;
			result = false;
			goto IL_0233;
		}
		OutOfMemoryException ex4 = new OutOfMemoryException();
		remotePlayer = null;
		ex2 = ex4;
		goto IL_063a;
		IL_063a:
		// not recovered: Method not found @15D5144
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_0233:
		bool flag11 = num4 == 0f;
		object obj11 = !flag11;
		num6 = num4;
		if (obj11 != null)
		{
			goto IL_047c;
		}
		if ((nint)obj7 != 7)
		{
			bool flag12 = obj7 == null;
			object obj12 = !flag12;
			if (obj12 != null)
			{
				goto IL_0618;
			}
		}
		num5 = ++obj2._0024qFcyka;
		if (num5 == 8)
		{
			string _5 = _0024heeIMv._0024GSIWlx(0);
			_0024FhlyUt(_1, obj2, 3, _5);
			num5 = obj2._0024qFcyka;
			if (obj2._0024qFcyka >= 9 && (obj2._0024qFcyka & 7) == 0)
			{
				goto IL_03d0;
			}
		}
		else if (num5 >= 9)
		{
			int num7 = num5 & 7;
			bool flag13 = num7 == 0;
			object obj13 = !flag13;
			if (obj13 == null)
			{
				goto IL_03d0;
			}
		}
		goto IL_061d;
		IL_061d:
		if (num5 <= 4)
		{
			float time = Time.time;
			float num8 = time - obj2._0024tpvgvN;
			float num9 = num8 - 3f;
			bool flag14 = num9 < 0f;
			result = flag14;
		}
		else
		{
			result = false;
		}
		goto IL_0618;
	}

	[Token(Token = "0x6000259")]
	[Address(RVA = "0x1A556B8", Offset = "0x1A516B8", Length = "0x74")]
	private void OnApplicationPause(bool _1)
	{
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj = 0;
		float unscaledTime = Time.unscaledTime;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v45 @ X0_v4+98]
		object obj3 = 0;
		float num = unscaledTime + 10f;
	}

	[Token(Token = "0x600025A")]
	[Address(RVA = "0x1A54818", Offset = "0x1A50818", Length = "0x2F4")]
	private static void _0024FhlyUt(string _1, _0024MmuTVa _2, int _3, string _4 = null)
	{
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		if ((double)unscaledDeltaTime > 0.25)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj = 0;
		float unscaledTime = Time.unscaledTime;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v129 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v136 @ X8_v5+D8]
		if (unscaledTime < 0f)
		{
			return;
		}
		object obj4;
		if (_4 == null || _0024KTqrBt(_1))
		{
			string text = _4;
			int num = _3;
			string text2 = (string)(object)_2;
			obj4 = 1;
		}
		else
		{
			_0024wpUROy._0024NkypUc(_1, _4);
			string text = null;
			int num = 1;
			string text2 = _4;
			obj4 = 0;
		}
		float time = Time.time;
		float num2 = time - _2._0024zRtdKq;
		int num3;
		if (num2 > 1.1274813E+09f)
		{
			_2._0024EPwTJp = 0;
			num3 = 0;
		}
		else
		{
			num3 = _2._0024EPwTJp;
		}
		_2._0024zRtdKq = time;
		if (num3 <= 9)
		{
			object obj5 = num3 + _3;
			if ((nint)obj5 >= 10)
			{
				bool flag = _0024KTqrBt(_1);
				bool flag2 = !flag;
				object obj6 = !flag2;
				if (obj6 == null)
				{
					string text3 = _0024heeIMv._0024GSIWlx(86);
					if (obj4 != null)
					{
					}
					_0024wpUROy._0024NkypUc(_1, text3, 2);
					string text = null;
					int num = 2;
					string text2 = text3;
				}
			}
		}
		int num4 = (_2._0024EPwTJp += _3);
		bool flag3 = (byte)(~(_2._0024SdLlLJ ? 1u : 0u)) != 0;
		object obj7 = !flag3;
		if (obj7 != null || num4 < 6 || _0024KTqrBt(_1))
		{
			return;
		}
		_2._0024SdLlLJ = true;
		// not recovered: Method not found @1A18DE4
		UnityEngine.Object obj8 = default;
		object _5;
		if ((bool)obj8)
		{
			// not recovered: Method not found @1A18DE4
			PlayerNetwork playerNetwork = default;
			RemotePlayer remotePlayer = playerNetwork._0024AynqvE(_1);
			if ((bool)remotePlayer)
			{
				_5 = remotePlayer + 40;
				goto IL_037a;
			}
		}
		else
		{
			bool flag4 = (UnityEngine.Object)null;
			bool flag5 = !flag4;
			object obj9 = !flag5;
			if (obj9 != null)
			{
				throw new NullReferenceException();
			}
		}
		// not recovered: Unmanaged memory load: [3CD4A78]
		_5 = 0;
		goto IL_037a;
		IL_037a:
		_0024lPEDlQ._0024eJHNFm(_1, (string)_5, 3, _4: true);
	}

	[Token(Token = "0x600025B")]
	[Address(RVA = "0x1A5572C", Offset = "0x1A5172C", Length = "0x4A8")]
	public static bool _0024amYFSn(string _1, int _2, Vector3 _3, Vector3 _4, float _5)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		_0024MmuTVa obj2 = _0024QCdQyw(_1);
		float time = Time.time;
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [v114 @ X0_v11+98]
		object obj4 = 0;
		int _6;
		if (!(UnityEngine.Object)obj4)
		{
			bool flag = (UnityEngine.Object)null;
			bool flag2 = !flag;
			object obj5 = !flag2;
			if (obj5 == null)
			{
				goto IL_0217;
			}
		}
		else
		{
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v150 @ X0_v50+98]
			object obj7 = 0;
			if (obj7 != null)
			{
				RemotePlayer remotePlayer = ((PlayerNetwork)obj7)._0024AynqvE(_1);
				if ((bool)remotePlayer)
				{
					if ((object)remotePlayer == null)
					{
						goto IL_05de;
					}
					if ((bool)remotePlayer.head && ~(remotePlayer._0024wvutya ? 1u : 0u) == 0)
					{
						bool flag3 = remotePlayer._0024WfroyN == 0;
						object obj8 = !flag3;
						if (obj8 == null)
						{
							float time2 = Time.time;
							if (obj2 != null)
							{
								float num = time2 - obj2._0024dIAnCT;
								if (!((double)num > 3.0) || _0024GeBMpQ(_1, _3, 12f))
								{
									_0024VKUPwO(_1, _2, _3, _4, _5);
									goto IL_024d;
								}
								float num2 = time - obj2._0024jTZxIO;
								if ((double)num2 > 20.0)
								{
									obj2._0024WPzEMS = 0;
								}
								obj2._0024jTZxIO = time;
								bool flag4 = _0024xqmYwJ(obj2);
								bool flag5 = !flag4;
								object obj9 = !flag5;
								if (obj9 == null)
								{
									int num3 = obj2._0024WPzEMS + 1;
									object obj10 = num3 * 3435973837L;
									object obj11 = 429496728 + obj10;
									obj2._0024WPzEMS = num3;
									object obj12 = obj11 >> 1;
									object obj13 = obj11 << 31;
									object obj14 = obj12 | obj13;
									bool flag6 = (nint)obj14 < 429496728;
									object obj15 = !flag6;
									object obj16 = obj14 - 429496728;
									bool flag7 = obj16 == null;
									object obj17 = !flag7;
									object obj18 = obj15 & obj17;
									if (obj18 == null)
									{
										_6 = 0;
										goto IL_0840;
									}
								}
								goto IL_0480;
							}
							goto IL_05de;
						}
					}
				}
				goto IL_0217;
			}
		}
		goto IL_05de;
		IL_0840:
		string _7 = _0024heeIMv._0024GSIWlx(_6);
		_0024FhlyUt(_1, obj2, 3, _7);
		goto IL_0480;
		IL_0480:
		return false;
		IL_0217:
		_0024VKUPwO(_1, _2, _3, _4, _5);
		if (obj2 != null)
		{
			goto IL_024d;
		}
		goto IL_05de;
		IL_05de:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_024d:
		obj2._0024tpvgvN = time;
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj19 = 0;
		object obj20 = obj19;
		// not recovered: Unmanaged memory load: [v379 @ X8_v16+98]
		object obj21 = 0;
		bool flag8 = (UnityEngine.Object)obj21;
		bool flag9 = !flag8;
		UnityEngine.Object obj22 = null;
		if (!flag9)
		{
			object obj23 = obj19;
			// not recovered: Unmanaged memory load: [v415 @ X8_v29+98]
			object obj24 = 0;
			object obj25 = obj24;
			if (obj24 == null)
			{
				goto IL_05de;
			}
			int num4 = (int)(_2 & 0x80000000L);
			bool flag10 = num4 == 0;
			object obj26 = !flag10;
			obj22 = null;
			if (obj26 == null)
			{
				// not recovered: Unmanaged memory load: [v256 @ X8_v31+20]
				object obj27 = 0;
				// not recovered: Unmanaged memory load: [v256 @ X8_v31+20]
				bool flag11 = (nint)0 == 0;
				obj22 = null;
				if (!flag11)
				{
					// not recovered: Unmanaged memory load: [v403 @ X8_v32+18]
					if ((nint)0 > (nint)_2)
					{
						// not recovered: Unmanaged memory load: [v256 @ X8_v31+20]
						object obj28 = (nint)0 + (nint)_2;
						// not recovered: Unmanaged memory load: [v404 @ X8_v33+20]
						obj22 = (UnityEngine.Object)0;
					}
					else
					{
						obj22 = null;
					}
				}
			}
		}
		object obj29;
		if ((bool)obj22)
		{
			if ((object)obj22 == null)
			{
				goto IL_05de;
			}
			// not recovered: Unmanaged memory load: [v258 @ X22_v12 (UnityEngine.Object)+3C]
			obj29 = 0;
		}
		else
		{
			obj29 = 1147207680;
		}
		float num5 = time - obj2._0024csWoWS;
		object obj30 = obj29 / 1114636288;
		double num6 = (double)obj30 * 2.5;
		double num7 = num6 * 2.5;
		double num8 = num6 * (double)num5;
		double num9 = num7 + 6.0;
		double num10 = (double)obj2._0024RKJSJK + num8;
		if (num9 < num10)
		{
			num10 = num9;
		}
		obj2._0024RKJSJK = (float)num10;
		obj2._0024csWoWS = time;
		if (num10 < 1.0)
		{
			float num11 = time - obj2._0024OUHOBr;
			if ((double)num11 > 20.0)
			{
				obj2._0024IsABqP = 0;
			}
			obj2._0024OUHOBr = time;
			bool flag12 = _0024xqmYwJ(obj2);
			bool flag13 = !flag12;
			object obj31 = !flag13;
			if (obj31 == null)
			{
				int num12 = obj2._0024IsABqP + 1;
				object obj32 = num12 * 3264175145L;
				object obj33 = 85899345 + obj32;
				obj2._0024IsABqP = num12;
				bool flag14 = (nint)obj33 < 171798690;
				object obj34 = !flag14;
				object obj35 = obj33 - 171798690;
				bool flag15 = obj35 == null;
				object obj36 = !flag15;
				object obj37 = obj34 & obj36;
				if (obj37 == null)
				{
					_6 = 83;
					goto IL_0840;
				}
			}
			goto IL_0480;
		}
		double num13 = num10 + -1.0;
		obj2._0024RKJSJK = (float)num13;
		return true;
	}

	[Token(Token = "0x600025C")]
	[Address(RVA = "0x1A55BD4", Offset = "0x1A51BD4", Length = "0x434")]
	public static bool _0024TVQKYt(string _1, float _2, bool _3, float _4, bool _5)
	{
		_0024MmuTVa obj = _0024QCdQyw(_1);
		float num = Time.time;
		int _6;
		if (_2 > _4)
		{
			bool flag = !_3;
			object obj2 = !flag;
			if (obj2 == null)
			{
				_6 = 0;
				goto IL_07ad;
			}
		}
		float num2;
		UnityEngine.Object obj8;
		object obj24;
		if (obj != null)
		{
			num2 = num - obj._0024RzEwUY;
			if ((double)num2 > 1.0)
			{
				obj._0024RzEwUY = num;
				obj._0024PeIsvq = 1;
			}
			else
			{
				int num3 = ++obj._0024PeIsvq;
				if (num3 >= 31)
				{
					if (num3 == 31)
					{
						bool flag2 = _0024xqmYwJ(obj);
						bool flag3 = !flag2;
						object obj3 = !flag3;
						if (obj3 == null)
						{
							_6 = 83;
							goto IL_07ad;
						}
					}
					goto IL_0077;
				}
			}
			bool flag4 = !_5;
			object obj4 = !flag4;
			if (obj4 != null)
			{
				goto IL_0726;
			}
			Queue<float> queue = obj._0024sHEBWy;
			if (obj._0024sHEBWy != null)
			{
				// not recovered: Unmanaged memory load: [v192 @ X0_v17 (System.Collections.Generic.Queue`1<System.Single>)+20]
				if ((nint)0 <= (nint)31)
				{
					obj._0024sHEBWy.Enqueue(num);
				}
				// not recovered: Unmanaged memory load: [3CD4C58]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v493 @ X0_v22+98]
				object obj7 = 0;
				bool flag5 = (UnityEngine.Object)obj7;
				bool flag6 = !flag5;
				obj8 = null;
				if (!flag6)
				{
					object obj9 = obj5;
					// not recovered: Unmanaged memory load: [v544 @ X0_v57+98]
					object obj10 = 0;
					if (obj10 == null)
					{
						goto IL_0700;
					}
					RemotePlayer remotePlayer = ((PlayerNetwork)obj10)._0024AynqvE(_1);
					obj8 = remotePlayer;
				}
				// not recovered: Unmanaged memory load: [3CD52E0]
				object obj11 = 0;
				object obj12 = obj11;
				// not recovered: Unmanaged memory load: [v539 @ X8_v22+98]
				object obj13 = 0;
				if ((bool)(UnityEngine.Object)obj13)
				{
					object obj14 = obj11;
					// not recovered: Unmanaged memory load: [v585 @ X8_v32+98]
					object obj15 = 0;
					object obj16 = obj15;
					if (obj15 == null)
					{
						goto IL_0700;
					}
					// not recovered: Unmanaged memory load: [v217 @ X8_v34+20]
					object obj17 = 0;
					// not recovered: Unmanaged memory load: [v217 @ X8_v34+20]
					if ((nint)0 != 0)
					{
						int num4 = (int)(obj._0024ViynPM & 0x80000000L);
						bool flag7 = num4 == 0;
						object obj18 = !flag7;
						if (obj18 == null)
						{
							int num5 = obj._0024ViynPM;
							// not recovered: Unmanaged memory load: [v220 @ X23_v13+18]
							if ((nint)num5 < (nint)0)
							{
								// not recovered: Unmanaged memory load: [v217 @ X8_v34+20]
								object obj19 = (nint)0 + (nint)obj._0024ViynPM;
								// not recovered: Unmanaged memory load: [v577 @ X8_v36+20]
								if ((bool)(UnityEngine.Object)0)
								{
									int num6 = obj._0024ViynPM;
									// not recovered: Unmanaged memory load: [v220 @ X23_v13+18]
									bool flag8 = (nint)num6 < (nint)0;
									object obj20 = !flag8;
									if (obj20 != null)
									{
										goto IL_070e;
									}
									// not recovered: Unmanaged memory load: [v217 @ X8_v34+20]
									object obj21 = (nint)0 + (nint)obj._0024ViynPM;
									// not recovered: Unmanaged memory load: [v611 @ X8_v38+20]
									object obj22 = 0;
									// not recovered: Unmanaged memory load: [v611 @ X8_v38+20]
									if ((nint)0 == 0)
									{
										goto IL_0700;
									}
									// not recovered: Unmanaged memory load: [v215 @ X8_v39+3C]
									num = 0f;
									// not recovered: Unmanaged memory load: [v215 @ X8_v39+3C]
									float num7 = 0f - 1.1230249E+09f;
									bool flag9 = num7 < 0f;
									object obj23 = !flag9;
									num2 = 1.1230249E+09f;
									obj24 = obj23;
									goto IL_0790;
								}
							}
						}
					}
				}
				obj24 = 1;
				goto IL_0790;
			}
		}
		goto IL_0700;
		IL_07ad:
		string _7 = _0024heeIMv._0024GSIWlx(_6);
		_0024FhlyUt(_1, obj, 2, _7);
		goto IL_0077;
		IL_0726:
		return true;
		IL_0790:
		if (_3)
		{
			if (obj24 != null && (bool)obj8)
			{
				if ((object)obj8 == null)
				{
					goto IL_0700;
				}
				// not recovered: Unmanaged memory load: [v211 @ X22_v9 (UnityEngine.Object)+38]
				if ((bool)(UnityEngine.Object)0)
				{
					Camera main = Camera.main;
					if ((bool)main)
					{
						// not recovered: Unmanaged memory load: [v211 @ X22_v9 (UnityEngine.Object)+38]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v211 @ X22_v9 (UnityEngine.Object)+38]
							Vector3 position = ((Transform)0).position;
							Camera main2 = Camera.main;
							if ((object)main2 != null)
							{
								Transform transform = main2.transform;
								if ((object)transform != null)
								{
									Vector3 position2 = transform.position;
									float num8 = num - num;
									float num9 = num2 - num2;
									double num10 = 1.0 - 1.0;
									float num11 = num8 * num8;
									float num12 = num9 * num9;
									float num13 = num11 + num12;
									double num14 = num10 * num10;
									double num15 = num14 + (double)num13;
									if (num15 > 1137180672.0 && ++obj._0024VxtMcU >= 10)
									{
										obj._0024VxtMcU = 0;
										_0024FhlyUt(_1, obj, 3);
									}
									goto IL_0726;
								}
							}
						}
						goto IL_0700;
					}
				}
			}
		}
		else
		{
			obj._0024VxtMcU = 0;
		}
		goto IL_0726;
		IL_0077:
		return false;
		IL_070e:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
		IL_0700:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_070e;
	}

	[Token(Token = "0x600025D")]
	[Address(RVA = "0x1A56008", Offset = "0x1A52008", Length = "0x7C")]
	private static bool _0024Wgkzzm(ref float _1, ref float _2, float _3, float _4)
	{
		float time = Time.time;
		float num = time - _2.m_value;
		float num2 = num * _4;
		float num3 = _1.m_value + num2;
		float num4 = num3 - _3;
		bool flag = num4 < 0f;
		bool flag2 = num4 == 0f;
		object obj = num3 ^ _3;
		object obj2 = num3 ^ num4;
		object obj3 = obj & obj2;
		bool flag3 = (nint)obj3 < 0;
		bool flag4 = flag == flag3;
		object obj4 = !flag2;
		object obj5 = flag4 & obj4;
		object obj6 = ~obj5;
		if (obj6 == null)
		{
			num3 = _3;
		}
		_1.m_value = num3;
		_2.m_value = time;
		if (!((double)_1.m_value < 1.0))
		{
			double num5 = (double)_1.m_value + -1.0;
			_1.m_value = (float)num5;
		}
		double num6 = (double)_1.m_value - 1.0;
		bool flag5 = num6 < 0.0;
		return !flag5;
	}

	[Token(Token = "0x600025E")]
	[Address(RVA = "0x1A56084", Offset = "0x1A52084", Length = "0x74")]
	public unsafe static bool _0024mZoiZB(string _1)
	{
		_0024MmuTVa obj = _0024QCdQyw(_1);
		if (obj != null)
		{
			return _0024Wgkzzm(ref *(float*)(obj + 152), ref *(float*)(obj + 156), 24f, 3f);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600025F")]
	[Address(RVA = "0x1A560F8", Offset = "0x1A520F8", Length = "0x88")]
	public unsafe static bool _0024uZnmHc(string _1)
	{
		_0024MmuTVa obj = _0024QCdQyw(_1);
		if (obj != null)
		{
			bool flag = TrainingGrounds._0024TuhcKq;
			bool flag2 = !flag;
			ref float _2 = ref *(float*)(obj + 160);
			ref float _3 = ref *(float*)(obj + 164);
			object obj2 = !flag2;
			object obj3 = ~obj2;
			float _4 = ((obj3 != null) ? 0.5f : 1.5f);
			return _0024Wgkzzm(ref _2, ref _3, 8f, _4);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000260")]
	[Address(RVA = "0x1A56180", Offset = "0x1A52180", Length = "0x1C0")]
	public static bool _0024BrWIem(string _1, Vector3 _2, float _3)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v81 @ X0_v6+98]
		object obj3 = 0;
		bool result;
		if (!(UnityEngine.Object)obj3)
		{
			bool flag = (UnityEngine.Object)null;
			bool flag2 = !flag;
			object obj4 = !flag2;
			if (obj4 == null)
			{
				goto IL_015d;
			}
		}
		else
		{
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v117 @ X0_v19+98]
			object obj6 = 0;
			if (obj6 != null)
			{
				RemotePlayer remotePlayer = ((PlayerNetwork)obj6)._0024AynqvE(_1);
				if ((bool)remotePlayer)
				{
					if ((object)remotePlayer == null)
					{
						goto IL_016b;
					}
					if ((bool)remotePlayer.head)
					{
						result = remotePlayer._0024wvutya;
						if (~(remotePlayer._0024wvutya ? 1u : 0u) == 0)
						{
							bool flag3 = _0024GeBMpQ(_1, _2, _3);
							result = (byte)((flag3 ? 1u : 0u) ^ 1u) != 0;
						}
						goto IL_0198;
					}
				}
				goto IL_015d;
			}
		}
		goto IL_016b;
		IL_016b:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_015d:
		result = false;
		goto IL_0198;
		IL_0198:
		return result;
	}

	[Token(Token = "0x6000261")]
	[Address(RVA = "0x1A56340", Offset = "0x1A52340", Length = "0xF4")]
	public static bool _0024XivJNt(string _1)
	{
		_0024MmuTVa obj = _0024QCdQyw(_1);
		float time = Time.time;
		if (obj != null)
		{
			float num = time - obj._0024PUtzuD;
			int num2;
			if ((double)num > 5.0)
			{
				obj._0024PUtzuD = time;
				obj._0024theTnG = 1;
				num2 = 1;
			}
			else
			{
				num2 = ++obj._0024theTnG;
				if (num2 == 11)
				{
					string _2 = _0024heeIMv._0024GSIWlx(83);
					_0024FhlyUt(_1, obj, 3, _2);
					num2 = 11;
				}
			}
			object obj2 = num2 - 11;
			bool flag = (nint)obj2 < 0;
			int num3 = num2 ^ 0xB;
			int num4 = num2 ^ obj2;
			int num5 = num3 & num4;
			bool flag2 = num5 < 0;
			bool flag3 = flag == flag2;
			return !flag3;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000262")]
	[Address(RVA = "0x1A4E908", Offset = "0x1A4A908", Length = "0xA2C")]
	private unsafe static void _0024oTOArn()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v103 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj5 = 0;
		float num = Time.time;
		Camera main = Camera.main;
		bool flag = main;
		object obj6 = obj5;
		_0024MmuTVa obj7;
		if (!flag)
		{
			obj7 = null;
			goto IL_0144;
		}
		// not recovered: Unmanaged memory load: [v413 @ X0_v151+98]
		object obj8 = 0;
		Camera main2 = Camera.main;
		bool flag2 = (object)main2 == null;
		obj7 = null;
		if (!flag2)
		{
			Transform transform = main2.transform;
			bool flag3 = (object)transform == null;
			obj7 = null;
			if (!flag3)
			{
				Vector3 position = transform.position;
				// not recovered: Unmanaged memory load: [v415 @ X8_v103+A0]
				bool flag4 = (nint)0 == 0;
				obj7 = null;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [3CD8290]
					object obj9 = 0;
					obj7 = (_0024MmuTVa)obj9;
					// not recovered: Unmanaged memory load: [v415 @ X8_v103+A0]
					((Queue<Vector3>)0).Enqueue((Vector3)num);
					goto IL_0144;
				}
			}
		}
		goto IL_122f;
		IL_1509:
		// not recovered: Unmanaged memory load: [v941 @ X0_v53+8]
		obj7 = (_0024MmuTVa)0;
		// not recovered: Indirect call: [v941 @ X0_v53] (should have been resolved before IL gen)
		object obj10 = default;
		if (obj10 == null)
		{
			goto IL_11df;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [3CD6DF0]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [3CD6DE0]
		object obj14 = 0;
		double num2 = -2.5;
		double num3 = 1.5;
		object obj15 = 0;
		object obj16 = 0;
		float num4 = num;
		object obj17 = obj10;
		bool flag6;
		UnityEngine.Object obj26 = default;
		object obj29 = default;
		object obj30 = default;
		OutOfMemoryException ex = default;
		object obj31 = default;
		object obj35 = default;
		string text = default;
		double num7 = default;
		object obj51 = default;
		bool flag9 = default;
		while (true)
		{
			object obj18 = obj17;
			// not recovered: Unmanaged memory load: [v1093 @ X8_v42+126]
			object obj19 = 0;
			// not recovered: Unmanaged memory load: [v1093 @ X8_v42+126]
			if ((nint)0 == 0)
			{
				goto IL_04d8;
			}
			// not recovered: Unmanaged memory load: [v1093 @ X8_v42+90]
			object obj20 = (nint)0 + (nint)8;
			bool flag5 = flag6;
			object obj21;
			float num5;
			bool flag7;
			bool flag8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1214 @ X10_v36-8]
				num5 = 0f - (float)obj11;
				flag7 = num5 < 0f;
				// not recovered: Unmanaged memory load: [v1214 @ X10_v36-8]
				if (0 == (nint)obj11)
				{
					break;
				}
				obj19--;
				num5 = (float)obj19 - 1f;
				flag7 = num5 < 0f;
				flag8 = num5 == 0f;
				obj21 = obj20 + 16;
				flag6 = (nint)obj19 != 1;
				obj20 = obj21;
				flag5 = flag6;
				if (flag6)
				{
					continue;
				}
				goto IL_04d8;
			}
			object obj22 = obj18 + obj20;
			object obj23 = obj22 + 304;
			obj21 = obj20;
			flag6 = flag5;
			goto IL_1592;
			IL_1995:
			float num6 = num;
			string text2;
			text = text2;
			double num8;
			num7 = num8;
			num2 = -2.5;
			num3 = 1.5;
			object obj24;
			obj16 = obj24;
			bool flag10;
			flag9 = flag10;
			_0024MmuTVa obj25;
			obj7 = obj25;
			goto IL_06f5;
			IL_061f:
			// not recovered: Method not found @186D9C8
			flag9 = false;
			goto IL_163e;
			IL_163e:
			// not recovered: Indirect call: [v1408 @ X0_v66] (should have been resolved before IL gen)
			bool flag11 = obj26;
			bool flag12 = !flag11;
			obj7 = null;
			bool flag18;
			if (!flag12)
			{
				bool flag13 = (object)obj26 == null;
				obj7 = null;
				if (flag13)
				{
					goto IL_1203;
				}
				// not recovered: Unmanaged memory load: [v1412 @ X0_v68 (UnityEngine.Object)+38]
				bool flag14 = (UnityEngine.Object)0;
				bool flag15 = !flag14;
				obj7 = null;
				if (!flag15)
				{
					// not recovered: Unmanaged memory load: [v1412 @ X0_v68 (UnityEngine.Object)+20]
					bool flag16 = (nint)0 == 0;
					object obj27 = !flag16;
					obj7 = null;
					if (obj27 != null)
					{
						// not recovered: Unmanaged memory load: [v1412 @ X0_v68 (UnityEngine.Object)+20]
						obj25 = _0024QCdQyw((string)0);
						bool flag17 = obj25 == null;
						text2 = text;
						num8 = num7;
						flag18 = flag9;
						float num9 = num4;
						_0024MmuTVa obj28 = null;
						obj29 = (object)(&obj30);
						ex = null;
						obj31 = 0;
						obj7 = null;
						if (!flag17)
						{
							while (true)
							{
								Queue<float> queue = obj25._0024sHEBWy;
								bool flag19 = obj25._0024sHEBWy == null;
								obj29 = (object)(&obj30);
								ex = null;
								obj31 = 0;
								text = text2;
								num7 = num8;
								flag9 = flag18;
								num4 = num9;
								obj7 = obj28;
								if (flag19)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v657 @ X0_v76 (System.Collections.Generic.Queue`1<System.Single>)+20]
								if ((nint)0 >= (nint)1)
								{
									obj7 = (_0024MmuTVa)obj13;
									float num10 = obj25._0024sHEBWy.Peek();
									num4 = num - num10;
									if ((double)num4 > num3)
									{
										bool flag20 = obj25._0024sHEBWy == null;
										obj29 = (object)(&obj30);
										ex = null;
										obj31 = 0;
										text = text2;
										num7 = num8;
										flag9 = flag18;
										if (!flag20)
										{
											obj28 = (_0024MmuTVa)obj14;
											float num11 = obj25._0024sHEBWy.Dequeue();
											num9 = num11 + (float)num2;
											num8 = obj25._0024tpvgvN;
											if (obj25._0024tpvgvN > num9)
											{
												num8 = obj25._0024ZmDfdE;
												obj25._0024kfYswv = 0;
												if (obj25._0024ZmDfdE > num9)
												{
													obj25._0024CRrKtC = 0;
												}
												else if (++obj25._0024CRrKtC >= 6)
												{
													obj25._0024CRrKtC = 0;
													bool flag21 = obj15 == null;
													object obj32 = !flag21;
													if (obj32 == null)
													{
														obj15 = 1;
													}
													string text3 = _0024heeIMv._0024GSIWlx(0);
													// not recovered: Unmanaged memory load: [v1412 @ X0_v68 (UnityEngine.Object)+20]
													_0024FhlyUt((string)0, obj25, 3, text3);
													text2 = text3;
													flag18 = true;
													obj28 = obj25;
												}
											}
											else if (++obj25._0024kfYswv >= 8)
											{
												obj25._0024kfYswv = 0;
												bool flag22 = obj15 == null;
												object obj33 = !flag22;
												if (obj33 == null)
												{
													obj15 = 1;
												}
												string text4 = _0024heeIMv._0024GSIWlx(0);
												// not recovered: Unmanaged memory load: [v1412 @ X0_v68 (UnityEngine.Object)+20]
												_0024FhlyUt((string)0, obj25, 2, text4);
												text2 = text4;
												flag18 = true;
												obj28 = obj25;
											}
											continue;
										}
										goto IL_1253;
									}
								}
								goto IL_0a86;
							}
							goto IL_1245;
						}
						goto IL_126f;
					}
				}
			}
			goto IL_06f5;
			IL_04d8:
			// not recovered: Method not found @186D9C8
			flag9 = false;
			goto IL_1592;
			IL_1592:
			// not recovered: Unmanaged memory load: [v1259 @ X0_v63+8]
			obj7 = (_0024MmuTVa)0;
			// not recovered: Indirect call: [v1259 @ X0_v63] (should have been resolved before IL gen)
			object obj34 = obj35 & 1;
			bool flag23 = obj34 == null;
			obj29 = (object)(&obj30);
			ex = null;
			obj31 = 0;
			if (flag23)
			{
				break;
			}
			if (obj10 == null)
			{
				goto IL_11f5;
			}
			object obj36 = obj10;
			// not recovered: Unmanaged memory load: [v1321 @ X8_v45+126]
			object obj37 = 0;
			// not recovered: Unmanaged memory load: [v1321 @ X8_v45+126]
			if ((nint)0 == 0)
			{
				goto IL_061f;
			}
			// not recovered: Unmanaged memory load: [v1321 @ X8_v45+90]
			object obj38 = (nint)0 + (nint)8;
			bool flag24 = flag6;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1384 @ X10_v31-8]
				num5 = 0f - (float)obj12;
				flag7 = num5 < 0f;
				// not recovered: Unmanaged memory load: [v1384 @ X10_v31-8]
				if (0 == (nint)obj12)
				{
					break;
				}
				obj37--;
				num5 = (float)obj37 - 1f;
				flag7 = num5 < 0f;
				flag8 = num5 == 0f;
				obj21 = obj38 + 16;
				flag6 = (nint)obj37 != 1;
				obj38 = obj21;
				flag24 = flag6;
				if (flag6)
				{
					continue;
				}
				goto IL_061f;
			}
			object obj39 = obj36 + obj38;
			object obj40 = obj39 + 304;
			obj21 = obj38;
			flag6 = flag24;
			goto IL_163e;
			IL_0a86:
			_0024UrODZB((RemotePlayer)obj26, obj25, num);
			// not recovered: Unmanaged memory load: [v1412 @ X0_v68 (UnityEngine.Object)+38]
			bool flag25 = (nint)0 == 0;
			obj29 = (object)(&obj30);
			ex = null;
			obj31 = 0;
			text = text2;
			num7 = num8;
			flag9 = flag18;
			num4 = num;
			obj7 = obj25;
			if (flag25)
			{
				goto IL_1261;
			}
			// not recovered: Unmanaged memory load: [v1412 @ X0_v68 (UnityEngine.Object)+38]
			Vector3 position2 = ((Transform)0).position;
			obj25._0024KTldah = (Vector3)num;
			// not recovered: Unmanaged memory load: [v1412 @ X0_v68 (UnityEngine.Object)+F8]
			if ((nint)0 != 0)
			{
				obj25._0024dIAnCT = num;
			}
			// not recovered: Unmanaged memory load: [v1412 @ X0_v68 (UnityEngine.Object)+100]
			int num12 = 0;
			bool flag26 = num12 == 0;
			object obj41 = !flag26;
			if (obj41 == null)
			{
				bool flag27 = obj16 == null;
				object obj42 = !flag27;
				if (obj42 == null)
				{
					obj16 = 1;
				}
				// not recovered: Unmanaged memory load: [v1412 @ X0_v68 (UnityEngine.Object)+100]
				bool flag28 = Teams._0024vcDYkx(0, (Vector3)num);
				bool flag29 = !flag28;
				obj24 = obj16;
				if (flag29)
				{
					goto IL_17c2;
				}
			}
			obj25._0024uIEqQZ = num;
			obj24 = obj16;
			goto IL_17c2;
			IL_06f5:
			bool flag30 = obj10 == null;
			object obj43 = !flag30;
			obj17 = obj10;
			if (obj43 != null)
			{
				continue;
			}
			goto IL_0725;
			IL_17c2:
			// not recovered: Unmanaged memory load: [v1412 @ X0_v68 (UnityEngine.Object)+20]
			float num13 = ((PlayerNetwork)obj3)._0024sSclBt((string)0);
			float num14 = ((RemotePlayer)obj26)._0024yOjqiO;
			float num15 = num14;
			// not recovered: Unmanaged memory load: [A1DF48]
			float num16 = num15 * 0f;
			float num17 = num13 - num16;
			bool flag31 = num17 < 0f;
			bool flag32 = num17 == 0f;
			object obj44 = num13 ^ num16;
			object obj45 = num13 ^ num17;
			object obj46 = obj44 & obj45;
			bool flag33 = (nint)obj46 < 0;
			bool flag34 = flag31 == flag33;
			object obj47 = !flag32;
			object obj48 = flag34 & obj47;
			object obj49 = ~obj48;
			if (obj49 == null)
			{
				num16 = num13;
			}
			float num18 = num16;
			// not recovered: Unmanaged memory load: [A1DF3C]
			num5 = num18 - 0f;
			flag7 = num5 < 0f;
			flag8 = num5 == 0f;
			obj25._0024hIVQEO = num16;
			float num19 = num16;
			// not recovered: Unmanaged memory load: [A1DF3C]
			flag6 = !(num19 > 0f);
			if (!flag6)
			{
				obj25._0024GZxftN = num;
			}
			else
			{
				float num20 = obj25._0024hIVQEO;
				// not recovered: Unmanaged memory load: [A1DF3C]
				num5 = num20 - 0f;
				flag7 = num5 < 0f;
				flag8 = num5 == 0f;
				float num21 = obj25._0024hIVQEO;
				// not recovered: Unmanaged memory load: [A1DF3C]
				flag6 = !(num21 < 0f);
				if (!flag6)
				{
					float num22 = num - obj25._0024blBopk;
					num5 = num22 - 6f;
					flag7 = (double)num22 < 6.0;
					flag8 = num5 == 0f;
					if (!flag7)
					{
						float num23 = num - obj25._0024dIAnCT;
						num5 = num23 - 6f;
						flag7 = (double)num23 < 6.0;
						flag8 = num5 == 0f;
						if (!flag7)
						{
							float num24 = num - obj25._0024uIEqQZ;
							num5 = num24 - 3f;
							flag7 = (double)num24 < 3.0;
							flag8 = num5 == 0f;
							if (!flag7)
							{
								// not recovered: Unmanaged memory load: [v1412 @ X0_v68 (UnityEngine.Object)+B8]
								if ((nint)0 != 0 && !MapVote._0024TuhcKq)
								{
									bool flag35 = TrainingGrounds._0024TuhcKq;
									flag10 = flag35;
									goto IL_1a7b;
								}
							}
						}
					}
				}
			}
			flag10 = true;
			goto IL_1a7b;
			IL_1a7b:
			_0024TVkEou((RemotePlayer)obj26, obj25, (Vector3)num, num, flag10);
			object obj50 = obj51;
			// not recovered: Unmanaged memory load: [v895 @ X0_v74 ($uJNaVh+$MmuTVa)+48]
			object obj52 = obj50 - 0;
			float num25 = num - (float)obj25._0024KTldah;
			object obj53 = obj52 * obj52;
			float num26 = num25 * num25;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			_0024iSDeVJ((RemotePlayer)obj26, obj25, num13, num, flag10);
			_0024PSZdSw((RemotePlayer)obj26, obj25, (Vector3)num, flag10);
			_0024ofVvgZ((RemotePlayer)obj26, obj25, (Vector3)num, num13, num, flag10);
			// not recovered: Unmanaged memory load: [v1412 @ X0_v68 (UnityEngine.Object)+F8]
			bool flag36 = (nint)0 == 0;
			float num27 = num13;
			Vector3 vector = (Vector3)num;
			double num31;
			if (flag36)
			{
				float num28 = num26 + (float)obj53;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				// not recovered: Unmanaged memory load: [A1DB10]
				vector = (Vector3)(num28 / 0);
				float num29 = num - obj25._0024dIAnCT;
				float num30 = num29 - 8f;
				bool flag37 = num30 < 0f;
				bool flag38 = num30 == 0f;
				object obj54 = (double)num29 ^ 8.0;
				object obj55 = num29 ^ num30;
				object obj56 = obj54 & obj55;
				bool flag39 = (nint)obj56 < 0;
				bool flag40 = flag37 == flag39;
				object obj57 = !flag38;
				object obj58 = flag40 & obj57;
				obj49 = ~obj58;
				num8 = ((obj49 != null) ? 1109917696.0 : 22.0);
				num5 = (float)vector - 1.1371807E+09f;
				flag7 = num5 < 0f;
				flag8 = num5 == 0f;
				obj47 = !flag8;
				flag6 = vector > (object)1137180672;
				obj51 = 1137180672;
				num27 = 22f;
				if (!flag6)
				{
					num5 = (float)vector - (float)num8;
					flag7 = vector < (object)num8;
					flag8 = num5 == 0f;
					obj51 = 1137180672;
					num27 = 22f;
					if (!flag7)
					{
						num4 = obj25._0024BJFEMe;
						flag7 = obj25._0024BJFEMe < 0f;
						flag8 = obj25._0024BJFEMe == 0f;
						flag6 = !(obj25._0024BJFEMe < 0f);
						if (!flag6)
						{
							obj25._0024BJFEMe = num;
							obj51 = 1137180672;
							num31 = 22.0;
							num5 = num4;
							goto IL_1995;
						}
						num4 = num - num4;
						num5 = num4 - 2f;
						flag7 = num5 < 0f;
						flag8 = num5 == 0f;
						flag6 = !((double)num4 > 2.0);
						num6 = num;
						obj51 = 1137180672;
						num31 = 22.0;
						text = text2;
						num7 = 2.0;
						num2 = -2.5;
						num3 = 1.5;
						obj16 = obj24;
						flag9 = flag10;
						obj7 = obj25;
						if (!flag6)
						{
							obj25._0024BJFEMe = num;
							bool flag41 = obj15 == null;
							object obj59 = !flag41;
							if (obj59 == null)
							{
								obj15 = 1;
							}
							string text5 = _0024heeIMv._0024GSIWlx(87);
							// not recovered: Unmanaged memory load: [v1412 @ X0_v68 (UnityEngine.Object)+20]
							_0024FhlyUt((string)0, obj25, 2, text5);
							num6 = num;
							obj51 = 1137180672;
							num31 = 22.0;
							text = text5;
							num7 = 2.0;
							num2 = -2.5;
							num3 = 1.5;
							obj16 = obj24;
							flag9 = true;
							obj7 = obj25;
						}
						goto IL_06f5;
					}
				}
			}
			obj25._0024BJFEMe = -1f;
			num31 = num27;
			num4 = (float)vector;
			goto IL_1995;
		}
		goto IL_130d;
		IL_1a99:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_130d:
		object obj60 = obj29;
		if (obj29 == null)
		{
			goto IL_1abc;
		}
		object obj61 = obj60;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj62 = 0;
		// not recovered: Unmanaged memory load: [v1264 @ X8_v16+126]
		object obj63 = 0;
		// not recovered: Unmanaged memory load: [v1264 @ X8_v16+126]
		if ((nint)0 == 0)
		{
			goto IL_13d6;
		}
		// not recovered: Unmanaged memory load: [v1264 @ X8_v16+90]
		object obj64 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v1326 @ X10_v12-8]
			if (0 == (nint)obj62)
			{
				break;
			}
			obj63--;
			obj64 += 16;
			if ((nint)obj63 != 1)
			{
				continue;
			}
			goto IL_13d6;
		}
		object obj65 = obj61 + obj64;
		object obj66 = obj65 + 304;
		goto IL_1b08;
		IL_1261:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_126f;
		IL_1253:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_1261;
		IL_1245:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_1253;
		IL_0144:
		object obj67 = obj5;
		// not recovered: Unmanaged memory load: [v429 @ X8_v28+98]
		object obj68 = 0;
		// not recovered: Unmanaged memory load: [v430 @ X8_v29+A0]
		Queue<Vector3> queue2 = (Queue<Vector3>)0;
		// not recovered: Unmanaged memory load: [v430 @ X8_v29+A0]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v431 @ X0_v51 (System.Collections.Generic.Queue`1<UnityEngine.Vector3>)+20]
			float num5 = 0f - 11f;
			bool flag7 = num5 < 0f;
			bool flag8 = num5 == 0f;
			// not recovered: Unmanaged memory load: [v431 @ X0_v51 (System.Collections.Generic.Queue`1<UnityEngine.Vector3>)+20]
			flag6 = (nint)0 < (nint)11;
			if (!flag6)
			{
				// not recovered: Unmanaged memory load: [3CD8288]
				object obj69 = 0;
				obj7 = (_0024MmuTVa)obj69;
				// not recovered: Unmanaged memory load: [v430 @ X8_v29+A0]
				Vector3 vector2 = ((Queue<Vector3>)0).Dequeue();
			}
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [v108 @ X19_v3 (UnityEngine.Object)+50]
				object obj70 = 0;
				// not recovered: Unmanaged memory load: [v108 @ X19_v3 (UnityEngine.Object)+50]
				if ((nint)0 != 0)
				{
					object obj71 = obj70;
					// not recovered: Unmanaged memory load: [3CD5130]
					object obj21 = 0;
					// not recovered: Unmanaged memory load: [v732 @ X8_v32+126]
					object obj72 = 0;
					// not recovered: Unmanaged memory load: [v732 @ X8_v32+126]
					if ((nint)0 == 0)
					{
						goto IL_036a;
					}
					// not recovered: Unmanaged memory load: [v732 @ X8_v32+90]
					object obj73 = (nint)0 + (nint)8;
					bool flag42 = flag6;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v904 @ X10_v41-8]
						num5 = 0f - (float)obj21;
						flag7 = num5 < 0f;
						// not recovered: Unmanaged memory load: [v904 @ X10_v41-8]
						if (0 == (nint)obj21)
						{
							break;
						}
						obj72--;
						num5 = (float)obj72 - 1f;
						flag7 = num5 < 0f;
						flag8 = num5 == 0f;
						obj21 = obj73 + 16;
						flag6 = (nint)obj72 != 1;
						obj73 = obj21;
						flag42 = flag6;
						if (flag6)
						{
							continue;
						}
						goto IL_036a;
					}
					object obj74 = obj71 + obj73;
					object obj75 = obj74 + 304;
					obj21 = obj73;
					flag6 = flag42;
					goto IL_1509;
				}
			}
		}
		goto IL_122f;
		IL_126f:
		NullReferenceException ex5 = new NullReferenceException();
		NullReferenceException ex6;
		if ((nint)obj7 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj31 = 1;
		}
		else
		{
			bool flag43 = (nint)obj7 != 1;
			ex6 = ex5;
			if (flag43)
			{
				goto IL_1a99;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj76 = default;
			ex = (OutOfMemoryException)obj76;
		}
		goto IL_130d;
		IL_1203:
		NullReferenceException ex7 = new NullReferenceException();
		obj29 = (object)(&obj30);
		ex = null;
		obj31 = 0;
		num = num4;
		goto IL_122f;
		IL_122f:
		NullReferenceException ex8 = new NullReferenceException();
		num4 = num;
		goto IL_1245;
		IL_11f5:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_1203;
		IL_11df:
		NullReferenceException ex10 = new NullReferenceException();
		num4 = num;
		goto IL_11f5;
		IL_0725:
		num = num4;
		goto IL_11df;
		IL_1b08:
		// not recovered: Unmanaged memory load: [v1380 @ X0_v28+8]
		obj7 = (_0024MmuTVa)0;
		// not recovered: Indirect call: [v1380 @ X0_v28] (should have been resolved before IL gen)
		goto IL_1abc;
		IL_13d6:
		// not recovered: Method not found @186D9C8
		flag9 = false;
		goto IL_1b08;
		IL_1abc:
		bool flag44 = ex == null;
		object obj77 = !flag44;
		if (obj77 == null)
		{
			bool flag45 = obj31 == null;
			object obj78 = !flag45;
			OutOfMemoryException ex11 = ex;
			if (obj78 == null)
			{
				return;
			}
		}
		else
		{
			OutOfMemoryException ex11 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex12 = default;
		ex6 = ex12;
		goto IL_1a99;
		IL_036a:
		// not recovered: Method not found @186D9C8
		flag9 = false;
		goto IL_1509;
	}

	[Token(Token = "0x6000263")]
	[Address(RVA = "0x1A56C30", Offset = "0x1A52C30", Length = "0x478")]
	public unsafe static void _0024oyNJyG(Vector3 _1, float _2)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v89 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		bool flag = obj3 == null;
		object obj5 = 0;
		bool flag4 = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v94 @ X19_v3 (UnityEngine.Object)+50]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v94 @ X19_v3 (UnityEngine.Object)+50]
			bool flag2 = (nint)0 == 0;
			obj5 = 0;
			if (!flag2)
			{
				object obj7 = obj6;
				// not recovered: Unmanaged memory load: [3CD5130]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v332 @ X8_v23+126]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v332 @ X8_v23+126]
				if ((nint)0 == 0)
				{
					goto IL_019a;
				}
				// not recovered: Unmanaged memory load: [v332 @ X8_v23+90]
				object obj10 = (nint)0 + (nint)8;
				bool flag3 = flag4;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v436 @ X10_v39-8]
					float num = 0f - (float)obj8;
					bool flag5 = num < 0f;
					// not recovered: Unmanaged memory load: [v436 @ X10_v39-8]
					if (0 == (nint)obj8)
					{
						break;
					}
					obj9--;
					num = (float)obj9 - 1f;
					flag5 = num < 0f;
					bool flag6 = num == 0f;
					obj8 = obj10 + 16;
					flag4 = (nint)obj9 != 1;
					flag3 = flag4;
					obj10 = obj8;
					if (flag4)
					{
						continue;
					}
					goto IL_019a;
				}
				object obj11 = obj7 + obj10;
				object obj12 = obj11 + 304;
				flag4 = flag3;
				obj8 = obj10;
				goto IL_0a34;
			}
		}
		goto IL_07af;
		IL_0cd4:
		// not recovered: Unmanaged memory load: [v850 @ X0_v23+8]
		obj5 = 0;
		// not recovered: Indirect call: [v850 @ X0_v23] (should have been resolved before IL gen)
		goto IL_0c88;
		IL_0775:
		NullReferenceException ex = new NullReferenceException();
		float num2;
		Vector3 vector = (Vector3)num2;
		goto IL_078b;
		IL_093c:
		// not recovered: Method not found @186D9C8
		object obj13 = 0;
		goto IL_0cd4;
		IL_0c65:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_07af:
		NullReferenceException ex2 = new NullReferenceException();
		object obj15 = default;
		object obj14 = obj15;
		object obj17 = default;
		object obj16 = obj17;
		Vector3 vector2 = vector;
		goto IL_07d5;
		IL_07d5:
		NullReferenceException ex3 = new NullReferenceException();
		object obj18 = default;
		OutOfMemoryException ex5 = default;
		NullReferenceException ex4;
		if ((nint)obj5 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj18 = 1;
		}
		else
		{
			bool flag7 = (nint)obj5 != 1;
			ex4 = ex3;
			if (flag7)
			{
				goto IL_0c65;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj19 = default;
			ex5 = (OutOfMemoryException)obj19;
		}
		goto IL_0873;
		IL_0759:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0767;
		IL_019a:
		// not recovered: Method not found @186D9C8
		obj13 = 0;
		goto IL_0a34;
		IL_0a34:
		// not recovered: Unmanaged memory load: [v474 @ X0_v39+8]
		obj5 = 0;
		// not recovered: Indirect call: [v474 @ X0_v39] (should have been resolved before IL gen)
		object obj20 = default;
		bool flag8 = obj20 == null;
		object obj21 = default;
		obj15 = obj21;
		object obj22 = default;
		obj17 = obj22;
		Vector3 vector3 = default;
		num2 = (float)vector3;
		if (flag8)
		{
			goto IL_0759;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj23 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj24 = 0;
		float num3 = _2 + 5f;
		float num4 = num3 * num3;
		obj14 = obj21;
		obj16 = obj22;
		object obj25 = 0;
		object obj26 = obj13;
		object obj27 = obj20;
		object obj34 = default;
		object obj35 = default;
		object obj36 = default;
		UnityEngine.Object obj42 = default;
		while (true)
		{
			object obj28 = obj27;
			// not recovered: Unmanaged memory load: [v582 @ X8_v32+126]
			object obj29 = 0;
			// not recovered: Unmanaged memory load: [v582 @ X8_v32+126]
			if ((nint)0 == 0)
			{
				goto IL_02f8;
			}
			// not recovered: Unmanaged memory load: [v582 @ X8_v32+90]
			object obj30 = (nint)0 + (nint)8;
			bool flag9 = flag4;
			object obj8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v739 @ X10_v34-8]
				float num = 0f - (float)obj23;
				bool flag5 = num < 0f;
				// not recovered: Unmanaged memory load: [v739 @ X10_v34-8]
				if (0 == (nint)obj23)
				{
					break;
				}
				obj29--;
				num = (float)obj29 - 1f;
				flag5 = num < 0f;
				bool flag6 = num == 0f;
				obj8 = obj30 + 16;
				flag4 = (nint)obj29 != 1;
				flag9 = flag4;
				obj30 = obj8;
				if (flag4)
				{
					continue;
				}
				goto IL_02f8;
			}
			object obj31 = obj28 + obj30;
			object obj32 = obj31 + 304;
			obj13 = obj26;
			flag4 = flag9;
			obj8 = obj30;
			goto IL_0ad5;
			IL_0ad5:
			// not recovered: Unmanaged memory load: [v785 @ X0_v51+8]
			obj5 = 0;
			// not recovered: Indirect call: [v785 @ X0_v51] (should have been resolved before IL gen)
			object obj33 = obj34 & 1;
			bool flag10 = obj33 == null;
			obj35 = (object)(&obj36);
			ex5 = null;
			obj18 = 0;
			vector2 = (Vector3)num3;
			if (flag10)
			{
				break;
			}
			bool flag11 = obj20 == null;
			obj15 = obj14;
			obj17 = obj16;
			num2 = num3;
			if (flag11)
			{
				goto IL_0767;
			}
			object obj37 = obj20;
			// not recovered: Unmanaged memory load: [v842 @ X8_v35+126]
			object obj38 = 0;
			// not recovered: Unmanaged memory load: [v842 @ X8_v35+126]
			if ((nint)0 == 0)
			{
				goto IL_045f;
			}
			// not recovered: Unmanaged memory load: [v842 @ X8_v35+90]
			object obj39 = (nint)0 + (nint)8;
			bool flag12 = flag4;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v893 @ X10_v29-8]
				float num = 0f - (float)obj24;
				bool flag5 = num < 0f;
				// not recovered: Unmanaged memory load: [v893 @ X10_v29-8]
				if (0 == (nint)obj24)
				{
					break;
				}
				obj38--;
				num = (float)obj38 - 1f;
				flag5 = num < 0f;
				bool flag6 = num == 0f;
				obj8 = obj39 + 16;
				flag4 = (nint)obj38 != 1;
				flag12 = flag4;
				obj39 = obj8;
				if (flag4)
				{
					continue;
				}
				goto IL_045f;
			}
			object obj40 = obj37 + obj39;
			object obj41 = obj40 + 304;
			flag4 = flag12;
			obj8 = obj39;
			goto IL_0b89;
			IL_0b89:
			// not recovered: Indirect call: [v907 @ X0_v54] (should have been resolved before IL gen)
			bool flag13 = obj42;
			bool flag14 = !flag13;
			obj5 = 0;
			if (!flag14)
			{
				bool flag15 = (object)obj42 == null;
				obj15 = obj14;
				obj17 = obj16;
				num2 = num3;
				obj5 = 0;
				if (flag15)
				{
					goto IL_0775;
				}
				// not recovered: Unmanaged memory load: [v911 @ X0_v56 (UnityEngine.Object)+38]
				bool flag16 = (UnityEngine.Object)0;
				bool flag17 = !flag16;
				obj5 = 0;
				if (!flag17)
				{
					// not recovered: Unmanaged memory load: [v911 @ X0_v56 (UnityEngine.Object)+20]
					bool flag18 = (nint)0 == 0;
					obj5 = 0;
					if (!flag18)
					{
						// not recovered: Unmanaged memory load: [v911 @ X0_v56 (UnityEngine.Object)+38]
						bool flag19 = (nint)0 == 0;
						obj15 = obj14;
						obj17 = obj16;
						vector = (Vector3)num3;
						obj5 = 0;
						if (flag19)
						{
							goto IL_078b;
						}
						// not recovered: Unmanaged memory load: [v911 @ X0_v56 (UnityEngine.Object)+38]
						Vector3 position = ((Transform)0).position;
						float num5 = num3 - (float)vector3;
						object obj43 = obj16 - obj22;
						obj14 -= obj21;
						float num6 = num5 * num5;
						object obj44 = obj43 * obj43;
						float num7 = num6 + (float)obj44;
						obj16 = obj14 * obj14;
						num3 = (float)obj16 + num7;
						float num = num3 - num4;
						bool flag5 = num3 < num4;
						bool flag6 = num == 0f;
						obj5 = 0;
						if (flag5)
						{
							bool flag20 = obj25 == null;
							object obj45 = !flag20;
							if (obj45 == null)
							{
								obj25 = 1;
							}
							// not recovered: Unmanaged memory load: [v911 @ X0_v56 (UnityEngine.Object)+20]
							_0024MmuTVa obj46 = _0024QCdQyw((string)0);
							num2 = Time.time;
							bool flag21 = obj46 == null;
							obj35 = (object)(&obj36);
							ex5 = null;
							obj18 = 0;
							vector2 = (Vector3)num2;
							obj5 = 0;
							if (!flag21)
							{
								obj46._0024MAfaHi = num2;
								bool flag22 = obj20 == null;
								object obj47 = !flag22;
								obj15 = obj14;
								obj17 = obj16;
								obj5 = 0;
								num3 = num2;
								obj26 = obj13;
								obj27 = obj20;
								if (obj47 != null)
								{
									continue;
								}
								goto IL_0759;
							}
							goto IL_07d5;
						}
					}
				}
			}
			bool flag23 = obj20 == null;
			object obj48 = !flag23;
			obj26 = obj13;
			obj27 = obj20;
			if (obj48 != null)
			{
				continue;
			}
			obj15 = obj14;
			obj17 = obj16;
			num2 = num3;
			goto IL_0759;
			IL_045f:
			// not recovered: Method not found @186D9C8
			obj13 = 0;
			goto IL_0b89;
			IL_02f8:
			// not recovered: Method not found @186D9C8
			obj13 = 0;
			goto IL_0ad5;
		}
		goto IL_0873;
		IL_078b:
		NullReferenceException ex7 = new NullReferenceException();
		obj35 = (object)(&obj36);
		ex5 = null;
		obj18 = 0;
		goto IL_07af;
		IL_0873:
		object obj49 = obj35;
		if (obj35 == null)
		{
			goto IL_0c88;
		}
		object obj50 = obj49;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj51 = 0;
		// not recovered: Unmanaged memory load: [v755 @ X8_v15+126]
		object obj52 = 0;
		// not recovered: Unmanaged memory load: [v755 @ X8_v15+126]
		if ((nint)0 == 0)
		{
			goto IL_093c;
		}
		// not recovered: Unmanaged memory load: [v755 @ X8_v15+90]
		object obj53 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v831 @ X10_v12-8]
			if (0 == (nint)obj51)
			{
				break;
			}
			obj52--;
			obj53 += 16;
			if ((nint)obj52 != 1)
			{
				continue;
			}
			goto IL_093c;
		}
		object obj54 = obj50 + obj53;
		object obj55 = obj54 + 304;
		goto IL_0cd4;
		IL_0767:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_0775;
		IL_0c88:
		bool flag24 = ex5 == null;
		object obj56 = !flag24;
		if (obj56 == null)
		{
			bool flag25 = obj18 == null;
			object obj57 = !flag25;
			OutOfMemoryException ex9 = ex5;
			if (obj57 == null)
			{
				return;
			}
		}
		else
		{
			OutOfMemoryException ex9 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex10 = default;
		ex4 = ex10;
		goto IL_0c65;
	}

	[Token(Token = "0x6000264")]
	[Address(RVA = "0x1A570A8", Offset = "0x1A530A8", Length = "0xE8")]
	private static bool _0024PTljdJ(RemotePlayer _1, Vector3 _2)
	{
		// not recovered: Unmanaged memory load: [A1DB74]
		bool flag = Physics.CheckSphere(_2, 0f, 513, QueryTriggerInteraction.Ignore);
		bool flag2 = !flag;
		object obj = !flag2;
		object obj2;
		if (obj == null)
		{
			if ((object)_1 == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			if (!_0024dlinDW(_1.leftHand))
			{
				bool flag3 = _0024dlinDW(_1.rightHand);
				obj2 = (flag3 ? 1 : 0) ^ 1;
				goto IL_00e7;
			}
		}
		obj2 = 0;
		goto IL_00e7;
		IL_00e7:
		return (byte)(obj2 & 1) != 0;
	}

	[Token(Token = "0x6000265")]
	[Address(RVA = "0x1A57190", Offset = "0x1A53190", Length = "0xE8")]
	private static bool _0024dlinDW(Transform _1)
	{
		if ((bool)_1)
		{
			if ((object)_1 != null)
			{
				Vector3 position = _1.position;
				Vector3 position2 = default;
				return Physics.CheckSphere(position2, 0.5f, 513, QueryTriggerInteraction.Ignore);
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	[Token(Token = "0x6000266")]
	[Address(RVA = "0x1A4F334", Offset = "0x1A4B334", Length = "0x478")]
	private unsafe static void _0024YabRqe()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v78 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		bool flag = obj3 == null;
		System.__Canon _Canon = null;
		bool flag4 = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v83 @ X19_v3 (UnityEngine.Object)+50]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v83 @ X19_v3 (UnityEngine.Object)+50]
			bool flag2 = (nint)0 == 0;
			_Canon = null;
			if (!flag2)
			{
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [3CD5130]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v305 @ X8_v26+126]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v305 @ X8_v26+126]
				if ((nint)0 == 0)
				{
					goto IL_0180;
				}
				// not recovered: Unmanaged memory load: [v305 @ X8_v26+90]
				object obj9 = (nint)0 + (nint)8;
				bool flag3 = flag4;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v442 @ X10_v41-8]
					object obj10 = 0 - obj7;
					// not recovered: Unmanaged memory load: [v442 @ X10_v41-8]
					if (0 == (nint)obj7)
					{
						break;
					}
					obj8--;
					obj10 = obj8 - 1;
					bool flag5 = obj10 == null;
					obj7 = obj9 + 16;
					flag4 = (nint)obj8 != 1;
					flag3 = flag4;
					obj9 = obj7;
					if (flag4)
					{
						continue;
					}
					goto IL_0180;
				}
				object obj11 = obj6 + obj9;
				object obj12 = obj11 + 304;
				flag4 = flag3;
				obj7 = obj9;
				goto IL_0a01;
			}
		}
		goto IL_077b;
		IL_091a:
		// not recovered: Method not found @186D9C8
		object obj13 = 0;
		goto IL_0c57;
		IL_0be8:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0789:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0797;
		IL_0797:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_07a5;
		IL_07a5:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_07b3;
		IL_07b3:
		NullReferenceException ex4 = new NullReferenceException();
		object obj14 = default;
		OutOfMemoryException ex6 = default;
		NullReferenceException ex5;
		if ((nint)_Canon == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj14 = 1;
		}
		else
		{
			bool flag6 = (nint)_Canon != 1;
			ex5 = ex4;
			if (flag6)
			{
				goto IL_0be8;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj15 = default;
			ex6 = (OutOfMemoryException)obj15;
		}
		goto IL_0851;
		IL_073b:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_0749;
		IL_0180:
		// not recovered: Method not found @186D9C8
		obj13 = 0;
		goto IL_0a01;
		IL_0a01:
		// not recovered: Unmanaged memory load: [v511 @ X0_v45+8]
		_Canon = (System.__Canon)0;
		// not recovered: Indirect call: [v511 @ X0_v45] (should have been resolved before IL gen)
		object obj16 = default;
		if (obj16 == null)
		{
			goto IL_073b;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj19 = 0;
		// not recovered: Unmanaged memory load: [3CD8298]
		object obj20 = 0;
		System.__Canon value = null;
		object obj21 = 0;
		object obj22 = obj16;
		object obj29 = default;
		object obj30 = default;
		object obj31 = default;
		UnityEngine.Object obj37 = default;
		Vector3 _ = default;
		while (true)
		{
			object obj23 = obj22;
			// not recovered: Unmanaged memory load: [v622 @ X8_v34+126]
			object obj24 = 0;
			// not recovered: Unmanaged memory load: [v622 @ X8_v34+126]
			if ((nint)0 == 0)
			{
				goto IL_02b6;
			}
			// not recovered: Unmanaged memory load: [v622 @ X8_v34+90]
			object obj25 = (nint)0 + (nint)8;
			bool flag7 = flag4;
			object obj7;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v738 @ X10_v36-8]
				object obj10 = 0 - obj17;
				// not recovered: Unmanaged memory load: [v738 @ X10_v36-8]
				if (0 == (nint)obj17)
				{
					break;
				}
				obj24--;
				obj10 = obj24 - 1;
				bool flag5 = obj10 == null;
				obj7 = obj25 + 16;
				flag4 = (nint)obj24 != 1;
				flag7 = flag4;
				obj25 = obj7;
				if (flag4)
				{
					continue;
				}
				goto IL_02b6;
			}
			object obj26 = obj23 + obj25;
			object obj27 = obj26 + 304;
			flag4 = flag7;
			obj7 = obj25;
			goto IL_0a79;
			IL_0a79:
			// not recovered: Unmanaged memory load: [v764 @ X0_v55+8]
			_Canon = (System.__Canon)0;
			// not recovered: Indirect call: [v764 @ X0_v55] (should have been resolved before IL gen)
			object obj28 = obj29 & 1;
			bool flag8 = obj28 == null;
			obj30 = (object)(&obj31);
			ex6 = null;
			obj14 = 0;
			if (flag8)
			{
				break;
			}
			if (obj16 == null)
			{
				goto IL_0749;
			}
			object obj32 = obj16;
			// not recovered: Unmanaged memory load: [v794 @ X8_v37+126]
			object obj33 = 0;
			// not recovered: Unmanaged memory load: [v794 @ X8_v37+126]
			if ((nint)0 == 0)
			{
				goto IL_03eb;
			}
			// not recovered: Unmanaged memory load: [v794 @ X8_v37+90]
			object obj34 = (nint)0 + (nint)8;
			bool flag9 = flag4;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v896 @ X10_v31-8]
				object obj10 = 0 - obj18;
				// not recovered: Unmanaged memory load: [v896 @ X10_v31-8]
				if (0 == (nint)obj18)
				{
					break;
				}
				obj33--;
				obj10 = obj33 - 1;
				bool flag5 = obj10 == null;
				obj7 = obj34 + 16;
				flag4 = (nint)obj33 != 1;
				flag9 = flag4;
				obj34 = obj7;
				if (flag4)
				{
					continue;
				}
				goto IL_03eb;
			}
			object obj35 = obj32 + obj34;
			object obj36 = obj35 + 304;
			flag4 = flag9;
			obj7 = obj34;
			goto IL_0b14;
			IL_0b14:
			// not recovered: Indirect call: [v932 @ X0_v58] (should have been resolved before IL gen)
			bool flag10 = obj37;
			bool flag11 = !flag10;
			_Canon = null;
			if (!flag11)
			{
				bool flag12 = (object)obj37 == null;
				_Canon = null;
				if (flag12)
				{
					goto IL_0757;
				}
				// not recovered: Unmanaged memory load: [v936 @ X0_v60 (UnityEngine.Object)+38]
				bool flag13 = (UnityEngine.Object)0;
				bool flag14 = !flag13;
				_Canon = null;
				if (!flag14)
				{
					// not recovered: Unmanaged memory load: [v936 @ X0_v60 (UnityEngine.Object)+20]
					bool flag15 = (nint)0 == 0;
					object obj38 = !flag15;
					_Canon = null;
					if (obj38 != null)
					{
						object obj39 = obj19;
						bool flag16 = obj21 == null;
						object obj40 = !flag16;
						if (obj40 == null)
						{
							obj21 = 1;
						}
						// not recovered: Unmanaged memory load: [v965 @ X0_v73+98]
						object obj41 = 0;
						// not recovered: Unmanaged memory load: [v359 @ X8_v43+98]
						bool flag17 = (nint)0 == 0;
						obj30 = (object)(&obj31);
						ex6 = null;
						obj14 = 0;
						_Canon = null;
						if (flag17)
						{
							goto IL_0789;
						}
						// not recovered: Unmanaged memory load: [v936 @ X0_v60 (UnityEngine.Object)+20]
						_Canon = (System.__Canon)0;
						// not recovered: Unmanaged memory load: [v359 @ X8_v43+98]
						nint num = 0;
						// not recovered: Unmanaged memory load: [v936 @ X0_v60 (UnityEngine.Object)+20]
						bool flag18 = ((Dictionary<System.__Canon, System.__Canon>)num).TryGetValue((System.__Canon)0, out value);
						bool flag19 = !flag18;
						obj13 = (object)(&value);
						if (!flag19)
						{
							bool flag20 = value == null;
							obj30 = (object)(&obj31);
							ex6 = null;
							obj14 = 0;
							obj13 = (object)(&value);
							if (flag20)
							{
								goto IL_0797;
							}
							// not recovered: Unmanaged memory load: [v317 @ stack_-38_v13 (System.__Canon)+F0]
							bool flag5 = (nint)0 == 0;
							// not recovered: Unmanaged memory load: [v317 @ stack_-38_v13 (System.__Canon)+F0]
							flag4 = (nint)0 <= (nint)0;
							obj13 = (object)(&value);
							// not recovered: Unmanaged memory load: [v317 @ stack_-38_v13 (System.__Canon)+F0]
							object obj10 = 0;
							if (!flag4)
							{
								// not recovered: Unmanaged memory load: [v936 @ X0_v60 (UnityEngine.Object)+38]
								bool flag21 = (nint)0 == 0;
								obj30 = (object)(&obj31);
								ex6 = null;
								obj14 = 0;
								obj13 = (object)(&value);
								if (flag21)
								{
									goto IL_07a5;
								}
								// not recovered: Unmanaged memory load: [v936 @ X0_v60 (UnityEngine.Object)+38]
								Vector3 position = ((Transform)0).position;
								bool flag22 = _0024PTljdJ((RemotePlayer)obj37, _);
								bool flag23 = !flag22;
								object obj42 = !flag23;
								obj13 = (object)(&value);
								// not recovered: Unmanaged memory load: [v317 @ stack_-38_v13 (System.__Canon)+F0]
								obj10 = 0;
								_Canon = null;
								if (obj42 == null)
								{
									bool flag24 = value == null;
									obj30 = (object)(&obj31);
									ex6 = null;
									obj14 = 0;
									obj13 = (object)(&value);
									_Canon = null;
									if (flag24)
									{
										goto IL_07b3;
									}
									int num2 = 0;
									obj13 = (object)(&value);
									// not recovered: Unmanaged memory load: [v317 @ stack_-38_v13 (System.__Canon)+F0]
									obj10 = 0;
									_Canon = null;
								}
							}
						}
					}
				}
			}
			bool flag25 = obj16 == null;
			object obj43 = !flag25;
			obj22 = obj16;
			if (obj43 != null)
			{
				continue;
			}
			goto IL_073b;
			IL_03eb:
			// not recovered: Method not found @186D9C8
			obj13 = 0;
			goto IL_0b14;
			IL_02b6:
			// not recovered: Method not found @186D9C8
			obj13 = 0;
			goto IL_0a79;
		}
		goto IL_0851;
		IL_0851:
		object obj44 = obj30;
		if (obj30 == null)
		{
			goto IL_0c0b;
		}
		object obj45 = obj44;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj46 = 0;
		// not recovered: Unmanaged memory load: [v799 @ X8_v15+126]
		object obj47 = 0;
		// not recovered: Unmanaged memory load: [v799 @ X8_v15+126]
		if ((nint)0 == 0)
		{
			goto IL_091a;
		}
		// not recovered: Unmanaged memory load: [v799 @ X8_v15+90]
		object obj48 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v917 @ X10_v12-8]
			if (0 == (nint)obj46)
			{
				break;
			}
			obj47--;
			obj48 += 16;
			if ((nint)obj47 != 1)
			{
				continue;
			}
			goto IL_091a;
		}
		object obj49 = obj45 + obj48;
		object obj50 = obj49 + 304;
		goto IL_0c57;
		IL_077b:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_0789;
		IL_0749:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_0757;
		IL_0c0b:
		bool flag26 = ex6 == null;
		object obj51 = !flag26;
		if (obj51 == null)
		{
			bool flag27 = obj14 == null;
			object obj52 = !flag27;
			OutOfMemoryException ex10 = ex6;
			if (obj52 == null)
			{
				return;
			}
		}
		else
		{
			OutOfMemoryException ex10 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex11 = default;
		ex5 = ex11;
		goto IL_0be8;
		IL_0c57:
		// not recovered: Unmanaged memory load: [v941 @ X0_v23+8]
		_Canon = (System.__Canon)0;
		// not recovered: Indirect call: [v941 @ X0_v23] (should have been resolved before IL gen)
		goto IL_0c0b;
		IL_0757:
		NullReferenceException ex12 = new NullReferenceException();
		obj30 = (object)(&obj31);
		ex6 = null;
		obj14 = 0;
		goto IL_077b;
	}

	[Token(Token = "0x6000267")]
	[Address(RVA = "0x1A57278", Offset = "0x1A53278", Length = "0x13C")]
	private static bool _0024CJoJlL(List<Vector4> _1, int _2, int _3)
	{
		if (_1 != null)
		{
			Vector4 vector = _1[_2];
			object obj = _3 + _2;
			bool flag = (nint)obj < 0;
			object obj2 = obj ^ obj;
			object obj3 = obj & obj2;
			bool flag2 = (nint)obj3 < 0;
			bool flag3 = flag == flag2;
			object obj4 = !flag3;
			object obj5 = ~obj4;
			if (obj5 == null)
			{
				obj++;
			}
			int index = obj >> 1;
			Vector4 vector2 = _1[index];
			Vector4 vector3 = _1[_3];
			object obj7 = default;
			object obj6 = obj7 - obj7;
			object obj8 = obj7 - obj7;
			object obj9 = obj6 + obj8;
			double num = (double)obj6 / (double)obj9;
			bool flag4 = num < 0.0;
			double num3 = default;
			double num2 = num3;
			double num4 = 0.0;
			if (!flag4)
			{
				bool flag5 = !(num > 1.0);
				num2 = 1.0;
				num4 = num;
				if (!flag5)
				{
					num2 = 1.0;
					num4 = 1.0;
				}
			}
			double num5 = num3 - num3;
			double num6 = num5 * num4;
			double num7 = num3 + num6;
			Vector3 gravity = Physics.gravity;
			double num8 = num3 - num7;
			double num9 = num2 * -0.5;
			double num10 = (double)obj6 * num9;
			double num11 = (double)obj8 * num10;
			double num12 = num11;
			// not recovered: Unmanaged memory load: [A1DF3C]
			double num13 = num12 * 0.0;
			double num14 = num8 - num13;
			return num14 < 0.0;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000268")]
	[Address(RVA = "0x1A568BC", Offset = "0x1A528BC", Length = "0x374")]
	private static void _0024ofVvgZ(RemotePlayer _1, _0024MmuTVa _2, Vector3 _3, float _4, float _5, bool _6)
	{
		// not recovered: Unmanaged memory load: [3F8F985]
		List<Vector4> list = (List<Vector4>)0;
		float num = _4 - 6f;
		bool flag = num < 0f;
		bool flag2 = num == 0f;
		int num2 = (double)_4 ^ 6.0;
		int num3 = _4 ^ num;
		int num4 = num2 & num3;
		bool flag3 = num4 < 0;
		float num6;
		object obj4;
		object obj5 = default;
		double num11;
		double num12 = default;
		double num13;
		bool flag10;
		double num14;
		int num15;
		double num16;
		float num17;
		double num18;
		float num19;
		double num20;
		bool flag11;
		List<Vector4> list2;
		double num21;
		List<Vector4> list3;
		object obj12;
		object obj13 = default;
		float num22;
		object obj14;
		double num23;
		int num24;
		double num25;
		float num26;
		NullReferenceException ex;
		double num5;
		float num10;
		bool flag9;
		bool flag8;
		int num9;
		int num8;
		int num7;
		bool flag7;
		bool flag22;
		bool flag5 = default;
		if (!((double)_4 > 6.0))
		{
			bool flag4 = !flag5;
			object obj = !flag4;
			if (obj == null)
			{
				// not recovered: Unmanaged memory load: [3CD60A8]
				object obj2 = 0;
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v90 @ X0_v27+DC]
				list = (List<Vector4>)0;
				if (!_0024xqmYwJ(_2))
				{
					bool flag6 = _2 == null;
					num5 = 0.0;
					num6 = _4;
					obj4 = obj5;
					flag7 = flag3;
					num7 = num4;
					num8 = num3;
					num9 = num2;
					flag8 = flag2;
					flag9 = flag;
					num10 = num;
					num11 = num12;
					num13 = 6.0;
					flag10 = flag5;
					num14 = num12;
					num15 = 66646016;
					num16 = _4;
					num17 = _5;
					if (!flag6)
					{
						num18 = (double)_5 - (double)_2._0024MAfaHi;
						num = (float)num18 - 5f;
						flag = num18 < 5.0;
						flag2 = num == 0f;
						num2 = num18 ^ 5.0;
						num3 = num18 ^ (double)num;
						num4 = num2 & num3;
						flag3 = num4 < 0;
						num19 = _4;
						num20 = 5.0;
						flag11 = flag5;
						if (!flag)
						{
							bool flag12 = (object)_1 == null;
							num5 = 0.0;
							num6 = _4;
							obj4 = obj5;
							flag7 = flag3;
							num7 = num4;
							num8 = num3;
							num9 = num2;
							flag8 = flag2;
							flag9 = flag;
							num10 = num;
							num11 = 5.0;
							num13 = num18;
							flag10 = flag5;
							num14 = num12;
							num15 = 66646016;
							num16 = _4;
							num17 = _5;
							if (flag12)
							{
								goto IL_094a;
							}
							flag11 = (byte)(int)_1.Id != 0;
							bool flag13 = _0024RcjOSv._0024csWoWS(_1.Id);
							bool flag14 = !flag13;
							object obj6 = !flag14;
							num19 = _4;
							num20 = 5.0;
							if (obj6 == null)
							{
								// not recovered: Unmanaged memory load: [3CD48B0]
								object obj7 = 0;
								flag11 = (byte)(int)_1.Id != 0;
								object obj8 = obj7;
								// not recovered: Unmanaged memory load: [v504 @ X0_v35+DC]
								list = (List<Vector4>)0;
								bool flag15 = WarNet._0024GBSkKC(_1.Id);
								bool flag16 = !flag15;
								object obj9 = !flag16;
								num19 = _4;
								num20 = 5.0;
								if (obj9 == null)
								{
									bool flag17 = Vehicles._0024RicGkI(_3, 9f);
									bool flag18 = !flag17;
									object obj10 = !flag18;
									num19 = 9f;
									num20 = num12;
									num18 = (double)_3;
									if (obj10 == null)
									{
										bool flag19 = _2._0024BqaEbo == null;
										num5 = 0.0;
										num6 = 9f;
										obj4 = obj5;
										flag7 = flag3;
										num7 = num4;
										num8 = num3;
										num9 = num2;
										flag8 = flag2;
										flag9 = flag;
										num10 = num;
										num11 = num12;
										num13 = (double)_3;
										flag10 = (byte)(int)_1.Id != 0;
										num14 = num12;
										num15 = 66646016;
										num16 = _4;
										num17 = _5;
										if (!flag19)
										{
											// not recovered: Unmanaged memory load: [3CD6140]
											object obj11 = 0;
											// not recovered: Method not found @1A581CC
											list = ((!_0024PTljdJ(_1, _3)) ? null : ((List<Vector4>)(_2._0024DgfXEd + 1)));
											list2 = _2._0024BqaEbo;
											_2._0024DgfXEd = (int)list;
											bool flag20 = _2._0024BqaEbo == null;
											num5 = 0.0;
											num6 = _5;
											obj4 = obj5;
											flag7 = flag3;
											num7 = num4;
											num8 = num3;
											num9 = num2;
											flag8 = flag2;
											flag9 = flag;
											num10 = num;
											num11 = num12;
											num13 = (double)_3;
											flag10 = flag11;
											num14 = num12;
											num15 = 66646016;
											num16 = _4;
											num17 = _5;
											if (!flag20)
											{
												num21 = (double)_3;
												while (true)
												{
													// not recovered: Unmanaged memory load: [v418 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
													list3 = (List<Vector4>)0;
													// not recovered: Unmanaged memory load: [v418 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
													bool flag21 = (nint)0 < (nint)3;
													obj12 = obj13;
													num5 = 0.0;
													num22 = _5;
													obj14 = obj5;
													num23 = num12;
													num24 = 66646016;
													num25 = 2.0;
													num26 = _5;
													if (flag21)
													{
														break;
													}
													Vector4 vector = list2[1];
													num13 = (double)_5 - (double)_5;
													num10 = (float)num13 - 2f;
													flag9 = num10 < 0f;
													flag8 = num10 == 0f;
													num9 = num13 ^ 2.0;
													num8 = num13 ^ (double)num10;
													num7 = num9 & num8;
													flag7 = num7 < 0;
													flag22 = num13 < 2.0;
													num5 = 0.0;
													flag5 = false;
													num6 = _5;
													obj4 = obj5;
													num11 = num12;
													ex = (NullReferenceException)(object)_2._0024BqaEbo;
													flag10 = flag11;
													// not recovered: Unmanaged memory load: [v418 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
													list = (List<Vector4>)0;
													num14 = num12;
													num15 = 66646016;
													num16 = 2.0;
													num17 = _5;
													if (!flag22)
													{
														bool flag23 = _2._0024BqaEbo == null;
														num5 = 0.0;
														flag5 = false;
														num6 = _5;
														obj4 = obj5;
														num11 = num12;
														flag10 = flag11;
														// not recovered: Unmanaged memory load: [v418 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
														list = (List<Vector4>)0;
														num14 = num12;
														num15 = 66646016;
														num16 = 2.0;
														num17 = _5;
														if (!flag23)
														{
															_2._0024BqaEbo.RemoveAt(0);
															list2 = _2._0024BqaEbo;
															bool flag24 = _2._0024BqaEbo == null;
															object obj15 = !flag24;
															num5 = 0.0;
															flag5 = false;
															num6 = _5;
															obj4 = obj5;
															num11 = num12;
															flag10 = flag11;
															// not recovered: Unmanaged memory load: [v418 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
															list = (List<Vector4>)0;
															num14 = num12;
															num15 = 66646016;
															num16 = 2.0;
															num17 = _5;
															num21 = num13;
															if (obj15 != null)
															{
																continue;
															}
														}
														goto IL_094a;
													}
													goto IL_0958;
												}
												goto IL_09cd;
											}
										}
										goto IL_094a;
									}
								}
							}
						}
						goto IL_0165;
					}
					goto IL_094a;
				}
			}
		}
		bool flag25 = _2 == null;
		num19 = _4;
		num20 = num12;
		num18 = 6.0;
		flag11 = flag5;
		num5 = 0.0;
		num6 = _4;
		obj4 = obj5;
		flag7 = flag3;
		num7 = num4;
		num8 = num3;
		num9 = num2;
		flag8 = flag2;
		flag9 = flag;
		num10 = num;
		num11 = num12;
		num13 = 6.0;
		flag10 = flag5;
		num14 = num12;
		num15 = 66646016;
		num16 = _4;
		num17 = _5;
		if (!flag25)
		{
			goto IL_0165;
		}
		goto IL_094a;
		IL_0c9e:
		list = _2._0024BqaEbo;
		bool flag26 = _2._0024BqaEbo == null;
		obj13 = obj12;
		num6 = 2f;
		obj4 = obj14;
		num13 = num21;
		num15 = num24;
		num16 = num25;
		bool flag28;
		if (!flag26)
		{
			bool flag27 = !flag28;
			// not recovered: Unmanaged memory load: [v248 @ X8_v13 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+1C]
			object obj16 = (nint)0 + (nint)1;
			_ = 0;
			_2._0024DgfXEd = 0;
			_2._0024Fbhvuo = -1f;
			object obj17 = !flag27;
			object obj18 = ~obj17;
			int _7 = ((obj18 != null) ? 87 : (87 + 1));
			string _8 = _0024heeIMv._0024GSIWlx(_7);
			_0024FhlyUt(_1.Id, _2, 2, _8);
			return;
		}
		goto IL_094a;
		IL_0165:
		list = _2._0024BqaEbo;
		bool flag29 = _2._0024BqaEbo == null;
		num5 = 0.0;
		num6 = num19;
		obj4 = obj5;
		flag7 = flag3;
		num7 = num4;
		num8 = num3;
		num9 = num2;
		flag8 = flag2;
		flag9 = flag;
		num10 = num;
		num11 = num20;
		num13 = num18;
		flag10 = flag11;
		num14 = num12;
		num15 = 66646016;
		num16 = _4;
		num17 = _5;
		if (!flag29)
		{
			// not recovered: Unmanaged memory load: [v248 @ X8_v13 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+1C]
			object obj19 = (nint)0 + (nint)1;
			_ = 0;
			_2._0024DgfXEd = 0;
			return;
		}
		goto IL_094a;
		IL_094a:
		ex = new NullReferenceException();
		goto IL_0958;
		IL_0958:
		bool flag30 = ex == null;
		obj12 = obj13;
		num22 = num6;
		obj14 = obj4;
		num21 = num13;
		list2 = (List<Vector4>)(object)ex;
		flag11 = flag10;
		list3 = list;
		num23 = num14;
		num24 = num15;
		num25 = num16;
		num26 = num17;
		if (flag30)
		{
			goto IL_094a;
		}
		goto IL_09cd;
		IL_09cd:
		Vector4 vector2 = list2[0];
		num17 = num26 - num22;
		if ((double)num17 < 2.0)
		{
			return;
		}
		num14 = num11 - num23;
		double num27 = num14 - 3.0;
		flag9 = num27 < 0.0;
		flag8 = num27 == 0.0;
		num9 = num14 ^ 3.0;
		num8 = num14 ^ num27;
		num7 = num9 & num8;
		flag7 = num7 < 0;
		if (num14 < 3.0)
		{
			double num28 = (double)_3 - num21;
			object obj20 = obj5 - obj14;
			// not recovered: Method not found @1A58234
			num21 = num28 / (double)num17;
			double num29 = num21 - 14.0;
			flag9 = num29 < 0.0;
			flag8 = num29 == 0.0;
			num9 = num21 ^ 14.0;
			num8 = num21 ^ num29;
			num7 = num9 & num8;
			flag7 = num7 < 0;
			bool flag31 = flag9 == flag7;
			object obj21 = !flag31;
			flag22 = (byte)((obj21 | flag8) ? 1 : 0) != 0;
			flag28 = flag22;
			obj12 = obj20;
			num10 = (float)num29;
			num11 = 14.0;
		}
		else
		{
			flag28 = true;
			num10 = (float)num27;
			num11 = 3.0;
		}
		List<Vector4> list4 = _2._0024BqaEbo;
		bool flag32 = _2._0024BqaEbo == null;
		obj13 = obj12;
		flag5 = false;
		num6 = 2f;
		obj4 = obj14;
		num13 = num21;
		flag10 = flag11;
		list = list3;
		num15 = num24;
		num16 = num25;
		if (flag32)
		{
			goto IL_094a;
		}
		// not recovered: Unmanaged memory load: [v232 @ X0_v6 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
		flag10 = (byte)(-1) != 0;
		num10 = (float)(flag10 ? 1 : 0) - 4f;
		flag9 = num10 < 0f;
		flag8 = num10 == 0f;
		num9 = (flag10 ? 1 : 0) ^ 4;
		num8 = ((flag10 ^ num10) ? 1 : 0);
		num7 = num9 & num8;
		flag7 = num7 < 0;
		flag22 = (flag10 ? 1 : 0) >= 4;
		flag5 = false;
		if (flag22)
		{
			double num30 = num14 - 8.0;
			flag9 = num30 < 0.0;
			flag8 = num30 == 0.0;
			num9 = num14 ^ 8.0;
			num8 = num14 ^ num30;
			num7 = num9 & num8;
			flag7 = num7 < 0;
			flag22 = !(num14 < 8.0);
			flag5 = false;
			num10 = (float)num30;
			num21 = 8.0;
			if (!flag22)
			{
				num10 = (float)_2._0024DgfXEd - (float)(flag10 ? 1 : 0);
				flag9 = num10 < 0f;
				flag8 = num10 == 0f;
				num9 = _2._0024DgfXEd ^ (flag10 ? 1 : 0);
				num8 = _2._0024DgfXEd ^ num10;
				num7 = num9 & num8;
				flag7 = num7 < 0;
				flag22 = _2._0024DgfXEd <= (flag10 ? 1 : 0);
				flag5 = false;
				num21 = 8.0;
				if (!flag22)
				{
					bool flag33 = _0024CJoJlL(_2._0024BqaEbo, 0, flag10 ? 1 : 0);
					bool flag34 = !flag33;
					num21 = 8.0;
					if (!flag34)
					{
						num24 = (flag10 ? 1 : 0) >> 1;
						bool flag35 = _0024CJoJlL(_2._0024BqaEbo, 0, num24);
						bool flag36 = !flag35;
						num21 = 8.0;
						if (!flag36)
						{
							bool flag37 = _0024CJoJlL(_2._0024BqaEbo, num24, flag10 ? 1 : 0);
							bool flag38 = !flag37;
							object obj22 = !flag38;
							num21 = 8.0;
							if (obj22 == null)
							{
								object obj23 = (flag28 ? 1 : 0) ^ 1;
								object obj24 = obj23 & 1;
								if (obj24 == null)
								{
									return;
								}
								num21 = 8.0;
							}
							goto IL_0c9e;
						}
					}
				}
			}
		}
		bool flag39 = !flag28;
		object obj25 = !flag39;
		if (obj25 == null)
		{
			goto IL_0c9e;
		}
	}

	[Token(Token = "0x6000269")]
	[Address(RVA = "0x1A56434", Offset = "0x1A52434", Length = "0x188")]
	private static void _0024TVkEou(RemotePlayer _1, _0024MmuTVa _2, Vector3 _3, float _4, bool _5)
	{
		bool flag = !_5;
		object obj = !flag;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [A1D920]
			if (!Physics.CheckSphere(_3, 0f, 513, QueryTriggerInteraction.Ignore))
			{
				float num = default;
				if (_2._0024Fbhvuo < 0f)
				{
					_2._0024Fbhvuo = _4;
					_2._0024ZQSKBR = num;
					return;
				}
				float num2 = _4 - _2._0024Fbhvuo;
				if (!((double)num2 < 3.5))
				{
					_2._0024Fbhvuo = _4;
					_2._0024ZQSKBR = num;
					double num3 = (double)_2._0024ZQSKBR + -8.0;
					if (!((double)num < num3))
					{
						string _6 = _0024heeIMv._0024GSIWlx(88);
						_0024FhlyUt(_1.Id, _2, 3, _6);
					}
				}
				return;
			}
		}
		_2._0024Fbhvuo = -1f;
	}

	[Token(Token = "0x600026A")]
	[Address(RVA = "0x1A565BC", Offset = "0x1A525BC", Length = "0x198")]
	private static void _0024iSDeVJ(RemotePlayer _1, _0024MmuTVa _2, float _3, float _4, bool _5)
	{
		float num = _3 - 11f;
		if ((double)_3 < 11.0)
		{
			return;
		}
		bool flag = !_5;
		object obj = !flag;
		if (obj != null)
		{
			return;
		}
		bool flag2 = _2 == null;
		float num2 = 11f;
		bool flag3 = _5;
		object obj2 = 66646016;
		double num3 = _3;
		bool flag6;
		object obj3;
		float num4;
		Queue<float> queue2;
		double num5;
		NullReferenceException ex;
		bool flag8;
		if (!flag2)
		{
			bool flag4 = _2._0024UuqLes == null;
			num2 = 11f;
			flag3 = _5;
			obj2 = 66646016;
			num3 = _3;
			if (!flag4)
			{
				_2._0024UuqLes.Enqueue(_4);
				Queue<float> queue = _2._0024UuqLes;
				bool flag5 = _2._0024UuqLes == null;
				num2 = _4;
				flag3 = _5;
				obj2 = 66646016;
				num3 = _3;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [3CD6DF0]
					flag6 = false;
					// not recovered: Unmanaged memory load: [3CD6DE0]
					obj3 = 0;
					num4 = _4;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v241 @ X0_v18 (System.Collections.Generic.Queue`1<System.Single>)+20]
						bool flag7 = (nint)0 < (nint)1;
						queue2 = queue;
						num5 = 25.0;
						if (flag7)
						{
							break;
						}
						float num6 = queue.Peek();
						num2 = _4 - num6;
						num = num2 - 25f;
						flag8 = num < 0f;
						bool flag9 = !((double)num2 > 25.0);
						ex = (NullReferenceException)(object)_2._0024UuqLes;
						flag3 = flag6;
						obj2 = obj3;
						num3 = 25.0;
						if (!flag9)
						{
							bool flag10 = _2._0024UuqLes == null;
							flag3 = flag6;
							obj2 = obj3;
							num3 = 25.0;
							if (!flag10)
							{
								num2 = _2._0024UuqLes.Dequeue();
								queue = _2._0024UuqLes;
								bool flag11 = _2._0024UuqLes == null;
								object obj4 = !flag11;
								flag3 = flag6;
								obj2 = obj3;
								num3 = 25.0;
								num4 = num2;
								if (obj4 != null)
								{
									continue;
								}
							}
							goto IL_0292;
						}
						goto IL_02a0;
					}
					goto IL_02e5;
				}
			}
		}
		goto IL_0292;
		IL_02a0:
		bool flag12 = ex == null;
		num4 = num2;
		queue2 = (Queue<float>)(object)ex;
		flag6 = flag3;
		obj3 = obj2;
		num5 = num3;
		if (flag12)
		{
			goto IL_0292;
		}
		goto IL_02e5;
		IL_0292:
		ex = new NullReferenceException();
		goto IL_02a0;
		IL_02e5:
		// not recovered: Unmanaged memory load: [v87 @ X0_v3 (System.Collections.Generic.Queue`1<System.Single>)+20]
		num = 0f - 4f;
		flag8 = num < 0f;
		// not recovered: Unmanaged memory load: [v87 @ X0_v3 (System.Collections.Generic.Queue`1<System.Single>)+20]
		if ((nint)0 >= (nint)4)
		{
			queue2.Clear();
			bool flag13 = (object)_1 == null;
			num2 = num4;
			flag3 = flag6;
			obj2 = obj3;
			num3 = num5;
			if (!flag13)
			{
				string _6 = _0024heeIMv._0024GSIWlx(89);
				_0024FhlyUt(_1.Id, _2, 3, _6);
				return;
			}
			goto IL_0292;
		}
	}

	[Token(Token = "0x600026B")]
	[Address(RVA = "0x1A56754", Offset = "0x1A52754", Length = "0x168")]
	private static void _0024PSZdSw(RemotePlayer _1, _0024MmuTVa _2, Vector3 _3, bool _4)
	{
		bool flag = !_4;
		object obj = !flag;
		int num;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [A1E014]
			if (Physics.CheckSphere(_3, 0f, 1, QueryTriggerInteraction.Ignore))
			{
				num = _2._0024ovhaTF + 1;
				goto IL_0100;
			}
		}
		object obj2 = _2._0024ovhaTF - 2;
		object obj3 = ~obj2;
		num = obj2 & obj3;
		goto IL_0100;
		IL_0100:
		_2._0024ovhaTF = num;
		if (num >= 20)
		{
			_2._0024ovhaTF = 0;
			string _5 = _0024heeIMv._0024GSIWlx(90);
			_0024FhlyUt(_1.Id, _2, 3, _5);
		}
	}

	[Token(Token = "0x600026C")]
	[Address(RVA = "0x1A573B4", Offset = "0x1A533B4", Length = "0x8")]
	public _0024uJNaVh()
	{
	}

	[Token(Token = "0x600026D")]
	[Address(RVA = "0x1A573BC", Offset = "0x1A533BC", Length = "0xEE0")]
	static _0024uJNaVh()
	{
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj2 = default;
		bool flag = obj2 == null;
		object obj3 = 32;
		if (flag)
		{
			goto IL_1f12;
		}
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v56 @ X0_v3+18]
		nint num = 0;
		// not recovered: Unmanaged memory load: [v64 @ X8_v6+FC]
		object obj5 = num * 0;
		bool flag2 = (nint)obj5 < 33;
		object obj6 = !flag2;
		if (obj6 == null)
		{
			object obj7 = obj2 + 32;
			// not recovered: Unmanaged memory load: [3CD83B8]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [3CD60A8]
			object obj9 = 0;
			// not recovered: Method not found @3AE3D60
			object obj10 = obj9;
			// not recovered: Unmanaged memory load: [v177 @ X8_v11+98]
			object obj11 = 0;
			obj11 = obj2;
			object obj12 = obj9;
			// not recovered: Method not found @1833880
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj13 = default;
			bool flag3 = obj13 == null;
			obj3 = 32;
			if (flag3)
			{
				goto IL_1f12;
			}
			object obj14 = obj13;
			// not recovered: Unmanaged memory load: [v119 @ X0_v21+18]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v267 @ X8_v14+FC]
			obj5 = num2 * 0;
			bool flag4 = (nint)obj5 < 33;
			object obj15 = !flag4;
			if (obj15 == null)
			{
				// not recovered: Unmanaged memory load: [3CD83B0]
				object obj16 = 0;
				// not recovered: Unmanaged memory load: [3CD4B68]
				object obj17 = 0;
				object obj18 = obj13 + 32;
				// not recovered: Method not found @3AE3D60
				object obj19 = obj9;
				// not recovered: Unmanaged memory load: [v384 @ X8_v18+98]
				object obj20 = 0;
				// not recovered: Unmanaged memory load: [v384 @ X8_v18+98]
				object obj21 = (nint)0 + (nint)8;
				// not recovered: Method not found @1833880
				// not recovered: Unknown call target operand: "SzArrayNew"
				string text = _0024heeIMv._0024GSIWlx(91);
				string[] array = default;
				if (array != null)
				{
					bool flag5 = array.Length == 0;
					obj3 = 0;
					if (!flag5)
					{
						object obj22 = array + 32;
						obj22 = text;
						// not recovered: Method not found @1833880
						string text2 = _0024heeIMv._0024GSIWlx(92);
						// not recovered: Unmanaged memory load: [v421 @ X20_v10-8]
						object obj23 = 0 & 0xFFFFFFFEL;
						bool flag6 = obj23 == null;
						obj3 = 0;
						if (!flag6)
						{
							object obj24 = array + 40;
							obj24 = text2;
							// not recovered: Method not found @1833880
							string text3 = _0024heeIMv._0024GSIWlx(93);
							// not recovered: Unmanaged memory load: [v812 @ X20_v12-10]
							bool flag7 = (nint)0 < (nint)2;
							object obj25 = !flag7;
							// not recovered: Unmanaged memory load: [v812 @ X20_v12-10]
							object obj26 = -2;
							bool flag8 = obj26 == null;
							object obj27 = ~obj25;
							object obj28 = obj27 | flag8;
							obj3 = 0;
							if (obj28 == null)
							{
								object obj29 = array + 48;
								obj29 = text3;
								// not recovered: Method not found @1833880
								string text4 = _0024heeIMv._0024GSIWlx(94);
								// not recovered: Unmanaged memory load: [v813 @ X20_v14-18]
								object obj30 = 0 & 0xFFFFFFFCL;
								bool flag9 = obj30 == null;
								obj3 = 0;
								if (!flag9)
								{
									object obj31 = array + 56;
									obj31 = text4;
									// not recovered: Method not found @1833880
									string text5 = _0024heeIMv._0024GSIWlx(95);
									// not recovered: Unmanaged memory load: [v814 @ X20_v16-20]
									bool flag10 = (nint)0 < (nint)4;
									object obj32 = !flag10;
									// not recovered: Unmanaged memory load: [v814 @ X20_v16-20]
									object obj33 = -4;
									bool flag11 = obj33 == null;
									object obj34 = ~obj32;
									object obj35 = obj34 | flag11;
									obj3 = 0;
									if (obj35 == null)
									{
										object obj36 = array + 64;
										obj36 = text5;
										// not recovered: Method not found @1833880
										string text6 = _0024heeIMv._0024GSIWlx(96);
										// not recovered: Unmanaged memory load: [v815 @ X20_v18-28]
										bool flag12 = (nint)0 < (nint)5;
										object obj37 = !flag12;
										// not recovered: Unmanaged memory load: [v815 @ X20_v18-28]
										object obj38 = -5;
										bool flag13 = obj38 == null;
										object obj39 = ~obj37;
										object obj40 = obj39 | flag13;
										obj3 = 0;
										if (obj40 == null)
										{
											object obj41 = array + 72;
											obj41 = text6;
											// not recovered: Method not found @1833880
											string text7 = _0024heeIMv._0024GSIWlx(97);
											// not recovered: Unmanaged memory load: [v816 @ X20_v20-30]
											bool flag14 = (nint)0 < (nint)6;
											object obj42 = !flag14;
											// not recovered: Unmanaged memory load: [v816 @ X20_v20-30]
											object obj43 = -6;
											bool flag15 = obj43 == null;
											object obj44 = ~obj42;
											object obj45 = obj44 | flag15;
											obj3 = 0;
											if (obj45 == null)
											{
												object obj46 = array + 80;
												obj46 = text7;
												// not recovered: Method not found @1833880
												string text8 = _0024heeIMv._0024GSIWlx(98);
												// not recovered: Unmanaged memory load: [v817 @ X20_v22-38]
												object obj47 = 0 & 0xFFFFFFF8L;
												bool flag16 = obj47 == null;
												obj3 = 0;
												if (!flag16)
												{
													object obj48 = array + 88;
													obj48 = text8;
													// not recovered: Method not found @1833880
													string text9 = _0024heeIMv._0024GSIWlx(99);
													// not recovered: Unmanaged memory load: [v818 @ X20_v24-40]
													bool flag17 = (nint)0 < (nint)8;
													object obj49 = !flag17;
													// not recovered: Unmanaged memory load: [v818 @ X20_v24-40]
													object obj50 = -8;
													bool flag18 = obj50 == null;
													object obj51 = ~obj49;
													object obj52 = obj51 | flag18;
													obj3 = 0;
													if (obj52 == null)
													{
														object obj53 = array + 96;
														obj53 = text9;
														// not recovered: Method not found @1833880
														string text10 = _0024heeIMv._0024GSIWlx(100);
														// not recovered: Unmanaged memory load: [v819 @ X20_v26-48]
														bool flag19 = (nint)0 < (nint)9;
														object obj54 = !flag19;
														// not recovered: Unmanaged memory load: [v819 @ X20_v26-48]
														object obj55 = -9;
														bool flag20 = obj55 == null;
														object obj56 = ~obj54;
														object obj57 = obj56 | flag20;
														obj3 = 0;
														if (obj57 == null)
														{
															object obj58 = array + 104;
															obj58 = text10;
															// not recovered: Method not found @1833880
															string text11 = _0024heeIMv._0024GSIWlx(101);
															// not recovered: Unmanaged memory load: [v820 @ X20_v28-50]
															bool flag21 = (nint)0 < (nint)10;
															object obj59 = !flag21;
															// not recovered: Unmanaged memory load: [v820 @ X20_v28-50]
															object obj60 = -10;
															bool flag22 = obj60 == null;
															object obj61 = ~obj59;
															object obj62 = obj61 | flag22;
															obj3 = 0;
															if (obj62 == null)
															{
																object obj63 = array + 112;
																obj63 = text11;
																// not recovered: Method not found @1833880
																string text12 = _0024heeIMv._0024GSIWlx(102);
																// not recovered: Unmanaged memory load: [v821 @ X20_v30-58]
																bool flag23 = (nint)0 < (nint)11;
																object obj64 = !flag23;
																// not recovered: Unmanaged memory load: [v821 @ X20_v30-58]
																object obj65 = -11;
																bool flag24 = obj65 == null;
																object obj66 = ~obj64;
																object obj67 = obj66 | flag24;
																obj3 = 0;
																if (obj67 == null)
																{
																	object obj68 = array + 120;
																	obj68 = text12;
																	// not recovered: Method not found @1833880
																	string text13 = _0024heeIMv._0024GSIWlx(103);
																	// not recovered: Unmanaged memory load: [v822 @ X20_v32-60]
																	bool flag25 = (nint)0 < (nint)12;
																	object obj69 = !flag25;
																	// not recovered: Unmanaged memory load: [v822 @ X20_v32-60]
																	object obj70 = -12;
																	bool flag26 = obj70 == null;
																	object obj71 = ~obj69;
																	object obj72 = obj71 | flag26;
																	obj3 = 0;
																	if (obj72 == null)
																	{
																		object obj73 = array + 128;
																		obj73 = text13;
																		// not recovered: Method not found @1833880
																		string text14 = _0024heeIMv._0024GSIWlx(104);
																		// not recovered: Unmanaged memory load: [v823 @ X20_v34-68]
																		bool flag27 = (nint)0 < (nint)13;
																		object obj74 = !flag27;
																		// not recovered: Unmanaged memory load: [v823 @ X20_v34-68]
																		object obj75 = -13;
																		bool flag28 = obj75 == null;
																		object obj76 = ~obj74;
																		object obj77 = obj76 | flag28;
																		obj3 = 0;
																		if (obj77 == null)
																		{
																			object obj78 = array + 136;
																			obj78 = text14;
																			// not recovered: Method not found @1833880
																			string text15 = _0024heeIMv._0024GSIWlx(105);
																			// not recovered: Unmanaged memory load: [v824 @ X20_v36-70]
																			bool flag29 = (nint)0 < (nint)14;
																			object obj79 = !flag29;
																			// not recovered: Unmanaged memory load: [v824 @ X20_v36-70]
																			object obj80 = -14;
																			bool flag30 = obj80 == null;
																			object obj81 = ~obj79;
																			object obj82 = obj81 | flag30;
																			obj3 = 0;
																			if (obj82 == null)
																			{
																				object obj83 = array + 144;
																				obj83 = text15;
																				// not recovered: Method not found @1833880
																				string text16 = _0024heeIMv._0024GSIWlx(106);
																				// not recovered: Unmanaged memory load: [v825 @ X20_v38-78]
																				object obj84 = 0 & 0xFFFFFFF0L;
																				bool flag31 = obj84 == null;
																				obj3 = 0;
																				if (!flag31)
																				{
																					object obj85 = array + 152;
																					obj85 = text16;
																					// not recovered: Method not found @1833880
																					string text17 = _0024heeIMv._0024GSIWlx(107);
																					// not recovered: Unmanaged memory load: [v826 @ X20_v40-80]
																					bool flag32 = (nint)0 < (nint)16;
																					object obj86 = !flag32;
																					// not recovered: Unmanaged memory load: [v826 @ X20_v40-80]
																					object obj87 = -16;
																					bool flag33 = obj87 == null;
																					object obj88 = ~obj86;
																					object obj89 = obj88 | flag33;
																					obj3 = 0;
																					if (obj89 == null)
																					{
																						object obj90 = array + 160;
																						obj90 = text17;
																						// not recovered: Method not found @1833880
																						string text18 = _0024heeIMv._0024GSIWlx(108);
																						// not recovered: Unmanaged memory load: [v827 @ X20_v42-88]
																						bool flag34 = (nint)0 < (nint)17;
																						object obj91 = !flag34;
																						// not recovered: Unmanaged memory load: [v827 @ X20_v42-88]
																						object obj92 = -17;
																						bool flag35 = obj92 == null;
																						object obj93 = ~obj91;
																						object obj94 = obj93 | flag35;
																						obj3 = 0;
																						if (obj94 == null)
																						{
																							object obj95 = array + 168;
																							obj95 = text18;
																							// not recovered: Method not found @1833880
																							string text19 = _0024heeIMv._0024GSIWlx(109);
																							// not recovered: Unmanaged memory load: [v828 @ X20_v44-90]
																							bool flag36 = (nint)0 < (nint)18;
																							object obj96 = !flag36;
																							// not recovered: Unmanaged memory load: [v828 @ X20_v44-90]
																							object obj97 = -18;
																							bool flag37 = obj97 == null;
																							object obj98 = ~obj96;
																							object obj99 = obj98 | flag37;
																							obj3 = 0;
																							if (obj99 == null)
																							{
																								object obj100 = array + 176;
																								obj100 = text19;
																								// not recovered: Method not found @1833880
																								string text20 = _0024heeIMv._0024GSIWlx(110);
																								// not recovered: Unmanaged memory load: [v829 @ X20_v46-98]
																								bool flag38 = (nint)0 < (nint)19;
																								object obj101 = !flag38;
																								// not recovered: Unmanaged memory load: [v829 @ X20_v46-98]
																								object obj102 = -19;
																								bool flag39 = obj102 == null;
																								object obj103 = ~obj101;
																								object obj104 = obj103 | flag39;
																								obj3 = 0;
																								if (obj104 == null)
																								{
																									object obj105 = array + 184;
																									obj105 = text20;
																									// not recovered: Method not found @1833880
																									string text21 = _0024heeIMv._0024GSIWlx(111);
																									// not recovered: Unmanaged memory load: [v830 @ X20_v48-A0]
																									bool flag40 = (nint)0 < (nint)20;
																									object obj106 = !flag40;
																									// not recovered: Unmanaged memory load: [v830 @ X20_v48-A0]
																									object obj107 = -20;
																									bool flag41 = obj107 == null;
																									object obj108 = ~obj106;
																									object obj109 = obj108 | flag41;
																									obj3 = 0;
																									if (obj109 == null)
																									{
																										object obj110 = array + 192;
																										obj110 = text21;
																										// not recovered: Method not found @1833880
																										string text22 = _0024heeIMv._0024GSIWlx(112);
																										// not recovered: Unmanaged memory load: [v831 @ X20_v50-A8]
																										bool flag42 = (nint)0 < (nint)21;
																										object obj111 = !flag42;
																										// not recovered: Unmanaged memory load: [v831 @ X20_v50-A8]
																										object obj112 = -21;
																										bool flag43 = obj112 == null;
																										object obj113 = ~obj111;
																										object obj114 = obj113 | flag43;
																										obj3 = 0;
																										if (obj114 == null)
																										{
																											object obj115 = array + 200;
																											obj115 = text22;
																											// not recovered: Method not found @1833880
																											string text23 = _0024heeIMv._0024GSIWlx(113);
																											// not recovered: Unmanaged memory load: [v832 @ X20_v52-B0]
																											bool flag44 = (nint)0 < (nint)22;
																											object obj116 = !flag44;
																											// not recovered: Unmanaged memory load: [v832 @ X20_v52-B0]
																											object obj117 = -22;
																											bool flag45 = obj117 == null;
																											object obj118 = ~obj116;
																											object obj119 = obj118 | flag45;
																											obj3 = 0;
																											if (obj119 == null)
																											{
																												object obj120 = array + 208;
																												obj120 = text23;
																												// not recovered: Method not found @1833880
																												string text24 = _0024heeIMv._0024GSIWlx(114);
																												// not recovered: Unmanaged memory load: [v833 @ X20_v54-B8]
																												bool flag46 = (nint)0 < (nint)23;
																												object obj121 = !flag46;
																												// not recovered: Unmanaged memory load: [v833 @ X20_v54-B8]
																												object obj122 = -23;
																												bool flag47 = obj122 == null;
																												object obj123 = ~obj121;
																												object obj124 = obj123 | flag47;
																												obj3 = 0;
																												if (obj124 == null)
																												{
																													object obj125 = array + 216;
																													obj125 = text24;
																													// not recovered: Method not found @1833880
																													string text25 = _0024heeIMv._0024GSIWlx(115);
																													// not recovered: Unmanaged memory load: [v834 @ X20_v56-C0]
																													bool flag48 = (nint)0 < (nint)24;
																													object obj126 = !flag48;
																													// not recovered: Unmanaged memory load: [v834 @ X20_v56-C0]
																													object obj127 = -24;
																													bool flag49 = obj127 == null;
																													object obj128 = ~obj126;
																													object obj129 = obj128 | flag49;
																													obj3 = 0;
																													if (obj129 == null)
																													{
																														object obj130 = array + 224;
																														obj130 = text25;
																														// not recovered: Method not found @1833880
																														string text26 = _0024heeIMv._0024GSIWlx(116);
																														// not recovered: Unmanaged memory load: [v835 @ X20_v58-C8]
																														bool flag50 = (nint)0 < (nint)25;
																														object obj131 = !flag50;
																														// not recovered: Unmanaged memory load: [v835 @ X20_v58-C8]
																														object obj132 = -25;
																														bool flag51 = obj132 == null;
																														object obj133 = ~obj131;
																														object obj134 = obj133 | flag51;
																														obj3 = 0;
																														if (obj134 == null)
																														{
																															object obj135 = array + 232;
																															obj135 = text26;
																															// not recovered: Method not found @1833880
																															string text27 = _0024heeIMv._0024GSIWlx(117);
																															// not recovered: Unmanaged memory load: [v836 @ X20_v60-D0]
																															bool flag52 = (nint)0 < (nint)26;
																															object obj136 = !flag52;
																															// not recovered: Unmanaged memory load: [v836 @ X20_v60-D0]
																															object obj137 = -26;
																															bool flag53 = obj137 == null;
																															object obj138 = ~obj136;
																															object obj139 = obj138 | flag53;
																															obj3 = 0;
																															if (obj139 == null)
																															{
																																object obj140 = array + 240;
																																obj140 = text27;
																																// not recovered: Method not found @1833880
																																string text28 = _0024heeIMv._0024GSIWlx(118);
																																// not recovered: Unmanaged memory load: [v837 @ X20_v62-D8]
																																bool flag54 = (nint)0 < (nint)27;
																																object obj141 = !flag54;
																																// not recovered: Unmanaged memory load: [v837 @ X20_v62-D8]
																																object obj142 = -27;
																																bool flag55 = obj142 == null;
																																object obj143 = ~obj141;
																																object obj144 = obj143 | flag55;
																																obj3 = 0;
																																if (obj144 == null)
																																{
																																	object obj145 = array + 248;
																																	obj145 = text28;
																																	// not recovered: Method not found @1833880
																																	string text29 = _0024heeIMv._0024GSIWlx(119);
																																	// not recovered: Unmanaged memory load: [v245 @ X20_v64-E0]
																																	bool flag56 = (nint)0 < (nint)28;
																																	object obj146 = !flag56;
																																	// not recovered: Unmanaged memory load: [v245 @ X20_v64-E0]
																																	object obj147 = -28;
																																	bool flag57 = obj147 == null;
																																	object obj148 = ~obj146;
																																	object obj149 = obj148 | flag57;
																																	obj3 = 0;
																																	if (obj149 == null)
																																	{
																																		array[28] = text29;
																																		object obj150 = array + 256;
																																		// not recovered: Method not found @1833880
																																		string text30 = _0024heeIMv._0024GSIWlx(120);
																																		bool flag58 = array.Length < 29;
																																		object obj151 = !flag58;
																																		object obj152 = array.Length - 29;
																																		bool flag59 = obj152 == null;
																																		object obj153 = ~obj151;
																																		object obj154 = obj153 | flag59;
																																		obj3 = 0;
																																		if (obj154 == null)
																																		{
																																			array[29] = text30;
																																			object obj155 = array + 264;
																																			// not recovered: Method not found @1833880
																																			string text31 = _0024heeIMv._0024GSIWlx(121);
																																			bool flag60 = array.Length < 30;
																																			object obj156 = !flag60;
																																			object obj157 = array.Length - 30;
																																			bool flag61 = obj157 == null;
																																			object obj158 = ~obj156;
																																			object obj159 = obj158 | flag61;
																																			obj3 = 0;
																																			if (obj159 == null)
																																			{
																																				array[30] = text31;
																																				object obj160 = array + 272;
																																				// not recovered: Method not found @1833880
																																				string text32 = _0024heeIMv._0024GSIWlx(122);
																																				object obj161 = array.Length & 0xFFFFFFE0L;
																																				bool flag62 = obj161 == null;
																																				obj3 = 0;
																																				if (!flag62)
																																				{
																																					array[31] = text32;
																																					object obj162 = array + 280;
																																					// not recovered: Method not found @1833880
																																					string text33 = _0024heeIMv._0024GSIWlx(123);
																																					bool flag63 = array.Length < 32;
																																					object obj163 = !flag63;
																																					object obj164 = array.Length - 32;
																																					bool flag64 = obj164 == null;
																																					object obj165 = ~obj163;
																																					object obj166 = obj165 | flag64;
																																					obj3 = 0;
																																					if (obj166 == null)
																																					{
																																						array[32] = text33;
																																						object obj167 = array + 288;
																																						// not recovered: Method not found @1833880
																																						string[] array2 = _0024UiEzog(array);
																																						object obj168 = obj9;
																																						// not recovered: Unmanaged memory load: [v1058 @ X8_v55+98]
																																						object obj169 = 0;
																																						// not recovered: Unmanaged memory load: [v1058 @ X8_v55+98]
																																						object obj170 = (nint)0 + (nint)16;
																																						// not recovered: Method not found @1833880
																																						// not recovered: Unknown call target operand: "SzArrayNew"
																																						string text34 = _0024heeIMv._0024GSIWlx(124);
																																						string[] array3 = default;
																																						if (array3 == null)
																																						{
																																							goto IL_1f6b;
																																						}
																																						bool flag65 = array3.Length == 0;
																																						obj3 = 0;
																																						if (!flag65)
																																						{
																																							object obj171 = array3 + 32;
																																							obj171 = text34;
																																							// not recovered: Method not found @1833880
																																							string text35 = _0024heeIMv._0024GSIWlx(125);
																																							// not recovered: Unmanaged memory load: [v838 @ X20_v66-8]
																																							object obj172 = 0 & 0xFFFFFFFEL;
																																							bool flag66 = obj172 == null;
																																							obj3 = 0;
																																							if (!flag66)
																																							{
																																								object obj173 = array3 + 40;
																																								obj173 = text35;
																																								// not recovered: Method not found @1833880
																																								string text36 = _0024heeIMv._0024GSIWlx(126);
																																								// not recovered: Unmanaged memory load: [v839 @ X20_v68-10]
																																								bool flag67 = (nint)0 < (nint)2;
																																								object obj174 = !flag67;
																																								// not recovered: Unmanaged memory load: [v839 @ X20_v68-10]
																																								object obj175 = -2;
																																								bool flag68 = obj175 == null;
																																								object obj176 = ~obj174;
																																								object obj177 = obj176 | flag68;
																																								obj3 = 0;
																																								if (obj177 == null)
																																								{
																																									object obj178 = array3 + 48;
																																									obj178 = text36;
																																									// not recovered: Method not found @1833880
																																									string text37 = _0024heeIMv._0024GSIWlx(127);
																																									// not recovered: Unmanaged memory load: [v840 @ X20_v70-18]
																																									object obj179 = 0 & 0xFFFFFFFCL;
																																									bool flag69 = obj179 == null;
																																									obj3 = 0;
																																									if (!flag69)
																																									{
																																										object obj180 = array3 + 56;
																																										obj180 = text37;
																																										// not recovered: Method not found @1833880
																																										string text38 = _0024heeIMv._0024GSIWlx(128);
																																										// not recovered: Unmanaged memory load: [v841 @ X20_v72-20]
																																										bool flag70 = (nint)0 < (nint)4;
																																										object obj181 = !flag70;
																																										// not recovered: Unmanaged memory load: [v841 @ X20_v72-20]
																																										object obj182 = -4;
																																										bool flag71 = obj182 == null;
																																										object obj183 = ~obj181;
																																										object obj184 = obj183 | flag71;
																																										obj3 = 0;
																																										if (obj184 == null)
																																										{
																																											// not recovered: Unmanaged memory load: [3CD8398]
																																											object obj185 = 0;
																																											// not recovered: Unmanaged memory load: [3CD51A0]
																																											object obj186 = 0;
																																											// not recovered: Unmanaged memory load: [3CD8378]
																																											object obj187 = 0;
																																											// not recovered: Unmanaged memory load: [3CD8390]
																																											object obj188 = 0;
																																											// not recovered: Unmanaged memory load: [3CD83A8]
																																											object obj189 = 0;
																																											object obj190 = array3 + 64;
																																											obj190 = text38;
																																											// not recovered: Method not found @1833880
																																											string[] array4 = _0024UiEzog(array3);
																																											object obj191 = obj9;
																																											// not recovered: Unmanaged memory load: [v1114 @ X8_v62+98]
																																											object obj192 = 0;
																																											// not recovered: Unmanaged memory load: [v1114 @ X8_v62+98]
																																											object obj193 = (nint)0 + (nint)24;
																																											// not recovered: Method not found @1833880
																																											string _ = _0024heeIMv._0024GSIWlx(129);
																																											string text39 = _0024LysFVa(_);
																																											object obj194 = obj9;
																																											// not recovered: Unmanaged memory load: [v1124 @ X8_v64+98]
																																											object obj195 = 0;
																																											// not recovered: Unmanaged memory load: [v1124 @ X8_v64+98]
																																											object obj196 = (nint)0 + (nint)32;
																																											// not recovered: Method not found @1833880
																																											string _2 = _0024heeIMv._0024GSIWlx(130);
																																											string text40 = _0024LysFVa(_2);
																																											object obj197 = obj9;
																																											// not recovered: Unmanaged memory load: [v1134 @ X8_v66+98]
																																											object obj198 = 0;
																																											// not recovered: Unmanaged memory load: [v1134 @ X8_v66+98]
																																											object obj199 = (nint)0 + (nint)40;
																																											// not recovered: Method not found @1833880
																																											string _3 = _0024heeIMv._0024GSIWlx(131);
																																											string text41 = _0024LysFVa(_3);
																																											object obj200 = obj9;
																																											// not recovered: Unmanaged memory load: [v1144 @ X8_v68+98]
																																											object obj201 = 0;
																																											// not recovered: Unmanaged memory load: [v1144 @ X8_v68+98]
																																											object obj202 = (nint)0 + (nint)48;
																																											// not recovered: Method not found @1833880
																																											string _4 = _0024heeIMv._0024GSIWlx(132);
																																											string text42 = _0024LysFVa(_4);
																																											object obj203 = obj9;
																																											// not recovered: Unmanaged memory load: [v1154 @ X8_v70+98]
																																											object obj204 = 0;
																																											// not recovered: Unmanaged memory load: [v1154 @ X8_v70+98]
																																											object obj205 = (nint)0 + (nint)56;
																																											// not recovered: Method not found @1833880
																																											string _5 = _0024heeIMv._0024GSIWlx(133);
																																											string text43 = _0024LysFVa(_5);
																																											object obj206 = obj9;
																																											// not recovered: Unmanaged memory load: [v1164 @ X8_v72+98]
																																											object obj207 = 0;
																																											// not recovered: Unmanaged memory load: [v1164 @ X8_v72+98]
																																											object obj208 = (nint)0 + (nint)64;
																																											// not recovered: Method not found @1833880
																																											string _6 = _0024heeIMv._0024GSIWlx(134);
																																											string text44 = _0024LysFVa(_6);
																																											object obj209 = obj9;
																																											// not recovered: Unmanaged memory load: [v1174 @ X8_v74+98]
																																											object obj210 = 0;
																																											// not recovered: Unmanaged memory load: [v1174 @ X8_v74+98]
																																											object obj211 = (nint)0 + (nint)72;
																																											// not recovered: Method not found @1833880
																																											string _7 = _0024heeIMv._0024GSIWlx(135);
																																											string text45 = _0024LysFVa(_7);
																																											object obj212 = obj9;
																																											// not recovered: Unmanaged memory load: [v1184 @ X8_v76+98]
																																											object obj213 = 0;
																																											// not recovered: Unmanaged memory load: [v1184 @ X8_v76+98]
																																											object obj214 = (nint)0 + (nint)80;
																																											// not recovered: Method not found @1833880
																																											Dictionary<System.__Canon, ulong> dictionary = new Dictionary<System.__Canon, ulong>();
																																											object obj215 = obj9;
																																											// not recovered: Unmanaged memory load: [v1194 @ X8_v78+98]
																																											object obj216 = 0;
																																											// not recovered: Unmanaged memory load: [v1194 @ X8_v78+98]
																																											object obj217 = (nint)0 + (nint)88;
																																											// not recovered: Method not found @1833880
																																											Dictionary<System.__Canon, ulong> dictionary2 = new Dictionary<System.__Canon, ulong>();
																																											object obj218 = obj9;
																																											// not recovered: Unmanaged memory load: [v1204 @ X8_v80+98]
																																											object obj219 = 0;
																																											// not recovered: Unmanaged memory load: [v1204 @ X8_v80+98]
																																											object obj220 = (nint)0 + (nint)96;
																																											// not recovered: Method not found @1833880
																																											Dictionary<System.__Canon, float> dictionary3 = new Dictionary<System.__Canon, float>();
																																											object obj221 = obj9;
																																											// not recovered: Unmanaged memory load: [v1214 @ X8_v82+98]
																																											object obj222 = 0;
																																											// not recovered: Unmanaged memory load: [v1214 @ X8_v82+98]
																																											object obj223 = (nint)0 + (nint)104;
																																											// not recovered: Method not found @1833880
																																											ConcurrentQueue<System.__Canon> concurrentQueue = new ConcurrentQueue<System.__Canon>();
																																											object obj224 = obj9;
																																											// not recovered: Unmanaged memory load: [v1224 @ X8_v84+98]
																																											object obj225 = 0;
																																											// not recovered: Unmanaged memory load: [v1224 @ X8_v84+98]
																																											object obj226 = (nint)0 + (nint)112;
																																											// not recovered: Method not found @1833880
																																											Dictionary<System.__Canon, System.__Canon> dictionary4 = new Dictionary<System.__Canon, System.__Canon>();
																																											object obj227 = obj9;
																																											// not recovered: Unmanaged memory load: [v1234 @ X8_v86+98]
																																											object obj228 = 0;
																																											// not recovered: Unmanaged memory load: [v1234 @ X8_v86+98]
																																											object obj229 = (nint)0 + (nint)152;
																																											// not recovered: Method not found @1833880
																																											Queue<Vector3> queue = new Queue<Vector3>();
																																											object obj230 = obj9;
																																											// not recovered: Unmanaged memory load: [v1246 @ X8_v90+98]
																																											object obj231 = 0;
																																											// not recovered: Unmanaged memory load: [v1246 @ X8_v90+98]
																																											object obj232 = (nint)0 + (nint)160;
																																											// not recovered: Method not found @1833880
																																											// not recovered: Unmanaged memory load: [3CD48C8]
																																											object obj233 = 0;
																																											// not recovered: Unknown call target operand: "SzArrayNew"
																																											object obj234 = obj9;
																																											// not recovered: Unmanaged memory load: [v1257 @ X8_v94+98]
																																											object obj235 = 0;
																																											// not recovered: Unmanaged memory load: [v1257 @ X8_v94+98]
																																											object obj236 = (nint)0 + (nint)168;
																																											// not recovered: Method not found @1833880
																																											// not recovered: Unmanaged memory load: [3CD7F80]
																																											object obj237 = 0;
																																											HashSet<ulong> hashSet = new HashSet<ulong>();
																																											object obj238 = obj9;
																																											// not recovered: Unmanaged memory load: [v1271 @ X8_v100+98]
																																											object obj239 = 0;
																																											// not recovered: Unmanaged memory load: [v1271 @ X8_v100+98]
																																											object obj240 = (nint)0 + (nint)176;
																																											// not recovered: Method not found @1833880
																																											return;
																																										}
																																									}
																																								}
																																							}
																																						}
																																					}
																																				}
																																			}
																																		}
																																	}
																																}
																															}
																														}
																													}
																												}
																											}
																										}
																									}
																								}
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
					throw new IndexOutOfRangeException();
				}
				goto IL_1f6b;
			}
		}
		object obj241 = 10653696 + 1401;
		object obj242 = 10645504 + 675;
		// not recovered: Method not found @1833D84
		goto IL_1f5d;
		IL_1f6b:
		throw new NullReferenceException();
		IL_1f5d:
		ArgumentNullException ex = new ArgumentNullException();
		goto IL_1f6b;
		IL_1f12:
		object obj243 = 10809344 + 1;
		// not recovered: Method not found @1833D88
		goto IL_1f5d;
	}
}
