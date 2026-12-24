using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.Account;
using D3.Hero;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Console;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class MigrationData : IMessage<MigrationData>, IMessage, IEquatable<MigrationData>, IDeepCloneable<MigrationData>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum Platform
		{
			[OriginalName("PLATFORM_XBOX360")]
			Xbox360 = 1,
			[OriginalName("PLATFORM_XBOXONE")]
			Xboxone,
			[OriginalName("PLATFORM_PS3")]
			Ps3,
			[OriginalName("PLATFORM_PS4")]
			Ps4
		}
	}

	private static readonly MessageParser<MigrationData> _parser = new MessageParser<MigrationData>(() => new MigrationData());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int TitleVersionFieldNumber = 1;

	private static readonly uint TitleVersionDefaultValue = 0u;

	private uint titleVersion_;

	public const int ExportPlatformFieldNumber = 2;

	private static readonly uint ExportPlatformDefaultValue = 0u;

	private uint exportPlatform_;

	public const int AccountFieldNumber = 3;

	private D3.Account.SavedDefinition account_;

	public const int ProfileFieldNumber = 4;

	private Profile profile_;

	public const int HeroesFieldNumber = 5;

	private static readonly FieldCodec<D3.Hero.SavedDefinition> _repeated_heroes_codec = FieldCodec.ForMessage(42u, D3.Hero.SavedDefinition.Parser);

	private readonly RepeatedField<D3.Hero.SavedDefinition> heroes_ = new RepeatedField<D3.Hero.SavedDefinition>();

	public const int LicensesFieldNumber = 6;

	private static readonly uint LicensesDefaultValue = 0u;

	private uint licenses_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MigrationData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ConsoleReflection.Descriptor.MessageTypes[4];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint TitleVersion
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return titleVersion_;
			}
			return TitleVersionDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			titleVersion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTitleVersion => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ExportPlatform
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return exportPlatform_;
			}
			return ExportPlatformDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			exportPlatform_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasExportPlatform => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public D3.Account.SavedDefinition Account
	{
		get
		{
			return account_;
		}
		set
		{
			account_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Profile Profile
	{
		get
		{
			return profile_;
		}
		set
		{
			profile_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<D3.Hero.SavedDefinition> Heroes => heroes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Licenses
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return licenses_;
			}
			return LicensesDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			licenses_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLicenses => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MigrationData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MigrationData(MigrationData other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		titleVersion_ = other.titleVersion_;
		exportPlatform_ = other.exportPlatform_;
		account_ = ((other.account_ != null) ? other.account_.Clone() : null);
		profile_ = ((other.profile_ != null) ? other.profile_.Clone() : null);
		heroes_ = other.heroes_.Clone();
		licenses_ = other.licenses_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MigrationData Clone()
	{
		return new MigrationData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTitleVersion()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearExportPlatform()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLicenses()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MigrationData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MigrationData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TitleVersion != other.TitleVersion)
		{
			return false;
		}
		if (ExportPlatform != other.ExportPlatform)
		{
			return false;
		}
		if (!object.Equals(Account, other.Account))
		{
			return false;
		}
		if (!object.Equals(Profile, other.Profile))
		{
			return false;
		}
		if (!heroes_.Equals(other.heroes_))
		{
			return false;
		}
		if (Licenses != other.Licenses)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HasTitleVersion)
		{
			num ^= TitleVersion.GetHashCode();
		}
		if (HasExportPlatform)
		{
			num ^= ExportPlatform.GetHashCode();
		}
		if (account_ != null)
		{
			num ^= Account.GetHashCode();
		}
		if (profile_ != null)
		{
			num ^= Profile.GetHashCode();
		}
		num ^= heroes_.GetHashCode();
		if (HasLicenses)
		{
			num ^= Licenses.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (HasTitleVersion)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(TitleVersion);
		}
		if (HasExportPlatform)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(ExportPlatform);
		}
		if (account_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(Account);
		}
		if (profile_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(Profile);
		}
		heroes_.WriteTo(ref output, _repeated_heroes_codec);
		if (HasLicenses)
		{
			output.WriteRawTag(48);
			output.WriteUInt32(Licenses);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HasTitleVersion)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(TitleVersion);
		}
		if (HasExportPlatform)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ExportPlatform);
		}
		if (account_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Account);
		}
		if (profile_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Profile);
		}
		num += heroes_.CalculateSize(_repeated_heroes_codec);
		if (HasLicenses)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Licenses);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MigrationData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasTitleVersion)
		{
			TitleVersion = other.TitleVersion;
		}
		if (other.HasExportPlatform)
		{
			ExportPlatform = other.ExportPlatform;
		}
		if (other.account_ != null)
		{
			if (account_ == null)
			{
				Account = new D3.Account.SavedDefinition();
			}
			Account.MergeFrom(other.Account);
		}
		if (other.profile_ != null)
		{
			if (profile_ == null)
			{
				Profile = new Profile();
			}
			Profile.MergeFrom(other.Profile);
		}
		heroes_.Add(other.heroes_);
		if (other.HasLicenses)
		{
			Licenses = other.Licenses;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				TitleVersion = input.ReadUInt32();
				break;
			case 16u:
				ExportPlatform = input.ReadUInt32();
				break;
			case 26u:
				if (account_ == null)
				{
					Account = new D3.Account.SavedDefinition();
				}
				input.ReadMessage(Account);
				break;
			case 34u:
				if (profile_ == null)
				{
					Profile = new Profile();
				}
				input.ReadMessage(Profile);
				break;
			case 42u:
				heroes_.AddEntriesFrom(ref input, _repeated_heroes_codec);
				break;
			case 48u:
				Licenses = input.ReadUInt32();
				break;
			}
		}
	}
}
