using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Lobby;
using UnityEngine;

[Token(Token = "0x20000B6")]
public class _0024lkNyNv : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20000B9")]
	private sealed class _0024LezSFD : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400067E")]
		[FieldOffset(Offset = "0x10")]
		private int _0024lOlcpa;

		[Token(Token = "0x400067F")]
		[FieldOffset(Offset = "0x18")]
		private object _0024UXrqDj;

		[Token(Token = "0x4000680")]
		[FieldOffset(Offset = "0x20")]
		public LobbySearch _0024EpbVHR;

		[Token(Token = "0x4000681")]
		[FieldOffset(Offset = "0x28")]
		public string _0024vouwQK;

		[Token(Token = "0x4000682")]
		[FieldOffset(Offset = "0x30")]
		public Action<string, List<string>> _0024BbOGsb;

		[Token(Token = "0x4000683")]
		[FieldOffset(Offset = "0x38")]
		public _0024lkNyNv _0024sIwiZV;

		[Token(Token = "0x4000684")]
		[FieldOffset(Offset = "0x40")]
		public string _0024ajAQpA;

		[Token(Token = "0x4000685")]
		[FieldOffset(Offset = "0x48")]
		public Action _0024EbMqFr;

		[Token(Token = "0x4000686")]
		[FieldOffset(Offset = "0x50")]
		private uint _0024KBDAyM;

		[Token(Token = "0x4000687")]
		[FieldOffset(Offset = "0x54")]
		private uint _0024vtEiEu;

		[Token(Token = "0x170000B5")]
		private object _0024ZMneaX
		{
			[DebuggerHidden]
			[Token(Token = "0x6000522")]
			[Address(RVA = "0x1AB9520", Offset = "0x1AB5520", Length = "0x8")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170000B6")]
		private object _0024TuhcKq
		{
			[DebuggerHidden]
			[Token(Token = "0x6000524")]
			[Address(RVA = "0x1AB9560", Offset = "0x1AB5560", Length = "0x8")]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x600051F")]
		[Address(RVA = "0x1AB92D4", Offset = "0x1AB52D4", Length = "0x28")]
		public _0024LezSFD(int _1)
		{
		}

		[DebuggerHidden]
		[Token(Token = "0x6000520")]
		[Address(RVA = "0x1AB92FC", Offset = "0x1AB52FC", Length = "0x4")]
		private void _0024MXjQcm()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $MXjQcm
			this._0024MXjQcm();
		}

		[Token(Token = "0x6000521")]
		[Address(RVA = "0x1AB9300", Offset = "0x1AB5300", Length = "0x220")]
		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000523")]
		[Address(RVA = "0x1AB9528", Offset = "0x1AB5528", Length = "0x38")]
		private void _0024LRkTqC()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $LRkTqC
			this._0024LRkTqC();
		}
	}

	[Token(Token = "0x4000663")]
	private const string _0024lcofDi = "";

	[Token(Token = "0x4000664")]
	private const string _0024jcuAMt = "";

	[Token(Token = "0x4000665")]
	private const string _0024CCULLY = "";

	[Token(Token = "0x4000666")]
	private const int _0024nsBLvb = 16;

	[Token(Token = "0x4000667")]
	[FieldOffset(Offset = "0x20")]
	public int readReportsEvery;

	[Token(Token = "0x4000668")]
	[FieldOffset(Offset = "0x24")]
	public float carryEvery;

	[Token(Token = "0x4000669")]
	[FieldOffset(Offset = "0x28")]
	private string _0024MLmxXw;

	[Token(Token = "0x400066A")]
	[FieldOffset(Offset = "0x30")]
	private int _0024sNXEUP;

	[Token(Token = "0x400066B")]
	[FieldOffset(Offset = "0x38")]
	private string _0024cYZzeC;

	[Token(Token = "0x400066C")]
	[FieldOffset(Offset = "0x40")]
	private bool _0024pfEITz;

	[Token(Token = "0x400066D")]
	[FieldOffset(Offset = "0x44")]
	private float _0024UkzrLj;

	[Token(Token = "0x400066E")]
	[FieldOffset(Offset = "0x48")]
	private float _0024XhOLFe;

	[Token(Token = "0x400066F")]
	[FieldOffset(Offset = "0x4C")]
	private float _0024NpgdcJ;

	[Token(Token = "0x4000670")]
	[FieldOffset(Offset = "0x50")]
	private long _0024mdMezj;

	[Token(Token = "0x4000671")]
	[FieldOffset(Offset = "0x58")]
	private float _0024TRBqlv;

	[Token(Token = "0x4000672")]
	[FieldOffset(Offset = "0x60")]
	private readonly List<string> _0024nzUpwQ;

	[Token(Token = "0x4000673")]
	[FieldOffset(Offset = "0x68")]
	private readonly HashSet<string> _0024fBaelb;

	[Token(Token = "0x170000B3")]
	private static LobbyInterface _0024ZMneaX
	{
		[Token(Token = "0x6000505")]
		[Address(RVA = "0x1AB7594", Offset = "0x1AB3594", Length = "0x78")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000B4")]
	private static ProductUserId _0024TuhcKq
	{
		[Token(Token = "0x6000506")]
		[Address(RVA = "0x1AB760C", Offset = "0x1AB360C", Length = "0xA4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000507")]
	[Address(RVA = "0x1AB76B0", Offset = "0x1AB36B0", Length = "0x3BC")]
	private void Update()
	{
	}

	[Token(Token = "0x6000508")]
	[Address(RVA = "0x1AB7A6C", Offset = "0x1AB3A6C", Length = "0x304")]
	private void _0024kQvfbm()
	{
	}

	[Token(Token = "0x6000509")]
	[Address(RVA = "0x1AB8098", Offset = "0x1AB4098", Length = "0xD8")]
	private bool _0024ThRJcX()
	{
		return false;
	}

	[Token(Token = "0x600050A")]
	[Address(RVA = "0x1AB87B8", Offset = "0x1AB47B8", Length = "0x24")]
	private void _0024bOlvpT()
	{
	}

	[Token(Token = "0x600050B")]
	[Address(RVA = "0x1AB8170", Offset = "0x1AB4170", Length = "0x1A4")]
	private void _0024kOnxjR()
	{
	}

	[Token(Token = "0x600050C")]
	[Address(RVA = "0x1AB847C", Offset = "0x1AB447C", Length = "0x33C")]
	private void _0024SOKrFX(List<string> _1, string _2)
	{
	}

	[Token(Token = "0x600050D")]
	[Address(RVA = "0x1AB87DC", Offset = "0x1AB47DC", Length = "0x158")]
	private static void _0024EELJEg(LobbyModification _1, string _2, string _3)
	{
	}

	[Token(Token = "0x600050E")]
	[Address(RVA = "0x1AB8314", Offset = "0x1AB4314", Length = "0x168")]
	private void _0024YZJHdR()
	{
	}

	[Token(Token = "0x600050F")]
	[Address(RVA = "0x1AB8934", Offset = "0x1AB4934", Length = "0x4C")]
	private void OnApplicationQuit()
	{
	}

	[Token(Token = "0x6000510")]
	[Address(RVA = "0x1AB7D70", Offset = "0x1AB3D70", Length = "0x328")]
	private void _0024zOzOXS(string _1, Action<string, List<string>> _2, Action _3 = null)
	{
	}

	[IteratorStateMachine(typeof(_0024LezSFD))]
	[Token(Token = "0x6000511")]
	[Address(RVA = "0x1AB8980", Offset = "0x1AB4980", Length = "0xF0")]
	private IEnumerator _0024pVhymJ(LobbySearch _1, string _2, string _3, Action<string, List<string>> _4, Action _5)
	{
		return null;
	}

	[Token(Token = "0x6000512")]
	[Address(RVA = "0x1AB8A70", Offset = "0x1AB4A70", Length = "0x2C")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000513")]
	[Address(RVA = "0x1AB8A9C", Offset = "0x1AB4A9C", Length = "0xA0")]
	private static string _0024OEJqCy(LobbyDetails _1)
	{
		return null;
	}

	[Token(Token = "0x6000514")]
	[Address(RVA = "0x1AB8B3C", Offset = "0x1AB4B3C", Length = "0x190")]
	private static List<string> _0024NPWAms(LobbyDetails _1, string _2, string _3, int _4)
	{
		return null;
	}

	[Token(Token = "0x6000515")]
	[Address(RVA = "0x1AB8CCC", Offset = "0x1AB4CCC", Length = "0x1B0")]
	private static string _0024ZOeGXk(LobbyDetails _1, string _2)
	{
		return null;
	}

	[Token(Token = "0x6000516")]
	[Address(RVA = "0x1AB8E7C", Offset = "0x1AB4E7C", Length = "0x114")]
	public _0024lkNyNv()
	{
	}
}
