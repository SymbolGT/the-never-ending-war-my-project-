using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Newtonsoft.Json;
using PlayEveryWare.Common;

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
		}

		[Token(Token = "0x60000F0")]
		[Address(RVA = "0x1BDBC44", Offset = "0x1BD7C44", Length = "0x70")]
		protected PreviousEOSConfig()
			: base(null)
		{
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
		}
		[CompilerGenerated]
		[Token(Token = "0x60000E1")]
		[Address(RVA = "0x1BDAC40", Offset = "0x1BD6C40", Length = "0xF4")]
		remove
		{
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
		}
		[CompilerGenerated]
		[Token(Token = "0x60000E3")]
		[Address(RVA = "0x1BDAE28", Offset = "0x1BD6E28", Length = "0xF4")]
		remove
		{
		}
	}

	[Token(Token = "0x60000E4")]
	[Address(RVA = "0x1BDAF1C", Offset = "0x1BD6F1C", Length = "0xEC")]
	static ProductConfig()
	{
	}

	[Token(Token = "0x60000E5")]
	[Address(RVA = "0x1BDB008", Offset = "0x1BD7008", Length = "0x34")]
	protected override bool NeedsMigration()
	{
		return false;
	}

	[Token(Token = "0x60000E6")]
	[Address(RVA = "0x1BDB03C", Offset = "0x1BD703C", Length = "0x118")]
	protected ProductConfig()
		: base(null)
	{
	}

	[Token(Token = "0x60000E7")]
	[Address(RVA = "0x1BDB2D4", Offset = "0x1BD72D4", Length = "0x4C")]
	protected override void OnReadCompleted()
	{
	}

	[Token(Token = "0x60000E8")]
	[Address(RVA = "0x1BD95AC", Offset = "0x1BD55AC", Length = "0x154")]
	public bool TryGetFirstCompleteNamedClientCredentials(out Named<EOSClientCredentials> credentials)
	{
		credentials = null;
		return false;
	}

	[Token(Token = "0x60000E9")]
	[Address(RVA = "0x1BDB320", Offset = "0x1BD7320", Length = "0xC8")]
	private void MigrateProductNameVersionAndId(PreviousEOSConfig config)
	{
	}

	[Token(Token = "0x60000EA")]
	[Address(RVA = "0x1BDB3E8", Offset = "0x1BD73E8", Length = "0xD0")]
	private void MigrateClientCredentials(PreviousEOSConfig config)
	{
	}

	[Token(Token = "0x60000EB")]
	[Address(RVA = "0x1BDB518", Offset = "0x1BD7518", Length = "0xFC")]
	private void MigrateSandboxAndDeployment(PreviousEOSConfig config)
	{
	}

	[Token(Token = "0x60000EC")]
	[Address(RVA = "0x1BDB818", Offset = "0x1BD7818", Length = "0x1DC")]
	private void MigrateSandboxAndDeploymentOverrides(PreviousEOSConfig config)
	{
	}

	[Token(Token = "0x60000ED")]
	[Address(RVA = "0x1BDB9F4", Offset = "0x1BD79F4", Length = "0xF0")]
	protected override void MigrateConfig()
	{
	}
}
