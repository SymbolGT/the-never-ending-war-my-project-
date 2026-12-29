using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using GorillaLocomotion;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

[DefaultExecutionOrder(600)]
[Token(Token = "0x2000216")]
public class WarNet : MonoBehaviour
{
	[Token(Token = "0x2000217")]
	public struct _0024MNrMsc
	{
		[Token(Token = "0x4001683")]
		[FieldOffset(Offset = "0x0")]
		public Vector3 _0024qKSOgT;

		[Token(Token = "0x4001684")]
		[FieldOffset(Offset = "0xC")]
		public Vector3 _0024NlrmtE;

		[Token(Token = "0x4001685")]
		[FieldOffset(Offset = "0x18")]
		public float _0024KhKDDc;

		[Token(Token = "0x4001686")]
		[FieldOffset(Offset = "0x20")]
		public Collider _0024XflZMH;

		[Token(Token = "0x4001687")]
		[FieldOffset(Offset = "0x28")]
		public string _0024FFngvm;

		[Token(Token = "0x4001688")]
		[FieldOffset(Offset = "0x30")]
		public bool _0024vSfRji;

		[Token(Token = "0x4001689")]
		[FieldOffset(Offset = "0x31")]
		public bool _0024bNwRhc;

		[Token(Token = "0x400168A")]
		[FieldOffset(Offset = "0x38")]
		public TestDummy _0024lmLocV;
	}

	[Token(Token = "0x2000218")]
	private class _0024VHFNzj
	{
		[Token(Token = "0x400168B")]
		[FieldOffset(Offset = "0x10")]
		public RemotePlayer _0024lOwLGO;

		[Token(Token = "0x400168C")]
		[FieldOffset(Offset = "0x18")]
		public readonly int[] _0024JYprTs;

		[Token(Token = "0x400168D")]
		[FieldOffset(Offset = "0x20")]
		public readonly Vector3[] _0024YwWuQZ;

		[Token(Token = "0x400168E")]
		[FieldOffset(Offset = "0x28")]
		public readonly Quaternion[] _0024nUejkg;

		[Token(Token = "0x400168F")]
		[FieldOffset(Offset = "0x30")]
		public readonly Vector3[] _0024hvSVIR;

		[Token(Token = "0x4001690")]
		[FieldOffset(Offset = "0x38")]
		public readonly Quaternion[] _0024MbtWQh;

		[Token(Token = "0x4001691")]
		[FieldOffset(Offset = "0x40")]
		public readonly Vector3[] _0024HsyfQr;

		[Token(Token = "0x4001692")]
		[FieldOffset(Offset = "0x48")]
		public readonly float[] _0024faTWOc;

		[Token(Token = "0x4001693")]
		[FieldOffset(Offset = "0x50")]
		public readonly float[] _0024IxlCfN;

		[Token(Token = "0x4001694")]
		[FieldOffset(Offset = "0x58")]
		public readonly float[] _0024lPYSGQ;

		[Token(Token = "0x4001695")]
		[FieldOffset(Offset = "0x60")]
		public readonly int[] _0024BQyNnk;

		[Token(Token = "0x4001696")]
		[FieldOffset(Offset = "0x68")]
		public readonly bool[] _0024yQOvLi;

		[Token(Token = "0x4001697")]
		[FieldOffset(Offset = "0x70")]
		public int _0024oBTMrg;

		[Token(Token = "0x4001698")]
		[FieldOffset(Offset = "0x74")]
		public bool _0024TbdjzT;

		[Token(Token = "0x4001699")]
		[FieldOffset(Offset = "0x78")]
		public int _0024dJskIH;

		[Token(Token = "0x400169A")]
		[FieldOffset(Offset = "0x7C")]
		public float _0024RwdoeJ;

		[Token(Token = "0x400169B")]
		[FieldOffset(Offset = "0x80")]
		public byte _0024SIuFVw;

		[Token(Token = "0x400169C")]
		[FieldOffset(Offset = "0x88")]
		public Transform _0024aDmoSp;

		[Token(Token = "0x400169D")]
		[FieldOffset(Offset = "0x90")]
		public bool _0024OFaUdM;

		[Token(Token = "0x400169E")]
		[FieldOffset(Offset = "0x98")]
		public TextMeshPro _0024qfmDQa;

		[Token(Token = "0x400169F")]
		[FieldOffset(Offset = "0xA0")]
		public bool _0024VfAjcl;

		[Token(Token = "0x40016A0")]
		[FieldOffset(Offset = "0xA4")]
		public int _0024wJvCii;

		[Token(Token = "0x40016A1")]
		[FieldOffset(Offset = "0xA8")]
		public Transform _0024KazAbq;

		[Token(Token = "0x40016A2")]
		[FieldOffset(Offset = "0xB0")]
		public float _0024BpEtlC;

		[Token(Token = "0x40016A3")]
		[FieldOffset(Offset = "0xB4")]
		public bool _0024lpNhNL;

		[Token(Token = "0x40016A4")]
		[FieldOffset(Offset = "0xB8")]
		public int _0024VUKUxk;

		[Token(Token = "0x40016A5")]
		[FieldOffset(Offset = "0xC0")]
		public readonly AudioSource[] _0024fjkdlK;

		[Token(Token = "0x40016A6")]
		[FieldOffset(Offset = "0xC8")]
		public int _0024TEpmFe;

		[Token(Token = "0x40016A7")]
		[FieldOffset(Offset = "0xD0")]
		public readonly _0024zZFFGA[] _0024qRAlAd;

		[Token(Token = "0x40016A8")]
		[FieldOffset(Offset = "0xD8")]
		public float _0024WoTBTp;

		[Token(Token = "0x40016A9")]
		[FieldOffset(Offset = "0xE0")]
		public Renderer[] _0024mobQHt;

		[Token(Token = "0x40016AA")]
		[FieldOffset(Offset = "0xE8")]
		public readonly int[] _0024HgnpmJ;

		[Token(Token = "0x40016AB")]
		[FieldOffset(Offset = "0xF0")]
		public bool _0024WIktdh;

		[Token(Token = "0x40016AC")]
		[FieldOffset(Offset = "0xF4")]
		public float _0024vzDnvD;

		[Token(Token = "0x40016AD")]
		[FieldOffset(Offset = "0xF8")]
		public bool _0024NgWvPu;

		[Token(Token = "0x40016AE")]
		[FieldOffset(Offset = "0x100")]
		public GorillaBodyRig _0024IByJIv;

		[Token(Token = "0x40016AF")]
		[FieldOffset(Offset = "0x108")]
		public Vector3 _0024QLTWBL;

		[Token(Token = "0x40016B0")]
		[FieldOffset(Offset = "0x114")]
		public Vector3 _0024SwGvJN;

		[Token(Token = "0x6001229")]
		[Address(RVA = "0x1A5829C", Offset = "0x1A5429C", Length = "0x3D0")]
		public _0024VHFNzj()
		{
			// not recovered: Unmanaged memory load: [3CD4B30]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj2 = default;
			bool flag = obj2 == null;
			object obj3 = 2;
			NullReferenceException ex = default;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [v51 @ X0_v3+18]
				bool flag2 = (nint)0 == 0;
				obj3 = obj2;
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [v51 @ X0_v3+18]
					bool flag3 = (nint)0 == 1;
					_ = 4294967295L;
					obj3 = obj2;
					if (!flag3)
					{
						// not recovered: Unmanaged memory load: [3CD4930]
						object obj4 = 0;
						// not recovered: Unmanaged memory load: [3CD4D30]
						object obj5 = 0;
						_ = 4294967295L;
						object obj6 = this + 24;
						obj6 = obj2;
						// not recovered: Method not found @1833880
						// not recovered: Unknown call target operand: "SzArrayNew"
						object obj7 = this + 32;
						object obj8 = default;
						obj7 = obj8;
						// not recovered: Method not found @1833880
						// not recovered: Unknown call target operand: "SzArrayNew"
						object obj9 = default;
						bool flag4 = obj9 == null;
						obj3 = 2;
						if (flag4)
						{
							goto IL_075f;
						}
						// not recovered: Unmanaged memory load: [v149 @ X0_v20+18]
						bool flag5 = (nint)0 == 0;
						obj3 = obj9;
						if (!flag5)
						{
							// not recovered: Unmanaged memory load: [v149 @ X0_v20+18]
							bool flag6 = (nint)0 == 1;
							// not recovered: Unmanaged memory load: [3CD4D50]
							object obj10 = 0;
							object obj11 = obj10;
							// not recovered: Unmanaged memory load: [v285 @ X9_v5+98]
							object obj12 = 0;
							obj3 = obj9;
							if (!flag6)
							{
								object obj13 = obj10;
								// not recovered: Unmanaged memory load: [v286 @ X8_v8+98]
								obj12 = 0;
								object obj14 = this + 40;
								obj14 = obj9;
								// not recovered: Method not found @1833880
								// not recovered: Unknown call target operand: "SzArrayNew"
								object obj15 = this + 48;
								object obj16 = default;
								obj15 = obj16;
								// not recovered: Method not found @1833880
								// not recovered: Unknown call target operand: "SzArrayNew"
								object obj17 = default;
								bool flag7 = obj17 == null;
								obj3 = 2;
								if (flag7)
								{
									goto IL_075f;
								}
								// not recovered: Unmanaged memory load: [v150 @ X0_v30+18]
								bool flag8 = (nint)0 == 0;
								obj3 = obj17;
								if (!flag8)
								{
									object obj18 = obj10;
									// not recovered: Unmanaged memory load: [v150 @ X0_v30+18]
									bool flag9 = (nint)0 == 1;
									// not recovered: Unmanaged memory load: [v298 @ X9_v7+98]
									obj12 = 0;
									obj3 = obj17;
									if (!flag9)
									{
										object obj19 = obj10;
										// not recovered: Unmanaged memory load: [3CD47E0]
										object obj20 = 0;
										// not recovered: Unmanaged memory load: [3CD5768]
										object obj21 = 0;
										// not recovered: Unmanaged memory load: [v300 @ X8_v11+98]
										object obj22 = 0;
										// not recovered: Unmanaged memory load: [3CD4EF8]
										object obj23 = 0;
										// not recovered: Unmanaged memory load: [3CD83D0]
										object obj24 = 0;
										obj12 = obj22;
										// not recovered: Unmanaged memory load: [3CD6AE0]
										object obj25 = 0;
										object obj26 = this + 56;
										obj26 = obj17;
										// not recovered: Method not found @1833880
										// not recovered: Unknown call target operand: "SzArrayNew"
										object obj27 = this + 64;
										object obj28 = default;
										obj27 = obj28;
										// not recovered: Method not found @1833880
										// not recovered: Unknown call target operand: "SzArrayNew"
										object obj29 = this + 72;
										object obj30 = default;
										obj29 = obj30;
										// not recovered: Method not found @1833880
										// not recovered: Unknown call target operand: "SzArrayNew"
										object obj31 = this + 80;
										object obj32 = default;
										obj31 = obj32;
										// not recovered: Method not found @1833880
										// not recovered: Unknown call target operand: "SzArrayNew"
										object obj33 = this + 88;
										object obj34 = default;
										obj33 = obj34;
										// not recovered: Method not found @1833880
										// not recovered: Unknown call target operand: "SzArrayNew"
										object obj35 = this + 96;
										object obj36 = default;
										obj35 = obj36;
										// not recovered: Method not found @1833880
										// not recovered: Unknown call target operand: "SzArrayNew"
										object obj37 = this + 104;
										object obj38 = default;
										obj37 = obj38;
										// not recovered: Method not found @1833880
										_0024oBTMrg = -1;
										_0024VUKUxk = -1;
										// not recovered: Unknown call target operand: "SzArrayNew"
										object obj39 = this + 192;
										object obj40 = default;
										obj39 = obj40;
										// not recovered: Method not found @1833880
										// not recovered: Unknown call target operand: "SzArrayNew"
										_0024zZFFGA obj41 = new _0024zZFFGA();
										object obj42 = default;
										bool flag10 = obj42 == null;
										obj3 = 0;
										if (flag10)
										{
											goto IL_075f;
										}
										bool flag11 = obj41 == null;
										object obj43 = 0;
										if (!flag11)
										{
											object obj44 = obj42;
											// not recovered: Unmanaged memory load: [v218 @ X8_v22+40]
											obj43 = 0;
											// not recovered: Method not found @1833984
											bool flag12 = ex == null;
											// not recovered: Unmanaged memory load: [v218 @ X8_v22+40]
											obj3 = 0;
											if (flag12)
											{
												goto IL_076d;
											}
										}
										// not recovered: Unmanaged memory load: [v363 @ X0_v70+18]
										bool flag13 = (nint)0 == 0;
										obj3 = obj43;
										if (!flag13)
										{
											object obj45 = obj42 + 32;
											obj45 = obj41;
											// not recovered: Method not found @1833880
											_0024zZFFGA obj46 = new _0024zZFFGA();
											bool flag14 = obj46 == null;
											object obj47 = 0;
											if (!flag14)
											{
												object obj48 = obj42;
												// not recovered: Unmanaged memory load: [v219 @ X8_v21+40]
												obj47 = 0;
												// not recovered: Method not found @1833984
												bool flag15 = ex == null;
												// not recovered: Unmanaged memory load: [v219 @ X8_v21+40]
												obj3 = 0;
												if (flag15)
												{
													goto IL_076d;
												}
											}
											// not recovered: Unmanaged memory load: [v363 @ X0_v70+18]
											bool flag16 = (object)(0 & 0xFFFFFFFEL) == null;
											obj3 = obj47;
											if (!flag16)
											{
												object obj49 = obj42 + 40;
												obj49 = obj46;
												// not recovered: Method not found @1833880
												object obj50 = this + 208;
												obj50 = obj42;
												// not recovered: Method not found @1833880
												// not recovered: Unknown call target operand: "SzArrayNew"
												object obj51 = default;
												bool flag17 = obj51 == null;
												obj3 = 1;
												if (flag17)
												{
													goto IL_075f;
												}
												// not recovered: Unmanaged memory load: [v152 @ X0_v87+18]
												bool flag18 = (nint)0 == 0;
												obj3 = obj51;
												if (!flag18)
												{
													_ = 4294967295L;
													object obj52 = this + 232;
													obj52 = obj51;
													// not recovered: Method not found @1833880
													base._002Ector();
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
				IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
			}
			goto IL_075f;
			IL_075f:
			ex = new NullReferenceException();
			goto IL_076d;
			IL_076d:
			// not recovered: Method not found @1833D8C
			throw new ArgumentNullException();
		}
	}

	[Token(Token = "0x2000219")]
	private class _0024jxlqBk
	{
		[Token(Token = "0x40016B1")]
		[FieldOffset(Offset = "0x10")]
		public Vector3 _0024TplrpQ;

		[Token(Token = "0x40016B2")]
		[FieldOffset(Offset = "0x1C")]
		public Quaternion _0024JKUYrM;

		[Token(Token = "0x40016B3")]
		[FieldOffset(Offset = "0x2C")]
		public float _0024VxivHZ;

		[Token(Token = "0x40016B4")]
		[FieldOffset(Offset = "0x30")]
		public bool _0024ObCnjD;

		[Token(Token = "0x40016B5")]
		[FieldOffset(Offset = "0x34")]
		public float _0024nEkcwE;

		[Token(Token = "0x600122A")]
		[Address(RVA = "0x1A5866C", Offset = "0x1A5466C", Length = "0x8")]
		public _0024jxlqBk()
		{
		}
	}

	[Token(Token = "0x200021A")]
	private class _0024grjrgW
	{
		[Token(Token = "0x40016B6")]
		[FieldOffset(Offset = "0x10")]
		public Gun _0024DYFEvE;

		[Token(Token = "0x40016B7")]
		[FieldOffset(Offset = "0x18")]
		public string _0024ypZWZr;

		[Token(Token = "0x40016B8")]
		[FieldOffset(Offset = "0x20")]
		public float _0024WgDkcN;

		[Token(Token = "0x40016B9")]
		[FieldOffset(Offset = "0x24")]
		public bool _0024bbdjnF;

		[Token(Token = "0x600122B")]
		[Address(RVA = "0x1A58674", Offset = "0x1A54674", Length = "0x8")]
		public _0024grjrgW()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200021B")]
	private sealed class _0024nKbhBn
	{
		[Token(Token = "0x40016BA")]
		[FieldOffset(Offset = "0x10")]
		public WarNet _0024dmTuwo;

		[Token(Token = "0x40016BB")]
		[FieldOffset(Offset = "0x18")]
		public bool _0024Vhozka;

		[Token(Token = "0x600122C")]
		[Address(RVA = "0x1A5867C", Offset = "0x1A5467C", Length = "0x8")]
		public _0024nKbhBn()
		{
		}

		[Token(Token = "0x600122D")]
		[Address(RVA = "0x1A58684", Offset = "0x1A54684", Length = "0xE0")]
		internal void _0024pTlmac()
		{
			_0024dmTuwo._0024OQQuwY();
			_0024dmTuwo._0024iEzrLF();
			_0024dmTuwo._0024YyMhdq();
			WarNet warNet = _0024dmTuwo;
			_0024Vhozka = true;
			if ((bool)warNet._0024fLurNc)
			{
				WarNet warNet2 = _0024dmTuwo;
				GameObject gameObject = warNet2._0024fLurNc.gameObject;
				gameObject.SetActive(value: false);
			}
			_0024dmTuwo._0024arWBFM(0f);
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200021C")]
	private sealed class _0024LwnmTO : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40016BC")]
		[FieldOffset(Offset = "0x10")]
		private int _0024ukpDqy;

		[Token(Token = "0x40016BD")]
		[FieldOffset(Offset = "0x18")]
		private object _0024iIhgNo;

		[Token(Token = "0x40016BE")]
		[FieldOffset(Offset = "0x20")]
		public WarNet _0024SjLKog;

		[Token(Token = "0x40016BF")]
		[FieldOffset(Offset = "0x28")]
		public string _0024ERXWxG;

		[Token(Token = "0x40016C0")]
		[FieldOffset(Offset = "0x30")]
		private _0024nKbhBn _0024HeVoLE;

		[Token(Token = "0x40016C1")]
		[FieldOffset(Offset = "0x38")]
		private float _0024WiPXSQ;

		[Token(Token = "0x40016C2")]
		[FieldOffset(Offset = "0x3C")]
		private float _0024pvmCBy;

		[Token(Token = "0x17000264")]
		private object _0024ZMneaX
		{
			[DebuggerHidden]
			[Token(Token = "0x6001231")]
			[Address(RVA = "0x1A58D78", Offset = "0x1A54D78", Length = "0x8")]
			get
			{
				return _0024iIhgNo;
			}
		}

		[Token(Token = "0x17000265")]
		private object _0024TuhcKq
		{
			[DebuggerHidden]
			[Token(Token = "0x6001233")]
			[Address(RVA = "0x1A58DB8", Offset = "0x1A54DB8", Length = "0x8")]
			get
			{
				return _0024iIhgNo;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x600122E")]
		[Address(RVA = "0x1A58764", Offset = "0x1A54764", Length = "0x28")]
		public _0024LwnmTO(int _1)
		{
			_0024ukpDqy = _1;
		}

		[DebuggerHidden]
		[Token(Token = "0x600122F")]
		[Address(RVA = "0x1A5878C", Offset = "0x1A5478C", Length = "0x4")]
		private void _0024McYwOT()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $McYwOT
			this._0024McYwOT();
		}

		[Token(Token = "0x6001230")]
		[Address(RVA = "0x1A58790", Offset = "0x1A54790", Length = "0x5E8")]
		private bool MoveNext()
		{
			WarNet warNet = _0024SjLKog;
			bool result;
			float num;
			TextMeshPro textMeshPro;
			string text2;
			string text5;
			if (_0024ukpDqy > 1)
			{
				if (_0024ukpDqy == 2)
				{
					_0024ukpDqy = -1;
					goto IL_07d3;
				}
				if (_0024ukpDqy == 3)
				{
					_0024nKbhBn obj = _0024HeVoLE;
					_0024ukpDqy = -1;
					if (_0024HeVoLE != null)
					{
						if (~(obj._0024Vhozka ? 1u : 0u) == 0)
						{
							bool flag = (object)_0024SjLKog == null;
							object obj2 = !flag;
							if (obj2 != null)
							{
								goto IL_04df;
							}
						}
						else if ((object)_0024SjLKog != null)
						{
							_0024SjLKog._0024OQQuwY();
							_0024SjLKog._0024iEzrLF();
							_0024SjLKog._0024YyMhdq();
							goto IL_04df;
						}
					}
					goto IL_092b;
				}
				bool flag2 = _0024ukpDqy != 4;
				result = false;
				if (!flag2)
				{
					num = _0024pvmCBy;
					_0024ukpDqy = -1;
					float num2 = _0024pvmCBy;
					// not recovered: Unmanaged memory load: [A1D960]
					if (num2 < 0f)
					{
						goto IL_096a;
					}
					// not recovered: Unmanaged memory load: [3CD60F0]
					object obj3 = 0;
					object obj4 = obj3;
					// not recovered: Unmanaged memory load: [v454 @ X8_v55+98]
					object obj5 = 0;
					int num15 = 1185669120;
					result = false;
				}
			}
			else
			{
				float num3;
				if (_0024ukpDqy != 0)
				{
					bool flag3 = _0024ukpDqy != 1;
					result = false;
					if (flag3)
					{
						goto IL_0965;
					}
					num3 = _0024WiPXSQ;
					_0024ukpDqy = -1;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD83E0]
					object obj6 = 0;
					_0024ukpDqy = -1;
					object obj7 = new object();
					object obj8 = this + 48;
					obj8 = obj7;
					// not recovered: Method not found @1833880
					if (obj8 == null)
					{
						goto IL_092b;
					}
					object obj9 = obj8 + 16;
					obj9 = _0024SjLKog;
					// not recovered: Method not found @1833880
					_0024WiPXSQ = 0f;
					num3 = 0f;
				}
				if ((object)_0024SjLKog == null)
				{
					goto IL_092b;
				}
				if (!(num3 < warNet.deathDarken))
				{
					if (!warNet._0024fLurNc)
					{
						goto IL_07d3;
					}
					bool flag4 = string.IsNullOrEmpty(_0024ERXWxG);
					bool flag5 = !flag4;
					object obj10 = !flag5;
					UnityEngine.Object obj11 = null;
					if (obj10 == null)
					{
						bool flag6 = warNet._0024VJkRuc;
						bool flag7 = !flag6;
						obj11 = null;
						if (!flag7)
						{
							if ((object)warNet._0024VJkRuc == null)
							{
								goto IL_092b;
							}
							RemotePlayer remotePlayer = warNet._0024VJkRuc._0024AynqvE(_0024ERXWxG);
							obj11 = remotePlayer;
						}
					}
					textMeshPro = warNet._0024fLurNc;
					string text;
					string text3;
					string text4;
					if ((bool)obj11)
					{
						if ((object)obj11 == null)
						{
							goto IL_092b;
						}
						// not recovered: Unmanaged memory load: [3CD8408]
						object obj12 = 0;
						// not recovered: Unmanaged memory load: [3CD83E8]
						object obj13 = 0;
						// not recovered: Unmanaged memory load: [3CD6268]
						object obj14 = 0;
						// not recovered: Unmanaged memory load: [v129 @ X23_v8 (UnityEngine.Object)+28]
						text = (string)0;
						text2 = (string)obj12;
						text3 = (string)obj13;
						text4 = (string)obj14;
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CD8408]
						object obj15 = 0;
						text2 = (string)obj15;
						if (!string.IsNullOrEmpty(_0024ERXWxG))
						{
							// not recovered: Unmanaged memory load: [3CD4A78]
							object obj16 = 0;
							text5 = (string)obj16;
							goto IL_0afe;
						}
						// not recovered: Unmanaged memory load: [3CD83F8]
						object obj17 = 0;
						// not recovered: Unmanaged memory load: [3CD8400]
						object obj18 = 0;
						// not recovered: Unmanaged memory load: [3CD6268]
						object obj19 = 0;
						text3 = (string)obj17;
						text4 = (string)obj19;
						text = (string)((warNet._0024SsxvDn != null) ? warNet._0024SsxvDn : obj18);
					}
					string text6 = text3 + text + text4;
					text5 = text6;
					goto IL_0afe;
				}
				float deltaTime = Time.deltaTime;
				float num4 = (_0024WiPXSQ = num3 + deltaTime) / warNet.deathDarken;
				bool flag8 = num4 < 0f;
				float _ = 0f;
				if (!flag8)
				{
					bool flag9 = !((double)num4 > 1.0);
					_ = num4;
					if (!flag9)
					{
						_ = 1f;
					}
				}
				_0024SjLKog._0024arWBFM(_);
				object obj20 = this + 24;
				obj20 = 0;
				// not recovered: Method not found @1833880
				int num16 = 1;
				result = true;
			}
			goto IL_0965;
			IL_092b:
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
			IL_0965:
			return result;
			IL_04df:
			if (!warNet._0024fLurNc)
			{
				goto IL_057b;
			}
			if ((object)warNet._0024fLurNc != null)
			{
				GameObject gameObject = warNet._0024fLurNc.gameObject;
				if ((object)gameObject != null)
				{
					gameObject.SetActive(value: false);
					object obj21 = 0;
					goto IL_057b;
				}
			}
			goto IL_092b;
			IL_0afe:
			string text7 = text2 + text5;
			if ((object)warNet._0024fLurNc != null)
			{
				nint num5 = (nint)textMeshPro;
				// not recovered: Unmanaged memory load: [v369 @ X8_v21 (Il2CppClass<TMPro.TextMeshPro>)+538]
				object obj22 = 0;
				// not recovered: Indirect call: [v369 @ X8_v21 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
				if (Traitors._0024RNniif)
				{
					TextMeshPro textMeshPro2 = warNet._0024fLurNc;
					if ((object)warNet._0024fLurNc == null)
					{
						goto IL_092b;
					}
					nint num6 = (nint)textMeshPro2;
					// not recovered: Indirect call: [v732 @ X8_v23 (Il2CppClass<TMPro.TextMeshPro>)+520] (should have been resolved before IL gen)
					// not recovered: Unmanaged memory load: [3CD83F0]
					object obj23 = 0;
					string text9 = default;
					string text8 = text9 + (string)obj23;
					nint num7 = (nint)textMeshPro2;
					// not recovered: Unmanaged memory load: [v729 @ X8_v26 (Il2CppClass<TMPro.TextMeshPro>)+538]
					obj22 = 0;
					// not recovered: Indirect call: [v729 @ X8_v26 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
				}
				object obj24 = _0024SjLKog + 272;
				warNet._0024SsxvDn = null;
				// not recovered: Method not found @1833880
				if ((object)warNet._0024fLurNc != null)
				{
					GameObject gameObject2 = warNet._0024fLurNc.gameObject;
					if ((object)gameObject2 != null)
					{
						gameObject2.SetActive(value: true);
						object obj21 = 0;
						goto IL_07d3;
					}
				}
			}
			goto IL_092b;
			IL_0aeb:
			result = true;
			goto IL_0965;
			IL_096a:
			float deltaTime2 = Time.deltaTime;
			float num8 = num + deltaTime2;
			float num9 = num8;
			// not recovered: Unmanaged memory load: [A1D960]
			float num10 = num9 / 0f;
			_0024pvmCBy = num8;
			bool flag10 = num10 < 0f;
			double num11 = 0.0;
			if (!flag10)
			{
				bool flag11 = !((double)num10 > 1.0);
				num11 = num10;
				if (!flag11)
				{
					num11 = 1.0;
				}
			}
			// not recovered: Unmanaged memory load: [3CD60F0]
			object obj25 = 0;
			double num12 = num11;
			// not recovered: Unmanaged memory load: [A1DFFC]
			double num13 = num12 * 0.0;
			object obj26 = obj25;
			double num14 = num13 + 1143930880.0;
			// not recovered: Unmanaged memory load: [v579 @ X0_v74+98]
			object obj27 = 0;
			object obj28 = this + 24;
			obj28 = 0;
			// not recovered: Method not found @1833880
			object obj29 = 4;
			goto IL_0aeb;
			IL_07d3:
			if (TeleportFade._0024ZMneaX)
			{
				obj28 = this + 24;
				obj28 = 0;
				// not recovered: Method not found @1833880
				obj29 = 2;
				goto IL_0aeb;
			}
			_0024nKbhBn obj30 = _0024HeVoLE;
			if (_0024HeVoLE != null)
			{
				obj30._0024Vhozka = false;
				if ((object)_0024SjLKog != null)
				{
					// not recovered: Unmanaged memory load: [3CD4898]
					object obj31 = 0;
					object obj32 = default;
					Action _2 = new Action(_0024HeVoLE, (IntPtr)obj32);
					// not recovered: Unmanaged memory load: [3CD83D8]
					obj32 = 0;
					Material fadeMaterial = warNet.fadeMaterial;
					// not recovered: Unmanaged memory load: [A1DB10]
					IEnumerator routine = TeleportFade._0024XAUKMp(fadeMaterial, 0f, warNet.deathHold, 1f, _2);
					Coroutine coroutine = _0024SjLKog.StartCoroutine(routine);
					obj28 = this + 24;
					obj28 = coroutine;
					// not recovered: Method not found @1833880
					obj29 = 3;
					goto IL_0aeb;
				}
			}
			goto IL_092b;
			IL_057b:
			_0024pvmCBy = 0f;
			num = 0f;
			goto IL_096a;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001232")]
		[Address(RVA = "0x1A58D80", Offset = "0x1A54D80", Length = "0x38")]
		private void _0024ZzweYy()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $ZzweYy
			this._0024ZzweYy();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200021D")]
	private sealed class _0024nvpWNK : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40016C3")]
		[FieldOffset(Offset = "0x10")]
		private int _0024vvFdCK;

		[Token(Token = "0x40016C4")]
		[FieldOffset(Offset = "0x18")]
		private object _0024IcqcXb;

		[Token(Token = "0x40016C5")]
		[FieldOffset(Offset = "0x20")]
		public GorillaBodyRig _0024KbKtTg;

		[Token(Token = "0x40016C6")]
		[FieldOffset(Offset = "0x28")]
		private Renderer[] _0024xxoYcB;

		[Token(Token = "0x17000266")]
		private object _0024ZMneaX
		{
			[DebuggerHidden]
			[Token(Token = "0x6001237")]
			[Address(RVA = "0x1A58FF4", Offset = "0x1A54FF4", Length = "0x8")]
			get
			{
				return _0024IcqcXb;
			}
		}

		[Token(Token = "0x17000267")]
		private object _0024TuhcKq
		{
			[DebuggerHidden]
			[Token(Token = "0x6001239")]
			[Address(RVA = "0x1A59034", Offset = "0x1A55034", Length = "0x8")]
			get
			{
				return _0024IcqcXb;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6001234")]
		[Address(RVA = "0x1A58DC0", Offset = "0x1A54DC0", Length = "0x28")]
		public _0024nvpWNK(int _1)
		{
			_0024vvFdCK = _1;
		}

		[DebuggerHidden]
		[Token(Token = "0x6001235")]
		[Address(RVA = "0x1A58DE8", Offset = "0x1A54DE8", Length = "0x4")]
		private void _0024Qmlkek()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $Qmlkek
			this._0024Qmlkek();
		}

		[Token(Token = "0x6001236")]
		[Address(RVA = "0x1A58DEC", Offset = "0x1A54DEC", Length = "0x208")]
		private bool MoveNext()
		{
			if (_0024vvFdCK != 0)
			{
				if (_0024vvFdCK == 1)
				{
					Renderer[] array = _0024xxoYcB;
					_0024vvFdCK = -1;
					if (_0024xxoYcB == null)
					{
						goto IL_039f;
					}
					if (array.Length >= 1)
					{
						object obj = array.Length & 0xFFFFFFFFL;
						object obj2 = _0024xxoYcB + 32;
						object obj3 = 0;
						object obj4 = 0;
						while (true)
						{
							bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
							object obj5 = !flag;
							if (obj5 != null)
							{
								break;
							}
							bool flag2 = obj4 == null;
							object obj6 = !flag2;
							if (obj6 == null)
							{
								obj4 = 1;
							}
							// not recovered: Unmanaged memory load: [v82 @ X25_v10+v183 @ X22_v7*8]
							if ((bool)(UnityEngine.Object)0)
							{
								// not recovered: Unmanaged memory load: [v82 @ X25_v10+v183 @ X22_v7*8]
								if ((nint)0 == 0)
								{
									goto IL_039f;
								}
								// not recovered: Unmanaged memory load: [v82 @ X25_v10+v183 @ X22_v7*8]
								((Renderer)0).forceRenderingOff = false;
								object obj7 = 0;
							}
							obj = array.Length;
							obj3++;
							if ((nint)obj3 < array.Length)
							{
								continue;
							}
							goto IL_03cc;
						}
						goto IL_0391;
					}
				}
				goto IL_03cc;
			}
			_0024vvFdCK = -1;
			if ((object)_0024KbKtTg != null)
			{
				// not recovered: Unmanaged memory load: [3CD51F0]
				object obj8 = 0;
				// not recovered: Method not found @1E46204
				object obj9 = this + 40;
				object obj10 = default;
				obj9 = obj10;
				// not recovered: Method not found @1833880
				object obj11 = obj9;
				if (obj9 != null)
				{
					// not recovered: Unmanaged memory load: [v84 @ X22_v5+18]
					if ((nint)0 < (nint)1)
					{
						goto IL_0341;
					}
					// not recovered: Unmanaged memory load: [v84 @ X22_v5+18]
					object obj12 = 0 & 0xFFFFFFFFL;
					object obj13 = obj9 + 32;
					object obj7 = default;
					object obj14 = obj7;
					object obj15 = 0;
					object obj16 = 0;
					while (true)
					{
						bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj16) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12);
						object obj17 = !flag3;
						if (obj17 != null)
						{
							break;
						}
						bool flag4 = obj15 == null;
						object obj18 = !flag4;
						if (obj18 == null)
						{
							obj15 = 1;
						}
						// not recovered: Unmanaged memory load: [v168 @ X26_v6+v189 @ X23_v7*8]
						if ((bool)(UnityEngine.Object)0)
						{
							// not recovered: Unmanaged memory load: [v168 @ X26_v6+v189 @ X23_v7*8]
							if ((nint)0 == 0)
							{
								goto IL_039f;
							}
							// not recovered: Unmanaged memory load: [v168 @ X26_v6+v189 @ X23_v7*8]
							((Renderer)0).forceRenderingOff = true;
							obj14 = 0;
						}
						// not recovered: Unmanaged memory load: [v84 @ X22_v5+18]
						obj12 = 0;
						obj16++;
						object obj19 = obj16;
						// not recovered: Unmanaged memory load: [v84 @ X22_v5+18]
						bool flag5 = (nint)obj19 < 0;
						obj7 = obj14;
						if (flag5)
						{
							continue;
						}
						goto IL_0341;
					}
					goto IL_0391;
				}
			}
			goto IL_039f;
			IL_03cc:
			return _0024vvFdCK == 0;
			IL_0391:
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			goto IL_039f;
			IL_0341:
			// not recovered: Unmanaged memory load: [3CD4DC8]
			object obj20 = 0;
			WaitForSeconds waitForSeconds = new WaitForSeconds(4f);
			object obj21 = this + 24;
			obj21 = waitForSeconds;
			// not recovered: Method not found @1833880
			_ = 1;
			goto IL_03cc;
			IL_039f:
			NullReferenceException ex2 = new NullReferenceException();
			return (byte)(int)ex2 != 0;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001238")]
		[Address(RVA = "0x1A58FFC", Offset = "0x1A54FFC", Length = "0x38")]
		private void _0024qmgvMl()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $qmgvMl
			this._0024qmgvMl();
		}
	}

	[Token(Token = "0x200021E")]
	public class _0024OC
	{
	}

	[Token(Token = "0x200021F")]
	public class _0024oC
	{
	}

	[CompilerGenerated]
	[Token(Token = "0x4001633")]
	private static WarNet _0024qIMvOJ;

	[Token(Token = "0x4001634")]
	[FieldOffset(Offset = "0x20")]
	public Transform spawnPoint;

	[Token(Token = "0x4001635")]
	[FieldOffset(Offset = "0x28")]
	public float spawnSpread;

	[Token(Token = "0x4001636")]
	[FieldOffset(Offset = "0x30")]
	public Material fadeMaterial;

	[Token(Token = "0x4001637")]
	[FieldOffset(Offset = "0x38")]
	public float maxHealth;

	[Token(Token = "0x4001638")]
	[FieldOffset(Offset = "0x3C")]
	public float regenDelay;

	[Token(Token = "0x4001639")]
	[FieldOffset(Offset = "0x40")]
	public float regenRate;

	[Token(Token = "0x400163A")]
	[FieldOffset(Offset = "0x44")]
	public float equipInterval;

	[Token(Token = "0x400163B")]
	[FieldOffset(Offset = "0x48")]
	public float headshotDamage;

	[Token(Token = "0x400163C")]
	[FieldOffset(Offset = "0x4C")]
	public float deathDarken;

	[Token(Token = "0x400163D")]
	[FieldOffset(Offset = "0x50")]
	public float deathHold;

	[Token(Token = "0x400163E")]
	public const byte _0024HPnaXZ = 8;

	[Token(Token = "0x400163F")]
	public const byte _0024YUotos = 9;

	[Token(Token = "0x4001640")]
	public const byte _0024liMhKv = 10;

	[Token(Token = "0x4001641")]
	public const byte _0024riWYrp = 11;

	[Token(Token = "0x4001642")]
	public const byte _0024FWiTTN = 12;

	[Token(Token = "0x4001643")]
	public const byte _0024rdyxxQ = 13;

	[Token(Token = "0x4001644")]
	public const byte _0024pHlXRq = 14;

	[Token(Token = "0x4001645")]
	public const byte _0024qYKORg = 15;

	[Token(Token = "0x4001646")]
	public const byte _0024LMHmzM = 16;

	[Token(Token = "0x4001647")]
	public const byte _0024LmBXmL = 24;

	[Token(Token = "0x4001648")]
	public const byte _0024TtMeAZ = 25;

	[Token(Token = "0x4001649")]
	public const byte _0024qZovtE = 30;

	[Token(Token = "0x400164A")]
	public const byte _0024wrRFUn = 31;

	[Token(Token = "0x400164B")]
	public const byte _0024QPBWSF = 32;

	[Token(Token = "0x400164C")]
	private const byte _0024kbeSUd = 71;

	[Token(Token = "0x400164D")]
	private const byte _0024dzVegD = 72;

	[CompilerGenerated]
	[Token(Token = "0x400164E")]
	private static Action<int, int> _0024sameKB;

	[Token(Token = "0x400164F")]
	public const string _0024YfxEid = "war_deathfx";

	[Token(Token = "0x4001650")]
	[FieldOffset(Offset = "0x58")]
	private readonly Dictionary<Gun, _0024jxlqBk> _0024zIalfZ;

	[Token(Token = "0x4001651")]
	[FieldOffset(Offset = "0x60")]
	private readonly Dictionary<Gun, _0024jxlqBk> _0024QSBBUj;

	[Token(Token = "0x4001652")]
	[FieldOffset(Offset = "0x68")]
	private readonly List<_0024grjrgW> _0024rRqqcO;

	[Token(Token = "0x4001653")]
	[FieldOffset(Offset = "0x70")]
	private readonly List<Gun> _0024HthLYR;

	[Token(Token = "0x4001654")]
	[FieldOffset(Offset = "0x78")]
	private float _0024ukkElC;

	[Token(Token = "0x4001655")]
	private static readonly int _0024IXAvPf;

	[Token(Token = "0x4001656")]
	[FieldOffset(Offset = "0x80")]
	private readonly Dictionary<string, _0024VHFNzj> _0024npslQN;

	[Token(Token = "0x4001657")]
	[FieldOffset(Offset = "0x88")]
	private readonly List<string> _0024aZTgri;

	[Token(Token = "0x4001658")]
	[FieldOffset(Offset = "0x90")]
	private readonly byte[] _0024rGxcKj;

	[Token(Token = "0x4001659")]
	[FieldOffset(Offset = "0x98")]
	private PlayerNetwork _0024VJkRuc;

	[Token(Token = "0x400165A")]
	[FieldOffset(Offset = "0xA0")]
	private Player _0024IQFxle;

	[Token(Token = "0x400165B")]
	[FieldOffset(Offset = "0xA8")]
	private Rigidbody _0024cKmsVe;

	[Token(Token = "0x400165C")]
	[FieldOffset(Offset = "0xB0")]
	private Transform _0024TpkMFJ;

	[Token(Token = "0x400165D")]
	[FieldOffset(Offset = "0xB8")]
	private Renderer _0024ZHJmmw;

	[Token(Token = "0x400165E")]
	[FieldOffset(Offset = "0xC0")]
	private MaterialPropertyBlock _0024KibDdN;

	[Token(Token = "0x400165F")]
	[FieldOffset(Offset = "0xC8")]
	private AudioSource _0024qHdMpi;

	[Token(Token = "0x4001660")]
	[FieldOffset(Offset = "0xD0")]
	private float _0024HTcIGn;

	[Token(Token = "0x4001661")]
	[FieldOffset(Offset = "0xD4")]
	private float _0024IozNYJ;

	[Token(Token = "0x4001662")]
	[FieldOffset(Offset = "0xD8")]
	private float _0024BJNGwJ;

	[Token(Token = "0x4001663")]
	[FieldOffset(Offset = "0xDC")]
	private float _0024OYGmoU;

	[Token(Token = "0x4001664")]
	[FieldOffset(Offset = "0xE0")]
	private bool _0024nperMt;

	[Token(Token = "0x4001665")]
	[FieldOffset(Offset = "0xE4")]
	private int _0024rPxTDP;

	[Token(Token = "0x4001666")]
	[FieldOffset(Offset = "0xE8")]
	private int _0024hCpyhR;

	[Token(Token = "0x4001667")]
	[FieldOffset(Offset = "0xEC")]
	private int _0024diIsLs;

	[Token(Token = "0x4001668")]
	[FieldOffset(Offset = "0xF0")]
	private byte _0024pqTXab;

	[Token(Token = "0x4001669")]
	[FieldOffset(Offset = "0xF4")]
	private int _0024rxdHQb;

	[Token(Token = "0x400166A")]
	[FieldOffset(Offset = "0xF8")]
	private float _0024tpnLkg;

	[Token(Token = "0x400166B")]
	[FieldOffset(Offset = "0x100")]
	private TextMeshPro _0024fLurNc;

	[Token(Token = "0x400166C")]
	[FieldOffset(Offset = "0x108")]
	private string _0024XftpXA;

	[Token(Token = "0x400166D")]
	[FieldOffset(Offset = "0x110")]
	private string _0024SsxvDn;

	[Token(Token = "0x400166E")]
	[FieldOffset(Offset = "0x118")]
	private int _0024UNDjbC;

	[Token(Token = "0x400166F")]
	[FieldOffset(Offset = "0x11C")]
	private int _0024XevATT;

	[Token(Token = "0x4001670")]
	[FieldOffset(Offset = "0x120")]
	private readonly List<Gun> _0024mTITOV;

	[CompilerGenerated]
	[Token(Token = "0x4001671")]
	[FieldOffset(Offset = "0x128")]
	private int _0024dqzlqp;

	[CompilerGenerated]
	[Token(Token = "0x4001672")]
	[FieldOffset(Offset = "0x12C")]
	private int _0024DwUErl;

	[CompilerGenerated]
	[Token(Token = "0x4001673")]
	[FieldOffset(Offset = "0x130")]
	private int _0024iFQJAe;

	[Token(Token = "0x4001674")]
	[FieldOffset(Offset = "0x134")]
	private bool _0024ekNoVT;

	[Token(Token = "0x4001675")]
	[FieldOffset(Offset = "0x138")]
	private WarCorpse _0024VuirXL;

	[Token(Token = "0x4001676")]
	[FieldOffset(Offset = "0x140")]
	private bool _0024OjXbMw;

	[Token(Token = "0x4001677")]
	[FieldOffset(Offset = "0x148")]
	private Renderer[] _0024gCapeh;

	[Token(Token = "0x4001678")]
	[FieldOffset(Offset = "0x150")]
	private int _0024FAsvMK;

	[Token(Token = "0x4001679")]
	public const byte _0024ZHsceW = 63;

	[Token(Token = "0x400167A")]
	[FieldOffset(Offset = "0x158")]
	private readonly _0024IHMgkT _0024CKpbDt;

	[Token(Token = "0x400167B")]
	[FieldOffset(Offset = "0x160")]
	private readonly byte[] _0024yNawQr;

	[Token(Token = "0x400167C")]
	[FieldOffset(Offset = "0x168")]
	private int _0024AVKatk;

	[Token(Token = "0x400167D")]
	[FieldOffset(Offset = "0x16C")]
	private int _0024bzaxQN;

	[Token(Token = "0x400167E")]
	[FieldOffset(Offset = "0x170")]
	private string _0024gurKRa;

	[Token(Token = "0x400167F")]
	[FieldOffset(Offset = "0x178")]
	private Vector3 _0024VQOsxI;

	[Token(Token = "0x4001680")]
	[FieldOffset(Offset = "0x184")]
	private float _0024zwWvxz;

	[Token(Token = "0x4001681")]
	[FieldOffset(Offset = "0x188")]
	private int _0024UazMVg;

	[Token(Token = "0x4001682")]
	[FieldOffset(Offset = "0x18C")]
	private byte _0024SKIxRc;

	[Token(Token = "0x17000258")]
	public static WarNet _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x60011A3")]
		[Address(RVA = "0x1A2A570", Offset = "0x1A26570", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD48B0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			return (WarNet)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60011A4")]
		[Address(RVA = "0x1A2A5C8", Offset = "0x1A265C8", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD48B0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000259")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x60011A7")]
		[Address(RVA = "0x1A2A818", Offset = "0x1A26818", Length = "0x54")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7B78]
			object key = 0;
			int num = PlayerPrefs.GetInt((string)key, 1);
			object obj = num - 1;
			return obj == null;
		}
		[Token(Token = "0x60011A8")]
		[Address(RVA = "0x1A2A86C", Offset = "0x1A2686C", Length = "0x54")]
		set
		{
			// not recovered: Unmanaged memory load: [3CD7B78]
			object key = 0;
			PlayerPrefs.SetInt((string)key, value ? 1 : 0);
			PlayerPrefs.Save();
		}
	}

	[Token(Token = "0x1700025A")]
	public float _0024RNniif
	{
		[Token(Token = "0x60011A9")]
		[Address(RVA = "0x1A2A8C0", Offset = "0x1A268C0", Length = "0x8")]
		get
		{
			return _0024HTcIGn;
		}
	}

	[Token(Token = "0x1700025B")]
	public float _0024rBVOZE
	{
		[Token(Token = "0x60011AA")]
		[Address(RVA = "0x1A2A8C8", Offset = "0x1A268C8", Length = "0x8")]
		get
		{
			return _0024IozNYJ;
		}
	}

	[Token(Token = "0x1700025C")]
	public int _0024RDPaOs
	{
		[CompilerGenerated]
		[Token(Token = "0x60011AB")]
		[Address(RVA = "0x1A2A8D0", Offset = "0x1A268D0", Length = "0x8")]
		get
		{
			return _0024dqzlqp;
		}
		[CompilerGenerated]
		[Token(Token = "0x60011AC")]
		[Address(RVA = "0x1A2A8D8", Offset = "0x1A268D8", Length = "0x8")]
		private set
		{
			_0024dqzlqp = value;
		}
	}

	[Token(Token = "0x1700025D")]
	public bool _0024yOjqiO
	{
		[Token(Token = "0x60011AD")]
		[Address(RVA = "0x1A2A8E0", Offset = "0x1A268E0", Length = "0x8")]
		get
		{
			return _0024nperMt;
		}
	}

	[Token(Token = "0x1700025E")]
	public int _0024WGppCI
	{
		[CompilerGenerated]
		[Token(Token = "0x60011AE")]
		[Address(RVA = "0x1A2A8E8", Offset = "0x1A268E8", Length = "0x8")]
		get
		{
			return _0024DwUErl;
		}
		[CompilerGenerated]
		[Token(Token = "0x60011AF")]
		[Address(RVA = "0x1A2A8F0", Offset = "0x1A268F0", Length = "0x8")]
		private set
		{
			_0024DwUErl = value;
		}
	}

	[Token(Token = "0x1700025F")]
	public int _0024OrCBuW
	{
		[CompilerGenerated]
		[Token(Token = "0x60011B0")]
		[Address(RVA = "0x1A2A8F8", Offset = "0x1A268F8", Length = "0x8")]
		get
		{
			return _0024iFQJAe;
		}
		[CompilerGenerated]
		[Token(Token = "0x60011B1")]
		[Address(RVA = "0x1A2A900", Offset = "0x1A26900", Length = "0x8")]
		private set
		{
			_0024iFQJAe = value;
		}
	}

	[Token(Token = "0x17000260")]
	public string _0024IVYkWz
	{
		[Token(Token = "0x60011B7")]
		[Address(RVA = "0x1A2B144", Offset = "0x1A27144", Length = "0x84")]
		get
		{
			if ((bool)_0024VJkRuc)
			{
				if ((object)_0024VJkRuc != null)
				{
					return _0024VJkRuc._0024RNniif;
				}
				return (string)(object)new NullReferenceException();
			}
			return null;
		}
	}

	[Token(Token = "0x17000261")]
	public bool _0024qpRVuG
	{
		[Token(Token = "0x6001219")]
		[Address(RVA = "0x1A3616C", Offset = "0x1A3216C", Length = "0x18")]
		get
		{
			_0024IHMgkT obj = _0024CKpbDt;
			if (_0024CKpbDt != null)
			{
				return obj._0024NVDzTe;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[Token(Token = "0x17000262")]
	public int _0024eBNpgR
	{
		[Token(Token = "0x600121A")]
		[Address(RVA = "0x1A3CA8C", Offset = "0x1A38A8C", Length = "0x7C")]
		get
		{
			_0024IHMgkT obj = _0024CKpbDt;
			if (_0024CKpbDt != null)
			{
				float time = Time.time;
				float num = obj._0024RqQiAR - time;
				// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
				object obj2 = ~num;
				return num & obj2;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	[Token(Token = "0x17000263")]
	public bool _0024vnTxuA
	{
		[Token(Token = "0x600121B")]
		[Address(RVA = "0x1A3CB08", Offset = "0x1A38B08", Length = "0x10")]
		get
		{
			bool flag = _0024zwWvxz < 0f;
			bool flag2 = _0024zwWvxz == 0f;
			object obj = _0024zwWvxz ^ _0024zwWvxz;
			object obj2 = _0024zwWvxz & obj;
			bool flag3 = (nint)obj2 < 0;
			bool flag4 = flag == flag3;
			object obj3 = !flag2;
			return (byte)((flag4 & obj3) ? 1 : 0) != 0;
		}
	}

	[Token(Token = "0x14000004")]
	public static event Action<int, int> _0024lcpame
	{
		[CompilerGenerated]
		[Token(Token = "0x60011A5")]
		[Address(RVA = "0x1A2A630", Offset = "0x1A26630", Length = "0xF4")]
		add
		{
			// not recovered: Unmanaged memory load: [3CD48B0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD6208]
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
		[Token(Token = "0x60011A6")]
		[Address(RVA = "0x1A2A724", Offset = "0x1A26724", Length = "0xF4")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CD48B0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD6208]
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

	[Token(Token = "0x60011B2")]
	[Address(RVA = "0x1A2A908", Offset = "0x1A26908", Length = "0x4C")]
	public void _0024RVmtil(out int _1, out int _2)
	{
		int value;
		if (Traitors._0024RNniif)
		{
			value = _0024UNDjbC;
		}
		else
		{
			object obj = this + 300;
			_0024UNDjbC = (int)obj;
			value = (int)obj;
		}
		_1.m_value = value;
		_2.m_value = _0024XevATT;
	}

	[Token(Token = "0x60011B3")]
	[Address(RVA = "0x1A2A954", Offset = "0x1A26954", Length = "0xA4")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v59 @ X0_v6+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		_0024HTcIGn = maxHealth;
	}

	[Token(Token = "0x60011B4")]
	[Address(RVA = "0x1A2A9F8", Offset = "0x1A269F8", Length = "0x80")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7B80]
		object obj2 = 0;
		Action _ = new Action(this, (IntPtr)obj2);
		RoomManager._0024OzKTqy += _;
	}

	[Token(Token = "0x60011B5")]
	[Address(RVA = "0x1A2AA78", Offset = "0x1A26A78", Length = "0x88")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7B80]
		object obj2 = 0;
		_0024nYAQTu();
		Action _ = new Action(this, (IntPtr)obj2);
		RoomManager._0024OzKTqy -= _;
	}

	[Token(Token = "0x60011B6")]
	[Address(RVA = "0x1A2ABC0", Offset = "0x1A26BC0", Length = "0x584")]
	private void Start()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v73 @ X0_v6+98]
		object obj3 = 0;
		object obj4 = this + 152;
		obj4 = obj3;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v101 @ X8_v12+98]
		object obj7 = 0;
		object obj8 = this + 160;
		obj8 = obj7;
		// not recovered: Method not found @1833880
		bool flag = (UnityEngine.Object)obj8;
		bool flag2 = !flag;
		object obj9 = 0;
		if (!flag2)
		{
			// not recovered: Unmanaged memory load: [3CD5390]
			object obj10 = 0;
			// not recovered: Method not found @1E45870
			object obj11 = default;
			obj9 = obj11;
		}
		object obj12 = this + 168;
		obj12 = obj9;
		// not recovered: Method not found @1833880
		Camera main = Camera.main;
		bool flag3 = main;
		bool flag4 = !flag3;
		Transform transform = null;
		if (!flag4)
		{
			Camera main2 = Camera.main;
			Transform transform2 = main2.transform;
			transform = transform2;
		}
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj13 = 0;
		object obj14 = this + 176;
		obj14 = transform;
		// not recovered: Method not found @1833880
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj15 = this + 192;
		obj15 = materialPropertyBlock;
		// not recovered: Method not found @1833880
		GameObject gameObject = base.gameObject;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj16 = 0;
		// not recovered: Method not found @1E8AC94
		object obj17 = this + 200;
		object obj18 = default;
		obj17 = obj18;
		// not recovered: Method not found @1833880
		((AudioSource)obj17).spatialBlend = 0f;
		((AudioSource)obj17).playOnAwake = false;
		((AudioSource)obj17).ignoreListenerVolume = true;
		if ((bool)(UnityEngine.Object)obj14)
		{
			GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Quad);
			// not recovered: Unmanaged memory load: [3CD48E0]
			object obj19 = 0;
			// not recovered: Method not found @1E8AD04
			UnityEngine.Object obj20 = default;
			UnityEngine.Object.DestroyImmediate(obj20);
			// not recovered: Unmanaged memory load: [3CD7B98]
			object obj21 = 0;
			gameObject2.name = (string)obj21;
			gameObject2.layer = 2;
			Transform transform3 = gameObject2.transform;
			transform3.SetParent((Transform)obj14, worldPositionStays: false);
			Transform transform4 = gameObject2.transform;
			transform4.localPosition = (Vector3)0;
			Transform transform5 = gameObject2.transform;
			// not recovered: Unmanaged memory load: [A1DF3C]
			transform5.localScale = (Vector3)0;
			// not recovered: Unmanaged memory load: [3CD48E8]
			object obj22 = 0;
			// not recovered: Method not found @1E8AD04
			object obj23 = this + 184;
			object obj24 = default;
			obj23 = obj24;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD7B90]
			object obj25 = 0;
			// not recovered: Unmanaged memory load: [3CD63B8]
			object obj26 = 0;
			// not recovered: Method not found @1FC30BC
			Material sharedMaterial = default;
			((Renderer)obj23).sharedMaterial = sharedMaterial;
			((Renderer)obj23).sortingOrder = 31000;
			((Renderer)obj23).shadowCastingMode = ShadowCastingMode.Off;
			((Renderer)obj23).enabled = false;
			// not recovered: Unmanaged memory load: [3CD4940]
			object obj27 = 0;
			object obj28 = default;
			GameObject gameObject3 = new GameObject((string)obj28);
			// not recovered: Unmanaged memory load: [3CD7B88]
			obj28 = 0;
			gameObject3.layer = 2;
			Transform transform6 = gameObject3.transform;
			transform6.SetParent((Transform)obj14, worldPositionStays: false);
			Transform transform7 = gameObject3.transform;
			transform7.localPosition = (Vector3)0;
			// not recovered: Unmanaged memory load: [3CD4970]
			object obj29 = 0;
			// not recovered: Method not found @1E8AC94
			TextMeshPro textMeshPro = default;
			_0024fLurNc = textMeshPro;
			object obj30 = this + 256;
			// not recovered: Method not found @1833880
			_0024fLurNc.alignment = TextAlignmentOptions.Center;
			TextMeshPro textMeshPro2 = _0024fLurNc;
			// not recovered: Unmanaged memory load: [A1D790]
			textMeshPro2.fontSize = 0f;
			RectTransform rectTransform = _0024fLurNc.rectTransform;
			// not recovered: Unmanaged memory load: [A1D994]
			rectTransform.sizeDelta = (Vector2)0;
			TextMeshPro textMeshPro3 = _0024fLurNc;
			nint num = (nint)textMeshPro3;
			// not recovered: Indirect call: [v272 @ X8_v37 (Il2CppClass<TMPro.TextMeshPro>)+2A0] (should have been resolved before IL gen)
			_0024fLurNc.sortingOrder = 32000;
			gameObject3.SetActive(value: false);
		}
	}

	[Token(Token = "0x60011B8")]
	[Address(RVA = "0x1A2B1C8", Offset = "0x1A271C8", Length = "0x2C")]
	public void _0024jhWPQB(float _1)
	{
		bool flag = _1 < 0f;
		object obj = !flag;
		bool flag2 = _1 == 0f;
		object obj2 = ~obj;
		object obj3 = obj2 | flag2;
		if (obj3 != null)
		{
			return;
		}
		bool flag3 = (byte)(~(_0024nperMt ? 1u : 0u)) != 0;
		object obj4 = !flag3;
		if (obj4 == null)
		{
			float num = _0024HTcIGn + _1;
			if (maxHealth < num)
			{
				num = maxHealth;
			}
			_0024HTcIGn = num;
		}
	}

	[Token(Token = "0x60011B9")]
	[Address(RVA = "0x1A2B1F4", Offset = "0x1A271F4", Length = "0x40")]
	private void _0024kKPOdi()
	{
		_0024nYAQTu();
		_0024OYGmoU = 0f;
		int num = _0024dqzlqp + 1;
		_0024HTcIGn = maxHealth;
		_0024dqzlqp = num;
		_0024rPxTDP = -2;
		_0024diIsLs = -2;
		_0024rxdHQb = -2;
	}

	[Token(Token = "0x60011BA")]
	[Address(RVA = "0x1A2B234", Offset = "0x1A27234", Length = "0xE8")]
	private static float _0024caFmCh(Vector3 _1, Vector3 _2, float _3)
	{
		bool flag = _3 < 0f;
		object obj = !flag;
		bool flag2 = _3 == 0f;
		object obj2 = ~obj;
		object obj3 = obj2 | flag2;
		float result = 0f;
		if (obj3 == null)
		{
			object obj4 = _1 - _2;
			object obj6 = default;
			object obj7 = default;
			object obj5 = obj6 - obj7;
			object obj9 = default;
			object obj10 = default;
			object obj8 = obj9 - obj10;
			object obj11 = obj4 * obj4;
			object obj12 = obj5 * obj5;
			object obj13 = obj8 * obj8;
			object obj14 = obj11 + obj12;
			object obj15 = obj13 + obj14;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			double num = (double)obj15 / 1114636288.0;
			// not recovered: Unmanaged memory load: [A1DC98]
			double num2 = 0.0;
			// not recovered: Unmanaged memory load: [A1DC98]
			if (!(num < 0.0))
			{
				bool flag3 = !(num > 1.0);
				num2 = num;
				if (!flag3)
				{
					num2 = 1.0;
				}
			}
			double num3 = num2 * (double)_3;
			result = (float)num3;
		}
		return result;
	}

	[Token(Token = "0x60011BB")]
	[Address(RVA = "0x1A2B31C", Offset = "0x1A2731C", Length = "0xBE8")]
	public unsafe static _0024MNrMsc _0024eLFBOr(Vector3 _1, Vector3 _2, float _3, float _4 = 0f)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		float num = default;
		object obj2 = (object)(&num);
		float num3 = default;
		float num2 = (float)_2 * num3;
		Vector3 vector = 0 - _2;
		object obj3 = obj;
		float num4 = (float)_1 + num2;
		_ = 0;
		_ = 0;
		float num6 = default;
		float num5 = 0f - num6;
		object obj4 = default;
		Vector3 vector2 = (Vector3)(0 - obj4);
		float num7 = num3;
		// not recovered: Unmanaged memory load: [v122 @ X0_v3+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v125 @ X9_v1+10]
		bool flag = Physics.Raycast(_1, _2, out var hitInfo, num3, 0, QueryTriggerInteraction.Ignore);
		bool flag2 = !flag;
		float num8 = num5;
		num = num4;
		float num9 = num3;
		float num11 = default;
		float num10 = num11;
		RaycastHit raycastHit2 = default;
		RaycastHit raycastHit = raycastHit2;
		Vector3 vector3 = _1;
		Collider collider2 = default;
		if (!flag2)
		{
			Collider collider = hitInfo.collider;
			object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref num, 8));
			// not recovered: Method not found @1833880
			collider2 = collider;
			num8 = 0f;
			Vector3 vector4 = default;
			num9 = (float)vector4;
			num10 = 0f;
			raycastHit = hitInfo;
			vector3 = vector4;
		}
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj7 = 0;
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v202 @ X8_v10+98]
		object obj9 = 0;
		UnityEngine.Object obj10 = (UnityEngine.Object)obj9;
		object obj11 = obj;
		// not recovered: Unmanaged memory load: [v226 @ X0_v11+98]
		object obj12 = 0;
		UnityEngine.Object obj13 = (UnityEngine.Object)obj12;
		bool flag3 = (UnityEngine.Object)obj9;
		bool flag4 = !flag3;
		Vector3 vector5 = _2;
		float num12 = num6;
		Collider collider3 = null;
		bool flag19 = default;
		object obj14;
		QueryTriggerInteraction queryTriggerInteraction;
		object obj15;
		if (!flag4)
		{
			bool flag5 = (UnityEngine.Object)obj12;
			bool flag6 = !flag5;
			vector5 = _2;
			num12 = num6;
			collider3 = null;
			if (!flag6)
			{
				bool flag7 = obj12 == null;
				obj14 = 0;
				queryTriggerInteraction = QueryTriggerInteraction.Ignore;
				vector5 = _2;
				obj15 = obj4;
				num12 = num6;
				collider3 = null;
				if (flag7)
				{
					goto IL_16f5;
				}
				// not recovered: Unmanaged memory load: [v232 @ X21_v3 (UnityEngine.Object)+E0]
				bool flag8 = (nint)0 == 0;
				object obj16 = !flag8;
				vector5 = _2;
				num12 = num6;
				collider3 = null;
				if (obj16 == null)
				{
					// not recovered: Unmanaged memory load: [3CD48A0]
					object obj17 = 0;
					object obj18 = obj17;
					// not recovered: Unmanaged memory load: [v354 @ X0_v130+98]
					object obj19 = 0;
					// not recovered: Unmanaged memory load: [v844 @ X8_v75+10]
					object obj20 = 0 & 0x80000000L;
					bool flag9 = obj20 == null;
					object obj21 = !flag9;
					vector5 = _2;
					num12 = num6;
					collider3 = null;
					if (obj21 == null)
					{
						bool flag10 = obj9 == null;
						obj14 = 0;
						queryTriggerInteraction = QueryTriggerInteraction.Ignore;
						vector5 = _2;
						obj15 = obj4;
						num12 = num6;
						collider3 = null;
						if (!flag10)
						{
							// not recovered: Unmanaged memory load: [v204 @ X20_v6 (UnityEngine.Object)+20]
							bool flag11 = (nint)0 == 0;
							obj14 = 0;
							queryTriggerInteraction = QueryTriggerInteraction.Ignore;
							vector5 = _2;
							obj15 = obj4;
							num12 = num6;
							collider3 = null;
							if (!flag11)
							{
								// not recovered: Unmanaged memory load: [v204 @ X20_v6 (UnityEngine.Object)+20]
								Transform transform = ((Component)0).transform;
								bool flag12 = (object)transform == null;
								obj14 = 0;
								queryTriggerInteraction = QueryTriggerInteraction.Ignore;
								vector5 = _2;
								obj15 = obj4;
								num12 = num6;
								collider3 = null;
								if (!flag12)
								{
									Vector3 position = transform.position;
									// not recovered: Unmanaged memory load: [v204 @ X20_v6 (UnityEngine.Object)+20]
									bool flag13 = (nint)0 == 0;
									obj14 = 0;
									queryTriggerInteraction = QueryTriggerInteraction.Ignore;
									vector5 = _2;
									obj15 = obj4;
									num12 = num6;
									collider3 = null;
									if (!flag13)
									{
										// not recovered: Unmanaged memory load: [v204 @ X20_v6 (UnityEngine.Object)+20]
										Transform transform2 = ((Component)0).transform;
										bool flag14 = (object)transform2 == null;
										obj14 = 0;
										queryTriggerInteraction = QueryTriggerInteraction.Ignore;
										vector5 = _2;
										obj15 = obj4;
										num12 = num6;
										collider3 = null;
										if (!flag14)
										{
											Vector3 forward = transform2.forward;
											Vector3 vector6 = vector3;
											// not recovered: Unmanaged memory load: [A1E014]
											object obj22 = vector6 * 0;
											float num13 = num10;
											// not recovered: Unmanaged memory load: [A1E014]
											float num14 = num13 * 0f;
											Vector3 vector7 = vector3 - obj22;
											float num15 = num10 - num14;
											bool flag15 = _0024UPWSQA(_1, _2, vector7, num15, out var _5);
											bool flag16 = !flag15;
											Collider collider4 = null;
											if (!flag16)
											{
												float num16 = _5;
												// not recovered: Unmanaged memory load: [A1DFD4]
												bool flag17 = !(num16 > 0f);
												collider4 = null;
												if (!flag17)
												{
													bool flag18 = !(_5 < num9);
													collider4 = null;
													if (!flag18)
													{
														float num17 = (float)_2 * _5;
														float num18 = num6 * _5;
														float num19 = (float)obj4 * _5;
														object obj23 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref num, 8));
														float num20 = (float)_1 + num17;
														float num21 = (float)raycastHit2 + num18;
														float num22 = num11 + num19;
														// not recovered: Method not found @1833880
														flag19 = true;
														collider2 = null;
														num8 = num5;
														num9 = _5;
														collider4 = null;
													}
												}
											}
											// not recovered: Unmanaged memory load: [3CD4870]
											object obj24 = 0;
											object obj25 = obj24;
											bool flag20 = flag19;
											Collider collider5 = collider2;
											float num23 = num8;
											float num24 = num9;
											object obj26 = 0;
											bool flag25;
											do
											{
												// not recovered: Unmanaged memory load: [v264 @ X25_v20+98]
												object obj27 = 0;
												object obj28 = obj26;
												// not recovered: Unmanaged memory load: [A1DCD0]
												object obj29 = obj28 * 0;
												// not recovered: Unmanaged memory load: [A1DC34]
												object obj30 = obj29 + 0;
												// not recovered: Unmanaged memory load: [v363 @ X8_v83+24]
												object obj31 = obj30 * 0;
												// not recovered: Unmanaged memory load: [v363 @ X8_v83+2C]
												object obj32 = obj30 * 0;
												num7 = (float)vector7 + (float)obj31;
												float _6 = num15 + (float)obj32;
												bool flag21 = _0024UPWSQA(_1, _2, (Vector3)num7, _6, out _5);
												bool flag22 = !flag21;
												vector5 = _2;
												num12 = num6;
												num10 = num11;
												raycastHit = raycastHit2;
												vector3 = _1;
												if (!flag22)
												{
													float num25 = _5;
													// not recovered: Unmanaged memory load: [A1DFD4]
													bool flag23 = !(num25 > 0f);
													vector5 = _2;
													num12 = num6;
													num10 = num11;
													// not recovered: Unmanaged memory load: [A1DFD4]
													raycastHit = (RaycastHit)0;
													vector3 = (Vector3)_5;
													if (!flag23)
													{
														bool flag24 = !(_5 < num24);
														vector5 = _2;
														num12 = num6;
														num10 = num11;
														raycastHit = (RaycastHit)num24;
														vector3 = (Vector3)_5;
														if (!flag24)
														{
															float num26 = (float)_2 * _5;
															float num27 = (float)obj4 * _5;
															object obj33 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref num, 8));
															raycastHit = (RaycastHit)(_1 + num26);
															num10 = num11 + num27;
															// not recovered: Method not found @1833880
															obj25 = obj24;
															flag20 = false;
															vector5 = vector2;
															num12 = num5;
															collider5 = null;
															num23 = num5;
															num = (float)raycastHit;
															num24 = _5;
															collider4 = null;
															vector3 = vector;
														}
													}
												}
												obj26++;
												flag25 = (nint)obj26 != 4;
												flag19 = flag20;
												collider2 = collider5;
												num8 = num23;
												num9 = num24;
												collider3 = collider4;
											}
											while (flag25);
											goto IL_062f;
										}
									}
								}
							}
						}
						goto IL_16f5;
					}
				}
			}
		}
		goto IL_062f;
		IL_2064:
		_0024MNrMsc obj34 = default;
		bool flag26 = obj34 == (_0024MNrMsc)(object)0;
		object obj35 = !flag26;
		float num29;
		float num28 = num29;
		Component component = default;
		Collider collider6;
		_0024MNrMsc obj37;
		if (obj35 == null)
		{
			bool flag27 = (object)component == null;
			object obj36 = !flag27;
			_0024MNrMsc result = obj34;
			num28 = num29;
			obj37 = obj34;
			if (obj36 == null)
			{
				_0024MNrMsc obj38 = default;
				((_0024MNrMsc*)(nint)obj38)->_0024qKSOgT = (Vector3)num;
				System.Runtime.CompilerServices.Unsafe.Write(&((_0024MNrMsc*)(nint)obj38)->_0024XflZMH, collider6);
				((_0024MNrMsc*)(nint)obj38)->_0024vSfRji = flag19;
				return result;
			}
			goto IL_1938;
		}
		goto IL_1947;
		IL_1938:
		// not recovered: Method not found @186C100
		goto IL_1947;
		IL_16f5:
		NullReferenceException ex = new NullReferenceException();
		NullReferenceException ex2;
		if ((nint)collider3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			num29 = num28;
			component = (Component)1;
			collider6 = collider2;
		}
		else
		{
			bool flag28 = (nint)collider3 != 1;
			ex2 = ex;
			if (flag28)
			{
				goto IL_2055;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			num29 = num28;
			object obj39 = default;
			obj34 = (_0024MNrMsc)obj39;
			collider6 = collider2;
		}
		_0024MNrMsc obj40 = default;
		Vector3 vector8 = obj40._0024qKSOgT;
		if (obj40._0024qKSOgT == (Vector3)(object)0)
		{
			goto IL_2064;
		}
		float x = vector8.x;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj41 = 0;
		// not recovered: Unmanaged memory load: [v1282 @ X8_v24 (System.Single)+126]
		object obj42 = 0;
		// not recovered: Unmanaged memory load: [v1282 @ X8_v24 (System.Single)+126]
		if ((nint)0 == 0)
		{
			goto IL_188b;
		}
		// not recovered: Unmanaged memory load: [v1282 @ X8_v24 (System.Single)+90]
		object obj43 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v1580 @ X10_v16-8]
			if (0 == (nint)obj41)
			{
				break;
			}
			obj42--;
			obj43 += 16;
			if ((nint)obj42 != 1)
			{
				continue;
			}
			goto IL_188b;
		}
		float num30 = x + (float)obj43;
		float num31 = num30 + 304f;
		goto IL_20b8;
		IL_188b:
		// not recovered: Method not found @186D9C8
		queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
		goto IL_20b8;
		IL_062f:
		// not recovered: Unmanaged memory load: [3CD5520]
		object obj44 = 0;
		object obj45 = obj44;
		// not recovered: Unmanaged memory load: [v380 @ X0_v46+98]
		object obj46 = 0;
		bool flag29 = obj46 == null;
		obj14 = 0;
		queryTriggerInteraction = QueryTriggerInteraction.Ignore;
		obj15 = obj4;
		if (flag29)
		{
			goto IL_16f5;
		}
		// not recovered: Unmanaged memory load: [3CD4C58]
		GorillaBodyRig gorillaBodyRig = (GorillaBodyRig)0;
		List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)obj46).GetEnumerator();
		obj14 = 0;
		bool _7 = false;
		queryTriggerInteraction = QueryTriggerInteraction.Ignore;
		float _8 = 0f;
		obj15 = obj4;
		List<System.__Canon>.Enumerator enumerator2 = default;
		vector3 = (Vector3)enumerator2;
		List<System.__Canon>.Enumerator enumerator3 = default;
		while (enumerator3.MoveNext())
		{
			bool flag30 = (object)component == null;
			Component component2 = null;
			obj34 = (_0024MNrMsc)0;
			obj40 = (_0024MNrMsc)(&enumerator3);
			collider3 = null;
			if (!flag30)
			{
				// not recovered: Unmanaged memory load: [v1050 @ stack_-140_v6 (UnityEngine.Component)+54]
				vector3 = (Vector3)0;
				// not recovered: Unmanaged memory load: [v1050 @ stack_-140_v6 (UnityEngine.Component)+54]
				GorillaBodyRig _9;
				if ((nint)0 > (nint)0)
				{
					_9 = null;
				}
				else
				{
					// not recovered: Unmanaged memory load: [v1050 @ stack_-140_v6 (UnityEngine.Component)+38]
					_9 = (GorillaBodyRig)0;
				}
				Transform transform3 = component.transform;
				bool flag31 = (object)transform3 == null;
				component2 = null;
				obj34 = (_0024MNrMsc)0;
				obj40 = (_0024MNrMsc)(&enumerator3);
				collider3 = null;
				if (!flag31)
				{
					Vector3 position2 = transform3.position;
					float num32 = _0024caFmCh(_1, vector3, num28);
					bool flag32 = _0024mwKgyA._0024NVqBtl(_9, _1, _2, out _8, out _7, num32);
					bool flag33 = !flag32;
					obj14 = 0;
					queryTriggerInteraction = (QueryTriggerInteraction)(int)(&_7);
					vector5 = _2;
					obj15 = obj4;
					num12 = num6;
					num10 = num11;
					raycastHit = raycastHit2;
					vector3 = _1;
					num7 = num32;
					if (!flag33)
					{
						bool flag25 = !(_8 < num9);
						obj14 = 0;
						queryTriggerInteraction = (QueryTriggerInteraction)(int)(&_7);
						vector5 = _2;
						obj15 = obj4;
						num12 = num6;
						num10 = num11;
						raycastHit = (RaycastHit)num9;
						vector3 = (Vector3)_8;
						num7 = num32;
						if (!flag25)
						{
							object obj47 = _2 * _8;
							float num33 = num6 * _8;
							object obj48 = obj4 * _8;
							raycastHit = (RaycastHit)(_1 + obj47);
							vector3 = (Vector3)(raycastHit2 + num33);
							num10 = num11 + (float)obj48;
							object obj49 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref num, 8));
							// not recovered: Method not found @1833880
							object obj50 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref num, 14));
							// not recovered: Method not found @1833880
							obj14 = 0;
							queryTriggerInteraction = (QueryTriggerInteraction)(int)(&_7);
							flag19 = _7;
							vector5 = vector2;
							obj15 = obj4;
							num12 = num5;
							collider2 = null;
							num8 = num5;
							num = (float)raycastHit;
							num9 = _8;
							num7 = num32;
						}
					}
					continue;
				}
			}
			else
			{
				NullReferenceException ex3 = new NullReferenceException();
			}
			NullReferenceException ex4 = new NullReferenceException();
			num29 = num28;
			collider6 = collider2;
			NullReferenceException ex5 = new NullReferenceException();
			NullReferenceException ex6 = new NullReferenceException();
			NullReferenceException ex7 = new NullReferenceException();
			num28 = num29;
			component = component2;
			collider2 = collider6;
			goto IL_16f5;
		}
		// not recovered: Method not found @277284C
		obj40 = (_0024MNrMsc)(&enumerator3);
		collider3 = null;
		obj37 = (_0024MNrMsc)(&enumerator3);
		goto IL_1938;
		IL_2055:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		_0024MNrMsc result2 = default;
		return result2;
		IL_20b8:
		// not recovered: Unmanaged memory load: [v1703 @ X0_v30 (System.Single)+8]
		collider3 = (Collider)0;
		// not recovered: Indirect call: v1703.m_value (System.Single) (should have been resolved before IL gen)
		goto IL_2064;
		IL_1947:
		OutOfMemoryException ex8 = new OutOfMemoryException();
		ex2 = (NullReferenceException)(object)ex8;
		goto IL_2055;
	}

	[Token(Token = "0x60011BC")]
	[Address(RVA = "0x1A2BFA4", Offset = "0x1A27FA4", Length = "0xF0")]
	private static bool _0024OEUcyu(RemotePlayer _1)
	{
		bool result;
		if ((bool)_1)
		{
			if ((object)_1 != null)
			{
				result = _1._0024wvutya;
				if (~(_1._0024wvutya ? 1u : 0u) != 0)
				{
					goto IL_0199;
				}
				if (!_1.rig)
				{
					goto IL_0178;
				}
				if ((object)_1.rig != null)
				{
					GameObject gameObject = _1.rig.gameObject;
					if ((object)gameObject != null)
					{
						if (!gameObject.activeSelf || !_1.head)
						{
							goto IL_0178;
						}
						bool flag = _0024GBSkKC(_1.Id);
						result = (byte)((flag ? 1u : 0u) ^ 1u) != 0;
						goto IL_0199;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_0178;
		IL_0178:
		result = false;
		goto IL_0199;
		IL_0199:
		return result;
	}

	[Token(Token = "0x60011BD")]
	[Address(RVA = "0x1A2C240", Offset = "0x1A28240", Length = "0x118")]
	public static GorillaBodyRig _0024DgHuOq(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v64 @ X0_v6+98]
		object obj3 = 0;
		GorillaBodyRig result;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 != null)
			{
				RemotePlayer remotePlayer = ((PlayerNetwork)obj3)._0024AynqvE(_1);
				bool flag = remotePlayer;
				bool flag2 = !flag;
				result = null;
				if (!flag2)
				{
					if ((object)remotePlayer == null)
					{
						goto IL_0111;
					}
					result = remotePlayer.rig;
				}
				goto IL_010c;
			}
		}
		else
		{
			bool flag3 = (UnityEngine.Object)null;
			bool flag4 = !flag3;
			object obj4 = !flag4;
			result = null;
			if (obj4 == null)
			{
				goto IL_010c;
			}
		}
		goto IL_0111;
		IL_010c:
		return result;
		IL_0111:
		return (GorillaBodyRig)(object)new NullReferenceException();
	}

	[Token(Token = "0x60011BE")]
	[Address(RVA = "0x1A2C358", Offset = "0x1A28358", Length = "0x760")]
	private unsafe void _0024JYJgRj(string _1, Vector3 _2, Vector3 _3, float _4)
	{
		PlayerNetwork playerNetwork = _0024VJkRuc;
		bool flag = (object)_0024VJkRuc == null;
		object obj2 = default;
		object obj = obj2;
		object obj4 = default;
		object obj3 = obj4;
		Vector3 vector2 = default;
		Vector3 vector = vector2;
		object obj6 = default;
		object obj5 = obj6;
		float num2 = default;
		float num = num2;
		Vector3 vector4 = default;
		Vector3 vector3 = vector4;
		float num4 = default;
		float num3 = num4;
		bool flag4 = default;
		if (!flag)
		{
			List<RemotePlayer> list = playerNetwork._0024SPMkvf;
			bool flag2 = playerNetwork._0024SPMkvf == null;
			obj = obj2;
			obj3 = obj4;
			vector = vector2;
			obj5 = obj6;
			num = num2;
			vector3 = vector4;
			num3 = num4;
			if (!flag2)
			{
				nint num5 = (nint)list;
				// not recovered: Unmanaged memory load: [3CD5130]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v275 @ X8_v7 (Il2CppClass<System.Collections.Generic.List`1<RemotePlayer>>)+126]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v275 @ X8_v7 (Il2CppClass<System.Collections.Generic.List`1<RemotePlayer>>)+126]
				if ((nint)0 == 0)
				{
					goto IL_0154;
				}
				// not recovered: Unmanaged memory load: [v275 @ X8_v7 (Il2CppClass<System.Collections.Generic.List`1<RemotePlayer>>)+90]
				object obj9 = (nint)0 + (nint)8;
				bool flag3 = flag4;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v428 @ X10_v37-8]
					object obj10 = 0 - obj7;
					// not recovered: Unmanaged memory load: [v428 @ X10_v37-8]
					if (0 == (nint)obj7)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v275 @ X8_v7 (Il2CppClass<System.Collections.Generic.List`1<RemotePlayer>>)+126]
					obj8 = -1;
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
					goto IL_0154;
				}
				obj8 = obj9;
				object obj11 = num5 + obj9;
				object obj12 = obj11 + 304;
				flag4 = flag3;
				obj7 = obj9;
				goto IL_0e28;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		// not recovered: Method not found @186C100
		goto IL_0d5e;
		IL_074f:
		NullReferenceException ex2 = new NullReferenceException();
		obj2 = obj;
		obj4 = obj3;
		vector2 = vector;
		obj6 = obj5;
		num2 = num;
		vector4 = vector3;
		num4 = num3;
		goto IL_1029;
		IL_0e28:
		// not recovered: Unmanaged memory load: [3CD5540]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [v458 @ X0_v13+8]
		string text = (string)0;
		// not recovered: Indirect call: [v458 @ X0_v13] (should have been resolved before IL gen)
		RemotePlayer remotePlayer = default;
		bool flag6 = (object)remotePlayer == null;
		float _5 = 0f;
		object obj30 = default;
		string text2 = default;
		nint num7;
		if (!flag6)
		{
			// not recovered: Unmanaged memory load: [3CD4D10]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [3CD5138]
			object obj15 = 0;
			num = num2;
			_5 = 0f;
			vector3 = vector4;
			num3 = num4;
			object obj16 = 0;
			object obj17 = 0;
			RemotePlayer remotePlayer2 = remotePlayer;
			GorillaBodyRig gorillaBodyRig = null;
			RemotePlayer remotePlayer3 = default;
			object obj26 = default;
			while (true)
			{
				obj = obj2;
				obj3 = obj4;
				vector = vector2;
				obj5 = obj6;
				bool _6;
				object obj24;
				while (true)
				{
					nint num6 = (nint)remotePlayer2;
					// not recovered: Unmanaged memory load: [v730 @ X8_v17 (Il2CppClass<RemotePlayer>)+126]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v730 @ X8_v17 (Il2CppClass<RemotePlayer>)+126]
					if ((nint)0 == 0)
					{
						goto IL_02a1;
					}
					// not recovered: Unmanaged memory load: [v730 @ X8_v17 (Il2CppClass<RemotePlayer>)+90]
					object obj18 = (nint)0 + (nint)8;
					bool flag7 = flag4;
					object obj7;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v792 @ X10_v32-8]
						object obj10 = 0 - obj14;
						// not recovered: Unmanaged memory load: [v792 @ X10_v32-8]
						if (0 == (nint)obj14)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v730 @ X8_v17 (Il2CppClass<RemotePlayer>)+126]
						obj8 = -1;
						obj10 = obj8 - 1;
						bool flag5 = obj10 == null;
						obj7 = obj18 + 16;
						flag4 = (nint)obj8 != 1;
						flag7 = flag4;
						obj18 = obj7;
						if (flag4)
						{
							continue;
						}
						goto IL_02a1;
					}
					obj8 = obj18;
					object obj19 = num6 + obj18;
					object obj20 = obj19 + 304;
					flag4 = flag7;
					obj7 = obj18;
					goto IL_0eba;
					IL_0712:
					obj2 = obj;
					obj4 = obj3;
					vector2 = vector;
					obj6 = obj5;
					num2 = num;
					vector4 = vector3;
					num4 = num3;
					goto IL_1029;
					IL_03e2:
					// not recovered: Method not found @186D9C8
					num7 = unchecked((nint)null);
					goto IL_0f40;
					IL_0f40:
					// not recovered: Unmanaged memory load: [v1068 @ X0_v77+8]
					text = (string)0;
					// not recovered: Indirect call: [v1068 @ X0_v77] (should have been resolved before IL gen)
					bool flag8 = obj17 == null;
					object obj21 = !flag8;
					if (obj21 == null)
					{
						obj17 = 1;
					}
					if (_0024OEUcyu(remotePlayer3))
					{
						if ((object)remotePlayer3 == null)
						{
							goto IL_074f;
						}
						bool flag9 = remotePlayer3.Id == text2;
						bool flag10 = !flag9;
						num7 = unchecked((nint)null);
						text = text2;
						if (flag10)
						{
							bool flag11 = obj16 == null;
							object obj22 = !flag11;
							if (obj22 == null)
							{
								obj16 = 1;
							}
							bool flag12 = _0024RcjOSv._0024csWoWS(remotePlayer3.Id);
							bool flag13 = !flag12;
							object obj23 = !flag13;
							num7 = unchecked((nint)null);
							text = null;
							if (obj23 == null)
							{
								bool flag14 = _0024mwKgyA._0024NVqBtl(remotePlayer3.rig, vector4, vector2, out _5, out _6);
								bool flag15 = !flag14;
								obj = obj2;
								obj24 = 0;
								obj3 = obj4;
								vector = vector2;
								obj5 = obj6;
								num = num2;
								vector3 = vector4;
								num3 = 0f;
								num7 = (nint)(&_6);
								text = (string)(&_5);
								if (!flag15)
								{
									// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
									// not recovered: Unmanaged memory load: [A1D90C]
									nint num8 = 0;
									// not recovered: Unmanaged memory load: [A1D90C]
									object obj10 = num8 - 0;
									bool flag5 = obj10 == null;
									// not recovered: Unmanaged memory load: [A1D90C]
									nint num9 = 0;
									// not recovered: Unmanaged memory load: [A1D90C]
									flag4 = num9 >= 0;
									obj = obj2;
									obj24 = 0;
									obj3 = obj4;
									vector = vector2;
									obj5 = obj6;
									num = num4;
									vector3 = (Vector3)_5;
									num3 = 0f;
									num7 = (nint)(&_6);
									text = (string)(&_5);
									if (!flag4)
									{
										goto IL_0666;
									}
								}
							}
						}
					}
					bool flag16 = (object)remotePlayer == null;
					flag6 = !flag16;
					remotePlayer2 = remotePlayer;
					if (flag6)
					{
						continue;
					}
					goto IL_0712;
					IL_02a1:
					// not recovered: Method not found @186D9C8
					num7 = unchecked((nint)null);
					goto IL_0eba;
					IL_0eba:
					// not recovered: Unmanaged memory load: [v819 @ X0_v23+8]
					text = (string)0;
					// not recovered: Indirect call: [v819 @ X0_v23] (should have been resolved before IL gen)
					object obj25 = obj26 & 1;
					if (obj25 == null)
					{
						break;
					}
					if ((object)remotePlayer != null)
					{
						nint num10 = (nint)remotePlayer;
						// not recovered: Unmanaged memory load: [v928 @ X8_v49 (Il2CppClass<RemotePlayer>)+126]
						obj8 = 0;
						// not recovered: Unmanaged memory load: [v928 @ X8_v49 (Il2CppClass<RemotePlayer>)+126]
						if ((nint)0 == 0)
						{
							goto IL_03e2;
						}
						// not recovered: Unmanaged memory load: [v928 @ X8_v49 (Il2CppClass<RemotePlayer>)+90]
						object obj27 = (nint)0 + (nint)8;
						bool flag17 = flag4;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v1028 @ X10_v27-8]
							object obj10 = 0 - obj15;
							// not recovered: Unmanaged memory load: [v1028 @ X10_v27-8]
							if (0 == (nint)obj15)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v928 @ X8_v49 (Il2CppClass<RemotePlayer>)+126]
							obj8 = -1;
							obj10 = obj8 - 1;
							bool flag5 = obj10 == null;
							obj7 = obj27 + 16;
							flag4 = (nint)obj8 != 1;
							flag17 = flag4;
							obj27 = obj7;
							if (flag4)
							{
								continue;
							}
							goto IL_03e2;
						}
						obj8 = obj27;
						object obj28 = num10 + obj27;
						object obj29 = obj28 + 304;
						flag4 = flag17;
						obj7 = obj27;
						goto IL_0f40;
					}
					NullReferenceException ex3 = new NullReferenceException();
					goto IL_0712;
				}
				break;
				IL_0666:
				gorillaBodyRig = remotePlayer3.rig;
				bool flag18 = (object)remotePlayer == null;
				flag6 = !flag18;
				obj24 = 0;
				num = num4;
				vector3 = (Vector3)_5;
				num3 = 0f;
				remotePlayer2 = remotePlayer;
				num7 = (nint)(&_6);
				if (flag6)
				{
					continue;
				}
				obj24 = 0;
				num2 = num4;
				vector4 = (Vector3)_5;
				num4 = 0f;
				num7 = (nint)(&_6);
				text = (string)(&_5);
				goto IL_1029;
			}
			NullReferenceException ex4 = (NullReferenceException)(&obj30);
			nint num11 = (nint)ex4;
			if (ex4 == null)
			{
				goto IL_107e;
			}
			object obj31 = num11;
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj32 = 0;
			// not recovered: Unmanaged memory load: [v934 @ X8_v44+126]
			object obj33 = 0;
			// not recovered: Unmanaged memory load: [v934 @ X8_v44+126]
			if ((nint)0 == 0)
			{
				goto IL_086b;
			}
			// not recovered: Unmanaged memory load: [v934 @ X8_v44+90]
			object obj34 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1049 @ X10_v20-8]
				if (0 == (nint)obj32)
				{
					break;
				}
				obj33--;
				obj34 += 16;
				if ((nint)obj33 != 1)
				{
					continue;
				}
				goto IL_086b;
			}
			object obj35 = obj31 + obj34;
			object obj36 = obj35 + 304;
			goto IL_10b7;
		}
		goto IL_1029;
		IL_10b7:
		// not recovered: Unmanaged memory load: [v1079 @ X0_v69+8]
		text = (string)0;
		// not recovered: Indirect call: [v1079 @ X0_v69] (should have been resolved before IL gen)
		goto IL_107e;
		IL_086b:
		// not recovered: Method not found @186D9C8
		num7 = unchecked((nint)null);
		goto IL_10b7;
		IL_0d5e:
		OutOfMemoryException ex5 = new OutOfMemoryException();
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_1029:
		NullReferenceException ex6 = new NullReferenceException();
		obj = obj2;
		obj3 = obj4;
		vector = vector2;
		obj5 = obj6;
		num = num2;
		vector3 = vector4;
		num3 = num4;
		goto IL_074f;
		IL_107e:
		NullReferenceException ex7 = (NullReferenceException)(&obj30);
		text2 = text;
		goto IL_0d5e;
		IL_0154:
		// not recovered: Method not found @186D9C8
		num7 = unchecked((nint)null);
		goto IL_0e28;
	}

	[Token(Token = "0x60011BF")]
	[Address(RVA = "0x1A2BF04", Offset = "0x1A27F04", Length = "0xA0")]
	private static bool _0024UPWSQA(Vector3 _1, Vector3 _2, Vector3 _3, float _4, out float _5)
	{
		_5.m_value = 0f;
		object obj = _1 - _3;
		object obj3 = default;
		object obj4 = default;
		object obj2 = obj3 - obj4;
		object obj5 = default;
		float num = (float)obj5 - _4;
		object obj6 = obj * obj;
		object obj7 = obj2 * obj2;
		object obj8 = _2 * obj;
		object obj10 = default;
		object obj9 = obj10 * obj2;
		object obj12 = default;
		object obj11 = obj12 * obj12;
		object obj13 = obj6 + obj7;
		float num2 = num * num;
		object obj14 = default;
		float num3 = (float)obj14 * num;
		object obj15 = obj8 + obj9;
		float num4 = num2 + (float)obj13;
		float num5 = num3 + (float)obj15;
		float num6 = num4 - (float)obj11;
		bool result;
		if (num6 > 0f)
		{
			bool flag = num5 > 0f;
			result = false;
			if (flag)
			{
				goto IL_01c0;
			}
		}
		float num7 = num5 * num5;
		float num8 = num7 - num6;
		if (!(num8 < 0f))
		{
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			object obj16 = 0f - num5;
			float num9 = (float)obj16 - num8;
			if (num9 < 0f)
			{
				num9 = 0f;
			}
			_5.m_value = num9;
			result = true;
		}
		else
		{
			result = false;
		}
		goto IL_01c0;
		IL_01c0:
		return result;
	}

	[Token(Token = "0x60011C0")]
	[Address(RVA = "0x1A2CAB8", Offset = "0x1A28AB8", Length = "0x310")]
	public static void _0024QUmAQT(string _1, float _2, Vector3 _3, bool _4, bool _5)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v88 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		double num;
		float num2;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v93 @ X22_v3 (UnityEngine.Object)+98]
			if (!(UnityEngine.Object)0 || string.IsNullOrEmpty(_1))
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v93 @ X22_v3 (UnityEngine.Object)+90]
			if ((nint)0 != 0)
			{
				_ = 10;
				// not recovered: Method not found @3AE3D50
				float num3 = default;
				if (_2 < 0f)
				{
					if ((double)_2 == -0.5)
					{
						num = -1.0;
						num2 = num3;
						goto IL_04b4;
					}
					num2 = _2 + -0.5f;
					// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
				}
				else
				{
					if ((double)_2 == 0.5)
					{
						num = 1.0;
						num2 = num3;
						goto IL_04b4;
					}
					num2 = _2 + 0.5f;
					// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				}
				goto IL_04fe;
			}
		}
		goto IL_0488;
		IL_0488:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0496;
		IL_04b4:
		double num4 = (double)num2 + num;
		object obj5 = num2 & 1;
		bool flag = obj5 == null;
		object obj6 = !flag;
		if (obj6 != null)
		{
			num2 = (float)num4;
		}
		goto IL_04fe;
		IL_0496:
		throw new IndexOutOfRangeException();
		IL_04fe:
		float num5 = num2 - 65535f;
		bool flag2 = num5 < 0f;
		object obj7 = num2 ^ 0xFFFF;
		object obj8 = num2 ^ num5;
		object obj9 = obj7 & obj8;
		bool flag3 = (nint)obj9 < 0;
		bool flag4 = flag2 == flag3;
		object obj10 = !flag4;
		object obj11 = ~obj10;
		float num6 = ((obj11 != null) ? 65535f : num2);
		// not recovered: Unmanaged memory load: [v93 @ X22_v3 (UnityEngine.Object)+90]
		if ((nint)0 != 0)
		{
			object obj12 = ~num6;
			object obj13 = num6 & obj12;
			// not recovered: Unmanaged memory load: [v93 @ X22_v3 (UnityEngine.Object)+90]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [v93 @ X22_v3 (UnityEngine.Object)+90]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v200 @ X9_v7+18]
				bool flag5 = (nint)0 < (nint)2;
				object obj15 = !flag5;
				// not recovered: Unmanaged memory load: [v200 @ X9_v7+18]
				object obj16 = -2;
				bool flag6 = obj16 == null;
				object obj17 = ~obj15;
				object obj18 = obj17 | flag6;
				if (obj18 != null)
				{
					goto IL_0496;
				}
				object obj19 = obj13 >> 8;
				// not recovered: Unmanaged memory load: [v93 @ X22_v3 (UnityEngine.Object)+90]
				int _6 = default;
				_0024kVySEe((byte[])0, ref _6, _3);
				// not recovered: Unmanaged memory load: [v93 @ X22_v3 (UnityEngine.Object)+90]
				object obj20 = 0;
				bool flag7 = !_5;
				object obj21 = !flag7;
				object obj22 = ~obj21;
				if (obj22 == null)
				{
					object obj23 = 2;
				}
				else
				{
					object obj23 = 0;
				}
				// not recovered: Unmanaged memory load: [v93 @ X22_v3 (UnityEngine.Object)+90]
				if ((nint)0 != 0)
				{
					int num7 = _6;
					// not recovered: Unmanaged memory load: [v203 @ X9_v8+18]
					bool flag8 = (nint)num7 < (nint)0;
					object obj24 = !flag8;
					if (obj24 != null)
					{
						goto IL_0496;
					}
					// not recovered: Not implemented instruction: "Instruction BFXIL not yet implemented."
					// not recovered: Unmanaged memory load: [v93 @ X22_v3 (UnityEngine.Object)+90]
					object obj25 = (nint)0 + (nint)_6;
					// not recovered: Unmanaged memory load: [v93 @ X22_v3 (UnityEngine.Object)+98]
					if ((nint)0 != 0)
					{
						int _7 = _6 + 1;
						// not recovered: Unmanaged memory load: [v93 @ X22_v3 (UnityEngine.Object)+98]
						nint num8 = 0;
						// not recovered: Unmanaged memory load: [v93 @ X22_v3 (UnityEngine.Object)+90]
						((PlayerNetwork)num8)._0024QVlDOa(_1, (byte[])0, _7, _4: true);
						bool flag9 = !_4;
						float _8 = _2;
						if (!flag9)
						{
							bool flag10 = _0024DRLGrD(_1);
							bool flag11 = !flag10;
							object obj26 = !flag11;
							object obj27 = ~obj26;
							_8 = ((obj27 != null) ? _2 : 0f);
						}
						_0024uJNaVh._0024lBmirJ(_1, _8);
						return;
					}
				}
			}
		}
		goto IL_0488;
	}

	[Token(Token = "0x60011C1")]
	[Address(RVA = "0x1A2C094", Offset = "0x1A28094", Length = "0x1AC")]
	public static bool _0024GBSkKC(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v70 @ X0_v6+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = _1 == null;
		bool result = false;
		if (!flag2)
		{
			bool flag3 = !flag;
			result = false;
			if (!flag3)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v220 @ X0_v14+98]
				object obj5 = 0;
				object obj6 = obj5;
				if (obj5 != null)
				{
					// not recovered: Unmanaged memory load: [v223 @ X8_v14+80]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v223 @ X8_v14+80]
						if (!((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)_1, out var value))
						{
							goto IL_01f3;
						}
						if (value != null)
						{
							// not recovered: Unmanaged memory load: [v143 @ stack_-28_v4 (System.__Canon)+E0]
							bool flag4 = (nint)0 == 0;
							System.__Canon _Canon = value;
							if (!flag4)
							{
								float time = Time.time;
								if (value == null)
								{
									goto IL_020f;
								}
								// not recovered: Unmanaged memory load: [v143 @ stack_-28_v4 (System.__Canon)+D8]
								bool flag5 = time < 0f;
								_Canon = value;
								if (flag5)
								{
									result = true;
									goto IL_022f;
								}
							}
							// not recovered: Unmanaged memory load: [v253 @ X8_v20 (System.__Canon)+78]
							if ((nint)0 == 0)
							{
								goto IL_01f3;
							}
							float time2 = Time.time;
							if (value != null)
							{
								float num = time2;
								// not recovered: Unmanaged memory load: [v143 @ stack_-28_v4 (System.__Canon)+7C]
								float num2 = num - 0f;
								bool flag6 = num2 < 0f;
								result = flag6;
								goto IL_022f;
							}
						}
					}
				}
				goto IL_020f;
			}
		}
		goto IL_022f;
		IL_01f3:
		result = false;
		goto IL_022f;
		IL_022f:
		return result;
		IL_020f:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60011C2")]
	[Address(RVA = "0x1A2CFD4", Offset = "0x1A28FD4", Length = "0x560")]
	public static void _0024DmMfRY(string _1, Vector3 _2, float _3, float _4)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v94 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v99 @ X19_v3 (UnityEngine.Object)+B0]
		if (!(UnityEngine.Object)0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v250 @ X0_v19+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v417 @ X8_v14+10]
		object obj8 = 0 & 0x80000000L;
		bool flag = obj8 == null;
		object obj9 = !flag;
		if (obj9 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v99 @ X19_v3 (UnityEngine.Object)+B0]
		Vector3 position = ((Transform)0).position;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj10 = 0;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		object obj11 = obj10;
		// not recovered: Unmanaged memory load: [v427 @ X8_v16+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v429 @ X8_v17+24]
		float num = 0f * _3;
		// not recovered: Unmanaged memory load: [v429 @ X8_v17+2C]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [A1DE08]
		object obj13 = num2 * 0;
		float num3 = (float)_2 + num;
		object obj15 = default;
		object obj14 = obj15 + obj13;
		float num4 = num3 - (float)_2;
		object obj16 = obj14 - obj15;
		object obj17 = obj16 * obj16;
		// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DE08]
		object obj18;
		object obj19;
		if ((nint)obj17 > 0)
		{
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			float num5 = num4 / (float)obj17;
			float num6 = num5 * 0f;
			float num7 = (float)_2 + num6;
			bool flag2 = Physics.Linecast((Vector3)num7, (Vector3)num3, 1, QueryTriggerInteraction.Ignore);
			// not recovered: Unmanaged memory load: [A1DCE0]
			obj18 = 0;
			bool flag3 = !flag2;
			obj19 = (flag2 ? 1 : 0) ^ 1;
			object obj20 = !flag3;
			object obj21 = ~obj20;
			if (obj21 == null)
			{
				// not recovered: Unmanaged memory load: [A1D998]
				obj18 = 0;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [A1DCE0]
			obj18 = 0;
			obj19 = 1;
		}
		float num8 = (float)obj18 * _3;
		// not recovered: Unmanaged memory load: [v99 @ X19_v3 (UnityEngine.Object)+E0]
		if ((nint)0 != 0)
		{
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num8))
			{
				float num9 = (float)obj17 / num8;
				float _5 = 1f - num9;
				EarEffects._0024ZTGBem(_5, _2: true);
			}
			return;
		}
		bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num8);
		object obj22 = obj17;
		if (!flag4)
		{
			float num10 = (float)obj17 / num8;
			object obj23 = obj19 & 1;
			bool flag5 = obj23 == null;
			object obj24 = !flag5;
			object obj25 = ~obj24;
			double num11;
			if (obj25 == null)
			{
				num11 = 1.0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [A1D90C]
				num11 = 0.0;
			}
			double num12 = 1.0 - (double)num10;
			float _6 = (float)num11 * (float)num12;
			EarEffects._0024ZTGBem(_6, _2: false);
			obj22 = obj17;
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj22) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)_3))
		{
			return;
		}
		bool flag6 = Vehicles._0024WGppCI;
		bool flag7 = !flag6;
		object obj26 = !flag7;
		if (obj26 != null)
		{
			return;
		}
		bool flag8 = Teams._0024UkJxAf();
		bool flag9 = !flag8;
		object obj27 = !flag9;
		if (obj27 != null)
		{
			return;
		}
		string text = ((WarNet)obj3)._0024IVYkWz;
		bool flag10 = string.IsNullOrEmpty(_1);
		bool flag11 = !flag10;
		object obj28 = !flag11;
		object obj29 = obj17;
		string _7 = null;
		if (obj28 == null)
		{
			bool flag12 = _1 == text;
			bool flag13 = !flag12;
			object obj30 = !flag13;
			obj29 = obj17;
			_7 = null;
			if (obj30 == null)
			{
				bool flag14 = Teams._0024pbHbyH(_1);
				bool flag15 = !flag14;
				object obj31 = !flag15;
				obj29 = obj17;
				_7 = _1;
				if (obj31 != null)
				{
					return;
				}
			}
		}
		float num13 = (float)obj29 / _3;
		object obj32 = obj19 & 1;
		bool flag16 = obj32 == null;
		object obj33 = !flag16;
		object obj34 = ~obj33;
		double num14 = ((obj34 != null) ? 0.25 : 1.0);
		double num15 = 1.0 - (double)num13;
		double num16 = num15 * (double)_4;
		double num17 = num15 * num16;
		float num18 = (float)num17 * (float)num14;
		if ((double)num18 < 1.0)
		{
			return;
		}
		object obj35 = obj29;
		// not recovered: Unmanaged memory load: [A1DBB4]
		float num20;
		if ((nint)obj35 > 0)
		{
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			float num19 = num4;
			// not recovered: Unmanaged memory load: [A1DBB4]
			num20 = num19 / 0f;
		}
		else
		{
			object obj36 = obj10;
			// not recovered: Unmanaged memory load: [v646 @ X8_v36+98]
			object obj37 = 0;
			// not recovered: Unmanaged memory load: [v647 @ X8_v37+18]
			num20 = 0f;
		}
		if (num15 < 0.0 || !(num15 > 1.0))
		{
			object obj38 = obj10;
			// not recovered: Unmanaged memory load: [v689 @ X8_v28+98]
			object obj39 = 0;
			// not recovered: Unmanaged memory load: [v691 @ X8_v29+18]
			object obj40 = (nint)0 * (nint)0;
			object obj41 = default;
			float num21 = num20 * (float)obj41;
			object obj43 = default;
			object obj42 = obj40 * obj43;
			Vector3 _8 = (Vector3)(num21 + obj42);
			float num22 = num18 - 1.1080827E+09f;
			bool flag17 = num22 < 0f;
			bool flag18 = num22 == 0f;
			object obj44 = num18 ^ 0x420C0000;
			object obj45 = num18 ^ num22;
			object obj46 = obj44 & obj45;
			bool flag19 = (nint)obj46 < 0;
			bool flag20 = flag17 == flag19;
			object obj47 = !flag18;
			bool _9 = (byte)((flag20 & obj47) ? 1 : 0) != 0;
			((WarNet)obj3)._0024DkqZNJ(_7, num18, _8, false, _9, false);
			// not recovered: Unmanaged memory load: [v99 @ X19_v3 (UnityEngine.Object)+E0]
			if ((nint)0 == 0)
			{
				return;
			}
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num8))
		{
		}
		EarEffects._0024Evhrbn();
	}

	[Token(Token = "0x60011C3")]
	[Address(RVA = "0x1A2D804", Offset = "0x1A29804", Length = "0x204")]
	public static bool _0024Xscigk(string _1, bool _2 = false)
	{
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v71 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v73 @ X8_v7+10]
		object obj4 = 0 & 0x80000000L;
		bool flag = obj4 == null;
		object obj5 = !flag;
		object obj9;
		if (obj5 == null)
		{
			if (!Teams._0024UkJxAf())
			{
				goto IL_009d;
			}
			if (_2)
			{
				// not recovered: Unmanaged memory load: [3CD5540]
				object obj6 = 0;
				object obj7 = obj6;
				// not recovered: Unmanaged memory load: [v118 @ X0_v42+98]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v188 @ X8_v26+14]
				obj9 = 0;
				// not recovered: Unmanaged memory load: [v188 @ X8_v26+14]
				if ((nint)0 == 0)
				{
					goto IL_01b1;
				}
				if (_0024RcjOSv._0024RNniif)
				{
					goto IL_009d;
				}
			}
		}
		goto IL_0176;
		IL_0176:
		obj9 = 0;
		goto IL_01b1;
		IL_009d:
		bool flag2 = Teams._0024pbHbyH(_1);
		bool flag3 = !flag2;
		object obj10 = !flag3;
		if (obj10 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj11 = 0;
			object obj12 = obj11;
			// not recovered: Unmanaged memory load: [v201 @ X0_v18+98]
			object obj13 = 0;
			bool flag4 = (UnityEngine.Object)obj13;
			bool flag5 = !flag4;
			UnityEngine.Object obj14 = null;
			if (!flag5)
			{
				if (obj13 == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				RemotePlayer remotePlayer = ((PlayerNetwork)obj13)._0024AynqvE(_1);
				obj14 = remotePlayer;
			}
			if ((bool)obj14)
			{
				bool flag6 = Teams._0024sHvKvU((RemotePlayer)obj14);
				obj9 = (flag6 ? 1 : 0) ^ 1;
				goto IL_01b1;
			}
		}
		goto IL_0176;
		IL_01b1:
		return (byte)(obj9 & 1) != 0;
	}

	[Token(Token = "0x60011C4")]
	[Address(RVA = "0x1A2DA08", Offset = "0x1A29A08", Length = "0x1A8")]
	public static void _0024jJQWEZ(float _1, Vector3 _2, bool _3, bool _4)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v84 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v89 @ X21_v3 (UnityEngine.Object)+E0]
		if ((nint)0 != 0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v104 @ X0_v16+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v188 @ X8_v14+10]
		object obj8 = 0 & 0x80000000L;
		bool flag = obj8 == null;
		object obj9 = !flag;
		if (obj9 == null)
		{
			bool flag2 = Teams._0024UkJxAf();
			bool flag3 = !flag2;
			object obj10 = !flag3;
			if (obj10 == null)
			{
				((WarNet)obj3)._0024DkqZNJ((string)null, _1, _2, _3, _4, false);
			}
		}
	}

	[Token(Token = "0x60011C5")]
	[Address(RVA = "0x1A2DBB0", Offset = "0x1A29BB0", Length = "0x25C")]
	public static void _0024NnModg(string _1, Vector3 _2)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v82 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v87 @ X20_v3 (UnityEngine.Object)+E0]
		if ((nint)0 != 0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v107 @ X0_v16+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v205 @ X8_v14+10]
		object obj8 = 0 & 0x80000000L;
		bool flag = obj8 == null;
		object obj9 = !flag;
		if (obj9 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD5540]
		object obj10 = 0;
		object obj11 = obj10;
		// not recovered: Unmanaged memory load: [v108 @ X0_v21+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v230 @ X8_v20+14]
		bool flag2 = (nint)0 == 0;
		object obj13 = !flag2;
		if (obj13 != null)
		{
			return;
		}
		bool flag3 = _0024uJNaVh._0024lHhBwU(_1);
		bool flag4 = !flag3;
		object obj14 = !flag4;
		if (obj14 == null)
		{
			_ = 0;
			bool flag5 = string.IsNullOrEmpty(_1);
			bool flag6 = !flag5;
			object obj15 = !flag6;
			string _3 = null;
			if (obj15 == null)
			{
				string text = ((WarNet)obj3)._0024IVYkWz;
				bool flag7 = _1 == text;
				bool flag8 = !flag7;
				object obj16 = !flag8;
				object obj17 = ~obj16;
				_3 = ((obj17 != null) ? _1 : null);
			}
			((WarNet)obj3)._0024rrWeyf(_3, _2, false, true);
		}
	}

	[Token(Token = "0x60011C6")]
	[Address(RVA = "0x1A2E6F0", Offset = "0x1A2A6F0", Length = "0x164")]
	public unsafe void _0024epbLHW(RemotePlayer _1)
	{
		if (!_1)
		{
			return;
		}
		System.__Canon value;
		System.__Canon _Canon;
		if ((object)_1 != null && _0024npslQN != null)
		{
			// not recovered: Unmanaged memory load: [3CD7BA0]
			object obj = 0;
			if (!((Dictionary<System.__Canon, System.__Canon>)(object)_0024npslQN).TryGetValue((System.__Canon)(object)_1.Id, out value))
			{
				return;
			}
			if (value != null)
			{
				// not recovered: Unmanaged memory load: [v88 @ stack_-28_v5 (System.__Canon)+E0]
				object obj2 = 0;
				// not recovered: Unmanaged memory load: [v88 @ stack_-28_v5 (System.__Canon)+E0]
				bool flag = (nint)0 == 0;
				object obj3 = (object)(&value);
				_Canon = value;
				if (!flag)
				{
					// not recovered: Unmanaged memory load: [v102 @ X20_v6+18]
					bool flag2 = (nint)0 < (nint)1;
					obj3 = (object)(&value);
					_Canon = value;
					if (!flag2)
					{
						// not recovered: Unmanaged memory load: [v102 @ X20_v6+18]
						object obj4 = 0 & 0xFFFFFFFFL;
						// not recovered: Unmanaged memory load: [v88 @ stack_-28_v5 (System.__Canon)+E0]
						object obj5 = (nint)0 + (nint)32;
						obj3 = (object)(&value);
						object obj6 = 0;
						while (true)
						{
							bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
							object obj7 = !flag3;
							if (obj7 != null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v185 @ X22_v7+v182 @ X21_v9*8]
							if ((bool)(UnityEngine.Object)0)
							{
								// not recovered: Unmanaged memory load: [v185 @ X22_v7+v182 @ X21_v9*8]
								if ((nint)0 == 0)
								{
									goto IL_0390;
								}
								// not recovered: Unmanaged memory load: [v185 @ X22_v7+v182 @ X21_v9*8]
								((Renderer)0).forceRenderingOff = false;
								obj3 = 0;
							}
							// not recovered: Unmanaged memory load: [v102 @ X20_v6+18]
							obj4 = 0;
							obj6++;
							object obj8 = obj6;
							// not recovered: Unmanaged memory load: [v102 @ X20_v6+18]
							if ((nint)obj8 < 0)
							{
								continue;
							}
							goto IL_024e;
						}
						goto IL_039e;
					}
				}
				goto IL_0273;
			}
		}
		goto IL_0390;
		IL_0273:
		object obj9 = _Canon + 224;
		obj9 = 0;
		// not recovered: Method not found @1833880
		if (value != null)
		{
			((_0024VHFNzj)(object)value)._0024oBTMrg = -2;
			object obj10 = ((_0024VHFNzj)(object)value)._0024oBTMrg + 1;
			bool flag4 = (nint)obj10 < 0;
			bool flag5 = !flag4;
			object obj11 = !flag5;
			_0024VHFNzj obj12 = (_0024VHFNzj)(object)value;
			WarNet warNet = default;
			if (obj11 == null)
			{
				warNet._0024JyajST((_0024VHFNzj)(object)value, ((_0024VHFNzj)(object)value)._0024oBTMrg, ((_0024VHFNzj)(object)value)._0024TbdjzT);
				bool flag6 = value == null;
				obj12 = (_0024VHFNzj)(object)value;
				if (flag6)
				{
					goto IL_0390;
				}
			}
			obj12._0024VUKUxk = -2;
			warNet._0024szBRKX(obj12, obj12._0024VUKUxk, obj12._0024VfAjcl);
			return;
		}
		goto IL_0390;
		IL_039e:
		throw new IndexOutOfRangeException();
		IL_0390:
		NullReferenceException ex = new NullReferenceException();
		goto IL_039e;
		IL_024e:
		bool flag7 = value == null;
		_Canon = value;
		if (!flag7)
		{
			goto IL_0273;
		}
		goto IL_0390;
	}

	[Token(Token = "0x60011C7")]
	[Address(RVA = "0x1A2CE6C", Offset = "0x1A28E6C", Length = "0x168")]
	public static bool _0024DRLGrD(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v70 @ X0_v6+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = _1 == null;
		bool result = false;
		if (!flag2)
		{
			bool flag3 = !flag;
			result = false;
			if (!flag3)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v144 @ X0_v14+98]
				object obj5 = 0;
				object obj6 = obj5;
				if (obj5 != null)
				{
					// not recovered: Unmanaged memory load: [v147 @ X8_v14+80]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v147 @ X8_v14+80]
						if (((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)_1, out var value))
						{
							if (value == null)
							{
								goto IL_0127;
							}
							// not recovered: Unmanaged memory load: [v92 @ stack_-28_v4 (System.__Canon)+B8]
							object obj7 = ~(nint)0;
							result = (byte)(obj7 >> 31) != 0;
						}
						else
						{
							result = false;
						}
						goto IL_0147;
					}
				}
				goto IL_0127;
			}
		}
		goto IL_0147;
		IL_0147:
		return result;
		IL_0127:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60011C8")]
	[Address(RVA = "0x1A2EAEC", Offset = "0x1A2AAEC", Length = "0x244")]
	public static void _0024FrzDog(Gun _1, Vector3 _2, Vector3 _3, float _4, int _5)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v89 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v94 @ X21_v3 (UnityEngine.Object)+98]
			if (!(UnityEngine.Object)0 || !_1)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v94 @ X21_v3 (UnityEngine.Object)+90]
			if ((nint)0 != 0)
			{
				_ = 9;
				if ((object)_1 != null)
				{
					bool flag = _1._0024YigsTH < 0;
					bool flag2 = _1._0024YigsTH == 0;
					int num = _1._0024YigsTH ^ _1._0024YigsTH;
					int num2 = _1._0024YigsTH & num;
					bool flag3 = num2 < 0;
					bool flag4 = flag == flag3;
					object obj5 = !flag2;
					object obj6 = flag4 & obj5;
					// not recovered: Unmanaged memory load: [v94 @ X21_v3 (UnityEngine.Object)+90]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v94 @ X21_v3 (UnityEngine.Object)+90]
						object obj7 = 0;
						// not recovered: Unmanaged memory load: [v94 @ X21_v3 (UnityEngine.Object)+90]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v212 @ X8_v12+18]
							bool flag5 = (nint)0 < (nint)2;
							object obj8 = !flag5;
							// not recovered: Unmanaged memory load: [v212 @ X8_v12+18]
							object obj9 = -2;
							bool flag6 = obj9 == null;
							object obj10 = ~obj8;
							object obj11 = obj10 | flag6;
							if (obj11 != null)
							{
								goto IL_0396;
							}
							_ = _1.typeIndex;
							// not recovered: Unmanaged memory load: [v94 @ X21_v3 (UnityEngine.Object)+90]
							int _6 = default;
							_0024kVySEe((byte[])0, ref _6, _2);
							// not recovered: Unmanaged memory load: [v94 @ X21_v3 (UnityEngine.Object)+90]
							_0024kVySEe((byte[])0, ref _6, _3);
							// not recovered: Unmanaged memory load: [v94 @ X21_v3 (UnityEngine.Object)+90]
							_0024FICTKE((byte[])0, ref _6, _4);
							// not recovered: Unmanaged memory load: [v94 @ X21_v3 (UnityEngine.Object)+90]
							object obj12 = 0;
							// not recovered: Unmanaged memory load: [v94 @ X21_v3 (UnityEngine.Object)+90]
							if ((nint)0 != 0)
							{
								int num3 = _6;
								// not recovered: Unmanaged memory load: [v195 @ X9_v11+18]
								bool flag7 = (nint)num3 < (nint)0;
								object obj13 = !flag7;
								if (obj13 != null)
								{
									goto IL_0396;
								}
								// not recovered: Unmanaged memory load: [v94 @ X21_v3 (UnityEngine.Object)+90]
								object obj14 = (nint)0 + (nint)_6;
								// not recovered: Unmanaged memory load: [v94 @ X21_v3 (UnityEngine.Object)+98]
								if ((nint)0 != 0)
								{
									int _7 = _6 + 1;
									// not recovered: Unmanaged memory load: [v94 @ X21_v3 (UnityEngine.Object)+98]
									nint num4 = 0;
									// not recovered: Unmanaged memory load: [v94 @ X21_v3 (UnityEngine.Object)+90]
									((PlayerNetwork)num4)._0024JyIUcS((byte[])0, _7, _3: false);
									return;
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0396;
		IL_0396:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60011C9")]
	[Address(RVA = "0x1A2EDD8", Offset = "0x1A2ADD8", Length = "0x13AC")]
	public void _0024yuPama(string _1, byte[] _2, int _3)
	{
		if (_3 < 1)
		{
			return;
		}
		if (_2.Length != 0)
		{
			object obj = _2[0] - 8;
			bool flag = (nint)obj < 24;
			object obj2 = !flag;
			object obj3 = obj - 24;
			bool flag2 = obj3 == null;
			object obj4 = !flag2;
			object obj5 = obj2 & obj4;
			if (obj5 != null)
			{
				return;
			}
			object obj6 = 10874880 + 882;
			// not recovered: Unmanaged memory load: [v161 @ X10_v2+v107 @ X9_v3*2]
			object obj7 = (nint)27455204 + (nint)0;
			// not recovered: Indirect jump: v158 @ X11_v2 (should have been resolved before IL gen)
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x60011CA")]
	[Address(RVA = "0x1A30184", Offset = "0x1A2C184", Length = "0x344")]
	private unsafe _0024VHFNzj _0024OCqdvU(string _1)
	{
		// not recovered: Unmanaged memory load: [3F8F845]
		System.__Canon _Canon = (System.__Canon)0;
		bool flag = _0024npslQN == null;
		System.__Canon value = null;
		IntPtr intPtr = default;
		bool flag2 = (byte)(nint)intPtr != 0;
		object obj5 = default;
		_0024VHFNzj result;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD7BA0]
			object obj = 0;
			object obj2 = obj;
			UnityEngine.Object obj7;
			Transform transform;
			if (((Dictionary<System.__Canon, System.__Canon>)(object)_0024npslQN).TryGetValue((System.__Canon)(object)_1, out value))
			{
				bool flag3 = 0 == 0;
				flag2 = (byte)(&value) != 0;
				_Canon = null;
				if (flag3)
				{
					goto IL_07ff;
				}
				// not recovered: Unmanaged memory load: [3CD47C0]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v275 @ X0_v50+DC]
				obj5 = 0;
				// not recovered: Unmanaged memory load: [v162 @ stack_-48_v6 (System.__Canon)+10]
				bool flag4 = (UnityEngine.Object)0;
				bool flag5 = !flag4;
				object obj6 = !flag5;
				if (obj6 != null)
				{
					goto IL_08a0;
				}
				transform = (Transform)(this + 152);
				obj7 = transform;
				_Canon = null;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD47C0]
				object obj8 = 0;
				transform = (Transform)(this + 152);
				obj7 = transform;
				object obj9 = obj8;
				// not recovered: Unmanaged memory load: [v234 @ X0_v48+DC]
				_Canon = (System.__Canon)0;
			}
			bool flag6 = obj7;
			bool flag7 = !flag6;
			UnityEngine.Object obj10 = null;
			flag2 = (byte)(&value) != 0;
			if (!flag7)
			{
				bool flag8 = (object)transform == null;
				obj10 = null;
				flag2 = (byte)(&value) != 0;
				if (flag8)
				{
					goto IL_07ff;
				}
				RemotePlayer remotePlayer = ((PlayerNetwork)(object)transform)._0024AynqvE(_1);
				obj10 = remotePlayer;
				flag2 = false;
			}
			bool flag9 = obj10;
			bool flag10 = !flag9;
			result = null;
			if (flag10)
			{
				goto IL_0916;
			}
			// not recovered: Unmanaged memory load: [3CD7BB8]
			_Canon = (System.__Canon)0;
			_0024VHFNzj obj11 = new _0024VHFNzj();
			if (obj11 != null)
			{
				object obj12 = obj11 + 16;
				obj12 = obj10;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD4940]
				object obj13 = 0;
				GameObject gameObject = new GameObject((string)(object)_Canon);
				// not recovered: Unmanaged memory load: [3CD7BC0]
				_Canon = (System.__Canon)0;
				bool flag11 = (object)gameObject == null;
				value = (System.__Canon)(object)obj11;
				flag2 = false;
				if (!flag11)
				{
					Transform transform2 = gameObject.transform;
					bool flag12 = (object)obj10 == null;
					value = (System.__Canon)(object)obj11;
					flag2 = false;
					if (!flag12)
					{
						Transform parent = ((Component)obj10).transform;
						bool flag13 = (object)transform2 == null;
						transform = transform2;
						value = (System.__Canon)(object)obj11;
						flag2 = false;
						if (!flag13)
						{
							transform2.SetParent(parent, worldPositionStays: false);
							bool flag14 = obj11 == null;
							transform = transform2;
							obj2 = 0;
							value = (System.__Canon)(object)obj11;
							flag2 = false;
							_Canon = (System.__Canon)(object)obj11;
							if (!flag14)
							{
								// not recovered: Unmanaged memory load: [3CD4888]
								object obj14 = 0;
								bool flag16 = default;
								bool flag15 = flag16;
								bool flag18 = default;
								bool flag17 = flag18;
								object obj16 = default;
								object obj15 = obj16;
								object obj18 = default;
								object obj17 = obj18;
								object obj20 = default;
								object obj19 = obj20;
								bool flag20 = default;
								bool flag19 = flag20;
								bool flag22 = default;
								bool flag21 = flag22;
								object obj22 = default;
								object obj21 = obj22;
								object obj24 = default;
								object obj23 = obj24;
								object obj25 = 32;
								Transform transform3 = null;
								object obj26 = obj5;
								System.__Canon _Canon2 = (System.__Canon)(object)obj11;
								AudioSource audioSource = default;
								while (true)
								{
									// not recovered: Unmanaged memory load: [v429 @ X8_v21 (System.__Canon)+C0]
									_Canon = (System.__Canon)0;
									// not recovered: Unmanaged memory load: [v429 @ X8_v21 (System.__Canon)+C0]
									bool flag23 = (nint)0 == 0;
									flag16 = flag15;
									flag18 = flag17;
									obj16 = obj15;
									obj18 = obj17;
									obj20 = obj19;
									flag20 = flag19;
									flag22 = flag21;
									obj22 = obj21;
									obj24 = obj23;
									object obj27 = obj25;
									transform = transform3;
									obj5 = obj26;
									obj2 = 0;
									value = (System.__Canon)(object)obj11;
									if (flag23)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v208 @ X8_v6 (System.__Canon)+18]
									obj5 = 0;
									Transform transform4 = transform3;
									// not recovered: Unmanaged memory load: [v208 @ X8_v6 (System.__Canon)+18]
									bool flag24 = (nint)transform4 < 0;
									obj24 = !flag24;
									Transform transform5 = transform3;
									// not recovered: Unmanaged memory load: [v208 @ X8_v6 (System.__Canon)+18]
									obj22 = transform5 - 0;
									flag22 = (nint)obj22 < 0;
									flag20 = obj22 == null;
									Transform transform6 = transform3;
									// not recovered: Unmanaged memory load: [v208 @ X8_v6 (System.__Canon)+18]
									obj20 = transform6 ^ 0;
									obj18 = (object)transform3 ^ obj22;
									obj16 = obj20 & obj18;
									flag18 = (nint)obj16 < 0;
									Transform transform7 = transform3;
									// not recovered: Unmanaged memory load: [v208 @ X8_v6 (System.__Canon)+18]
									flag16 = (nint)transform7 >= 0;
									obj27 = obj25;
									transform = transform3;
									obj2 = 0;
									value = (System.__Canon)(object)obj11;
									if (flag16)
									{
										goto IL_080d;
									}
									// not recovered: Method not found @1E8AC94
									bool flag25 = (object)audioSource == null;
									obj27 = obj25;
									transform = transform3;
									obj2 = 0;
									value = (System.__Canon)(object)obj11;
									if (flag25)
									{
										break;
									}
									audioSource.spatialBlend = 1f;
									audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
									audioSource.minDistance = 3f;
									audioSource.maxDistance = 220f;
									audioSource.dopplerLevel = 0f;
									audioSource.playOnAwake = false;
									bool flag26 = obj11 == null;
									float num = 0f;
									obj27 = obj25;
									transform = transform3;
									obj2 = 0;
									value = (System.__Canon)(object)obj11;
									flag2 = false;
									_Canon = (System.__Canon)(object)obj11;
									if (flag26)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v175 @ X0_v25 (WarNet+$VHFNzj)+C0]
									_Canon = (System.__Canon)0;
									// not recovered: Unmanaged memory load: [v175 @ X0_v25 (WarNet+$VHFNzj)+C0]
									bool flag27 = (nint)0 == 0;
									num = 0f;
									obj27 = obj25;
									transform = transform3;
									obj2 = 0;
									value = (System.__Canon)(object)obj11;
									flag2 = false;
									if (flag27)
									{
										break;
									}
									Transform transform8 = transform3;
									// not recovered: Unmanaged memory load: [v208 @ X8_v6 (System.__Canon)+18]
									bool flag28 = (nint)transform8 < 0;
									obj24 = !flag28;
									Transform transform9 = transform3;
									// not recovered: Unmanaged memory load: [v208 @ X8_v6 (System.__Canon)+18]
									obj22 = transform9 - 0;
									flag22 = (nint)obj22 < 0;
									flag20 = obj22 == null;
									Transform transform10 = transform3;
									// not recovered: Unmanaged memory load: [v208 @ X8_v6 (System.__Canon)+18]
									obj20 = transform10 ^ 0;
									obj18 = (object)transform3 ^ obj22;
									obj16 = obj20 & obj18;
									flag18 = (nint)obj16 < 0;
									if (obj24 == null)
									{
										// not recovered: Unmanaged memory load: [v175 @ X0_v25 (WarNet+$VHFNzj)+C0]
										obj5 = 0 + transform3;
										// not recovered: Unmanaged memory load: [v175 @ X0_v25 (WarNet+$VHFNzj)+C0]
										object obj28 = 0 + obj25;
										// not recovered: Method not found @1833880
										transform = (Transform)(transform3 + 1);
										obj27 = obj25 + 8;
										bool flag29 = obj11 == null;
										object obj29 = !flag29;
										num = 0f;
										obj2 = 0;
										value = (System.__Canon)(object)obj11;
										flag2 = false;
										_Canon = (System.__Canon)(object)obj11;
										flag15 = flag16;
										flag17 = flag18;
										obj15 = obj16;
										obj17 = obj18;
										obj19 = obj20;
										flag19 = flag20;
										flag21 = flag22;
										obj21 = obj22;
										obj23 = obj24;
										obj25 = obj27;
										transform3 = transform;
										obj26 = obj5;
										_Canon2 = (System.__Canon)(object)obj11;
										if (obj29 == null)
										{
											break;
										}
										continue;
									}
									goto IL_08ad;
								}
							}
						}
					}
				}
			}
		}
		goto IL_07ff;
		IL_08a0:
		result = (_0024VHFNzj)(object)value;
		goto IL_0916;
		IL_0916:
		return result;
		IL_07ff:
		NullReferenceException ex = new NullReferenceException();
		goto IL_080d;
		IL_080d:
		if (obj5 != null)
		{
			// not recovered: Unmanaged memory load: [3CD5278]
			object obj30 = 0;
			object obj31 = obj30;
			// not recovered: Unmanaged memory load: [v240 @ X0_v9+DC]
			obj5 = 0;
			// not recovered: Unmanaged memory load: [v208 @ X8_v6 (System.__Canon)+20]
			Acoustics._0024ZYTqWZ((AudioSource)0);
			if (_0024npslQN == null)
			{
				goto IL_07ff;
			}
			((Dictionary<System.__Canon, System.__Canon>)(object)_0024npslQN)[(System.__Canon)(object)_1] = value;
			goto IL_08a0;
		}
		goto IL_08ad;
		IL_08ad:
		return (_0024VHFNzj)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x60011CB")]
	[Address(RVA = "0x1A304C8", Offset = "0x1A2C4C8", Length = "0x130")]
	private static void _0024WpMUyM(_0024VHFNzj _1, Vector3 _2, AudioClip _3, float _4, float _5)
	{
		if (_1 != null)
		{
			AudioSource[] array = _1._0024fjkdlK;
			if (_1._0024fjkdlK != null)
			{
				object obj = _1._0024TEpmFe + 1;
				object obj2 = obj / array.Length;
				object obj3 = obj2 * array.Length;
				int num = (_1._0024TEpmFe = obj - obj3);
				bool flag = num < array.Length;
				object obj4 = !flag;
				if (obj4 != null)
				{
					goto IL_0198;
				}
				object obj5 = _1._0024fjkdlK + num;
				// not recovered: Unmanaged memory load: [v100 @ X8_v6+20]
				if (!(UnityEngine.Object)0)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [v100 @ X8_v6+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v100 @ X8_v6+20]
					Transform transform = ((Component)0).transform;
					if ((object)transform != null)
					{
						transform.position = _2;
						// not recovered: Unmanaged memory load: [v100 @ X8_v6+20]
						((AudioSource)0).pitch = _4;
						// not recovered: Unmanaged memory load: [v100 @ X8_v6+20]
						((AudioSource)0).PlayOneShot(_3, _5);
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0198;
		IL_0198:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60011CC")]
	[Address(RVA = "0x1A32700", Offset = "0x1A2E700", Length = "0x140")]
	private void _0024TdDkxH(_0024VHFNzj _1, float _2)
	{
		float time = Time.time;
		float num = time + _2;
		object obj = _1 + 224;
		object obj2 = obj;
		bool flag = obj == null;
		object obj3 = !flag;
		if (obj3 == null)
		{
			RemotePlayer remotePlayer = _1._0024lOwLGO;
			// not recovered: Unmanaged memory load: [3CD5350]
			object obj4 = 0;
			// not recovered: Method not found @1E46280
			object obj5 = default;
			obj = obj5;
			// not recovered: Method not found @1833880
			obj2 = obj;
		}
		// not recovered: Unmanaged memory load: [v99 @ X21_v3+18]
		if ((nint)0 < (nint)1)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v99 @ X21_v3+18]
		object obj6 = 0 & 0xFFFFFFFFL;
		object obj7 = obj2 + 32;
		object obj8 = 0;
		object obj9 = 0;
		while (true)
		{
			bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
			object obj10 = !flag2;
			if (obj10 != null)
			{
				break;
			}
			bool flag3 = obj8 == null;
			object obj11 = !flag3;
			if (obj11 == null)
			{
				obj8 = 1;
			}
			// not recovered: Unmanaged memory load: [v58 @ X23_v4+v122 @ X20_v8*8]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [v58 @ X23_v4+v122 @ X20_v8*8]
				((Renderer)0).forceRenderingOff = true;
			}
			// not recovered: Unmanaged memory load: [v99 @ X21_v3+18]
			obj6 = 0;
			obj9++;
			object obj12 = obj9;
			// not recovered: Unmanaged memory load: [v99 @ X21_v3+18]
			if ((nint)obj12 >= 0)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x60011CD")]
	[Address(RVA = "0x1A32840", Offset = "0x1A2E840", Length = "0x3A0")]
	public void _0024UdBgjv(string _1, Vector3 _2)
	{
		string text = _0024IVYkWz;
		bool flag = _1 == text;
		UnityEngine.Object obj;
		_0024VHFNzj obj2;
		if (flag)
		{
			if (!_0024VJkRuc)
			{
				if (!(UnityEngine.Object)null)
				{
					return;
				}
				throw new NullReferenceException();
			}
			PlayerNetwork playerNetwork = _0024VJkRuc;
			obj = playerNetwork.localRig;
			obj2 = null;
		}
		else
		{
			_0024VHFNzj obj3 = _0024OCqdvU(_1);
			if (obj3 != null)
			{
				RemotePlayer remotePlayer = obj3._0024lOwLGO;
				obj = remotePlayer.rig;
			}
			else
			{
				obj = null;
			}
			obj2 = obj3;
		}
		if (!obj)
		{
			return;
		}
		GameObject gameObject = ((Component)obj).gameObject;
		if (!gameObject.activeSelf)
		{
			return;
		}
		if (flag)
		{
			bool flag2 = (byte)(~(_0024nperMt ? 1u : 0u)) != 0;
			object obj4 = !flag2;
			if (obj4 != null)
			{
				return;
			}
			bool flag3 = Vehicles._0024RDPaOs;
			bool flag4 = !flag3;
			object obj5 = 0;
			if (!flag4)
			{
				// not recovered: Unmanaged memory load: [3CD55F8]
				object obj6 = 0;
				object obj7 = obj6;
				// not recovered: Unmanaged memory load: [v419 @ X8_v24+98]
				object obj8 = 0;
				((Vehicles)obj8)._0024YoYunR(false);
				obj5 = 0;
			}
			// not recovered: Unmanaged memory load: [3CD54E0]
			object obj9 = 0;
			object obj10 = obj9;
			// not recovered: Unmanaged memory load: [v441 @ X0_v35+98]
			object obj11 = 0;
			if ((bool)(UnityEngine.Object)obj11)
			{
				bool flag5 = Traitors._0024RNniif;
				// not recovered: Method not found @1963E98
				GunHands gunHands = default;
				if (flag5)
				{
					gunHands._0024xhpKpn();
				}
				else
				{
					gunHands._0024oJorvO();
				}
			}
		}
		else
		{
			float time = Time.time;
			if (time < obj2._0024WoTBTp)
			{
				return;
			}
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj12 = 0;
		object obj13 = obj12;
		// not recovered: Unmanaged memory load: [v406 @ X8_v9+98]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [v407 @ X8_v10+18]
		double num = 0.0 * 3.0;
		UnityEngine.Object _3 = obj;
		// not recovered: Unmanaged memory load: [v407 @ X8_v10+18]
		WarCorpse warCorpse = WarCorpse._0024MjhpUv((GorillaBodyRig)_3, (Vector3)num, (Vector3)0, _4: false, _5: false, _1, 250, _8: false, 0);
		bool flag6 = warCorpse;
		bool flag7 = !flag6;
		WarNet warNet = (WarNet)flag6;
		if (!flag7)
		{
			warCorpse._0024FJsqJe(_2);
			warNet = (WarNet)(object)warCorpse;
		}
		if (flag)
		{
			IEnumerator routine = warNet._0024oFMGRj((GorillaBodyRig)obj);
			Coroutine coroutine = StartCoroutine(routine);
		}
		else
		{
			warNet._0024TdDkxH(obj2, 15f);
		}
	}

	[IteratorStateMachine(typeof(_0024OC))]
	[Token(Token = "0x60011CE")]
	[Address(RVA = "0x1A32BE0", Offset = "0x1A2EBE0", Length = "0x74")]
	private IEnumerator _0024oFMGRj(GorillaBodyRig _1)
	{
		// not recovered: Unmanaged memory load: [3CD7BE8]
		object obj = 0;
		_0024nvpWNK obj2 = new _0024nvpWNK(0);
		if (obj2 != null)
		{
			object obj3 = obj2 + 32;
			obj3 = _1;
			// not recovered: Method not found @1833880
			return obj2;
		}
		return (IEnumerator)new NullReferenceException();
	}

	[Token(Token = "0x60011CF")]
	[Address(RVA = "0x1A2E854", Offset = "0x1A2A854", Length = "0x148")]
	private void _0024JyajST(_0024VHFNzj _1, int _2, bool _3)
	{
		// not recovered: Unmanaged memory load: [3CD4C10]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v59 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3 && (bool)_1._0024lOwLGO && (_1._0024oBTMrg != _2 || _1._0024TbdjzT != _3))
		{
			_1._0024TbdjzT = _3;
			_1._0024oBTMrg = _2;
			RemotePlayer remotePlayer = _1._0024lOwLGO;
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v206 @ X9_v6+98]
			object obj5 = 0;
			Transform _4 = VestArmor._0024ghyaHj(remotePlayer.rig);
			((VestArmor)obj5)._0024NHxANv(_4, _2, _3);
		}
	}

	[Token(Token = "0x60011D0")]
	[Address(RVA = "0x1A2E99C", Offset = "0x1A2A99C", Length = "0x150")]
	private void _0024szBRKX(_0024VHFNzj _1, int _2, bool _3 = false)
	{
		if (_1._0024VUKUxk != _2 || _1._0024VfAjcl != _3)
		{
			// not recovered: Unmanaged memory load: [3CD4C18]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v164 @ X8_v9+98]
			object obj3 = 0;
			if ((bool)(UnityEngine.Object)obj3 && (bool)_1._0024lOwLGO)
			{
				_1._0024VfAjcl = _3;
				_1._0024VUKUxk = _2;
				RemotePlayer remotePlayer = _1._0024lOwLGO;
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v219 @ X9_v4+98]
				object obj5 = 0;
				Transform _4 = Helmets._0024gtIWNV(remotePlayer.rig);
				((Helmets)obj5)._0024ZRYxtq(_4, _2, _3);
			}
		}
	}

	[Token(Token = "0x60011D1")]
	[Address(RVA = "0x1A312B8", Offset = "0x1A2D2B8", Length = "0xC80")]
	private void _0024ELExUG(string _1, int _2, int _3, Vector3 _4, Vector3 _5, float _6, int _7)
	{
		_0024VHFNzj obj = _0024OCqdvU(_1);
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v112 @ X8_v5+98]
		object obj4 = 0;
		bool flag = (UnityEngine.Object)obj4;
		bool flag2 = !flag;
		UnityEngine.Object obj5 = null;
		if (!flag2)
		{
			object obj6 = obj2;
			// not recovered: Unmanaged memory load: [v197 @ X8_v104+98]
			object obj7 = 0;
			object obj8 = obj7;
			if (obj7 != null)
			{
				// not recovered: Unmanaged memory load: [v199 @ X8_v106+20]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v199 @ X8_v106+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v176 @ X8_v107+18]
					bool flag3 = (nint)0 < (nint)_3;
					object obj10 = !flag3;
					// not recovered: Unmanaged memory load: [v176 @ X8_v107+18]
					object obj11 = -_3;
					bool flag4 = obj11 == null;
					// not recovered: Unmanaged memory load: [v176 @ X8_v107+18]
					if ((nint)0 > (nint)_3)
					{
						object obj12 = ~obj10;
						object obj13 = obj12 | flag4;
						if (obj13 != null)
						{
							goto IL_1274;
						}
						// not recovered: Unmanaged memory load: [v199 @ X8_v106+20]
						object obj14 = (nint)0 + (nint)_3;
						// not recovered: Unmanaged memory load: [v177 @ X8_v108+20]
						obj5 = (UnityEngine.Object)0;
					}
					else
					{
						obj5 = null;
					}
					goto IL_12bb;
				}
			}
			goto IL_1266;
		}
		goto IL_12bb;
		IL_1266:
		NullReferenceException ex = new NullReferenceException();
		goto IL_1274;
		IL_1509:
		float num = default;
		float _8 = num;
		object obj15 = 1;
		Surface surface;
		Surface _9 = surface;
		goto IL_1527;
		IL_16bc:
		bool flag5 = obj5;
		bool flag6 = !flag5;
		double num2 = 1.0;
		if (!flag6)
		{
			if ((object)obj5 == null)
			{
				goto IL_1266;
			}
			// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+D8]
			num2 = 0.0;
		}
		// not recovered: Unmanaged memory load: [A1DB18]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [A1E02C]
		float num4 = UnityEngine.Random.Range(num3, 0f);
		bool flag7 = obj5;
		bool flag8 = !flag7;
		double num5 = 1.0;
		if (!flag8)
		{
			if ((object)obj5 == null)
			{
				goto IL_1266;
			}
			// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+64]
			num5 = 0.0;
		}
		float _10 = (float)num2 * num4;
		bool flag9 = obj15 == null;
		object obj16 = !flag9;
		if (obj16 == null)
		{
		}
		Vector3 vector;
		Vector3 _11 = vector;
		float _12 = (float)num5;
		AudioClip audioClip;
		AudioClip _13 = audioClip;
		goto IL_169e;
		IL_1274:
		throw new IndexOutOfRangeException();
		IL_169e:
		_0024WpMUyM(obj, _11, _13, _10, _12);
		return;
		IL_07fc:
		float _14;
		GunFX._0024WUTaxL(vector, _5, 2, _14);
		float num6 = (float)_5 * _6;
		bool flag10 = _7 == 1;
		float num7 = (float)_4 + num6;
		Vector3 vector2 = 0 - _5;
		object obj17 = default;
		_8 = 0 - obj17;
		float num8;
		Vector3 _15;
		if (!flag10)
		{
			switch (_7)
			{
			case 2:
				_0024JYJgRj(_1, _4, _5, _6);
				obj15 = 0;
				_9 = Surface.Flesh;
				break;
			case 3:
				obj15 = 0;
				_9 = Surface.Helmet;
				break;
			default:
				obj15 = 0;
				_9 = Surface.None;
				break;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD48B0]
			object obj18 = 0;
			object obj19 = obj18;
			// not recovered: Unmanaged memory load: [v1160 @ X0_v107+98]
			object obj20 = 0;
			float maxDistance = _6 + 0.5f;
			// not recovered: Unmanaged memory load: [v1164 @ X9_v12+10]
			if (Physics.Raycast(_4, _5, out var hitInfo, maxDistance, 0, QueryTriggerInteraction.Ignore))
			{
				Collider collider = hitInfo.collider;
				surface = GunFX._0024OAQeyG(collider);
				Collider collider2 = hitInfo.collider;
				WarCorpse warCorpse = WarCorpse._0024OfgqXx(collider2);
				bool flag11 = warCorpse;
				bool flag12 = !flag11;
				num8 = (float)hitInfo;
				Vector3 vector3 = default;
				_15 = vector3;
				if (!flag12)
				{
					Collider collider3 = hitInfo.collider;
					if ((object)warCorpse != null)
					{
						warCorpse._0024MjhmoZ((Vector3)hitInfo, _5, collider3);
						Collider collider4 = hitInfo.collider;
						if ((object)collider4 != null)
						{
							Rigidbody attachedRigidbody = collider4.attachedRigidbody;
							if (!attachedRigidbody)
							{
								num8 = (float)hitInfo;
								_15 = vector3;
								goto IL_1509;
							}
							Collider collider5 = hitInfo.collider;
							if ((object)collider5 != null)
							{
								Rigidbody attachedRigidbody2 = collider5.attachedRigidbody;
								if ((object)attachedRigidbody2 != null)
								{
									Vector3 force = _5 * 1.5;
									attachedRigidbody2.AddForceAtPosition(force, (Vector3)hitInfo, ForceMode.Impulse);
									_8 = num;
									obj15 = 1;
									num8 = (float)hitInfo;
									_9 = surface;
									_15 = vector3;
									goto IL_1527;
								}
							}
						}
					}
					goto IL_1266;
				}
				goto IL_1509;
			}
			obj15 = 1;
			_9 = Surface.Hard;
		}
		num8 = num7;
		_15 = vector2;
		goto IL_1527;
		IL_12bb:
		int num9 = default;
		bool flag13 = num9 < 1;
		object obj21 = !flag13;
		object obj22 = num9 - 1;
		bool flag14 = obj22 == null;
		object obj23 = !flag14;
		object obj24 = obj21 & obj23;
		UnityEngine.Object obj25 = null;
		if (obj24 == null)
		{
			bool flag15 = obj == null;
			obj25 = null;
			if (!flag15)
			{
				int[] array = obj._0024JYprTs;
				if (obj._0024JYprTs == null)
				{
					goto IL_1266;
				}
				bool flag16 = array.Length < num9;
				object obj26 = !flag16;
				object obj27 = array.Length - num9;
				bool flag17 = obj27 == null;
				object obj28 = ~obj26;
				object obj29 = obj28 | flag17;
				if (obj29 != null)
				{
					goto IL_1274;
				}
				object obj30 = obj._0024JYprTs + num9;
				// not recovered: Unmanaged memory load: [v667 @ X8_v88+20]
				object obj31 = 0 & 0x80000000L;
				bool flag18 = obj31 == null;
				object obj32 = !flag18;
				if (obj32 != null)
				{
					obj25 = null;
				}
				else
				{
					object obj33 = obj2;
					// not recovered: Unmanaged memory load: [v919 @ X8_v92+98]
					object obj34 = 0;
					bool flag19 = (UnityEngine.Object)obj34;
					bool flag20 = !flag19;
					obj25 = null;
					if (!flag20)
					{
						int[] array2 = obj._0024JYprTs;
						if (obj._0024JYprTs != null)
						{
							bool flag21 = array2.Length < num9;
							object obj35 = !flag21;
							object obj36 = array2.Length - num9;
							bool flag22 = obj36 == null;
							object obj37 = ~obj35;
							object obj38 = obj37 | flag22;
							if (obj38 != null)
							{
								goto IL_1274;
							}
							object obj39 = obj2;
							// not recovered: Unmanaged memory load: [v957 @ X9_v16+98]
							object obj40 = 0;
							if (obj40 != null)
							{
								object obj41 = obj._0024JYprTs + num9;
								// not recovered: Unmanaged memory load: [v253 @ X8_v97+20]
								Gun gun = ((Armory)obj40)._0024EQNKxJ(0);
								num9 = 0;
								obj25 = gun;
								goto IL_135a;
							}
						}
						goto IL_1266;
					}
				}
			}
		}
		goto IL_135a;
		IL_1527:
		int _16;
		if ((bool)obj5)
		{
			if ((object)obj5 == null)
			{
				goto IL_1266;
			}
			// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+60]
			_16 = 0;
		}
		else
		{
			_16 = 1;
		}
		bool _17 = Gun._0024Ytlqtn(_16);
		float num10 = Gun._0024FTieQh(_16);
		GunFX._0024hXsFGV(vector, (Vector3)num8, _15, _9, _5: true, _6: true, _17, _8);
		bool flag23 = obj5;
		bool flag24 = !flag23;
		object obj43;
		object obj42 = obj43;
		object obj45;
		object obj44 = obj45;
		Vector3 vector4 = vector;
		if (!flag24)
		{
			if ((object)obj5 == null)
			{
				goto IL_1266;
			}
			// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+48]
			bool flag25 = (nint)0 < (nint)2;
			obj42 = obj43;
			obj44 = obj45;
			vector4 = vector;
			if (!flag25)
			{
				// not recovered: Unmanaged memory load: [3CD48B0]
				object obj46 = 0;
				object obj47 = 5;
				object obj48 = obj15;
				Vector3 vector6 = default;
				float num13 = default;
				do
				{
					// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+4C]
					float num11 = 0f;
					// not recovered: Unmanaged memory load: [A1DEC0]
					float _18 = num11 * 0f;
					Vector3 vector5 = Gun._0024kTVAxs(_5, _18);
					object obj49 = obj46;
					bool flag26 = obj48 == null;
					object obj50 = !flag26;
					if (obj50 == null)
					{
						obj48 = 1;
					}
					// not recovered: Unmanaged memory load: [v1470 @ X0_v101+98]
					object obj51 = 0;
					bool flag27 = obj15 == null;
					object obj52 = !flag27;
					if (obj52 == null)
					{
						obj15 = 1;
					}
					// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+50]
					nint num12 = 0;
					// not recovered: Unmanaged memory load: [v1473 @ X8_v40+10]
					Vector3 _19;
					Surface _20;
					RaycastHit _21;
					float _22;
					if (Physics.Raycast(_4, _5, out var hitInfo2, num12, 0, QueryTriggerInteraction.Ignore))
					{
						Collider collider6 = hitInfo2.collider;
						Surface surface2 = GunFX._0024OAQeyG(collider6);
						_19 = vector6;
						_20 = surface2;
						_21 = hitInfo2;
						_22 = num13;
					}
					else
					{
						object obj53 = _5 * 1114636288;
						_19 = 0 - _5;
						_22 = 0 - obj17;
						_21 = (RaycastHit)(_4 + obj53);
						_20 = Surface.None;
					}
					float value = UnityEngine.Random.value;
					float num14 = value;
					// not recovered: Unmanaged memory load: [A1DC98]
					float num15 = num14 - 0f;
					bool _23 = num15 < 0f;
					GunFX._0024hXsFGV(vector, (Vector3)_21, _19, _20, _23, _6: true, _7: false, _22);
					obj47--;
				}
				while ((nint)obj47 != 1);
				obj15 = 1;
				obj42 = obj43;
				obj44 = obj45;
				vector4 = vector;
			}
		}
		object obj54;
		if (obj54 != null)
		{
			if ((object)obj25 == null)
			{
				goto IL_1266;
			}
			// not recovered: Unmanaged memory load: [v246 @ X22_v3 (UnityEngine.Object)+118]
			if ((bool)(UnityEngine.Object)0)
			{
				if ((bool)_0024TpkMFJ)
				{
					if ((object)_0024TpkMFJ == null)
					{
						goto IL_1266;
					}
					Vector3 position = _0024TpkMFJ.position;
					object obj55 = vector4 - vector;
					object obj56 = obj44 - obj45;
					object obj57 = obj42 - obj43;
					object obj58 = obj55 * obj55;
					object obj59 = obj56 * obj56;
					object obj60 = obj58 + obj59;
					object obj61 = obj57 * obj57;
					object obj62 = obj61 + obj60;
					// not recovered: Unmanaged memory load: [v246 @ X22_v3 (UnityEngine.Object)+128]
					nint num16 = 0;
					// not recovered: Unmanaged memory load: [v246 @ X22_v3 (UnityEngine.Object)+128]
					object obj63 = num16 * 0;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj62) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj63))
					{
						return;
					}
				}
				// not recovered: Unmanaged memory load: [A1DB18]
				nint num17 = 0;
				// not recovered: Unmanaged memory load: [A1E02C]
				float num18 = UnityEngine.Random.Range(num17, 0f);
				// not recovered: Unmanaged memory load: [v246 @ X22_v3 (UnityEngine.Object)+120]
				_12 = 0f;
				bool flag28 = obj15 == null;
				object obj64 = !flag28;
				if (obj64 == null)
				{
				}
				_10 = num18;
				_11 = vector;
				// not recovered: Unmanaged memory load: [v246 @ X22_v3 (UnityEngine.Object)+118]
				_13 = (AudioClip)0;
				goto IL_169e;
			}
		}
		if (obj == null)
		{
			return;
		}
		if ((bool)obj5)
		{
			if ((object)obj5 == null)
			{
				goto IL_1266;
			}
			// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+94]
			if ((nint)0 != 0 && (bool)_0024TpkMFJ)
			{
				if ((object)_0024TpkMFJ == null)
				{
					goto IL_1266;
				}
				Vector3 position2 = _0024TpkMFJ.position;
				object obj65 = vector4 - vector;
				object obj66 = obj44 - obj45;
				object obj67 = obj42 - obj43;
				object obj68 = obj65 * obj65;
				object obj69 = obj66 * obj66;
				object obj70 = obj68 + obj69;
				object obj71 = obj67 * obj67;
				object obj72 = obj71 + obj70;
				// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+98]
				nint num19 = 0;
				// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+98]
				object obj73 = num19 * 0;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj72) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj73))
				{
					return;
				}
			}
		}
		if ((bool)obj5)
		{
			if ((object)obj5 == null)
			{
				goto IL_1266;
			}
			// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+D0]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+D0]
				audioClip = (AudioClip)0;
				goto IL_16bc;
			}
		}
		int _24;
		if ((bool)obj5)
		{
			if ((object)obj5 == null)
			{
				goto IL_1266;
			}
			// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+60]
			_24 = 0;
		}
		else
		{
			_24 = 1;
		}
		AudioClip audioClip2 = _0024JmxsHp._0024XtHoSF(_24);
		audioClip = audioClip2;
		goto IL_16bc;
		IL_135a:
		if ((bool)obj25)
		{
			if ((object)obj25 == null)
			{
				goto IL_1266;
			}
			// not recovered: Unmanaged memory load: [v246 @ X22_v3 (UnityEngine.Object)+218]
			bool flag29 = (nint)0 == 0;
			object obj74 = !flag29;
			if (obj74 != null)
			{
				return;
			}
		}
		UnityEngine.Object obj75;
		object obj76 = default;
		object obj77 = default;
		if ((bool)obj25)
		{
			if ((object)obj25 == null)
			{
				goto IL_1266;
			}
			// not recovered: Unmanaged memory load: [v246 @ X22_v3 (UnityEngine.Object)+F8]
			obj75 = (UnityEngine.Object)0;
			// not recovered: Unmanaged memory load: [v246 @ X22_v3 (UnityEngine.Object)+F8]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [v246 @ X22_v3 (UnityEngine.Object)+F8]
				if ((nint)0 == 0)
				{
					goto IL_1266;
				}
				// not recovered: Unmanaged memory load: [v246 @ X22_v3 (UnityEngine.Object)+F8]
				Vector3 position3 = ((Transform)0).position;
				obj43 = obj76;
				obj45 = obj77;
				vector = (Vector3)0;
			}
			else
			{
				obj43 = obj76;
				obj45 = obj77;
				vector = _4;
			}
		}
		else
		{
			bool flag30 = (UnityEngine.Object)null;
			bool flag31 = !flag30;
			obj43 = obj76;
			obj45 = obj77;
			vector = _4;
			obj75 = null;
			if (!flag31)
			{
				goto IL_1266;
			}
		}
		if ((bool)obj5)
		{
			if ((object)obj5 == null)
			{
				goto IL_1266;
			}
			// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+78]
			if ((nint)0 != 0)
			{
				if ((bool)obj25)
				{
					// not recovered: Unmanaged memory load: [3CD64D8]
					object obj78 = 0;
					object obj79 = obj78;
					// not recovered: Unmanaged memory load: [v992 @ X8_v78+98]
					object obj80 = 0;
					if ((bool)(UnityEngine.Object)obj80)
					{
						object obj81 = obj78;
						// not recovered: Unmanaged memory load: [v1053 @ X8_v82+98]
						object obj82 = 0;
						if (obj82 == null)
						{
							goto IL_1266;
						}
						((Rockets)obj82)._0024KOiMAE((Gun)obj25);
						num9 = 0;
					}
				}
				if (obj != null)
				{
					// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+D0]
					AudioClip audioClip3;
					if ((bool)(UnityEngine.Object)0)
					{
						// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+D0]
						audioClip3 = (AudioClip)0;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+60]
						AudioClip audioClip4 = _0024JmxsHp._0024XtHoSF(0);
						audioClip3 = audioClip4;
					}
					Vector3 _25 = vector;
					AudioClip _26 = audioClip3;
					// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+D8]
					nint num20 = 0;
					// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+64]
					_0024WpMUyM(obj, _25, _26, num20, 0f);
				}
				return;
			}
		}
		if ((bool)obj25)
		{
			if ((object)obj25 == null)
			{
				goto IL_1266;
			}
			bool flag32 = ((Gun)obj25)._0024rmOuMZ;
			obj54 = flag32;
		}
		else
		{
			obj54 = 0;
		}
		bool flag33 = obj75;
		if (flag33)
		{
			if (obj54 == null)
			{
				float _27;
				if ((bool)obj5)
				{
					if ((object)obj5 == null)
					{
						goto IL_1266;
					}
					// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+68]
					_27 = 0f;
				}
				else
				{
					// not recovered: Unmanaged memory load: [A1DDC8]
					_27 = 0f;
				}
				GunFX._0024qxmdLu((Transform)obj75, _27);
			}
			GunFX._0024SDvoWb((Transform)obj75);
		}
		float num22;
		if ((bool)obj5)
		{
			if ((object)obj5 == null)
			{
				goto IL_1266;
			}
			// not recovered: Unmanaged memory load: [v168 @ X20_v5 (UnityEngine.Object)+68]
			float num21 = 0f;
			// not recovered: Unmanaged memory load: [A1DF18]
			num22 = num21 * 0f;
			if (!flag33)
			{
				goto IL_07ef;
			}
			_14 = num22;
		}
		else
		{
			// not recovered: Unmanaged memory load: [A1DBBC]
			num22 = 0f;
			bool flag34 = !flag33;
			object obj83 = !flag34;
			// not recovered: Unmanaged memory load: [A1DBBC]
			_14 = 0f;
			if (obj83 == null)
			{
				goto IL_07ef;
			}
		}
		goto IL_07fc;
		IL_07ef:
		_14 = num22;
		goto IL_07fc;
	}

	[Token(Token = "0x60011D2")]
	[Address(RVA = "0x1A31F38", Offset = "0x1A2DF38", Length = "0x354")]
	private void _0024jGVyTQ(string _1, float _2, Vector3 _3, bool _4, bool _5)
	{
		if (~(_0024nperMt ? 1u : 0u) == 0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v185 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v338 @ X8_v8+10]
		object obj4 = 0 & 0x80000000L;
		bool flag = obj4 == null;
		object obj5 = !flag;
		if (obj5 != null)
		{
			return;
		}
		bool flag2 = Teams._0024pbHbyH(_1);
		bool flag3 = !flag2;
		object obj6 = !flag3;
		if (obj6 != null)
		{
			return;
		}
		bool flag4 = Teams._0024UkJxAf();
		bool flag5 = !flag4;
		object obj7 = !flag5;
		if (obj7 != null)
		{
			return;
		}
		bool flag6 = Vehicles._0024yOjqiO;
		bool flag7 = !flag6;
		object obj8 = !flag7;
		if (obj8 != null)
		{
			return;
		}
		if ((bool)_0024VJkRuc)
		{
			RemotePlayer remotePlayer = _0024VJkRuc._0024AynqvE(_1);
			if (!remotePlayer)
			{
				return;
			}
			int num = (int)(remotePlayer._0024JArvWr & 0x80000000L);
			bool flag8 = num == 0;
			object obj9 = !flag8;
			if (obj9 != null)
			{
				return;
			}
			bool flag9 = Teams._0024sHvKvU(remotePlayer);
			bool flag10 = !flag9;
			object obj10 = !flag10;
			if (obj10 != null)
			{
				return;
			}
			bool flag11 = _0024TpkMFJ;
			bool flag12 = !flag11;
			float num3 = default;
			float num2 = num3;
			if (!flag12)
			{
				bool flag13 = remotePlayer.head;
				bool flag14 = !flag13;
				num2 = num3;
				if (!flag14)
				{
					Vector3 position = remotePlayer.head.position;
					Vector3 position2 = _0024TpkMFJ.position;
					// not recovered: Method not found @1963D4C
					bool flag15 = _2 > 1.1398021E+09f;
					num2 = _2;
					if (flag15)
					{
						return;
					}
				}
			}
			float _6 = ((remotePlayer._0024WfroyN != 0) ? 1.1339039E+09f : 1.1245322E+09f);
			bool flag16 = remotePlayer._0024WfroyN == 0;
			bool flag17 = !flag16;
			if (!_0024uJNaVh._0024TVQKYt(_1, _2, _4, _6, flag17))
			{
				return;
			}
			bool flag18 = _0024TpkMFJ;
			bool flag19 = !flag18;
			bool flag20 = flag17;
			if (!flag19)
			{
				Vector3 position3 = _0024TpkMFJ.position;
				bool flag21 = _0024uJNaVh._0024zJNzpE(_1, remotePlayer, (Vector3)_2);
				bool flag22 = !flag21;
				flag20 = false;
				if (flag22)
				{
					return;
				}
			}
			object obj11 = _3 * _3;
			object obj13 = default;
			object obj12 = obj13 * obj13;
			object obj14 = obj11 + obj12;
			float num4 = num3 * num3;
			float num5 = (float)obj14 + num4;
			bool flag23 = !((double)num5 > 25.0);
			Vector3 _7 = _3;
			if (!flag23)
			{
				// not recovered: Method not found @198C704
				Vector3 vector = (Vector3)(num5 * 0);
				_7 = vector;
			}
			// not recovered: Unmanaged memory load: [A1D9F8]
			EarEffects._0024OEZkBs(0f);
			_0024DkqZNJ(_1, _2, _7, _4, _5, _6: true);
		}
		else if ((bool)(UnityEngine.Object)null)
		{
			throw new NullReferenceException();
		}
	}

	[Token(Token = "0x60011D3")]
	[Address(RVA = "0x1A32C54", Offset = "0x1A2EC54", Length = "0x290")]
	private bool _0024GQNllK(Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C18]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v70 @ X8_v5+98]
		object obj3 = 0;
		bool result;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v118 @ X8_v11+98]
			object obj5 = 0;
			Helmets helmets = (Helmets)obj5;
			if (obj5 == null)
			{
				goto IL_0356;
			}
			if (((Helmets)obj5)._0024GJIVcr(_1, out bool _2))
			{
				if (_2)
				{
					float time = Time.time;
					_0024IozNYJ = time;
					float num = _0024OYGmoU;
					// not recovered: Unmanaged memory load: [A1DC98]
					float num2 = num + 0f;
					double num3 = (double)num2 - 1.0;
					bool flag = num3 < 0.0;
					bool flag2 = num3 == 0.0;
					object obj6 = (double)num2 ^ 1.0;
					object obj7 = (double)num2 ^ num3;
					object obj8 = obj6 & obj7;
					bool flag3 = (nint)obj8 < 0;
					bool flag4 = flag == flag3;
					object obj9 = !flag2;
					object obj10 = flag4 & obj9;
					object obj11 = ~obj10;
					double num4 = ((obj11 != null) ? ((double)num2) : 1.0);
					_0024OYGmoU = (float)num4;
					EarEffects._0024OEZkBs(0.5f);
					// not recovered: Unmanaged memory load: [A1DB10]
					GunHands._0024HuNPDX(0, 1f, 0f);
					// not recovered: Unmanaged memory load: [A1DB10]
					GunHands._0024HuNPDX(1, 1f, 0f);
					bool flag5 = _0024VJkRuc;
					bool flag6 = !flag5;
					result = true;
					if (!flag6)
					{
						byte[] array = _0024rGxcKj;
						if (_0024rGxcKj != null)
						{
							if (array.Length == 0)
							{
								goto IL_0364;
							}
							array[0] = 25;
							byte[] array2 = _0024rGxcKj;
							if (_0024rGxcKj != null)
							{
								object obj12 = array2.Length & 0xFFFFFFFEL;
								if (obj12 == null)
								{
									goto IL_0364;
								}
								object obj13 = helmets._0024DmAAUQ + 1;
								array2[1] = (byte)(int)obj13;
								int _3 = default;
								_0024kVySEe(_0024rGxcKj, ref _3, _1);
								if ((object)_0024VJkRuc != null)
								{
									_0024VJkRuc._0024JyIUcS(_0024rGxcKj, _3, _3: true);
									result = true;
									goto IL_03c3;
								}
							}
						}
						goto IL_0356;
					}
				}
				else
				{
					result = true;
				}
				goto IL_03c3;
			}
		}
		result = false;
		goto IL_03c3;
		IL_0364:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
		IL_03c3:
		return result;
		IL_0356:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0364;
	}

	[Token(Token = "0x60011D4")]
	[Address(RVA = "0x1A32EE4", Offset = "0x1A2EEE4", Length = "0x21C")]
	public bool _0024kLueap(string _1, float _2)
	{
		if (~(_0024nperMt ? 1u : 0u) != 0)
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v64 @ X0_v7+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v182 @ X8_v9+10]
			object obj4 = 0 & 0x80000000L;
			bool flag = obj4 == null;
			object obj5 = !flag;
			if (obj5 == null)
			{
				bool flag2 = Teams._0024pbHbyH(_1);
				bool flag3 = !flag2;
				object obj6 = !flag3;
				if (obj6 == null)
				{
					bool flag4 = Teams._0024UkJxAf();
					bool flag5 = !flag4;
					object obj7 = !flag5;
					if (obj7 == null)
					{
						if ((bool)_0024VJkRuc)
						{
							RemotePlayer remotePlayer = _0024VJkRuc._0024AynqvE(_1);
							if ((bool)remotePlayer)
							{
								int num = (int)(remotePlayer._0024JArvWr & 0x80000000L);
								bool flag6 = num == 0;
								object obj8 = !flag6;
								if (obj8 == null && (!Teams._0024sHvKvU(remotePlayer) || _0024RcjOSv._0024RKJSJK(_1)))
								{
									bool flag7 = Vehicles._0024fTvbod(remotePlayer._0024WfroyN);
									bool flag8 = !flag7;
									object obj9 = !flag8;
									if (obj9 == null)
									{
										if ((bool)_0024TpkMFJ && (bool)remotePlayer.head)
										{
											Vector3 position = remotePlayer.head.position;
											Vector3 position2 = _0024TpkMFJ.position;
											// not recovered: Method not found @1963D4C
											float num2 = _2 - _2;
											return num2 < 0f;
										}
										return true;
									}
								}
							}
						}
						else if ((bool)(UnityEngine.Object)null)
						{
							throw new NullReferenceException();
						}
					}
				}
			}
		}
		return false;
	}

	[Token(Token = "0x60011D5")]
	[Address(RVA = "0x1A33100", Offset = "0x1A2F100", Length = "0xE0")]
	public void _0024iFPbzA(string _1, float _2, Vector3 _3, bool _4)
	{
		bool flag = (byte)(~(_0024nperMt ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj == null && _0024uJNaVh._0024TVQKYt(_1, _2, _3: false, 130f, _5: true))
		{
			_0024ekNoVT = _4;
			_0024DkqZNJ(_1, _2, _3, _4: false, _5: false);
			_0024ekNoVT = false;
		}
	}

	[Token(Token = "0x60011D6")]
	[Address(RVA = "0x1A331E0", Offset = "0x1A2F1E0", Length = "0x1E4")]
	public void _0024OFuLbj(string _1, float _2)
	{
		if (~(_0024nperMt ? 1u : 0u) == 0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v95 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v184 @ X8_v8+10]
		object obj4 = 0 & 0x80000000L;
		bool flag = obj4 == null;
		object obj5 = !flag;
		if (obj5 != null)
		{
			return;
		}
		bool flag2 = MapVote._0024TuhcKq;
		bool flag3 = !flag2;
		object obj6 = !flag3;
		if (obj6 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD5540]
		object obj7 = 0;
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v97 @ X0_v13+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v212 @ X8_v14+14]
		bool flag4 = (nint)0 == 0;
		object obj10 = !flag4;
		if (obj10 != null)
		{
			return;
		}
		bool flag5 = _0024uJNaVh._0024lHhBwU(_1);
		bool flag6 = !flag5;
		object obj11 = !flag6;
		if (obj11 == null)
		{
			float num = _0024HTcIGn - _2;
			_0024HTcIGn = num;
			float time = Time.time;
			_0024IozNYJ = time;
			float num2 = _2 / 1.1146363E+09f;
			float num3 = _0024OYGmoU;
			// not recovered: Unmanaged memory load: [A1DCDC]
			float num4 = num3 + 0f;
			float num5 = num2 + num4;
			float num6 = num5 - 1f;
			bool flag7 = num6 < 0f;
			bool flag8 = num6 == 0f;
			object obj12 = (double)num5 ^ 1.0;
			object obj13 = num5 ^ num6;
			object obj14 = obj12 & obj13;
			bool flag9 = (nint)obj14 < 0;
			bool flag10 = flag7 == flag9;
			object obj15 = !flag8;
			object obj16 = flag10 & obj15;
			object obj17 = ~obj16;
			if (obj17 == null)
			{
				num5 = 1f;
			}
			bool flag11 = _0024HTcIGn < 0f;
			object obj18 = !flag11;
			bool flag12 = _0024HTcIGn == 0f;
			_0024OYGmoU = num5;
			object obj19 = !flag12;
			object obj20 = obj18 & obj19;
			if (obj20 == null)
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj21 = 0;
				object obj22 = obj21;
				// not recovered: Unmanaged memory load: [v250 @ X8_v23+98]
				object obj23 = 0;
				_0024rrWeyf(_1, (Vector3)obj23, _3: false, _4: false);
			}
		}
	}

	[Token(Token = "0x60011D7")]
	[Address(RVA = "0x1A333C4", Offset = "0x1A2F3C4", Length = "0x268")]
	public static float _0024CfxVuj(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v76 @ X0_v6+98]
		object obj3 = 0;
		float result;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v138 @ X0_v40+98]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v141 @ X8_v24+80]
			if (((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)_1, out var _))
			{
				// not recovered: Unmanaged memory load: [v102 @ stack_-38_v5 (System.__Canon)+F8]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v102 @ stack_-38_v5 (System.__Canon)+F4]
					result = 0f;
					goto IL_01b8;
				}
			}
		}
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj7 = 0;
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v185 @ X0_v18+98]
		object obj9 = 0;
		if ((bool)(UnityEngine.Object)obj9)
		{
			RemotePlayer remotePlayer = ((PlayerNetwork)obj9)._0024AynqvE(_1);
			bool flag = remotePlayer;
			bool flag2 = !flag;
			result = 0f;
			if (!flag2)
			{
				bool flag3 = remotePlayer.head;
				bool flag4 = !flag3;
				result = 0f;
				if (!flag4)
				{
					float num = GunHands._0024odnYlF(remotePlayer.head);
					result = num;
				}
			}
		}
		else
		{
			bool flag5 = (UnityEngine.Object)null;
			bool flag6 = !flag5;
			object obj10 = !flag6;
			result = 0f;
			if (obj10 != null)
			{
				throw new NullReferenceException();
			}
		}
		goto IL_01b8;
		IL_01b8:
		return result;
	}

	[Token(Token = "0x60011D8")]
	[Address(RVA = "0x1A3362C", Offset = "0x1A2F62C", Length = "0x15C")]
	public static bool _0024NVRHPy(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v70 @ X0_v6+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v157 @ X0_v15+98]
			object obj5 = 0;
			object obj6 = obj5;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [v160 @ X8_v14+80]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v160 @ X8_v14+80]
					if (!((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)_1, out var value))
					{
						goto IL_00f5;
					}
					if (value != null)
					{
						// not recovered: Unmanaged memory load: [v92 @ stack_-28_v5 (System.__Canon)+F0]
						bool flag = (nint)0 == 0;
						return !flag;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_00f5;
		IL_00f5:
		return false;
	}

	[Token(Token = "0x60011D9")]
	[Address(RVA = "0x1A2D534", Offset = "0x1A29534", Length = "0x2D0")]
	private void _0024DkqZNJ(string _1, float _2, Vector3 _3, bool _4, bool _5, bool _6 = false)
	{
		bool flag = _0024uJNaVh._0024lHhBwU(_1);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		if (_4)
		{
			bool flag3 = _0024GQNllK(_3);
			bool flag4 = !flag3;
			object obj2 = !flag4;
			if (obj2 != null)
			{
				return;
			}
		}
		// not recovered: Unmanaged memory load: [3CD4C10]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v270 @ X9_v2+98]
		object obj5 = 0;
		bool flag5 = (UnityEngine.Object)obj5;
		bool flag6 = !flag5;
		float num = _2;
		if (!flag6)
		{
			object obj6 = obj3;
			// not recovered: Unmanaged memory load: [v309 @ X8_v19+98]
			object obj7 = 0;
			float num2 = ((VestArmor)obj7)._0024tDaBNE(_2, _4);
			num = num2;
		}
		float num3 = _0024HTcIGn - num;
		_0024HTcIGn = num3;
		float time = Time.time;
		_0024IozNYJ = time;
		float num4 = num / 1.1120148E+09f;
		float num5 = num4 + _0024OYGmoU;
		float num6 = num5 - 1f;
		bool flag7 = num6 < 0f;
		bool flag8 = num6 == 0f;
		object obj8 = (double)num5 ^ 1.0;
		object obj9 = num5 ^ num6;
		object obj10 = obj8 & obj9;
		bool flag9 = (nint)obj10 < 0;
		bool flag10 = flag7 == flag9;
		object obj11 = !flag8;
		object obj12 = flag10 & obj11;
		object obj13 = ~obj12;
		if (obj13 == null)
		{
			num5 = 1f;
		}
		_0024OYGmoU = num5;
		// not recovered: Unmanaged memory load: [A1D90C]
		nint num7 = 0;
		// not recovered: Unmanaged memory load: [A1D9F8]
		GunHands._0024HuNPDX(0, num7, 0f);
		// not recovered: Unmanaged memory load: [A1D90C]
		nint num8 = 0;
		// not recovered: Unmanaged memory load: [A1D9F8]
		GunHands._0024HuNPDX(1, num8, 0f);
		if ((bool)_0024cKmsVe)
		{
			bool isKinematic = _0024cKmsVe.isKinematic;
			bool flag11 = !isKinematic;
			object obj14 = !flag11;
			if (obj14 == null)
			{
				Vector3 linearVelocity = _0024cKmsVe.linearVelocity;
				// not recovered: Unmanaged memory load: [A1D90C]
				Vector3 linearVelocity2 = _3 + 0;
				_0024cKmsVe.linearVelocity = linearVelocity2;
			}
		}
		if (_0024HTcIGn > 0f)
		{
			return;
		}
		if (_6)
		{
			bool flag12 = !_4;
			object obj15 = !flag12;
			if (obj15 == null)
			{
				bool flag13 = !_5;
				object obj16 = !flag13;
				if (obj16 == null && _0024WAIhLi(_1, _3))
				{
					return;
				}
			}
		}
		_0024rrWeyf(_1, _3, _4, _5);
	}

	[Token(Token = "0x60011DA")]
	[Address(RVA = "0x1A33D34", Offset = "0x1A2FD34", Length = "0x168")]
	public static void _0024eQZcph(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = 66646016;
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [v66 @ X0_v6+98]
		object obj4 = 0;
		if (!(UnityEngine.Object)obj4)
		{
			return;
		}
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v133 @ X0_v17+98]
		object obj6 = 0;
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [v130 @ X8_v13+E0]
		if ((nint)0 == 0)
		{
			// not recovered: Unmanaged memory load: [v49 @ X22_v1+28F]
			bool flag = (nint)0 == 0;
			object obj8 = !flag;
			if (obj8 == null)
			{
				obj5 = obj;
				_ = 1;
			}
			// not recovered: Unmanaged memory load: [v133 @ X0_v17+98]
			object obj9 = 0;
			object obj10 = obj9 + 272;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60011DB")]
	[Address(RVA = "0x1A240E8", Offset = "0x1A200E8", Length = "0xF0")]
	public void _0024OfZlHv(string _1)
	{
		if (~(_0024nperMt ? 1u : 0u) != 0)
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v44 @ X0_v6+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v105 @ X8_v8+10]
			object obj4 = 0 & 0x80000000L;
			bool flag = obj4 == null;
			object obj5 = !flag;
			if (obj5 == null)
			{
				object obj6 = this + 272;
				_0024SsxvDn = _1;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj7 = 0;
				_0024HTcIGn = 0f;
				object obj8 = obj7;
				// not recovered: Unmanaged memory load: [v113 @ X8_v12+98]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v81 @ X8_v13+18]
				_0024rrWeyf(null, (Vector3)0, _3: false, _4: false);
			}
		}
	}

	[Token(Token = "0x60011DC")]
	[Address(RVA = "0x1A2DE0C", Offset = "0x1A29E0C", Length = "0x8E4")]
	private void _0024rrWeyf(string _1, Vector3 _2, bool _3, bool _4)
	{
		_0024nperMt = true;
		int num = _0024iFQJAe + 1;
		_0024iFQJAe = num;
		bool flag = _0024RcjOSv._0024csWoWS(_1);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			PlayerStats._0024YNEIcj();
		}
		object obj2 = this + 264;
		_0024XftpXA = _1;
		// not recovered: Method not found @1833880
		if ((bool)_0024VJkRuc)
		{
			if ((object)_0024VJkRuc == null)
			{
				goto IL_0ab1;
			}
			_0024VJkRuc._0024fquoLd();
		}
		object obj3;
		object obj5;
		Vector3 vector;
		if (!Vehicles._0024RDPaOs)
		{
			if ((bool)_0024cKmsVe)
			{
				if ((object)_0024cKmsVe == null)
				{
					goto IL_0ab1;
				}
				Vector3 linearVelocity = _0024cKmsVe.linearVelocity;
				object obj4 = default;
				obj3 = obj4;
				object obj6 = default;
				obj5 = obj6;
				vector = _2;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj7 = 0;
				object obj8 = obj7;
				// not recovered: Unmanaged memory load: [v547 @ X8_v100+98]
				object obj9 = 0;
				vector = (Vector3)obj9;
				// not recovered: Unmanaged memory load: [v548 @ X8_v101+4]
				obj5 = 0;
				// not recovered: Unmanaged memory load: [v548 @ X8_v101+8]
				obj3 = 0;
			}
			goto IL_0b3d;
		}
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj10 = 0;
		object obj11 = obj10;
		// not recovered: Unmanaged memory load: [v468 @ X8_v106+98]
		object obj12 = 0;
		object obj13 = obj12;
		if (obj12 != null)
		{
			// not recovered: Unmanaged memory load: [v389 @ X8_v108+90]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [v389 @ X8_v108+90]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v377 @ X8_v109+DC]
				vector = (Vector3)0;
				// not recovered: Unmanaged memory load: [v377 @ X8_v109+E0]
				obj5 = 0;
				// not recovered: Unmanaged memory load: [v377 @ X8_v109+E4]
				obj3 = 0;
				goto IL_0b3d;
			}
		}
		goto IL_0ab1;
		IL_0abf:
		throw new IndexOutOfRangeException();
		IL_0ab1:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0abf;
		IL_070a:
		object obj16;
		object obj15 = obj16;
		// not recovered: Unmanaged memory load: [v684 @ X8_v15+98]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [v685 @ X8_v16+8]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [v685 @ X8_v16+8]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj19 = 0;
			int num2 = _0024mwTBbv(_1);
			object obj20 = obj19;
			// not recovered: Unmanaged memory load: [v767 @ X0_v132+98]
			object obj21 = 0;
			// not recovered: Indirect call: [v397 @ X23_v10+18] (should have been resolved before IL gen)
		}
		string _5;
		if ((bool)_0024VJkRuc)
		{
			bool flag3 = string.IsNullOrEmpty(_1);
			bool flag4 = !flag3;
			object obj22 = !flag4;
			if (obj22 == null)
			{
				byte[] array = _0024rGxcKj;
				if (_0024rGxcKj != null)
				{
					array[0] = 11;
					byte[] array2 = _0024rGxcKj;
					if (_0024rGxcKj != null)
					{
						array2[1] = (_3 ? ((byte)1) : ((byte)0));
						int _6 = default;
						_0024wpUROy._0024rnXzel(_5, _0024rGxcKj, ref _6);
						if ((object)_0024VJkRuc != null)
						{
							_0024VJkRuc._0024QVlDOa(_1, _0024rGxcKj, _6, _4: true);
							goto IL_0886;
						}
					}
				}
				goto IL_0ab1;
			}
		}
		goto IL_0886;
		IL_0b3d:
		byte _7 = Vehicles._0024qpRVuG;
		if (Vehicles._0024RDPaOs)
		{
			// not recovered: Unmanaged memory load: [3CD55F8]
			object obj23 = 0;
			object obj24 = obj23;
			// not recovered: Unmanaged memory load: [v589 @ X8_v95+98]
			object obj25 = 0;
			if (obj25 == null)
			{
				goto IL_0ab1;
			}
			((Vehicles)obj25)._0024YoYunR(false);
		}
		bool flag5 = _0024VJkRuc;
		bool flag6 = !flag5;
		IntPtr intPtr = default;
		int num3 = (int)(nint)intPtr;
		Vector3 vector2 = _2;
		WarCorpse _8 = null;
		if (!flag6)
		{
			PlayerNetwork playerNetwork = _0024VJkRuc;
			if ((object)_0024VJkRuc == null)
			{
				goto IL_0ab1;
			}
			bool flag7 = playerNetwork.localRig;
			bool flag8 = !flag7;
			num3 = (int)(nint)intPtr;
			vector2 = _2;
			_8 = null;
			if (!flag8)
			{
				PlayerNetwork playerNetwork2 = _0024VJkRuc;
				if ((object)_0024VJkRuc == null)
				{
					goto IL_0ab1;
				}
				string _9 = _0024IVYkWz;
				bool flag9 = !_0024ekNoVT;
				bool _10 = !flag9;
				WarCorpse warCorpse = WarCorpse._0024MjhpUv(playerNetwork2.localRig, vector, _2, _3, _4, _9, _0024iFQJAe, _10, _7);
				num3 = _0024iFQJAe;
				object obj4 = obj3;
				object obj6 = obj5;
				vector2 = vector;
				_8 = warCorpse;
			}
		}
		_0024zKkfYy(_8);
		string _11 = _0024IVYkWz;
		// not recovered: Unmanaged memory load: [3CD48B0]
		obj16 = 0;
		_5 = _0024wpUROy._0024wxHTdq(_1, _11);
		if ((bool)_0024VJkRuc)
		{
			byte[] array3 = _0024rGxcKj;
			if (_0024rGxcKj != null)
			{
				array3[0] = 12;
				int _12 = default;
				_0024kVySEe(_0024rGxcKj, ref _12, _2);
				_0024kVySEe(_0024rGxcKj, ref _12, vector);
				byte[] array4 = _0024rGxcKj;
				bool flag10 = !_4;
				object obj26 = _12 + 1;
				object obj27 = !flag10;
				object obj28 = ~obj27;
				object obj29 = ((obj28 != null) ? ((object)0) : ((object)2));
				if (_0024rGxcKj != null)
				{
					bool flag11 = _12 < array4.Length;
					object obj30 = !flag11;
					if (obj30 != null)
					{
						goto IL_0abf;
					}
					// not recovered: Not implemented instruction: "Instruction BFXIL not yet implemented."
					object obj31 = _0024rGxcKj + _12;
					object obj32 = obj29 | _0024ekNoVT;
					byte[] array5 = _0024rGxcKj;
					object obj33 = obj26 + 1;
					int num4 = _0024mwTBbv(_1);
					if (_0024rGxcKj != null)
					{
						bool flag12 = (nint)obj26 < array5.Length;
						object obj34 = !flag12;
						if (obj34 != null)
						{
							goto IL_0abf;
						}
						object obj35 = num4 + 1;
						object obj36 = (object)_0024rGxcKj + obj26;
						byte[] array6 = _0024rGxcKj;
						object obj37 = obj33 + 1;
						if (_0024rGxcKj != null)
						{
							bool flag13 = (nint)obj33 < array6.Length;
							object obj38 = !flag13;
							if (obj38 != null)
							{
								goto IL_0abf;
							}
							object obj39 = (object)_0024rGxcKj + obj33;
							_ = _0024iFQJAe;
							byte[] array7 = _0024rGxcKj;
							if (_0024rGxcKj != null)
							{
								bool flag14 = (nint)obj37 < array7.Length;
								object obj40 = !flag14;
								if (obj40 != null)
								{
									goto IL_0abf;
								}
								object obj41 = (object)_0024rGxcKj + obj37;
								_0024wpUROy._0024zZoWhm(_5, _1, _0024rGxcKj, ref _12);
								if ((object)_0024VJkRuc != null)
								{
									_0024VJkRuc._0024JyIUcS(_0024rGxcKj, _12, _3: true);
									num3 = 0;
									object obj4 = obj3;
									object obj6 = obj5;
									vector2 = vector;
									goto IL_070a;
								}
							}
						}
					}
				}
			}
			goto IL_0ab1;
		}
		goto IL_070a;
		IL_0886:
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj42 = 0;
		Traitors._0024VLIPvU(null);
		object obj43 = obj42;
		// not recovered: Unmanaged memory load: [v788 @ X0_v47+98]
		object obj44 = 0;
		if ((bool)(UnityEngine.Object)obj44)
		{
			if (!Traitors._0024RNniif)
			{
				object obj45 = obj42;
				// not recovered: Unmanaged memory load: [v875 @ X0_v101+98]
				object obj46 = 0;
				if (obj46 == null)
				{
					goto IL_0ab1;
				}
				((GunHands)obj46)._0024oJorvO();
			}
			else
			{
				object obj47 = obj42;
				// not recovered: Unmanaged memory load: [v872 @ X0_v110+98]
				object obj48 = 0;
				if (obj48 == null)
				{
					goto IL_0ab1;
				}
				((GunHands)obj48)._0024xhpKpn();
			}
		}
		// not recovered: Unmanaged memory load: [3CD4C10]
		object obj49 = 0;
		object obj50 = obj49;
		// not recovered: Unmanaged memory load: [v820 @ X8_v27+98]
		object obj51 = 0;
		if ((bool)(UnityEngine.Object)obj51)
		{
			object obj52 = obj49;
			// not recovered: Unmanaged memory load: [v882 @ X8_v50+98]
			object obj53 = 0;
			VestArmor vestArmor = (VestArmor)obj53;
			if (obj53 == null)
			{
				goto IL_0ab1;
			}
			vestArmor._0024rUEHwm = -1;
			((VestArmor)obj53)._0024CbLaza(vestArmor.anchor, -1);
			float time = Time.time;
			vestArmor._0024PwkiKr = time;
		}
		// not recovered: Unmanaged memory load: [3CD4C18]
		object obj54 = 0;
		object obj55 = obj54;
		// not recovered: Unmanaged memory load: [v890 @ X8_v32+98]
		object obj56 = 0;
		if ((bool)(UnityEngine.Object)obj56)
		{
			object obj57 = obj54;
			// not recovered: Unmanaged memory load: [v914 @ X8_v44+98]
			object obj58 = 0;
			if (obj58 == null)
			{
				goto IL_0ab1;
			}
			((Helmets)obj58)._0024mmkovw();
		}
		IEnumerator routine;
		if (_0024TuhcKq && (bool)fadeMaterial)
		{
			routine = _0024nVssCc(_1);
		}
		else
		{
			if (!fadeMaterial || TeleportFade._0024ZMneaX)
			{
				_0024OQQuwY();
				_0024iEzrLF();
				_0024YyMhdq();
				return;
			}
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj59 = 0;
			object obj60 = default;
			Action _13 = new Action(this, (IntPtr)obj60);
			// not recovered: Unmanaged memory load: [3CD7BA8]
			obj60 = 0;
			Material _14 = fadeMaterial;
			// not recovered: Unmanaged memory load: [A1D994]
			nint num5 = 0;
			// not recovered: Unmanaged memory load: [A1D790]
			routine = TeleportFade._0024XAUKMp(_14, 0.25f, num5, 0f, _13);
		}
		Coroutine coroutine = StartCoroutine(routine);
	}

	[Token(Token = "0x60011DD")]
	[Address(RVA = "0x1A34364", Offset = "0x1A30364", Length = "0x94")]
	private void _0024iEzrLF()
	{
		TeamBalance._0024dgxwhT();
		_0024myXIPy(out var _, out var _2);
		TeleportFade._0024TMDkee(_0024IQFxle, _, _2);
	}

	[Token(Token = "0x60011DE")]
	[Address(RVA = "0x1A3408C", Offset = "0x1A3008C", Length = "0xE4")]
	private int _0024mwTBbv(string _1)
	{
		bool flag = string.IsNullOrEmpty(_1);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null && (bool)_0024VJkRuc)
		{
			if ((object)_0024VJkRuc != null)
			{
				RemotePlayer remotePlayer = _0024VJkRuc._0024AynqvE(_1);
				if (!remotePlayer || _0024RcjOSv._0024csWoWS(_1))
				{
					goto IL_00c6;
				}
				if ((object)remotePlayer != null)
				{
					return remotePlayer._0024JArvWr;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
		goto IL_00c6;
		IL_00c6:
		return -1;
	}

	[Token(Token = "0x60011DF")]
	[Address(RVA = "0x1A206D8", Offset = "0x1A1C6D8", Length = "0x2F4")]
	public void _0024myXIPy(out Vector3 _1, out float _2)
	{
		if (TrainingGrounds._0024TuhcKq)
		{
			// not recovered: Unmanaged memory load: [3CD79D0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v80 @ X8_v36+98]
			object obj3 = 0;
			bool flag = ((TrainingGrounds)obj3)._0024szfwgN(out _1, out _2);
			bool flag2 = !flag;
			object obj4 = !flag2;
			if (obj4 != null)
			{
				return;
			}
		}
		if (Traitors._0024rBVOZE)
		{
			// not recovered: Unmanaged memory load: [3CD4900]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v178 @ X8_v29+98]
			object obj7 = 0;
			bool flag3 = ((MapVote)obj7)._0024NUSUFs(out _1, out _2);
			bool flag4 = !flag3;
			object obj8 = !flag4;
			if (obj8 != null)
			{
				return;
			}
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj9 = 0;
		object obj10 = obj9;
		// not recovered: Unmanaged memory load: [v261 @ X0_v13+98]
		object obj11 = 0;
		bool flag5 = (UnityEngine.Object)obj11;
		bool flag6 = !flag5;
		UnityEngine.Object obj12 = null;
		if (!flag6)
		{
			object obj13 = obj9;
			// not recovered: Unmanaged memory load: [v125 @ X0_v42+98]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [v303 @ X8_v16+10]
			object obj15 = 0 & 0x80000000L;
			bool flag7 = obj15 == null;
			object obj16 = !flag7;
			if (obj16 == null)
			{
				// not recovered: Unmanaged memory load: [v125 @ X0_v42+98]
				object obj17 = 0;
				// not recovered: Unmanaged memory load: [v287 @ X8_v21+10]
				Transform transform = ((Teams)obj11)._0024iyJeqF(0);
				obj12 = transform;
			}
			else
			{
				obj12 = null;
			}
		}
		float num = default;
		float num2 = default;
		float num3 = default;
		if ((bool)obj12)
		{
			Vector3 vector = ((Teams)obj11)._0024FBQaWr((Transform)obj12);
			_1.x = num;
			_1.y = num2;
			_1.z = num3;
			bool flag8 = (object)obj12 == null;
			object obj18 = !flag8;
			if (obj18 == null)
			{
				throw new NullReferenceException();
			}
		}
		else
		{
			Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
			if ((bool)spawnPoint)
			{
				float num4 = num * spawnSpread;
				float num5 = num2 * spawnSpread;
				Vector3 position = spawnPoint.position;
				num = num4 + num;
				num3 = num5 + num3;
			}
			else
			{
				Transform transform2 = _0024IQFxle.transform;
				Vector3 position2 = transform2.position;
			}
			_1.x = num;
			_1.y = num2;
			_1.z = num3;
			bool flag9 = spawnPoint;
			bool flag10 = !flag9;
			num2 = 0f;
			if (flag10)
			{
				goto IL_02e4;
			}
			obj12 = spawnPoint;
			num2 = 0f;
		}
		Vector3 eulerAngles = ((Transform)obj12).eulerAngles;
		goto IL_02e4;
		IL_02e4:
		_2.m_value = num2;
	}

	[IteratorStateMachine(typeof(_0024oC))]
	[Token(Token = "0x60011E0")]
	[Address(RVA = "0x1A34170", Offset = "0x1A30170", Length = "0x90")]
	private IEnumerator _0024nVssCc(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD7BF0]
		object obj = 0;
		_0024LwnmTO obj2 = new _0024LwnmTO(0);
		if (obj2 != null)
		{
			object obj3 = obj2 + 32;
			obj3 = this;
			// not recovered: Method not found @1833880
			object obj4 = obj2 + 40;
			obj4 = _1;
			// not recovered: Method not found @1833880
			return obj2;
		}
		return (IEnumerator)new NullReferenceException();
	}

	[Token(Token = "0x60011E1")]
	[Address(RVA = "0x1A344D8", Offset = "0x1A304D8", Length = "0xF8")]
	private void _0024arWBFM(float _1)
	{
		// not recovered: Unmanaged memory load: [3CD60F0]
		object obj = 0;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		object obj2 = obj;
		_0024BJNGwJ = _1;
		float num = _1 - 1f;
		bool flag = num < 0f;
		bool flag2 = num == 0f;
		object obj3 = (double)_1 ^ 1.0;
		object obj4 = _1 ^ num;
		object obj5 = obj3 & obj4;
		bool flag3 = (nint)obj5 < 0;
		bool flag4 = flag == flag3;
		object obj6 = !flag2;
		object obj7 = flag4 & obj6;
		object obj8 = ~obj7;
		float num2 = ((obj8 != null) ? _1 : 1f);
		float num3 = num2;
		// not recovered: Unmanaged memory load: [A1DA70]
		float num4 = num3 * 0f;
		float num5 = num4;
		// not recovered: Unmanaged memory load: [A1D96C]
		float num6 = num5 + 0f;
		bool flag5 = _1 < 0f;
		// not recovered: Unmanaged memory load: [v76 @ X0_v3+98]
		object obj9 = 0;
		double num7 = 0.0;
		if (!flag5)
		{
			bool flag6 = !((double)_1 > 1.0);
			num7 = _1;
			if (!flag6)
			{
				num7 = 1.0;
			}
		}
		double num8 = num7;
		// not recovered: Unmanaged memory load: [A1DBE0]
		double num9 = num8 * 0.0;
		float _2 = (float)num9 + 1f;
		Loudness._0024TuhcKq = _2;
	}

	[Token(Token = "0x60011E2")]
	[Address(RVA = "0x1A345D0", Offset = "0x1A305D0", Length = "0xB8")]
	private static bool _0024ILejyJ(byte[] _1, ref int _2, string _3)
	{
		bool flag = string.IsNullOrEmpty(_3);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			if (_3 != null && _1 != null)
			{
				object obj2 = _3._stringLength + _2.m_value;
				if ((nint)obj2 > _1.Length)
				{
					goto IL_00a7;
				}
				if (_3._stringLength < 1)
				{
					goto IL_012b;
				}
				int num = 0;
				while (true)
				{
					int value = _2.m_value + 1;
					_2.m_value = value;
					char c = _3[num];
					bool flag3 = _2.m_value < _1.Length;
					object obj3 = !flag3;
					if (obj3 != null)
					{
						break;
					}
					object obj4 = _1 + _2.m_value;
					num++;
					if (num < _3._stringLength)
					{
						continue;
					}
					goto IL_012b;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
			}
			NullReferenceException ex2 = new NullReferenceException();
			return (byte)(int)ex2 != 0;
		}
		goto IL_00a7;
		IL_00a7:
		return false;
		IL_012b:
		return true;
	}

	[Token(Token = "0x60011E3")]
	[Address(RVA = "0x1A326B8", Offset = "0x1A2E6B8", Length = "0x48")]
	private static string _0024DwEYLk(byte[] _1, int _2, int _3)
	{
		Encoding aSCII = Encoding.ASCII;
		if (aSCII != null)
		{
			nint num = (nint)aSCII;
			object obj = _3 - _2;
			// not recovered: Unmanaged memory load: [v17 @ X8_v1 (Il2CppClass<System.Text.Encoding>)+368]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v17 @ X8_v1 (Il2CppClass<System.Text.Encoding>)+360]
			object obj3 = 0;
			// not recovered: Indirect jump: v24 @ X5_v1 (should have been resolved before IL gen)
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x60011E4")]
	[Address(RVA = "0x1A34688", Offset = "0x1A30688", Length = "0x23C")]
	public static void _0024aWnQiF(int _1, WarCorpse _2, Rigidbody _3, Vector3 _4)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v80 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v85 @ X20_v3 (UnityEngine.Object)+98]
			if (!(UnityEngine.Object)0 || !_2 || !_3)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v85 @ X20_v3 (UnityEngine.Object)+90]
			if ((nint)0 != 0)
			{
				_ = 30;
				// not recovered: Unmanaged memory load: [v85 @ X20_v3 (UnityEngine.Object)+90]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v85 @ X20_v3 (UnityEngine.Object)+90]
					object obj5 = 0;
					if ((object)_2 != null)
					{
						int num = _2._0024wMKmqv(_3);
						// not recovered: Unmanaged memory load: [v85 @ X20_v3 (UnityEngine.Object)+90]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v220 @ X22_v6+18]
							bool flag = (nint)0 < (nint)2;
							object obj6 = !flag;
							// not recovered: Unmanaged memory load: [v220 @ X22_v6+18]
							object obj7 = -2;
							bool flag2 = obj7 == null;
							object obj8 = ~obj6;
							object obj9 = obj8 | flag2;
							if (obj9 != null)
							{
								goto IL_03a2;
							}
							if ((object)_3 != null)
							{
								Transform transform = _3.transform;
								if ((object)transform != null)
								{
									Vector3 vector = transform.InverseTransformPoint(_4);
									// not recovered: Unmanaged memory load: [v85 @ X20_v3 (UnityEngine.Object)+90]
									int _5 = default;
									_0024kVySEe((byte[])0, ref _5, _4);
									// not recovered: Unmanaged memory load: [v85 @ X20_v3 (UnityEngine.Object)+90]
									object obj10 = 0;
									// not recovered: Unmanaged memory load: [v85 @ X20_v3 (UnityEngine.Object)+90]
									if ((nint)0 != 0)
									{
										int num2 = _5;
										// not recovered: Unmanaged memory load: [v137 @ X9_v8+18]
										bool flag3 = (nint)num2 < (nint)0;
										object obj11 = !flag3;
										if (obj11 != null)
										{
											goto IL_03a2;
										}
										// not recovered: Unmanaged memory load: [v85 @ X20_v3 (UnityEngine.Object)+90]
										object obj12 = (nint)0 + (nint)_5;
										_ = _2._0024CXHeCc;
										// not recovered: Unmanaged memory load: [v85 @ X20_v3 (UnityEngine.Object)+90]
										if (!_0024ILejyJ((byte[])0, ref _5, _2._0024ZCdTio))
										{
											return;
										}
										// not recovered: Unmanaged memory load: [v85 @ X20_v3 (UnityEngine.Object)+98]
										if ((nint)0 != 0)
										{
											// not recovered: Unmanaged memory load: [v85 @ X20_v3 (UnityEngine.Object)+98]
											nint num3 = 0;
											// not recovered: Unmanaged memory load: [v85 @ X20_v3 (UnityEngine.Object)+90]
											((PlayerNetwork)num3)._0024JyIUcS((byte[])0, _5, _3: true);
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
		NullReferenceException ex = new NullReferenceException();
		goto IL_03a2;
		IL_03a2:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60011E5")]
	[Address(RVA = "0x1A348C4", Offset = "0x1A308C4", Length = "0x1B4")]
	public static void _0024lToQXB(int _1, Vector3 _2, Vector3 _3)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v82 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v87 @ X20_v3 (UnityEngine.Object)+98]
			if (!(UnityEngine.Object)0)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v87 @ X20_v3 (UnityEngine.Object)+90]
			if ((nint)0 != 0)
			{
				_ = 31;
				// not recovered: Unmanaged memory load: [v87 @ X20_v3 (UnityEngine.Object)+90]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v87 @ X20_v3 (UnityEngine.Object)+90]
					int _4 = default;
					_0024kVySEe((byte[])0, ref _4, _2);
					// not recovered: Unmanaged memory load: [v87 @ X20_v3 (UnityEngine.Object)+90]
					_0024kVySEe((byte[])0, ref _4, _3);
					// not recovered: Unmanaged memory load: [v87 @ X20_v3 (UnityEngine.Object)+98]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v87 @ X20_v3 (UnityEngine.Object)+98]
						nint num = 0;
						// not recovered: Unmanaged memory load: [v87 @ X20_v3 (UnityEngine.Object)+90]
						((PlayerNetwork)num)._0024JyIUcS((byte[])0, _4, _3: true);
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60011E6")]
	[Address(RVA = "0x1A34A78", Offset = "0x1A30A78", Length = "0x1B4")]
	public static void _0024BShGbd(WarCorpse _1, Vector3 _2)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v73 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v78 @ X20_v3 (UnityEngine.Object)+98]
			if (!(UnityEngine.Object)0 || !_1)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v78 @ X20_v3 (UnityEngine.Object)+90]
			if ((nint)0 != 0)
			{
				_ = 32;
				// not recovered: Unmanaged memory load: [v78 @ X20_v3 (UnityEngine.Object)+90]
				int _3 = default;
				_0024kVySEe((byte[])0, ref _3, _2);
				// not recovered: Unmanaged memory load: [v78 @ X20_v3 (UnityEngine.Object)+90]
				object obj5 = 0;
				if ((object)_1 != null)
				{
					// not recovered: Unmanaged memory load: [v78 @ X20_v3 (UnityEngine.Object)+90]
					if ((nint)0 != 0)
					{
						int num = _3;
						// not recovered: Unmanaged memory load: [v128 @ X9_v8+18]
						bool flag = (nint)num < (nint)0;
						object obj6 = !flag;
						if (obj6 != null)
						{
							goto IL_023b;
						}
						// not recovered: Unmanaged memory load: [v78 @ X20_v3 (UnityEngine.Object)+90]
						object obj7 = (nint)0 + (nint)_3;
						_ = _1._0024CXHeCc;
						// not recovered: Unmanaged memory load: [v78 @ X20_v3 (UnityEngine.Object)+90]
						if (!_0024ILejyJ((byte[])0, ref _3, _1._0024ZCdTio))
						{
							return;
						}
						// not recovered: Unmanaged memory load: [v78 @ X20_v3 (UnityEngine.Object)+98]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v78 @ X20_v3 (UnityEngine.Object)+98]
							nint num2 = 0;
							// not recovered: Unmanaged memory load: [v78 @ X20_v3 (UnityEngine.Object)+90]
							((PlayerNetwork)num2)._0024JyIUcS((byte[])0, _3, _3: true);
							return;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_023b;
		IL_023b:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60011E7")]
	[Address(RVA = "0x1A3228C", Offset = "0x1A2E28C", Length = "0x42C")]
	private void _0024VymXRe(string _1, byte[] _2, int _3)
	{
		bool flag = _2.Length < 1;
		object obj = !flag;
		object obj2 = _2.Length - 1;
		bool flag2 = obj2 == null;
		object obj3 = ~obj;
		object obj4 = obj3 | flag2;
		if (obj4 == null && _2.Length != 2)
		{
			int _4 = default;
			Vector3 vector = _0024VELNFm(_2, ref _4);
			Vector3 vector2 = default;
			object obj5 = vector2 * vector2;
			double num2 = default;
			double num = num2 * num2;
			double num3 = (double)obj5 + num;
			double num5 = default;
			double num4 = num5 * num5;
			double num6 = num4 + num3;
			bool flag3 = !(num6 > 25.0);
			double num7 = num5;
			double num8 = num2;
			Vector3 vector3 = vector2;
			if (!flag3)
			{
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				double num9 = (double)vector2 / 25.0;
				double num10 = num2 / 25.0;
				double num11 = num9 * 5.0;
				double num12 = num5 / 25.0;
				num8 = num10 * 5.0;
				num7 = num12 * 5.0;
				vector3 = (Vector3)num11;
			}
			bool flag4 = _4 < _2.Length;
			object obj6 = !flag4;
			if (obj6 == null)
			{
				object obj7 = _2 + _4;
				int _5 = _4 + 1;
				string _6 = _0024DwEYLk(_2, _5, _3);
				// not recovered: Unmanaged memory load: [v432 @ X9_v5+20]
				WarCorpse warCorpse = WarCorpse._0024alOvTi(_6, 0);
				_0024VHFNzj obj8 = _0024OCqdvU(_1);
				if (!warCorpse || obj8 == null)
				{
					return;
				}
				RemotePlayer remotePlayer = obj8._0024lOwLGO;
				if (!remotePlayer.rig)
				{
					return;
				}
				int num13 = _2[1] & 1;
				Rigidbody rigidbody = warCorpse._0024QgHjTa(_2[2]);
				RemotePlayer remotePlayer2 = obj8._0024lOwLGO;
				object obj9 = ((num13 == 0) ? ((object)(remotePlayer2.rig + 96)) : ((object)(remotePlayer2.rig + 120)));
				if (!rigidbody || !(UnityEngine.Object)obj9)
				{
					return;
				}
				Transform transform = rigidbody.transform;
				Vector3 vector4 = transform.TransformPoint(vector3);
				Vector3 position = ((Transform)obj9).position;
				Vector3 vector5 = vector3 - vector3;
				double num14 = num8 - num8;
				double num15 = num7 - num7;
				object obj10 = vector5 * vector5;
				double num16 = num14 * num14;
				double num17 = (double)obj10 + num16;
				double num18 = num15 * num15;
				double num19 = num18 + num17;
				// not recovered: Unmanaged memory load: [A1DAD0]
				bool flag5 = !(num19 > 0.0);
				Quaternion quaternion = (Quaternion)num19;
				if (!flag5)
				{
					int num20 = warCorpse._0024wMKmqv(rigidbody);
					Vector3 vector6;
					if (num20 == _2[2] && warCorpse._0024GAlGkI(rigidbody))
					{
						Vector3 position2 = rigidbody.position;
						vector6 = (rigidbody.position = vector5 + num19);
					}
					else
					{
						warCorpse._0024LoNiiQ(vector5);
						vector6 = vector5;
					}
					Physics.SyncTransforms();
					Vector3 position3 = ((Transform)obj9).position;
					quaternion = (Quaternion)vector6;
					vector3 = vector6;
				}
				_0024zZFFGA[] array = obj8._0024qRAlAd;
				bool flag6 = num13 < array.Length;
				object obj11 = !flag6;
				if (obj11 == null)
				{
					object obj12 = array + num13;
					Vector3 position4 = ((Transform)obj9).position;
					Quaternion rotation = ((Transform)obj9).rotation;
					// not recovered: Unmanaged memory load: [v249 @ X8_v22+20]
					((_0024zZFFGA)0)._0024xIrZIF(warCorpse, rigidbody, vector3, (Vector3)quaternion, quaternion);
					return;
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x60011E8")]
	[Address(RVA = "0x1A34C2C", Offset = "0x1A30C2C", Length = "0x3A0")]
	private unsafe void FixedUpdate()
	{
		bool flag = _0024npslQN == null;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = enumerator2;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		UnityEngine.Object obj = (UnityEngine.Object)66646016;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator7 = default;
		object obj28 = default;
		NullReferenceException ex16 = default;
		NullReferenceException ex17;
		nint num = default;
		if (!flag)
		{
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator5 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024npslQN).GetEnumerator();
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj2 = 0;
			object obj3 = 0;
			NullReferenceException ex = (NullReferenceException)(&enumerator3);
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator6 = enumerator2;
			enumerator4 = enumerator7;
			obj = (UnityEngine.Object)66646016;
			object obj4 = default;
			Vector3 vector4 = default;
			object obj14 = default;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator10 = default;
			Vector3 vector2 = default;
			object obj16 = default;
			float num3 = default;
			Vector3 vector6 = default;
			object obj18 = default;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator12 = default;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator14 = default;
			object obj20 = default;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator16 = default;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator18 = default;
			while (enumerator3.MoveNext())
			{
				bool flag2 = obj4 == null;
				num = unchecked((nint)null);
				if (!flag2)
				{
					object obj5 = 4;
					num = unchecked((nint)null);
					Vector3 vector;
					bool flag21;
					do
					{
						// not recovered: Unmanaged memory load: [v350 @ stack_-98+D0]
						object obj6 = 0;
						// not recovered: Unmanaged memory load: [v350 @ stack_-98+D0]
						Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator8;
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v479 @ X8_v15+18]
							ex = (NullReferenceException)0;
							object obj7 = obj5 - 4;
							// not recovered: Unmanaged memory load: [v479 @ X8_v15+18]
							bool flag3 = (nint)obj7 < 0;
							object obj8 = !flag3;
							if (obj8 != null)
							{
								goto IL_0891;
							}
							// not recovered: Unmanaged memory load: [v479 @ X8_v15+v225 @ X25_v3*8]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v479 @ X8_v15+v225 @ X25_v3*8]
								bool flag4 = ((_0024zZFFGA)0)._0024yOjqiO;
								bool flag5 = !flag4;
								vector = vector2;
								num = unchecked((nint)null);
								if (!flag5)
								{
									bool flag6 = obj3 == null;
									object obj9 = !flag6;
									if (obj9 == null)
									{
										obj3 = 1;
									}
									// not recovered: Unmanaged memory load: [v350 @ stack_-98+10]
									UnityEngine.Object obj11;
									if ((bool)(UnityEngine.Object)0)
									{
										// not recovered: Unmanaged memory load: [v350 @ stack_-98+10]
										object obj10 = 0;
										// not recovered: Unmanaged memory load: [v350 @ stack_-98+10]
										bool flag7 = (nint)0 == 0;
										num = unchecked((nint)null);
										if (flag7)
										{
											goto IL_08e5;
										}
										// not recovered: Unmanaged memory load: [v883 @ X8_v38+60]
										obj11 = (UnityEngine.Object)0;
									}
									else
									{
										obj11 = null;
									}
									if ((bool)obj11)
									{
										object obj12;
										if ((nint)obj5 == 4)
										{
											bool flag8 = (object)obj11 == null;
											enumerator8 = enumerator4;
											num = unchecked((nint)null);
											if (flag8)
											{
												goto IL_0917;
											}
											obj12 = obj11 + 96;
										}
										else
										{
											bool flag9 = (object)obj11 == null;
											num = unchecked((nint)null);
											if (flag9)
											{
												goto IL_092d;
											}
											obj12 = obj11 + 120;
										}
										obj = (UnityEngine.Object)obj12;
									}
									else
									{
										obj = null;
									}
									bool flag10 = obj;
									bool flag11 = !flag10;
									Vector3 vector3 = vector4;
									object obj13 = obj14;
									Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator9 = enumerator10;
									Quaternion quaternion = (Quaternion)vector2;
									object obj15 = obj16;
									float num2 = num3;
									Vector3 vector5 = vector6;
									object obj17 = obj18;
									Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator11 = enumerator12;
									Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator13 = enumerator14;
									object obj19 = obj20;
									Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator15 = enumerator16;
									Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator17 = enumerator18;
									NullReferenceException ex2 = ex;
									Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator19 = enumerator6;
									Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator20 = enumerator4;
									nint num4 = unchecked((nint)null);
									if (!flag11)
									{
										// not recovered: Unmanaged memory load: [v350 @ stack_-98+D0]
										object obj21 = 0;
										// not recovered: Unmanaged memory load: [v350 @ stack_-98+D0]
										bool flag12 = (nint)0 == 0;
										num = unchecked((nint)null);
										if (flag12)
										{
											goto IL_08d7;
										}
										// not recovered: Unmanaged memory load: [v751 @ X8_v34+18]
										ex = (NullReferenceException)0;
										// not recovered: Unmanaged memory load: [v751 @ X8_v34+18]
										bool flag13 = (nint)obj7 < 0;
										object obj22 = !flag13;
										num = unchecked((nint)null);
										if (obj22 != null)
										{
											goto IL_08c9;
										}
										bool flag14 = (object)obj == null;
										num = unchecked((nint)null);
										if (flag14)
										{
											goto IL_08f3;
										}
										Vector3 position = ((Transform)obj).position;
										Quaternion rotation = ((Transform)obj).rotation;
										float fixedDeltaTime = Time.fixedDeltaTime;
										// not recovered: Unmanaged memory load: [v751 @ X8_v34+v225 @ X25_v3*8]
										bool flag15 = (nint)0 == 0;
										vector6 = vector2;
										obj18 = obj16;
										enumerator12 = enumerator6;
										enumerator14 = enumerator4;
										obj20 = obj16;
										enumerator16 = enumerator6;
										enumerator18 = enumerator4;
										enumerator8 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)fixedDeltaTime;
										num = unchecked((nint)null);
										if (flag15)
										{
											goto IL_0909;
										}
										// not recovered: Unmanaged memory load: [v751 @ X8_v34+v225 @ X25_v3*8]
										bool flag16 = ((_0024zZFFGA)0)._0024uXDFAf((Vector3)enumerator4, (Quaternion)enumerator4, fixedDeltaTime);
										bool flag17 = !flag16;
										object obj23 = !flag17;
										vector3 = vector2;
										obj13 = obj16;
										enumerator9 = enumerator6;
										quaternion = (Quaternion)enumerator4;
										obj15 = obj16;
										num2 = fixedDeltaTime;
										vector5 = vector2;
										obj17 = obj16;
										enumerator11 = enumerator6;
										enumerator13 = enumerator4;
										obj19 = obj16;
										enumerator15 = enumerator6;
										enumerator17 = enumerator4;
										// not recovered: Unmanaged memory load: [v751 @ X8_v34+18]
										ex2 = (NullReferenceException)0;
										enumerator19 = enumerator6;
										enumerator20 = enumerator4;
										num4 = unchecked((nint)null);
										vector4 = vector2;
										obj14 = obj16;
										enumerator10 = enumerator6;
										vector = (Vector3)enumerator4;
										num3 = fixedDeltaTime;
										vector6 = vector2;
										obj18 = obj16;
										enumerator12 = enumerator6;
										enumerator14 = enumerator4;
										obj20 = obj16;
										enumerator16 = enumerator6;
										enumerator18 = enumerator4;
										num = unchecked((nint)null);
										if (obj23 != null)
										{
											goto IL_07cb;
										}
									}
									// not recovered: Unmanaged memory load: [v350 @ stack_-98+D0]
									object obj24 = 0;
									// not recovered: Unmanaged memory load: [v350 @ stack_-98+D0]
									bool flag18 = (nint)0 == 0;
									vector4 = vector3;
									obj14 = obj13;
									enumerator10 = enumerator9;
									vector2 = (Vector3)quaternion;
									obj16 = obj15;
									num3 = num2;
									vector6 = vector5;
									obj18 = obj17;
									enumerator12 = enumerator11;
									enumerator14 = enumerator13;
									obj20 = obj19;
									enumerator16 = enumerator15;
									enumerator18 = enumerator17;
									ex = ex2;
									enumerator6 = enumerator19;
									enumerator4 = enumerator20;
									num = num4;
									if (flag18)
									{
										goto IL_089f;
									}
									// not recovered: Unmanaged memory load: [v650 @ X8_v31+18]
									ex = (NullReferenceException)0;
									// not recovered: Unmanaged memory load: [v650 @ X8_v31+18]
									bool flag19 = (nint)obj7 < 0;
									object obj25 = !flag19;
									vector4 = vector3;
									obj14 = obj13;
									enumerator10 = enumerator9;
									vector2 = (Vector3)quaternion;
									obj16 = obj15;
									num3 = num2;
									vector6 = vector5;
									obj18 = obj17;
									enumerator12 = enumerator11;
									enumerator14 = enumerator13;
									obj20 = obj19;
									enumerator16 = enumerator15;
									enumerator18 = enumerator17;
									enumerator6 = enumerator19;
									enumerator4 = enumerator20;
									num = num4;
									if (obj25 != null)
									{
										goto IL_08ad;
									}
									// not recovered: Unmanaged memory load: [v650 @ X8_v31+v225 @ X25_v3*8]
									bool flag20 = (nint)0 == 0;
									vector4 = vector3;
									obj14 = obj13;
									enumerator10 = enumerator9;
									vector2 = (Vector3)quaternion;
									obj16 = obj15;
									num3 = num2;
									vector6 = vector5;
									obj18 = obj17;
									enumerator12 = enumerator11;
									enumerator14 = enumerator13;
									obj20 = obj19;
									enumerator16 = enumerator15;
									enumerator18 = enumerator17;
									enumerator6 = enumerator19;
									enumerator4 = enumerator20;
									num = num4;
									if (flag20)
									{
										goto IL_08bb;
									}
									object obj26 = obj2;
									// not recovered: Unmanaged memory load: [v1066 @ X8_v32+98]
									object obj27 = 0;
									// not recovered: Unmanaged memory load: [v750 @ X8_v33+4]
									enumerator6 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
									// not recovered: Unmanaged memory load: [v750 @ X8_v33+8]
									obj16 = 0;
									// not recovered: Unmanaged memory load: [v650 @ X8_v31+v225 @ X25_v3*8]
									((_0024zZFFGA)0)._0024gWysSe((Vector3)obj27, (Vector3)obj27);
									vector4 = vector3;
									// not recovered: Unmanaged memory load: [v750 @ X8_v33+8]
									obj14 = 0;
									// not recovered: Unmanaged memory load: [v750 @ X8_v33+4]
									enumerator10 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
									vector = (Vector3)obj27;
									num3 = num2;
									vector6 = vector5;
									obj18 = obj17;
									enumerator12 = enumerator11;
									enumerator14 = enumerator13;
									obj20 = obj19;
									enumerator16 = enumerator15;
									enumerator18 = enumerator17;
									enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)obj27;
									num = unchecked((nint)null);
								}
								goto IL_07cb;
							}
						}
						else
						{
							NullReferenceException ex3 = new NullReferenceException();
						}
						NullReferenceException ex4 = new NullReferenceException();
						goto IL_0891;
						IL_0891:
						IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
						goto IL_089f;
						IL_07cb:
						obj5++;
						flag21 = (nint)obj5 != 6;
						vector2 = vector;
						continue;
						IL_092d:
						NullReferenceException ex6 = new NullReferenceException();
						goto IL_093b;
						IL_0909:
						NullReferenceException ex7 = new NullReferenceException();
						goto IL_0917;
						IL_08c9:
						IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
						goto IL_08d7;
						IL_08bb:
						NullReferenceException ex9 = new NullReferenceException();
						goto IL_08c9;
						IL_08e5:
						NullReferenceException ex10 = new NullReferenceException();
						goto IL_08f3;
						IL_08ad:
						IndexOutOfRangeException ex11 = new IndexOutOfRangeException();
						goto IL_08bb;
						IL_08f3:
						NullReferenceException ex12 = new NullReferenceException();
						enumerator8 = enumerator4;
						goto IL_0909;
						IL_08d7:
						NullReferenceException ex13 = new NullReferenceException();
						goto IL_08e5;
						IL_0917:
						NullReferenceException ex14 = new NullReferenceException();
						enumerator4 = enumerator8;
						goto IL_092d;
						IL_089f:
						NullReferenceException ex15 = new NullReferenceException();
						goto IL_08ad;
					}
					while (flag21);
					vector2 = vector;
					continue;
				}
				goto IL_093b;
			}
			// not recovered: Method not found @27AFA94
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			enumerator3 = enumerator7;
			obj28 = 0;
			num = unchecked((nint)null);
			ex16 = (NullReferenceException)(&enumerator3);
			ex17 = (NullReferenceException)(&enumerator3);
			goto IL_084c;
		}
		goto IL_096b;
		IL_084c:
		bool flag22 = enumerator == (Dictionary<System.__Canon, System.__Canon>.Enumerator)(object)0;
		object obj29 = !flag22;
		if (obj29 == null)
		{
			return;
		}
		goto IL_0979;
		IL_093b:
		NullReferenceException ex18 = new NullReferenceException();
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		enumerator3 = enumerator7;
		obj28 = 0;
		ex16 = (NullReferenceException)(&enumerator3);
		goto IL_096b;
		IL_0c38:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_096b:
		ex17 = new NullReferenceException();
		goto IL_0979;
		IL_0979:
		// not recovered: Method not found @186C100
		object obj30;
		OutOfMemoryException ex19;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)1;
			obj30 = obj28;
		}
		else
		{
			bool flag23 = num != 1;
			OutOfMemoryException ex20 = default;
			ex19 = ex20;
			if (flag23)
			{
				goto IL_0c38;
			}
			// not recovered: Method not found @3AE3D70
			object obj31 = default;
			obj30 = obj31;
			// not recovered: Method not found @3AE3D80
			obj28 = obj31;
		}
		// not recovered: Method not found @27AFA94
		bool flag24 = obj30 == null;
		num = unchecked((nint)null);
		ex17 = ex16;
		if (flag24)
		{
			goto IL_084c;
		}
		OutOfMemoryException ex21 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex19 = ex21;
		goto IL_0c38;
	}

	[Token(Token = "0x60011E9")]
	[Address(RVA = "0x1A33E9C", Offset = "0x1A2FE9C", Length = "0x1F0")]
	private void _0024zKkfYy(WarCorpse _1)
	{
		if (!_1)
		{
			return;
		}
		if ((object)_1 != null)
		{
			Transform transform = _1._0024WGppCI;
			if (!transform || !_0024IQFxle)
			{
				return;
			}
			object obj = this + 312;
			_0024VuirXL = _1;
			// not recovered: Method not found @1833880
			_0024OjXbMw = true;
			if (!_0024cKmsVe)
			{
				goto IL_019e;
			}
			if ((object)_0024cKmsVe != null)
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj2 = 0;
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v269 @ X8_v20+98]
				object obj4 = 0;
				_0024cKmsVe.linearVelocity = (Vector3)obj4;
				if ((object)_0024cKmsVe != null)
				{
					_0024cKmsVe.useGravity = false;
					nint num = unchecked((nint)null);
					goto IL_019e;
				}
			}
		}
		goto IL_0425;
		IL_02de:
		object obj5 = this + 328;
		Renderer[] array;
		_0024gCapeh = array;
		// not recovered: Method not found @1833880
		Renderer[] array2 = _0024gCapeh;
		if (_0024gCapeh == null || array2.Length < 1)
		{
			return;
		}
		object obj6 = array2.Length & 0xFFFFFFFFL;
		object obj7 = _0024gCapeh + 32;
		object obj8 = 0;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
			object obj9 = !flag;
			if (obj9 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v128 @ X22_v7+v201 @ X21_v7*8]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [v128 @ X22_v7+v201 @ X21_v7*8]
				if ((nint)0 == 0)
				{
					goto IL_0425;
				}
				// not recovered: Unmanaged memory load: [v128 @ X22_v7+v201 @ X21_v7*8]
				((Renderer)0).forceRenderingOff = true;
				nint num = unchecked((nint)null);
			}
			obj6 = array2.Length;
			obj8++;
			if ((nint)obj8 >= array2.Length)
			{
				return;
			}
		}
		goto IL_0433;
		IL_0425:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0433;
		IL_0433:
		throw new IndexOutOfRangeException();
		IL_019e:
		Player player = _0024IQFxle;
		if ((object)_0024IQFxle != null)
		{
			player.disableMovement = true;
			if ((bool)_0024VJkRuc)
			{
				PlayerNetwork playerNetwork = _0024VJkRuc;
				if ((object)_0024VJkRuc != null)
				{
					bool flag2 = playerNetwork.localRig;
					bool flag3 = !flag2;
					array = null;
					if (!flag3)
					{
						if ((object)playerNetwork.localRig == null)
						{
							goto IL_0425;
						}
						// not recovered: Unmanaged memory load: [3CD51F0]
						object obj10 = 0;
						// not recovered: Method not found @1E46204
						Renderer[] array3 = default;
						array = array3;
					}
					goto IL_02de;
				}
			}
			else
			{
				bool flag4 = (UnityEngine.Object)null;
				bool flag5 = !flag4;
				object obj11 = !flag5;
				array = null;
				if (obj11 == null)
				{
					goto IL_02de;
				}
			}
		}
		goto IL_0425;
	}

	[Token(Token = "0x60011EA")]
	[Address(RVA = "0x1A34200", Offset = "0x1A30200", Length = "0x164")]
	private void _0024OQQuwY()
	{
		if (~(_0024OjXbMw ? 1u : 0u) != 0)
		{
			return;
		}
		object obj = this + 312;
		_0024OjXbMw = false;
		_0024VuirXL = null;
		// not recovered: Method not found @1833880
		object obj5 = default;
		if ((bool)_0024cKmsVe)
		{
			_0024cKmsVe.useGravity = true;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v192 @ X8_v16+98]
			object obj4 = 0;
			_0024cKmsVe.linearVelocity = (Vector3)obj4;
			obj5 = 0;
		}
		if ((bool)_0024IQFxle)
		{
			Player player = _0024IQFxle;
			player.disableMovement = false;
		}
		Renderer[] array = _0024gCapeh;
		if (_0024gCapeh != null && array.Length >= 1)
		{
			object obj6 = array.Length & 0xFFFFFFFFL;
			object obj7 = _0024gCapeh + 32;
			object obj8 = 0;
			object obj9 = obj5;
			bool flag2;
			do
			{
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
				object obj10 = !flag;
				if (obj10 == null)
				{
					// not recovered: Unmanaged memory load: [v161 @ X23_v5+v162 @ X22_v6*8]
					if ((bool)(UnityEngine.Object)0)
					{
						// not recovered: Unmanaged memory load: [v161 @ X23_v5+v162 @ X22_v6*8]
						((Renderer)0).forceRenderingOff = false;
						obj9 = 0;
					}
					obj6 = array.Length;
					obj8++;
					flag2 = (nint)obj8 < array.Length;
					obj5 = obj9;
					continue;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				throw new NullReferenceException();
			}
			while (flag2);
		}
		object obj11 = this + 328;
		_0024gCapeh = null;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60011EB")]
	[Address(RVA = "0x1A34FCC", Offset = "0x1A30FCC", Length = "0x1D8")]
	private void _0024iSOPAd()
	{
		if (~(_0024OjXbMw ? 1u : 0u) != 0)
		{
			return;
		}
		if (~(_0024nperMt ? 1u : 0u) == 0)
		{
			if ((bool)_0024VuirXL)
			{
				Transform transform = _0024VuirXL._0024WGppCI;
				if ((bool)transform && (bool)_0024IQFxle)
				{
					Player player = _0024IQFxle;
					if ((bool)player.headCollider)
					{
						Player player2 = _0024IQFxle;
						Transform transform2 = player2.headCollider.transform;
						Vector3 position = transform2.position;
						Transform transform3 = _0024VuirXL._0024WGppCI;
						Vector3 position2 = transform3.position;
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj = 0;
						object obj2 = obj;
						// not recovered: Unmanaged memory load: [v214 @ X8_v17+98]
						object obj3 = 0;
						float num = _0024VuirXL._0024yOjqiO;
						// not recovered: Unmanaged memory load: [v147 @ X8_v18+18]
						float num2 = 0f * num;
						object obj4 = default;
						float num3 = (float)obj4 + num2;
						Vector3 _ = (Vector3)(num3 - obj4);
						_0024IQFxle._0024YsWynl(_);
						return;
					}
				}
			}
			if (~(_0024nperMt ? 1u : 0u) == 0)
			{
				return;
			}
		}
		_0024OQQuwY();
	}

	[Token(Token = "0x60011EC")]
	[Address(RVA = "0x1A351A4", Offset = "0x1A311A4", Length = "0x28")]
	public void _0024RqfoBB()
	{
		if (~(_0024nperMt ? 1u : 0u) != 0)
		{
			_0024OYGmoU = 0f;
			int num = _0024dqzlqp + 1;
			_0024HTcIGn = maxHealth;
			_0024dqzlqp = num;
		}
	}

	[Token(Token = "0x60011ED")]
	[Address(RVA = "0x1A343F8", Offset = "0x1A303F8", Length = "0xE0")]
	private void _0024YyMhdq()
	{
		// not recovered: Unmanaged memory load: [3CD52E8]
		object obj = 0;
		_0024OQQuwY();
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v52 @ X0_v4+98]
		object obj3 = 0;
		obj3 = 2;
		EarEffects._0024LXjTeY();
		Loudness._0024TuhcKq = 1f;
		_0024BJNGwJ = 0f;
		_0024nperMt = false;
		int num = _0024dqzlqp + 1;
		_0024HTcIGn = maxHealth;
		_0024dqzlqp = num;
	}

	[Token(Token = "0x60011EE")]
	[Address(RVA = "0x1A351CC", Offset = "0x1A311CC", Length = "0x4C4")]
	private unsafe void Update()
	{
		_0024TOaQoa();
		_0024mzfyiQ();
		bool flag = (byte)(~(_0024nperMt ? 1u : 0u)) != 0;
		object obj = !flag;
		float num2;
		if (obj == null)
		{
			float time = Time.time;
			float num = time - _0024IozNYJ;
			if (num > regenDelay)
			{
				num2 = _0024HTcIGn;
				if (_0024HTcIGn < maxHealth)
				{
					float deltaTime = Time.deltaTime;
					float num3 = regenRate * deltaTime;
					float num4 = _0024HTcIGn + num3;
					if (maxHealth < num4)
					{
						num4 = maxHealth;
					}
					_0024HTcIGn = num4;
				}
			}
		}
		float deltaTime2 = Time.deltaTime;
		// not recovered: Unmanaged memory load: [A1D994]
		float num5 = 0f;
		float num6 = deltaTime2;
		// not recovered: Unmanaged memory load: [A1D994]
		float num7 = num6 * 0f;
		float num8 = deltaTime2;
		// not recovered: Unmanaged memory load: [A1D994]
		float num9 = num8 * 0f;
		float num10 = 0f - num9;
		double num11 = 0.0 - (double)_0024OYGmoU;
		bool flag2 = num11 < 0.0;
		object obj2 = num11 ^ num11;
		object obj3 = num11 & obj2;
		bool flag3 = (nint)obj3 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag4 = flag2 == flag3;
		object obj4 = !flag4;
		object obj5 = ~obj4;
		if (obj5 != null)
		{
			num10 = num7;
		}
		bool flag5 = num11 < (double)num7;
		object obj6 = !flag5;
		float num12 = (float)num11 - num7;
		bool flag6 = num12 == 0f;
		float num13 = _0024OYGmoU + num10;
		object obj7 = !flag6;
		object obj8 = obj6 & obj7;
		object obj9 = ~obj8;
		if (obj9 != null)
		{
			num13 = 0f;
		}
		_0024OYGmoU = num13;
		bool flag7 = _0024ZHJmmw;
		bool flag8 = !flag7;
		MaterialPropertyBlock materialPropertyBlock = null;
		double num14 = _0024OYGmoU;
		float num15 = 0f;
		if (flag8)
		{
			goto IL_0650;
		}
		float num16 = maxHealth;
		// not recovered: Unmanaged memory load: [A1DC98]
		float num17 = num16 * 0f;
		bool flag9 = !(_0024HTcIGn < num17);
		float num18 = 0f;
		if (!flag9)
		{
			float time2 = Time.time;
			float num19 = time2 * 6f;
			// not recovered: Method not found @3AE3DE0
			float num20 = maxHealth;
			// not recovered: Unmanaged memory load: [A1D740]
			float num21 = num20 * 0f;
			float num22 = _0024HTcIGn / num21;
			// not recovered: Unmanaged memory load: [A1DAC0]
			num5 = 0f;
			float num23 = num19;
			// not recovered: Unmanaged memory load: [A1DCDC]
			float num24 = num23 * 0f;
			float num25 = num24;
			// not recovered: Unmanaged memory load: [A1DAC0]
			float num26 = num25 + 0f;
			double num27 = (double)num22 + 1.0;
			num18 = num26 * (float)num27;
			num11 = 1.0;
		}
		// not recovered: Unmanaged memory load: [A1DEB8]
		num2 = 0f;
		float num28 = _0024OYGmoU;
		// not recovered: Unmanaged memory load: [A1DEB8]
		float num29 = num28 * 0f;
		float num30 = num18 + num29;
		bool flag10 = num30 < 0f;
		num14 = 0.0;
		if (!flag10)
		{
			bool flag11 = !((double)num30 > 1.0);
			num14 = num30;
			if (!flag11)
			{
				num14 = 1.0;
			}
		}
		num13 = _0024BJNGwJ;
		float num31 = _0024BJNGwJ;
		// not recovered: Unmanaged memory load: [A1DCFC]
		num15 = num31 * 0f;
		double num32 = num14 - (double)num15;
		bool flag12 = num32 < 0.0;
		bool flag13 = num32 == 0.0;
		object obj10 = num14 ^ (double)num15;
		object obj11 = num14 ^ num32;
		object obj12 = obj10 & obj11;
		bool flag14 = (nint)obj12 < 0;
		bool flag15 = flag12 == flag14;
		object obj13 = !flag13;
		object obj14 = flag15 & obj13;
		object obj15 = ~obj14;
		if (obj15 == null)
		{
			num15 = (float)num14;
		}
		bool flag16 = num13 < 0f;
		bool flag17 = num13 == 0f;
		object obj16 = num13 ^ num13;
		object obj17 = num13 & obj16;
		bool flag18 = (nint)obj17 < 0;
		bool flag19 = flag16 == flag18;
		object obj18 = !flag17;
		object obj19 = flag19 & obj18;
		obj9 = ~obj19;
		if (obj9 == null)
		{
			num14 = num15;
		}
		bool flag20 = (object)_0024ZHJmmw == null;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = enumerator2;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		bool flag21 = false;
		object obj23 = default;
		if (!flag20)
		{
			// not recovered: Unmanaged memory load: [A1DBB4]
			num13 = 0f;
			double num33 = num14;
			// not recovered: Unmanaged memory load: [A1DBB4]
			double num34 = num33 - 0.0;
			bool flag22 = num34 < 0.0;
			bool flag23 = num34 == 0.0;
			double num35 = num14;
			// not recovered: Unmanaged memory load: [A1DBB4]
			object obj20 = num35 ^ 0;
			object obj21 = num14 ^ num34;
			object obj22 = obj20 & obj21;
			bool flag24 = (nint)obj22 < 0;
			bool flag25 = flag22 == flag24;
			obj18 = !flag23;
			bool flag26 = (byte)((flag25 & obj18) ? 1 : 0) != 0;
			_0024ZHJmmw.enabled = flag26;
			bool flag27 = (object)_0024ZHJmmw == null;
			enumerator = enumerator2;
			enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			obj23 = 0;
			flag21 = flag26;
			if (!flag27)
			{
				bool flag28 = _0024ZHJmmw.enabled;
				bool flag29 = !flag28;
				obj23 = 0;
				materialPropertyBlock = null;
				if (flag29)
				{
					goto IL_0650;
				}
				bool flag30 = (object)_0024ZHJmmw == null;
				enumerator = enumerator2;
				enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				obj23 = 0;
				flag21 = false;
				if (!flag30)
				{
					_0024ZHJmmw.GetPropertyBlock(_0024KibDdN);
					num15 = _0024BJNGwJ;
					bool flag31 = _0024BJNGwJ < 0f;
					num13 = 0f;
					if (!flag31)
					{
						bool flag32 = !((double)_0024BJNGwJ > 1.0);
						num13 = _0024BJNGwJ;
						if (!flag32)
						{
							num13 = 1f;
						}
					}
					bool flag33 = _0024KibDdN == null;
					enumerator = enumerator2;
					enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					obj23 = 0;
					flag21 = (byte)(int)_0024KibDdN != 0;
					if (!flag33)
					{
						// not recovered: Unmanaged memory load: [3CD4C28]
						object obj24 = 0;
						float num36 = num13;
						// not recovered: Unmanaged memory load: [A1DE4C]
						float num37 = num36 * 0f;
						num7 = num13 * 0f;
						float num38 = num13 * num2;
						// not recovered: Unmanaged memory load: [A1DE4C]
						num15 = 0f - num37;
						num5 = num7 + 1f;
						Color color = (Color)(num2 - num38);
						_0024KibDdN.SetColor((string)obj24, color);
						bool flag34 = _0024KibDdN == null;
						enumerator = enumerator2;
						enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						double num39 = 1.0;
						obj23 = 0;
						flag21 = (byte)(int)obj24 != 0;
						num11 = num15;
						num13 = (float)color;
						if (!flag34)
						{
							// not recovered: Unmanaged memory load: [3CD5C00]
							object obj25 = 0;
							_0024KibDdN.SetFloat((string)obj25, (float)num14);
							bool flag35 = (object)_0024ZHJmmw == null;
							enumerator = enumerator2;
							enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							num39 = 1.0;
							obj23 = 0;
							flag21 = (byte)(int)obj25 != 0;
							num11 = num15;
							num13 = (float)num14;
							if (!flag35)
							{
								materialPropertyBlock = _0024KibDdN;
								_0024ZHJmmw.SetPropertyBlock(_0024KibDdN);
								num39 = 1.0;
								obj23 = 0;
								num11 = num15;
								num13 = (float)num14;
								goto IL_0650;
							}
						}
					}
				}
			}
		}
		goto IL_09f4;
		IL_0f3d:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0f60:
		bool flag36 = enumerator == (Dictionary<System.__Canon, System.__Canon>.Enumerator)(object)0;
		object obj26 = !flag36;
		object obj27;
		if (obj26 == null)
		{
			if ((nint)obj27 != 12)
			{
				bool flag37 = obj27 == null;
				object obj28 = !flag37;
				if (obj28 != null)
				{
					return;
				}
			}
			_0024TnTGjf();
			return;
		}
		goto IL_0a02;
		IL_09f4:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0a02;
		IL_0650:
		bool flag38 = _0024npslQN == null;
		enumerator = enumerator2;
		enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		flag21 = (byte)(int)materialPropertyBlock != 0;
		if (flag38)
		{
			goto IL_09f4;
		}
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024npslQN).GetEnumerator();
		num15 = (float)enumerator2;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator6 = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator5 = enumerator6;
		UnityEngine.Object obj29 = default;
		object obj38 = default;
		NullReferenceException ex5 = default;
		while (enumerator3.MoveNext())
		{
			bool flag39 = (object)obj29 == null;
			flag21 = false;
			num13 = (float)enumerator5;
			if (flag39)
			{
				goto IL_09b6;
			}
			object obj30 = obj29 + 224;
			if (obj30 == null)
			{
				continue;
			}
			num13 = Time.time;
			// not recovered: Unmanaged memory load: [v614 @ stack_-68 (UnityEngine.Object)+D8]
			num15 = 0f;
			float num40 = num13;
			// not recovered: Unmanaged memory load: [v614 @ stack_-68 (UnityEngine.Object)+D8]
			bool flag40 = num40 < 0f;
			enumerator5 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num13;
			if (flag40)
			{
				continue;
			}
			object obj31 = obj30;
			bool flag41 = obj30 == null;
			flag21 = false;
			if (!flag41)
			{
				// not recovered: Unmanaged memory load: [v311 @ X22_v6+18]
				if ((nint)0 >= (nint)1)
				{
					// not recovered: Unmanaged memory load: [v311 @ X22_v6+18]
					object obj32 = 0 & 0xFFFFFFFFL;
					object obj33 = obj30 + 32;
					object obj34 = 0;
					object obj35 = obj23;
					flag21 = false;
					while (true)
					{
						bool flag42 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj34) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj32);
						object obj36 = !flag42;
						if (obj36 == null)
						{
							// not recovered: Unmanaged memory load: [v541 @ X24_v8+v634 @ X23_v10*8]
							bool flag43 = (UnityEngine.Object)0;
							bool flag44 = !flag43;
							flag21 = false;
							if (!flag44)
							{
								// not recovered: Unmanaged memory load: [v541 @ X24_v8+v634 @ X23_v10*8]
								bool flag45 = (nint)0 == 0;
								flag21 = false;
								if (flag45)
								{
									goto IL_09a0;
								}
								// not recovered: Unmanaged memory load: [v541 @ X24_v8+v634 @ X23_v10*8]
								((Renderer)0).forceRenderingOff = false;
								obj35 = 0;
								flag21 = false;
							}
							// not recovered: Unmanaged memory load: [v311 @ X22_v6+18]
							obj32 = 0;
							object obj37 = obj34 + 1;
							// not recovered: Unmanaged memory load: [v311 @ X22_v6+18]
							bool flag46 = (nint)obj37 < 0;
							obj23 = obj35;
							obj34 = obj37;
							if (!flag46)
							{
								break;
							}
							continue;
						}
						IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
						goto IL_09a0;
						IL_09a0:
						NullReferenceException ex3 = new NullReferenceException();
						obj23 = obj35;
						goto IL_09b6;
					}
				}
				obj30 = 0;
				// not recovered: Method not found @1833880
				enumerator5 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num13;
				continue;
			}
			goto IL_09c4;
			IL_09c4:
			NullReferenceException ex4 = new NullReferenceException();
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			enumerator3 = enumerator6;
			obj38 = 0;
			ex5 = (NullReferenceException)(&enumerator3);
			goto IL_09f4;
			IL_09b6:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_09c4;
		}
		// not recovered: Method not found @27AFA94
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		enumerator3 = enumerator6;
		obj38 = 0;
		ex5 = (NullReferenceException)(&enumerator3);
		flag21 = false;
		num13 = (float)enumerator5;
		ex = (NullReferenceException)(&enumerator3);
		obj27 = 12;
		goto IL_0f60;
		IL_0a02:
		// not recovered: Method not found @186C100
		object obj39;
		OutOfMemoryException ex7;
		if ((flag21 ? 1 : 0) == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)1;
			obj39 = obj38;
		}
		else
		{
			bool flag47 = !flag21;
			OutOfMemoryException ex8 = default;
			ex7 = ex8;
			if (flag47)
			{
				goto IL_0f3d;
			}
			// not recovered: Method not found @3AE3D70
			object obj40 = default;
			obj39 = obj40;
			// not recovered: Method not found @3AE3D80
			obj38 = obj40;
		}
		// not recovered: Method not found @27AFA94
		bool flag48 = obj39 == null;
		object obj41 = !flag48;
		if (obj41 == null)
		{
			flag21 = false;
			ex = ex5;
			obj27 = 0;
			goto IL_0f60;
		}
		OutOfMemoryException ex9 = new OutOfMemoryException();
		flag21 = false;
		ex7 = ex9;
		goto IL_0f3d;
	}

	[Token(Token = "0x60011EF")]
	[Address(RVA = "0x1A35C44", Offset = "0x1A31C44", Length = "0x528")]
	private void _0024TnTGjf()
	{
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v76 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!_0024VJkRuc || !(UnityEngine.Object)obj3)
		{
			return;
		}
		int num;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v82 @ X20_v3 (UnityEngine.Object)+118]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v82 @ X20_v3 (UnityEngine.Object)+118]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v251 @ X8_v11+20]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v251 @ X8_v11+20]
				if ((nint)0 == 0)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [v151 @ X8_v12+38]
				bool flag = (UnityEngine.Object)0;
				// not recovered: Unmanaged memory load: [v82 @ X20_v3 (UnityEngine.Object)+118]
				object obj7 = 0;
				if (flag)
				{
					// not recovered: Unmanaged memory load: [v82 @ X20_v3 (UnityEngine.Object)+118]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v393 @ X8_v13+20]
						object obj8 = 0;
						// not recovered: Unmanaged memory load: [v393 @ X8_v13+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v343 @ X9_v27+38]
							object obj9 = 0;
							// not recovered: Unmanaged memory load: [v343 @ X9_v27+38]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v344 @ X9_v28+20]
								num = 0;
								goto IL_0214;
							}
						}
					}
				}
				else
				{
					// not recovered: Unmanaged memory load: [v82 @ X20_v3 (UnityEngine.Object)+118]
					if ((nint)0 != 0)
					{
						num = -1;
						goto IL_0214;
					}
				}
			}
		}
		goto IL_09ac;
		IL_0214:
		// not recovered: Unmanaged memory load: [v393 @ X8_v13+28]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v393 @ X8_v13+28]
		int num2;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v394 @ X8_v14+38]
			if (!(UnityEngine.Object)0)
			{
				num2 = -1;
				goto IL_0b9a;
			}
			// not recovered: Unmanaged memory load: [v82 @ X20_v3 (UnityEngine.Object)+118]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v82 @ X20_v3 (UnityEngine.Object)+118]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v395 @ X8_v72+28]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v395 @ X8_v72+28]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v396 @ X8_v73+38]
					object obj13 = 0;
					// not recovered: Unmanaged memory load: [v396 @ X8_v73+38]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v397 @ X8_v74+20]
						num2 = 0;
						goto IL_0b9a;
					}
				}
			}
		}
		goto IL_09ac;
		IL_09ba:
		throw new IndexOutOfRangeException();
		IL_09ac:
		NullReferenceException ex = new NullReferenceException();
		goto IL_09ba;
		IL_0b64:
		byte b;
		if (~(_0024nperMt ? 1u : 0u) == 0)
		{
			b = 0;
		}
		else
		{
			byte b2 = ((GunHands)obj3)._0024eBNpgR;
			b = b2;
		}
		_0024IHMgkT obj14 = _0024CKpbDt;
		int num4;
		int num5;
		byte b3;
		if (_0024CKpbDt != null)
		{
			int num3 = ((~(obj14._0024NVDzTe ? 1u : 0u) == 0) ? obj14._0024jLxwhC : 0);
			bool _;
			if (num == _0024rPxTDP && num2 == _0024hCpyhR && num4 == _0024diIsLs && num5 == _0024rxdHQb && _0024pqTXab == b3 && _0024SKIxRc == b && num3 == _0024UazMVg)
			{
				float time = Time.time;
				if (time < _0024tpnLkg)
				{
					return;
				}
				_ = false;
			}
			else
			{
				_ = true;
			}
			_0024rPxTDP = num;
			_0024hCpyhR = num2;
			_0024diIsLs = num4;
			_0024pqTXab = b3;
			_0024SKIxRc = b;
			_0024UazMVg = num3;
			_0024rxdHQb = num5;
			float time2 = Time.time;
			float num6 = time2 + equipInterval;
			_0024tpnLkg = num6;
			if (_0024rGxcKj != null)
			{
				byte[] array = default;
				array[0] = 8;
				if (_0024rGxcKj != null)
				{
					object obj15 = num + 1;
					byte[] array2 = default;
					array2[1] = (byte)(int)obj15;
					byte[] array3 = _0024rGxcKj;
					if (_0024rGxcKj != null)
					{
						bool flag2 = array3.Length < 2;
						object obj16 = !flag2;
						object obj17 = array3.Length - 2;
						bool flag3 = obj17 == null;
						object obj18 = ~obj16;
						object obj19 = obj18 | flag3;
						if (obj19 != null)
						{
							goto IL_09ba;
						}
						object obj20 = num2 + 1;
						array3[2] = (byte)(int)obj20;
						if (_0024rGxcKj != null)
						{
							object obj21 = num4 + 1;
							byte[] array4 = default;
							array4[3] = (byte)(int)obj21;
							byte[] array5 = _0024rGxcKj;
							if (_0024rGxcKj != null)
							{
								bool flag4 = array5.Length < 4;
								object obj22 = !flag4;
								object obj23 = array5.Length - 4;
								bool flag5 = obj23 == null;
								object obj24 = ~obj22;
								object obj25 = obj24 | flag5;
								if (obj25 != null)
								{
									goto IL_09ba;
								}
								object obj26 = num5 + 1;
								array5[4] = (byte)(int)obj26;
								byte[] array6 = _0024rGxcKj;
								if (_0024rGxcKj != null)
								{
									bool flag6 = array6.Length < 5;
									object obj27 = !flag6;
									object obj28 = array6.Length - 5;
									bool flag7 = obj28 == null;
									object obj29 = ~obj27;
									object obj30 = obj29 | flag7;
									if (obj30 != null)
									{
										goto IL_09ba;
									}
									array6[5] = b3;
									byte[] array7 = _0024rGxcKj;
									if (_0024rGxcKj != null)
									{
										bool flag8 = array7.Length < 6;
										object obj31 = !flag8;
										object obj32 = array7.Length - 6;
										bool flag9 = obj32 == null;
										object obj33 = ~obj31;
										object obj34 = obj33 | flag9;
										if (obj34 != null)
										{
											goto IL_09ba;
										}
										array7[6] = b;
										if (_0024rGxcKj != null)
										{
											byte[] array8 = default;
											array8[7] = (byte)num3;
											byte[] array9 = _0024rGxcKj;
											if (_0024rGxcKj != null)
											{
												bool flag10 = array9.Length < 8;
												object obj35 = !flag10;
												object obj36 = array9.Length - 8;
												bool flag11 = obj36 == null;
												object obj37 = ~obj35;
												object obj38 = obj37 | flag11;
												if (obj38 != null)
												{
													goto IL_09ba;
												}
												int num7 = num3 >> 8;
												array9[8] = (byte)num7;
												if ((object)_0024VJkRuc != null)
												{
													_0024VJkRuc._0024JyIUcS(_0024rGxcKj, 9, _);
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
		goto IL_09ac;
		IL_0b9a:
		// not recovered: Unmanaged memory load: [3CD4C10]
		object obj39 = 0;
		object obj40 = obj39;
		// not recovered: Unmanaged memory load: [v456 @ X8_v18+98]
		object obj41 = 0;
		if (!(UnityEngine.Object)obj41)
		{
			num4 = -1;
		}
		else
		{
			object obj42 = obj39;
			// not recovered: Unmanaged memory load: [v471 @ X8_v67+98]
			object obj43 = 0;
			object obj44 = obj43;
			if (obj43 == null)
			{
				goto IL_09ac;
			}
			// not recovered: Unmanaged memory load: [v406 @ X8_v69+94]
			num4 = 0;
		}
		// not recovered: Unmanaged memory load: [3CD4C18]
		object obj45 = 0;
		object obj46 = obj45;
		// not recovered: Unmanaged memory load: [v487 @ X8_v23+98]
		object obj47 = 0;
		if (!(UnityEngine.Object)obj47)
		{
			num5 = -1;
		}
		else
		{
			object obj48 = obj45;
			// not recovered: Unmanaged memory load: [v502 @ X8_v60+98]
			object obj49 = 0;
			object obj50 = obj49;
			if (obj49 == null)
			{
				goto IL_09ac;
			}
			// not recovered: Unmanaged memory load: [v407 @ X8_v62+70]
			num5 = 0;
		}
		// not recovered: Unmanaged memory load: [3CD4C20]
		object obj51 = 0;
		object obj52 = obj51;
		// not recovered: Unmanaged memory load: [v518 @ X8_v28+98]
		object obj53 = 0;
		if ((bool)(UnityEngine.Object)obj53)
		{
			object obj54 = obj51;
			// not recovered: Unmanaged memory load: [v545 @ X8_v54+98]
			object obj55 = 0;
			if (obj55 == null)
			{
				goto IL_09ac;
			}
			if (((Loadout)obj55)._0024RDPaOs && !Traitors._0024RNniif)
			{
				b3 = 1;
				goto IL_0b64;
			}
		}
		byte b4 = ((GunHands)obj3)._0024rmOuMZ;
		b3 = b4;
		goto IL_0b64;
	}

	[Token(Token = "0x60011F0")]
	[Address(RVA = "0x1A36184", Offset = "0x1A32184", Length = "0x1AF0")]
	private unsafe void LateUpdate()
	{
		_0024iSOPAd();
		float deltaTime = Time.deltaTime;
		List<string> list = _0024aZTgri;
		bool flag = _0024aZTgri == null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		Vector3 _ = (Vector3)0;
		Quaternion _2 = (Quaternion)0;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		float num = deltaTime;
		int num3 = default;
		nint num4 = default;
		NullReferenceException ex = default;
		object obj;
		object obj3 = default;
		Transform transform;
		Quaternion[] array = default;
		double num13 = default;
		object obj16 = default;
		NullReferenceException ex2 = default;
		NullReferenceException ex3;
		string text;
		_0024VHFNzj obj23;
		System.__Canon _Canon;
		NullReferenceException ex4 = default;
		bool flag30;
		_0024VHFNzj obj33;
		bool flag59 = default;
		bool flag63;
		float num72;
		NullReferenceException ex6;
		object obj161;
		object obj162;
		int size;
		bool flag7;
		nint num188;
		if (!flag)
		{
			size = list._size;
			int num2 = list._version + 1;
			list._size = 0;
			list._version = num2;
			if (list._size >= 1)
			{
				Array.Clear(list._items, 0, list._size);
				num3 = 0;
				num4 = unchecked((nint)null);
			}
			bool flag2 = _0024npslQN == null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			_ = (Vector3)0;
			_2 = (Quaternion)0;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			ex = (NullReferenceException)num2;
			num = deltaTime;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD7C00]
				obj = 0;
				Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024npslQN).GetEnumerator();
				object obj2 = (object)(&obj3);
				object obj5 = default;
				object obj4 = (object)(&obj5);
				float num5 = deltaTime * -22f;
				// not recovered: Method not found @3AE3DA0
				double num6 = 1.0 - (double)num5;
				float num7 = deltaTime * 1.128792E+09f;
				double num8 = num6 - 1.0;
				bool flag3 = num8 < 0.0;
				bool flag4 = num8 == 0.0;
				object obj6 = num6 ^ 1.0;
				object obj7 = num6 ^ num8;
				object obj8 = obj6 & obj7;
				bool flag5 = (nint)obj8 < 0;
				bool flag6 = flag3 == flag5;
				object obj9 = !flag4;
				object obj10 = flag6 & obj9;
				object obj11 = ~obj10;
				double num9 = ((obj11 != null) ? num6 : 1.0);
				if (num6 < 0.0)
				{
					num9 = 0.0;
				}
				float num10 = num7 * num7;
				_ = (Vector3)0;
				_2 = (Quaternion)0;
				transform = (Transform)(object)array;
				float num11 = num7;
				object obj12 = 0;
				double num12 = num6;
				object obj13 = 0;
				object obj14 = 0;
				// not recovered: Unmanaged memory load: [A1DBB8]
				num13 = 0.0;
				float num14 = deltaTime;
				float num15 = 0f;
				flag7 = (byte)num3 != 0;
				ex = (NullReferenceException)num2;
				num = num10;
				_0024VHFNzj obj15 = default;
				Quaternion quaternion6 = default;
				float num46 = default;
				double num47 = default;
				object obj69 = default;
				Quaternion b = default;
				object obj81 = default;
				float num71 = default;
				Vector3 euler = default;
				Vector3 euler2 = default;
				object obj111 = default;
				object obj112 = default;
				Quaternion quaternion3 = default;
				double num41 = default;
				Quaternion quaternion5 = default;
				Quaternion a = default;
				float num21 = default;
				double num23 = default;
				while (enumerator2.MoveNext())
				{
					bool flag8 = obj15 == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					obj16 = 0;
					ex2 = (NullReferenceException)(&enumerator2);
					// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
					enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					ex3 = null;
					num3 = (flag7 ? 1 : 0);
					text = null;
					if (flag8)
					{
						goto IL_5e57;
					}
					UnityEngine.Object obj17 = obj15._0024lOwLGO;
					bool flag9 = obj12 == null;
					object obj18 = !flag9;
					if (obj18 == null)
					{
						obj12 = 1;
					}
					bool flag10 = obj17;
					bool flag11 = !flag10;
					object obj19 = !flag11;
					int num17;
					bool flag16;
					if (obj19 == null)
					{
						int _3 = 0;
						object obj20 = 1;
						object obj22;
						do
						{
							// not recovered: Unmanaged memory load: [v1000 @ X8_v110+FF]
							_0024CZyywp((string)0, obj15, _3, _4: true);
							object obj21 = obj20 & 1;
							bool flag12 = obj21 == null;
							obj22 = !flag12;
							_3 = 1;
							obj20 = 0;
						}
						while (obj22 != null);
						int[] array2 = obj15._0024HgnpmJ;
						bool flag13 = obj15._0024HgnpmJ == null;
						num3 = 1;
						// not recovered: Unmanaged memory load: [v1000 @ X8_v110+FF]
						text = (string)0;
						obj23 = obj15;
						if (flag13)
						{
							goto IL_5dee;
						}
						num3 = 1;
						// not recovered: Unmanaged memory load: [v1000 @ X8_v110+FF]
						text = (string)0;
						size = (int)obj15;
						int num16 = 0;
						while (num16 < array2.Length)
						{
							// not recovered: Unmanaged memory load: [v1000 @ X8_v110+FF]
							_0024Ppxhyw((string)0, obj15, num16);
							array2 = obj15._0024HgnpmJ;
							num17 = num16 + 1;
							bool flag14 = obj15._0024HgnpmJ == null;
							object obj24 = !flag14;
							num3 = num16;
							// not recovered: Unmanaged memory load: [v1000 @ X8_v110+FF]
							text = (string)0;
							size = (int)obj15;
							num16 = num17;
							if (obj24 != null)
							{
								continue;
							}
							goto IL_03f8;
						}
						List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024aZTgri;
						bool flag15 = _0024aZTgri == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						flag16 = true;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex3 = null;
						if (!flag15)
						{
							System.__Canon[] items = list2._items;
							// not recovered: Unmanaged memory load: [3CD4DA8]
							object obj25 = 0;
							int version = list2._version + 1;
							ex = (NullReferenceException)obj25;
							list2._version = version;
							bool flag17 = list2._items == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							flag16 = true;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex3 = null;
							if (!flag17)
							{
								version = list2._size;
								bool flag18 = (byte)items.Length != 0;
								bool flag19 = list2._size < items.Length;
								object obj26 = !flag19;
								if (obj26 == null)
								{
									int size2 = list2._size + 1;
									list2._size = size2;
									ex = (NullReferenceException)items.Length;
									bool flag20 = list2._size < items.Length;
									object obj27 = !flag20;
									enumerator = (List<System.__Canon>.Enumerator)0;
									flag16 = true;
									array = (Quaternion[])(object)transform;
									obj16 = 0;
									ex2 = (NullReferenceException)(&enumerator2);
									// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
									enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
									ex3 = null;
									_Canon = (System.__Canon)(object)text;
									if (obj27 == null)
									{
										object obj28 = list2._items + list2._size;
										object obj29 = obj28 + 32;
										// not recovered: Unmanaged memory load: [v1000 @ X8_v110+FF]
										obj29 = 0;
										// not recovered: Method not found @1833880
										flag16 = true;
										flag7 = (byte)num3 != 0;
										continue;
									}
									goto IL_5ed7;
								}
								object stackTrace = ((Exception)ex)._stackTrace;
								// not recovered: Unmanaged memory load: [v2112 @ X8_v322 (System.Object)+58]
								size = 0;
								List<string> list3 = _0024aZTgri;
								// not recovered: Unmanaged memory load: [v1000 @ X8_v110+FF]
								((List<System.__Canon>)(object)list3).AddWithResize((System.__Canon)0);
								flag16 = true;
								flag7 = (byte)num3 != 0;
								continue;
							}
						}
						goto IL_5e49;
					}
					RemotePlayer remotePlayer = obj15._0024lOwLGO;
					bool flag21 = (object)obj15._0024lOwLGO == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					array = (Quaternion[])(object)transform;
					obj16 = 0;
					ex2 = (NullReferenceException)(&enumerator2);
					// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
					enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					ex4 = null;
					num3 = (flag7 ? 1 : 0);
					num4 = unchecked((nint)null);
					if (flag21)
					{
						goto IL_5f82;
					}
					UnityEngine.Object rig = remotePlayer.rig;
					bool flag22 = remotePlayer.rig;
					bool flag23 = !flag22;
					nint num18 = unchecked((nint)null);
					if (!flag23)
					{
						bool flag24 = (object)remotePlayer.rig == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						array = (Quaternion[])(object)transform;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num3 = (flag7 ? 1 : 0);
						num4 = unchecked((nint)null);
						if (flag24)
						{
							goto IL_6000;
						}
						GameObject gameObject = remotePlayer.rig.gameObject;
						bool flag25 = (object)gameObject == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						array = (Quaternion[])(object)transform;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num3 = (flag7 ? 1 : 0);
						num4 = unchecked((nint)null);
						if (flag25)
						{
							goto IL_5fba;
						}
						bool activeSelf = gameObject.activeSelf;
						bool flag26 = !activeSelf;
						num18 = unchecked((nint)null);
						if (!flag26)
						{
							num = Time.time;
							num13 = obj15._0024WoTBTp;
							float num19 = num - obj15._0024WoTBTp;
							bool flag27 = num19 < 0f;
							object obj30 = num ^ obj15._0024WoTBTp;
							object obj31 = num ^ num19;
							object obj32 = obj30 & obj31;
							bool flag28 = (nint)obj32 < 0;
							bool flag29 = flag27 == flag28;
							flag30 = flag29;
							num18 = unchecked((nint)null);
							goto IL_66dc;
						}
					}
					flag30 = false;
					goto IL_66dc;
					IL_1e66:
					Quaternion[] array3;
					transform = (Transform)(object)array3;
					flag7 = (byte)num3 != 0;
					continue;
					IL_5dee:
					NullReferenceException ex5 = new NullReferenceException();
					enumerator = (List<System.__Canon>.Enumerator)0;
					flag16 = true;
					obj16 = 0;
					ex2 = (NullReferenceException)(&enumerator2);
					ex3 = null;
					goto IL_5e25;
					IL_0b82:
					bool flag31 = obj15._0024KazAbq;
					bool flag32 = !flag31;
					double num20 = num21;
					float num22 = (float)num23;
					Quaternion quaternion = (Quaternion)num12;
					bool flag34;
					if (!flag32)
					{
						bool flag33 = (object)obj15._0024KazAbq == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						flag34 = obj15._0024VfAjcl;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num4 = unchecked((nint)null);
						if (flag33)
						{
							goto IL_6168;
						}
						GameObject gameObject2 = obj15._0024KazAbq.gameObject;
						bool flag35 = (object)gameObject2 == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						flag34 = obj15._0024VfAjcl;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num4 = unchecked((nint)null);
						if (flag35)
						{
							goto IL_615a;
						}
						bool activeSelf2 = gameObject2.activeSelf;
						bool flag36 = !activeSelf2;
						num20 = num21;
						num22 = (float)num23;
						quaternion = (Quaternion)num12;
						if (!flag36)
						{
							bool flag37 = (object)obj15._0024KazAbq == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							flag34 = obj15._0024VfAjcl;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex4 = null;
							obj33 = null;
							if (flag37)
							{
								goto IL_62ca;
							}
							GameObject gameObject3 = obj15._0024KazAbq.gameObject;
							bool flag38 = (object)gameObject3 == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							flag34 = obj15._0024VfAjcl;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex4 = null;
							obj33 = null;
							if (flag38)
							{
								goto IL_62d8;
							}
							gameObject3.SetActive(value: false);
							num20 = num21;
							num22 = (float)num23;
							quaternion = (Quaternion)num12;
						}
					}
					goto IL_13ac;
					IL_03f8:
					num3 = num17;
					// not recovered: Unmanaged memory load: [v1000 @ X8_v110+FF]
					text = (string)0;
					obj23 = obj15;
					goto IL_5dee;
					IL_66dc:
					bool flag39 = (byte)(~(obj15._0024VfAjcl ? 1u : 0u)) != 0;
					obj33 = (_0024VHFNzj)num18;
					if (!flag39)
					{
						// not recovered: Unmanaged memory load: [3CD4C20]
						object obj34 = 0;
						object obj35 = obj34;
						// not recovered: Unmanaged memory load: [v6179 @ X8_v301+98]
						object obj36 = 0;
						bool flag40 = (UnityEngine.Object)obj36;
						bool flag41 = !flag40;
						ex6 = ex;
						WarNet warNet = (WarNet)flag40;
						if (!flag41)
						{
							// not recovered: Unmanaged memory load: [3CD4C20]
							object obj37 = 0;
							object obj38 = obj37;
							// not recovered: Unmanaged memory load: [v7040 @ X8_v309+98]
							object obj39 = 0;
							ex6 = (NullReferenceException)obj39;
							bool flag42 = obj39 == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex4 = null;
							num4 = unchecked((nint)null);
							if (flag42)
							{
								goto IL_6200;
							}
							RemotePlayer remotePlayer2 = obj15._0024lOwLGO;
							bool flag43 = (object)obj15._0024lOwLGO == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex4 = null;
							num4 = unchecked((nint)null);
							if (flag43)
							{
								goto IL_61aa;
							}
							bool flag44 = ((Exception)ex6)._stackTrace == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex4 = null;
							num4 = unchecked((nint)null);
							if (flag44)
							{
								goto IL_61b8;
							}
							size = remotePlayer2._0024JArvWr;
							object stackTrace2 = ((Exception)ex6)._stackTrace;
							// not recovered: Unmanaged memory load: [v1000 @ X8_v110+FF]
							bool flag45 = ((_0024CvTYQq)stackTrace2)._0024Pfhiuy((string)0, remotePlayer2._0024JArvWr);
							bool flag46 = !flag45;
							object obj40 = !flag46;
							warNet = (WarNet)flag45;
							flag7 = false;
							// not recovered: Unmanaged memory load: [v1000 @ X8_v110+FF]
							obj33 = (_0024VHFNzj)0;
							ex = (NullReferenceException)obj39;
							if (obj40 != null)
							{
								goto IL_0a96;
							}
						}
						warNet._0024szBRKX(obj15, -1);
						flag7 = false;
						obj33 = obj15;
						ex = ex6;
						size = -1;
					}
					goto IL_0a96;
					IL_0a96:
					if (!obj15._0024VfAjcl || !flag30)
					{
						goto IL_0b82;
					}
					object obj41;
					if (obj15._0024wJvCii != 1)
					{
						if (obj15._0024wJvCii != 2)
						{
							goto IL_0b82;
						}
						bool flag47 = (object)remotePlayer.rig == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						flag34 = obj15._0024VfAjcl;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						if (flag47)
						{
							goto IL_62bc;
						}
						obj41 = remotePlayer.rig + 120;
					}
					else
					{
						bool flag48 = (object)remotePlayer.rig == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						flag34 = obj15._0024VfAjcl;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						if (flag48)
						{
							goto IL_62e6;
						}
						obj41 = remotePlayer.rig + 96;
					}
					obj17 = (UnityEngine.Object)obj41;
					transform = (Transform)(obj15 + 168);
					bool flag49 = transform;
					bool flag50 = !flag49;
					object obj42 = !flag50;
					if (obj42 == null)
					{
						bool flag51 = (object)obj15._0024lOwLGO == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						flag34 = obj15._0024VfAjcl;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						obj33 = null;
						if (flag51)
						{
							goto IL_62ae;
						}
						Transform transform2 = obj15._0024lOwLGO.transform;
						bool flag52 = obj13 == null;
						object obj43 = !flag52;
						if (obj43 == null)
						{
							obj13 = 1;
						}
						Transform transform3 = GunHands._0024tCeRix(transform2);
						transform = transform3;
						// not recovered: Method not found @1833880
						UnityEngine.Object obj44 = transform2;
					}
					bool flag53 = transform;
					bool flag54 = !flag53;
					num20 = num21;
					num22 = (float)num23;
					quaternion = (Quaternion)num12;
					if (!flag54)
					{
						bool flag55 = obj17;
						bool flag56 = !flag55;
						num20 = num21;
						num22 = (float)num23;
						quaternion = (Quaternion)num12;
						if (!flag56)
						{
							bool flag57 = (object)transform == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							flag34 = obj15._0024VfAjcl;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex4 = null;
							obj33 = null;
							if (flag57)
							{
								goto IL_634a;
							}
							GameObject gameObject4 = transform.gameObject;
							bool flag58 = (object)gameObject4 == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							flag59 = flag30;
							flag34 = obj15._0024VfAjcl;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex4 = null;
							obj33 = null;
							if (flag58)
							{
								goto IL_6334;
							}
							bool activeSelf3 = gameObject4.activeSelf;
							bool flag60 = !activeSelf3;
							object obj45 = !flag60;
							bool flag61 = false;
							if (obj45 == null)
							{
								bool flag62 = (object)transform == null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								flag34 = obj15._0024VfAjcl;
								obj16 = 0;
								ex2 = (NullReferenceException)(&enumerator2);
								// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
								enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								ex4 = null;
								flag63 = false;
								if (flag62)
								{
									goto IL_637c;
								}
								GameObject gameObject5 = transform.gameObject;
								bool flag64 = (object)gameObject5 == null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								flag34 = obj15._0024VfAjcl;
								obj16 = 0;
								ex2 = (NullReferenceException)(&enumerator2);
								// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
								enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								ex4 = null;
								flag63 = false;
								if (flag64)
								{
									goto IL_638a;
								}
								gameObject5.SetActive(value: true);
								flag61 = true;
								size = 0;
							}
							bool flag65 = (object)obj17 == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							flag34 = obj15._0024VfAjcl;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex4 = null;
							obj33 = (_0024VHFNzj)flag61;
							if (flag65)
							{
								goto IL_6358;
							}
							transform = transform;
							Vector3 position = ((Transform)obj17).position;
							Vector3 forward = ((Transform)obj17).forward;
							Quaternion rotation = ((Transform)obj17).rotation;
							bool flag66 = (object)transform == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							float num24 = num15;
							float num25 = (float)num13;
							num23 = num;
							float num26 = num15;
							double num27 = num13;
							flag34 = obj15._0024VfAjcl;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex4 = null;
							num14 = num;
							flag63 = false;
							if (flag66)
							{
								goto IL_636e;
							}
							float num28 = num;
							// not recovered: Unmanaged memory load: [A1DBB8]
							float num29 = num28 * 0f;
							float num30 = (float)num13;
							// not recovered: Unmanaged memory load: [A1DBB8]
							float num31 = num30 * 0f;
							float num32 = num15;
							// not recovered: Unmanaged memory load: [A1DBB8]
							float num33 = num32 * 0f;
							Vector3 position2 = (Vector3)(num + num29);
							double num34 = num13 + (double)num31;
							float num35 = num15 + num33;
							transform.SetPositionAndRotation(position2, (Quaternion)num);
							num20 = num12;
							float num36 = num15;
							double num37 = num12;
							num24 = num15;
							num25 = (float)num13;
							num22 = num;
							num26 = num15;
							num27 = num13;
							num11 = (float)num13;
							quaternion = (Quaternion)num;
							num13 = num34;
							num14 = num;
							num15 = num35;
						}
					}
					goto IL_13ac;
					IL_13ac:
					_0024ubdjVh(obj15, flag30);
					_0024QFEJjM(obj15, flag30, deltaTime);
					NullReferenceException ex7 = (NullReferenceException)(remotePlayer.rig + 524);
					int num38 = remotePlayer.rig + 276;
					NullReferenceException ex8 = (NullReferenceException)(remotePlayer.rig + 280);
					object obj46 = remotePlayer.rig + 284;
					int num39 = remotePlayer.rig + 264;
					NullReferenceException ex9 = (NullReferenceException)(remotePlayer.rig + 268);
					array3 = (Quaternion[])((flag30 ? 1 : 0) ^ 1);
					object obj47 = remotePlayer.rig + 272;
					Quaternion quaternion2 = quaternion3;
					double num40 = num41;
					Quaternion quaternion4 = quaternion5;
					object obj48 = 0;
					object obj49 = 0;
					num21 = (float)num20;
					num23 = num22;
					flag59 = true;
					flag34 = obj15._0024VfAjcl;
					num12 = (double)quaternion;
					num3 = (flag7 ? 1 : 0);
					_0024VHFNzj obj50 = obj15;
					ex = (NullReferenceException)num39;
					size = (flag30 ? 1 : 0);
					num = deltaTime;
					while (true)
					{
						int[] array4 = obj15._0024JYprTs;
						bool flag67 = obj15._0024JYprTs == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						transform = (Transform)(object)array3;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex3 = null;
						text = (string)(object)obj50;
						if (flag67)
						{
							break;
						}
						ex = (NullReferenceException)array4.Length;
						bool flag68 = (nint)obj48 < array4.Length;
						object obj51 = !flag68;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						transform = (Transform)(object)array3;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex3 = null;
						text = (string)(object)obj50;
						if (obj51 != null)
						{
							goto IL_5e73;
						}
						object obj52 = (object)obj15._0024JYprTs + obj48;
						// not recovered: Unmanaged memory load: [v11964 @ X8_v131+20]
						object obj53 = 0 & 0x80000000L;
						bool flag69 = obj53 == null;
						object obj54 = !flag69;
						UnityEngine.Object obj44;
						if (obj54 == null)
						{
							// not recovered: Unmanaged memory load: [3CD52E0]
							object obj55 = 0;
							object obj56 = obj55;
							// not recovered: Unmanaged memory load: [v12805 @ X8_v267+98]
							object obj57 = 0;
							obj17 = (UnityEngine.Object)obj57;
							bool flag70 = obj12 == null;
							object obj58 = !flag70;
							if (obj58 == null)
							{
								obj12 = 1;
							}
							if ((bool)obj17)
							{
								int[] array5 = obj15._0024JYprTs;
								bool flag71 = obj15._0024JYprTs == null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								quaternion3 = quaternion2;
								num41 = num40;
								quaternion5 = quaternion4;
								array = array3;
								obj16 = 0;
								ex2 = (NullReferenceException)(&enumerator2);
								// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
								enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								ex3 = null;
								_Canon = null;
								if (flag71)
								{
									goto IL_5f01;
								}
								ex = (NullReferenceException)array5.Length;
								bool flag72 = (nint)obj48 < array5.Length;
								object obj59 = !flag72;
								enumerator = (List<System.__Canon>.Enumerator)0;
								quaternion3 = quaternion2;
								num41 = num40;
								quaternion5 = quaternion4;
								array = array3;
								obj16 = 0;
								ex2 = (NullReferenceException)(&enumerator2);
								// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
								enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								ex3 = null;
								_Canon = null;
								if (obj59 != null)
								{
									goto IL_5ee5;
								}
								// not recovered: Unmanaged memory load: [3CD52E0]
								object obj60 = 0;
								object obj61 = obj60;
								// not recovered: Unmanaged memory load: [v13835 @ X9_v153+98]
								ex = (NullReferenceException)0;
								bool flag73 = ex == null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								quaternion3 = quaternion2;
								num41 = num40;
								quaternion5 = quaternion4;
								array = array3;
								obj16 = 0;
								ex2 = (NullReferenceException)(&enumerator2);
								// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
								enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								ex3 = null;
								_Canon = null;
								if (flag73)
								{
									goto IL_5ef3;
								}
								object obj62 = (object)obj15._0024JYprTs + obj48;
								NullReferenceException ex10 = ex;
								// not recovered: Unmanaged memory load: [v12817 @ X8_v275+20]
								Gun gun = ((Armory)(object)ex10)._0024EQNKxJ(0);
								obj44 = gun;
								size = 0;
								goto IL_6954;
							}
						}
						obj44 = null;
						goto IL_6954;
						IL_543d:
						quaternion3 = quaternion6;
						num41 = (double)quaternion6;
						quaternion5 = quaternion6;
						float num42;
						a = (Quaternion)num42;
						object obj63 = 0;
						bool flag75;
						bool flag74 = flag75;
						flag16 = false;
						float num43;
						num21 = num43;
						double num44;
						float num36 = (float)num44;
						float num45;
						double num37 = num45;
						float num24 = num46;
						float num25 = 0f;
						num23 = num47;
						double num48;
						float num26 = (float)num48;
						double num49;
						double num27 = num49;
						bool flag18 = flag75;
						double num50;
						num12 = num50;
						double num51;
						num14 = (float)num51;
						float num52;
						num15 = num52;
						int num53;
						size = num53;
						float num54;
						num = num54;
						goto IL_697e;
						IL_6da5:
						Vector3[] array6 = obj15._0024hvSVIR;
						bool flag76 = obj15._0024hvSVIR == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						array = array3;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num4 = unchecked((nint)null);
						size = 0;
						if (flag76)
						{
							goto IL_6126;
						}
						ex = (NullReferenceException)array6.Length;
						bool flag77 = (nint)obj48 < array6.Length;
						object obj64 = !flag77;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						transform = (Transform)(object)array3;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						flag7 = (byte)num3 != 0;
						num4 = unchecked((nint)null);
						size = 0;
						if (obj64 != null)
						{
							goto IL_6144;
						}
						Vector3[] array7 = obj15._0024YwWuQZ;
						bool flag78 = obj15._0024YwWuQZ == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						array = array3;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num4 = unchecked((nint)null);
						ex = (NullReferenceException)(object)obj15._0024YwWuQZ;
						size = 0;
						if (flag78)
						{
							goto IL_6038;
						}
						int version = array7.Length;
						bool flag79 = (nint)obj48 < array7.Length;
						object obj65 = !flag79;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						array = array3;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num4 = unchecked((nint)null);
						ex = (NullReferenceException)(object)obj15._0024YwWuQZ;
						size = 0;
						if (obj65 != null)
						{
							goto IL_6054;
						}
						object obj66 = obj15._0024hvSVIR + flag59;
						ex = (NullReferenceException)(obj15._0024YwWuQZ + flag59);
						object obj67 = (object)ex - obj66;
						// not recovered: Unmanaged memory load: [v13763 @ X9_v127 (System.NullReferenceException)+8]
						float num55 = 0f;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						float num56 = num55 - 0f;
						object obj68 = obj67 * obj69;
						num12 = (double)num56 * num9;
						num = (float)obj66 + (float)obj68;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						float num57 = 0f + (float)num12;
						obj66 = num;
						array = obj15._0024MbtWQh;
						bool flag80 = obj15._0024MbtWQh == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						num11 = (float)num9;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num13 = num57;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num15 = 0f;
						num4 = unchecked((nint)null);
						size = 0;
						if (flag80)
						{
							goto IL_600e;
						}
						bool flag81 = (nint)obj48 < array.Length;
						object obj70 = !flag81;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						num11 = (float)num9;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num13 = num57;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num15 = 0f;
						num4 = unchecked((nint)null);
						size = 0;
						if (obj70 != null)
						{
							goto IL_6070;
						}
						Quaternion[] array8 = obj15._0024nUejkg;
						bool flag82 = obj15._0024nUejkg == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						num11 = (float)num9;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num13 = num57;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num15 = 0f;
						num4 = unchecked((nint)null);
						size = 0;
						if (flag82)
						{
							goto IL_5fd6;
						}
						ex = (NullReferenceException)array8.Length;
						bool flag83 = (nint)obj48 < array8.Length;
						object obj71 = !flag83;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						num11 = (float)num9;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num13 = num57;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num15 = 0f;
						num4 = unchecked((nint)null);
						size = 0;
						if (obj71 != null)
						{
							goto IL_607e;
						}
						object obj72 = (object)obj15._0024nUejkg + obj48;
						object obj73 = (object)obj15._0024MbtWQh + obj49;
						object obj74 = (object)(&b);
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						obj74 = 0;
						// not recovered: Unmanaged memory load: [v3777 @ X29_v103+20]
						int num202 = 0;
						Quaternion quaternion7 = Quaternion.Internal_Slerp(in a, in b, (float)num6);
						bool flag84 = (nint)obj48 < array.Length;
						object obj75 = !flag84;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						num11 = (float)num9;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num13 = 0.0;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num15 = 0f;
						num4 = (nint)(&b);
						size = 0;
						num = (float)num6;
						if (obj75 != null)
						{
							goto IL_601c;
						}
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						int num203 = 0;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						int num204 = 0;
						bool flag85 = (object)obj17 == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						array = array3;
						num11 = (float)num9;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num13 = 0.0;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num15 = 0f;
						num4 = (nint)(&b);
						size = 0;
						num = (float)num6;
						if (flag85)
						{
							goto IL_608c;
						}
						// not recovered: Unmanaged memory load: [3CD7C00]
						obj = 0;
						Vector3 position3 = ((Transform)obj17).position;
						object obj76;
						bool flag86 = obj76 == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						array = array3;
						num11 = (float)num9;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num13 = 0.0;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num15 = 0f;
						num4 = unchecked((nint)null);
						size = 0;
						num = (float)num6;
						if (flag86)
						{
							goto IL_609a;
						}
						Quaternion rotation2 = ((Transform)obj76).rotation;
						Vector3[] array9 = obj15._0024hvSVIR;
						bool flag87 = obj15._0024hvSVIR == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num25 = 0f;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num23 = 0.0;
						num26 = (float)num6;
						array = array3;
						num11 = (float)num9;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num13 = 0.0;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num15 = 0f;
						num4 = unchecked((nint)null);
						size = 0;
						num = (float)num6;
						if (flag87)
						{
							goto IL_60e0;
						}
						ex = (NullReferenceException)array9.Length;
						bool flag88 = (nint)obj48 < array9.Length;
						object obj77 = !flag88;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num25 = 0f;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num23 = 0.0;
						num26 = (float)num6;
						array = array3;
						num11 = (float)num9;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num13 = 0.0;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num15 = 0f;
						num4 = unchecked((nint)null);
						size = 0;
						num = (float)num6;
						if (obj77 != null)
						{
							goto IL_6118;
						}
						object obj78 = obj15._0024hvSVIR + flag59;
						// not recovered: Unmanaged memory load: [v14039 @ X8_v187+4]
						num36 = 0f;
						// not recovered: Unmanaged memory load: [v14039 @ X8_v187+8]
						num37 = 0.0;
						Vector3 vector = (Quaternion)num6 * (Vector3)obj78;
						Quaternion rotation3 = ((Transform)obj76).rotation;
						Quaternion[] array10 = obj15._0024MbtWQh;
						bool flag89 = obj15._0024MbtWQh == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num24 = 0f;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num25 = 0f;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num23 = 0.0;
						num26 = (float)num6;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num27 = 0.0;
						array = array3;
						num11 = (float)obj78;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num13 = 0.0;
						num14 = (float)num6;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num15 = 0f;
						num4 = unchecked((nint)null);
						size = 0;
						num = (float)num6;
						if (flag89)
						{
							goto IL_6062;
						}
						ex = (NullReferenceException)array10.Length;
						bool flag90 = (nint)obj48 < array10.Length;
						object obj79 = !flag90;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num24 = 0f;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num25 = 0f;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num23 = 0.0;
						num26 = (float)num6;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num27 = 0.0;
						array = array3;
						num11 = (float)obj78;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num13 = 0.0;
						num14 = (float)num6;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num15 = 0f;
						num4 = unchecked((nint)null);
						size = 0;
						num = (float)num6;
						if (obj79 != null)
						{
							goto IL_60a8;
						}
						object obj80 = (object)obj15._0024MbtWQh + obj48;
						Transform transform4 = ((Component)obj44).transform;
						bool flag91 = (object)transform4 == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num37 = 0.0;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num24 = 0f;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num25 = 0f;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num23 = 0.0;
						num26 = (float)num6;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num27 = 0.0;
						array = array3;
						num11 = (float)obj78;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num13 = 0.0;
						num14 = (float)num6;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num15 = 0f;
						num4 = unchecked((nint)null);
						size = 0;
						// not recovered: Unmanaged memory load: [v10605 @ X8_v189+20]
						num = 0f;
						if (flag91)
						{
							goto IL_610a;
						}
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						// not recovered: Unmanaged memory load: [v10605 @ X8_v189+20]
						float num58 = 0f * (float)obj81;
						// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
						// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
						// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
						// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						float num59 = 0f;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						float num60 = num59 * 0f;
						// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
						// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
						float num61 = (float)obj78 + num60;
						float num62 = num58 - num60;
						// not recovered: Not implemented instruction: "Instruction ZIP2 not yet implemented."
						// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
						float num63 = num61;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						float num64 = num63 + 0f;
						// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
						float num65 = num62;
						// not recovered: Unmanaged memory load: [v10605 @ X8_v189+20]
						float num66 = num65 * 0f;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						double num67 = 0.0;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						double num68 = num67 + 0.0;
						num43 = num64 - num66;
						Vector3 vector2 = (Vector3)(num6 + num6);
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						float num69 = 0f;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						float num70 = num69 + 0f;
						transform4.SetPositionAndRotation(vector2, quaternion4);
						Camera main = Camera.main;
						double num78;
						if ((bool)main)
						{
							bool flag92 = (object)main == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							quaternion3 = quaternion2;
							num41 = num40;
							quaternion5 = quaternion4;
							// not recovered: Unmanaged memory load: [v10605 @ X8_v189+20]
							num21 = 0f;
							num36 = num43;
							num37 = num40;
							// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
							num24 = 0f;
							// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
							num25 = 0f;
							// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
							num23 = 0.0;
							num26 = (float)num6;
							// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
							num27 = 0.0;
							transform = (Transform)(object)array3;
							num11 = num71;
							num12 = (double)quaternion4;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex4 = null;
							num72 = (float)num68;
							num14 = (float)num6;
							num15 = num70;
							flag7 = (byte)num3 != 0;
							num4 = unchecked((nint)null);
							ex6 = (NullReferenceException)array10.Length;
							size = 0;
							num = (float)vector2;
							if (flag92)
							{
								goto IL_6248;
							}
							Transform transform5 = main.transform;
							bool flag93 = (object)transform5 == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							quaternion3 = quaternion2;
							num41 = num40;
							quaternion5 = quaternion4;
							// not recovered: Unmanaged memory load: [v10605 @ X8_v189+20]
							num21 = 0f;
							num36 = num43;
							num37 = num40;
							// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
							num24 = 0f;
							// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
							num25 = 0f;
							// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
							num23 = 0.0;
							num26 = (float)num6;
							// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
							num27 = 0.0;
							transform = (Transform)(object)array3;
							num11 = num71;
							num12 = (double)quaternion4;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex4 = null;
							num13 = num68;
							num14 = (float)num6;
							num15 = num70;
							flag7 = (byte)num3 != 0;
							num4 = unchecked((nint)null);
							ex6 = (NullReferenceException)array10.Length;
							size = 0;
							num = (float)vector2;
							if (flag93)
							{
								goto IL_6232;
							}
							Vector3 position4 = transform5.position;
							object obj82 = vector2 - vector2;
							double num73 = num68 - num68;
							num15 = num70 - num70;
							object obj83 = obj82 * obj82;
							double num74 = num73 * num73;
							double num75 = (double)obj83 + num74;
							float num76 = num15 * num15;
							num = num76 + (float)num75;
							float num77 = num - 1.1346903E+09f;
							bool flag94 = num77 < 0f;
							num78 = num70;
							num13 = 1134690304.0;
							num4 = unchecked((nint)null);
							flag75 = flag94;
						}
						else
						{
							num78 = (double)quaternion4;
							num13 = num68;
							num15 = num70;
							num4 = unchecked((nint)null);
							num = (float)vector2;
							flag75 = true;
						}
						int[] array11 = obj15._0024BQyNnk;
						bool flag95 = obj15._0024BQyNnk == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						// not recovered: Unmanaged memory load: [v10605 @ X8_v189+20]
						num21 = 0f;
						num36 = num43;
						num37 = num40;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num24 = 0f;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num25 = 0f;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num23 = 0.0;
						num26 = (float)num6;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num27 = 0.0;
						array = array3;
						num11 = num71;
						num12 = num78;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num14 = (float)num6;
						size = 0;
						if (flag95)
						{
							goto IL_602a;
						}
						ex = (NullReferenceException)array11.Length;
						bool flag96 = (nint)obj48 < array11.Length;
						object obj84 = !flag96;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						// not recovered: Unmanaged memory load: [v10605 @ X8_v189+20]
						num21 = 0f;
						num36 = num43;
						num37 = num40;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num24 = 0f;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num25 = 0f;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num23 = 0.0;
						num26 = (float)num6;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num27 = 0.0;
						array = array3;
						num11 = num71;
						num12 = num78;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num14 = (float)num6;
						size = 0;
						if (obj84 != null)
						{
							goto IL_60ee;
						}
						ex = (NullReferenceException)(object)obj15._0024faTWOc;
						bool flag97 = obj15._0024faTWOc == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						// not recovered: Unmanaged memory load: [v10605 @ X8_v189+20]
						num21 = 0f;
						num36 = num43;
						num37 = num40;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num24 = 0f;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num25 = 0f;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num23 = 0.0;
						num26 = (float)num6;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num27 = 0.0;
						array = array3;
						num11 = num71;
						num12 = num78;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num14 = (float)num6;
						size = 0;
						if (flag97)
						{
							goto IL_5fe4;
						}
						version = (int)((Exception)ex)._message;
						object obj85 = obj48;
						string message = ((Exception)ex)._message;
						bool flag98 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj85) < System.Runtime.CompilerServices.Unsafe.As<string, UIntPtr>(ref message);
						object obj86 = !flag98;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						// not recovered: Unmanaged memory load: [v10605 @ X8_v189+20]
						num21 = 0f;
						num36 = num43;
						num37 = num40;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num24 = 0f;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num25 = 0f;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num23 = 0.0;
						num26 = (float)num6;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num27 = 0.0;
						array = array3;
						num11 = num71;
						num12 = num78;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num14 = (float)num6;
						size = 0;
						if (obj86 != null)
						{
							goto IL_60b6;
						}
						version = (int)obj15._0024IxlCfN;
						bool flag99 = obj15._0024IxlCfN == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						// not recovered: Unmanaged memory load: [v10605 @ X8_v189+20]
						num21 = 0f;
						num36 = num43;
						num37 = num40;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num24 = 0f;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num25 = 0f;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num23 = 0.0;
						num26 = (float)num6;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num27 = 0.0;
						array = array3;
						num11 = num71;
						num12 = num78;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num14 = (float)num6;
						size = 0;
						if (flag99)
						{
							goto IL_60c4;
						}
						// not recovered: Unmanaged memory load: [v4317 @ X10_v96 (System.Int32)+18]
						flag18 = false;
						object obj87 = obj48;
						// not recovered: Unmanaged memory load: [v4317 @ X10_v96 (System.Int32)+18]
						bool flag100 = (nint)obj87 < 0;
						object obj88 = !flag100;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						// not recovered: Unmanaged memory load: [v10605 @ X8_v189+20]
						num21 = 0f;
						num36 = num43;
						num37 = num40;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num24 = 0f;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num25 = 0f;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num23 = 0.0;
						num26 = (float)num6;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num27 = 0.0;
						array = array3;
						num11 = num71;
						num12 = num78;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num14 = (float)num6;
						size = 0;
						if (obj88 != null)
						{
							goto IL_5ff2;
						}
						float[] array12 = obj15._0024lPYSGQ;
						bool flag101 = obj15._0024lPYSGQ == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						// not recovered: Unmanaged memory load: [v10605 @ X8_v189+20]
						num21 = 0f;
						num36 = num43;
						num37 = num40;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num24 = 0f;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num25 = 0f;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num23 = 0.0;
						num26 = (float)num6;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num27 = 0.0;
						array = array3;
						flag18 = (byte)(int)obj15._0024lPYSGQ != 0;
						num11 = num71;
						num12 = num78;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num14 = (float)num6;
						size = 0;
						if (flag101)
						{
							goto IL_60d2;
						}
						bool flag102 = (nint)obj48 < array12.Length;
						object obj89 = !flag102;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						// not recovered: Unmanaged memory load: [v10605 @ X8_v189+20]
						num21 = 0f;
						num36 = num43;
						num37 = num40;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num24 = 0f;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num25 = 0f;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num23 = 0.0;
						num26 = (float)num6;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num27 = 0.0;
						array = array3;
						flag18 = (byte)(int)obj15._0024lPYSGQ != 0;
						num11 = num71;
						num12 = num78;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num14 = (float)num6;
						size = 0;
						if (obj89 != null)
						{
							goto IL_6046;
						}
						object obj90 = (object)obj15._0024BQyNnk + obj48;
						ex6 = (NullReferenceException)(object)((object)obj15._0024faTWOc + obj48);
						object obj91 = (object)obj15._0024IxlCfN + obj48;
						flag18 = (byte)(int)((object)obj15._0024lPYSGQ + obj48) != 0;
						// not recovered: Unmanaged memory load: [v14101 @ X8_v192+20]
						obj17 = (UnityEngine.Object)0;
						num = (float)((Exception)ex6)._data;
						// not recovered: Unmanaged memory load: [v14103 @ X10_v100+20]
						num72 = 0f;
						// not recovered: Unmanaged memory load: [v14101 @ X8_v192+20]
						object obj92 = (nint)0 >> 5;
						bool flag103 = (byte)(obj92 & 1) != 0;
						// not recovered: Unmanaged memory load: [v14101 @ X8_v192+20]
						object obj93 = (nint)0 >> 1;
						flag7 = (byte)(obj93 & 1) != 0;
						// not recovered: Unmanaged memory load: [v14101 @ X8_v192+20]
						object obj94 = (nint)0 >> 2;
						flag16 = (byte)(obj94 & 1) != 0;
						// not recovered: Unmanaged memory load: [v14101 @ X8_v192+20]
						object obj95 = (nint)0 >> 7;
						bool _4 = (byte)(obj95 & 1) != 0;
						// not recovered: Unmanaged memory load: [v14101 @ X8_v192+20]
						bool flag104 = (byte)((nuint)0u & (nuint)1u) != 0;
						UnityEngine.Object obj96 = obj44;
						IDictionary data = ((Exception)ex6)._data;
						// not recovered: Unmanaged memory load: [v14103 @ X10_v100+20]
						nint num79 = 0;
						bool _5 = flag104;
						bool _6 = flag103;
						bool _7 = flag7;
						bool _8 = flag16;
						// not recovered: Unmanaged memory load: [v10853 @ X11_v39 (System.Boolean)+20]
						((Gun)obj96)._0024rqbabE((float)data, (float)num79, _5, _6, _7, _8, 0f, flag75, _4);
						bool flag105 = obj13 == null;
						object obj97 = !flag105;
						if (obj97 == null)
						{
							obj13 = 1;
						}
						// not recovered: Unmanaged memory load: [3CD54E0]
						object obj98 = 0;
						object obj99 = obj98;
						// not recovered: Unmanaged memory load: [v14145 @ X0_v293+98]
						object obj100 = 0;
						object obj103;
						if (!(UnityEngine.Object)obj100)
						{
							// not recovered: Unmanaged memory load: [3CD4870]
							object obj101 = 0;
							object obj102 = obj101;
							// not recovered: Unmanaged memory load: [v14161 @ X8_v228+98]
							obj103 = 0;
							// not recovered: Unmanaged memory load: [v14161 @ X8_v228+98]
							ex = (NullReferenceException)((nint)0 + (nint)4);
							// not recovered: Unmanaged memory load: [v14161 @ X8_v228+98]
							version = (int)((nint)0 + (nint)8);
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD54E0]
							object obj104 = 0;
							object obj105 = obj104;
							// not recovered: Unmanaged memory load: [v11824 @ X0_v337+98]
							object obj106 = 0;
							version = (int)obj106;
							bool flag106 = obj106 == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							quaternion3 = quaternion2;
							num41 = num40;
							quaternion5 = quaternion4;
							obj63 = 0;
							flag74 = flag75;
							// not recovered: Unmanaged memory load: [v10605 @ X8_v189+20]
							num21 = 0f;
							num36 = num43;
							num37 = num40;
							// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
							num24 = 0f;
							// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
							num25 = 0f;
							// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
							num23 = 0.0;
							num26 = (float)num6;
							// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
							num27 = 0.0;
							transform = (Transform)(object)array3;
							num11 = num71;
							num12 = num78;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex4 = null;
							num14 = (float)num6;
							// not recovered: Unmanaged memory load: [v10853 @ X11_v39 (System.Boolean)+20]
							num15 = 0f;
							num4 = unchecked((nint)null);
							size = (flag103 ? 1 : 0);
							if (flag106)
							{
								goto IL_6256;
							}
							obj103 = obj106 + 60;
							ex = (NullReferenceException)(obj106 + 64);
							version += 68;
						}
						num = (float)obj103;
						num14 = ((int*)version)->m_value;
						object obj107;
						if (obj48 != null)
						{
							bool flag107 = (object)remotePlayer.rig == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							quaternion3 = quaternion2;
							num41 = num40;
							quaternion5 = quaternion4;
							obj63 = 0;
							flag74 = flag75;
							// not recovered: Unmanaged memory load: [v10605 @ X8_v189+20]
							num21 = 0f;
							num36 = num43;
							num37 = num40;
							// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
							num24 = 0f;
							// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
							num25 = 0f;
							// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
							num23 = 0.0;
							num26 = (float)num6;
							// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
							num27 = 0.0;
							transform = (Transform)(object)array3;
							num11 = num71;
							num12 = num78;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex4 = null;
							num13 = (double)ex;
							// not recovered: Unmanaged memory load: [v10853 @ X11_v39 (System.Boolean)+20]
							num15 = 0f;
							num4 = unchecked((nint)null);
							size = (flag103 ? 1 : 0);
							if (flag107)
							{
								goto IL_617e;
							}
							int value = ((int*)version)->m_value;
							version = num38;
							ex = ex8;
							obj107 = obj46;
						}
						else
						{
							bool flag108 = (object)remotePlayer.rig == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							quaternion3 = quaternion2;
							num41 = num40;
							quaternion5 = quaternion4;
							obj63 = 0;
							flag74 = flag75;
							// not recovered: Unmanaged memory load: [v10605 @ X8_v189+20]
							num21 = 0f;
							num36 = num43;
							num37 = num40;
							// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
							num24 = 0f;
							// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
							num25 = 0f;
							// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
							num23 = 0.0;
							num26 = (float)num6;
							// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
							num27 = 0.0;
							transform = (Transform)(object)array3;
							num11 = num71;
							num12 = num78;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex4 = null;
							num72 = (float)ex;
							// not recovered: Unmanaged memory load: [v10853 @ X11_v39 (System.Boolean)+20]
							num15 = 0f;
							obj33 = null;
							ex6 = ex;
							size = (flag103 ? 1 : 0);
							if (flag108)
							{
								goto IL_6288;
							}
							int value2 = ((int*)version)->m_value;
							version = num39;
							ex = ex9;
							obj107 = obj47;
						}
						bool flag109 = !flag75;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						obj63 = 0;
						flag74 = flag75;
						// not recovered: Unmanaged memory load: [v10605 @ X8_v189+20]
						num21 = 0f;
						num36 = num43;
						num37 = num40;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num24 = 0f;
						// not recovered: Unmanaged memory load: [v3525 @ X8_v180+8]
						num25 = 0f;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num23 = 0.0;
						num26 = (float)num6;
						// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
						num27 = 0.0;
						flag18 = flag75;
						num11 = num71;
						num12 = num78;
						num13 = (double)ex;
						// not recovered: Unmanaged memory load: [v14085 @ X8_v190 (System.Boolean)+20]
						num15 = 0f;
						num3 = (flag7 ? 1 : 0);
						obj50 = null;
						size = (flag103 ? 1 : 0);
						Vector3 vector4;
						float num165;
						bool flag117;
						if (!flag109)
						{
							Quaternion rotation4 = ((Transform)obj76).rotation;
							// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
							object obj108 = obj107;
							// not recovered: Unmanaged memory load: [A1DFD0]
							object obj109 = obj108 * 0;
							double num80 = ((int*)version)->m_value;
							// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
							double num81 = num80 * 0.0;
							Quaternion quaternion8 = Quaternion.Internal_FromEulerRad(in euler);
							float num82 = num;
							// not recovered: Unmanaged memory load: [v14028 @ X8_v183+20]
							num42 = num82 * 0f;
							Quaternion quaternion9 = Quaternion.Internal_FromEulerRad(in euler2);
							bool _9 = obj48 == null;
							((Gun)obj44)._0024dAnqVD(_9, out _2, out _);
							object obj110 = (object)(&b);
							// not recovered: Unmanaged memory load: [v14085 @ X8_v190 (System.Boolean)+20]
							float num83 = 0f * (float)num78;
							// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
							double num84 = num78 * (double)obj111;
							float num85 = (float)ex * (float)obj109;
							// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
							double num86 = (double)ex * num78;
							float num87 = (float)ex * (float)obj112;
							double num88 = num84 - num86;
							double num89 = num78;
							// not recovered: Unmanaged memory load: [v14085 @ X8_v190 (System.Boolean)+20]
							double num90 = num89 * 0.0;
							double num91 = num88 - (double)num85;
							double num92 = num78 * num81;
							double num93 = (double)ex * num78;
							object obj113 = (object)ex * obj109;
							double num94 = num90 + (double)num83;
							float num95 = (float)ex * (float)num81;
							float num96 = (float)ex;
							// not recovered: Unmanaged memory load: [v14085 @ X8_v190 (System.Boolean)+20]
							float num97 = num96 * 0f;
							double num98 = num92 + num93;
							num51 = (double)obj113 + num94;
							double num99 = num91 - (double)num87;
							// not recovered: Unmanaged memory load: [v14085 @ X8_v190 (System.Boolean)+20]
							float num100 = 0f * (float)obj109;
							float num101 = num97 + (float)num98;
							double num102 = num51 - (double)num95;
							// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
							// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
							float num103 = num101 - num100;
							// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
							// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
							// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
							// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
							// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
							// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
							double num104 = num102 * (double)num95;
							// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
							double num105 = num99 * (double)num103;
							// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
							double num106 = num51;
							// not recovered: Unmanaged memory load: [v14085 @ X8_v190 (System.Boolean)+20]
							double num107 = num106 * 0.0;
							double num108 = num104 + num105;
							// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
							// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
							num48 = num108 + num107;
							// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
							// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
							double num109 = num51 * num99;
							num49 = num48 - num109;
							Quaternion quaternion10 = Quaternion.Internal_Inverse(in *(Quaternion*)(&euler2));
							Vector3 vector3 = quaternion4 * _;
							bool flag110 = obj14 == null;
							object obj114 = !flag110;
							if (obj114 == null)
							{
								obj14 = 1;
							}
							bool _10 = obj48 == null;
							double num110 = num40 * (double)num46;
							object obj115 = quaternion4 * _2;
							double num111 = num40 * (double)_2;
							float num112 = (float)quaternion4 * num46;
							double num113 = num40 * num47;
							float num114 = num71 * num46;
							double num115 = num40 * 0.0;
							float num116 = num43 * num46;
							double num117 = num110 - (double)obj115;
							float num118 = num71 * (float)num47;
							double num119 = num111 + (double)num112;
							float num120 = num71 * 0f;
							float num121 = (float)num113 + num114;
							float num122 = num43 * (float)_2;
							float num123 = (float)num115 + num116;
							double num124 = (double)quaternion4 * num47;
							float num125 = (float)num117 - num118;
							float num126 = num120 + (float)num119;
							float num127 = num43 * 0f;
							float num128 = num43 * (float)num47;
							float num129 = (float)quaternion4 * 0f;
							float num130 = num122 + num121;
							float num131 = num71 * (float)_2;
							float num132 = (float)num124 + num123;
							float num133 = num125 - num127;
							float num134 = num126 - num128;
							float num135 = num130 - num129;
							float num136 = num132 - num131;
							float num137 = num133 * (float)num49;
							float num138 = num134 * (float)num99;
							float num139 = num133 * (float)num48;
							float num140 = num135 * (float)num99;
							float num141 = num133 * (float)num51;
							float num142 = num136 * (float)num99;
							float num143 = num133 * (float)num99;
							float num144 = num134 * (float)num49;
							float num145 = num137 + num138;
							float num146 = num135 * (float)num51;
							float num147 = num136 * (float)num48;
							float num148 = num139 + num140;
							float num149 = num136 * (float)num49;
							float num150 = num136 * (float)num51;
							float num151 = num141 + num142;
							float num152 = num134 * (float)num48;
							float num153 = num134 * (float)num51;
							float num154 = num143 - num144;
							float num155 = num135 * (float)num48;
							float num156 = num135 * (float)num49;
							float num157 = num146 + num145;
							float num158 = num149 + num148;
							float num159 = num152 + num151;
							float num160 = num154 - num155;
							Quaternion quaternion11 = (Quaternion)(num157 - num147);
							num72 = num158 - num153;
							num15 = num159 - num156;
							vector4 = vector2 + quaternion4;
							num12 = (double)num160 - (double)num150;
							num44 = num68 + (double)num71;
							num45 = num70 + num43;
							_0024eiBDmM(remotePlayer.rig, _10, quaternion11, vector4);
							bool flag111 = main;
							bool flag112 = !flag111;
							num4 = unchecked((nint)null);
							num = (float)quaternion11;
							if (!flag112)
							{
								bool flag113 = (object)main == null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								quaternion3 = quaternion6;
								num41 = (double)quaternion6;
								quaternion5 = quaternion6;
								a = (Quaternion)num42;
								obj63 = 0;
								flag74 = flag75;
								flag16 = false;
								num21 = num43;
								num36 = (float)num44;
								num37 = num45;
								num24 = num46;
								num25 = 0f;
								num23 = num47;
								num26 = (float)num48;
								num27 = num49;
								transform = (Transform)(object)array3;
								flag18 = flag75;
								num11 = (float)vector4;
								obj16 = 0;
								ex2 = (NullReferenceException)(&enumerator2);
								// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
								enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								ex4 = null;
								num13 = num72;
								num14 = (float)num51;
								flag7 = (byte)(&_) != 0;
								obj33 = null;
								size = (int)(&_2);
								num = (float)quaternion11;
								if (flag113)
								{
									goto IL_630a;
								}
								Transform transform6 = main.transform;
								bool flag114 = (object)transform6 == null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								quaternion3 = quaternion6;
								num41 = (double)quaternion6;
								quaternion5 = quaternion6;
								a = (Quaternion)num42;
								obj63 = 0;
								flag74 = flag75;
								flag16 = false;
								num21 = num43;
								num36 = (float)num44;
								num37 = num45;
								num24 = num46;
								num25 = 0f;
								num23 = num47;
								num26 = (float)num48;
								num27 = num49;
								transform = (Transform)(object)array3;
								flag18 = flag75;
								num11 = (float)vector4;
								obj16 = 0;
								ex2 = (NullReferenceException)(&enumerator2);
								// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
								enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								ex4 = null;
								num13 = num72;
								num14 = (float)num51;
								flag7 = (byte)(&_) != 0;
								obj33 = null;
								size = (int)(&_2);
								num = (float)quaternion11;
								if (flag114)
								{
									goto IL_62fc;
								}
								Vector3 position5 = transform6.position;
								object obj116 = quaternion11 - vector2;
								float num161 = num72 - (float)num68;
								num15 -= num70;
								object obj117 = obj116 * obj116;
								float num162 = num161 * num161;
								float num163 = (float)obj117 + num162;
								float num164 = num15 * num15;
								num = num164 + num163;
								bool flag115 = num < 1.1179131E+09f;
								num12 = num70;
								num72 = 1.1179131E+09f;
								num4 = unchecked((nint)null);
								if (!flag115)
								{
									object obj118 = obj17 & 8;
									bool flag116 = obj118 == null;
									transform = (Transform)1;
									num12 = num70;
									num165 = 1.1179131E+09f;
									flag7 = (byte)(&_) != 0;
									obj33 = null;
									ex6 = ex;
									size = (int)(&_2);
									num50 = num70;
									num13 = 1117913088.0;
									num52 = num15;
									num3 = (int)(&_);
									flag117 = false;
									num53 = (int)(&_2);
									num54 = num;
									if (!flag116)
									{
										goto IL_4c9c;
									}
									goto IL_53f7;
								}
							}
							float[] array13 = obj15._0024lPYSGQ;
							bool flag118 = obj15._0024lPYSGQ == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							quaternion3 = quaternion6;
							num41 = (double)quaternion6;
							quaternion5 = quaternion6;
							a = (Quaternion)num42;
							obj63 = 0;
							flag74 = flag75;
							flag16 = false;
							num21 = num43;
							num36 = (float)num44;
							num37 = num45;
							num24 = num46;
							num25 = 0f;
							num23 = num47;
							num26 = (float)num48;
							num27 = num49;
							transform = (Transform)(object)array3;
							flag18 = flag75;
							num11 = (float)vector4;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex4 = null;
							num14 = (float)num51;
							flag7 = (byte)(&_) != 0;
							ex6 = ex;
							size = (int)(&_2);
							if (flag118)
							{
								goto IL_6264;
							}
							ex6 = (NullReferenceException)array13.Length;
							bool flag119 = (nint)obj48 < array13.Length;
							object obj119 = !flag119;
							enumerator = (List<System.__Canon>.Enumerator)0;
							quaternion3 = quaternion6;
							num41 = (double)quaternion6;
							quaternion5 = quaternion6;
							a = (Quaternion)num42;
							obj63 = 0;
							flag74 = flag75;
							flag16 = false;
							num21 = num43;
							num36 = (float)num44;
							num37 = num45;
							num24 = num46;
							num25 = 0f;
							num23 = num47;
							num26 = (float)num48;
							num27 = num49;
							transform = (Transform)(object)array3;
							flag18 = flag75;
							num11 = (float)vector4;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex4 = null;
							num14 = (float)num51;
							flag7 = (byte)(&_) != 0;
							size = (int)(&_2);
							if (obj119 == null)
							{
								object obj120 = (object)obj15._0024lPYSGQ + obj48;
								bool flag120 = obj48 == null;
								// not recovered: Unmanaged memory load: [v14412 @ X8_v215+20]
								num = 0f;
								GorillaBodyRig rig2 = remotePlayer.rig;
								bool _11 = flag120;
								UnityEngine.Object _12 = obj44;
								// not recovered: Unmanaged memory load: [v14412 @ X8_v215+20]
								rig2._0024mZczfg(_11, (Gun)_12, 0f, 1f);
								object obj121 = obj17 & 8;
								bool flag121 = obj121 == null;
								object obj122 = !flag121;
								transform = null;
								num165 = 1f;
								flag7 = false;
								obj33 = (_0024VHFNzj)flag120;
								size = (int)obj44;
								num50 = num12;
								num13 = 1.0;
								num52 = num15;
								num3 = 0;
								flag117 = flag120;
								ex = (NullReferenceException)array13.Length;
								num53 = (int)obj44;
								// not recovered: Unmanaged memory load: [v14412 @ X8_v215+20]
								num54 = 0f;
								if (obj122 != null)
								{
									goto IL_4c9c;
								}
								goto IL_53f7;
							}
							goto IL_6272;
						}
						goto IL_697e;
						IL_4c9c:
						Vector3[] array14 = obj15._0024HsyfQr;
						bool flag122 = obj15._0024HsyfQr == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion6;
						num41 = (double)quaternion6;
						quaternion5 = quaternion6;
						a = (Quaternion)num42;
						obj63 = 0;
						flag74 = flag75;
						flag16 = false;
						num21 = num43;
						num36 = (float)num44;
						num37 = num45;
						num24 = num46;
						num25 = 0f;
						num23 = num47;
						num26 = (float)num48;
						num27 = num49;
						flag18 = flag75;
						num11 = (float)vector4;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num13 = num165;
						num14 = (float)num51;
						ex = ex6;
						if (flag122)
						{
							goto IL_6318;
						}
						ex = (NullReferenceException)array14.Length;
						bool flag123 = (nint)obj48 < array14.Length;
						object obj123 = !flag123;
						enumerator = (List<System.__Canon>.Enumerator)0;
						quaternion3 = quaternion6;
						num41 = (double)quaternion6;
						quaternion5 = quaternion6;
						a = (Quaternion)num42;
						obj63 = 0;
						flag74 = flag75;
						flag16 = false;
						num21 = num43;
						num36 = (float)num44;
						num37 = num45;
						num24 = num46;
						num25 = 0f;
						num23 = num47;
						num26 = (float)num48;
						num27 = num49;
						flag18 = flag75;
						num11 = (float)vector4;
						obj16 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						ex4 = null;
						num13 = num165;
						num14 = (float)num51;
						if (obj123 != null)
						{
							goto IL_6326;
						}
						object obj124 = obj15._0024HsyfQr + flag59;
						// not recovered: Unmanaged memory load: [v13793 @ X8_v218+4]
						num44 = 0.0;
						// not recovered: Unmanaged memory load: [v13793 @ X8_v218+8]
						num45 = 0f;
						Vector3 vector5 = quaternion4 * (Vector3)obj124;
						bool flag124 = obj48 == null;
						bool flag125 = !flag124;
						Vector3 vector6 = vector2 + quaternion4;
						num13 = num68 + (double)num71;
						num52 = num70 + num43;
						_0024OETNvE(remotePlayer.rig, flag125, vector6);
						object obj125 = transform & 1;
						bool flag126 = obj125 == null;
						object obj126 = !flag126;
						num11 = (float)obj124;
						num50 = num70;
						num3 = (flag7 ? 1 : 0);
						obj50 = (_0024VHFNzj)flag125;
						num53 = size;
						num54 = (float)vector6;
						if (obj126 != null)
						{
							goto IL_543d;
						}
						bool flag127 = obj48 == null;
						bool flag128 = !flag127;
						remotePlayer.rig._0024mZczfg(flag128, (Gun)obj44, 0f, 1f);
						quaternion3 = quaternion6;
						num41 = (double)quaternion6;
						quaternion5 = quaternion6;
						a = (Quaternion)num42;
						obj63 = 0;
						flag74 = flag75;
						flag16 = false;
						num21 = num43;
						// not recovered: Unmanaged memory load: [v13793 @ X8_v218+4]
						num36 = 0f;
						// not recovered: Unmanaged memory load: [v13793 @ X8_v218+8]
						num37 = 0.0;
						num24 = num46;
						num25 = 0f;
						num23 = num47;
						num26 = (float)num48;
						num27 = num49;
						flag18 = flag75;
						num11 = (float)obj124;
						num12 = num70;
						num13 = 1.0;
						num14 = (float)num51;
						num15 = num52;
						num3 = 0;
						obj50 = (_0024VHFNzj)flag128;
						size = (int)obj44;
						num = 0f;
						goto IL_697e;
						IL_697e:
						obj48++;
						flag59 = (byte)((flag59 ? 1u : 0u) + 12u) != 0;
						obj49 += 16;
						bool flag129 = (nint)obj48 != 2;
						quaternion2 = quaternion3;
						num40 = num41;
						quaternion4 = quaternion5;
						if (flag129)
						{
							continue;
						}
						goto IL_1e66;
						IL_6954:
						if ((bool)obj44)
						{
							bool flag130 = (object)obj44 == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							quaternion3 = quaternion2;
							num41 = num40;
							quaternion5 = quaternion4;
							array = array3;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex3 = null;
							_Canon = null;
							if (flag130)
							{
								goto IL_5ec9;
							}
							// not recovered: Unmanaged memory load: [v10850 @ X28_v40 (UnityEngine.Object)+208]
							nint num166 = 0;
							// not recovered: Unmanaged memory load: [v1000 @ X8_v110+FF]
							bool flag131 = (string)num166 != (string)0;
							bool flag132 = !flag131;
							size = 0;
							if (flag132)
							{
								int[] array15 = obj15._0024BQyNnk;
								bool flag133 = obj15._0024BQyNnk == null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								quaternion3 = quaternion2;
								num41 = num40;
								quaternion5 = quaternion4;
								array = array3;
								obj16 = 0;
								ex2 = (NullReferenceException)(&enumerator2);
								// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
								enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								ex3 = null;
								// not recovered: Unmanaged memory load: [v1000 @ X8_v110+FF]
								_Canon = (System.__Canon)0;
								size = 0;
								if (flag133)
								{
									goto IL_5f0f;
								}
								ex = (NullReferenceException)array15.Length;
								bool flag134 = (nint)obj48 < array15.Length;
								object obj127 = !flag134;
								enumerator = (List<System.__Canon>.Enumerator)0;
								quaternion3 = quaternion2;
								num41 = num40;
								quaternion5 = quaternion4;
								array = array3;
								obj16 = 0;
								ex2 = (NullReferenceException)(&enumerator2);
								// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
								enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								ex3 = null;
								// not recovered: Unmanaged memory load: [v1000 @ X8_v110+FF]
								_Canon = (System.__Canon)0;
								size = 0;
								if (obj127 != null)
								{
									goto IL_5f1d;
								}
								object obj128 = (object)obj15._0024BQyNnk + obj48;
								// not recovered: Unmanaged memory load: [v13843 @ X8_v167+20]
								object obj129 = (nint)0 >> 4;
								object obj130 = obj129 & 1;
								bool flag135 = (byte)(obj130 | (object)array3) != 0;
								((Gun)obj44)._0024lMBnxl(flag135);
								bool flag136 = !flag30;
								quaternion3 = quaternion2;
								num41 = num40;
								quaternion5 = quaternion4;
								obj50 = (_0024VHFNzj)flag135;
								size = 0;
								if (!flag136)
								{
									bool flag137 = remotePlayer.rig;
									bool flag138 = !flag137;
									quaternion3 = quaternion2;
									num41 = num40;
									quaternion5 = quaternion4;
									obj50 = null;
									size = 0;
									if (!flag138)
									{
										if (obj48 != null)
										{
											bool flag139 = (object)obj15._0024lOwLGO == null;
											enumerator = (List<System.__Canon>.Enumerator)0;
											quaternion3 = quaternion2;
											num41 = num40;
											quaternion5 = quaternion4;
											array = array3;
											obj16 = 0;
											ex2 = (NullReferenceException)(&enumerator2);
											// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
											enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
											ex4 = null;
											num4 = unchecked((nint)null);
											size = 0;
											if (flag139)
											{
												goto IL_5f74;
											}
											ex = (NullReferenceException)(obj15._0024lOwLGO + 72);
											obj76 = obj15._0024lOwLGO + 88;
										}
										else
										{
											bool flag140 = (object)obj15._0024lOwLGO == null;
											enumerator = (List<System.__Canon>.Enumerator)0;
											quaternion3 = quaternion2;
											num41 = num40;
											quaternion5 = quaternion4;
											array = array3;
											obj16 = 0;
											ex2 = (NullReferenceException)(&enumerator2);
											// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
											enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
											ex4 = null;
											num4 = unchecked((nint)null);
											size = 0;
											if (flag140)
											{
												goto IL_5f90;
											}
											ex = (NullReferenceException)(obj15._0024lOwLGO + 64);
											obj76 = obj15._0024lOwLGO + 80;
										}
										obj17 = (UnityEngine.Object)(object)ex;
										bool flag141 = (UnityEngine.Object)(object)ex;
										bool flag142 = !flag141;
										quaternion3 = quaternion2;
										num41 = num40;
										quaternion5 = quaternion4;
										obj50 = null;
										size = 0;
										if (!flag142)
										{
											bool flag143 = (UnityEngine.Object)obj76;
											bool flag144 = !flag143;
											quaternion3 = quaternion2;
											num41 = num40;
											quaternion5 = quaternion4;
											obj50 = null;
											size = 0;
											if (!flag144)
											{
												bool[] array16 = obj15._0024yQOvLi;
												bool flag145 = obj15._0024yQOvLi == null;
												enumerator = (List<System.__Canon>.Enumerator)0;
												quaternion3 = quaternion2;
												num41 = num40;
												quaternion5 = quaternion4;
												array = array3;
												obj16 = 0;
												ex2 = (NullReferenceException)(&enumerator2);
												// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
												enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
												ex4 = null;
												num4 = unchecked((nint)null);
												size = 0;
												if (flag145)
												{
													goto IL_60fc;
												}
												ex = (NullReferenceException)array16.Length;
												bool flag146 = (nint)obj48 < array16.Length;
												object obj131 = !flag146;
												enumerator = (List<System.__Canon>.Enumerator)0;
												quaternion3 = quaternion2;
												num41 = num40;
												quaternion5 = quaternion4;
												array = array3;
												obj16 = 0;
												ex2 = (NullReferenceException)(&enumerator2);
												// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
												enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
												ex4 = null;
												num4 = unchecked((nint)null);
												size = 0;
												if (obj131 != null)
												{
													goto IL_5fc8;
												}
												object obj132 = (object)obj15._0024yQOvLi + obj48;
												// not recovered: Unmanaged memory load: [v14004 @ X8_v176+20]
												if ((nint)0 != 0)
												{
													Vector3[] array17 = obj15._0024YwWuQZ;
													bool flag147 = obj15._0024YwWuQZ == null;
													enumerator = (List<System.__Canon>.Enumerator)0;
													quaternion3 = quaternion2;
													num41 = num40;
													quaternion5 = quaternion4;
													transform = (Transform)(object)array3;
													obj16 = 0;
													ex2 = (NullReferenceException)(&enumerator2);
													// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
													enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
													ex4 = null;
													flag7 = (byte)num3 != 0;
													num4 = unchecked((nint)null);
													ex6 = (NullReferenceException)array16.Length;
													size = 0;
													if (!flag147)
													{
														ex = (NullReferenceException)array17.Length;
														bool flag148 = (nint)obj48 < array17.Length;
														object obj133 = !flag148;
														enumerator = (List<System.__Canon>.Enumerator)0;
														quaternion3 = quaternion2;
														num41 = num40;
														quaternion5 = quaternion4;
														array = array3;
														obj16 = 0;
														ex2 = (NullReferenceException)(&enumerator2);
														// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
														enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
														ex4 = null;
														num4 = unchecked((nint)null);
														size = 0;
														if (obj133 == null)
														{
															ex6 = (NullReferenceException)(object)obj15._0024hvSVIR;
															bool flag149 = obj15._0024hvSVIR == null;
															enumerator = (List<System.__Canon>.Enumerator)0;
															quaternion3 = quaternion2;
															num41 = num40;
															quaternion5 = quaternion4;
															transform = (Transform)(object)array3;
															obj16 = 0;
															ex2 = (NullReferenceException)(&enumerator2);
															// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
															enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
															ex4 = null;
															flag7 = (byte)num3 != 0;
															num4 = unchecked((nint)null);
															size = 0;
															if (flag149)
															{
																goto IL_6216;
															}
															version = (int)((Exception)ex6)._message;
															object obj134 = obj48;
															string message2 = ((Exception)ex6)._message;
															bool flag150 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj134) < System.Runtime.CompilerServices.Unsafe.As<string, UIntPtr>(ref message2);
															object obj135 = !flag150;
															enumerator = (List<System.__Canon>.Enumerator)0;
															quaternion3 = quaternion2;
															num41 = num40;
															quaternion5 = quaternion4;
															array = array3;
															obj16 = 0;
															ex2 = (NullReferenceException)(&enumerator2);
															// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
															enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
															ex4 = null;
															num4 = unchecked((nint)null);
															ex = (NullReferenceException)(object)obj15._0024hvSVIR;
															size = 0;
															if (obj135 == null)
															{
																object obj136 = obj15._0024YwWuQZ + flag59;
																ex6 = (NullReferenceException)(ex6 + flag59);
																num = (float)obj136;
																// not recovered: Unmanaged memory load: [v14014 @ X8_v253+8]
																num13 = 0.0;
																ex6 = (NullReferenceException)obj136;
																// not recovered: Unmanaged memory load: [v14014 @ X8_v253+8]
																int num205 = 0;
																Quaternion[] array18 = obj15._0024nUejkg;
																bool flag151 = obj15._0024nUejkg == null;
																enumerator = (List<System.__Canon>.Enumerator)0;
																quaternion3 = quaternion2;
																num41 = num40;
																quaternion5 = quaternion4;
																transform = (Transform)(object)array3;
																obj16 = 0;
																ex2 = (NullReferenceException)(&enumerator2);
																// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
																enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
																ex4 = null;
																flag7 = (byte)num3 != 0;
																num4 = unchecked((nint)null);
																size = 0;
																if (!flag151)
																{
																	ex = (NullReferenceException)array18.Length;
																	bool flag152 = (nint)obj48 < array18.Length;
																	object obj137 = !flag152;
																	enumerator = (List<System.__Canon>.Enumerator)0;
																	quaternion3 = quaternion2;
																	num41 = num40;
																	quaternion5 = quaternion4;
																	array = array3;
																	obj16 = 0;
																	ex2 = (NullReferenceException)(&enumerator2);
																	// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
																	enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
																	ex4 = null;
																	num4 = unchecked((nint)null);
																	size = 0;
																	if (obj137 == null)
																	{
																		ex6 = (NullReferenceException)(object)obj15._0024MbtWQh;
																		bool flag153 = obj15._0024MbtWQh == null;
																		enumerator = (List<System.__Canon>.Enumerator)0;
																		quaternion3 = quaternion2;
																		num41 = num40;
																		quaternion5 = quaternion4;
																		transform = (Transform)(object)array3;
																		obj16 = 0;
																		ex2 = (NullReferenceException)(&enumerator2);
																		// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
																		enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
																		ex4 = null;
																		flag7 = (byte)num3 != 0;
																		num4 = unchecked((nint)null);
																		size = 0;
																		if (flag153)
																		{
																			goto IL_61ce;
																		}
																		version = (int)((Exception)ex6)._message;
																		object obj138 = obj48;
																		string message3 = ((Exception)ex6)._message;
																		bool flag154 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj138) < System.Runtime.CompilerServices.Unsafe.As<string, UIntPtr>(ref message3);
																		object obj139 = !flag154;
																		enumerator = (List<System.__Canon>.Enumerator)0;
																		quaternion3 = quaternion2;
																		num41 = num40;
																		quaternion5 = quaternion4;
																		array = array3;
																		obj16 = 0;
																		ex2 = (NullReferenceException)(&enumerator2);
																		// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
																		enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
																		ex4 = null;
																		num4 = unchecked((nint)null);
																		ex = (NullReferenceException)(object)obj15._0024MbtWQh;
																		size = 0;
																		if (obj139 == null)
																		{
																			object obj140 = (object)obj15._0024nUejkg + obj48;
																			// not recovered: Unmanaged memory load: [v14026 @ X8_v255+20]
																			num = 0f;
																			object obj141 = (object)obj15._0024MbtWQh + obj48;
																			// not recovered: Unmanaged memory load: [v14026 @ X8_v255+20]
																			int num206 = 0;
																			bool[] array19 = obj15._0024yQOvLi;
																			bool flag155 = obj15._0024yQOvLi == null;
																			enumerator = (List<System.__Canon>.Enumerator)0;
																			quaternion3 = quaternion2;
																			num41 = num40;
																			quaternion5 = quaternion4;
																			transform = (Transform)(object)array3;
																			obj16 = 0;
																			ex2 = (NullReferenceException)(&enumerator2);
																			// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
																			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
																			ex4 = null;
																			flag7 = (byte)num3 != 0;
																			num4 = unchecked((nint)null);
																			size = 0;
																			if (flag155)
																			{
																				goto IL_61dc;
																			}
																			ex = (NullReferenceException)array19.Length;
																			bool flag156 = (nint)obj48 < array19.Length;
																			object obj142 = !flag156;
																			enumerator = (List<System.__Canon>.Enumerator)0;
																			quaternion3 = quaternion2;
																			num41 = num40;
																			quaternion5 = quaternion4;
																			transform = (Transform)(object)array3;
																			obj16 = 0;
																			ex2 = (NullReferenceException)(&enumerator2);
																			// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
																			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
																			ex4 = null;
																			flag7 = (byte)num3 != 0;
																			num4 = unchecked((nint)null);
																			size = 0;
																			if (obj142 != null)
																			{
																				goto IL_618c;
																			}
																			object obj143 = (object)obj15._0024yQOvLi + obj48;
																			int num207 = 0;
																			goto IL_6da5;
																		}
																	}
																	goto IL_5f9e;
																}
																goto IL_61ea;
															}
														}
														goto IL_5fac;
													}
													goto IL_6224;
												}
												goto IL_6da5;
											}
										}
									}
								}
								goto IL_697e;
							}
						}
						bool flag157 = remotePlayer.rig;
						bool flag158 = !flag157;
						quaternion3 = quaternion2;
						num41 = num40;
						quaternion5 = quaternion4;
						obj50 = null;
						if (!flag158)
						{
							bool flag159 = obj13 == null;
							object obj144 = !flag159;
							if (obj144 == null)
							{
								obj13 = 1;
							}
							Vector3 vector7 = GunHands._0024RNniif;
							if (obj48 != null)
							{
								bool flag160 = (object)remotePlayer.rig == null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								quaternion3 = quaternion2;
								num41 = num40;
								quaternion5 = quaternion4;
								array = array3;
								obj16 = 0;
								ex2 = (NullReferenceException)(&enumerator2);
								// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
								enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								ex3 = null;
								num14 = num15;
								_Canon = null;
								if (flag160)
								{
									goto IL_5f2b;
								}
								// not recovered: Unmanaged memory load: [v10852 @ X26_v40 (UnityEngine.Object)+214]
								num26 = 0f;
								num27 = (double)ex7;
								ex = ex7;
								float num167 = num15;
								// not recovered: Unmanaged memory load: [v10852 @ X26_v40 (UnityEngine.Object)+214]
								float num168 = num167 - 0f;
								float num169 = num168 * num168;
								num25 = num - (float)ex7;
								float num170 = num25 * num25;
								// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
								num24 = num169 + num170;
								bool flag161 = num7 < 0f;
								object obj145 = num7 ^ num7;
								object obj146 = num7 & obj145;
								bool flag162 = (nint)obj146 < 0;
								bool flag163 = flag161 == flag162;
								object obj147 = !flag163;
								bool flag164 = num24 < num10;
								object obj148 = !flag164;
								float num171 = num24 - num10;
								bool flag165 = num171 == 0f;
								object obj149 = ~obj148;
								object obj150 = obj149 | flag165;
								object obj151 = (((int)(~obj150) != 0) ? ((object)1) : obj147);
								bool flag166 = num24 == 0f;
								double num172 = num169;
								num14 = num15;
								float num173 = num;
								float num174 = num10;
								if (!flag166)
								{
									bool flag167 = obj151 == null;
									num172 = num169;
									num14 = num15;
									num173 = num;
									num174 = num10;
									if (!flag167)
									{
										// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
										// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
										float num175 = num25 / num169;
										float num176 = num168 / num10;
										num172 = (double)num175 * (double)obj81;
										num174 = num7 * num176;
										num173 = (float)num27 + (float)num172;
										num14 = num26 + num174;
									}
								}
								ex7 = (NullReferenceException)num173;
								quaternion3 = quaternion2;
								num41 = num40;
								quaternion5 = quaternion4;
								num23 = num168;
								num13 = num172;
								num15 = num173;
								obj50 = null;
								num = num174;
							}
							else
							{
								bool flag168 = (object)remotePlayer.rig == null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								quaternion3 = quaternion2;
								num41 = num40;
								quaternion5 = quaternion4;
								array = array3;
								obj16 = 0;
								ex2 = (NullReferenceException)(&enumerator2);
								// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
								enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								ex3 = null;
								num14 = num15;
								num4 = unchecked((nint)null);
								if (flag168)
								{
									goto IL_5f41;
								}
								// not recovered: Unmanaged memory load: [v10852 @ X26_v40 (UnityEngine.Object)+200]
								num27 = 0.0;
								// not recovered: Unmanaged memory load: [v10852 @ X26_v40 (UnityEngine.Object)+208]
								num26 = 0f;
								float num177 = num15;
								// not recovered: Unmanaged memory load: [v10852 @ X26_v40 (UnityEngine.Object)+208]
								float num178 = num177 - 0f;
								float num179 = num178 * num178;
								float num180 = num;
								// not recovered: Unmanaged memory load: [v10852 @ X26_v40 (UnityEngine.Object)+200]
								num25 = num180 - 0f;
								float num181 = num25 * num25;
								// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
								num24 = num179 + num181;
								bool flag169 = num7 < 0f;
								object obj152 = num7 ^ num7;
								object obj153 = num7 & obj152;
								bool flag170 = (nint)obj153 < 0;
								bool flag171 = flag169 == flag170;
								object obj154 = !flag171;
								bool flag172 = num24 < num10;
								object obj155 = !flag172;
								float num182 = num24 - num10;
								bool flag173 = num182 == 0f;
								object obj156 = ~obj155;
								object obj157 = obj156 | flag173;
								object obj158 = (((int)(~obj157) != 0) ? ((object)1) : obj154);
								bool flag174 = num24 == 0f;
								double num183 = num179;
								num14 = num15;
								float num184 = num;
								float num185 = num10;
								if (!flag174)
								{
									bool flag175 = obj158 == null;
									num183 = num179;
									num14 = num15;
									num184 = num;
									num185 = num10;
									if (!flag175)
									{
										// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
										// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
										float num186 = num25 / num179;
										float num187 = num178 / num10;
										num183 = (double)num186 * (double)obj81;
										num185 = num7 * num187;
										num184 = (float)num27 + (float)num183;
										num14 = num26 + num185;
									}
								}
								quaternion3 = quaternion2;
								num41 = num40;
								quaternion5 = quaternion4;
								num23 = num178;
								num13 = num183;
								num15 = num184;
								obj50 = null;
								num = num185;
							}
						}
						goto IL_697e;
						IL_53f7:
						object obj159 = obj17 & 0x40;
						bool flag176 = obj159 == null;
						object obj160 = !flag176;
						num11 = (float)vector4;
						obj50 = (_0024VHFNzj)flag117;
						if (obj160 == null)
						{
							goto IL_543d;
						}
						// not recovered: Unmanaged memory load: [v10850 @ X28_v40 (UnityEngine.Object)+148]
						bool flag177 = (UnityEngine.Object)0;
						bool flag178 = !flag177;
						quaternion3 = quaternion6;
						num41 = (double)quaternion6;
						quaternion5 = quaternion6;
						a = (Quaternion)num42;
						obj63 = 0;
						flag74 = flag75;
						flag16 = false;
						num21 = num43;
						num36 = (float)num44;
						num37 = num45;
						num24 = num46;
						num25 = 0f;
						num23 = num47;
						num26 = (float)num48;
						num27 = num49;
						flag18 = flag75;
						num11 = (float)vector4;
						num12 = num50;
						num14 = (float)num51;
						num15 = num52;
						obj50 = null;
						size = num53;
						num = num54;
						if (!flag178)
						{
							// not recovered: Unmanaged memory load: [v10850 @ X28_v40 (UnityEngine.Object)+148]
							bool flag179 = (nint)0 == 0;
							enumerator = (List<System.__Canon>.Enumerator)0;
							quaternion3 = quaternion6;
							num41 = (double)quaternion6;
							quaternion5 = quaternion6;
							a = (Quaternion)num42;
							obj63 = 0;
							flag74 = flag75;
							flag16 = false;
							num21 = num43;
							num36 = (float)num44;
							num37 = num45;
							num24 = num46;
							num25 = 0f;
							num23 = num47;
							num26 = (float)num48;
							num27 = num49;
							transform = (Transform)(object)array3;
							flag18 = flag75;
							num11 = (float)vector4;
							num12 = num50;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex4 = null;
							num14 = (float)num51;
							num15 = num52;
							flag7 = (byte)num3 != 0;
							num188 = unchecked((nint)null);
							size = num53;
							num = num54;
							if (flag179)
							{
								goto IL_63b6;
							}
							// not recovered: Unmanaged memory load: [v10850 @ X28_v40 (UnityEngine.Object)+148]
							Vector3 position6 = ((Transform)0).position;
							Transform transform7 = ((Component)obj44).transform;
							bool flag180 = (object)transform7 == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							quaternion3 = quaternion6;
							num41 = (double)quaternion6;
							quaternion5 = quaternion6;
							a = (Quaternion)num42;
							obj63 = 0;
							flag74 = flag75;
							flag16 = false;
							num21 = num43;
							num36 = (float)num44;
							num37 = num45;
							num24 = num46;
							num25 = 0f;
							num23 = num47;
							num26 = num52;
							num27 = num13;
							transform = (Transform)(object)array3;
							flag18 = flag75;
							num11 = (float)vector4;
							num12 = num50;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator2);
							// not recovered: Unmanaged memory load: [v995 @ X8_v109+FF]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							ex4 = null;
							num14 = num54;
							num15 = num52;
							flag7 = (byte)num3 != 0;
							flag63 = false;
							size = num53;
							num = num54;
							if (flag180)
							{
								goto IL_63a0;
							}
							Vector3 forward2 = transform7.forward;
							bool flag181 = obj48 == null;
							bool flag182 = !flag181;
							float num189 = num54;
							// not recovered: Unmanaged memory load: [v10850 @ X28_v40 (UnityEngine.Object)+70]
							float num190 = num189 * 0f;
							double num191 = num13;
							// not recovered: Unmanaged memory load: [v10850 @ X28_v40 (UnityEngine.Object)+70]
							double num192 = num191 * 0.0;
							float num193 = num52;
							// not recovered: Unmanaged memory load: [v10850 @ X28_v40 (UnityEngine.Object)+70]
							float num194 = num193 * 0f;
							// not recovered: Unmanaged memory load: [v10850 @ X28_v40 (UnityEngine.Object)+228]
							num12 = 0.0;
							float num195 = num190;
							// not recovered: Unmanaged memory load: [v10850 @ X28_v40 (UnityEngine.Object)+228]
							float num196 = num195 * 0f;
							double num197 = num192;
							// not recovered: Unmanaged memory load: [v10850 @ X28_v40 (UnityEngine.Object)+228]
							double num198 = num197 * 0.0;
							float num199 = num194;
							// not recovered: Unmanaged memory load: [v10850 @ X28_v40 (UnityEngine.Object)+228]
							float num200 = num199 * 0f;
							Vector3 vector8 = (Vector3)(num54 - num196);
							double num201 = num13 - num198;
							num15 = num52 - num200;
							_0024OETNvE(remotePlayer.rig, flag182, vector8);
							quaternion3 = quaternion6;
							num41 = (double)quaternion6;
							quaternion5 = quaternion6;
							a = (Quaternion)num42;
							obj63 = 0;
							flag74 = flag75;
							flag16 = false;
							num21 = num43;
							num36 = (float)num44;
							num37 = num45;
							num24 = num46;
							num25 = 0f;
							num23 = num47;
							num26 = num52;
							num27 = num13;
							flag18 = flag75;
							num11 = (float)vector4;
							num13 = num201;
							num14 = num54;
							obj50 = (_0024VHFNzj)flag182;
							size = num53;
							num = (float)vector8;
						}
						goto IL_697e;
					}
					goto IL_5e65;
				}
				// not recovered: Unmanaged memory load: [3CD7BF8]
				obj161 = 0;
				enumerator = (List<System.__Canon>.Enumerator)0;
				obj162 = 46;
				obj16 = 0;
				ex2 = (NullReferenceException)(&enumerator2);
				ex4 = null;
				goto IL_7576;
			}
		}
		goto IL_5f57;
		IL_62d8:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_62e6;
		IL_62bc:
		NullReferenceException ex12 = new NullReferenceException();
		goto IL_62ca;
		IL_62ca:
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_62d8;
		IL_62ae:
		NullReferenceException ex14 = new NullReferenceException();
		goto IL_62bc;
		IL_6264:
		NullReferenceException ex15 = new NullReferenceException();
		goto IL_6272;
		IL_6272:
		IndexOutOfRangeException ex16 = new IndexOutOfRangeException();
		obj33 = (_0024VHFNzj)num4;
		goto IL_6288;
		IL_6288:
		NullReferenceException ex17 = new NullReferenceException();
		flag30 = flag59;
		num13 = num72;
		ex = ex6;
		goto IL_62ae;
		IL_6248:
		NullReferenceException ex18 = new NullReferenceException();
		goto IL_6256;
		IL_6256:
		NullReferenceException ex19 = new NullReferenceException();
		goto IL_6264;
		IL_6232:
		NullReferenceException ex20 = new NullReferenceException();
		num72 = (float)num13;
		goto IL_6248;
		IL_6224:
		NullReferenceException ex21 = new NullReferenceException();
		goto IL_6232;
		IL_5e33:
		IndexOutOfRangeException ex22 = new IndexOutOfRangeException();
		size = (int)obj23;
		goto IL_5e49;
		IL_5e25:
		NullReferenceException ex23 = new NullReferenceException();
		goto IL_5e33;
		IL_6126:
		NullReferenceException ex24 = new NullReferenceException();
		transform = (Transform)(object)array;
		flag7 = (byte)num3 != 0;
		goto IL_6144;
		IL_5e49:
		NullReferenceException ex25 = new NullReferenceException();
		goto IL_5e57;
		IL_5e57:
		NullReferenceException ex26 = new NullReferenceException();
		goto IL_5e65;
		IL_5e65:
		NullReferenceException ex27 = new NullReferenceException();
		goto IL_5e73;
		IL_5e89:
		NullReferenceException ex28 = new NullReferenceException();
		goto IL_5e97;
		IL_5e73:
		IndexOutOfRangeException ex29 = new IndexOutOfRangeException();
		_Canon = (System.__Canon)(object)text;
		goto IL_5e89;
		IL_5e97:
		NullReferenceException ex30 = new NullReferenceException();
		goto IL_5ea5;
		IL_5ebb:
		NullReferenceException ex31 = new NullReferenceException();
		goto IL_5ec9;
		IL_5ea5:
		NullReferenceException ex32 = new NullReferenceException();
		array = (Quaternion[])(object)transform;
		goto IL_5ebb;
		IL_5ec9:
		NullReferenceException ex33 = new NullReferenceException();
		goto IL_5ed7;
		IL_5ed7:
		IndexOutOfRangeException ex34 = new IndexOutOfRangeException();
		goto IL_5ee5;
		IL_5ee5:
		IndexOutOfRangeException ex35 = new IndexOutOfRangeException();
		goto IL_5ef3;
		IL_5ef3:
		NullReferenceException ex36 = new NullReferenceException();
		goto IL_5f01;
		IL_5f01:
		NullReferenceException ex37 = new NullReferenceException();
		goto IL_5f0f;
		IL_5f41:
		NullReferenceException ex38 = new NullReferenceException();
		ex4 = ex3;
		goto IL_5f57;
		IL_5f0f:
		NullReferenceException ex39 = new NullReferenceException();
		goto IL_5f1d;
		IL_5f1d:
		IndexOutOfRangeException ex40 = new IndexOutOfRangeException();
		goto IL_5f2b;
		IL_5f57:
		NullReferenceException ex41 = new NullReferenceException();
		goto IL_5f65;
		IL_5f2b:
		NullReferenceException ex42 = new NullReferenceException();
		num4 = (nint)_Canon;
		goto IL_5f41;
		IL_5f65:
		// not recovered: Method not found @186C100
		goto IL_5f74;
		IL_5f74:
		NullReferenceException ex43 = new NullReferenceException();
		goto IL_5f82;
		IL_5fac:
		IndexOutOfRangeException ex44 = new IndexOutOfRangeException();
		goto IL_5fba;
		IL_5fd6:
		NullReferenceException ex45 = new NullReferenceException();
		goto IL_5fe4;
		IL_5f82:
		NullReferenceException ex46 = new NullReferenceException();
		goto IL_5f90;
		IL_60a8:
		IndexOutOfRangeException ex47 = new IndexOutOfRangeException();
		goto IL_60b6;
		IL_60b6:
		IndexOutOfRangeException ex48 = new IndexOutOfRangeException();
		goto IL_60c4;
		IL_60d2:
		NullReferenceException ex49 = new NullReferenceException();
		goto IL_60e0;
		IL_60e0:
		NullReferenceException ex50 = new NullReferenceException();
		goto IL_60ee;
		IL_60ee:
		IndexOutOfRangeException ex51 = new IndexOutOfRangeException();
		goto IL_60fc;
		IL_60c4:
		NullReferenceException ex52 = new NullReferenceException();
		goto IL_60d2;
		IL_60fc:
		NullReferenceException ex53 = new NullReferenceException();
		goto IL_610a;
		IL_5f90:
		NullReferenceException ex54 = new NullReferenceException();
		goto IL_5f9e;
		IL_5f9e:
		IndexOutOfRangeException ex55 = new IndexOutOfRangeException();
		goto IL_5fac;
		IL_5fe4:
		NullReferenceException ex56 = new NullReferenceException();
		goto IL_5ff2;
		IL_5fba:
		NullReferenceException ex57 = new NullReferenceException();
		goto IL_5fc8;
		IL_5fc8:
		IndexOutOfRangeException ex58 = new IndexOutOfRangeException();
		goto IL_5fd6;
		IL_5ff2:
		IndexOutOfRangeException ex59 = new IndexOutOfRangeException();
		goto IL_6000;
		IL_600e:
		NullReferenceException ex60 = new NullReferenceException();
		goto IL_601c;
		IL_601c:
		IndexOutOfRangeException ex61 = new IndexOutOfRangeException();
		goto IL_602a;
		IL_6000:
		NullReferenceException ex62 = new NullReferenceException();
		goto IL_600e;
		IL_602a:
		NullReferenceException ex63 = new NullReferenceException();
		goto IL_6038;
		IL_6038:
		NullReferenceException ex64 = new NullReferenceException();
		goto IL_6046;
		IL_6046:
		IndexOutOfRangeException ex65 = new IndexOutOfRangeException();
		goto IL_6054;
		IL_6054:
		IndexOutOfRangeException ex66 = new IndexOutOfRangeException();
		goto IL_6062;
		IL_6062:
		NullReferenceException ex67 = new NullReferenceException();
		goto IL_6070;
		IL_6070:
		IndexOutOfRangeException ex68 = new IndexOutOfRangeException();
		goto IL_607e;
		IL_607e:
		IndexOutOfRangeException ex69 = new IndexOutOfRangeException();
		goto IL_608c;
		IL_608c:
		NullReferenceException ex70 = new NullReferenceException();
		goto IL_609a;
		IL_609a:
		NullReferenceException ex71 = new NullReferenceException();
		goto IL_60a8;
		IL_610a:
		NullReferenceException ex72 = new NullReferenceException();
		goto IL_6118;
		IL_6118:
		IndexOutOfRangeException ex73 = new IndexOutOfRangeException();
		goto IL_6126;
		IL_6144:
		IndexOutOfRangeException ex74 = new IndexOutOfRangeException();
		flag30 = flag59;
		goto IL_615a;
		IL_615a:
		NullReferenceException ex75 = new NullReferenceException();
		goto IL_6168;
		IL_6168:
		NullReferenceException ex76 = new NullReferenceException();
		flag59 = flag30;
		goto IL_617e;
		IL_618c:
		IndexOutOfRangeException ex77 = new IndexOutOfRangeException();
		flag30 = flag59;
		ex6 = ex;
		goto IL_61aa;
		IL_617e:
		NullReferenceException ex78 = new NullReferenceException();
		goto IL_618c;
		IL_75a2:
		// not recovered: Method not found @27AFA94
		object obj163;
		bool flag183 = obj163 == null;
		object obj164 = !flag183;
		if (obj164 == null)
		{
			bool flag184 = ex4 == null;
			object obj165 = !flag184;
			array = (Quaternion[])(object)transform;
			num4 = unchecked((nint)null);
			ex41 = ex2;
			if (obj165 == null)
			{
				if ((nint)obj162 != 46)
				{
					bool flag185 = obj162 == null;
					object obj166 = !flag185;
					if (obj166 != null)
					{
						return;
					}
				}
				bool flag186 = _0024aZTgri == null;
				array = (Quaternion[])(object)transform;
				num4 = unchecked((nint)null);
				if (flag186)
				{
					goto IL_5f57;
				}
				List<System.__Canon>.Enumerator enumerator4 = ((List<System.__Canon>)(object)_0024aZTgri).GetEnumerator();
				object obj167 = (object)(&obj3);
				// not recovered: Unmanaged memory load: [v5438 @ X8_v8+FF]
				num = 0f;
				while (enumerator.MoveNext())
				{
					bool flag187 = _0024npslQN == null;
					enumerator = (List<System.__Canon>.Enumerator)num;
					obj16 = 0;
					ex2 = (NullReferenceException)(&enumerator);
					ex3 = null;
					_Canon = null;
					ex = (NullReferenceException)(&enumerator);
					if (flag187)
					{
						goto IL_5e89;
					}
					size = (int)obj;
					System.__Canon _Canon2 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024npslQN)[(System.__Canon)(object)ex4];
					bool flag188 = _Canon2 == null;
					enumerator = (List<System.__Canon>.Enumerator)num;
					obj16 = 0;
					ex2 = (NullReferenceException)(&enumerator);
					ex3 = null;
					_Canon = (System.__Canon)(object)ex4;
					ex = (NullReferenceException)(&enumerator);
					if (flag188)
					{
						goto IL_5e97;
					}
					// not recovered: Unmanaged memory load: [v4222 @ X0_v21 (System.__Canon)+D0]
					object obj168 = 0;
					// not recovered: Unmanaged memory load: [v4222 @ X0_v21 (System.__Canon)+D0]
					bool flag189 = (nint)0 == 0;
					enumerator = (List<System.__Canon>.Enumerator)num;
					obj16 = 0;
					ex2 = (NullReferenceException)(&enumerator);
					ex3 = null;
					_Canon = (System.__Canon)(object)ex4;
					ex = (NullReferenceException)(&enumerator);
					if (!flag189)
					{
						// not recovered: Unmanaged memory load: [v4445 @ X21_v5+18]
						object obj169 = 0;
						// not recovered: Unmanaged memory load: [v4445 @ X21_v5+18]
						bool flag190 = (nint)0 < (nint)1;
						_Canon = (System.__Canon)(object)ex4;
						if (flag190)
						{
							goto IL_5d47;
						}
						// not recovered: Unmanaged memory load: [v4222 @ X0_v21 (System.__Canon)+D0]
						transform = (Transform)((nint)0 + (nint)32);
						bool flag191 = false;
						text = (string)(object)ex4;
						while (true)
						{
							bool flag192 = (flag191 ? 1 : 0) < (nint)obj169;
							object obj170 = !flag192;
							enumerator = (List<System.__Canon>.Enumerator)num;
							flag59 = flag191;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator);
							ex3 = null;
							ex = (NullReferenceException)(&enumerator);
							obj23 = (_0024VHFNzj)size;
							if (obj170 != null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v2998 @ X23_v9 (UnityEngine.Transform)+v5682 @ X22_v7 (System.Boolean)*8]
							bool flag193 = (nint)0 == 0;
							enumerator = (List<System.__Canon>.Enumerator)num;
							flag59 = flag191;
							obj16 = 0;
							ex2 = (NullReferenceException)(&enumerator);
							ex3 = null;
							ex = (NullReferenceException)(&enumerator);
							obj23 = (_0024VHFNzj)size;
							if (!flag193)
							{
								// not recovered: Unmanaged memory load: [v2998 @ X23_v9 (UnityEngine.Transform)+v5682 @ X22_v7 (System.Boolean)*8]
								((_0024zZFFGA)0)._0024XqXfhj();
								// not recovered: Unmanaged memory load: [v4445 @ X21_v5+18]
								obj169 = 0;
								flag59 = (byte)((flag191 ? 1u : 0u) + 1u) != 0;
								bool flag194 = flag59;
								// not recovered: Unmanaged memory load: [v4445 @ X21_v5+18]
								bool flag195 = (nint)(flag194 ? 1 : 0) < (nint)0;
								_Canon = null;
								flag191 = flag59;
								text = null;
								if (flag195)
								{
									continue;
								}
								goto IL_5d47;
							}
							goto IL_5e25;
						}
						goto IL_5e33;
					}
					goto IL_5ea5;
					IL_5d47:
					bool flag196 = _0024npslQN == null;
					enumerator = (List<System.__Canon>.Enumerator)num;
					array = (Quaternion[])(object)transform;
					obj16 = 0;
					ex2 = (NullReferenceException)(&enumerator);
					ex3 = null;
					ex = (NullReferenceException)(&enumerator);
					if (!flag196)
					{
						size = (int)obj161;
						bool flag197 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024npslQN).Remove((System.__Canon)(object)ex4);
						continue;
					}
					goto IL_5ebb;
				}
				// not recovered: Method not found @277284C
				enumerator = (List<System.__Canon>.Enumerator)num;
				array = (Quaternion[])(object)transform;
				obj16 = 0;
				ex2 = (NullReferenceException)(&enumerator);
				ex4 = null;
				num4 = unchecked((nint)null);
				ex = null;
				ex41 = (NullReferenceException)(&enumerator);
			}
			goto IL_5f65;
		}
		OutOfMemoryException ex79 = new OutOfMemoryException();
		// not recovered: Method not found @15D4A5C
		flag7 = (byte)num3 != 0;
		num188 = unchecked((nint)null);
		OutOfMemoryException ex80 = ex79;
		goto IL_64c1;
		IL_61aa:
		NullReferenceException ex81 = new NullReferenceException();
		goto IL_61b8;
		IL_61ce:
		NullReferenceException ex82 = new NullReferenceException();
		goto IL_61dc;
		IL_64c1:
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_61b8:
		NullReferenceException ex83 = new NullReferenceException();
		flag59 = flag30;
		goto IL_61ce;
		IL_7576:
		num3 = (flag7 ? 1 : 0);
		obj163 = obj16;
		goto IL_75a2;
		IL_6216:
		NullReferenceException ex84 = new NullReferenceException();
		goto IL_6224;
		IL_61ea:
		NullReferenceException ex85 = new NullReferenceException();
		flag30 = flag59;
		goto IL_6200;
		IL_61dc:
		NullReferenceException ex86 = new NullReferenceException();
		goto IL_61ea;
		IL_6200:
		NullReferenceException ex87 = new NullReferenceException();
		flag59 = flag30;
		goto IL_6216;
		IL_63b6:
		NullReferenceException ex88 = new NullReferenceException();
		if (num188 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			// not recovered: Unmanaged memory load: [3CD7C00]
			obj = 0;
			// not recovered: Unmanaged memory load: [3CD7BF8]
			obj161 = 0;
			obj162 = 0;
			ex4 = (NullReferenceException)1;
			goto IL_7576;
		}
		// not recovered: Unmanaged memory load: [3CD7C00]
		obj = 0;
		// not recovered: Unmanaged memory load: [3CD7BF8]
		obj161 = 0;
		if (num188 == 1)
		{
			// not recovered: Method not found @3AE3D70
			object obj171 = default;
			obj163 = obj171;
			// not recovered: Method not found @3AE3D80
			obj162 = 0;
			obj16 = obj171;
			num3 = (flag7 ? 1 : 0);
			goto IL_75a2;
		}
		// not recovered: Method not found @15D4A28
		ex80 = (OutOfMemoryException)(object)ex88;
		goto IL_64c1;
		IL_63a0:
		NullReferenceException ex89 = new NullReferenceException();
		num188 = (flag63 ? 1 : 0);
		goto IL_63b6;
		IL_638a:
		NullReferenceException ex90 = new NullReferenceException();
		flag59 = flag30;
		goto IL_63a0;
		IL_6358:
		NullReferenceException ex91 = new NullReferenceException();
		flag63 = (byte)(int)obj33 != 0;
		goto IL_636e;
		IL_634a:
		NullReferenceException ex92 = new NullReferenceException();
		goto IL_6358;
		IL_637c:
		NullReferenceException ex93 = new NullReferenceException();
		goto IL_638a;
		IL_636e:
		NullReferenceException ex94 = new NullReferenceException();
		goto IL_637c;
		IL_6334:
		NullReferenceException ex95 = new NullReferenceException();
		flag30 = flag59;
		goto IL_634a;
		IL_6326:
		IndexOutOfRangeException ex96 = new IndexOutOfRangeException();
		goto IL_6334;
		IL_6318:
		NullReferenceException ex97 = new NullReferenceException();
		goto IL_6326;
		IL_630a:
		NullReferenceException ex98 = new NullReferenceException();
		goto IL_6318;
		IL_62fc:
		NullReferenceException ex99 = new NullReferenceException();
		goto IL_630a;
		IL_62e6:
		NullReferenceException ex100 = new NullReferenceException();
		flag59 = flag30;
		goto IL_62fc;
	}

	[Token(Token = "0x60011F1")]
	[Address(RVA = "0x1A35690", Offset = "0x1A31690", Length = "0x2B4")]
	private unsafe void _0024TOaQoa()
	{
		bool flag = _0024npslQN == null;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = enumerator2;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		object obj = 66646016;
		object obj13 = default;
		NullReferenceException ex5 = default;
		NullReferenceException ex9;
		nint num2 = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD47C0]
			obj = 0;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator5 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024npslQN).GetEnumerator();
			object obj2 = 0;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator6 = enumerator2;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator7 = default;
			enumerator4 = enumerator7;
			object obj4 = default;
			object obj3 = obj4;
			object obj5 = default;
			while (enumerator3.MoveNext())
			{
				UnityEngine.Object obj8;
				if (obj5 != null)
				{
					bool flag2 = obj2 == null;
					object obj6 = !flag2;
					if (obj6 == null)
					{
						object obj7 = obj;
						// not recovered: Unmanaged memory load: [v276 @ X0_v61+DC]
						obj3 = 0;
						obj2 = 1;
					}
					// not recovered: Unmanaged memory load: [v212 @ stack_-48+10]
					UnityEngine.Object obj9;
					if ((bool)(UnityEngine.Object)0)
					{
						// not recovered: Unmanaged memory load: [v212 @ stack_-48+10]
						obj3 = 0;
						// not recovered: Unmanaged memory load: [v212 @ stack_-48+10]
						bool flag3 = (nint)0 == 0;
						obj8 = null;
						if (flag3)
						{
							goto IL_0437;
						}
						// not recovered: Unmanaged memory load: [v193 @ X8_v20+60]
						obj9 = (UnityEngine.Object)0;
					}
					else
					{
						obj9 = null;
					}
					if (!obj9)
					{
						continue;
					}
					bool flag4 = (object)obj9 == null;
					obj8 = null;
					if (flag4)
					{
						goto IL_0445;
					}
					// not recovered: Unmanaged memory load: [v195 @ X19_v20 (UnityEngine.Object)+60]
					if (!(UnityEngine.Object)0)
					{
						continue;
					}
					// not recovered: Unmanaged memory load: [v195 @ X19_v20 (UnityEngine.Object)+78]
					if (!(UnityEngine.Object)0)
					{
						continue;
					}
					// not recovered: Unmanaged memory load: [v212 @ stack_-48+100]
					object obj11;
					if ((UnityEngine.Object)0 != obj9)
					{
						object obj10 = obj5 + 256;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v195 @ X19_v20 (UnityEngine.Object)+60]
						bool flag5 = (nint)0 == 0;
						obj11 = 0;
						obj8 = obj9;
						if (!flag5)
						{
							// not recovered: Unmanaged memory load: [v195 @ X19_v20 (UnityEngine.Object)+60]
							Vector3 localPosition = ((Transform)0).localPosition;
							// not recovered: Unmanaged memory load: [v195 @ X19_v20 (UnityEngine.Object)+78]
							bool flag6 = (nint)0 == 0;
							obj11 = 0;
							obj8 = null;
							if (!flag6)
							{
								// not recovered: Unmanaged memory load: [v195 @ X19_v20 (UnityEngine.Object)+78]
								Vector3 localPosition2 = ((Transform)0).localPosition;
								obj11 = 0;
								continue;
							}
							goto IL_0461;
						}
						goto IL_046f;
					}
					// not recovered: Unmanaged memory load: [v195 @ X19_v20 (UnityEngine.Object)+60]
					bool flag7 = (nint)0 == 0;
					obj11 = 0;
					obj8 = obj9;
					if (flag7)
					{
						goto IL_0453;
					}
					// not recovered: Unmanaged memory load: [v212 @ stack_-48+110]
					object obj12 = 0;
					// not recovered: Unmanaged memory load: [v212 @ stack_-48+10C]
					enumerator6 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					// not recovered: Unmanaged memory load: [v195 @ X19_v20 (UnityEngine.Object)+60]
					nint num = 0;
					// not recovered: Unmanaged memory load: [v212 @ stack_-48+108]
					((Transform)num).localPosition = (Vector3)0;
					// not recovered: Unmanaged memory load: [v195 @ X19_v20 (UnityEngine.Object)+78]
					bool flag8 = (nint)0 == 0;
					obj11 = 0;
					// not recovered: Unmanaged memory load: [v212 @ stack_-48+108]
					enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					num2 = unchecked((nint)null);
					if (!flag8)
					{
						// not recovered: Unmanaged memory load: [v212 @ stack_-48+11C]
						obj12 = 0;
						// not recovered: Unmanaged memory load: [v212 @ stack_-48+118]
						enumerator6 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						// not recovered: Unmanaged memory load: [v195 @ X19_v20 (UnityEngine.Object)+78]
						nint num3 = 0;
						// not recovered: Unmanaged memory load: [v212 @ stack_-48+114]
						((Transform)num3).localPosition = (Vector3)0;
						obj11 = 0;
						// not recovered: Unmanaged memory load: [v212 @ stack_-48+114]
						enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						continue;
					}
					goto IL_0485;
				}
				NullReferenceException ex = new NullReferenceException();
				obj8 = null;
				goto IL_0437;
				IL_0453:
				NullReferenceException ex2 = new NullReferenceException();
				goto IL_0461;
				IL_0445:
				NullReferenceException ex3 = new NullReferenceException();
				goto IL_0453;
				IL_0485:
				NullReferenceException ex4 = new NullReferenceException();
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				enumerator3 = enumerator7;
				obj13 = 0;
				ex5 = (NullReferenceException)(&enumerator3);
				goto IL_04b6;
				IL_046f:
				NullReferenceException ex6 = new NullReferenceException();
				num2 = (nint)obj8;
				goto IL_0485;
				IL_0437:
				NullReferenceException ex7 = new NullReferenceException();
				goto IL_0445;
				IL_0461:
				NullReferenceException ex8 = new NullReferenceException();
				goto IL_046f;
			}
			// not recovered: Method not found @27AFA94
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			enumerator3 = enumerator7;
			obj13 = 0;
			num2 = unchecked((nint)null);
			ex5 = (NullReferenceException)(&enumerator3);
			ex9 = (NullReferenceException)(&enumerator3);
			goto IL_03fb;
		}
		goto IL_04b6;
		IL_04b6:
		ex9 = new NullReferenceException();
		goto IL_04c4;
		IL_0692:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_04c4:
		// not recovered: Method not found @186C100
		object obj14;
		OutOfMemoryException ex10;
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)1;
			obj14 = obj13;
		}
		else
		{
			bool flag9 = num2 != 1;
			OutOfMemoryException ex11 = default;
			ex10 = ex11;
			if (flag9)
			{
				goto IL_0692;
			}
			// not recovered: Method not found @3AE3D70
			object obj15 = default;
			obj14 = obj15;
			// not recovered: Method not found @3AE3D80
			obj13 = obj15;
		}
		// not recovered: Method not found @27AFA94
		bool flag10 = obj14 == null;
		num2 = unchecked((nint)null);
		ex9 = ex5;
		if (flag10)
		{
			goto IL_03fb;
		}
		OutOfMemoryException ex12 = new OutOfMemoryException();
		num2 = unchecked((nint)null);
		ex10 = ex12;
		goto IL_0692;
		IL_03fb:
		bool flag11 = enumerator == (Dictionary<System.__Canon, System.__Canon>.Enumerator)(object)0;
		object obj16 = !flag11;
		if (obj16 == null)
		{
			return;
		}
		goto IL_04c4;
	}

	[Token(Token = "0x60011F2")]
	[Address(RVA = "0x1A38CD0", Offset = "0x1A34CD0", Length = "0x2AC")]
	private static void _0024eiBDmM(GorillaBodyRig _1, bool _2, Quaternion _3, Vector3 _4)
	{
		object obj = ((!_2) ? ((object)(_1 + 120)) : ((object)(_1 + 96)));
		if ((bool)(UnityEngine.Object)obj)
		{
			Vector3 vector = _1._0024AursQd(_2);
			Vector3 position = ((Transform)obj).position;
			Vector3 vector2 = (Vector3)(_3 - _3);
			Quaternion rotation = ((Transform)obj).rotation;
			object obj3 = default;
			object obj2 = obj3 * _3;
			object obj4 = _3 * obj3;
			object obj5 = obj2 + obj4;
			object obj7 = default;
			object obj8 = default;
			object obj6 = obj7 * obj8;
			object obj9 = obj8 * obj7;
			object obj10 = obj6 + obj5;
			Quaternion rotation2 = (Quaternion)(obj10 - obj9);
			((Transform)obj).rotation = rotation2;
			Vector3 vector3 = _3 * vector2;
			object obj11 = _4 + _3;
			object obj13 = default;
			object obj12 = obj13 + obj7;
			object obj15 = default;
			object obj14 = obj15 + obj8;
			Vector3 position2 = ((Transform)obj).position;
			Vector3 position3 = ((Transform)obj).position;
			object obj16 = obj11 - obj15;
			object obj17 = obj12 - obj7;
			object obj18 = obj14 - obj8;
			object obj19 = obj16 * obj16;
			object obj20 = obj17 * obj17;
			object obj21 = obj19 + obj20;
			object obj22 = obj18 * obj18;
			object obj23 = obj22 + obj21;
			// not recovered: Unmanaged memory load: [A1DADC]
			if ((nint)obj23 > 0)
			{
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				object obj24 = obj16;
				// not recovered: Unmanaged memory load: [A1DADC]
				object obj25 = obj24 / 0;
				// not recovered: Unmanaged memory load: [A1D9F8]
				obj16 = obj25 * 0;
			}
			Vector3 position4 = (Vector3)(obj15 + obj16);
			((Transform)obj).position = position4;
		}
	}

	[Token(Token = "0x60011F3")]
	[Address(RVA = "0x1A38F7C", Offset = "0x1A34F7C", Length = "0x1A4")]
	private static void _0024OETNvE(GorillaBodyRig _1, bool _2, Vector3 _3)
	{
		object obj = ((!_2) ? ((object)(_1 + 120)) : ((object)(_1 + 96)));
		if ((bool)(UnityEngine.Object)obj)
		{
			Vector3 vector = _1._0024uREfax(_2);
			Vector3 position = ((Transform)obj).position;
			object obj2 = _3 - _3;
			object obj4 = default;
			object obj3 = obj4 - obj4;
			object obj6 = default;
			object obj5 = obj6 - obj6;
			object obj7 = obj2 * obj2;
			object obj8 = obj3 * obj3;
			object obj9 = obj7 + obj8;
			object obj10 = obj5 * obj5;
			object obj11 = obj10 + obj9;
			// not recovered: Unmanaged memory load: [A1DDD0]
			if ((nint)obj11 > 0)
			{
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				object obj12 = obj2;
				// not recovered: Unmanaged memory load: [A1DDD0]
				object obj13 = obj12 / 0;
				// not recovered: Unmanaged memory load: [A1D9F4]
				obj2 = obj13 * 0;
			}
			Vector3 position2 = _3 + obj2;
			((Transform)obj).position = position2;
		}
	}

	[Token(Token = "0x60011F4")]
	[Address(RVA = "0x1A37C74", Offset = "0x1A33C74", Length = "0x33C")]
	private void _0024CZyywp(string _1, _0024VHFNzj _2, int _3, bool _4)
	{
		object obj8;
		Gun gun;
		if (_2 != null)
		{
			int[] array = _2._0024JYprTs;
			if (_2._0024JYprTs != null)
			{
				bool flag = array.Length < _3;
				object obj = !flag;
				object obj2 = array.Length - _3;
				bool flag2 = obj2 == null;
				object obj3 = ~obj;
				object obj4 = obj3 | flag2;
				if (obj4 != null)
				{
					goto IL_04fd;
				}
				object obj5 = _2._0024JYprTs + _3;
				_ = 4294967295L;
				// not recovered: Unmanaged memory load: [v206 @ X8_v6+20]
				int num = 0;
				bool flag3 = num == 0;
				object obj6 = !flag3;
				if (obj6 != null)
				{
					return;
				}
				object obj7 = 66646016;
				// not recovered: Unmanaged memory load: [3CD52E0]
				obj8 = 0;
				object obj9 = obj8;
				// not recovered: Unmanaged memory load: [v339 @ X8_v10+98]
				object obj10 = 0;
				if (!(UnityEngine.Object)obj10)
				{
					return;
				}
				object obj11 = obj8;
				// not recovered: Unmanaged memory load: [v355 @ X8_v14+98]
				object obj12 = 0;
				if (obj12 != null)
				{
					// not recovered: Unmanaged memory load: [v206 @ X8_v6+20]
					gun = ((Armory)obj12)._0024EQNKxJ(0);
					if (!gun)
					{
						return;
					}
					if ((object)gun != null)
					{
						if (gun._0024CsvEfN != _1)
						{
							return;
						}
						// not recovered: Unmanaged memory load: [v206 @ X8_v6+20]
						int num2 = (int)((nint)0 >> 9);
						bool flag4 = num2 < 80;
						object obj13 = !flag4;
						object obj14 = num2 - 80;
						bool flag5 = obj14 == null;
						object obj15 = !flag5;
						object obj16 = obj13 & obj15;
						if (Traitors._0024RNniif)
						{
							if (_4)
							{
								// not recovered: Unmanaged memory load: [v170 @ X24_v6+49D]
								bool flag6 = (nint)0 == 0;
								object obj17 = !flag6;
								if (obj17 == null)
								{
									_ = 1;
								}
								object obj18 = obj8;
								// not recovered: Unmanaged memory load: [v390 @ X8_v34+98]
								object obj19 = 0;
								bool flag7 = (UnityEngine.Object)obj19;
								bool flag8 = !flag7;
								object obj20 = !flag8;
								if (obj20 != null)
								{
									goto IL_0399;
								}
							}
							gun._0024lMBnxl(_1: true);
							if (_0024mTITOV != null)
							{
								bool flag9 = ((List<System.__Canon>)(object)_0024mTITOV).Contains((System.__Canon)(object)gun);
								bool flag10 = !flag9;
								object obj21 = !flag10;
								if (obj21 != null)
								{
									return;
								}
								if (_0024mTITOV != null)
								{
									// not recovered: Unmanaged memory load: [3CD5308]
									object obj22 = 0;
									// not recovered: Method not found @15D4C9C
									return;
								}
							}
						}
						else
						{
							bool flag11 = num2 < 81;
							object obj23 = !flag11;
							object obj24 = ~obj23;
							if (obj24 == null && _4)
							{
								goto IL_0399;
							}
							if (_4)
							{
								_0024zVErJi(gun);
								return;
							}
							// not recovered: Unmanaged memory load: [3CD7C18]
							object obj25 = 0;
							_0024grjrgW obj26 = new _0024grjrgW();
							if (obj26 != null)
							{
								object obj27 = obj26 + 16;
								obj27 = gun;
								// not recovered: Method not found @1833880
								object obj28 = obj26 + 24;
								obj28 = _1;
								// not recovered: Method not found @1833880
								float time = Time.time;
								float num3 = time;
								// not recovered: Unmanaged memory load: [A1D960]
								float num4 = num3 + 0f;
								if (_0024rRqqcO != null)
								{
									// not recovered: Unmanaged memory load: [3CD7C08]
									object obj29 = 0;
									// not recovered: Method not found @15D4C9C
									return;
								}
							}
						}
					}
				}
			}
		}
		goto IL_04ef;
		IL_0399:
		// not recovered: Unmanaged memory load: [v170 @ X24_v6+49D]
		bool flag12 = (nint)0 == 0;
		object obj30 = !flag12;
		if (obj30 == null)
		{
			_ = 1;
		}
		object obj31 = obj8;
		// not recovered: Unmanaged memory load: [v409 @ X8_v19+98]
		object obj32 = 0;
		if (obj32 != null)
		{
			((Armory)obj32)._0024xtDVgV(gun);
			return;
		}
		goto IL_04ef;
		IL_04ef:
		NullReferenceException ex = new NullReferenceException();
		goto IL_04fd;
		IL_04fd:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60011F5")]
	[Address(RVA = "0x1A258B4", Offset = "0x1A218B4", Length = "0x434")]
	public unsafe void _0024fnaqhd()
	{
		// not recovered: Unmanaged memory load: [3F8F86D]
		List<Gun> list = (List<Gun>)0;
		bool flag = _0024mTITOV == null;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
		List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)0;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD47C0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD7AD0]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CD48B0]
			object obj3 = 0;
			List<System.__Canon>.Enumerator enumerator3 = ((List<System.__Canon>)(object)_0024mTITOV).GetEnumerator();
			enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)0;
			object obj4 = (object)(&enumerator);
			object obj5 = 0;
			object obj6 = 0;
			List<System.__Canon>.Enumerator enumerator5 = default;
			List<System.__Canon>.Enumerator enumerator4 = enumerator5;
			UnityEngine.Object obj8 = default;
			UnityEngine.Object obj7 = obj8;
			UnityEngine.Object obj11;
			object obj20;
			UnityEngine.Object obj21;
			List<System.__Canon>.Enumerator enumerator7 = default;
			object obj27 = default;
			UnityEngine.Object obj14 = default;
			nint num;
			while (true)
			{
				object obj12;
				OutOfMemoryException ex;
				object obj13;
				UnityEngine.Object obj18;
				object obj19;
				NullReferenceException ex2;
				if (enumerator2.MoveNext())
				{
					bool flag2 = obj5 == null;
					object obj9 = !flag2;
					if (obj9 == null)
					{
						object obj10 = obj;
						// not recovered: Unmanaged memory load: [v339 @ X0_v76+DC]
						obj7 = (UnityEngine.Object)0;
						obj5 = 1;
					}
					if (!obj8)
					{
						continue;
					}
					bool flag3 = _0024npslQN == null;
					obj11 = null;
					enumerator2 = enumerator5;
					obj12 = 0;
					num = unchecked((nint)null);
					ex = (OutOfMemoryException)(&enumerator2);
					if (flag3)
					{
						goto IL_067a;
					}
					num = (nint)obj2;
					Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024npslQN).Values;
					bool flag4 = values == null;
					obj11 = null;
					enumerator2 = enumerator5;
					obj12 = 0;
					ex = (OutOfMemoryException)(&enumerator2);
					if (!flag4)
					{
						Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator6 = values.GetEnumerator();
						obj13 = obj6;
						obj7 = obj14;
						object obj15 = 0;
						while (enumerator.MoveNext())
						{
							if ((object)obj8 != null)
							{
								bool flag5 = obj13 == null;
								object obj16 = !flag5;
								if (obj16 == null)
								{
									object obj17 = obj3;
									// not recovered: Unmanaged memory load: [v789 @ X0_v73+DC]
									obj7 = (UnityEngine.Object)0;
									obj13 = 1;
								}
								UnityEngine.Object _ = obj14;
								// not recovered: Unmanaged memory load: [v286 @ stack_-A8_v2 (UnityEngine.Object)+204]
								bool flag6 = _0024CJNlhI((_0024VHFNzj)(object)_, 0);
								obj15 = flag6 | obj15;
								// not recovered: Unmanaged memory load: [v286 @ stack_-A8_v2 (UnityEngine.Object)+204]
								ex2 = (NullReferenceException)0;
								continue;
							}
							goto IL_0466;
						}
						// not recovered: Method not found @27B0764
						obj18 = null;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)enumerator7;
						enumerator7 = (List<System.__Canon>.Enumerator)obj4;
						obj11 = null;
						obj19 = (object)(&enumerator);
						enumerator2 = enumerator5;
						obj12 = 0;
						obj6 = obj13;
						enumerator4 = (List<System.__Canon>.Enumerator)obj4;
						num = unchecked((nint)null);
						ex = (OutOfMemoryException)(&enumerator2);
						goto IL_0698;
					}
					goto IL_06b6;
				}
				obj20 = 7;
				obj21 = obj14;
				obj11 = null;
				object obj22 = obj4;
				enumerator2 = enumerator5;
				obj12 = 0;
				ex = (OutOfMemoryException)(&enumerator2);
				goto IL_08bf;
				IL_0466:
				NullReferenceException ex3 = new NullReferenceException();
				UnityEngine.Object obj23 = null;
				enumerator7 = (List<System.__Canon>.Enumerator)obj4;
				obj11 = null;
				obj22 = obj13;
				enumerator2 = enumerator5;
				obj12 = 0;
				enumerator4 = (List<System.__Canon>.Enumerator)obj4;
				num = unchecked((nint)null);
				ex = (OutOfMemoryException)(&enumerator2);
				list = (List<Gun>)(object)obj7;
				goto IL_06fd;
				IL_08bf:
				object obj24 = obj12;
				goto IL_0a94;
				IL_067a:
				NullReferenceException ex4 = new NullReferenceException();
				obj18 = obj14;
				obj19 = obj4;
				goto IL_0698;
				IL_0a94:
				// not recovered: Method not found @277284C
				bool flag7 = obj24 == null;
				object obj25 = !flag7;
				if (obj25 == null)
				{
					bool flag8 = (object)obj11 == null;
					object obj26 = !flag8;
					OutOfMemoryException ex5 = ex;
					obj7 = obj11;
					if (obj26 == null)
					{
						break;
					}
				}
				else
				{
					OutOfMemoryException ex5 = new OutOfMemoryException();
				}
				// not recovered: Method not found @186C100
				num = unchecked((nint)null);
				// not recovered: Method not found @186C100
				obj14 = obj21;
				obj4 = obj22;
				goto IL_067a;
				IL_06b6:
				NullReferenceException ex6 = new NullReferenceException();
				obj23 = obj14;
				obj22 = obj4;
				NullReferenceException ex7 = new NullReferenceException();
				ex3 = new NullReferenceException();
				list = (List<Gun>)(object)obj7;
				goto IL_06fd;
				IL_06fd:
				ex2 = ex3;
				IntPtr intPtr = num;
				obj14 = obj23;
				obj8 = obj11;
				// not recovered: Method not found @15D4D00
				if (intPtr == (IntPtr)2)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					obj20 = 0;
					obj21 = obj14;
					obj11 = (UnityEngine.Object)1;
					obj7 = (UnityEngine.Object)1;
					goto IL_08bf;
				}
				if (intPtr == (IntPtr)1)
				{
					// not recovered: Method not found @3AE3D70
					obj24 = obj27;
					// not recovered: Method not found @3AE3D80
					obj20 = 0;
					obj21 = obj14;
					obj11 = obj8;
					obj12 = obj27;
					obj7 = (UnityEngine.Object)(object)list;
					goto IL_0a94;
				}
				// not recovered: Method not found @15D4A5C
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
				IL_0698:
				OutOfMemoryException ex8 = new OutOfMemoryException();
				obj14 = obj18;
				obj4 = obj19;
				goto IL_06b6;
			}
			if ((nint)obj20 != 7)
			{
				bool flag9 = obj20 == null;
				object obj28 = !flag9;
				if (obj28 != null)
				{
					return;
				}
			}
			list = _0024mTITOV;
			bool flag10 = _0024mTITOV == null;
			obj14 = obj21;
			obj8 = obj11;
			num = unchecked((nint)null);
			if (!flag10)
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
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x60011F6")]
	[Address(RVA = "0x1A39FB4", Offset = "0x1A35FB4", Length = "0x224")]
	public static void _0024phFFAo(Gun _1)
	{
		if (!_1)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v179 @ X0_v11+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [v183 @ X20_v6 (UnityEngine.Object)+58]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v183 @ X20_v6 (UnityEngine.Object)+58]
					bool flag = ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)_1);
					// not recovered: Unmanaged memory load: [v183 @ X20_v6 (UnityEngine.Object)+60]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v183 @ X20_v6 (UnityEngine.Object)+60]
						bool flag2 = ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)_1);
						// not recovered: Unmanaged memory load: [v183 @ X20_v6 (UnityEngine.Object)+98]
						if (!(UnityEngine.Object)0)
						{
							goto IL_0319;
						}
						if ((object)_1 != null)
						{
							int num = (int)(_1._0024QSylLy & 0x80000000L);
							bool flag3 = num == 0;
							object obj5 = !flag3;
							if (obj5 != null)
							{
								goto IL_0319;
							}
							// not recovered: Unmanaged memory load: [v183 @ X20_v6 (UnityEngine.Object)+90]
							if ((nint)0 != 0)
							{
								_ = 24;
								// not recovered: Unmanaged memory load: [v183 @ X20_v6 (UnityEngine.Object)+90]
								if ((nint)0 != 0)
								{
									_ = _1._0024QSylLy;
									// not recovered: Unmanaged memory load: [v183 @ X20_v6 (UnityEngine.Object)+90]
									object obj6 = 0;
									// not recovered: Unmanaged memory load: [v183 @ X20_v6 (UnityEngine.Object)+90]
									if ((nint)0 != 0)
									{
										// not recovered: Unmanaged memory load: [v214 @ X8_v26+18]
										bool flag4 = (nint)0 < (nint)2;
										object obj7 = !flag4;
										// not recovered: Unmanaged memory load: [v214 @ X8_v26+18]
										object obj8 = -2;
										bool flag5 = obj8 == null;
										object obj9 = ~obj7;
										object obj10 = obj9 | flag5;
										if (obj10 != null)
										{
											goto IL_0300;
										}
										int num2 = _1._0024QSylLy >> 8;
										// not recovered: Unmanaged memory load: [v183 @ X20_v6 (UnityEngine.Object)+98]
										if ((nint)0 != 0)
										{
											// not recovered: Unmanaged memory load: [v183 @ X20_v6 (UnityEngine.Object)+98]
											nint num3 = 0;
											// not recovered: Unmanaged memory load: [v183 @ X20_v6 (UnityEngine.Object)+90]
											((PlayerNetwork)num3)._0024JyIUcS((byte[])0, 3, _3: true);
											goto IL_0319;
										}
									}
								}
							}
						}
					}
				}
			}
			goto IL_02f2;
		}
		goto IL_0319;
		IL_02f2:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0300;
		IL_0319:
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj11 = 0;
		object obj12 = obj11;
		// not recovered: Unmanaged memory load: [v266 @ X8_v15+98]
		object obj13 = 0;
		if (!(UnityEngine.Object)obj13)
		{
			return;
		}
		object obj14 = obj11;
		// not recovered: Unmanaged memory load: [v288 @ X8_v19+98]
		object obj15 = 0;
		if (obj15 != null)
		{
			((Armory)obj15)._0024xtDVgV(_1);
			return;
		}
		goto IL_02f2;
		IL_0300:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60011F7")]
	[Address(RVA = "0x1A309A4", Offset = "0x1A2C9A4", Length = "0x2A0")]
	private void _0024pLEzxC(string _1, int _2)
	{
		bool flag = _0024npslQN == null;
		System.__Canon value = null;
		string text = _1;
		int num = _2;
		if (!flag)
		{
			bool flag2 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024npslQN).TryGetValue((System.__Canon)(object)_1, out value);
			bool flag3 = !flag2;
			text = _1;
			num = _2;
			if (flag3)
			{
				goto IL_0828;
			}
			object obj = 1;
			object obj2 = 0;
			while (true)
			{
				bool flag4 = value == null;
				System.__Canon _Canon = value;
				object obj3 = obj;
				text = _1;
				num = _2;
				if (flag4)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v162 @ stack_-38_v3 (System.__Canon)+18]
				obj3 = 0;
				// not recovered: Unmanaged memory load: [v162 @ stack_-38_v3 (System.__Canon)+18]
				bool flag5 = (nint)0 == 0;
				_Canon = value;
				text = _1;
				num = _2;
				if (flag5)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v144 @ X11_v1+18]
				_Canon = (System.__Canon)0;
				object obj4 = obj2;
				// not recovered: Unmanaged memory load: [v144 @ X11_v1+18]
				bool flag6 = (nint)obj4 < 0;
				object obj5 = !flag6;
				if (obj5 == null)
				{
					// not recovered: Unmanaged memory load: [v162 @ stack_-38_v3 (System.__Canon)+18]
					object obj6 = 0 + obj2;
					object obj7 = obj6 + 32;
					bool flag7 = (nint)obj7 < _2;
					object obj8 = !flag7;
					object obj9 = obj7 - _2;
					bool flag8 = (nint)obj9 < 0;
					bool flag9 = obj9 == null;
					int num2 = obj7 ^ _2;
					object obj10 = obj7 ^ obj9;
					int num3 = num2 & obj10;
					bool flag10 = num3 < 0;
					bool flag11 = (nint)obj7 != _2;
					if (!flag11)
					{
						obj7 = 4294967295L;
					}
					object obj11 = obj & 1;
					bool flag12 = obj11 == null;
					object obj12 = !flag12;
					obj = 0;
					obj2 = 1;
					if (obj12 != null)
					{
						continue;
					}
					bool flag13 = value == null;
					obj3 = 0;
					text = _1;
					num = _2;
					if (flag13)
					{
						break;
					}
					bool flag14 = flag11;
					bool flag15 = flag10;
					int num4 = num3;
					object obj13 = obj10;
					int num5 = num2;
					bool flag16 = flag9;
					bool flag17 = flag8;
					object obj14 = obj9;
					object obj15 = obj8;
					System.__Canon _Canon2 = _Canon;
					object obj16 = 0;
					System.__Canon _Canon3 = value;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v190 @ X8_v31 (System.__Canon)+E8]
						obj3 = 0;
						// not recovered: Unmanaged memory load: [v190 @ X8_v31 (System.__Canon)+E8]
						bool flag18 = (nint)0 == 0;
						flag11 = flag14;
						flag10 = flag15;
						num3 = num4;
						obj10 = obj13;
						num2 = num5;
						flag9 = flag16;
						flag8 = flag17;
						obj9 = obj14;
						obj8 = obj15;
						_Canon = _Canon2;
						text = _1;
						num = _2;
						if (flag18)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v144 @ X11_v1+18]
						_Canon = (System.__Canon)0;
						object obj17 = obj16;
						// not recovered: Unmanaged memory load: [v144 @ X11_v1+18]
						bool flag19 = (nint)obj17 < 0;
						obj8 = !flag19;
						object obj18 = obj16;
						// not recovered: Unmanaged memory load: [v144 @ X11_v1+18]
						obj9 = obj18 - 0;
						flag8 = (nint)obj9 < 0;
						flag9 = obj9 == null;
						object obj19 = obj16;
						// not recovered: Unmanaged memory load: [v144 @ X11_v1+18]
						num2 = obj19 ^ 0;
						obj10 = obj16 ^ obj9;
						num3 = num2 & obj10;
						flag10 = num3 < 0;
						object obj20 = obj16;
						// not recovered: Unmanaged memory load: [v144 @ X11_v1+18]
						flag11 = (nint)obj20 >= 0;
						text = _1;
						num = _2;
						if (!flag11)
						{
							object obj21 = obj16;
							// not recovered: Unmanaged memory load: [v144 @ X11_v1+18]
							bool flag20 = (nint)obj21 < 0;
							object obj22 = !flag20;
							if (obj22 == null)
							{
								obj3 += obj16;
								// not recovered: Unmanaged memory load: [v144 @ X11_v1+20]
								_Canon = (System.__Canon)0;
								// not recovered: Unmanaged memory load: [v144 @ X11_v1+20]
								bool flag21 = (nint)0 < (nint)_2;
								obj8 = !flag21;
								// not recovered: Unmanaged memory load: [v144 @ X11_v1+20]
								obj9 = -_2;
								flag8 = (nint)obj9 < 0;
								flag9 = obj9 == null;
								// not recovered: Unmanaged memory load: [v144 @ X11_v1+20]
								num2 = (int)((nint)0 ^ (nint)_2);
								// not recovered: Unmanaged memory load: [v144 @ X11_v1+20]
								obj10 = 0 ^ obj9;
								num3 = num2 & obj10;
								flag10 = num3 < 0;
								// not recovered: Unmanaged memory load: [v144 @ X11_v1+20]
								flag11 = (nint)0 != _2;
								if (!flag11)
								{
									_ = 4294967295L;
									_Canon3 = value;
								}
								obj16++;
								bool flag22 = _Canon3 == null;
								object obj23 = !flag22;
								text = _1;
								num = _2;
								flag14 = flag11;
								flag15 = flag10;
								num4 = num3;
								obj13 = obj10;
								num5 = num2;
								flag16 = flag9;
								flag17 = flag8;
								obj14 = obj9;
								obj15 = obj8;
								_Canon2 = _Canon;
								if (obj23 == null)
								{
									break;
								}
								continue;
							}
							goto IL_070c;
						}
						goto IL_0828;
					}
					break;
				}
				goto IL_070c;
				IL_070c:
				throw new IndexOutOfRangeException();
			}
		}
		goto IL_0459;
		IL_0828:
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj24 = 0;
		object obj25 = obj24;
		// not recovered: Unmanaged memory load: [v244 @ X8_v6+98]
		object obj26 = 0;
		Gun gun;
		if (!(UnityEngine.Object)obj26)
		{
			bool flag23 = (UnityEngine.Object)null;
			bool flag24 = !flag23;
			object obj27 = !flag24;
			if (obj27 == null)
			{
				return;
			}
		}
		else
		{
			object obj28 = obj24;
			// not recovered: Unmanaged memory load: [v303 @ X8_v11+98]
			object obj29 = 0;
			if (obj29 != null)
			{
				gun = ((Armory)obj29)._0024EQNKxJ(num);
				if (!gun)
				{
					return;
				}
				bool flag25 = (object)gun == null;
				num = (int)gun;
				if (!flag25)
				{
					bool flag26 = gun._0024BJlIFZ;
					bool flag27 = !flag26;
					object obj30 = !flag27;
					if (obj30 != null)
					{
						return;
					}
					// not recovered: Unmanaged memory load: [v309 @ X0_v14 (Gun)+219]
					bool flag28 = (nint)0 == 0;
					object obj31 = !flag28;
					if (obj31 != null)
					{
						return;
					}
					// not recovered: Unmanaged memory load: [v309 @ X0_v14 (Gun)+208]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v309 @ X0_v14 (Gun)+208]
						bool flag29 = (string)0 != text;
						bool flag30 = !flag29;
						object obj32 = !flag30;
						if (obj32 != null)
						{
							return;
						}
						// not recovered: Unmanaged memory load: [v309 @ X0_v14 (Gun)+208]
						bool flag31 = (nint)0 == 0;
						object obj33 = !flag31;
						if (obj33 != null)
						{
							goto IL_063c;
						}
					}
					// not recovered: Unmanaged memory load: [v309 @ X0_v14 (Gun)+210]
					bool flag32 = (string)0 != text;
					bool flag33 = !flag32;
					object obj34 = !flag33;
					if (obj34 == null)
					{
						goto IL_063c;
					}
					return;
				}
			}
		}
		goto IL_0459;
		IL_0459:
		throw new NullReferenceException();
		IL_063c:
		bool flag34 = _0024zIalfZ == null;
		num = (int)gun;
		if (!flag34)
		{
			// not recovered: Unmanaged memory load: [3CD7BC8]
			text = (string)0;
			bool flag35 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024zIalfZ).Remove((System.__Canon)(object)gun);
			bool flag36 = _0024QSBBUj == null;
			num = (int)gun;
			if (!flag36)
			{
				bool flag37 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024QSBBUj).Remove((System.__Canon)(object)gun);
				object obj35 = obj24;
				// not recovered: Unmanaged memory load: [v409 @ X8_v17+98]
				object obj36 = 0;
				bool flag38 = obj36 == null;
				num = (int)gun;
				if (!flag38)
				{
					((Armory)obj36)._0024xtDVgV(gun);
					return;
				}
			}
		}
		goto IL_0459;
	}

	[Token(Token = "0x60011F8")]
	[Address(RVA = "0x1A39DA8", Offset = "0x1A35DA8", Length = "0x160")]
	private void _0024zVErJi(Gun _1)
	{
		if ((object)_1 != null)
		{
			object obj = _1 + 520;
			_1._0024CsvEfN = null;
			// not recovered: Method not found @1833880
			_1._0024CDvhrV = false;
			_1._0024lMBnxl(_1: false);
			_1._0024hoTFwO();
			if (_0024QSBBUj != null)
			{
				// not recovered: Unmanaged memory load: [3CD5398]
				object obj2 = 0;
				bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024QSBBUj).Remove((System.__Canon)(object)_1);
				// not recovered: Method not found @1E46280
				object obj3 = default;
				if (obj3 != null)
				{
					// not recovered: Unmanaged memory load: [v98 @ X0_v13+18]
					object obj4 = 0;
					// not recovered: Unmanaged memory load: [v98 @ X0_v13+18]
					if ((nint)0 >= (nint)1)
					{
						object obj5 = obj3 + 32;
						object obj6 = 0;
						while (true)
						{
							bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
							object obj7 = !flag2;
							if (obj7 != null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v48 @ X22_v6+v115 @ X21_v8*8]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v48 @ X22_v6+v115 @ X21_v8*8]
								((Collider)0).enabled = true;
								// not recovered: Unmanaged memory load: [v98 @ X0_v13+18]
								obj4 = 0;
								obj6++;
								object obj8 = obj6;
								// not recovered: Unmanaged memory load: [v98 @ X0_v13+18]
								if ((nint)obj8 < 0)
								{
									continue;
								}
								goto IL_0193;
							}
							goto IL_01f9;
						}
						goto IL_0207;
					}
					goto IL_0193;
				}
			}
		}
		goto IL_01f9;
		IL_0207:
		throw new IndexOutOfRangeException();
		IL_0193:
		if ((bool)_1._0024iVIMjA)
		{
			if ((object)_1._0024iVIMjA != null)
			{
				_1._0024iVIMjA.isKinematic = false;
				return;
			}
			goto IL_01f9;
		}
		return;
		IL_01f9:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0207;
	}

	[Token(Token = "0x60011F9")]
	[Address(RVA = "0x1A39120", Offset = "0x1A35120", Length = "0x214")]
	private void _0024VaKCaA()
	{
		List<_0024grjrgW> list = _0024rRqqcO;
		int num = list._size;
		if (list._size < 1)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj3 = 0;
		object obj4 = 0;
		object obj5 = 0;
		do
		{
			num--;
			System.__Canon _Canon = ((List<System.__Canon>)(object)_0024rRqqcO)[num];
			bool flag = obj4 == null;
			object obj6 = !flag;
			if (obj6 == null)
			{
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v272 @ X0_v37+DC]
				list = (List<_0024grjrgW>)0;
				obj4 = 1;
			}
			// not recovered: Unmanaged memory load: [v151 @ X0_v7 (System.__Canon)+10]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [v151 @ X0_v7 (System.__Canon)+10]
				list = (List<_0024grjrgW>)0;
				// not recovered: Unmanaged memory load: [v225 @ X8_v8 (System.Collections.Generic.List`1<WarNet+$grjrgW>)+208]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v151 @ X0_v7 (System.__Canon)+18]
				if (!((string)num2 != (string)0))
				{
					float time = Time.time;
					// not recovered: Unmanaged memory load: [v151 @ X0_v7 (System.__Canon)+20]
					if (time < 0f)
					{
						continue;
					}
					((List<System.__Canon>)(object)_0024rRqqcO).RemoveAt(num);
					// not recovered: Unmanaged memory load: [v151 @ X0_v7 (System.__Canon)+18]
					_0024VHFNzj _ = _0024OCqdvU((string)0);
					// not recovered: Unmanaged memory load: [v151 @ X0_v7 (System.__Canon)+10]
					list = (List<_0024grjrgW>)0;
					bool flag2 = obj5 == null;
					object obj8 = !flag2;
					if (obj8 == null)
					{
						object obj9 = obj2;
						// not recovered: Unmanaged memory load: [v319 @ X0_v34+DC]
						list = (List<_0024grjrgW>)0;
						obj5 = 1;
					}
					// not recovered: Unmanaged memory load: [v225 @ X8_v8 (System.Collections.Generic.List`1<WarNet+$grjrgW>)+204]
					bool flag3 = _0024CJNlhI(_, 0);
					bool flag4 = !flag3;
					object obj10 = !flag4;
					if (obj10 != null)
					{
						continue;
					}
					// not recovered: Unmanaged memory load: [v151 @ X0_v7 (System.__Canon)+24]
					list = (List<_0024grjrgW>)0;
					// not recovered: Unmanaged memory load: [v151 @ X0_v7 (System.__Canon)+24]
					if ((nint)0 != 0)
					{
						object obj11 = obj3;
						// not recovered: Unmanaged memory load: [v346 @ X8_v17+98]
						list = (List<_0024grjrgW>)0;
						if ((bool)(UnityEngine.Object)(object)list)
						{
							object obj12 = obj3;
							// not recovered: Unmanaged memory load: [v357 @ X8_v21+98]
							list = (List<_0024grjrgW>)0;
							List<_0024grjrgW> list2 = list;
							// not recovered: Unmanaged memory load: [v151 @ X0_v7 (System.__Canon)+10]
							((Armory)(object)list2)._0024xtDVgV((Gun)0);
							continue;
						}
					}
					// not recovered: Unmanaged memory load: [v151 @ X0_v7 (System.__Canon)+10]
					_0024zVErJi((Gun)0);
					continue;
				}
			}
			((List<System.__Canon>)(object)_0024rRqqcO).RemoveAt(num);
		}
		while (num > 0);
	}

	[Token(Token = "0x60011FA")]
	[Address(RVA = "0x1A39334", Offset = "0x1A35334", Length = "0x4F4")]
	private unsafe void _0024CjEVEH(float _1)
	{
		bool flag = _0024QSBBUj == null;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		Vector3 vector = (Vector3)0;
		float num = _1;
		object obj4 = default;
		double num4;
		Quaternion quaternion2 = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = default;
		Quaternion quaternion3;
		object obj14 = default;
		NullReferenceException ex = default;
		Quaternion quaternion5;
		nint num3 = default;
		NullReferenceException ex2;
		if (!flag)
		{
			// not recovered: Method not found @26BEC84
			object obj = default;
			if (obj == null)
			{
				return;
			}
			float num2 = _1 * -14f;
			// not recovered: Method not found @3AE3DA0
			List<Gun> list = _0024HthLYR;
			bool flag2 = _0024HthLYR == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			vector = (Vector3)num2;
			num3 = unchecked((nint)null);
			num = _1;
			if (!flag2)
			{
				int size = list._size;
				int version = list._version + 1;
				list._size = 0;
				list._version = version;
				bool flag3 = list._size < 1;
				num3 = unchecked((nint)null);
				if (!flag3)
				{
					Array.Clear(list._items, 0, list._size);
					num3 = unchecked((nint)null);
				}
				bool flag4 = _0024QSBBUj == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				vector = (Vector3)num2;
				num = num2;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [3CD47C0]
					object obj2 = 0;
					// not recovered: Unmanaged memory load: [3CD5308]
					object obj3 = 0;
					// not recovered: Unmanaged memory load: [3CD7BC8]
					obj4 = 0;
					num4 = 1.0 - (double)num2;
					Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024QSBBUj).GetEnumerator();
					double num5 = num4 - 1.0;
					bool flag5 = num5 < 0.0;
					bool flag6 = num5 == 0.0;
					object obj5 = num4 ^ 1.0;
					object obj6 = num4 ^ num5;
					object obj7 = obj5 & obj6;
					bool flag7 = (nint)obj7 < 0;
					bool flag8 = flag5 == flag7;
					object obj8 = !flag6;
					object obj9 = flag8 & obj8;
					object obj10 = ~obj9;
					double num6 = ((obj10 != null) ? num4 : 1.0);
					double num7;
					double num8;
					object obj11;
					Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3;
					double num9;
					if (num4 < 0.0)
					{
						num7 = 0.0;
						num8 = 9.0;
						obj11 = 0;
						Quaternion quaternion = quaternion2;
						enumerator3 = enumerator4;
						num9 = 0.0;
						vector = (Vector3)num6;
						System.__Canon[] array = (System.__Canon[])(&enumerator);
					}
					else
					{
						num7 = num6;
						num8 = 9.0;
						obj11 = 0;
						Quaternion quaternion = quaternion2;
						enumerator3 = enumerator4;
						num9 = 0.0;
						vector = (Vector3)num6;
						System.__Canon[] array = (System.__Canon[])(&enumerator);
					}
					object obj15 = default;
					Quaternion a = default;
					Quaternion b = default;
					while (enumerator.MoveNext())
					{
						bool flag9 = obj11 == null;
						object obj12 = !flag9;
						if (obj12 == null)
						{
							object obj13 = obj2;
							// not recovered: Unmanaged memory load: [v747 @ X0_v73+DC]
							System.__Canon[] array = (System.__Canon[])0;
							obj11 = 1;
						}
						bool flag10 = (UnityEngine.Object)quaternion2;
						bool flag11 = !flag10;
						num3 = unchecked((nint)null);
						if (!flag11)
						{
							bool flag12 = quaternion2 == (Quaternion)(object)0;
							quaternion3 = (Quaternion)0;
							enumerator = enumerator4;
							obj14 = 0;
							ex = (NullReferenceException)(&enumerator);
							num3 = unchecked((nint)null);
							if (flag12)
							{
								goto IL_0a68;
							}
							bool flag13 = ((Gun)quaternion2)._0024RDPaOs;
							bool flag14 = !flag13;
							num3 = unchecked((nint)null);
							if (flag14)
							{
								Transform transform = ((Component)quaternion2).transform;
								bool flag15 = (object)transform == null;
								quaternion3 = (Quaternion)0;
								enumerator = enumerator4;
								obj14 = 0;
								ex = (NullReferenceException)(&enumerator);
								num3 = unchecked((nint)null);
								num = (float)num4;
								if (!flag15)
								{
									Vector3 position = transform.position;
									bool flag16 = obj15 == null;
									quaternion3 = (Quaternion)0;
									enumerator = enumerator4;
									obj14 = 0;
									ex = (NullReferenceException)(&enumerator);
									num3 = unchecked((nint)null);
									num = (float)num4;
									if (!flag16)
									{
										Vector3 vector2 = vector;
										// not recovered: Unmanaged memory load: [v734 @ stack_-C8+10]
										object obj16 = vector2 - 0;
										double num10 = num9;
										// not recovered: Unmanaged memory load: [v734 @ stack_-C8+14]
										double num11 = num10 - 0.0;
										Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator5 = enumerator3;
										// not recovered: Unmanaged memory load: [v734 @ stack_-C8+18]
										object obj17 = enumerator5 - 0;
										object obj18 = obj16 * obj16;
										double num12 = num11 * num11;
										object obj19 = obj17 * obj17;
										double num13 = (double)obj18 + num12;
										double num14 = num13 + (double)obj19;
										double num16;
										Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator6;
										double num15;
										Quaternion quaternion;
										if (num14 > num8)
										{
											// not recovered: Unmanaged memory load: [v734 @ stack_-C8+1C]
											quaternion = (Quaternion)0;
											// not recovered: Unmanaged memory load: [v734 @ stack_-C8+20]
											num15 = 0.0;
											// not recovered: Unmanaged memory load: [v734 @ stack_-C8+24]
											enumerator6 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
											// not recovered: Unmanaged memory load: [v734 @ stack_-C8+28]
											num16 = 0.0;
											// not recovered: Unmanaged memory load: [v734 @ stack_-C8+10]
											nint num17 = 0;
											// not recovered: Unmanaged memory load: [v734 @ stack_-C8+1C]
											transform.SetPositionAndRotation((Vector3)num17, (Quaternion)0);
											// not recovered: Unmanaged memory load: [v734 @ stack_-C8+18]
											enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
											// not recovered: Unmanaged memory load: [v734 @ stack_-C8+14]
											num9 = 0.0;
											// not recovered: Unmanaged memory load: [v734 @ stack_-C8+10]
											vector = (Vector3)0;
											continue;
										}
										Vector3 position2 = transform.position;
										Quaternion rotation = transform.rotation;
										Quaternion quaternion4 = Quaternion.Internal_Slerp(in a, in b, (float)num4);
										// not recovered: Unmanaged memory load: [v734 @ stack_-C8+10]
										nint num18 = 0;
										// not recovered: Unmanaged memory load: [v734 @ stack_-C8+10]
										object obj20 = num18 - 0;
										// not recovered: Unmanaged memory load: [v734 @ stack_-C8+14]
										double num19 = 0.0;
										// not recovered: Unmanaged memory load: [v734 @ stack_-C8+14]
										double num20 = num19 - 0.0;
										// not recovered: Unmanaged memory load: [v734 @ stack_-C8+18]
										nint num21 = 0;
										// not recovered: Unmanaged memory load: [v734 @ stack_-C8+18]
										object obj21 = num21 - 0;
										double num22 = (double)obj20 * num7;
										double num23 = num20 * num7;
										double num24 = (double)obj21 * num7;
										// not recovered: Unmanaged memory load: [v734 @ stack_-C8+10]
										vector = (Vector3)(0 + num22);
										// not recovered: Unmanaged memory load: [v734 @ stack_-C8+14]
										num9 = 0.0 + num23;
										// not recovered: Unmanaged memory load: [v734 @ stack_-C8+18]
										enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)(0 + num24);
										transform.SetPositionAndRotation(vector, (Quaternion)num4);
										// not recovered: Unmanaged memory load: [v734 @ stack_-C8+1C]
										b = (Quaternion)0;
										// not recovered: Unmanaged memory load: [v734 @ stack_-C8+10]
										a = (Quaternion)0;
										num16 = num14;
										// not recovered: Unmanaged memory load: [v734 @ stack_-C8+18]
										enumerator6 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
										// not recovered: Unmanaged memory load: [v734 @ stack_-C8+14]
										num15 = 0.0;
										num8 = 9.0;
										quaternion = (Quaternion)num4;
										size = 0;
										continue;
									}
									goto IL_0a8c;
								}
								goto IL_0a9a;
							}
						}
						List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024HthLYR;
						if (_0024HthLYR != null)
						{
							System.__Canon[] array = list2._items;
							version = (int)obj3;
							int version2 = list2._version + 1;
							list2._version = version2;
							if (list2._items != null)
							{
								version2 = list2._size;
								bool flag17 = list2._size < array.Length;
								object obj22 = !flag17;
								if (obj22 == null)
								{
									int size2 = list2._size + 1;
									list2._size = size2;
									version = array.Length;
									bool flag18 = list2._size < array.Length;
									object obj23 = !flag18;
									quaternion3 = (Quaternion)0;
									enumerator = enumerator4;
									obj14 = 0;
									ex = (NullReferenceException)(&enumerator);
									if (obj23 == null)
									{
										object obj24 = array + list2._size;
										object obj25 = obj24 + 32;
										obj25 = quaternion2;
										// not recovered: Method not found @1833880
										continue;
									}
									goto IL_0a76;
								}
								// not recovered: Unmanaged memory load: [v992 @ X9_v4 (System.Int32)+38]
								array = (System.__Canon[])0;
								size = (int)array[7];
								((List<System.__Canon>)(object)_0024HthLYR).AddWithResize((System.__Canon)quaternion2);
								continue;
							}
						}
						goto IL_0a2a;
					}
					// not recovered: Method not found @27AFA94
					quaternion5 = (Quaternion)0;
					enumerator = enumerator4;
					obj14 = 0;
					ex = (NullReferenceException)(&enumerator);
					num3 = unchecked((nint)null);
					ex2 = (NullReferenceException)(&enumerator);
					num = (float)num4;
					goto IL_0925;
				}
			}
		}
		goto IL_0ab0;
		IL_0a76:
		IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
		num = (float)num4;
		goto IL_0a8c;
		IL_0a8c:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_0a9a;
		IL_0a2a:
		NullReferenceException ex5 = new NullReferenceException();
		quaternion3 = (Quaternion)0;
		enumerator = enumerator4;
		obj14 = 0;
		ex = (NullReferenceException)(&enumerator);
		goto IL_0a5a;
		IL_0bb4:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0ab0:
		ex2 = new NullReferenceException();
		goto IL_0abe;
		IL_0a68:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0a76;
		IL_0a9a:
		NullReferenceException ex7 = new NullReferenceException();
		quaternion2 = quaternion3;
		goto IL_0ab0;
		IL_0abe:
		// not recovered: Method not found @186C100
		object obj26;
		if (num3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			quaternion2 = (Quaternion)1;
			obj26 = obj14;
		}
		else
		{
			if (num3 != 1)
			{
				goto IL_0bb4;
			}
			// not recovered: Method not found @3AE3D70
			object obj27 = default;
			obj26 = obj27;
			// not recovered: Method not found @3AE3D80
			obj14 = obj27;
		}
		// not recovered: Method not found @27AFA94
		bool flag19 = obj26 == null;
		quaternion5 = quaternion2;
		num3 = unchecked((nint)null);
		ex2 = ex;
		if (flag19)
		{
			goto IL_0925;
		}
		OutOfMemoryException ex8 = new OutOfMemoryException();
		num3 = unchecked((nint)null);
		goto IL_0bb4;
		IL_0a5a:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_0a68;
		IL_0925:
		bool flag20 = quaternion5 == (Quaternion)(object)0;
		object obj28 = !flag20;
		quaternion2 = quaternion5;
		if (obj28 == null)
		{
			bool flag21 = _0024HthLYR == null;
			quaternion2 = quaternion5;
			if (flag21)
			{
				goto IL_0ab0;
			}
			List<System.__Canon>.Enumerator enumerator7 = ((List<System.__Canon>)(object)_0024HthLYR).GetEnumerator();
			List<System.__Canon>.Enumerator enumerator8 = default;
			while (enumerator8.MoveNext())
			{
				bool flag22 = _0024QSBBUj == null;
				quaternion3 = (Quaternion)0;
				obj14 = 0;
				ex = (NullReferenceException)(&enumerator8);
				num3 = unchecked((nint)null);
				num4 = num;
				if (!flag22)
				{
					int size = (int)obj4;
					bool flag23 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024QSBBUj).Remove((System.__Canon)null);
					continue;
				}
				goto IL_0a5a;
			}
			// not recovered: Method not found @277284C
			quaternion2 = (Quaternion)0;
			obj14 = 0;
			ex = (NullReferenceException)(&enumerator8);
			num3 = unchecked((nint)null);
			ex2 = (NullReferenceException)(&enumerator8);
		}
		goto IL_0abe;
	}

	[Token(Token = "0x60011FB")]
	[Address(RVA = "0x1A39828", Offset = "0x1A35828", Length = "0x580")]
	private unsafe void _0024zJgTYI()
	{
		if (!_0024VJkRuc)
		{
			return;
		}
		bool flag = _0024zIalfZ == null;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		string text = null;
		UnityEngine.Object obj4 = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = default;
		UnityEngine.Object obj5;
		object obj6 = default;
		NullReferenceException ex = default;
		UnityEngine.Object obj8;
		object obj24;
		NullReferenceException ex2;
		if (!flag)
		{
			// not recovered: Method not found @26BEC84
			object obj = default;
			if (obj == null)
			{
				return;
			}
			float time = Time.time;
			bool flag2 = time < _0024ukkElC;
			float num = time;
			if (!flag2)
			{
				float time2 = Time.time;
				// not recovered: Unmanaged memory load: [A1DA14]
				UnityEngine.Object obj2 = (UnityEngine.Object)0;
				float num2 = time2;
				// not recovered: Unmanaged memory load: [A1DA14]
				num = (_0024ukkElC = num2 + 0f);
			}
			List<Gun> list = _0024HthLYR;
			bool flag3 = _0024HthLYR == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num;
			text = null;
			if (!flag3)
			{
				int size = list._size;
				int version = list._version + 1;
				list._size = 0;
				list._version = version;
				bool flag4 = list._size < 1;
				int num3 = 0;
				if (!flag4)
				{
					Array.Clear(list._items, 0, list._size);
					bool flag5 = false;
					num3 = 0;
				}
				bool flag6 = _0024zIalfZ == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num;
				text = (string)num3;
				if (!flag6)
				{
					Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024zIalfZ).GetEnumerator();
					// not recovered: Unmanaged memory load: [3CD5308]
					object obj3 = 0;
					UnityEngine.Object obj2 = obj4;
					enumerator2 = enumerator4;
					object obj13 = default;
					object obj17 = default;
					while (enumerator.MoveNext())
					{
						bool flag7 = obj4;
						bool flag8 = !flag7;
						text = null;
						if (!flag8)
						{
							bool flag9 = (object)obj4 == null;
							obj5 = null;
							enumerator = enumerator4;
							obj6 = 0;
							ex = (NullReferenceException)(&enumerator);
							text = null;
							if (flag9)
							{
								goto IL_0aa7;
							}
							bool flag10 = ((Gun)obj4)._0024RDPaOs;
							bool flag11 = !flag10;
							object obj7 = !flag11;
							text = null;
							if (obj7 == null)
							{
								string text2 = _0024IVYkWz;
								// not recovered: Unmanaged memory load: [v215 @ stack_-D0_v11 (UnityEngine.Object)+210]
								bool flag12 = (string)0 != text2;
								bool flag13 = !flag12;
								size = 0;
								text = text2;
								if (flag13)
								{
									// not recovered: Unmanaged memory load: [v215 @ stack_-D0_v11 (UnityEngine.Object)+2B0]
									bool flag14 = (UnityEngine.Object)0;
									bool flag15 = !flag14;
									text = null;
									if (!flag15)
									{
										// not recovered: Unmanaged memory load: [v215 @ stack_-D0_v11 (UnityEngine.Object)+2B0]
										bool flag16 = (nint)0 == 0;
										obj8 = null;
										enumerator = enumerator4;
										obj6 = 0;
										ex = (NullReferenceException)(&enumerator);
										size = 0;
										text = null;
										if (flag16)
										{
											goto IL_0aef;
										}
										// not recovered: Unmanaged memory load: [v215 @ stack_-D0_v11 (UnityEngine.Object)+2B0]
										bool isKinematic = ((Rigidbody)0).isKinematic;
										bool flag17 = !isKinematic;
										text = null;
										if (flag17)
										{
											// not recovered: Unmanaged memory load: [v215 @ stack_-D0_v11 (UnityEngine.Object)+2B0]
											Vector3 linearVelocity = ((Rigidbody)0).linearVelocity;
											object obj9 = enumerator2 * enumerator2;
											object obj10 = (object)obj2 * (object)obj2;
											object obj11 = obj9 + obj10;
											UnityEngine.Object obj12 = (UnityEngine.Object)(obj13 * obj13);
											Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator5 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)((object)obj12 + obj11);
											Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator6 = enumerator5;
											// not recovered: Unmanaged memory load: [A1DEAC]
											bool flag18 = enumerator6 > (object)0;
											string text3 = null;
											if (!flag18)
											{
												// not recovered: Unmanaged memory load: [v215 @ stack_-D0_v11 (UnityEngine.Object)+2B0]
												Vector3 angularVelocity = ((Rigidbody)0).angularVelocity;
												object obj14 = enumerator5 * enumerator5;
												object obj15 = (object)obj12 * (object)obj12;
												object obj16 = obj14 + obj15;
												obj2 = (UnityEngine.Object)(obj13 * obj13);
												enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)((object)obj2 + obj16);
												Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator7 = enumerator2;
												// not recovered: Unmanaged memory load: [A1DBB4]
												bool flag19 = enumerator7 <= (object)0;
												text = null;
												obj12 = obj2;
												enumerator5 = enumerator2;
												text3 = null;
												if (flag19)
												{
													goto IL_0565;
												}
											}
											bool flag20 = obj17 == null;
											obj8 = null;
											enumerator = enumerator4;
											obj6 = 0;
											ex = (NullReferenceException)(&enumerator);
											size = 0;
											obj2 = obj12;
											enumerator2 = enumerator5;
											text = text3;
											if (!flag20)
											{
												_ = 0;
												_ = 0;
												bool flag21 = time < _0024ukkElC;
												size = 0;
												obj2 = obj12;
												enumerator2 = enumerator5;
												if (!flag21)
												{
													_0024zQbMqt((Gun)obj4, 15, _3: false);
													bool flag5 = false;
													size = 15;
													obj2 = obj12;
													enumerator2 = enumerator5;
												}
												continue;
											}
											goto IL_0b0c;
										}
									}
									goto IL_0565;
								}
							}
						}
						List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024HthLYR;
						if (_0024HthLYR != null)
						{
							System.__Canon[] items = list2._items;
							object obj18 = obj3;
							int version2 = list2._version + 1;
							list2._version = version2;
							if (list2._items != null)
							{
								version2 = list2._size;
								bool flag22 = list2._size < items.Length;
								object obj19 = !flag22;
								if (obj19 == null)
								{
									int size2 = list2._size + 1;
									list2._size = size2;
									bool flag23 = list2._size < items.Length;
									object obj20 = !flag23;
									obj5 = null;
									enumerator = enumerator4;
									obj6 = 0;
									ex = (NullReferenceException)(&enumerator);
									if (obj20 == null)
									{
										object obj21 = list2._items + list2._size;
										object obj22 = obj21 + 32;
										obj22 = obj4;
										// not recovered: Method not found @1833880
										continue;
									}
									goto IL_0ab5;
								}
								// not recovered: Unmanaged memory load: [v695 @ X9_v18+38]
								object obj23 = 0;
								// not recovered: Unmanaged memory load: [v768 @ X8_v30+58]
								size = 0;
								((List<System.__Canon>)(object)_0024HthLYR).AddWithResize((System.__Canon)(object)obj4);
								continue;
							}
						}
						goto IL_0a6b;
						IL_0565:
						bool flag24 = obj17 == null;
						obj8 = null;
						enumerator = enumerator4;
						obj6 = 0;
						ex = (NullReferenceException)(&enumerator);
						size = 0;
						if (!flag24)
						{
							float deltaTime = Time.deltaTime;
							// not recovered: Unmanaged memory load: [v787 @ stack_-88+2C]
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)(0 + deltaTime);
							// not recovered: Unmanaged memory load: [v787 @ stack_-88+30]
							if ((nint)0 != 0)
							{
								float time3 = Time.time;
								// not recovered: Unmanaged memory load: [v787 @ stack_-88+34]
								obj2 = (UnityEngine.Object)0;
								// not recovered: Unmanaged memory load: [v787 @ stack_-88+34]
								bool flag25 = time3 < 0f;
								size = 0;
								enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)time3;
								if (!flag25)
								{
									float time4 = Time.time;
									enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)((double)time4 + 6.0);
									_0024zQbMqt((Gun)obj4, 16, _3: true);
									bool flag5 = true;
									size = 16;
								}
							}
							else
							{
								Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator8 = enumerator2;
								// not recovered: Unmanaged memory load: [A1DC98]
								bool flag26 = enumerator8 <= (object)0;
								size = 0;
								if (!flag26)
								{
									_ = 1;
									float time5 = Time.time;
									enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)((double)time5 + 6.0);
									_0024zQbMqt((Gun)obj4, 16, _3: true);
									bool flag5 = true;
									size = 16;
								}
							}
							continue;
						}
						goto IL_0ae1;
					}
					// not recovered: Method not found @27AFA94
					obj8 = null;
					enumerator = enumerator4;
					obj6 = 0;
					ex = (NullReferenceException)(&enumerator);
					text = null;
					ex2 = (NullReferenceException)(&enumerator);
					obj24 = 14;
					goto IL_0ce6;
				}
			}
		}
		goto IL_0acb;
		IL_0aa7:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0ab5;
		IL_0a99:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_0aa7;
		IL_0ab5:
		IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
		obj4 = obj5;
		goto IL_0acb;
		IL_0ae1:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0aef;
		IL_0acb:
		NullReferenceException ex7 = new NullReferenceException();
		obj8 = obj4;
		goto IL_0ae1;
		IL_0a6b:
		NullReferenceException ex8 = new NullReferenceException();
		obj5 = null;
		enumerator = enumerator4;
		obj6 = 0;
		ex = (NullReferenceException)(&enumerator);
		goto IL_0a99;
		IL_0aef:
		ex2 = new NullReferenceException();
		goto IL_0afd;
		IL_0afd:
		// not recovered: Method not found @186C100
		goto IL_0b0c;
		IL_0cc3:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0ce6:
		bool flag27 = (object)obj8 == null;
		object obj25 = !flag27;
		if (obj25 == null)
		{
			if ((nint)obj24 != 14)
			{
				bool flag28 = obj24 == null;
				object obj26 = !flag28;
				if (obj26 != null)
				{
					return;
				}
			}
			bool flag29 = _0024HthLYR == null;
			obj4 = obj8;
			if (flag29)
			{
				goto IL_0acb;
			}
			List<System.__Canon>.Enumerator enumerator9 = ((List<System.__Canon>)(object)_0024HthLYR).GetEnumerator();
			// not recovered: Unmanaged memory load: [3CD7BC8]
			object obj27 = 0;
			List<System.__Canon>.Enumerator enumerator10 = default;
			while (enumerator10.MoveNext())
			{
				bool flag30 = _0024zIalfZ == null;
				obj5 = null;
				obj6 = 0;
				ex = (NullReferenceException)(&enumerator10);
				text = null;
				if (!flag30)
				{
					int size = (int)obj27;
					bool flag31 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024zIalfZ).Remove((System.__Canon)null);
					continue;
				}
				goto IL_0a99;
			}
			// not recovered: Method not found @277284C
			obj8 = null;
			obj6 = 0;
			ex = (NullReferenceException)(&enumerator10);
			text = null;
			ex2 = (NullReferenceException)(&enumerator10);
		}
		goto IL_0afd;
		IL_0b0c:
		NullReferenceException ex9 = new NullReferenceException();
		object obj28;
		NullReferenceException ex10;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj8 = (UnityEngine.Object)1;
			obj28 = obj6;
		}
		else
		{
			bool flag32 = (nint)text != 1;
			ex10 = ex9;
			if (flag32)
			{
				goto IL_0cc3;
			}
			// not recovered: Method not found @3AE3D70
			object obj29 = default;
			obj28 = obj29;
			// not recovered: Method not found @3AE3D80
			obj6 = obj29;
		}
		// not recovered: Method not found @27AFA94
		bool flag33 = obj28 == null;
		object obj30 = !flag33;
		if (obj30 == null)
		{
			text = null;
			ex2 = ex;
			obj24 = 0;
			goto IL_0ce6;
		}
		OutOfMemoryException ex11 = new OutOfMemoryException();
		text = null;
		ex10 = (NullReferenceException)(object)ex11;
		goto IL_0cc3;
	}

	[Token(Token = "0x60011FC")]
	[Address(RVA = "0x1A3A1D8", Offset = "0x1A361D8", Length = "0x210")]
	private void _0024zQbMqt(Gun _1, byte _2, bool _3)
	{
		int _6 = default;
		if (_0024rGxcKj != null)
		{
			byte[] array = default;
			array[0] = _2;
			if ((object)_1 != null && _0024rGxcKj != null)
			{
				byte[] array2 = default;
				array2[1] = (byte)_1._0024QSylLy;
				byte[] array3 = _0024rGxcKj;
				if (_0024rGxcKj != null)
				{
					bool flag = array3.Length < 2;
					object obj = !flag;
					object obj2 = array3.Length - 2;
					bool flag2 = obj2 == null;
					object obj3 = ~obj;
					object obj4 = obj3 | flag2;
					if (obj4 != null)
					{
						goto IL_04cf;
					}
					int num = _1._0024QSylLy >> 8;
					array3[2] = (byte)num;
					Transform transform = _1.transform;
					if ((object)transform != null)
					{
						Vector3 position = transform.position;
						int _4 = default;
						Vector3 _5 = default;
						_0024kVySEe(_0024rGxcKj, ref _4, _5);
						Transform transform2 = _1.transform;
						if ((object)transform2 != null)
						{
							Quaternion rotation = transform2.rotation;
							_0024tLFzXc(_0024rGxcKj, ref _4, (Quaternion)_5);
							int num2 = _2 & 0xFF;
							if (num2 == 15)
							{
								goto IL_04f5;
							}
							int num3 = _1.rounds;
							byte[] array4 = _0024rGxcKj;
							object obj5 = _1.rounds - 255;
							bool flag3 = (nint)obj5 < 0;
							int num4 = _1.rounds ^ 0xFF;
							int num5 = _1.rounds ^ obj5;
							int num6 = num4 & num5;
							bool flag4 = num6 < 0;
							bool flag5 = flag3 == flag4;
							object obj6 = !flag5;
							object obj7 = ~obj6;
							if (obj7 != null)
							{
								num3 = 255;
							}
							if (_0024rGxcKj != null)
							{
								bool flag6 = _4 < array4.Length;
								object obj8 = !flag6;
								if (obj8 == null)
								{
									int num7 = ~num3;
									int num8 = num3 & num7;
									object obj9 = _0024rGxcKj + _4;
									int num9 = _1.chamber;
									byte[] array5 = _0024rGxcKj;
									object obj10 = _1.chamber - 2;
									bool flag7 = (nint)obj10 < 0;
									int num10 = _1.chamber ^ 2;
									int num11 = _1.chamber ^ obj10;
									int num12 = num10 & num11;
									bool flag8 = num12 < 0;
									bool flag9 = flag7 == flag8;
									object obj11 = !flag9;
									object obj12 = ~obj11;
									if (obj12 != null)
									{
										num9 = 2;
									}
									if (_0024rGxcKj == null)
									{
										goto IL_04c1;
									}
									object obj13 = _4 + 1;
									bool flag10 = (nint)obj13 < array5.Length;
									object obj14 = !flag10;
									if (obj14 == null)
									{
										int num13 = ~num9;
										int num14 = num9 & num13;
										object obj15 = (object)_0024rGxcKj + obj13;
										_6 = _4 + 3;
										byte[] array6 = _0024rGxcKj;
										int num15 = _1._0024eBNpgR;
										if (_0024rGxcKj == null)
										{
											goto IL_04c1;
										}
										object obj16 = _4 + 2;
										bool flag11 = (nint)obj16 < array6.Length;
										object obj17 = !flag11;
										if (obj17 == null)
										{
											object obj18 = (object)_0024rGxcKj + obj16;
											goto IL_04f5;
										}
									}
								}
								goto IL_04cf;
							}
						}
					}
				}
			}
		}
		goto IL_04c1;
		IL_04cf:
		throw new IndexOutOfRangeException();
		IL_04f5:
		if ((object)_0024VJkRuc != null)
		{
			_0024VJkRuc._0024JyIUcS(_0024rGxcKj, _6, _3);
			return;
		}
		goto IL_04c1;
		IL_04c1:
		NullReferenceException ex = new NullReferenceException();
		goto IL_04cf;
	}

	[Token(Token = "0x60011FD")]
	[Address(RVA = "0x1A3A4A0", Offset = "0x1A364A0", Length = "0x1D8")]
	public static void _0024QvmyUG(Gun _1)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v67 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3 || !_1)
		{
			return;
		}
		if ((object)_1 != null)
		{
			int num = (int)(_1._0024QSylLy & 0x80000000L);
			bool flag = num == 0;
			object obj5 = !flag;
			if (obj5 != null)
			{
				return;
			}
			if (obj3 != null)
			{
				string text = ((WarNet)obj3)._0024IVYkWz;
				_1._0024UfrxeY = text;
				object obj6 = _1 + 528;
				// not recovered: Method not found @1833880
				object obj7 = _1 + 520;
				_1._0024CsvEfN = null;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+60]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+60]
					bool flag2 = ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)_1);
					// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+58]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+58]
						bool flag3 = ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)_1);
						// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+98]
						if (!(UnityEngine.Object)0)
						{
							return;
						}
						// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+90]
						if ((nint)0 != 0)
						{
							_ = 13;
							// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+90]
							if ((nint)0 != 0)
							{
								_ = _1._0024QSylLy;
								// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+90]
								object obj8 = 0;
								// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+90]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v163 @ X8_v14+18]
									bool flag4 = (nint)0 < (nint)2;
									object obj9 = !flag4;
									// not recovered: Unmanaged memory load: [v163 @ X8_v14+18]
									object obj10 = -2;
									bool flag5 = obj10 == null;
									object obj11 = ~obj9;
									object obj12 = obj11 | flag5;
									if (obj12 != null)
									{
										goto IL_0362;
									}
									int num2 = _1._0024QSylLy >> 8;
									// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+98]
									if ((nint)0 != 0)
									{
										// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+98]
										nint num3 = 0;
										// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+90]
										((PlayerNetwork)num3)._0024JyIUcS((byte[])0, 3, _3: true);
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
		goto IL_0362;
		IL_0362:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60011FE")]
	[Address(RVA = "0x1A3A678", Offset = "0x1A36678", Length = "0x1FC")]
	public static void _0024PIVREI(Gun _1)
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v73 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3 || !_1)
		{
			return;
		}
		int num = (int)(_1._0024QSylLy & 0x80000000L);
		bool flag = num == 0;
		object obj5 = !flag;
		if (obj5 == null)
		{
			string text = ((WarNet)obj3)._0024IVYkWz;
			_1._0024UfrxeY = text;
			object obj6 = _1 + 528;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v78 @ X20_v3 (UnityEngine.Object)+60]
			bool flag2 = ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)_1);
			// not recovered: Unmanaged memory load: [3CD7BE0]
			object obj7 = 0;
			_0024jxlqBk obj8 = new _0024jxlqBk();
			Transform transform = _1.transform;
			Vector3 position = transform.position;
			Vector3 vector = default;
			obj8._0024TplrpQ = vector;
			Transform transform2 = _1.transform;
			Quaternion rotation = transform2.rotation;
			obj8._0024JKUYrM = (Quaternion)vector;
			// not recovered: Unmanaged memory load: [v78 @ X20_v3 (UnityEngine.Object)+58]
			((Dictionary<System.__Canon, System.__Canon>)0)[(System.__Canon)(object)_1] = (System.__Canon)(object)obj8;
			// not recovered: Unmanaged memory load: [v78 @ X20_v3 (UnityEngine.Object)+98]
			if ((bool)(UnityEngine.Object)0)
			{
				((WarNet)obj3)._0024zQbMqt(_1, (byte)14, true);
			}
		}
	}

	[Token(Token = "0x60011FF")]
	[Address(RVA = "0x1A3A874", Offset = "0x1A36874", Length = "0x18C")]
	private Gun _0024dYuzVA(string _1, int _2, Vector3 _3, Quaternion _4)
	{
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		Gun result = null;
		if (!flag2)
		{
			if (obj3 == null)
			{
				return (Gun)(object)new NullReferenceException();
			}
			Gun gun = ((Armory)obj3)._0024EQNKxJ(_2);
			bool flag3 = gun;
			bool flag4 = !flag3;
			object obj4 = !flag4;
			result = gun;
			if (obj4 == null)
			{
				bool flag5 = _0024uJNaVh._0024mZoiZB(_1);
				bool flag6 = !flag5;
				result = null;
				if (!flag6)
				{
					return ((Armory)obj3)._0024sCLTGK(_2, _3, _4);
				}
			}
		}
		return result;
	}

	[Token(Token = "0x6001200")]
	[Address(RVA = "0x1A305F8", Offset = "0x1A2C5F8", Length = "0x310")]
	private void _0024MYUIWc(string _1, int _2)
	{
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v67 @ X8_v7+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		_0024VHFNzj obj4 = _0024OCqdvU(_1);
		Transform head;
		if (obj4 != null && (bool)obj4._0024lOwLGO)
		{
			RemotePlayer remotePlayer = obj4._0024lOwLGO;
			if ((bool)remotePlayer.head)
			{
				RemotePlayer remotePlayer2 = obj4._0024lOwLGO;
				head = remotePlayer2.head;
				bool flag = (object)remotePlayer2.head == null;
				object obj5 = !flag;
				if (obj5 == null)
				{
					throw new NullReferenceException();
				}
				goto IL_012a;
			}
		}
		head = base.transform;
		goto IL_012a;
		IL_0287:
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj6 = 0;
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [v389 @ X0_v27+98]
		object obj8 = 0;
		Gun gun;
		if ((bool)(UnityEngine.Object)obj8)
		{
			object obj9 = obj6;
			// not recovered: Unmanaged memory load: [v418 @ X0_v32+98]
			object obj10 = 0;
			((GunHands)obj10)._0024cEkPnQ(gun);
		}
		goto IL_02b8;
		IL_012a:
		Vector3 position = head.position;
		// not recovered: Unmanaged memory load: [3CD4D50]
		object obj11 = 0;
		object obj12 = obj11;
		// not recovered: Unmanaged memory load: [v310 @ X8_v14+98]
		object obj13 = 0;
		Vector3 vector = default;
		gun = ((WarNet)position)._0024dYuzVA(_1, _2, vector, (Quaternion)obj13);
		if (!gun)
		{
			return;
		}
		if (gun._0024BJlIFZ)
		{
			string text = _0024IVYkWz;
			if (text != null)
			{
				int num = string.CompareOrdinal(_1, text);
				if (num <= 0)
				{
					Transform transform = gun.transform;
					Vector3 position2 = transform.position;
					if (_0024uJNaVh._0024GeBMpQ(_1, vector, 5f))
					{
						goto IL_0287;
					}
				}
				_0024QvmyUG(gun);
				return;
			}
			goto IL_0287;
		}
		goto IL_02b8;
		IL_02b8:
		_0024taarnF(_1, gun);
	}

	[Token(Token = "0x6001201")]
	[Address(RVA = "0x1A3AA00", Offset = "0x1A36A00", Length = "0x1B8")]
	private void _0024taarnF(string _1, Gun _2)
	{
		if ((object)_2 != null)
		{
			object obj = _2 + 520;
			_2._0024CsvEfN = _1;
			// not recovered: Method not found @1833880
			object obj2 = _2 + 528;
			_2._0024UfrxeY = _1;
			// not recovered: Method not found @1833880
			if (_0024zIalfZ != null)
			{
				bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024zIalfZ).Remove((System.__Canon)(object)_2);
				if (_0024QSBBUj != null)
				{
					bool flag2 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024QSBBUj).Remove((System.__Canon)(object)_2);
					if (!_2._0024iVIMjA)
					{
						goto IL_0230;
					}
					if ((object)_2._0024iVIMjA != null)
					{
						bool isKinematic = _2._0024iVIMjA.isKinematic;
						bool flag3 = !isKinematic;
						object obj3 = !flag3;
						if (obj3 != null)
						{
							goto IL_01f6;
						}
						if ((object)_2._0024iVIMjA != null)
						{
							// not recovered: Unmanaged memory load: [3CD4870]
							object obj4 = 0;
							object obj5 = obj4;
							// not recovered: Unmanaged memory load: [v269 @ X8_v14+98]
							object obj6 = 0;
							_2._0024iVIMjA.linearVelocity = (Vector3)obj6;
							if ((object)_2._0024iVIMjA != null)
							{
								object obj7 = obj4;
								// not recovered: Unmanaged memory load: [v279 @ X8_v16+98]
								object obj8 = 0;
								_2._0024iVIMjA.angularVelocity = (Vector3)obj8;
								goto IL_01f6;
							}
						}
					}
				}
			}
		}
		goto IL_0336;
		IL_01f6:
		if ((object)_2._0024iVIMjA != null)
		{
			_2._0024iVIMjA.isKinematic = true;
			goto IL_0230;
		}
		goto IL_0336;
		IL_0344:
		throw new IndexOutOfRangeException();
		IL_0230:
		// not recovered: Unmanaged memory load: [3CD5398]
		object obj9 = 0;
		// not recovered: Method not found @1E46280
		object obj10 = default;
		if (obj10 == null)
		{
			goto IL_0336;
		}
		// not recovered: Unmanaged memory load: [v108 @ X0_v20+18]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v108 @ X0_v20+18]
		if ((nint)0 < (nint)1)
		{
			return;
		}
		object obj12 = obj10 + 32;
		object obj13 = 0;
		while (true)
		{
			bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11);
			object obj14 = !flag4;
			if (obj14 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v133 @ X21_v8+v124 @ X20_v11*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v133 @ X21_v8+v124 @ X20_v11*8]
				((Collider)0).enabled = false;
				// not recovered: Unmanaged memory load: [v108 @ X0_v20+18]
				obj11 = 0;
				obj13++;
				object obj15 = obj13;
				// not recovered: Unmanaged memory load: [v108 @ X0_v20+18]
				if ((nint)obj15 >= 0)
				{
					return;
				}
				continue;
			}
			goto IL_0336;
		}
		goto IL_0344;
		IL_0336:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0344;
	}

	[Token(Token = "0x6001202")]
	[Address(RVA = "0x1A30D4C", Offset = "0x1A2CD4C", Length = "0x4EC")]
	private unsafe void _0024ovnvHZ(string _1, int _2, Vector3 _3, Quaternion _4, bool _5, int _6, int _7, int _8)
	{
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v98 @ X8_v5+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v260 @ X8_v10+98]
		object obj5 = 0;
		Gun gun2;
		if (obj5 != null)
		{
			Gun gun = ((Armory)obj5)._0024EQNKxJ(_2);
			bool flag = gun;
			bool flag2 = !flag;
			object obj6 = !flag2;
			WarNet warNet = (WarNet)flag;
			if (obj6 == null)
			{
				bool flag3 = _0024uJNaVh._0024BrWIem(_1, _3, 120f);
				bool flag4 = !flag3;
				object obj7 = !flag4;
				warNet = (WarNet)flag3;
				if (obj7 != null)
				{
					return;
				}
			}
			gun2 = warNet._0024dYuzVA(_1, _2, _3, _4);
			if (!gun2)
			{
				return;
			}
			if ((object)gun2 != null)
			{
				bool flag5 = gun2._0024BJlIFZ;
				bool flag6 = !flag5;
				object obj8 = !flag6;
				if (obj8 != null)
				{
					return;
				}
				string text = gun2._0024CsvEfN;
				object obj9 = gun2 + 520;
				if (gun2._0024CsvEfN != null)
				{
					bool flag7 = gun2._0024CsvEfN != _1;
					bool flag8 = !flag7;
					object obj10 = !flag8;
					if (obj10 != null)
					{
						return;
					}
					text = (string)obj9;
				}
				bool flag9 = text == _1;
				bool flag10 = !flag9;
				bool flag11 = _5;
				object obj11 = 0;
				if (flag10)
				{
					goto IL_033a;
				}
				if (_0024npslQN != null)
				{
					// not recovered: Unmanaged memory load: [3CD7BA0]
					object obj12 = 0;
					flag11 = (byte)(int)obj12 != 0;
					bool flag12 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024npslQN).TryGetValue((System.__Canon)(object)_1, out System.__Canon value);
					bool flag13 = !flag12;
					obj11 = (object)(&value);
					if (flag13)
					{
						goto IL_033a;
					}
					object obj13 = 1;
					object obj14 = 0;
					while (value != null)
					{
						// not recovered: Unmanaged memory load: [v407 @ stack_-A0_v6 (System.__Canon)+18]
						object obj15 = 0;
						// not recovered: Unmanaged memory load: [v407 @ stack_-A0_v6 (System.__Canon)+18]
						if ((nint)0 == 0)
						{
							break;
						}
						object obj16 = obj14;
						// not recovered: Unmanaged memory load: [v397 @ X11_v7+18]
						bool flag14 = (nint)obj16 < 0;
						object obj17 = !flag14;
						if (obj17 == null)
						{
							// not recovered: Unmanaged memory load: [v407 @ stack_-A0_v6 (System.__Canon)+18]
							object obj18 = 0 + obj14;
							object obj19 = obj18 + 32;
							if ((nint)obj19 == _2)
							{
								obj19 = 4294967295L;
							}
							object obj20 = obj13 & 1;
							bool flag15 = obj20 == null;
							object obj21 = !flag15;
							obj11 = (object)(&value);
							obj13 = 0;
							obj14 = 1;
							if (obj21 != null)
							{
								continue;
							}
							goto IL_033a;
						}
						goto IL_07f9;
					}
				}
			}
		}
		goto IL_07eb;
		IL_07f9:
		throw new IndexOutOfRangeException();
		IL_0544:
		if ((object)gun2._0024iVIMjA != null)
		{
			gun2._0024iVIMjA.isKinematic = true;
			goto IL_057e;
		}
		goto IL_07eb;
		IL_033a:
		gun2._0024CsvEfN = null;
		// not recovered: Method not found @1833880
		object obj22 = gun2 + 528;
		gun2._0024UfrxeY = _1;
		// not recovered: Method not found @1833880
		gun2._0024CDvhrV = false;
		gun2._0024lMBnxl(_1: false);
		gun2._0024hoTFwO();
		if (_0024zIalfZ != null)
		{
			bool flag16 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024zIalfZ).Remove((System.__Canon)(object)gun2);
			if (_5)
			{
				gun2._0024rGxZCQ(_6, _7, _8);
			}
			if (!gun2._0024iVIMjA)
			{
				goto IL_057e;
			}
			if ((object)gun2._0024iVIMjA != null)
			{
				bool isKinematic = gun2._0024iVIMjA.isKinematic;
				bool flag17 = !isKinematic;
				object obj23 = !flag17;
				if (obj23 != null)
				{
					goto IL_0544;
				}
				if ((object)gun2._0024iVIMjA != null)
				{
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj24 = 0;
					object obj25 = obj24;
					// not recovered: Unmanaged memory load: [v661 @ X8_v34+98]
					object obj26 = 0;
					gun2._0024iVIMjA.linearVelocity = (Vector3)obj26;
					if ((object)gun2._0024iVIMjA != null)
					{
						object obj27 = obj24;
						// not recovered: Unmanaged memory load: [v679 @ X8_v36+98]
						object obj28 = 0;
						gun2._0024iVIMjA.angularVelocity = (Vector3)obj28;
						goto IL_0544;
					}
				}
			}
		}
		goto IL_07eb;
		IL_057e:
		// not recovered: Unmanaged memory load: [3CD5398]
		object obj29 = 0;
		// not recovered: Method not found @1E46280
		object obj30 = default;
		if (obj30 == null)
		{
			goto IL_07eb;
		}
		// not recovered: Unmanaged memory load: [v456 @ X0_v38+18]
		object obj31 = 0;
		// not recovered: Unmanaged memory load: [v456 @ X0_v38+18]
		if ((nint)0 < (nint)1)
		{
			goto IL_0683;
		}
		object obj32 = obj30 + 32;
		object obj33 = 0;
		while (true)
		{
			bool flag18 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj33) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj31);
			object obj34 = !flag18;
			if (obj34 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v478 @ X23_v7+v480 @ X22_v8*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v478 @ X23_v7+v480 @ X22_v8*8]
				((Collider)0).enabled = true;
				// not recovered: Unmanaged memory load: [v456 @ X0_v38+18]
				obj31 = 0;
				obj33++;
				object obj35 = obj33;
				// not recovered: Unmanaged memory load: [v456 @ X0_v38+18]
				if ((nint)obj35 < 0)
				{
					continue;
				}
				goto IL_0683;
			}
			goto IL_07eb;
		}
		goto IL_07f9;
		IL_0683:
		if (_0024QSBBUj != null)
		{
			bool flag19 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024QSBBUj).TryGetValue((System.__Canon)(object)gun2, out System.__Canon value2);
			bool flag20 = !flag19;
			object obj36 = !flag20;
			if (obj36 == null)
			{
				// not recovered: Unmanaged memory load: [3CD7BE0]
				object obj37 = 0;
				_0024jxlqBk obj38 = new _0024jxlqBk();
				if (_0024QSBBUj == null)
				{
					goto IL_07eb;
				}
				((Dictionary<System.__Canon, System.__Canon>)(object)_0024QSBBUj)[(System.__Canon)(object)gun2] = (System.__Canon)(object)obj38;
				bool flag21 = gun2._0024CsvEfN == null;
				value2 = (System.__Canon)(object)obj38;
				if (!flag21)
				{
					Transform transform = gun2.transform;
					if ((object)transform == null)
					{
						goto IL_07eb;
					}
					transform.SetPositionAndRotation(_3, _4);
					value2 = (System.__Canon)(object)obj38;
				}
			}
			if (value2 != null)
			{
				return;
			}
		}
		goto IL_07eb;
		IL_07eb:
		NullReferenceException ex = new NullReferenceException();
		goto IL_07f9;
	}

	[Token(Token = "0x6001203")]
	[Address(RVA = "0x1A3ABB8", Offset = "0x1A36BB8", Length = "0x9A4")]
	public unsafe void _0024geeIPA(byte[] _1, ref int _2)
	{
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD47C0]
		UnityEngine.Object obj3 = (UnityEngine.Object)0;
		nint num = (nint)obj3;
		// not recovered: Unmanaged memory load: [v100 @ X0_v6+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v102 @ X8_v7 (Il2CppClass<UnityEngine.Object>)+DC]
		object obj5 = 0;
		UnityEngine.Object obj6 = (UnityEngine.Object)obj4;
		if (!(UnityEngine.Object)obj4)
		{
			return;
		}
		bool flag = obj4 == null;
		ref int reference = ref _2;
		ref int reference2 = ref *(int*)null;
		UnityEngine.Object obj7 = (UnityEngine.Object)obj4;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v105 @ X21_v3 (UnityEngine.Object)+118]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v105 @ X21_v3 (UnityEngine.Object)+118]
			bool flag2 = (nint)0 == 0;
			reference = ref _2;
			reference2 = ref *(int*)null;
			obj7 = (UnityEngine.Object)obj4;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [v290 @ X8_v23+20]
				if ((nint)0 == 0)
				{
					return;
				}
				bool flag3 = _1 == null;
				reference = ref _2;
				reference2 = ref *(int*)null;
				obj7 = (UnityEngine.Object)obj4;
				if (!flag3)
				{
					obj5 = _2.m_value + 70;
					if ((nint)obj5 > _1.Length)
					{
						return;
					}
					int value = _2.m_value + 1;
					_2.m_value = value;
					bool flag4 = _2.m_value < _1.Length;
					object obj9 = !flag4;
					if (obj9 != null)
					{
						goto IL_16d2;
					}
					object obj10 = _1 + _2.m_value;
					_ = 71;
					reference = ref _2;
					object obj11 = 1132396544;
					UnityEngine.Object obj12 = null;
					object obj13 = 0;
					reference2 = ref *(int*)null;
					object obj14 = 1;
					obj7 = (UnityEngine.Object)obj4;
					float num2 = 1.1488461E+09f;
					Quaternion rotation2 = default;
					double num6 = default;
					float num4 = default;
					double num36 = default;
					double num41 = default;
					bool flag38 = default;
					Vector3 vector2 = default;
					double num8 = default;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v630 @ X21_v10 (UnityEngine.Object)+118]
						object obj15 = 0;
						// not recovered: Unmanaged memory load: [v630 @ X21_v10 (UnityEngine.Object)+118]
						bool flag5 = (nint)0 == 0;
						obj3 = (UnityEngine.Object)num2;
						if (flag5)
						{
							break;
						}
						object obj16 = obj13;
						// not recovered: Unmanaged memory load: [v569 @ X9_v20+18]
						bool flag6 = (nint)obj16 < 0;
						obj9 = !flag6;
						double num34;
						double num9;
						bool flag7;
						double num35;
						if (obj9 == null)
						{
							// not recovered: Unmanaged memory load: [v630 @ X21_v10 (UnityEngine.Object)+118]
							object obj17 = 0 + obj13;
							// not recovered: Unmanaged memory load: [v618 @ X8_v30+20]
							flag7 = false;
							// not recovered: Unmanaged memory load: [v618 @ X8_v30+20]
							bool flag8 = (byte)(~(nuint)0u) != 0;
							obj3 = (UnityEngine.Object)num2;
							if (flag8)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v432 @ X25_v10 (System.Boolean)+38]
							UnityEngine.Object obj18 = (UnityEngine.Object)0;
							// not recovered: Unmanaged memory load: [v432 @ X25_v10 (System.Boolean)+38]
							if ((bool)(UnityEngine.Object)0)
							{
								// not recovered: Unmanaged memory load: [v432 @ X25_v10 (System.Boolean)+38]
								bool flag9 = (nint)0 == 0;
								reference2 = ref *(int*)null;
								obj3 = (UnityEngine.Object)num2;
								if (flag9)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+204]
								object obj19 = 0 & 0x80000000L;
								bool flag10 = obj19 == null;
								object obj20 = !flag10;
								if (obj20 == null)
								{
									int value2 = _2.m_value + 1;
									_2.m_value = value2;
									bool flag11 = _2.m_value < _1.Length;
									object obj21 = !flag11;
									if (obj21 == null)
									{
										object obj22 = _1 + _2.m_value;
										// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+204]
										_ = 0;
										int value3 = _2.m_value + 1;
										_2.m_value = value3;
										bool flag12 = _2.m_value < _1.Length;
										obj9 = !flag12;
										if (obj9 == null)
										{
											object obj23 = _1 + _2.m_value;
											// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+204]
											object obj24 = (nint)0 >> 8;
											// not recovered: Unmanaged memory load: [v432 @ X25_v10 (System.Boolean)+20]
											float num3;
											double num5;
											double num7;
											Vector3 vector;
											if ((bool)(UnityEngine.Object)0)
											{
												// not recovered: Unmanaged memory load: [v432 @ X25_v10 (System.Boolean)+20]
												bool flag13 = (nint)0 == 0;
												reference2 = ref *(int*)null;
												obj3 = (UnityEngine.Object)num2;
												if (flag13)
												{
													break;
												}
												// not recovered: Unmanaged memory load: [v432 @ X25_v10 (System.Boolean)+20]
												Quaternion rotation = ((Transform)0).rotation;
												num3 = num4;
												num5 = num6;
												num7 = num8;
												vector = vector2;
											}
											else
											{
												// not recovered: Unmanaged memory load: [3CD4D50]
												object obj25 = 0;
												object obj26 = obj25;
												// not recovered: Unmanaged memory load: [v1038 @ X8_v103+98]
												object obj27 = 0;
												vector = (Vector3)obj27;
												// not recovered: Unmanaged memory load: [v1039 @ X8_v104+4]
												num7 = 0.0;
												// not recovered: Unmanaged memory load: [v1039 @ X8_v104+8]
												num5 = 0.0;
												// not recovered: Unmanaged memory load: [v1039 @ X8_v104+C]
												num3 = 0f;
											}
											Quaternion quaternion = Quaternion.Internal_Inverse(in rotation2);
											// not recovered: Unmanaged memory load: [v432 @ X25_v10 (System.Boolean)+38]
											Transform transform = ((Component)0).transform;
											bool flag14 = (object)transform == null;
											rotation2 = (Quaternion)vector;
											num9 = num5;
											num4 = num3;
											num6 = num5;
											num8 = num7;
											vector2 = vector;
											reference2 = ref *(int*)null;
											obj3 = (UnityEngine.Object)num2;
											if (flag14)
											{
												break;
											}
											Vector3 position = transform.position;
											// not recovered: Unmanaged memory load: [v432 @ X25_v10 (System.Boolean)+18]
											bool flag15 = (nint)0 == 0;
											rotation2 = (Quaternion)vector;
											num9 = num5;
											num4 = num3;
											num6 = num5;
											num8 = num7;
											vector2 = vector;
											reference2 = ref *(int*)null;
											obj3 = (UnityEngine.Object)num2;
											if (flag15)
											{
												break;
											}
											// not recovered: Unmanaged memory load: [v432 @ X25_v10 (System.Boolean)+18]
											Vector3 position2 = ((Transform)0).position;
											Vector3 vector3 = vector - vector;
											double num10 = num7 - num7;
											float num11 = (float)num5 - (float)num5;
											Vector3 vector4 = (Quaternion)vector * vector3;
											bool flag16 = (object)obj12 == null;
											object obj28 = !flag16;
											if (obj28 == null)
											{
												obj12 = (UnityEngine.Object)1;
											}
											_0024tHepou(_1, ref _2, vector, num2);
											// not recovered: Unmanaged memory load: [v432 @ X25_v10 (System.Boolean)+38]
											Transform transform2 = ((Component)0).transform;
											bool flag17 = (object)transform2 == null;
											rotation2 = (Quaternion)vector;
											num9 = num5;
											num4 = num2;
											num6 = num5;
											num8 = num7;
											vector2 = vector;
											reference2 = ref *(int*)null;
											obj3 = (UnityEngine.Object)num2;
											if (flag17)
											{
												break;
											}
											Quaternion rotation3 = transform2.rotation;
											float num12 = num3 * (float)vector;
											float num13 = (float)vector * num2;
											float num14 = num3 * (float)num7;
											double num15 = num7 * (double)num2;
											float num16 = num3 * (float)num5;
											float num17 = (float)num5 * num2;
											float num18 = num3 * num2;
											object obj29 = vector * vector;
											float num19 = num12 + num13;
											double num20 = num7 * num5;
											double num21 = num7 * (double)vector;
											num11 = num14 + (float)num15;
											double num22 = num5 * (double)vector;
											double num23 = num5 * num7;
											float num24 = num16 + num17;
											double num25 = (double)vector * num7;
											double num26 = num5 * num5;
											float num27 = num18 - (float)obj29;
											double num28 = num7 * num7;
											double num29 = (double)vector * num5;
											double num30 = num20 + (double)num19;
											vector3 = (Vector3)(num22 + (double)num11);
											num10 = num25 + (double)num24;
											float num31 = num27 - (float)num28;
											Quaternion _3 = (Quaternion)(num30 - num23);
											num8 = (double)vector3 - num29;
											num6 = num10 - num21;
											num4 = num31 - (float)num26;
											_0024CDRCzP(_1, ref _2, _3);
											int value4 = _2.m_value + 1;
											_2.m_value = value4;
											// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+228]
											bool flag18 = (nint)0 < (nint)0;
											double num32 = 0.0;
											if (!flag18)
											{
												// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+228]
												bool flag19 = !(0.0 > 1.0);
												// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+228]
												num32 = 0.0;
												num8 = 1.0;
												if (!flag19)
												{
													num32 = 1.0;
													num8 = 1.0;
												}
											}
											double num33 = num32 * (double)obj11;
											// not recovered: Method not found @3AE3D50
											if (num33 < 0.0)
											{
												if (num33 == -0.5)
												{
													num34 = -1.0;
													num35 = num36;
													goto IL_1855;
												}
												num35 = num33 + -0.5;
												// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
											}
											else
											{
												if (num33 == 0.5)
												{
													num34 = 1.0;
													num35 = num36;
													goto IL_1855;
												}
												num35 = num33 + 0.5;
												// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
											}
											goto IL_189f;
										}
									}
									goto IL_16d2;
								}
							}
							int value5 = _2.m_value + 1;
							_2.m_value = value5;
							bool flag20 = _2.m_value < _1.Length;
							object obj30 = !flag20;
							if (obj30 == null)
							{
								object obj31 = _1 + _2.m_value;
								_ = 255;
								int value6 = _2.m_value + 1;
								_2.m_value = value6;
								bool flag21 = _2.m_value < _1.Length;
								obj9 = !flag21;
								if (obj9 == null)
								{
									object obj32 = _1 + _2.m_value;
									_ = 255;
									obj5 = 255;
									reference2 = ref *(int*)null;
									obj3 = (UnityEngine.Object)num2;
									goto IL_177a;
								}
							}
						}
						goto IL_16d2;
						IL_189f:
						bool flag22 = _2.m_value < _1.Length;
						object obj33 = !flag22;
						if (obj33 != null)
						{
							goto IL_16d2;
						}
						object obj34 = _1 + _2.m_value;
						int value7 = _2.m_value + 1;
						_2.m_value = value7;
						// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+21C]
						bool flag23 = (nint)0 < (nint)0;
						double num37 = 0.0;
						if (!flag23)
						{
							// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+21C]
							bool flag24 = !(0.0 > 1.0);
							// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+21C]
							num37 = 0.0;
							num8 = 1.0;
							if (!flag24)
							{
								num37 = 1.0;
								num8 = 1.0;
							}
						}
						double num38 = num37 * (double)obj11;
						// not recovered: Method not found @3AE3D50
						double num39;
						double num40;
						if (num38 < 0.0)
						{
							if (num38 == -0.5)
							{
								num39 = -1.0;
								num40 = num41;
								goto IL_18d2;
							}
							num40 = num38 + -0.5;
							// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
						}
						else
						{
							if (num38 == 0.5)
							{
								num39 = 1.0;
								num40 = num41;
								goto IL_18d2;
							}
							num40 = num38 + 0.5;
							// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
						}
						goto IL_191c;
						IL_191c:
						bool flag25 = _2.m_value < _1.Length;
						object obj35 = !flag25;
						if (obj35 != null)
						{
							goto IL_16d2;
						}
						object obj36 = _1 + _2.m_value;
						int value8 = _2.m_value + 1;
						_2.m_value = value8;
						// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+240]
						bool flag26 = (nint)0 < (nint)0;
						double num42 = 0.0;
						if (!flag26)
						{
							// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+240]
							bool flag27 = !(0.0 > 1.0);
							// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+240]
							num42 = 0.0;
							num8 = 1.0;
							if (!flag27)
							{
								num42 = 1.0;
								num8 = 1.0;
							}
						}
						num9 = num42 * (double)obj11;
						// not recovered: Method not found @3AE3D50
						double num43;
						Quaternion quaternion2;
						if (num9 < 0.0)
						{
							if (num9 == -0.5)
							{
								num43 = -1.0;
								quaternion2 = rotation2;
								goto IL_194f;
							}
							double num44 = num9 + -0.5;
							// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
							vector2 = (Vector3)num44;
						}
						else
						{
							if (num9 == 0.5)
							{
								num43 = 1.0;
								quaternion2 = rotation2;
								goto IL_194f;
							}
							double num45 = num9 + 0.5;
							// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
							vector2 = (Vector3)num45;
						}
						goto IL_1999;
						IL_1be7:
						// not recovered: Unmanaged memory load: [v630 @ X21_v10 (UnityEngine.Object)+118]
						object obj38;
						object obj37 = 0 + obj38;
						// not recovered: Unmanaged memory load: [v623 @ X8_v82+20]
						obj3 = (UnityEngine.Object)0;
						// not recovered: Unmanaged memory load: [v623 @ X8_v82+20]
						bool flag28 = (nint)0 == 0;
						flag7 = (byte)_2.m_value != 0;
						reference2 = ref _2;
						if (flag28)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v639 @ X22_v9 (UnityEngine.Object)+40]
						nint num46 = 0;
						// not recovered: Unmanaged memory load: [v432 @ X25_v10 (System.Boolean)+38]
						bool flag29 = (UnityEngine.Object)num46 == (UnityEngine.Object)0;
						// not recovered: Unmanaged memory load: [v432 @ X25_v10 (System.Boolean)+38]
						bool flag30 = ((Gun)0)._0024OrCBuW;
						// not recovered: Unmanaged memory load: [v639 @ X22_v9 (UnityEngine.Object)+48]
						nint num47 = 0;
						// not recovered: Unmanaged memory load: [v432 @ X25_v10 (System.Boolean)+38]
						bool flag31 = (UnityEngine.Object)num47 == (UnityEngine.Object)0;
						int value9 = _2.m_value + 1;
						_2.m_value = value9;
						bool flag32 = _2.m_value < _1.Length;
						object obj39 = !flag32;
						if (obj39 != null)
						{
							goto IL_16d2;
						}
						object obj40 = obj11 | 8;
						bool flag33 = !flag29;
						object obj41 = _1 + _2.m_value;
						object obj42 = !flag33;
						object obj43 = ~obj42;
						if (obj43 != null)
						{
							obj40 = obj11;
						}
						object obj44 = obj40 | 0x10;
						// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+218]
						if ((nint)0 != 0)
						{
							obj40 = obj44;
						}
						bool flag34 = !flag30;
						object obj45 = obj40 | 0x20;
						object obj46 = !flag34;
						object obj47 = ~obj46;
						if (obj47 == null)
						{
							obj40 = obj45;
						}
						bool flag35 = !flag31;
						object obj48 = obj40 | 0x40;
						bool flag36 = !flag35;
						object obj49 = !flag36;
						if (obj49 == null)
						{
							obj40 = obj48;
						}
						// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+2B8]
						bool flag37 = (nint)0 < (nint)0;
						obj9 = !flag37;
						object obj50 = obj40 | 0x80;
						// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+2B8]
						flag38 = (nint)0 != 0;
						if (!flag38)
						{
							object obj51 = obj40;
						}
						else
						{
							object obj51 = obj50;
						}
						// not recovered: Unmanaged memory load: [v639 @ X22_v9 (UnityEngine.Object)+40]
						nint num48 = 0;
						// not recovered: Unmanaged memory load: [v432 @ X25_v10 (System.Boolean)+38]
						object obj52;
						object obj53;
						if ((UnityEngine.Object)num48 == (UnityEngine.Object)0)
						{
							obj52 = obj3 + 160;
							obj53 = obj3 + 164;
							obj5 = obj3 + 168;
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD4870]
							object obj54 = 0;
							object obj55 = obj54;
							// not recovered: Unmanaged memory load: [v1621 @ X8_v89+98]
							obj52 = 0;
							// not recovered: Unmanaged memory load: [v1621 @ X8_v89+98]
							obj53 = (nint)0 + (nint)4;
							// not recovered: Unmanaged memory load: [v1621 @ X8_v89+98]
							obj5 = (nint)0 + (nint)8;
						}
						vector2 = (Vector3)obj52;
						num8 = (double)obj53;
						num6 = (double)obj5;
						_0024tHepou(_1, ref _2, (Vector3)obj52, 1000f);
						reference = ref *(int*)null;
						num4 = 1.1488461E+09f;
						flag7 = flag30;
						obj11 = 1132396544;
						obj12 = obj7;
						reference2 = ref _2;
						obj7 = (UnityEngine.Object)obj4;
						obj3 = (UnityEngine.Object)1148846080;
						goto IL_177a;
						IL_194f:
						num8 = (double)quaternion2 + num43;
						object obj56 = quaternion2 & 1;
						if (obj56 == null)
						{
							vector2 = (Vector3)quaternion2;
						}
						else
						{
							vector2 = (Vector3)num8;
						}
						goto IL_1999;
						IL_1999:
						bool flag39 = _2.m_value < _1.Length;
						obj9 = !flag39;
						if (obj9 == null)
						{
							object obj57 = _1 + _2.m_value;
							// not recovered: Unmanaged memory load: [v630 @ X21_v10 (UnityEngine.Object)+118]
							object obj58 = 0;
							// not recovered: Unmanaged memory load: [v630 @ X21_v10 (UnityEngine.Object)+118]
							bool flag40 = (nint)0 == 0;
							flag7 = (byte)_2.m_value != 0;
							reference2 = ref _2;
							obj3 = (UnityEngine.Object)66646016;
							if (flag40)
							{
								break;
							}
							obj38 = obj13 ^ 1;
							// not recovered: Unmanaged memory load: [v622 @ X8_v81+18]
							bool flag41 = (nint)obj38 < 0;
							object obj59 = !flag41;
							if (obj59 == null)
							{
								// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+200]
								obj5 = 0;
								// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+201]
								obj50 = 0;
								// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+200]
								object obj60 = (nint)0 | (nint)2;
								// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+201]
								if ((nint)0 == 0)
								{
									// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+200]
									obj11 = 0;
								}
								else
								{
									obj11 = obj60;
								}
								// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+1F8]
								bool flag42 = (nint)0 < (nint)0;
								obj9 = !flag42;
								// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+1F8]
								if ((nint)0 <= (nint)0)
								{
									// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+434]
									obj5 = 0;
									// not recovered: Unmanaged memory load: [v428 @ X23_v10 (UnityEngine.Object)+434]
									if ((nint)0 == 0)
									{
										obj7 = obj12;
										goto IL_1be7;
									}
								}
								obj11 |= 4;
								obj7 = obj12;
								goto IL_1be7;
							}
						}
						goto IL_16d2;
						IL_177a:
						object obj61 = obj14 & 1;
						bool flag43 = obj61 == null;
						object obj62 = !flag43;
						obj13 = 1;
						obj14 = 0;
						num2 = (float)obj3;
						if (obj62 != null)
						{
							continue;
						}
						int value10 = _2.m_value + 1;
						_2.m_value = value10;
						bool flag44 = _2.m_value < _1.Length;
						obj9 = !flag44;
						if (obj9 == null)
						{
							object obj63 = _1 + _2.m_value;
							_ = 72;
							// not recovered: Unmanaged memory load: [v630 @ X21_v10 (UnityEngine.Object)+1D0]
							object obj64 = 0;
							// not recovered: Unmanaged memory load: [v630 @ X21_v10 (UnityEngine.Object)+1D0]
							if ((nint)0 == 0)
							{
								break;
							}
							bool flag45 = flag38;
							object obj65 = 0;
							ref int reference3 = ref reference2;
							UnityEngine.Object obj66 = obj3;
							while (true)
							{
								object obj67 = obj65;
								// not recovered: Unmanaged memory load: [v784 @ X8_v36+18]
								bool flag46 = (nint)obj67 < 0;
								obj9 = !flag46;
								object obj68 = obj65;
								// not recovered: Unmanaged memory load: [v784 @ X8_v36+18]
								flag36 = (nint)obj68 >= 0;
								reference2 = ref reference3;
								obj3 = obj66;
								object obj71;
								if (!flag36)
								{
									object obj69 = obj65;
									// not recovered: Unmanaged memory load: [v784 @ X8_v36+18]
									bool flag47 = (nint)obj69 < 0;
									obj9 = !flag47;
									if (obj9 != null)
									{
										break;
									}
									object obj70 = obj64 + obj65;
									// not recovered: Unmanaged memory load: [v625 @ X8_v37+20]
									obj3 = (UnityEngine.Object)0;
									// not recovered: Unmanaged memory load: [v625 @ X8_v37+20]
									if ((bool)(UnityEngine.Object)0)
									{
										// not recovered: Unmanaged memory load: [v625 @ X8_v37+20]
										bool flag48 = (nint)0 == 0;
										reference2 = ref *(int*)null;
										if (flag48)
										{
											goto end_IL_1d91;
										}
										// not recovered: Unmanaged memory load: [v639 @ X22_v9 (UnityEngine.Object)+219]
										if ((nint)0 != 0)
										{
											// not recovered: Unmanaged memory load: [v639 @ X22_v9 (UnityEngine.Object)+204]
											obj71 = 0;
											// not recovered: Unmanaged memory load: [v639 @ X22_v9 (UnityEngine.Object)+204]
											bool flag49 = (nint)0 < (nint)0;
											// not recovered: Unmanaged memory load: [v639 @ X22_v9 (UnityEngine.Object)+204]
											nint num49 = 0;
											// not recovered: Unmanaged memory load: [v639 @ X22_v9 (UnityEngine.Object)+204]
											object obj72 = num49 ^ 0;
											// not recovered: Unmanaged memory load: [v639 @ X22_v9 (UnityEngine.Object)+204]
											object obj73 = 0 & obj72;
											bool flag50 = (nint)obj73 < 0;
											flag36 = flag49 == flag50;
											// not recovered: Unmanaged memory load: [v639 @ X22_v9 (UnityEngine.Object)+204]
											if ((nint)0 < (nint)0)
											{
												obj71 = 65535;
											}
											goto IL_1dde;
										}
									}
									obj71 = 65535;
									goto IL_1dde;
								}
								bool flag51 = GunHands._0024IVYkWz;
								int num50 = (flag51 ? 1 : 0);
								object obj74 = 0;
								bool flag52 = true;
								while (true)
								{
									// not recovered: Unmanaged memory load: [v630 @ X21_v10 (UnityEngine.Object)+118]
									object obj75 = 0;
									// not recovered: Unmanaged memory load: [v630 @ X21_v10 (UnityEngine.Object)+118]
									if ((nint)0 == 0)
									{
										break;
									}
									object obj76 = obj74;
									// not recovered: Unmanaged memory load: [v575 @ X9_v6+18]
									bool flag53 = (nint)obj76 < 0;
									obj9 = !flag53;
									if (obj9 != null)
									{
										goto end_IL_1c50;
									}
									// not recovered: Unmanaged memory load: [v630 @ X21_v10 (UnityEngine.Object)+118]
									object obj77 = 0 + obj74;
									// not recovered: Unmanaged memory load: [v936 @ X8_v14+20]
									object obj78 = 0;
									// not recovered: Unmanaged memory load: [v936 @ X8_v14+20]
									if ((nint)0 == 0)
									{
										break;
									}
									bool flag54 = (object)obj12 == null;
									object obj79 = !flag54;
									if (obj79 == null)
									{
										obj12 = (UnityEngine.Object)1;
									}
									// not recovered: Unmanaged memory load: [v627 @ X8_v15+38]
									int num51 = _0024oSfSmM((Gun)0);
									object obj80 = obj74 + 1;
									int num52 = num51 << (int)obj80;
									num50 = num52 | num50;
									bool flag55 = !flag52;
									object obj81 = !flag55;
									obj74 = 1;
									flag52 = false;
									if (obj81 == null)
									{
										// not recovered: Unmanaged memory load: [v630 @ X21_v10 (UnityEngine.Object)+1D0]
										object obj82 = 0;
										// not recovered: Unmanaged memory load: [v630 @ X21_v10 (UnityEngine.Object)+1D0]
										if ((nint)0 == 0)
										{
											break;
										}
										// not recovered: Unmanaged memory load: [v628 @ X8_v18+20]
										int num53 = _0024oSfSmM((Gun)0);
										int value11 = _2.m_value + 1;
										_2.m_value = value11;
										bool flag56 = _2.m_value < _1.Length;
										object obj83 = !flag56;
										if (obj83 != null)
										{
											goto end_IL_1c50;
										}
										int num54 = num50 | num53;
										object obj84 = _1 + _2.m_value;
										return;
									}
								}
								goto end_IL_1d91;
								IL_1dde:
								int value12 = _2.m_value + 1;
								_2.m_value = value12;
								bool flag57 = _2.m_value < _1.Length;
								object obj85 = !flag57;
								if (obj85 != null)
								{
									break;
								}
								object obj86 = _1 + _2.m_value;
								int value13 = _2.m_value + 1;
								_2.m_value = value13;
								bool flag58 = _2.m_value < _1.Length;
								obj9 = !flag58;
								if (obj9 != null)
								{
									break;
								}
								object obj87 = obj71 >> 8;
								object obj88 = _1 + _2.m_value;
								obj65++;
								// not recovered: Unmanaged memory load: [v630 @ X21_v10 (UnityEngine.Object)+1D0]
								obj64 = 0;
								// not recovered: Unmanaged memory load: [v630 @ X21_v10 (UnityEngine.Object)+1D0]
								bool flag59 = (nint)0 == 0;
								object obj89 = !flag59;
								reference2 = ref *(int*)null;
								reference3 = ref *(int*)null;
								obj66 = obj3;
								if (obj89 == null)
								{
									goto end_IL_1d91;
								}
								continue;
								end_IL_1c50:
								break;
							}
						}
						goto IL_16d2;
						IL_18d2:
						num8 = num40 + num39;
						object obj90 = num40 & 1;
						if (obj90 != null)
						{
							num40 = num8;
						}
						goto IL_191c;
						IL_1855:
						num8 = num35 + num34;
						object obj91 = num35 & 1;
						if (obj91 != null)
						{
							num35 = num8;
						}
						goto IL_189f;
						continue;
						end_IL_1d91:
						break;
					}
				}
			}
		}
		throw new NullReferenceException();
		IL_16d2:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001204")]
	[Address(RVA = "0x1A3B764", Offset = "0x1A37764", Length = "0x4B8")]
	private void _0024RTgTEF(RemotePlayer _1, _0024VHFNzj _2, byte[] _3, int _4, int _5)
	{
		// not recovered: Unmanaged memory load: [3F8F87C]
		int[] array = (int[])0;
		bool flag = _2 == null;
		WarNet warNet = this;
		int num = _4;
		int num2 = _5;
		object obj = 66646016;
		if (!flag)
		{
			array = _2._0024HgnpmJ;
			bool flag2 = _2._0024HgnpmJ == null;
			warNet = this;
			num = _4;
			num2 = _5;
			obj = 66646016;
			if (!flag2)
			{
				object obj2 = _4 + array.Length;
				object obj3 = obj2 + 1;
				if ((nint)obj3 > _5)
				{
					return;
				}
				object obj5 = default;
				object obj4 = obj5;
				Vector3 vector2 = default;
				Vector3 vector = vector2;
				object obj7 = default;
				object obj6 = obj7;
				object obj9 = default;
				object obj8 = obj9;
				object obj11 = default;
				object obj10 = obj11;
				object obj12 = 0;
				string text2 = default;
				string text = text2;
				UnityEngine.Object obj14 = default;
				UnityEngine.Object obj13 = obj14;
				int num4 = default;
				int num3 = num4;
				int[] array2 = _2._0024HgnpmJ;
				int num5 = _4;
				int num6 = 0;
				object obj15 = 0;
				while (true)
				{
					object obj16 = array2.Length;
					bool flag3 = num6 < array2.Length;
					object obj17 = !flag3;
					object obj18 = num6 - array2.Length;
					bool flag4 = obj18 == null;
					bool flag5 = num6 >= array2.Length;
					obj7 = obj6;
					obj9 = obj8;
					obj11 = obj10;
					text2 = text;
					obj14 = obj13;
					num4 = num3;
					warNet = this;
					array = array2;
					num = num5;
					num2 = num6;
					obj = obj15;
					if (flag5)
					{
						break;
					}
					bool flag6 = _3 == null;
					obj7 = obj6;
					obj9 = obj8;
					obj11 = obj10;
					text2 = text;
					obj14 = obj13;
					num4 = num3;
					warNet = this;
					array = array2;
					num = num5;
					num2 = num6;
					obj = obj15;
					if (flag6)
					{
						goto IL_0907;
					}
					bool flag7 = num5 < _3.Length;
					object obj19 = !flag7;
					if (obj19 == null)
					{
						object obj20 = num5 + 1;
						bool flag8 = (nint)obj20 < _3.Length;
						object obj21 = !flag8;
						if (obj21 == null)
						{
							obj11 = _3 + 32;
							// not recovered: Unmanaged memory load: [v163 @ X11_v2+v360 @ X20_v6 (System.Int32)]
							obj7 = 0;
							// not recovered: Unmanaged memory load: [v163 @ X11_v2+v540 @ X10_v5]
							obj9 = 0;
							// not recovered: Unmanaged memory load: [v163 @ X11_v2+v360 @ X20_v6 (System.Int32)]
							nint num7 = 0;
							// not recovered: Unmanaged memory load: [v163 @ X11_v2+v540 @ X10_v5]
							num4 = (int)(num7 | 0);
							if (num4 == 65535)
							{
								bool flag9 = num6 < array2.Length;
								obj17 = !flag9;
								obj18 = num6 - array2.Length;
								flag4 = obj18 == null;
								if (obj17 != null)
								{
									goto IL_0b69;
								}
								object obj22 = array2 + num6;
								// not recovered: Unmanaged memory load: [v613 @ X8_v67+20]
								array = (int[])0;
								// not recovered: Unmanaged memory load: [v613 @ X8_v67+20]
								object obj23 = 0 & 0x80000000L;
								bool flag10 = obj23 == null;
								object obj24 = !flag10;
								if (obj24 == null)
								{
									bool flag11 = (object)_1 == null;
									text2 = text;
									obj14 = obj13;
									warNet = this;
									num = num5;
									num2 = num6;
									obj = obj15;
									if (flag11)
									{
										goto IL_0907;
									}
									_0024ScvrHs(_1.Id, _2, num6);
								}
							}
							else
							{
								bool flag12 = num6 < array2.Length;
								object obj25 = !flag12;
								if (obj25 != null)
								{
									goto IL_0b69;
								}
								object obj26 = array2 + num6;
								// not recovered: Unmanaged memory load: [v617 @ X8_v22+20]
								array = (int[])0;
								// not recovered: Unmanaged memory load: [v617 @ X8_v22+20]
								bool flag13 = (nint)0 < (nint)num4;
								obj17 = !flag13;
								// not recovered: Unmanaged memory load: [v617 @ X8_v22+20]
								obj18 = -num4;
								// not recovered: Unmanaged memory load: [v617 @ X8_v22+20]
								if ((nint)0 != num4)
								{
									// not recovered: Unmanaged memory load: [v617 @ X8_v22+20]
									object obj27 = 0 & 0x80000000L;
									bool flag14 = obj27 == null;
									object obj28 = !flag14;
									if (obj28 == null)
									{
										bool flag15 = (object)_1 == null;
										text2 = text;
										obj14 = obj13;
										warNet = this;
										num = num5;
										num2 = num6;
										obj = obj15;
										if (!flag15)
										{
											_0024ScvrHs(_1.Id, _2, num6);
											goto IL_050a;
										}
									}
									else
									{
										bool flag16 = (object)_1 == null;
										text2 = text;
										obj14 = obj13;
										warNet = this;
										num = num5;
										num2 = num6;
										obj = obj15;
										if (!flag16)
										{
											goto IL_050a;
										}
									}
									goto IL_0907;
								}
							}
							goto IL_0bac;
						}
					}
					goto IL_0b69;
					IL_050a:
					text2 = _1.Id;
					obj14 = _1.head;
					bool flag17 = obj15 == null;
					object obj29 = !flag17;
					if (obj29 == null)
					{
						// not recovered: Unmanaged memory load: [3CD47C0]
						object obj30 = 0;
						object obj31 = obj30;
						// not recovered: Unmanaged memory load: [v660 @ X0_v60+DC]
						array = (int[])0;
						obj15 = 1;
					}
					bool flag18 = obj14;
					WarNet warNet2;
					if (flag18)
					{
						bool flag19 = (object)_1.head == null;
						warNet = this;
						num = num5;
						num2 = num6;
						obj = obj15;
						if (flag19)
						{
							goto IL_0907;
						}
						Vector3 position = _1.head.position;
						warNet2 = (WarNet)position;
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj32 = 0;
						object obj33 = obj32;
						// not recovered: Unmanaged memory load: [v676 @ X8_v62+98]
						array = (int[])0;
						vector = (Vector3)array;
						warNet2 = (WarNet)flag18;
					}
					bool flag20 = (object)this == null;
					warNet = this;
					num = num5;
					num2 = num6;
					obj = obj15;
					if (!flag20)
					{
						// not recovered: Unmanaged memory load: [3CD4D50]
						object obj34 = 0;
						object obj35 = obj34;
						// not recovered: Unmanaged memory load: [v687 @ X8_v28+98]
						array = (int[])0;
						Gun gun = warNet2._0024dYuzVA(text2, num4, vector, (Quaternion)array);
						bool flag21 = gun;
						bool flag22 = !flag21;
						text = (string)(object)gun;
						obj13 = obj14;
						if (flag22)
						{
							goto IL_0bac;
						}
						bool flag23 = (object)gun == null;
						text2 = (string)(object)gun;
						warNet = this;
						num = num5;
						num2 = num6;
						obj = obj15;
						if (!flag23)
						{
							if (gun._0024BJlIFZ)
							{
								Transform transform = gun.transform;
								bool flag24 = (object)transform == null;
								text2 = (string)(object)gun;
								obj14 = (UnityEngine.Object)(object)_1.Id;
								warNet = this;
								num = num5;
								num2 = num6;
								obj = obj15;
								if (flag24)
								{
									goto IL_0907;
								}
								Vector3 position2 = transform.position;
								bool flag25 = obj4 == null;
								object obj36 = !flag25;
								if (obj36 == null)
								{
									obj4 = 1;
								}
								bool flag26 = _0024uJNaVh._0024GeBMpQ(_1.Id, vector, 5f);
								bool flag27 = !flag26;
								text = (string)(object)gun;
								obj13 = (UnityEngine.Object)(object)_1.Id;
								if (flag27)
								{
									goto IL_0bac;
								}
								// not recovered: Unmanaged memory load: [3CD54E0]
								obj16 = 0;
								bool flag28 = obj12 == null;
								object obj37 = !flag28;
								if (obj37 == null)
								{
									obj12 = 1;
								}
								object obj38 = obj16;
								obj14 = (UnityEngine.Object)(object)_1.Id;
								// not recovered: Unmanaged memory load: [v765 @ X0_v36+98]
								object obj39 = 0;
								if ((bool)(UnityEngine.Object)obj39)
								{
									// not recovered: Unmanaged memory load: [3CD54E0]
									object obj40 = 0;
									object obj41 = obj40;
									// not recovered: Unmanaged memory load: [v787 @ X0_v41+98]
									array = (int[])0;
									bool flag29 = array == null;
									text2 = (string)(object)gun;
									warNet = this;
									num = num5;
									num2 = num6;
									obj = obj15;
									if (flag29)
									{
										goto IL_0907;
									}
									((GunHands)(object)array)._0024cEkPnQ(gun);
								}
							}
							_0024taarnF(_1.Id, gun);
							array = _2._0024HgnpmJ;
							bool flag30 = _2._0024HgnpmJ == null;
							text2 = (string)(object)gun;
							warNet = this;
							num = num5;
							num2 = num6;
							obj = obj15;
							if (!flag30)
							{
								obj16 = array.Length;
								bool flag31 = num6 < array.Length;
								obj17 = !flag31;
								obj18 = num6 - array.Length;
								flag4 = obj18 == null;
								if (obj17 != null)
								{
									goto IL_0b69;
								}
								object obj42 = _2._0024HgnpmJ + num6;
								text = (string)(object)gun;
								obj13 = obj14;
								goto IL_0bac;
							}
						}
					}
					goto IL_0907;
					IL_0bac:
					array = _2._0024HgnpmJ;
					num2 = num6 + 1;
					num = num5 + 2;
					bool flag32 = _2._0024HgnpmJ == null;
					object obj43 = !flag32;
					text2 = text;
					obj14 = obj13;
					warNet = this;
					obj = obj15;
					obj6 = obj7;
					obj8 = obj9;
					obj10 = obj11;
					num3 = num4;
					array2 = _2._0024HgnpmJ;
					num5 = num;
					num6 = num2;
					if (obj43 != null)
					{
						continue;
					}
					goto IL_0907;
				}
				goto IL_0915;
			}
		}
		goto IL_0907;
		IL_0907:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0915;
		IL_0b69:
		throw new IndexOutOfRangeException();
		IL_0915:
		if (_3 != null)
		{
			bool flag33 = num < _3.Length;
			object obj17 = !flag33;
			object obj18 = num - _3.Length;
			bool flag4 = obj18 == null;
			if (obj17 != null)
			{
				goto IL_0b69;
			}
			object obj44 = _3 + num;
			obj = obj44 + 32;
			array = (int[])(obj & 1);
			_2._0024WIktdh = (byte)(int)array != 0;
			if ((object)_1 != null)
			{
				string text2 = null;
				UnityEngine.Object obj14 = null;
				object obj16 = 1;
				while (true)
				{
					array = _2._0024JYprTs;
					if (_2._0024JYprTs == null)
					{
						break;
					}
					bool flag34 = (nint)text2 < array.Length;
					object obj45 = !flag34;
					if (obj45 == null)
					{
						bool flag35 = num < _3.Length;
						obj17 = !flag35;
						obj18 = num - _3.Length;
						flag4 = obj18 == null;
						if (obj17 == null)
						{
							object obj46 = _2._0024JYprTs + text2;
							warNet = (WarNet)(object)_1.Id;
							int num4 = (int)obj;
							// not recovered: Unmanaged memory load: [v610 @ X8_v10+20]
							num2 = 0;
							bool flag36 = (object)obj14 == null;
							object obj47 = !flag36;
							if (obj47 == null)
							{
								obj14 = (UnityEngine.Object)1;
							}
							object obj48 = text2 + 1;
							int _6 = num4 >> (int)obj48;
							_0024lgedBM((string)(object)warNet, num2, _6);
							object obj49 = obj16 & 1;
							bool flag37 = obj49 == null;
							object obj50 = !flag37;
							text2 = (string)1;
							obj16 = 0;
							if (obj50 != null)
							{
								continue;
							}
							array = _2._0024HgnpmJ;
							bool flag38 = _2._0024HgnpmJ == null;
							text2 = (string)1;
							obj16 = 0;
							if (flag38)
							{
								break;
							}
							bool flag39 = num < _3.Length;
							object obj51 = !flag39;
							if (obj51 == null)
							{
								int _7 = obj >> 3;
								_0024lgedBM(_1.Id, array[0], _7);
								return;
							}
						}
					}
					goto IL_0b69;
				}
			}
		}
		goto IL_0907;
	}

	[Token(Token = "0x6001205")]
	[Address(RVA = "0x1A3B6DC", Offset = "0x1A376DC", Length = "0x88")]
	private static int _0024oSfSmM(Gun _1)
	{
		if ((bool)_1)
		{
			if ((object)_1 != null)
			{
				bool flag = _1._0024rmOuMZ;
				return (flag | _1._0024LvIKCD) ? 1 : 0;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
		return 0;
	}

	[Token(Token = "0x6001206")]
	[Address(RVA = "0x1A3BE44", Offset = "0x1A37E44", Length = "0x1A4")]
	private static void _0024lgedBM(string _1, int _2, int _3)
	{
		int num = (int)(_2 & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		UnityEngine.Object obj2;
		if (obj != null)
		{
			obj2 = null;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD52E0]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v66 @ X8_v12+98]
			object obj5 = 0;
			if (!(UnityEngine.Object)obj5)
			{
				bool flag2 = (UnityEngine.Object)null;
				bool flag3 = !flag2;
				object obj6 = !flag3;
				if (obj6 == null)
				{
					return;
				}
				throw new NullReferenceException();
			}
			object obj7 = obj3;
			// not recovered: Unmanaged memory load: [v172 @ X8_v16+98]
			object obj8 = 0;
			Gun gun = ((Armory)obj8)._0024EQNKxJ(_2);
			obj2 = gun;
		}
		if (!obj2)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v94 @ X21_v2 (UnityEngine.Object)+208]
		bool flag4 = (string)0 != _1;
		bool flag5 = !flag4;
		object obj9 = !flag5;
		if (obj9 == null)
		{
			int num2 = _3 & 8;
			bool flag6 = ((Gun)obj2)._0024rmOuMZ;
			int num3 = _3 & 1;
			bool flag7 = num3 == 0;
			object obj10 = flag7 ^ flag6;
			object obj11 = obj10 & 1;
			bool flag8 = obj11 == null;
			object obj12 = !flag8;
			if (obj12 == null)
			{
				bool _4 = (byte)(_3 & 1) != 0;
				((Gun)obj2)._0024ULcJPC(_4, 1f);
			}
			// not recovered: Unmanaged memory load: [v94 @ X21_v2 (UnityEngine.Object)+220]
			if ((nint)0 != num2)
			{
				bool flag9 = num2 == 0;
				bool _5 = !flag9;
				((Gun)obj2)._0024AByZjD(_5);
			}
		}
	}

	[Token(Token = "0x6001207")]
	[Address(RVA = "0x1A3BC1C", Offset = "0x1A37C1C", Length = "0x228")]
	private void _0024ScvrHs(string _1, _0024VHFNzj _2, int _3)
	{
		if (_2 != null)
		{
			int[] array = _2._0024HgnpmJ;
			if (_2._0024HgnpmJ != null)
			{
				bool flag = array.Length < _3;
				object obj = !flag;
				object obj2 = array.Length - _3;
				bool flag2 = obj2 == null;
				object obj3 = ~obj;
				object obj4 = obj3 | flag2;
				if (obj4 != null)
				{
					goto IL_03ad;
				}
				object obj5 = _2._0024HgnpmJ + _3;
				_ = 4294967295L;
				// not recovered: Unmanaged memory load: [v190 @ X8_v6+20]
				int num = 0;
				bool flag3 = num == 0;
				object obj6 = !flag3;
				if (obj6 != null)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CD52E0]
				object obj7 = 0;
				object obj8 = obj7;
				// not recovered: Unmanaged memory load: [v287 @ X8_v10+98]
				object obj9 = 0;
				if (!(UnityEngine.Object)obj9)
				{
					return;
				}
				object obj10 = obj7;
				// not recovered: Unmanaged memory load: [v303 @ X8_v14+98]
				object obj11 = 0;
				if (obj11 != null)
				{
					// not recovered: Unmanaged memory load: [v190 @ X8_v6+20]
					Gun gun = ((Armory)obj11)._0024EQNKxJ(0);
					if (!gun)
					{
						return;
					}
					if ((object)gun != null)
					{
						bool flag4 = gun._0024CsvEfN != _1;
						bool flag5 = !flag4;
						object obj12 = !flag5;
						if (obj12 != null)
						{
							return;
						}
						int[] array2 = _2._0024JYprTs;
						if (_2._0024JYprTs != null)
						{
							int num2 = array2[0];
							// not recovered: Unmanaged memory load: [v190 @ X8_v6+20]
							if ((nint)num2 == 0)
							{
								return;
							}
							int num3 = array2[1];
							// not recovered: Unmanaged memory load: [v190 @ X8_v6+20]
							if ((nint)num3 == 0)
							{
								return;
							}
							// not recovered: Unmanaged memory load: [3CD7C18]
							object obj13 = 0;
							_0024grjrgW obj14 = new _0024grjrgW();
							if (obj14 != null)
							{
								object obj15 = obj14 + 16;
								obj15 = gun;
								// not recovered: Method not found @1833880
								object obj16 = obj14 + 24;
								obj16 = _1;
								// not recovered: Method not found @1833880
								float time = Time.time;
								// not recovered: Unmanaged memory load: [v190 @ X8_v6+20]
								int num4 = (int)((nint)0 >> 9);
								float num5 = time;
								// not recovered: Unmanaged memory load: [A1D960]
								float num6 = num5 + 0f;
								bool flag6 = num4 < 80;
								object obj17 = !flag6;
								object obj18 = num4 - 80;
								bool flag7 = obj18 == null;
								object obj19 = !flag7;
								object obj20 = obj17 & obj19;
								if (_0024rRqqcO != null)
								{
									// not recovered: Unmanaged memory load: [3CD7C08]
									object obj21 = 0;
									// not recovered: Method not found @15D4C9C
									return;
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_03ad;
		IL_03ad:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001208")]
	[Address(RVA = "0x1A37FB0", Offset = "0x1A33FB0", Length = "0x208")]
	private void _0024Ppxhyw(string _1, _0024VHFNzj _2, int _3)
	{
		if (_2 != null)
		{
			int[] array = _2._0024HgnpmJ;
			if (_2._0024HgnpmJ != null)
			{
				bool flag = array.Length < _3;
				object obj = !flag;
				object obj2 = array.Length - _3;
				bool flag2 = obj2 == null;
				object obj3 = ~obj;
				object obj4 = obj3 | flag2;
				if (obj4 != null)
				{
					goto IL_0326;
				}
				object obj5 = _2._0024HgnpmJ + _3;
				_ = 4294967295L;
				// not recovered: Unmanaged memory load: [v153 @ X8_v6+20]
				int num = 0;
				bool flag3 = num == 0;
				object obj6 = !flag3;
				if (obj6 != null)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CD52E0]
				object obj7 = 0;
				object obj8 = obj7;
				// not recovered: Unmanaged memory load: [v237 @ X8_v10+98]
				object obj9 = 0;
				if (!(UnityEngine.Object)obj9)
				{
					return;
				}
				object obj10 = obj7;
				// not recovered: Unmanaged memory load: [v253 @ X8_v14+98]
				object obj11 = 0;
				if (obj11 != null)
				{
					// not recovered: Unmanaged memory load: [v153 @ X8_v6+20]
					Gun gun = ((Armory)obj11)._0024EQNKxJ(0);
					if (!gun)
					{
						return;
					}
					if ((object)gun != null)
					{
						bool flag4 = gun._0024BJlIFZ;
						bool flag5 = !flag4;
						object obj12 = !flag5;
						if (obj12 != null || gun._0024CsvEfN != _1)
						{
							return;
						}
						bool flag6 = Traitors._0024RNniif;
						// not recovered: Unmanaged memory load: [v153 @ X8_v6+20]
						int num2 = (int)((nint)0 >> 9);
						bool flag7 = num2 < 80;
						object obj13 = !flag7;
						object obj14 = num2 - 80;
						bool flag8 = obj14 == null;
						object obj15 = !flag8;
						object obj16 = obj13 & obj15;
						if (obj16 == null)
						{
							bool flag9 = !flag6;
							object obj17 = !flag9;
							if (obj17 == null)
							{
								_0024zVErJi(gun);
								return;
							}
						}
						if (_0024zIalfZ != null)
						{
							bool flag10 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024zIalfZ).Remove((System.__Canon)(object)gun);
							if (_0024QSBBUj != null)
							{
								bool flag11 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024QSBBUj).Remove((System.__Canon)(object)gun);
								object obj18 = obj7;
								// not recovered: Unmanaged memory load: [v280 @ X8_v19+98]
								object obj19 = 0;
								if (obj19 != null)
								{
									((Armory)obj19)._0024xtDVgV(gun);
									return;
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0326;
		IL_0326:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001209")]
	[Address(RVA = "0x1A39F08", Offset = "0x1A35F08", Length = "0xAC")]
	private static bool _0024CJNlhI(_0024VHFNzj _1, int _2)
	{
		bool flag = _1 == null;
		bool result = false;
		if (!flag)
		{
			int num = (int)(_2 & 0x80000000L);
			bool flag2 = num == 0;
			object obj = !flag2;
			result = false;
			if (obj == null)
			{
				int[] array = _1._0024JYprTs;
				if (_1._0024JYprTs != null)
				{
					if (array.Length != 0)
					{
						if (array[0] == _2)
						{
							goto IL_0125;
						}
						if (array.Length != 1)
						{
							if (array[1] == _2)
							{
								goto IL_0125;
							}
							int[] array2 = _1._0024HgnpmJ;
							if (_1._0024HgnpmJ == null)
							{
								goto IL_0253;
							}
							if (array2.Length < 1)
							{
								result = false;
								goto IL_0261;
							}
							object obj2 = ~array2.Length;
							object obj3 = array2.Length & obj2;
							object obj4 = obj3 - 1;
							object obj5 = 0;
							while (array2.Length != (nint)obj5)
							{
								object obj6 = (object)_1._0024HgnpmJ + obj5;
								// not recovered: Unmanaged memory load: [v210 @ X12_v5+20]
								bool flag3 = (nint)0 == _2;
								result = flag3;
								if (!flag3)
								{
									object obj7 = obj5 + 1;
									bool flag4 = obj4 != obj5;
									obj5 = obj7;
									if (flag4)
									{
										continue;
									}
									result = flag3;
								}
								goto IL_0261;
							}
						}
					}
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
				}
				goto IL_0253;
			}
		}
		goto IL_0261;
		IL_0125:
		result = true;
		goto IL_0261;
		IL_0261:
		return result;
		IL_0253:
		NullReferenceException ex2 = new NullReferenceException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x600120A")]
	[Address(RVA = "0x1A38994", Offset = "0x1A34994", Length = "0x33C")]
	private void _0024QFEJjM(_0024VHFNzj _1, bool _2, float _3)
	{
		bool flag = _1._0024lOwLGO;
		bool flag2 = !flag;
		UnityEngine.Object obj = null;
		if (!flag2)
		{
			RemotePlayer remotePlayer = _1._0024lOwLGO;
			obj = remotePlayer.head;
		}
		if (!obj)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v365 @ X8_v11+98]
		object obj4 = 0;
		if (!(UnityEngine.Object)obj4)
		{
			return;
		}
		float num = GunHands._0024odnYlF((Transform)obj);
		float num2;
		if (~(_1._0024NgWvPu ? 1u : 0u) == 0)
		{
			num2 = _1._0024vzDnvD;
		}
		else
		{
			_1._0024NgWvPu = true;
			num2 = num;
		}
		float num3 = _3 * -12f;
		// not recovered: Method not found @3AE3DA0
		float num4 = num - num2;
		float num5 = num4 / 1.13587E+09f;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		float num6 = num5 * 1.13587E+09f;
		float num7 = num4 - num6;
		double num8 = 1.0 - (double)num3;
		bool flag3 = num7 < 0f;
		double num9 = 0.0;
		if (!flag3)
		{
			bool flag4 = num7 > 1.13587E+09f;
			double num10 = 1135869952.0;
			if (!flag4)
			{
				bool flag5 = !(num7 > 1.1274813E+09f);
				num10 = num7;
				num9 = num7;
				if (flag5)
				{
					goto IL_056e;
				}
			}
			num9 = num10 + 3283353600.0;
		}
		goto IL_056e;
		IL_056e:
		bool flag6 = num8 < 0.0;
		double num11 = 0.0;
		if (!flag6)
		{
			bool flag7 = !(num8 > 1.0);
			num11 = num8;
			if (!flag7)
			{
				num11 = 1.0;
			}
		}
		double num12 = num9 * num11;
		float num13 = (_1._0024vzDnvD = num2 + (float)num12);
		Vector3 vector = GunHands._0024HBTQUV((Transform)obj);
		int[] array = _1._0024HgnpmJ;
		Quaternion _4 = (Quaternion)0;
		Vector3 _5 = (Vector3)0;
		object obj5 = 8;
		while (true)
		{
			object obj6 = obj5 - 8;
			if ((nint)obj6 >= array.Length)
			{
				return;
			}
			bool flag8 = (nint)obj6 < array.Length;
			object obj7 = !flag8;
			if (obj7 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v285 @ X8_v21 (System.Int32[])+v101 @ X25_v5*4]
			int num14 = 0;
			bool flag9 = num14 == 0;
			object obj8 = !flag9;
			if (obj8 == null)
			{
				// not recovered: Unmanaged memory load: [3F8F49D]
				bool flag10 = (nint)0 == 0;
				object obj9 = !flag10;
				int[] array2 = array;
				if (obj9 == null)
				{
					array2 = _1._0024HgnpmJ;
					_ = 1;
				}
				bool flag11 = (nint)obj6 < array2.Length;
				object obj10 = !flag11;
				if (obj10 != null)
				{
					break;
				}
				object obj11 = obj2;
				// not recovered: Unmanaged memory load: [v536 @ X9_v10+98]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v224 @ X8_v25 (System.Int32[])+v101 @ X25_v5*4]
				Gun gun = ((Armory)obj12)._0024EQNKxJ(0);
				if ((bool)gun)
				{
					RemotePlayer remotePlayer2 = _1._0024lOwLGO;
					bool flag12 = gun._0024CsvEfN != remotePlayer2.Id;
					bool flag13 = !flag12;
					object obj13 = !flag13;
					if (obj13 == null)
					{
						if (_2)
						{
							gun._0024lMBnxl(_1._0024WIktdh);
							bool flag14 = (byte)(~(_1._0024WIktdh ? 1u : 0u)) != 0;
							object obj14 = !flag14;
							if (obj14 == null)
							{
								GunHands._0024vwHEps((Vector3)num13, _1._0024vzDnvD, out _5, out _4);
								Transform transform = gun.transform;
								transform.SetPositionAndRotation(_5, _4);
								object obj15 = 0;
								num9 = 0.0;
							}
						}
						else
						{
							gun._0024lMBnxl(_1: true);
						}
					}
				}
			}
			array = _1._0024HgnpmJ;
			obj5++;
			bool flag15 = _1._0024HgnpmJ == null;
			object obj16 = !flag15;
			if (obj16 == null)
			{
				throw new NullReferenceException();
			}
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600120B")]
	[Address(RVA = "0x1A3BFE8", Offset = "0x1A37FE8", Length = "0xD4")]
	public void _0024swHltg(RemotePlayer _1, byte[] _2, int _3, int _4)
	{
		if (_3 >= _4)
		{
			return;
		}
		if (_2 != null)
		{
			bool flag = _2.Length < _3;
			object obj = !flag;
			object obj2 = _2.Length - _3;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 != null)
			{
				goto IL_019d;
			}
			object obj5 = _2 + _3;
			// not recovered: Unmanaged memory load: [v185 @ X8_v5+20]
			if ((nint)0 != 71)
			{
				return;
			}
			if ((object)_1 != null)
			{
				_0024VHFNzj obj6 = _0024OCqdvU(_1.Id);
				if (obj6 != null)
				{
					int _5 = _3 + 1;
					_0024FAsvMK = -1;
					_0024bqQNyy(_1, obj6, _2, _5, _4);
					if (_0024FAsvMK >= 1)
					{
						_0024RTgTEF(_1, obj6, _2, _0024FAsvMK, _4);
					}
				}
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_019d;
		IL_019d:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600120C")]
	[Address(RVA = "0x1A3C0BC", Offset = "0x1A380BC", Length = "0x688")]
	private void _0024bqQNyy(RemotePlayer _1, _0024VHFNzj _2, byte[] _3, int _4, int _5)
	{
		object obj = 0;
		object obj2 = 40;
		int num = 0;
		object obj3 = 0;
		object obj4 = 0;
		object obj5 = 0;
		object obj6 = 65535;
		object obj7 = 0;
		int num2 = default;
		int _6 = num2;
		WarNet warNet = this;
		object obj8 = 66646016;
		Quaternion quaternion = default;
		object obj17 = default;
		object obj18 = default;
		object obj45 = default;
		object obj47 = default;
		object obj49 = default;
		while (true)
		{
			int num3 = _6 + 2;
			if (num3 > _5)
			{
				break;
			}
			bool flag = _6 < _3.Length;
			object obj9 = !flag;
			float num6;
			Gun gun;
			object obj43;
			object obj44;
			object obj46;
			object obj48;
			WarNet warNet3;
			if (obj9 == null)
			{
				object obj10 = _6 + 1;
				bool flag2 = (nint)obj10 < _3.Length;
				object obj11 = !flag2;
				if (obj11 == null)
				{
					object obj12 = _3 + 32;
					// not recovered: Unmanaged memory load: [v323 @ X11_v6+v215 @ stack_-A4_v2 (System.Int32)]
					nint num4 = 0;
					// not recovered: Unmanaged memory load: [v323 @ X11_v6+v832 @ X10_v5]
					int num5 = (int)(num4 | 0);
					if (num5 == (nint)obj6)
					{
						int[] array = _2._0024JYprTs;
						bool flag3 = num < array.Length;
						object obj13 = !flag3;
						if (obj13 == null)
						{
							object obj14 = array + num;
							// not recovered: Unmanaged memory load: [v939 @ X8_v98+20]
							object obj15 = 0 & 0x80000000L;
							bool flag4 = obj15 == null;
							object obj16 = !flag4;
							quaternion = quaternion;
							obj17 = obj17;
							obj18 = obj18;
							_6 = num3;
							if (obj16 == null)
							{
								warNet._0024CZyywp(_1.Id, _2, num, _4: false);
								quaternion = quaternion;
								obj17 = obj17;
								obj18 = obj18;
								num2 = 0;
								_6 = num3;
							}
							goto IL_0b63;
						}
					}
					else
					{
						object obj19 = _6 + 26;
						if ((nint)obj19 > _5)
						{
							break;
						}
						bool flag5 = obj7 == null;
						object obj20 = !flag5;
						if (obj20 == null)
						{
							obj7 = 1;
						}
						Vector3 vector = _0024MCorJX(_3, ref _6, 1000f);
						Quaternion quaternion2 = _0024KlejpE(_3, ref _6);
						bool flag6 = _6 < _3.Length;
						object obj21 = !flag6;
						if (obj21 == null)
						{
							object obj22 = _6 + 1;
							bool flag7 = (nint)obj22 < _3.Length;
							object obj23 = !flag7;
							if (obj23 == null)
							{
								object obj24 = _6 + 2;
								bool flag8 = (nint)obj24 < _3.Length;
								object obj25 = !flag8;
								if (obj25 == null)
								{
									object obj26 = (object)_3 + obj22;
									object obj27 = (object)_3 + obj24;
									object obj28 = _3 + _6;
									object obj29 = _6 + 3;
									bool flag9 = (nint)obj29 < _3.Length;
									object obj30 = !flag9;
									if (obj30 == null)
									{
										object obj31 = (object)_3 + obj29;
										// not recovered: Unmanaged memory load: [v995 @ X8_v17+20]
										obj8 = 0;
										Vector3 vector2 = _0024MCorJX(_3, ref _6, 1000f);
										int[] array2 = _2._0024JYprTs;
										bool flag10 = num < array2.Length;
										object obj32 = !flag10;
										if (obj32 == null)
										{
											object obj33 = array2 + num;
											// not recovered: Unmanaged memory load: [v998 @ X8_v20+20]
											bool flag11 = (nint)0 == num5;
											num6 = 1.1488461E+09f;
											if (!flag11)
											{
												// not recovered: Unmanaged memory load: [v998 @ X8_v20+20]
												object obj34 = 0 & 0x80000000L;
												bool flag12 = obj34 == null;
												object obj35 = !flag12;
												if (obj35 == null)
												{
													warNet._0024CZyywp(_1.Id, _2, num, _4: false);
													num2 = 0;
												}
												bool flag13 = obj5 == null;
												object obj36 = !flag13;
												if (obj36 == null)
												{
													obj5 = 1;
												}
												bool flag14 = _1.head;
												Vector3 vector3;
												WarNet warNet2;
												if (flag14)
												{
													Vector3 position = _1.head.position;
													obj17 = obj17;
													obj18 = obj18;
													vector3 = (Vector3)1148846080;
													warNet2 = (WarNet)position;
													warNet = this;
												}
												else
												{
													// not recovered: Unmanaged memory load: [3CD4870]
													object obj37 = 0;
													object obj38 = obj37;
													// not recovered: Unmanaged memory load: [v1042 @ X8_v87+98]
													object obj39 = 0;
													vector3 = (Vector3)obj39;
													// not recovered: Unmanaged memory load: [v1043 @ X8_v88+4]
													obj18 = 0;
													// not recovered: Unmanaged memory load: [v1043 @ X8_v88+8]
													obj17 = 0;
													warNet2 = (WarNet)flag14;
													warNet = this;
												}
												// not recovered: Unmanaged memory load: [3CD4D50]
												object obj40 = 0;
												object obj41 = obj40;
												// not recovered: Unmanaged memory load: [v1056 @ X8_v42+98]
												object obj42 = 0;
												quaternion = (Quaternion)obj42;
												gun = warNet2._0024dYuzVA(_1.Id, num5, vector3, (Quaternion)obj42);
												if ((bool)gun)
												{
													if (!gun._0024BJlIFZ)
													{
														goto IL_06cd;
													}
													string text = warNet._0024IVYkWz;
													bool flag15 = text == null;
													obj43 = obj;
													obj44 = obj45;
													obj46 = obj47;
													obj48 = obj49;
													warNet3 = warNet;
													if (flag15)
													{
														goto IL_0653;
													}
													int num7 = string.CompareOrdinal(_1.Id, text);
													if (num7 <= 0)
													{
														Transform transform = gun.transform;
														Vector3 position2 = transform.position;
														bool flag16 = obj == null;
														object obj50 = !flag16;
														if (obj50 == null)
														{
															obj = 1;
														}
														bool flag17 = _0024uJNaVh._0024GeBMpQ(_1.Id, vector3, 5f);
														bool flag18 = !flag17;
														obj43 = obj;
														obj44 = obj45;
														obj46 = obj47;
														obj48 = obj49;
														warNet3 = this;
														quaternion = (Quaternion)5.0;
														warNet = this;
														if (!flag18)
														{
															goto IL_0653;
														}
													}
												}
												obj6 = 65535;
												goto IL_0b63;
											}
											goto IL_0bfe;
										}
									}
								}
							}
						}
					}
				}
			}
			goto IL_0ae9;
			IL_0b63:
			num++;
			obj2 += 12;
			obj3 += 16;
			if (num != 2)
			{
				continue;
			}
			if (_6 >= _5)
			{
				break;
			}
			bool flag19 = _6 < _3.Length;
			object obj51 = !flag19;
			if (obj51 == null)
			{
				object obj52 = _3 + _6;
				// not recovered: Unmanaged memory load: [v991 @ X9_v8+20]
				if ((nint)0 == 72)
				{
					int num8 = _6 + 1;
					warNet._0024FAsvMK = num8;
				}
				break;
			}
			goto IL_0ae9;
			IL_06cd:
			warNet._0024taarnF(_1.Id, gun);
			int[] array3 = _2._0024JYprTs;
			bool flag20 = num < array3.Length;
			object obj53 = !flag20;
			if (obj53 == null)
			{
				object obj54 = array3 + num;
				bool[] array4 = _2._0024yQOvLi;
				bool flag21 = num < array4.Length;
				object obj55 = !flag21;
				if (obj55 == null)
				{
					object obj56 = array4 + num;
					_ = 1;
					obj6 = 65535;
					num6 = 1.1488461E+09f;
					goto IL_0bfe;
				}
			}
			goto IL_0ae9;
			IL_0ae9:
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			throw new NullReferenceException();
			IL_0653:
			bool flag22 = obj4 == null;
			object obj57 = !flag22;
			if (obj57 == null)
			{
				obj4 = 1;
			}
			// not recovered: Unmanaged memory load: [3CD54E0]
			object obj58 = 0;
			object obj59 = obj58;
			// not recovered: Unmanaged memory load: [v1150 @ X0_v35+98]
			object obj60 = 0;
			bool flag23 = (UnityEngine.Object)obj60;
			bool flag24 = !flag23;
			obj = obj43;
			obj45 = obj44;
			obj47 = obj46;
			obj49 = obj48;
			warNet = warNet3;
			if (!flag24)
			{
				// not recovered: Unmanaged memory load: [3CD54E0]
				object obj61 = 0;
				object obj62 = obj61;
				// not recovered: Unmanaged memory load: [v1206 @ X0_v40+98]
				object obj63 = 0;
				((GunHands)obj63)._0024cEkPnQ(gun);
				obj = obj43;
				obj45 = obj44;
				obj47 = obj46;
				obj49 = obj48;
				warNet = warNet3;
			}
			goto IL_06cd;
			IL_0bfe:
			Vector3[] array5 = _2._0024YwWuQZ;
			bool flag25 = num < array5.Length;
			object obj64 = !flag25;
			if (obj64 == null)
			{
				object obj65 = (object)array5 + obj2;
				_ = 1148846080;
				obj65 = obj17;
				Quaternion[] array6 = _2._0024nUejkg;
				bool flag26 = num < array6.Length;
				object obj66 = !flag26;
				if (obj66 == null)
				{
					object obj67 = (object)array6 + obj3;
					_ = 1148846080;
					float[] array7 = _2._0024faTWOc;
					bool flag27 = num < array7.Length;
					object obj68 = !flag27;
					if (obj68 == null)
					{
						object obj69 = array7 + num;
						// not recovered: Unmanaged memory load: [v148 @ X13_v5+20]
						object obj70 = (nint)0 / (nint)1132396544;
						float[] array8 = _2._0024IxlCfN;
						bool flag28 = num < array8.Length;
						object obj71 = !flag28;
						if (obj71 == null)
						{
							object obj72 = array8 + num;
							// not recovered: Unmanaged memory load: [v559 @ X12_v7+20]
							object obj73 = (nint)0 / (nint)1132396544;
							float[] array9 = _2._0024lPYSGQ;
							bool flag29 = num < array9.Length;
							object obj74 = !flag29;
							if (obj74 == null)
							{
								object obj75 = array9 + num;
								// not recovered: Unmanaged memory load: [v701 @ X11_v9+20]
								quaternion = (Quaternion)((nint)0 / (nint)1132396544);
								int[] array10 = _2._0024BQyNnk;
								bool flag30 = num < array10.Length;
								object obj76 = !flag30;
								if (obj76 == null)
								{
									object obj77 = array10 + num;
									Vector3[] array11 = _2._0024HsyfQr;
									bool flag31 = num < array11.Length;
									object obj78 = !flag31;
									if (obj78 == null)
									{
										object obj79 = (object)array11 + obj2;
										obj79 = obj17;
										obj17 = obj17;
										obj18 = obj18;
										Vector3 vector3 = (Vector3)num6;
										goto IL_0b63;
									}
								}
							}
						}
					}
				}
			}
			goto IL_0ae9;
		}
	}

	[Token(Token = "0x600120D")]
	[Address(RVA = "0x1A3B55C", Offset = "0x1A3755C", Length = "0xA8")]
	private static void _0024tHepou(byte[] _1, ref int _2, Vector3 _3, float _4)
	{
		float _5 = (float)_3 * _4;
		_0024rpryjo(_1, ref _2, _5);
		object obj = default;
		float _6 = (float)obj * _4;
		_0024rpryjo(_1, ref _2, _6);
		object obj2 = default;
		float _7 = (float)obj2 * _4;
		_0024rpryjo(_1, ref _2, _7);
	}

	[Token(Token = "0x600120E")]
	[Address(RVA = "0x1A3C744", Offset = "0x1A38744", Length = "0xAC")]
	private static Vector3 _0024MCorJX(byte[] _1, ref int _2, float _3)
	{
		float num = _0024RRAluS(_1, ref _2);
		float num2 = _0024RRAluS(_1, ref _2);
		float num3 = _0024RRAluS(_1, ref _2);
		return (Vector3)_1;
	}

	[Token(Token = "0x600120F")]
	[Address(RVA = "0x1A3B604", Offset = "0x1A37604", Length = "0xD8")]
	private static void _0024CDRCzP(byte[] _1, ref int _2, Quaternion _3)
	{
		object obj = default;
		bool flag = (nint)obj >= 0;
		Quaternion quaternion = _3;
		object obj3 = default;
		object obj2 = obj3;
		object obj5 = default;
		object obj4 = obj5;
		object obj6 = obj;
		if (!flag)
		{
			quaternion = (Quaternion)(0 - _3);
			obj2 = 0 - obj3;
			obj4 = 0 - obj5;
			obj6 = 0 - obj;
		}
		float num = (float)quaternion;
		// not recovered: Unmanaged memory load: [A1D8E4]
		float _4 = num * 0f;
		_0024rpryjo(_1, ref _2, _4);
		float num2 = (float)obj2;
		// not recovered: Unmanaged memory load: [A1D8E4]
		float _5 = num2 * 0f;
		_0024rpryjo(_1, ref _2, _5);
		float num3 = (float)obj4;
		// not recovered: Unmanaged memory load: [A1D8E4]
		float _6 = num3 * 0f;
		_0024rpryjo(_1, ref _2, _6);
		float num4 = (float)obj6;
		// not recovered: Unmanaged memory load: [A1D8E4]
		float _7 = num4 * 0f;
		_0024rpryjo(_1, ref _2, _7);
	}

	[Token(Token = "0x6001210")]
	[Address(RVA = "0x1A3C7F0", Offset = "0x1A387F0", Length = "0x108")]
	private static Quaternion _0024KlejpE(byte[] _1, ref int _2)
	{
		float num = _0024RRAluS(_1, ref _2);
		float num2 = _0024RRAluS(_1, ref _2);
		float num3 = _0024RRAluS(_1, ref _2);
		float num4 = _0024RRAluS(_1, ref _2);
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF14]
		object obj = default;
		if ((nint)obj < 0)
		{
		}
		return (Quaternion)_1;
	}

	[Token(Token = "0x6001211")]
	[Address(RVA = "0x1A3C8F8", Offset = "0x1A388F8", Length = "0x140")]
	private static void _0024rpryjo(byte[] _1, ref int _2, float _3)
	{
		// not recovered: Method not found @3AE3D50
		double num;
		float num2;
		float num3 = default;
		if (_3 < 0f)
		{
			if ((double)_3 == -0.5)
			{
				num = -1.0;
				num2 = num3;
				goto IL_0209;
			}
			num2 = _3 + -0.5f;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
		}
		else
		{
			if ((double)_3 == 0.5)
			{
				num = 1.0;
				num2 = num3;
				goto IL_0209;
			}
			num2 = _3 + 0.5f;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		}
		goto IL_0253;
		IL_0209:
		double num4 = (double)num2 + num;
		object obj = num2 & 1;
		bool flag = obj == null;
		object obj2 = !flag;
		if (obj2 != null)
		{
			num2 = (float)num4;
		}
		goto IL_0253;
		IL_0253:
		int value = _2.m_value + 1;
		_2.m_value = value;
		float num5 = num2 - 32767f;
		bool flag2 = num5 < 0f;
		object obj3 = num2 ^ 0x7FFF;
		object obj4 = num2 ^ num5;
		object obj5 = obj3 & obj4;
		bool flag3 = (nint)obj5 < 0;
		bool flag4 = flag2 == flag3;
		object obj6 = !flag4;
		object obj7 = ~obj6;
		float num6 = ((obj7 != null) ? 32767f : num2);
		float num7 = num6 - 4.2949345E+09f;
		bool flag5 = num7 < 0f;
		bool flag6 = num7 == 0f;
		object obj8 = num6 ^ 0xFFFF8001L;
		object obj9 = num6 ^ num7;
		object obj10 = obj8 & obj9;
		bool flag7 = (nint)obj10 < 0;
		bool flag8 = flag5 == flag7;
		object obj11 = !flag6;
		object obj12 = flag8 & obj11;
		object obj13 = ~obj12;
		if (obj13 != null)
		{
			num6 = 4.2949345E+09f;
		}
		bool flag9 = _2.m_value < _1.Length;
		object obj14 = !flag9;
		if (obj14 == null)
		{
			object obj15 = _1 + _2.m_value;
			int value2 = _2.m_value + 1;
			_2.m_value = value2;
			bool flag10 = _2.m_value < _1.Length;
			object obj16 = !flag10;
			if (obj16 == null)
			{
				object obj17 = num6 >> 8;
				object obj18 = _1 + _2.m_value;
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6001212")]
	[Address(RVA = "0x1A3CA38", Offset = "0x1A38A38", Length = "0x54")]
	private static float _0024RRAluS(byte[] _1, ref int _2)
	{
		int value = _2.m_value;
		bool flag = _2.m_value < _1.Length;
		object obj = !flag;
		if (obj == null)
		{
			object obj2 = _2.m_value + 1;
			bool flag2 = (nint)obj2 < _1.Length;
			object obj3 = !flag2;
			if (obj3 == null)
			{
				object obj4 = _1 + 32;
				int value2 = _2.m_value + 2;
				_2.m_value = value2;
				// not recovered: Unmanaged memory load: [v74 @ X10_v3+v4 @ X8_v2 (System.Int32)]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v74 @ X10_v3+v64 @ X9_v3]
				return num | 0;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6001213")]
	[Address(RVA = "0x1A3A3E8", Offset = "0x1A363E8", Length = "0xB8")]
	private static void _0024tLFzXc(byte[] _1, ref int _2, Quaternion _3)
	{
		_0024FICTKE(_1, ref _2, (float)_3);
		float _4 = default;
		_0024FICTKE(_1, ref _2, _4);
		float _5 = default;
		_0024FICTKE(_1, ref _2, _5);
		float _6 = default;
		_0024FICTKE(_1, ref _2, _6);
	}

	[Token(Token = "0x6001214")]
	[Address(RVA = "0x1A30C44", Offset = "0x1A2CC44", Length = "0x108")]
	private static Quaternion _0024SnRXZg(byte[] _1, ref int _2)
	{
		float num = _0024fHmMBs(_1, ref _2);
		float num2 = _0024fHmMBs(_1, ref _2);
		float num3 = _0024fHmMBs(_1, ref _2);
		float num4 = _0024fHmMBs(_1, ref _2);
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF14]
		object obj = default;
		if ((nint)obj < 0)
		{
		}
		return (Quaternion)_1;
	}

	[Token(Token = "0x6001215")]
	[Address(RVA = "0x1A2ED30", Offset = "0x1A2AD30", Length = "0xA8")]
	private static void _0024FICTKE(byte[] _1, ref int _2, float _3)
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

	[Token(Token = "0x6001216")]
	[Address(RVA = "0x1A2CDC8", Offset = "0x1A28DC8", Length = "0xA4")]
	private static void _0024kVySEe(byte[] _1, ref int _2, Vector3 _3)
	{
		_0024FICTKE(_1, ref _2, (float)_3);
		float _4 = default;
		_0024FICTKE(_1, ref _2, _4);
		float _5 = default;
		_0024FICTKE(_1, ref _2, _5);
	}

	[Token(Token = "0x6001217")]
	[Address(RVA = "0x1A31238", Offset = "0x1A2D238", Length = "0x80")]
	private static float _0024fHmMBs(byte[] _1, ref int _2)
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

	[Token(Token = "0x6001218")]
	[Address(RVA = "0x1A30908", Offset = "0x1A2C908", Length = "0x9C")]
	private static Vector3 _0024VELNFm(byte[] _1, ref int _2)
	{
		float num = _0024fHmMBs(_1, ref _2);
		float num2 = _0024fHmMBs(_1, ref _2);
		float num3 = _0024fHmMBs(_1, ref _2);
		return (Vector3)_1;
	}

	[Token(Token = "0x600121C")]
	[Address(RVA = "0x1A3CB18", Offset = "0x1A38B18", Length = "0x1A0")]
	private static bool _0024nxLVGA(_0024VHFNzj _1)
	{
		if (_1 != null)
		{
			if (~(_1._0024TbdjzT ? 1u : 0u) == 0 && (bool)_1._0024lOwLGO)
			{
				RemotePlayer remotePlayer = _1._0024lOwLGO;
				if ((object)_1._0024lOwLGO == null)
				{
					goto IL_01f7;
				}
				// not recovered: Unmanaged memory load: [3CD48A0]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v84 @ X0_v14+98]
				object obj3 = 0;
				int num = remotePlayer._0024JArvWr;
				// not recovered: Unmanaged memory load: [v198 @ X8_v13+10]
				if ((nint)num == 0)
				{
					RemotePlayer remotePlayer2 = _1._0024lOwLGO;
					if ((object)_1._0024lOwLGO == null)
					{
						goto IL_01f7;
					}
					if ((bool)remotePlayer2.head)
					{
						RemotePlayer remotePlayer3 = _1._0024lOwLGO;
						if ((object)_1._0024lOwLGO == null)
						{
							goto IL_01f7;
						}
						if (~(remotePlayer3._0024wvutya ? 1u : 0u) == 0)
						{
							bool flag = remotePlayer3._0024WfroyN == 0;
							object obj4 = !flag;
							if (obj4 == null)
							{
								bool flag2 = _0024RcjOSv._0024csWoWS(remotePlayer3.Id);
								bool flag3 = !flag2;
								object obj5 = !flag3;
								if (obj5 == null && _1._0024dJskIH == 0)
								{
									return _0024OEUcyu(_1._0024lOwLGO);
								}
							}
						}
					}
				}
			}
			return false;
		}
		goto IL_01f7;
		IL_01f7:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600121D")]
	[Address(RVA = "0x1A33788", Offset = "0x1A2F788", Length = "0x5AC")]
	private unsafe bool _0024WAIhLi(string _1, Vector3 _2)
	{
		object obj20;
		object obj21 = default;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator3 = default;
		object obj24 = default;
		float num2;
		object obj23;
		object obj28;
		object obj29;
		float num3;
		Vector3 vector;
		Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = default;
		nint num;
		string text;
		object obj27;
		if ((bool)_0024VJkRuc && (bool)_0024TpkMFJ && (bool)_0024IQFxle)
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v127 @ X0_v17+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v359 @ X8_v10+10]
			object obj4 = 0 & 0x80000000L;
			bool flag = obj4 == null;
			object obj5 = !flag;
			if (obj5 == null)
			{
				// not recovered: Unmanaged memory load: [3CD4900]
				object obj6 = 0;
				object obj7 = obj6;
				// not recovered: Unmanaged memory load: [v372 @ X8_v14+98]
				object obj8 = 0;
				if ((bool)(UnityEngine.Object)obj8)
				{
					object obj9 = obj6;
					// not recovered: Unmanaged memory load: [v383 @ X8_v18+98]
					object obj10 = 0;
					object obj11 = obj10;
					bool flag2 = obj10 == null;
					text = null;
					if (flag2)
					{
						goto IL_0a16;
					}
					// not recovered: Unmanaged memory load: [v385 @ X8_v20+110]
					if ((nint)0 == 1)
					{
						bool flag3 = Traitors._0024RNniif;
						bool flag4 = !flag3;
						object obj12 = !flag4;
						if (obj12 == null)
						{
							bool flag5 = TrainingGrounds._0024TuhcKq;
							bool flag6 = !flag5;
							object obj13 = !flag6;
							if (obj13 == null)
							{
								bool flag7 = Vehicles._0024RDPaOs;
								bool flag8 = !flag7;
								object obj14 = !flag8;
								if (obj14 == null)
								{
									bool flag9 = Drones._0024TuhcKq;
									bool flag10 = !flag9;
									object obj15 = !flag10;
									if (obj15 == null)
									{
										bool flag11 = TeleportFade._0024ZMneaX;
										bool flag12 = !flag11;
										object obj16 = !flag12;
										if (obj16 == null)
										{
											bool flag13 = string.IsNullOrEmpty(_1);
											bool flag14 = !flag13;
											object obj17 = !flag14;
											if (obj17 == null)
											{
												string text2 = _0024IVYkWz;
												bool flag15 = _1 == text2;
												bool flag16 = !flag15;
												object obj18 = !flag16;
												if (obj18 == null && !Teams._0024pbHbyH(_1))
												{
													bool flag17 = _0024npslQN == null;
													num = unchecked((nint)null);
													text = text2;
													if (!flag17)
													{
														// not recovered: Unmanaged memory load: [3CD7AD0]
														object obj19 = 0;
														text = (string)obj19;
														Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024npslQN).Values;
														bool flag18 = values == null;
														num = unchecked((nint)null);
														if (!flag18)
														{
															Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = values.GetEnumerator();
															obj20 = obj21;
															vector = (Vector3)enumerator2;
															num = unchecked((nint)null);
															object obj22 = 0;
															_0024VHFNzj obj26 = default;
															while (true)
															{
																bool flag19 = enumerator3.MoveNext();
																bool flag20 = !flag19;
																obj23 = obj24;
																enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator3);
																text = null;
																if (flag20)
																{
																	break;
																}
																bool flag21 = obj22 == null;
																object obj25 = !flag21;
																if (obj25 == null)
																{
																	obj22 = 1;
																}
																if (!_0024nxLVGA(obj26))
																{
																	continue;
																}
																bool flag22 = obj26 == null;
																obj23 = obj24;
																obj27 = obj20;
																enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator3);
																text = null;
																if (flag22)
																{
																	goto IL_0a3c;
																}
																RemotePlayer remotePlayer = obj26._0024lOwLGO;
																bool flag23 = (object)obj26._0024lOwLGO == null;
																obj23 = obj24;
																obj27 = obj20;
																enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator3);
																text = null;
																if (flag23)
																{
																	goto IL_0a58;
																}
																bool flag24 = (object)_0024VJkRuc == null;
																obj23 = obj24;
																obj27 = obj20;
																enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator3);
																text = null;
																if (flag24)
																{
																	goto IL_0a4a;
																}
																text = remotePlayer.Id;
																num2 = _0024VJkRuc._0024sSclBt(remotePlayer.Id);
																bool flag25 = (double)num2 > 3.0;
																vector = (Vector3)num2;
																num = unchecked((nint)null);
																if (flag25)
																{
																	continue;
																}
																bool flag26 = (object)_0024TpkMFJ == null;
																obj23 = obj24;
																obj27 = obj20;
																vector = (Vector3)num2;
																enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator3);
																num = unchecked((nint)null);
																if (!flag26)
																{
																	Vector3 position = _0024TpkMFJ.position;
																	RemotePlayer remotePlayer2 = obj26._0024lOwLGO;
																	bool flag27 = (object)obj26._0024lOwLGO == null;
																	obj23 = obj24;
																	obj27 = obj20;
																	vector = (Vector3)num2;
																	enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator3);
																	num = unchecked((nint)null);
																	text = null;
																	if (!flag27)
																	{
																		bool flag28 = (object)remotePlayer2.head == null;
																		obj23 = obj24;
																		obj27 = obj20;
																		vector = (Vector3)num2;
																		enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator3);
																		num = unchecked((nint)null);
																		text = null;
																		if (!flag28)
																		{
																			Vector3 position2 = remotePlayer2.head.position;
																			// not recovered: Method not found @1963D4C
																			bool flag29 = num2 > 1.1080827E+09f;
																			obj20 = 1108082688;
																			obj28 = obj24;
																			obj29 = 1108082688;
																			num3 = num2;
																			vector = (Vector3)num2;
																			num = unchecked((nint)null);
																			if (flag29)
																			{
																				continue;
																			}
																			goto IL_05df;
																		}
																		goto IL_0a66;
																	}
																	goto IL_0a74;
																}
																goto IL_0a82;
															}
															goto IL_0b5d;
														}
													}
													goto IL_0a16;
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
		return false;
		IL_0a16:
		NullReferenceException ex = new NullReferenceException();
		obj23 = obj24;
		obj27 = obj21;
		vector = _2;
		goto IL_0a3c;
		IL_0a66:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0a74;
		IL_0a74:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0a82;
		IL_0ac8:
		NullReferenceException ex4 = new NullReferenceException();
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj20 = obj27;
		}
		else
		{
			if ((nint)text != 1)
			{
				// not recovered: Method not found @15D4D00
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				bool result = default;
				return result;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj20 = obj27;
		}
		goto IL_0b5d;
		IL_0d26:
		// not recovered: Method not found @15D4D00
		object obj30;
		object obj31;
		return (byte)(obj30 & obj31) != 0;
		IL_05df:
		float time = Time.time;
		bool flag30 = _0024CKpbDt == null;
		obj23 = obj24;
		obj27 = 1108082688;
		obj28 = obj24;
		obj29 = 1108082688;
		num3 = num2;
		vector = (Vector3)time;
		enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator3);
		num = unchecked((nint)null);
		text = null;
		if (flag30)
		{
			goto IL_0a90;
		}
		if (_0024CKpbDt._0024ULzDlL(_0024dqzlqp, time))
		{
			// not recovered: Method not found @19B713C
			int num4 = default;
			_0024AVKatk = num4;
			// not recovered: Unmanaged memory load: [3CD4900]
			object obj32 = 0;
			object obj33 = obj32;
			// not recovered: Unmanaged memory load: [v1039 @ X8_v51+98]
			object obj34 = 0;
			object obj35 = obj34;
			bool flag31 = obj34 == null;
			obj23 = obj24;
			obj27 = 1108082688;
			obj28 = obj24;
			obj29 = 1108082688;
			num3 = num2;
			vector = (Vector3)time;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator3);
			num = unchecked((nint)null);
			text = (string)_0024dqzlqp;
			if (flag31)
			{
				goto IL_0a9e;
			}
			_0024gurKRa = _1;
			// not recovered: Unmanaged memory load: [v792 @ X8_v53+114]
			_0024bzaxQN = 0;
			object obj36 = this + 368;
			// not recovered: Method not found @1833880
			_0024VQOsxI = _2;
			_0024zwWvxz = 0f;
			_0024HTcIGn = 0f;
			_0024nperMt = true;
			bool flag32 = _0024cKmsVe;
			bool flag33 = !flag32;
			obj23 = obj24;
			obj27 = 1108082688;
			vector = (Vector3)time;
			string text3 = null;
			if (!flag33)
			{
				bool flag34 = (object)_0024cKmsVe == null;
				obj23 = obj24;
				obj27 = 1108082688;
				obj28 = obj24;
				obj29 = 1108082688;
				num3 = num2;
				vector = (Vector3)time;
				enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator3);
				num = unchecked((nint)null);
				text = null;
				if (flag34)
				{
					goto IL_0aac;
				}
				bool isKinematic = _0024cKmsVe.isKinematic;
				bool flag35 = !isKinematic;
				object obj37 = !flag35;
				obj23 = obj24;
				obj27 = 1108082688;
				vector = (Vector3)time;
				text3 = null;
				if (obj37 == null)
				{
					bool flag36 = (object)_0024cKmsVe == null;
					obj23 = obj24;
					obj27 = 1108082688;
					obj28 = obj24;
					obj29 = 1108082688;
					num3 = num2;
					vector = (Vector3)time;
					enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator3);
					num = unchecked((nint)null);
					text = null;
					if (flag36)
					{
						goto IL_0ac8;
					}
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj38 = 0;
					object obj39 = obj38;
					// not recovered: Unmanaged memory load: [v1076 @ X8_v62+98]
					object obj40 = 0;
					// not recovered: Unmanaged memory load: [v1059 @ X8_v63+4]
					obj27 = 0;
					// not recovered: Unmanaged memory load: [v1059 @ X8_v63+8]
					obj23 = 0;
					vector = (Vector3)obj40;
					_0024cKmsVe.linearVelocity = (Vector3)obj40;
					text3 = null;
				}
			}
			// not recovered: Method not found @1963E98
			UnityEngine.Object obj41 = default;
			bool flag37 = obj41;
			bool flag38 = !flag37;
			text = null;
			if (!flag38)
			{
				// not recovered: Method not found @1963E98
				GunHands gunHands = default;
				bool flag39 = (object)gunHands == null;
				obj28 = obj24;
				obj29 = obj20;
				num3 = num2;
				enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator3);
				num = unchecked((nint)null);
				text = null;
				if (flag39)
				{
					goto IL_0aba;
				}
				gunHands._0024mUsgcC();
				text = null;
			}
			obj28 = obj24;
			obj29 = obj20;
			num3 = num2;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator3);
			num = unchecked((nint)null);
			obj30 = 1;
			obj31 = 1;
		}
		else
		{
			obj23 = obj24;
			obj27 = 1108082688;
			obj28 = obj24;
			obj29 = 1108082688;
			num3 = num2;
			vector = (Vector3)time;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator)(&enumerator3);
			num = unchecked((nint)null);
			text = (string)_0024dqzlqp;
			obj30 = 1;
			obj31 = 0;
		}
		goto IL_0d26;
		IL_0aba:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0ac8;
		IL_0a3c:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0a4a;
		IL_0b5d:
		obj27 = obj20;
		obj30 = 0;
		obj31 = 0;
		goto IL_0d26;
		IL_0a9e:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_0aac;
		IL_0a4a:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_0a58;
		IL_0a58:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_0a66;
		IL_0a82:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_0a90;
		IL_0aac:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_0aba;
		IL_0a90:
		NullReferenceException ex12 = new NullReferenceException();
		goto IL_0a9e;
	}

	[Token(Token = "0x600121E")]
	[Address(RVA = "0x1A2AB00", Offset = "0x1A26B00", Length = "0xC0")]
	private void _0024nYAQTu()
	{
		_0024IHMgkT obj = _0024CKpbDt;
		if (~(obj._0024NVDzTe ? 1u : 0u) == 0)
		{
			obj._0024uSABkb();
			_0024nperMt = false;
			_0024zwWvxz = 0f;
			_0024HTcIGn = maxHealth;
			_0024OYGmoU = 0f;
			if ((bool)_0024IQFxle && _0024IQFxle.isActiveAndEnabled)
			{
				_0024IQFxle._0024kfgjds();
			}
		}
	}

	[Token(Token = "0x600121F")]
	[Address(RVA = "0x1A35944", Offset = "0x1A31944", Length = "0x300")]
	private void _0024mzfyiQ()
	{
		_0024IHMgkT obj = _0024CKpbDt;
		float num;
		if (_0024CKpbDt != null)
		{
			if (~(obj._0024NVDzTe ? 1u : 0u) != 0)
			{
				return;
			}
			if ((bool)_0024VJkRuc)
			{
				// not recovered: Unmanaged memory load: [3CD4C08]
				object obj2 = 0;
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v325 @ X8_v14+98]
				object obj4 = 0;
				if ((bool)(UnityEngine.Object)obj4)
				{
					object obj5 = obj2;
					// not recovered: Unmanaged memory load: [v337 @ X8_v18+98]
					object obj6 = 0;
					if (obj6 == null)
					{
						goto IL_03c1;
					}
					if (((RoomManager)obj6)._0024WGppCI)
					{
						// not recovered: Unmanaged memory load: [3CD4900]
						object obj7 = 0;
						object obj8 = obj7;
						// not recovered: Unmanaged memory load: [v349 @ X8_v22+98]
						object obj9 = 0;
						if ((bool)(UnityEngine.Object)obj9)
						{
							object obj10 = obj7;
							// not recovered: Unmanaged memory load: [v360 @ X8_v26+98]
							object obj11 = 0;
							object obj12 = obj11;
							if (obj11 == null)
							{
								goto IL_03c1;
							}
							// not recovered: Unmanaged memory load: [v116 @ X8_v28+110]
							if ((nint)0 == 1)
							{
								// not recovered: Unmanaged memory load: [v116 @ X8_v28+114]
								if ((nint)0 == _0024bzaxQN)
								{
									// not recovered: Method not found @19B713C
									object obj13 = default;
									if ((nint)obj13 == _0024AVKatk)
									{
										bool flag = TrainingGrounds._0024TuhcKq;
										bool flag2 = !flag;
										object obj14 = !flag2;
										if (obj14 == null)
										{
											bool flag3 = Traitors._0024RNniif;
											bool flag4 = !flag3;
											object obj15 = !flag4;
											if (obj15 == null)
											{
												// not recovered: Method not found @19A2EBC
												object obj17 = default;
												object obj16 = obj17 & 1;
												if (obj16 == null)
												{
													// not recovered: Method not found @1963E98
													UnityEngine.Object obj18 = default;
													bool flag5 = obj18;
													bool flag6 = !flag5;
													num = 0f;
													if (!flag6)
													{
														if ((object)obj18 != null)
														{
															// not recovered: Unmanaged memory load: [v394 @ X0_v36 (UnityEngine.Object)+118]
															object obj19 = 0;
															// not recovered: Unmanaged memory load: [v394 @ X0_v36 (UnityEngine.Object)+118]
															if ((nint)0 != 0)
															{
																// not recovered: Unmanaged memory load: [v113 @ X8_v41+20]
																object obj20 = 0;
																// not recovered: Unmanaged memory load: [v113 @ X8_v41+20]
																bool flag7 = (nint)0 == 0;
																num = 0f;
																if (!flag7)
																{
																	// not recovered: Unmanaged memory load: [v113 @ X8_v41+28]
																	object obj21 = 0;
																	// not recovered: Unmanaged memory load: [v113 @ X8_v41+28]
																	bool flag8 = (nint)0 == 0;
																	num = 0f;
																	if (!flag8)
																	{
																		// not recovered: Unmanaged memory load: [v191 @ X9_v8+2B]
																		bool flag9 = (nint)0 == 0;
																		num = 0f;
																		if (!flag9)
																		{
																			// not recovered: Unmanaged memory load: [v408 @ X8_v42+2B]
																			bool flag10 = (nint)0 == 0;
																			num = 0f;
																			if (!flag10)
																			{
																				float deltaTime = Time.deltaTime;
																				num = _0024zwWvxz + deltaTime;
																			}
																		}
																	}
																}
																goto IL_0517;
															}
														}
														goto IL_03c1;
													}
													goto IL_0517;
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
			_0024nYAQTu();
			return;
		}
		goto IL_03c1;
		IL_03c1:
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
		IL_0517:
		_0024zwWvxz = num;
		float time = Time.time;
		_0024IHMgkT obj22 = _0024CKpbDt;
		if (_0024CKpbDt != null)
		{
			if (!(time < obj22._0024RqQiAR) || !((double)_0024zwWvxz < 1.5))
			{
				_0024CKpbDt._0024uSABkb();
				_0024rrWeyf(_0024gurKRa, _0024VQOsxI, _3: false, _4: false);
			}
			return;
		}
		goto IL_03c1;
	}

	[Token(Token = "0x6001220")]
	[Address(RVA = "0x1A3CCB8", Offset = "0x1A38CB8", Length = "0x54")]
	private static Vector3 _0024jWBtsT(Transform _1)
	{
		if ((object)_1 != null)
		{
			return _1.position;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	[Token(Token = "0x6001221")]
	[Address(RVA = "0x1A3CD0C", Offset = "0x1A38D0C", Length = "0xE0")]
	private static bool _0024eXJUYO(Vector3 _1, Vector3 _2)
	{
		object obj;
		if (Physics.Linecast(_1, _2, 1, QueryTriggerInteraction.Ignore))
		{
			obj = 0;
		}
		else
		{
			bool flag = Physics.Linecast(_2, _1, 1, QueryTriggerInteraction.Ignore);
			obj = (flag ? 1 : 0) ^ 1;
		}
		return (byte)(obj & 1) != 0;
	}

	[Token(Token = "0x6001222")]
	[Address(RVA = "0x1A3CDEC", Offset = "0x1A38DEC", Length = "0x45C")]
	public unsafe string _0024XyEUcF(Vector3 _1, out int _2)
	{
		_2.m_value = 0;
		bool flag = _0024VJkRuc;
		bool flag2 = !flag;
		string result = null;
		object obj6;
		Vector3 vector = default;
		Vector3 vector4 = default;
		object obj9 = default;
		if (!flag2)
		{
			bool flag3 = _0024TpkMFJ;
			bool flag4 = !flag3;
			result = null;
			if (!flag4)
			{
				// not recovered: Unmanaged memory load: [3CD4C20]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v348 @ X8_v7+98]
				object obj3 = 0;
				bool flag5 = (UnityEngine.Object)obj3;
				bool flag6 = !flag5;
				result = null;
				if (!flag6)
				{
					object obj4 = obj;
					// not recovered: Unmanaged memory load: [v360 @ X8_v11+98]
					object obj5 = 0;
					bool flag7 = obj5 == null;
					obj6 = 0;
					result = null;
					if (flag7)
					{
						goto IL_0638;
					}
					bool flag8 = ((Loadout)obj5)._0024RDPaOs;
					bool flag9 = !flag8;
					result = null;
					if (!flag9)
					{
						bool flag10 = (byte)(~(_0024nperMt ? 1u : 0u)) != 0;
						object obj7 = !flag10;
						if (obj7 == null && !Traitors._0024RNniif)
						{
							bool flag11 = _0024npslQN == null;
							obj6 = 0;
							result = null;
							if (!flag11)
							{
								// not recovered: Unmanaged memory load: [3CD7AD0]
								object obj8 = 0;
								obj6 = obj8;
								Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024npslQN).Values;
								bool flag12 = values == null;
								result = null;
								if (!flag12)
								{
									Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = values.GetEnumerator();
									object obj10 = default;
									obj9 = obj10;
									Vector3 vector2 = default;
									vector = vector2;
									// not recovered: Unmanaged memory load: [A1DC34]
									Vector3 vector3 = (Vector3)0;
									object obj11 = 0;
									object obj12 = 0;
									// not recovered: Unmanaged memory load: [A1DFA8]
									vector4 = (Vector3)0;
									result = null;
									Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = default;
									object obj14 = default;
									object obj17 = default;
									Vector3 vector6 = default;
									while (true)
									{
										bool flag13 = enumerator2.MoveNext();
										bool flag14 = !flag13;
										object obj13 = (object)(&enumerator2);
										obj6 = 0;
										if (flag14)
										{
											break;
										}
										if (obj14 != null)
										{
											// not recovered: Unmanaged memory load: [v162 @ stack_-C8+10]
											UnityEngine.Object obj15 = (UnityEngine.Object)0;
											// not recovered: Unmanaged memory load: [v162 @ stack_-C8+10]
											if (!(UnityEngine.Object)0)
											{
												continue;
											}
											// not recovered: Unmanaged memory load: [v162 @ stack_-C8+10]
											bool flag15 = (nint)0 == 0;
											obj6 = 0;
											if (!flag15)
											{
												// not recovered: Unmanaged memory load: [v527 @ X22_v12 (UnityEngine.Object)+38]
												if (!(UnityEngine.Object)0)
												{
													continue;
												}
												// not recovered: Unmanaged memory load: [v162 @ stack_-C8+78]
												if ((nint)0 == 0)
												{
													continue;
												}
												float time = Time.time;
												// not recovered: Unmanaged memory load: [v162 @ stack_-C8+7C]
												bool flag16 = time > 0f;
												// not recovered: Unmanaged memory load: [v162 @ stack_-C8+7C]
												vector = (Vector3)0;
												vector4 = (Vector3)time;
												if (flag16)
												{
													continue;
												}
												bool flag17 = obj12 == null;
												object obj16 = !flag17;
												if (obj16 == null)
												{
													obj12 = 1;
												}
												// not recovered: Method not found @19B713C
												// not recovered: Unmanaged memory load: [v527 @ X22_v12 (UnityEngine.Object)+100]
												bool flag18 = 0 != (nint)obj17;
												// not recovered: Unmanaged memory load: [v162 @ stack_-C8+7C]
												vector = (Vector3)0;
												vector4 = (Vector3)time;
												if (flag18)
												{
													continue;
												}
												bool flag19 = obj11 == null;
												object obj18 = !flag19;
												if (obj18 == null)
												{
													obj11 = 1;
												}
												// not recovered: Unmanaged memory load: [v527 @ X22_v12 (UnityEngine.Object)+38]
												Vector3 vector5 = _0024jWBtsT((Transform)0);
												// not recovered: Method not found @1963D4C
												bool flag20 = vector6 > vector3;
												object obj19 = obj9;
												// not recovered: Unmanaged memory load: [v162 @ stack_-C8+7C]
												Vector3 vector7 = (Vector3)0;
												obj9 = obj10;
												Vector3 vector8 = (Vector3)time;
												vector = vector6;
												vector4 = vector3;
												if (flag20)
												{
													continue;
												}
												bool flag21 = (object)_0024TpkMFJ == null;
												obj19 = obj10;
												// not recovered: Unmanaged memory load: [v162 @ stack_-C8+7C]
												vector7 = (Vector3)0;
												vector8 = (Vector3)time;
												vector = vector6;
												vector4 = vector3;
												obj13 = (object)(&enumerator2);
												obj6 = 0;
												if (flag21)
												{
													goto IL_0664;
												}
												Vector3 position = _0024TpkMFJ.position;
												// not recovered: Unmanaged memory load: [v527 @ X22_v12 (UnityEngine.Object)+38]
												bool flag22 = (nint)0 == 0;
												obj19 = obj10;
												// not recovered: Unmanaged memory load: [v162 @ stack_-C8+7C]
												vector7 = (Vector3)0;
												vector8 = (Vector3)time;
												vector = vector6;
												vector4 = vector3;
												obj13 = (object)(&enumerator2);
												obj6 = 0;
												if (flag22)
												{
													goto IL_0656;
												}
												// not recovered: Unmanaged memory load: [v527 @ X22_v12 (UnityEngine.Object)+38]
												Vector3 position2 = ((Transform)0).position;
												// not recovered: Method not found @1963D4C
												Vector3 vector9 = vector3;
												// not recovered: Unmanaged memory load: [A1DFA8]
												bool flag23 = vector9 > (object)0;
												obj19 = obj10;
												vector7 = vector6;
												obj9 = obj10;
												vector8 = vector3;
												// not recovered: Unmanaged memory load: [A1DFA8]
												vector = (Vector3)0;
												vector4 = vector3;
												if (flag23)
												{
													continue;
												}
												bool flag24 = (object)_0024TpkMFJ == null;
												obj19 = obj10;
												vector7 = vector6;
												vector8 = vector3;
												// not recovered: Unmanaged memory load: [A1DFA8]
												vector = (Vector3)0;
												vector4 = vector3;
												obj13 = (object)(&enumerator2);
												obj6 = 0;
												if (!flag24)
												{
													Vector3 position3 = _0024TpkMFJ.position;
													bool flag25 = _0024eXJUYO(vector3, (Vector3)time);
													bool flag26 = !flag25;
													obj19 = obj10;
													// not recovered: Unmanaged memory load: [v162 @ stack_-C8+7C]
													vector7 = (Vector3)0;
													obj9 = obj10;
													vector8 = (Vector3)time;
													// not recovered: Unmanaged memory load: [A1DFA8]
													vector = (Vector3)0;
													vector4 = vector3;
													if (!flag26)
													{
														// not recovered: Unmanaged memory load: [v527 @ X22_v12 (UnityEngine.Object)+20]
														result = (string)0;
														// not recovered: Unmanaged memory load: [v162 @ stack_-C8+78]
														_2.m_value = 0;
														obj19 = obj10;
														// not recovered: Unmanaged memory load: [v162 @ stack_-C8+7C]
														vector7 = (Vector3)0;
														obj9 = obj10;
														vector8 = (Vector3)time;
														// not recovered: Unmanaged memory load: [A1DFA8]
														vector = (Vector3)0;
														vector3 = vector6;
														vector4 = vector6;
													}
													continue;
												}
												goto IL_0672;
											}
										}
										else
										{
											NullReferenceException ex = new NullReferenceException();
											obj6 = 0;
										}
										NullReferenceException ex2 = new NullReferenceException();
										obj13 = (object)(&enumerator2);
										goto IL_0638;
									}
									goto IL_0707;
								}
							}
							goto IL_0638;
						}
						result = null;
					}
				}
			}
		}
		goto IL_072e;
		IL_0664:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0672;
		IL_0707:
		// not recovered: Method not found @15D4D00
		goto IL_072e;
		IL_0638:
		NullReferenceException ex4 = new NullReferenceException();
		vector = vector;
		vector4 = vector4;
		goto IL_0656;
		IL_0656:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0664;
		IL_072e:
		return result;
		IL_0672:
		NullReferenceException ex6 = new NullReferenceException();
		if ((nint)obj6 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj9 = obj9;
		}
		else
		{
			if ((nint)obj6 != 1)
			{
				// not recovered: Method not found @15D4D00
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				string result2 = default;
				return result2;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj9 = obj9;
		}
		goto IL_0707;
	}

	[Token(Token = "0x6001223")]
	[Address(RVA = "0x1A3D248", Offset = "0x1A39248", Length = "0x138")]
	public void _0024qJnxvT(string _1, int _2, int _3)
	{
		bool flag = _0024VJkRuc == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null || string.IsNullOrEmpty(_1))
		{
			return;
		}
		if (_0024yNawQr != null)
		{
			byte[] array = default;
			array[0] = 63;
			if (_0024yNawQr != null)
			{
				byte[] array2 = default;
				array2[1] = (byte)_2;
				byte[] array3 = _0024yNawQr;
				if (_0024yNawQr != null)
				{
					bool flag3 = array3.Length < 2;
					object obj2 = !flag3;
					object obj3 = array3.Length - 2;
					bool flag4 = obj3 == null;
					object obj4 = ~obj2;
					object obj5 = obj4 | flag4;
					if (obj5 != null)
					{
						goto IL_0229;
					}
					int num = _2 >> 8;
					array3[2] = (byte)num;
					if (_0024yNawQr != null)
					{
						object obj6 = _3 + 1;
						byte[] array4 = default;
						array4[3] = (byte)(int)obj6;
						byte[] array5 = _0024yNawQr;
						if (_0024yNawQr != null && (object)_0024VJkRuc != null)
						{
							_0024VJkRuc._0024QVlDOa(_1, _0024yNawQr, array5.Length, _4: true);
							return;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0229;
		IL_0229:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001224")]
	[Address(RVA = "0x1A3D380", Offset = "0x1A39380", Length = "0x4EC")]
	public void _0024WqITfF(string _1, byte[] _2, int _3)
	{
		_0024IHMgkT obj = _0024CKpbDt;
		bool _4;
		if (_0024CKpbDt != null)
		{
			if (_3 != 4 || ~(obj._0024NVDzTe ? 1u : 0u) != 0)
			{
				return;
			}
			if (_2 != null)
			{
				bool flag = _2[3] < 2;
				object obj2 = !flag;
				object obj3 = _2[3] - 2;
				bool flag2 = obj3 == null;
				object obj4 = !flag2;
				object obj5 = obj2 & obj4;
				if (obj5 != null || !_0024TpkMFJ || !_0024VJkRuc)
				{
					return;
				}
				// not recovered: Method not found @19B713C
				object obj6 = default;
				if ((nint)obj6 != _0024AVKatk)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CD4900]
				object obj7 = 0;
				object obj8 = obj7;
				// not recovered: Unmanaged memory load: [v559 @ X8_v19+98]
				object obj9 = 0;
				if (!(UnityEngine.Object)obj9)
				{
					return;
				}
				object obj10 = obj7;
				// not recovered: Unmanaged memory load: [v570 @ X8_v23+98]
				object obj11 = 0;
				object obj12 = obj11;
				if (obj11 != null)
				{
					// not recovered: Unmanaged memory load: [v289 @ X8_v25+110]
					if ((nint)0 != 1)
					{
						return;
					}
					// not recovered: Unmanaged memory load: [v289 @ X8_v25+114]
					if ((nint)0 != _0024bzaxQN)
					{
						return;
					}
					bool flag3 = Traitors._0024RNniif;
					bool flag4 = !flag3;
					object obj13 = !flag4;
					if (obj13 != null)
					{
						return;
					}
					bool flag5 = _2.Length < 1;
					object obj14 = !flag5;
					object obj15 = _2.Length - 1;
					bool flag6 = obj15 == null;
					object obj16 = ~obj14;
					object obj17 = obj16 | flag6;
					if (obj17 != null)
					{
						goto IL_07e3;
					}
					_0024IHMgkT obj18 = _0024CKpbDt;
					if (_0024CKpbDt != null)
					{
						if (_2[1] != obj18._0024jLxwhC)
						{
							return;
						}
						if (_0024npslQN != null)
						{
							// not recovered: Unmanaged memory load: [3CD7BA0]
							object obj19 = 0;
							if (!((Dictionary<System.__Canon, System.__Canon>)(object)_0024npslQN).TryGetValue((System.__Canon)(object)_1, out System.__Canon value))
							{
								return;
							}
							if (value != null)
							{
								// not recovered: Unmanaged memory load: [v126 @ stack_-58_v5 (System.__Canon)+10]
								UnityEngine.Object obj20 = (UnityEngine.Object)0;
								// not recovered: Unmanaged memory load: [v126 @ stack_-58_v5 (System.__Canon)+10]
								bool flag7 = (UnityEngine.Object)0;
								bool flag8 = !flag7;
								UnityEngine.Object obj21 = null;
								if (!flag8)
								{
									object obj22;
									if (_2[3] == 1)
									{
										// not recovered: Unmanaged memory load: [v126 @ stack_-58_v5 (System.__Canon)+10]
										if ((nint)0 == 0)
										{
											goto IL_07d5;
										}
										// not recovered: Unmanaged memory load: [v126 @ stack_-58_v5 (System.__Canon)+10]
										obj22 = (nint)0 + (nint)64;
									}
									else
									{
										// not recovered: Unmanaged memory load: [v126 @ stack_-58_v5 (System.__Canon)+10]
										if ((nint)0 == 0)
										{
											goto IL_07d5;
										}
										// not recovered: Unmanaged memory load: [v126 @ stack_-58_v5 (System.__Canon)+10]
										obj22 = (nint)0 + (nint)72;
									}
									obj21 = (UnityEngine.Object)obj22;
								}
								Vector3 vector = _0024jWBtsT(_0024TpkMFJ);
								if (_2[3] != 0)
								{
									if (value == null)
									{
										goto IL_07d5;
									}
									object obj23 = _2[3] + 2;
									if ((nint)obj23 == (int)((_0024VHFNzj)(object)value)._0024SIuFVw && _0024nxLVGA((_0024VHFNzj)(object)value) && (bool)obj21)
									{
										bool flag9 = _0024uJNaVh._0024lHhBwU(_1);
										bool flag10 = !flag9;
										object obj24 = !flag10;
										if (obj24 == null)
										{
											// not recovered: Unmanaged memory load: [v126 @ stack_-58_v5 (System.__Canon)+10]
											if ((nint)0 != 0)
											{
												// not recovered: Unmanaged memory load: [v298 @ X23_v8 (UnityEngine.Object)+38]
												if ((nint)0 != 0)
												{
													// not recovered: Unmanaged memory load: [v298 @ X23_v8 (UnityEngine.Object)+38]
													Vector3 position = ((Transform)0).position;
													if ((object)_0024TpkMFJ != null)
													{
														Vector3 position2 = _0024TpkMFJ.position;
														// not recovered: Method not found @1963D4C
														// not recovered: Unmanaged memory load: [A1D9B4]
														Vector3 vector2 = default;
														if (vector2 < (object)0)
														{
															if ((object)obj21 == null)
															{
																goto IL_07d5;
															}
															Vector3 position3 = ((Transform)obj21).position;
															// not recovered: Method not found @1963D4C
															// not recovered: Unmanaged memory load: [A1D760]
															if (vector2 < (object)0)
															{
																// not recovered: Unmanaged memory load: [v298 @ X23_v8 (UnityEngine.Object)+38]
																if ((nint)0 == 0)
																{
																	goto IL_07d5;
																}
																// not recovered: Unmanaged memory load: [v298 @ X23_v8 (UnityEngine.Object)+38]
																Vector3 position4 = ((Transform)0).position;
																if (_0024eXJUYO(vector2, vector2))
																{
																	Vector3 position5 = ((Transform)obj21).position;
																	bool flag11 = _0024eXJUYO(vector2, vector2);
																	_4 = flag11;
																	goto IL_08b4;
																}
															}
														}
														goto IL_06f1;
													}
												}
											}
											goto IL_07d5;
										}
									}
								}
								goto IL_06f1;
							}
						}
					}
				}
			}
		}
		goto IL_07d5;
		IL_06f1:
		_4 = false;
		goto IL_08b4;
		IL_08b4:
		float time = Time.time;
		if (_0024CKpbDt != null)
		{
			if (!_0024CKpbDt._0024hSSBGY(_1, _2[1], _4, time))
			{
				return;
			}
			_0024nYAQTu();
			float num = maxHealth;
			// not recovered: Unmanaged memory load: [A1DF18]
			float num2 = num * 0f;
			_0024HTcIGn = num2;
			float time2 = Time.time;
			_0024IozNYJ = time2;
			// not recovered: Unmanaged memory load: [3CD6578]
			object obj25 = 0;
			object obj26 = obj25;
			// not recovered: Unmanaged memory load: [v688 @ X8_v43+98]
			object obj27 = 0;
			if (!(UnityEngine.Object)obj27)
			{
				return;
			}
			object obj28 = obj25;
			// not recovered: Unmanaged memory load: [v701 @ X8_v47+98]
			object obj29 = 0;
			if (obj29 != null)
			{
				// not recovered: Unmanaged memory load: [3CD7C38]
				object _5 = 0;
				// not recovered: Unmanaged memory load: [3CD7C30]
				object _6 = 0;
				((RoleCard)obj29)._0024KfTBlU((string)_5, (string)_6, (Color)0, 2f);
				return;
			}
		}
		goto IL_07d5;
		IL_07e3:
		throw new IndexOutOfRangeException();
		IL_07d5:
		NullReferenceException ex = new NullReferenceException();
		goto IL_07e3;
	}

	[Token(Token = "0x6001225")]
	[Address(RVA = "0x1A381B8", Offset = "0x1A341B8", Length = "0x7DC")]
	private void _0024ubdjVh(_0024VHFNzj _1, bool _2)
	{
		Component component = _1._0024lOwLGO;
		float num = default;
		bool flag8;
		object obj37;
		if (_1._0024dJskIH != 0)
		{
			num = Time.time;
			float num2 = _1._0024RwdoeJ;
			bool flag = num < _1._0024RwdoeJ;
			object obj = !flag;
			float num3 = num - _1._0024RwdoeJ;
			bool flag2 = num3 == 0f;
			object obj2 = ~obj;
			object obj3 = obj2 | flag2;
			if (obj3 != null)
			{
				if (_2)
				{
					if ((bool)_0024TpkMFJ)
					{
						// not recovered: Unmanaged memory load: [v74 @ X20_v3 (UnityEngine.Component)+38]
						if ((bool)(UnityEngine.Object)0)
						{
							// not recovered: Unmanaged memory load: [3CD48A0]
							object obj4 = 0;
							object obj5 = obj4;
							// not recovered: Unmanaged memory load: [v692 @ X0_v67+98]
							object obj6 = 0;
							// not recovered: Unmanaged memory load: [v74 @ X20_v3 (UnityEngine.Component)+100]
							nint num4 = 0;
							// not recovered: Unmanaged memory load: [v876 @ X8_v34+10]
							if (num4 == 0)
							{
								bool flag3 = Traitors._0024RNniif;
								bool flag4 = !flag3;
								object obj7 = !flag4;
								if (obj7 == null)
								{
									// not recovered: Unmanaged memory load: [3CD4C20]
									object obj8 = 0;
									object obj9 = obj8;
									// not recovered: Unmanaged memory load: [v907 @ X8_v38+98]
									object obj10 = 0;
									if ((bool)(UnityEngine.Object)obj10)
									{
										object obj11 = obj8;
										// not recovered: Unmanaged memory load: [v924 @ X8_v42+98]
										object obj12 = 0;
										if (((Loadout)obj12)._0024RDPaOs)
										{
											bool flag5 = (byte)(~(_0024nperMt ? 1u : 0u)) != 0;
											object obj13 = !flag5;
											if (obj13 == null)
											{
												// not recovered: Unmanaged memory load: [3CD48F8]
												object obj14 = 0;
												// not recovered: Method not found @1A3DC0C
												UnityEngine.Object obj15 = default;
												if ((bool)obj15)
												{
													Vector3 position = _0024TpkMFJ.position;
													// not recovered: Unmanaged memory load: [v74 @ X20_v3 (UnityEngine.Component)+38]
													Vector3 position2 = ((Transform)0).position;
													float num5 = num - num;
													float num6 = _1._0024RwdoeJ - _1._0024RwdoeJ;
													double num7 = num7 - num7;
													float num8 = num5 * num5;
													float num9 = num6 * num6;
													float num10 = num8 + num9;
													double num11 = num7 * num7;
													num = (float)num11 + num10;
													// not recovered: Unmanaged memory load: [A1D808]
													num2 = 0f;
													float num12 = num;
													// not recovered: Unmanaged memory load: [A1D808]
													float num13 = num12 - 0f;
													bool flag6 = num13 < 0f;
													float num14 = num;
													// not recovered: Unmanaged memory load: [A1D808]
													bool flag7 = !(num14 < 0f);
													flag8 = flag6;
													if (!flag7)
													{
														object obj16 = _1 + 152;
														bool flag9 = (UnityEngine.Object)obj16;
														// not recovered: Unmanaged memory load: [3CD4870]
														object obj17 = 0;
														bool flag10 = !flag9;
														object obj18 = !flag10;
														Vector3 vector = (Vector3)num;
														if (obj18 == null)
														{
															object obj19 = obj14;
															// not recovered: Unmanaged memory load: [v979 @ X0_v113+98]
															object obj20 = 0;
															Transform _3 = _1._0024lOwLGO.transform;
															object obj21 = obj17;
															// not recovered: Unmanaged memory load: [3CD7C20]
															object _4 = 0;
															// not recovered: Unmanaged memory load: [v983 @ X8_v67+98]
															object obj22 = 0;
															// not recovered: Unmanaged memory load: [3CD7C28]
															object _5 = 0;
															// not recovered: Unmanaged memory load: [v989 @ X8_v68+8]
															num7 = 0.0;
															vector = (Vector3)obj22;
															// not recovered: Unmanaged memory load: [A1D790]
															nint num15 = 0;
															// not recovered: Unmanaged memory load: [A1DEB8]
															TextMeshPro textMeshPro = ((GameMenu)obj20)._0024BpZxtD(_3, (string)_4, (string)_5, (Vector3)obj22, (Vector2)num15, 0f, (Color)4575657222465388544L, TextAlignmentOptions.Center);
															obj16 = textMeshPro;
															// not recovered: Method not found @1833880
															((TMP_Text)obj16).textWrappingMode = TextWrappingModes.NoWrap;
														}
														Transform transform = ((TextMeshPro)obj16).transform;
														// not recovered: Unmanaged memory load: [v74 @ X20_v3 (UnityEngine.Component)+38]
														Vector3 position3 = ((Transform)0).position;
														object obj23 = obj17;
														// not recovered: Unmanaged memory load: [v999 @ X8_v49+98]
														object obj24 = 0;
														// not recovered: Unmanaged memory load: [v429 @ X8_v50+20]
														nint num16 = 0;
														// not recovered: Unmanaged memory load: [A1D978]
														object obj25 = num16 * 0;
														// not recovered: Unmanaged memory load: [v429 @ X8_v50+1C]
														nint num17 = 0;
														// not recovered: Unmanaged memory load: [A1D978]
														object obj26 = num17 * 0;
														// not recovered: Unmanaged memory load: [v429 @ X8_v50+18]
														nint num18 = 0;
														// not recovered: Unmanaged memory load: [A1D978]
														object obj27 = num18 * 0;
														double num19 = num7 + (double)obj25;
														Vector3 position4 = vector + obj27;
														transform.position = position4;
														Vector3 position5 = transform.position;
														Vector3 position6 = _0024TpkMFJ.position;
														object obj28 = obj17;
														double num20 = num19 - num19;
														// not recovered: Unmanaged memory load: [v1010 @ X8_v51+98]
														object obj29 = 0;
														Vector3 forward = default;
														Vector3 upwards = default;
														Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
														// not recovered: Unmanaged memory load: [v1014 @ X8_v52+18]
														transform.rotation = (Quaternion)0;
														object obj30 = obj17;
														// not recovered: Unmanaged memory load: [v1019 @ X8_v53+98]
														object obj31 = 0;
														Vector3 position7 = transform.position;
														Vector3 position8 = _0024TpkMFJ.position;
														// not recovered: Unmanaged memory load: [v430 @ X8_v54+14]
														nint num21 = 0;
														// not recovered: Unmanaged memory load: [v430 @ X8_v54+14]
														object obj32 = num21 - 0;
														// not recovered: Unmanaged memory load: [v1014 @ X8_v52+20]
														nint num22 = 0;
														// not recovered: Unmanaged memory load: [v1014 @ X8_v52+20]
														object obj33 = num22 - 0;
														double num23 = num20 - num20;
														object obj34 = obj32 * obj32;
														object obj35 = obj33 * obj33;
														object obj36 = obj34 + obj35;
														double num24 = num23 * num23;
														double num25 = num24 + (double)obj36;
														// not recovered: Unmanaged memory load: [A1D990]
														double num26 = 0.0;
														// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
														double num27 = num25;
														// not recovered: Unmanaged memory load: [A1E028]
														double num28 = num27 * 0.0;
														// not recovered: Unmanaged memory load: [A1D990]
														if (!(num28 < 0.0))
														{
															bool flag11 = !(num28 > 3.0);
															num26 = num28;
															if (!flag11)
															{
																num26 = 3.0;
															}
														}
														// not recovered: Unmanaged memory load: [v430 @ X8_v54+C]
														Vector3 vector2 = (Vector3)(0 * num26);
														// not recovered: Unmanaged memory load: [v430 @ X8_v54+10]
														double num29 = 0.0 * num26;
														// not recovered: Unmanaged memory load: [v430 @ X8_v54+14]
														num7 = 0.0 * num26;
														transform.localScale = vector2;
														num2 = (float)num29;
														num = (float)vector2;
														flag8 = flag6;
													}
													goto IL_0c1b;
												}
											}
										}
									}
								}
							}
						}
					}
					flag8 = false;
					goto IL_0c1b;
				}
				obj37 = 1;
				goto IL_0cbe;
			}
		}
		_1._0024dJskIH = 0;
		obj37 = 0;
		goto IL_0cbe;
		IL_0c1b:
		object obj38 = _1 + 152;
		UnityEngine.Object obj39 = (UnityEngine.Object)obj38;
		obj37 = 1;
		goto IL_0d18;
		IL_0cbe:
		obj38 = _1 + 152;
		obj39 = (UnityEngine.Object)obj38;
		flag8 = false;
		goto IL_0d18;
		IL_0369:
		bool flag12 = true;
		goto IL_0b46;
		IL_0d18:
		if ((bool)obj39)
		{
			GameObject gameObject = ((Component)obj38).gameObject;
			bool activeSelf = gameObject.activeSelf;
			if (flag8 != activeSelf)
			{
				GameObject gameObject2 = ((Component)obj38).gameObject;
				gameObject2.SetActive(flag8);
			}
		}
		object obj40 = !_2;
		object obj41 = obj37 | obj40;
		object obj42 = obj41 & 1;
		bool flag13 = obj42 == null;
		object obj43 = !flag13;
		if (obj43 == null && _1._0024SIuFVw != 0)
		{
			object obj44 = _1 + 136;
			if ((bool)(UnityEngine.Object)obj44)
			{
				bool flag14 = _1._0024SIuFVw < 2;
				object obj45 = !flag14;
				object obj46 = _1._0024SIuFVw - 2;
				bool flag15 = obj46 == null;
				object obj47 = !flag15;
				object obj48 = obj45 & obj47;
				if ((_1._0024OFaUdM ? 1 : 0) == (nint)obj48)
				{
					goto IL_0369;
				}
			}
			if ((bool)(UnityEngine.Object)obj44)
			{
				GameObject obj49 = ((Component)obj44).gameObject;
				UnityEngine.Object.Destroy(obj49);
			}
			bool flag16 = _1._0024SIuFVw < 2;
			object obj50 = !flag16;
			object obj51 = _1._0024SIuFVw - 2;
			bool flag17 = obj51 == null;
			object obj52 = !flag17;
			bool flag18 = (byte)(obj50 & obj52) != 0;
			_1._0024OFaUdM = flag18;
			Transform _6 = _1._0024lOwLGO.transform;
			bool flag19 = !_1._0024OFaUdM;
			bool _7 = !flag19;
			Transform transform2 = GunHands._0024piuiRO(_6, _7);
			obj44 = transform2;
			// not recovered: Method not found @1833880
			goto IL_0369;
		}
		if ((bool)_1._0024aDmoSp)
		{
			flag12 = false;
			goto IL_0b46;
		}
		return;
		IL_0b46:
		if (!_1._0024aDmoSp)
		{
			return;
		}
		GameObject gameObject3 = _1._0024aDmoSp.gameObject;
		bool activeSelf2 = gameObject3.activeSelf;
		if (flag12 != activeSelf2)
		{
			GameObject gameObject4 = _1._0024aDmoSp.gameObject;
			gameObject4.SetActive(flag12);
		}
		if (flag12)
		{
			object obj53 = (((_1._0024SIuFVw & 1) == 0) ? ((object)(_1._0024lOwLGO + 72)) : ((object)(_1._0024lOwLGO + 64)));
			if ((bool)(UnityEngine.Object)obj53)
			{
				bool _8 = (byte)(_1._0024SIuFVw & 1) != 0;
				// not recovered: Unmanaged memory load: [v74 @ X20_v3 (UnityEngine.Component)+60]
				Vector3 vector3 = ((GorillaBodyRig)0)._0024AursQd(_8);
				Quaternion rotation = ((Transform)obj53).rotation;
				_1._0024aDmoSp.SetPositionAndRotation((Vector3)num, (Quaternion)num);
			}
		}
	}

	[Token(Token = "0x6001226")]
	[Address(RVA = "0x1A3D86C", Offset = "0x1A3986C", Length = "0x2E4")]
	public WarNet()
	{
		// not recovered: Unmanaged memory load: [3CD7C40]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7C50]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD53C8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD7C60]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj5 = 0;
		spawnSpread = 4f;
		// not recovered: Unmanaged memory load: [A1F650]
		maxHealth = 0f;
		// not recovered: Unmanaged memory load: [A1D6A8]
		headshotDamage = 0f;
		deathHold = 1.6f;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj6 = this + 88;
		obj6 = dictionary;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary2 = new Dictionary<System.__Canon, System.__Canon>();
		object obj7 = this + 96;
		obj7 = dictionary2;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj8 = this + 104;
		obj8 = list;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj9 = this + 112;
		obj9 = list2;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary3 = new Dictionary<System.__Canon, System.__Canon>();
		object obj10 = this + 128;
		obj10 = dictionary3;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj11 = 0;
		List<System.__Canon> list3 = new List<System.__Canon>();
		object obj12 = this + 136;
		obj12 = list3;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj13 = this + 144;
		object obj14 = default;
		obj13 = obj14;
		// not recovered: Method not found @1833880
		_0024IozNYJ = -99f;
		_0024diIsLs = -2;
		_0024rPxTDP = -2;
		_0024rxdHQb = -2;
		List<System.__Canon> list4 = new List<System.__Canon>();
		object obj15 = this + 288;
		_0024mTITOV = (List<Gun>)(object)list4;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD7C70]
		object obj16 = 0;
		_0024IHMgkT obj17 = new _0024IHMgkT();
		object obj18 = this + 344;
		_0024CKpbDt = obj17;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		byte[] array = default;
		_0024yNawQr = array;
		object obj19 = this + 352;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Token(Token = "0x6001227")]
	[Address(RVA = "0x1A3DB50", Offset = "0x1A39B50", Length = "0x4C")]
	static WarNet()
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		_ = 4294967035L;
	}
}
