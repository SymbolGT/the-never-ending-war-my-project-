using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000169")]
public class _0024zZFFGA
{
	[Token(Token = "0x4000DBA")]
	public const float _0024EDmoVM = 14000f;

	[Token(Token = "0x4000DBB")]
	public const float _0024SZmAwr = 450f;

	[Token(Token = "0x4000DBC")]
	public const float _0024ohikDf = 6000f;

	[Token(Token = "0x4000DBD")]
	public const float _0024JtrjvR = 0.9f;

	[CompilerGenerated]
	[Token(Token = "0x4000DBE")]
	[FieldOffset(Offset = "0x10")]
	private WarCorpse _0024zGZDxA;

	[CompilerGenerated]
	[Token(Token = "0x4000DBF")]
	[FieldOffset(Offset = "0x18")]
	private Rigidbody _0024jFwhUY;

	[Token(Token = "0x4000DC0")]
	[FieldOffset(Offset = "0x20")]
	private Rigidbody _0024QJlLSZ;

	[Token(Token = "0x4000DC1")]
	[FieldOffset(Offset = "0x28")]
	private ConfigurableJoint _0024zfiBVV;

	[Token(Token = "0x4000DC2")]
	[FieldOffset(Offset = "0x30")]
	private float _0024ueCmSt;

	[Token(Token = "0x17000163")]
	public WarCorpse _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000B02")]
		[Address(RVA = "0x198D1D4", Offset = "0x19891D4", Length = "0x8")]
		get
		{
			return _0024zGZDxA;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000B03")]
		[Address(RVA = "0x198D1DC", Offset = "0x19891DC", Length = "0x8")]
		private set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000164")]
	public Rigidbody _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6000B04")]
		[Address(RVA = "0x198D1E4", Offset = "0x19891E4", Length = "0x8")]
		get
		{
			return _0024jFwhUY;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000B05")]
		[Address(RVA = "0x198D1EC", Offset = "0x19891EC", Length = "0x8")]
		private set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000165")]
	public Vector3 _0024RNniif
	{
		[Token(Token = "0x6000B06")]
		[Address(RVA = "0x198D1F4", Offset = "0x19891F4", Length = "0xCC")]
		get
		{
			bool flag = _0024jFwhUY;
			if (flag)
			{
				flag = _0024zfiBVV;
				if (flag)
				{
					if ((object)_0024jFwhUY != null)
					{
						Transform transform = _0024jFwhUY.transform;
						if ((object)_0024zfiBVV != null)
						{
							Vector3 anchor = _0024zfiBVV.anchor;
							Vector3 position = default;
							if ((object)transform != null)
							{
								return transform.TransformPoint(position);
							}
						}
					}
					NullReferenceException ex = new NullReferenceException();
					return (Vector3)ex;
				}
			}
			return (Vector3)flag;
		}
	}

	[Token(Token = "0x17000166")]
	public float _0024rBVOZE
	{
		[Token(Token = "0x6000B07")]
		[Address(RVA = "0x198D2C0", Offset = "0x19892C0", Length = "0x114")]
		get
		{
			float result;
			if ((bool)_0024zfiBVV)
			{
				Vector3 vector = _0024RNniif;
				Vector3 position = _0024QJlLSZ.position;
				object obj2 = default;
				object obj = obj2 - obj2;
				object obj4 = default;
				object obj3 = obj4 - obj4;
				object obj6 = default;
				object obj5 = obj6 - obj6;
				object obj7 = obj * obj;
				object obj8 = obj3 * obj3;
				object obj9 = obj7 + obj8;
				object obj10 = obj5 * obj5;
				result = (float)obj10 + (float)obj9;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			}
			else
			{
				result = 0f;
			}
			return result;
		}
	}

	[Token(Token = "0x17000167")]
	public Vector3 _0024RDPaOs
	{
		[Token(Token = "0x6000B08")]
		[Address(RVA = "0x198D3D4", Offset = "0x19893D4", Length = "0x94")]
		get
		{
			bool flag = _0024QJlLSZ;
			if (flag)
			{
				if ((object)_0024QJlLSZ != null)
				{
					return _0024QJlLSZ.position;
				}
				NullReferenceException ex = new NullReferenceException();
				return (Vector3)ex;
			}
			return (Vector3)flag;
		}
	}

	[Token(Token = "0x17000168")]
	public bool _0024yOjqiO
	{
		[Token(Token = "0x6000B09")]
		[Address(RVA = "0x198D468", Offset = "0x1989468", Length = "0x7C")]
		get
		{
			if ((bool)_0024zGZDxA)
			{
				return _0024zfiBVV;
			}
			return false;
		}
	}

	[Token(Token = "0x6000B0A")]
	[Address(RVA = "0x198D4E4", Offset = "0x19894E4", Length = "0x25C")]
	public void _0024xIrZIF(WarCorpse _1, Rigidbody _2, Vector3 _3, Vector3 _4, Quaternion _5)
	{
		bool flag = _0024yOjqiO;
		bool flag2 = !flag;
		Vector3 vector = _4;
		Vector3 vector2 = _3;
		if (!flag2)
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v88 @ X8_v14+98]
			object obj3 = 0;
			vector2 = (Vector3)obj3;
			_0024gWysSe((Vector3)obj3, (Vector3)obj3);
			vector = (Vector3)obj3;
		}
		object obj4 = this + 32;
		bool flag3 = (UnityEngine.Object)obj4;
		bool flag4 = !flag3;
		object obj5 = !flag4;
		Rigidbody rigidbody = _2;
		if (obj5 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4940]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [3CD5D50]
			object name = 0;
			GameObject gameObject = new GameObject((string)name);
			gameObject.layer = 2;
			// not recovered: Unmanaged memory load: [3CD5380]
			object obj7 = 0;
			// not recovered: Method not found @1E8AC94
			object obj8 = default;
			obj4 = obj8;
			// not recovered: Method not found @1833880
			((Rigidbody)obj4).isKinematic = true;
			((Rigidbody)obj4).useGravity = false;
			rigidbody = null;
		}
		Transform transform = ((Component)obj4).transform;
		transform.SetPositionAndRotation(_4, _5);
		((Rigidbody)obj4).position = _4;
		((Rigidbody)obj4).rotation = _5;
		object obj9 = this + 16;
		obj9 = _1;
		// not recovered: Method not found @1833880
		object obj10 = this + 24;
		obj10 = _2;
		// not recovered: Method not found @1833880
		_0024ueCmSt = 0f;
		_0024SGlBnl(_3);
		_1._0024zAasMV(this);
	}

	[Token(Token = "0x6000B0B")]
	[Address(RVA = "0x198D92C", Offset = "0x198992C", Length = "0x1F4")]
	private void _0024SGlBnl(Vector3 _1)
	{
		GameObject gameObject = _0024jFwhUY.gameObject;
		// not recovered: Unmanaged memory load: [3CD55E8]
		object obj = 0;
		// not recovered: Method not found @1E8AC94
		object obj2 = this + 40;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		((Joint)obj2).autoConfigureConnectedAnchor = false;
		((Joint)obj2).connectedBody = _0024QJlLSZ;
		Transform transform = _0024jFwhUY.transform;
		Vector3 vector = transform.InverseTransformPoint(_1);
		_0024zfiBVV.anchor = _1;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj4 = 0;
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [v166 @ X8_v8+98]
		object obj6 = 0;
		((Joint)obj2).connectedAnchor = (Vector3)obj6;
		((Joint)obj2).enablePreprocessing = false;
		((ConfigurableJoint)obj2).xDrive = (JointDrive)4891190671481421824L;
		((ConfigurableJoint)obj2).yDrive = (JointDrive)4891190671481421824L;
		((ConfigurableJoint)obj2).zDrive = (JointDrive)4891190671481421824L;
		if (_0024zGZDxA._0024UhlsFW(_0024jFwhUY))
		{
			((ConfigurableJoint)obj2).rotationDriveMode = RotationDriveMode.Slerp;
			((ConfigurableJoint)obj2).slerpDrive = (JointDrive)4647714816560988160L;
		}
	}

	[Token(Token = "0x6000B0C")]
	[Address(RVA = "0x198DB20", Offset = "0x1989B20", Length = "0x110")]
	public void _0024sOcJtS(Rigidbody _1)
	{
		if ((bool)_0024zfiBVV)
		{
			object obj = this + 24;
			Transform transform = ((Component)obj).transform;
			Vector3 anchor = _0024zfiBVV.anchor;
			Vector3 vector2 = default;
			Vector3 vector = transform.TransformPoint(vector2);
			UnityEngine.Object.Destroy(_0024zfiBVV);
			_0024jFwhUY = _1;
			// not recovered: Method not found @1833880
			_0024SGlBnl(vector2);
		}
	}

	[Token(Token = "0x6000B0D")]
	[Address(RVA = "0x198DC30", Offset = "0x1989C30", Length = "0x1B4")]
	public bool _0024uXDFAf(Vector3 _1, Quaternion _2, float _3)
	{
		if (_0024yOjqiO)
		{
			if ((object)_0024QJlLSZ != null)
			{
				Vector3 position = _0024QJlLSZ.position;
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
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)9.0))
				{
					goto IL_0233;
				}
				if ((object)_0024QJlLSZ != null)
				{
					_0024QJlLSZ.MovePosition(_1);
					if ((object)_0024QJlLSZ != null)
					{
						_0024QJlLSZ.MoveRotation(_2);
						if ((object)_0024jFwhUY != null)
						{
							Transform transform = _0024jFwhUY.transform;
							if ((object)_0024zfiBVV != null)
							{
								Vector3 anchor = _0024zfiBVV.anchor;
								if ((object)transform != null)
								{
									Vector3 vector = transform.TransformPoint((Vector3)_2);
									object obj12 = default;
									object obj11 = obj12 - obj5;
									object obj13 = obj11 * obj11;
									// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
									// not recovered: Unmanaged memory load: [A1D790]
									bool flag = (nint)obj13 <= 0;
									float num = 0f;
									if (!flag)
									{
										num = _0024ueCmSt + _3;
									}
									_0024ueCmSt = num;
									float num2 = num;
									// not recovered: Unmanaged memory load: [A1DC98]
									float num3 = num2 - 0f;
									return num3 < 0f;
								}
							}
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_0233;
		IL_0233:
		return false;
	}

	[Token(Token = "0x6000B0E")]
	[Address(RVA = "0x198D740", Offset = "0x1989740", Length = "0x1EC")]
	public void _0024gWysSe(Vector3 _1, Vector3 _2)
	{
		object obj = this + 16;
		object obj2 = obj + 8;
		object obj3 = obj + 24;
		if ((bool)(UnityEngine.Object)obj3)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)obj3);
		}
		obj3 = 0;
		// not recovered: Method not found @1833880
		obj = 0;
		// not recovered: Method not found @1833880
		obj2 = 0;
		// not recovered: Method not found @1833880
		if ((bool)(UnityEngine.Object)obj && (bool)(UnityEngine.Object)obj2)
		{
			Vector3 worldCenterOfMass = ((Rigidbody)obj2).worldCenterOfMass;
			Vector3 position = _0024QJlLSZ.position;
			object obj5 = default;
			object obj4 = obj5 - obj5;
			object obj7 = default;
			object obj6 = obj7 - obj7;
			object obj9 = default;
			object obj8 = obj9 * obj6;
			object obj11 = default;
			object obj10 = obj11 * obj4;
			object obj12 = obj8 - obj10;
			Vector3 linearVelocity = _1 + obj12;
			((Rigidbody)obj2).linearVelocity = linearVelocity;
			((WarCorpse)obj)._0024ZHGDot(this, (Rigidbody)obj2, _1);
		}
	}

	[Token(Token = "0x6000B0F")]
	[Address(RVA = "0x198DDE4", Offset = "0x1989DE4", Length = "0xB4")]
	public void _0024XqXfhj()
	{
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v41 @ X8_v5+98]
		object obj3 = 0;
		_0024gWysSe((Vector3)obj3, (Vector3)obj3);
		if ((bool)_0024QJlLSZ)
		{
			GameObject gameObject = _0024QJlLSZ.gameObject;
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	[Token(Token = "0x6000B10")]
	[Address(RVA = "0x198DE98", Offset = "0x1989E98", Length = "0x8")]
	public _0024zZFFGA()
	{
	}
}
