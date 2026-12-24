using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.OnlineService;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ContentHandle : IMessage<ContentHandle>, IMessage, IEquatable<ContentHandle>, IDeepCloneable<ContentHandle>, IBufferMessage
{
	private static readonly MessageParser<ContentHandle> _parser = new MessageParser<ContentHandle>(() => new ContentHandle());

	private UnknownFieldSet _unknownFields;

	public const int HashFieldNumber = 1;

	private static readonly string HashDefaultValue = "";

	private string hash_;

	public const int UsageFieldNumber = 2;

	private static readonly string UsageDefaultValue = "";

	private string usage_;

	public const int RegionFieldNumber = 3;

	private static readonly string RegionDefaultValue = "";

	private string region_;

	public const int ProtoUrlFieldNumber = 4;

	private static readonly string ProtoUrlDefaultValue = "";

	private string protoUrl_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ContentHandle> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => OnlineServiceReflection.Descriptor.MessageTypes[11];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Hash
	{
		get
		{
			return hash_ ?? HashDefaultValue;
		}
		set
		{
			hash_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHash => hash_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Usage
	{
		get
		{
			return usage_ ?? UsageDefaultValue;
		}
		set
		{
			usage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUsage => usage_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Region
	{
		get
		{
			return region_ ?? RegionDefaultValue;
		}
		set
		{
			region_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRegion => region_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ProtoUrl
	{
		get
		{
			return protoUrl_ ?? ProtoUrlDefaultValue;
		}
		set
		{
			protoUrl_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasProtoUrl => protoUrl_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ContentHandle()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ContentHandle(ContentHandle other)
		: this()
	{
		hash_ = other.hash_;
		usage_ = other.usage_;
		region_ = other.region_;
		protoUrl_ = other.protoUrl_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ContentHandle Clone()
	{
		return new ContentHandle(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHash()
	{
		hash_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUsage()
	{
		usage_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRegion()
	{
		region_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearProtoUrl()
	{
		protoUrl_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ContentHandle);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ContentHandle other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Hash != other.Hash)
		{
			return false;
		}
		if (Usage != other.Usage)
		{
			return false;
		}
		if (Region != other.Region)
		{
			return false;
		}
		if (ProtoUrl != other.ProtoUrl)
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
		if (HasHash)
		{
			num ^= Hash.GetHashCode();
		}
		if (HasUsage)
		{
			num ^= Usage.GetHashCode();
		}
		if (HasRegion)
		{
			num ^= Region.GetHashCode();
		}
		if (HasProtoUrl)
		{
			num ^= ProtoUrl.GetHashCode();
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
		if (HasHash)
		{
			output.WriteRawTag(10);
			output.WriteString(Hash);
		}
		if (HasUsage)
		{
			output.WriteRawTag(18);
			output.WriteString(Usage);
		}
		if (HasRegion)
		{
			output.WriteRawTag(26);
			output.WriteString(Region);
		}
		if (HasProtoUrl)
		{
			output.WriteRawTag(34);
			output.WriteString(ProtoUrl);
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
		if (HasHash)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Hash);
		}
		if (HasUsage)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Usage);
		}
		if (HasRegion)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Region);
		}
		if (HasProtoUrl)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ProtoUrl);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ContentHandle other)
	{
		if (other != null)
		{
			if (other.HasHash)
			{
				Hash = other.Hash;
			}
			if (other.HasUsage)
			{
				Usage = other.Usage;
			}
			if (other.HasRegion)
			{
				Region = other.Region;
			}
			if (other.HasProtoUrl)
			{
				ProtoUrl = other.ProtoUrl;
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
			case 10u:
				Hash = input.ReadString();
				break;
			case 18u:
				Usage = input.ReadString();
				break;
			case 26u:
				Region = input.ReadString();
				break;
			case 34u:
				ProtoUrl = input.ReadString();
				break;
			}
		}
	}
}
