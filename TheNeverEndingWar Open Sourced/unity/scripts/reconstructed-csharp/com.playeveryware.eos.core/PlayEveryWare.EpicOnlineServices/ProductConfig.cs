using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using PlayEveryWare.Common;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices;

[ConfigGroup("Product Configuration", new string[] { null, "Deployment Configuration" }, false)]
[Token(Token = "0x200003F")]
public class ProductConfig : Config
{
	[Token(Token = "0x2000040")]
	public sealed class PlatformConfigsUpdatedEventArgs : EventArgs
	{
		[Token(Token = "0x40000B4")]
		[FieldOffset(Offset = "0x10")]
		public readonly IEnumerable<PlatformManager.Platform> PlatformConfigsUpdated;

		[Token(Token = "0x60000EE")]
		[Address(RVA = "0x1BDBAE4", Offset = "0x1BD7AE4", Length = "0x74")]
		public PlatformConfigsUpdatedEventArgs(IEnumerable<PlatformManager.Platform> platformConfigsUpdated)
		{
			object obj = this + 16;
			obj = platformConfigsUpdated;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x2000041")]
	internal class PreviousEOSConfig : Config
	{
		[Token(Token = "0x40000B5")]
		[FieldOffset(Offset = "0x38")]
		public string productName;

		[Token(Token = "0x40000B6")]
		[FieldOffset(Offset = "0x40")]
		public string productVersion;

		[Token(Token = "0x40000B7")]
		[FieldOffset(Offset = "0x48")]
		public string productID;

		[Token(Token = "0x40000B8")]
		[FieldOffset(Offset = "0x50")]
		public List<SandboxDeploymentOverride> sandboxDeploymentOverrides;

		[Token(Token = "0x40000B9")]
		[FieldOffset(Offset = "0x58")]
		public string sandboxID;

		[Token(Token = "0x40000BA")]
		[FieldOffset(Offset = "0x60")]
		public string deploymentID;

		[Token(Token = "0x40000BB")]
		[FieldOffset(Offset = "0x68")]
		public string clientSecret;

		[Token(Token = "0x40000BC")]
		[FieldOffset(Offset = "0x70")]
		public string clientID;

		[Token(Token = "0x40000BD")]
		[FieldOffset(Offset = "0x78")]
		public string encryptionKey;

		[Token(Token = "0x60000EF")]
		[Address(RVA = "0x1BDBB58", Offset = "0x1BD7B58", Length = "0xEC")]
		static PreviousEOSConfig()
		{
			// not recovered: Unmanaged memory load: [3CE14D0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [3CE14E0]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE14E8]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v58 @ X0_v3+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [3CE14D8]
			object obj6 = 0;
			Func<System.__Canon> func = new Func<System.__Canon>(obj5, (IntPtr)obj4);
			// not recovered: Method not found @1E4C6BC
		}

		[Token(Token = "0x60000F0")]
		[Address(RVA = "0x1BDBC44", Offset = "0x1BD7C44", Length = "0x70")]
		protected PreviousEOSConfig()
		{
			// not recovered: Unmanaged memory load: [3CE11C0]
			object filename = 0;
			base._002Ector((string)filename);
		}
	}

	[ConfigField("Product Name", ConfigFieldType.Text, "Enter your product name as it appears in the EOS Dev Portal here.", 0, null)]
	[NonEmptyStringFieldValidator]
	[Token(Token = "0x40000AA")]
	[FieldOffset(Offset = "0x38")]
	public string ProductName;

	[ConfigField("Product Id", ConfigFieldType.Guid, "Enter your Product Id as it appears in the EOS Dev Portal here.", 0, null)]
	[GUIDFieldValidator]
	[Token(Token = "0x40000AB")]
	[FieldOffset(Offset = "0x40")]
	public Guid ProductId;

	[ConfigField("Version", ConfigFieldType.Text, "Use this to indicate to the EOS SDK your game version.", 0, null)]
	[NonEmptyStringFieldValidator]
	[Token(Token = "0x40000AC")]
	[FieldOffset(Offset = "0x50")]
	public string ProductVersion;

	[JsonProperty("imported")]
	[Token(Token = "0x40000AD")]
	[FieldOffset(Offset = "0x58")]
	private bool _configImported;

	[ConfigField("Client Credentials", ConfigFieldType.SetOfClientCredentials, "Enter the client credentials you have defined in the Epic Dev Portal.", 1, null)]
	[ClientCredentialsFieldValidator]
	[Token(Token = "0x40000AE")]
	[FieldOffset(Offset = "0x60")]
	public SetOfNamed<EOSClientCredentials> Clients;

	[ConfigField("Production Environments", ConfigFieldType.ProductionEnvironments, "Enter the details of your deployment and sandboxes as they exist within the Epic Dev Portal.", 1, null)]
	[ProductionEnvironmentsFieldValidator]
	[Token(Token = "0x40000AF")]
	[FieldOffset(Offset = "0x68")]
	public ProductionEnvironments Environments;

	[JsonIgnore]
	[Token(Token = "0x40000B0")]
	[FieldOffset(Offset = "0x70")]
	private bool _deploymentDefinedWhenLoaded;

	[JsonIgnore]
	[Token(Token = "0x40000B1")]
	[FieldOffset(Offset = "0x71")]
	private bool _clientCredentialsDefinedWhenLoaded;

	[CompilerGenerated]
	[Token(Token = "0x40000B2")]
	private static EventHandler<PlatformConfigsUpdatedEventArgs> m_DeploymentsUpdatedEvent;

	[CompilerGenerated]
	[Token(Token = "0x40000B3")]
	private static EventHandler<PlatformConfigsUpdatedEventArgs> m_ClientCredentialsUpdatedEvent;

	[Token(Token = "0x14000003")]
	public static event EventHandler<PlatformConfigsUpdatedEventArgs> DeploymentsUpdatedEvent
	{
		[CompilerGenerated]
		[Token(Token = "0x60000E0")]
		[Address(RVA = "0x1BDAB4C", Offset = "0x1BD6B4C", Length = "0xF4")]
		add
		{
			// not recovered: Unmanaged memory load: [3CE13F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE1400]
			object obj4 = 0;
			Delegate obj5 = (Delegate)obj3;
			object obj7 = default;
			Delegate obj12 = default;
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
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj11 = (((object)obj12 != obj5) ? obj12 : obj5);
				// not recovered: Method not found @1835088
				bool flag2 = (object)obj11 != obj5;
				obj5 = obj11;
				if (!flag2)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x60000E1")]
		[Address(RVA = "0x1BDAC40", Offset = "0x1BD6C40", Length = "0xF4")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CE13F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE1400]
			object obj4 = 0;
			Delegate obj5 = (Delegate)obj3;
			object obj7 = default;
			Delegate obj12 = default;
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
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj11 = (((object)obj12 != obj5) ? obj12 : obj5);
				// not recovered: Method not found @1835088
				bool flag2 = (object)obj11 != obj5;
				obj5 = obj11;
				if (!flag2)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[Token(Token = "0x14000004")]
	public static event EventHandler<PlatformConfigsUpdatedEventArgs> ClientCredentialsUpdatedEvent
	{
		[CompilerGenerated]
		[Token(Token = "0x60000E2")]
		[Address(RVA = "0x1BDAD34", Offset = "0x1BD6D34", Length = "0xF4")]
		add
		{
			// not recovered: Unmanaged memory load: [3CE13F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE1400]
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
		[Token(Token = "0x60000E3")]
		[Address(RVA = "0x1BDAE28", Offset = "0x1BD6E28", Length = "0xF4")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CE13F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE1400]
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

	[Token(Token = "0x60000E4")]
	[Address(RVA = "0x1BDAF1C", Offset = "0x1BD6F1C", Length = "0xEC")]
	static ProductConfig()
	{
		// not recovered: Unmanaged memory load: [3CE1408]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CE1418]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE1420]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v58 @ X0_v3+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE1410]
		object obj6 = 0;
		Func<System.__Canon> func = new Func<System.__Canon>(obj5, (IntPtr)obj4);
		// not recovered: Method not found @1E4C6BC
	}

	[Token(Token = "0x60000E5")]
	[Address(RVA = "0x1BDB008", Offset = "0x1BD7008", Length = "0x34")]
	protected override bool NeedsMigration()
	{
		if ((object)this != null)
		{
			if (base.NeedsMigration())
			{
				return true;
			}
			return !_configImported;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60000E6")]
	[Address(RVA = "0x1BDB03C", Offset = "0x1BD703C", Length = "0x118")]
	protected ProductConfig()
	{
		// not recovered: Unmanaged memory load: [3CE0FD8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE1428]
		object defaultNamePattern = 0;
		// not recovered: Unmanaged memory load: [3CE1430]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE1098]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE1438]
		object filename = 0;
		SetOfNamed<System.__Canon> setOfNamed = new SetOfNamed<System.__Canon>((string)defaultNamePattern);
		object obj4 = this + 96;
		obj4 = setOfNamed;
		// not recovered: Method not found @1833880
		ProductionEnvironments productionEnvironments = new ProductionEnvironments();
		object obj5 = this + 104;
		obj5 = productionEnvironments;
		// not recovered: Method not found @1833880
		base._002Ector((string)filename);
	}

	[Token(Token = "0x60000E7")]
	[Address(RVA = "0x1BDB2D4", Offset = "0x1BD72D4", Length = "0x4C")]
	protected override void OnReadCompleted()
	{
		bool deploymentDefinedWhenLoaded = Environments.TryGetFirstDefinedNamedDeployment(out var _);
		_deploymentDefinedWhenLoaded = deploymentDefinedWhenLoaded;
		bool clientCredentialsDefinedWhenLoaded = TryGetFirstCompleteNamedClientCredentials(out var _);
		_clientCredentialsDefinedWhenLoaded = clientCredentialsDefinedWhenLoaded;
	}

	[Token(Token = "0x60000E8")]
	[Address(RVA = "0x1BD95AC", Offset = "0x1BD55AC", Length = "0x154")]
	public unsafe bool TryGetFirstCompleteNamedClientCredentials(out Named<EOSClientCredentials> credentials)
	{
		ref Named<EOSClientCredentials> reference = ref *(Named<EOSClientCredentials>*)null;
		// not recovered: Method not found @1833880
		bool flag = Clients == null;
		object obj2 = default;
		object obj = obj2;
		object obj3 = 0;
		object obj4 = default;
		NullReferenceException ex3 = default;
		NullReferenceException ex4;
		if (!flag)
		{
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)Clients).GetEnumerator();
			List<System.__Canon>.Enumerator enumerator2 = default;
			List<System.__Canon>.Enumerator enumerator3 = default;
			while (true)
			{
				List<System.__Canon>.Enumerator enumerator4;
				if (enumerator2.MoveNext())
				{
					if (obj2 != null)
					{
						// not recovered: Unmanaged memory load: [v35 @ stack_-48+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v35 @ stack_-48+20]
							if (!((EOSClientCredentials)0).IsComplete)
							{
								continue;
							}
							reference = ref *(Named<EOSClientCredentials>*)obj2;
							// not recovered: Method not found @1833880
							goto IL_00e2;
						}
					}
					else
					{
						NullReferenceException ex = new NullReferenceException();
					}
					NullReferenceException ex2 = new NullReferenceException();
					obj = 0;
					enumerator2 = enumerator3;
					obj4 = 0;
					enumerator4 = enumerator3;
					ex3 = (NullReferenceException)(&enumerator2);
					obj3 = 0;
					break;
				}
				goto IL_00e2;
				IL_00e2:
				// not recovered: Method not found @277284C
				obj = 0;
				enumerator2 = enumerator3;
				obj4 = 0;
				enumerator4 = enumerator3;
				ex3 = (NullReferenceException)(&enumerator2);
				obj3 = 0;
				ex4 = (NullReferenceException)(&enumerator2);
				goto IL_012d;
			}
		}
		ex4 = new NullReferenceException();
		goto IL_01d3;
		IL_030d:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_012d:
		bool flag2 = obj == null;
		object obj5 = !flag2;
		if (obj5 == null)
		{
			bool flag3 = credentials == null;
			return !flag3;
		}
		goto IL_01d3;
		IL_01d3:
		// not recovered: Method not found @186C100
		object obj6;
		OutOfMemoryException ex5;
		if ((nint)obj3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj6 = obj4;
		}
		else
		{
			bool flag4 = (nint)obj3 != 1;
			OutOfMemoryException ex6 = default;
			ex5 = ex6;
			if (flag4)
			{
				goto IL_030d;
			}
			// not recovered: Method not found @3AE3D70
			object obj7 = default;
			obj6 = obj7;
			// not recovered: Method not found @3AE3D80
			obj4 = obj7;
		}
		// not recovered: Method not found @277284C
		bool flag5 = obj6 == null;
		obj3 = 0;
		ex4 = ex3;
		if (flag5)
		{
			goto IL_012d;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		obj3 = 0;
		ex5 = ex7;
		goto IL_030d;
	}

	[Token(Token = "0x60000E9")]
	[Address(RVA = "0x1BDB320", Offset = "0x1BD7320", Length = "0xC8")]
	private unsafe void MigrateProductNameVersionAndId(PreviousEOSConfig config)
	{
		object obj = this + 56;
		obj = config.productName;
		// not recovered: Method not found @1833880
		object obj2 = this + 80;
		obj2 = config.productVersion;
		// not recovered: Method not found @1833880
		bool flag = string.IsNullOrWhiteSpace(config.productID);
		bool flag2 = !flag;
		object obj3 = !flag2;
		if (obj3 == null && !Guid.TryParse(config.productID, out *(Guid*)(this + 64)))
		{
			// not recovered: Unmanaged memory load: [3CE1480]
			object message = 0;
			Debug.LogWarning(message);
		}
	}

	[Token(Token = "0x60000EA")]
	[Address(RVA = "0x1BDB3E8", Offset = "0x1BD73E8", Length = "0xD0")]
	private void MigrateClientCredentials(PreviousEOSConfig config)
	{
		bool flag = string.IsNullOrWhiteSpace(config.clientID);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null && !string.IsNullOrWhiteSpace(config.clientSecret))
		{
			// not recovered: Unmanaged memory load: [3CE1488]
			object obj2 = 0;
			EOSClientCredentials value = new EOSClientCredentials(config.clientID, config.clientSecret, config.encryptionKey);
			bool flag3 = ((SetOfNamed<System.__Canon>)(object)Clients).Add((System.__Canon)(object)value);
		}
	}

	[Token(Token = "0x60000EB")]
	[Address(RVA = "0x1BDB518", Offset = "0x1BD7518", Length = "0xFC")]
	private unsafe void MigrateSandboxAndDeployment(PreviousEOSConfig config)
	{
		bool flag = string.IsNullOrWhiteSpace(config.sandboxID);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		bool flag3 = string.IsNullOrEmpty(config.deploymentID);
		bool flag4 = !flag3;
		object obj2 = !flag4;
		if (obj2 == null)
		{
			SandboxId sandboxId = default;
			sandboxId.Value = config.sandboxID;
			Guid guid = Guid.Parse(config.deploymentID);
			// not recovered: Method not found @1833880
			object obj3 = default;
			bool flag5 = Environments.AddDeployment((Deployment)(&obj3));
			bool flag6 = !flag5;
			object obj4 = !flag6;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE1498]
				object message = 0;
				Debug.LogWarning(message);
			}
		}
	}

	[Token(Token = "0x60000EC")]
	[Address(RVA = "0x1BDB818", Offset = "0x1BD7818", Length = "0x1DC")]
	private unsafe void MigrateSandboxAndDeploymentOverrides(PreviousEOSConfig config)
	{
		PreviousEOSConfig previousEOSConfig = default;
		bool flag = (object)previousEOSConfig == null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		SandboxId sandboxId = (SandboxId)0;
		object obj2 = default;
		object obj = obj2;
		List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)0;
		PreviousEOSConfig previousEOSConfig2 = previousEOSConfig;
		object obj3 = default;
		NullReferenceException ex4 = default;
		NullReferenceException ex5;
		if (!flag)
		{
			if (previousEOSConfig.sandboxDeploymentOverrides == null)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CE14B8]
			previousEOSConfig2 = (PreviousEOSConfig)0;
			List<System.__Canon>.Enumerator enumerator3 = ((List<System.__Canon>)(object)previousEOSConfig.sandboxDeploymentOverrides).GetEnumerator();
			enumerator = (List<System.__Canon>.Enumerator)0;
			sandboxId = (SandboxId)0;
			List<System.__Canon>.Enumerator enumerator5 = default;
			List<System.__Canon>.Enumerator enumerator4 = enumerator5;
			List<System.__Canon>.Enumerator enumerator6 = default;
			while (enumerator2.MoveNext())
			{
				bool flag2 = obj2 == null;
				sandboxId = (SandboxId)0;
				previousEOSConfig = null;
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [v69 @ stack_-70+10]
					sandboxId.Value = (string)0;
					// not recovered: Unmanaged memory load: [v69 @ stack_-70+18]
					Guid guid = Guid.Parse((string)0);
					// not recovered: Method not found @1833880
					ProductionEnvironments environments = Environments;
					bool flag3 = Environments == null;
					previousEOSConfig = null;
					if (flag3)
					{
						goto IL_01cf;
					}
					if (environments.Deployments__BackingField != null)
					{
						bool flag4 = environments.Deployments__BackingField.Add((Deployment)(&enumerator6));
						enumerator4 = enumerator;
						continue;
					}
					NullReferenceException ex = new NullReferenceException();
					previousEOSConfig = null;
				}
				NullReferenceException ex2 = new NullReferenceException();
				goto IL_01cf;
				IL_01cf:
				NullReferenceException ex3 = new NullReferenceException();
				obj = 0;
				enumerator2 = enumerator5;
				obj3 = 0;
				ex4 = (NullReferenceException)(&enumerator2);
				goto IL_0200;
			}
			// not recovered: Method not found @277284C
			obj = 0;
			enumerator2 = enumerator5;
			obj3 = 0;
			previousEOSConfig = null;
			ex4 = (NullReferenceException)(&enumerator2);
			ex5 = (NullReferenceException)(&enumerator2);
			goto IL_0184;
		}
		goto IL_0200;
		IL_0184:
		bool flag5 = obj == null;
		object obj4 = !flag5;
		if (obj4 == null)
		{
			return;
		}
		goto IL_020e;
		IL_0388:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0200:
		ex5 = new NullReferenceException();
		goto IL_020e;
		IL_020e:
		// not recovered: Method not found @186C100
		object obj5;
		OutOfMemoryException ex6;
		if ((nint)previousEOSConfig == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj5 = obj3;
		}
		else
		{
			bool flag6 = (nint)previousEOSConfig != 1;
			OutOfMemoryException ex7 = default;
			ex6 = ex7;
			if (flag6)
			{
				goto IL_0388;
			}
			// not recovered: Method not found @3AE3D70
			object obj6 = default;
			obj5 = obj6;
			// not recovered: Method not found @3AE3D80
			obj3 = obj6;
		}
		// not recovered: Method not found @277284C
		bool flag7 = obj5 == null;
		previousEOSConfig = null;
		ex5 = ex4;
		if (flag7)
		{
			goto IL_0184;
		}
		OutOfMemoryException ex8 = new OutOfMemoryException();
		previousEOSConfig = null;
		ex6 = ex8;
		goto IL_0388;
	}

	[Token(Token = "0x60000ED")]
	[Address(RVA = "0x1BDB9F4", Offset = "0x1BD79F4", Length = "0xF0")]
	protected override void MigrateConfig()
	{
		object obj = this + 104;
		bool flag = obj == null;
		object obj2 = !flag;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CE1098]
			object obj3 = 0;
			ProductionEnvironments productionEnvironments = new ProductionEnvironments();
			obj = productionEnvironments;
			// not recovered: Method not found @1833880
		}
		// not recovered: Unmanaged memory load: [3CE14C0]
		object obj4 = 0;
		// not recovered: Method not found @1E47F74
		PreviousEOSConfig config = default;
		MigrateProductNameVersionAndId(config);
		MigrateClientCredentials(config);
		MigrateSandboxAndDeployment(config);
		MigrateSandboxAndDeploymentOverrides(config);
		_configImported = true;
	}
}
