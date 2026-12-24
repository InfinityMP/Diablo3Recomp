using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Console;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class BalanceUpdateConfig : IMessage<BalanceUpdateConfig>, IMessage, IEquatable<BalanceUpdateConfig>, IDeepCloneable<BalanceUpdateConfig>, IBufferMessage
{
	private static readonly MessageParser<BalanceUpdateConfig> _parser = new MessageParser<BalanceUpdateConfig>(() => new BalanceUpdateConfig());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int TitleVersionFieldNumber = 1;

	private static readonly int TitleVersionDefaultValue = 0;

	private int titleVersion_;

	public const int VersionFieldNumber = 2;

	private static readonly int VersionDefaultValue = 0;

	private int version_;

	public const int TocFieldNumber = 3;

	private static readonly string TocDefaultValue = "";

	private string toc_;

	public const int LocaleFieldNumber = 4;

	private static readonly string LocaleDefaultValue = "";

	private string locale_;

	public const int LocaleTocFieldNumber = 5;

	private static readonly string LocaleTocDefaultValue = "";

	private string localeToc_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BalanceUpdateConfig> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ConsoleReflection.Descriptor.MessageTypes[3];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TitleVersion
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
	public int Version
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return version_;
			}
			return VersionDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			version_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVersion => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Toc
	{
		get
		{
			return toc_ ?? TocDefaultValue;
		}
		set
		{
			toc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasToc => toc_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Locale
	{
		get
		{
			return locale_ ?? LocaleDefaultValue;
		}
		set
		{
			locale_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLocale => locale_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string LocaleToc
	{
		get
		{
			return localeToc_ ?? LocaleTocDefaultValue;
		}
		set
		{
			localeToc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLocaleToc => localeToc_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BalanceUpdateConfig()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BalanceUpdateConfig(BalanceUpdateConfig other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		titleVersion_ = other.titleVersion_;
		version_ = other.version_;
		toc_ = other.toc_;
		locale_ = other.locale_;
		localeToc_ = other.localeToc_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BalanceUpdateConfig Clone()
	{
		return new BalanceUpdateConfig(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTitleVersion()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVersion()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearToc()
	{
		toc_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLocale()
	{
		locale_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLocaleToc()
	{
		localeToc_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BalanceUpdateConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BalanceUpdateConfig other)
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
		if (Version != other.Version)
		{
			return false;
		}
		if (Toc != other.Toc)
		{
			return false;
		}
		if (Locale != other.Locale)
		{
			return false;
		}
		if (LocaleToc != other.LocaleToc)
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
		if (HasVersion)
		{
			num ^= Version.GetHashCode();
		}
		if (HasToc)
		{
			num ^= Toc.GetHashCode();
		}
		if (HasLocale)
		{
			num ^= Locale.GetHashCode();
		}
		if (HasLocaleToc)
		{
			num ^= LocaleToc.GetHashCode();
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
			output.WriteSInt32(TitleVersion);
		}
		if (HasVersion)
		{
			output.WriteRawTag(16);
			output.WriteSInt32(Version);
		}
		if (HasToc)
		{
			output.WriteRawTag(26);
			output.WriteString(Toc);
		}
		if (HasLocale)
		{
			output.WriteRawTag(34);
			output.WriteString(Locale);
		}
		if (HasLocaleToc)
		{
			output.WriteRawTag(42);
			output.WriteString(LocaleToc);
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
			num += 1 + CodedOutputStream.ComputeSInt32Size(TitleVersion);
		}
		if (HasVersion)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(Version);
		}
		if (HasToc)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Toc);
		}
		if (HasLocale)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Locale);
		}
		if (HasLocaleToc)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LocaleToc);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BalanceUpdateConfig other)
	{
		if (other != null)
		{
			if (other.HasTitleVersion)
			{
				TitleVersion = other.TitleVersion;
			}
			if (other.HasVersion)
			{
				Version = other.Version;
			}
			if (other.HasToc)
			{
				Toc = other.Toc;
			}
			if (other.HasLocale)
			{
				Locale = other.Locale;
			}
			if (other.HasLocaleToc)
			{
				LocaleToc = other.LocaleToc;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
				TitleVersion = input.ReadSInt32();
				break;
			case 16u:
				Version = input.ReadSInt32();
				break;
			case 26u:
				Toc = input.ReadString();
				break;
			case 34u:
				Locale = input.ReadString();
				break;
			case 42u:
				LocaleToc = input.ReadString();
				break;
			}
		}
	}
}
