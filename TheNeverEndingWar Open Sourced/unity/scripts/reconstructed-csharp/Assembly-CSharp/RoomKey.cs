using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000111")]
public class RoomKey : MonoBehaviour
{
	[Token(Token = "0x4000974")]
	[FieldOffset(Offset = "0x20")]
	public string value;

	[Token(Token = "0x4000975")]
	[FieldOffset(Offset = "0x28")]
	public Transform cap;

	[Token(Token = "0x4000976")]
	[FieldOffset(Offset = "0x30")]
	public Renderer capRenderer;

	[Token(Token = "0x4000977")]
	[FieldOffset(Offset = "0x38")]
	public Color idleColor;

	[Token(Token = "0x4000978")]
	[FieldOffset(Offset = "0x48")]
	public Color pressedColor;

	[Token(Token = "0x4000979")]
	[FieldOffset(Offset = "0x58")]
	public Vector3 pressCenter;

	[Token(Token = "0x400097A")]
	[FieldOffset(Offset = "0x64")]
	public Vector3 pressSize;

	[Token(Token = "0x400097B")]
	[FieldOffset(Offset = "0x70")]
	public float pushDepth;

	[Token(Token = "0x400097C")]
	[FieldOffset(Offset = "0x74")]
	public float pushSpeed;

	[HideInInspector]
	[Token(Token = "0x400097D")]
	[FieldOffset(Offset = "0x78")]
	public bool held;

	[HideInInspector]
	[Token(Token = "0x400097E")]
	[FieldOffset(Offset = "0x7C")]
	public float readyTime;

	[Token(Token = "0x400097F")]
	[FieldOffset(Offset = "0x80")]
	private Vector3 _0024msmhhr;

	[Token(Token = "0x4000980")]
	[FieldOffset(Offset = "0x8C")]
	private float _0024biKqZR;

	[Token(Token = "0x4000981")]
	[FieldOffset(Offset = "0x90")]
	private float _0024yyjnpy;

	[Token(Token = "0x4000982")]
	[FieldOffset(Offset = "0x98")]
	private MaterialPropertyBlock _0024RtdQhz;

	[Token(Token = "0x60007AB")]
	[Address(RVA = "0x1AFA5F4", Offset = "0x1AF65F4", Length = "0xC0")]
	private void Awake()
	{
		if ((bool)cap)
		{
			Vector3 localPosition = cap.localPosition;
			Vector3 vector = default;
			_0024msmhhr = vector;
		}
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj = 0;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj2 = this + 152;
		obj2 = materialPropertyBlock;
		// not recovered: Method not found @1833880
		_0024YnSYgH(0f);
	}

	[Token(Token = "0x60007AC")]
	[Address(RVA = "0x1AF4DF8", Offset = "0x1AF0DF8", Length = "0xAC")]
	public bool _0024mGvdiW(Vector3 _1)
	{
		if ((object)this != null)
		{
			Transform transform = base.transform;
			if ((object)transform != null)
			{
				Vector3 vector = transform.InverseTransformPoint(_1);
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				double num = (double)pressSize * 0.5;
				bool flag = _1 < (object)num;
				object obj = !flag;
				double num2 = (double)_1 - num;
				bool flag2 = num2 == 0.0;
				object obj2 = !flag2;
				object obj3 = obj & obj2;
				if (obj3 == null)
				{
					// not recovered: Unmanaged memory load: [this @ X0 (RoomKey)+68]
					double num3 = 0.0 * 0.5;
					// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
					object obj4 = default;
					bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num3);
					object obj5 = !flag3;
					double num4 = (double)obj4 - num3;
					bool flag4 = num4 == 0.0;
					object obj6 = ~obj5;
					object obj7 = obj6 | flag4;
					if (obj7 != null)
					{
						// not recovered: Unmanaged memory load: [this @ X0 (RoomKey)+60]
						object obj9 = default;
						object obj8 = obj9 - 0;
						// not recovered: Unmanaged memory load: [this @ X0 (RoomKey)+6C]
						double num5 = 0.0 * 0.5;
						// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
						bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5);
						object obj10 = !flag5;
						double num6 = (double)obj8 - num5;
						bool flag6 = num6 == 0.0;
						object obj11 = ~obj10;
						return (byte)((obj11 | flag6) ? 1 : 0) != 0;
					}
				}
				return false;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60007AD")]
	[Address(RVA = "0x1AF4EA4", Offset = "0x1AF0EA4", Length = "0xC")]
	public void _0024GsHclK()
	{
		_0024yyjnpy = 1f;
	}

	[Token(Token = "0x60007AE")]
	[Address(RVA = "0x1AFA7C4", Offset = "0x1AF67C4", Length = "0x164")]
	private void Update()
	{
		float deltaTime = Time.deltaTime;
		float num = pushSpeed * deltaTime;
		float num2 = pushSpeed * deltaTime;
		float num3 = 0f - num2;
		double num4 = (held ? 1.0 : 0.0);
		double num5 = num4 - (double)_0024biKqZR;
		bool flag = num5 < 0.0;
		object obj = num5 ^ num5;
		object obj2 = num5 & obj;
		bool flag2 = (nint)obj2 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag3 = flag == flag2;
		object obj3 = !flag3;
		object obj4 = ~obj3;
		if (obj4 != null)
		{
			num3 = num;
		}
		bool flag4 = num5 < (double)num;
		object obj5 = !flag4;
		double num6 = num5 - (double)num;
		bool flag5 = num6 == 0.0;
		float num7 = _0024biKqZR + num3;
		object obj6 = !flag5;
		object obj7 = obj5 & obj6;
		object obj8 = ~obj7;
		double num8 = ((obj8 != null) ? num4 : ((double)num7));
		_0024biKqZR = (float)num8;
		if ((bool)cap)
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj9 = 0;
			object obj10 = obj9;
			// not recovered: Unmanaged memory load: [v142 @ X8_v7+98]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v124 @ X8_v8+18]
			object obj13 = default;
			object obj12 = 0 * obj13;
			Vector3 localPosition = _0024msmhhr - obj12;
			cap.localPosition = localPosition;
		}
		if (_0024yyjnpy > 0f)
		{
			float deltaTime2 = Time.deltaTime;
			float num9 = deltaTime2 * 4f;
			float num10 = deltaTime2 * 4f;
			float num11 = 0f - num10;
			float num12 = 0f - _0024yyjnpy;
			// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
			bool flag6 = num12 < 0f;
			object obj14 = num12 ^ num12;
			object obj15 = num12 & obj14;
			bool flag7 = (nint)obj15 < 0;
			bool flag8 = flag6 == flag7;
			object obj16 = !flag8;
			object obj17 = ~obj16;
			if (obj17 != null)
			{
				num11 = num9;
			}
			bool flag9 = 4.0 < (double)num9;
			object obj18 = !flag9;
			double num13 = 4.0 - (double)num9;
			bool flag10 = num13 == 0.0;
			float num14 = _0024yyjnpy + num11;
			object obj19 = !flag10;
			object obj20 = obj18 & obj19;
			object obj21 = ~obj20;
			if (obj21 != null)
			{
				num14 = 0f;
			}
			_0024yyjnpy = num14;
			_0024YnSYgH(num14);
		}
	}

	[Token(Token = "0x60007AF")]
	[Address(RVA = "0x1AFA6B4", Offset = "0x1AF66B4", Length = "0x110")]
	private void _0024YnSYgH(float _1)
	{
		if ((bool)capRenderer)
		{
			capRenderer.GetPropertyBlock(_0024RtdQhz);
			if (_1 < 0f || (double)_1 > 1.0)
			{
			}
			// not recovered: Unmanaged memory load: [3CD4C28]
			object obj = 0;
			object obj2 = pressedColor - idleColor;
			object obj4 = default;
			object obj3 = obj2 * obj4;
			Color color = idleColor + obj3;
			_0024RtdQhz.SetColor((string)obj, color);
			capRenderer.SetPropertyBlock(_0024RtdQhz);
		}
	}

	[Token(Token = "0x60007B0")]
	[Address(RVA = "0x1AFA928", Offset = "0x1AF6928", Length = "0x88")]
	private unsafe void OnDrawGizmosSelected()
	{
		Transform transform = base.transform;
		Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
		object obj = default;
		Gizmos.matrix = (Matrix4x4)(&obj);
		// not recovered: Unmanaged memory load: [A1DE08]
		Gizmos.color = (Color)0;
		Gizmos.DrawWireCube(pressCenter, pressSize);
	}

	[Token(Token = "0x60007B1")]
	[Address(RVA = "0x1AFA9B0", Offset = "0x1AF69B0", Length = "0x38")]
	public RoomKey()
	{
		// not recovered: Unmanaged memory load: [A20050]
		idleColor = (Color)0;
		// not recovered: Unmanaged memory load: [A1FDA0]
		pressedColor = (Color)0;
		// not recovered: Unmanaged memory load: [A1F9E0]
		pressCenter = (Vector3)0;
		// not recovered: Unmanaged memory load: [A1F670]
		_ = 0;
		base._002Ector();
	}
}
