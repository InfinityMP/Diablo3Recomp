using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.OnlineService;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ChannelId : IMessage<ChannelId>, IMessage, IEquatable<ChannelId>, IDeepCloneable<ChannelId>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		[DebuggerDisplay("{ToString(),nq}")]
		public sealed class Host : IMessage<Host>, IMessage, IEquatable<Host>, IDeepCloneable<Host>, IBufferMessage
		{
			private static readonly MessageParser<Host> _parser = new MessageParser<Host>(() => new Host());

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int LabelFieldNumber = 1;

			private static readonly uint LabelDefaultValue = 0u;

			private uint label_;

			public const int EpochFieldNumber = 2;

			private static readonly uint EpochDefaultValue = 0u;

			private uint epoch_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Host> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => ChannelId.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint Label
			{
				get
				{
					if ((_hasBits0 & 1) != 0)
					{
						return label_;
					}
					return LabelDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					label_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasLabel => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint Epoch
			{
				get
				{
					if ((_hasBits0 & 2) != 0)
					{
						return epoch_;
					}
					return EpochDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					epoch_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEpoch => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Host()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Host(Host other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				label_ = other.label_;
				epoch_ = other.epoch_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Host Clone()
			{
				return new Host(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLabel()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEpoch()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as Host);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(Host other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Label != other.Label)
				{
					return false;
				}
				if (Epoch != other.Epoch)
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
				if (HasLabel)
				{
					num ^= Label.GetHashCode();
				}
				if (HasEpoch)
				{
					num ^= Epoch.GetHashCode();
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
				if (HasLabel)
				{
					output.WriteRawTag(8);
					output.WriteUInt32(Label);
				}
				if (HasEpoch)
				{
					output.WriteRawTag(16);
					output.WriteUInt32(Epoch);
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
				if (HasLabel)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(Label);
				}
				if (HasEpoch)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(Epoch);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(Host other)
			{
				if (other != null)
				{
					if (other.HasLabel)
					{
						Label = other.Label;
					}
					if (other.HasEpoch)
					{
						Epoch = other.Epoch;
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
						Label = input.ReadUInt32();
						break;
					case 16u:
						Epoch = input.ReadUInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<ChannelId> _parser = new MessageParser<ChannelId>(() => new ChannelId());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int TypeFieldNumber = 1;

	private static readonly uint TypeDefaultValue = 0u;

	private uint type_;

	public const int HostFieldNumber = 2;

	private Types.Host host_;

	public const int IdFieldNumber = 3;

	private static readonly uint IdDefaultValue = 0u;

	private uint id_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ChannelId> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => OnlineServiceReflection.Descriptor.MessageTypes[5];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Type
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return type_;
			}
			return TypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasType => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Host Host
	{
		get
		{
			return host_;
		}
		set
		{
			host_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Id
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return id_;
			}
			return IdDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasId => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelId()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelId(ChannelId other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		type_ = other.type_;
		host_ = ((other.host_ != null) ? other.host_.Clone() : null);
		id_ = other.id_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelId Clone()
	{
		return new ChannelId(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearType()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearId()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChannelId);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChannelId other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (!object.Equals(Host, other.Host))
		{
			return false;
		}
		if (Id != other.Id)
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
		if (HasType)
		{
			num ^= Type.GetHashCode();
		}
		if (host_ != null)
		{
			num ^= Host.GetHashCode();
		}
		if (HasId)
		{
			num ^= Id.GetHashCode();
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
		if (HasType)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(Type);
		}
		if (host_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Host);
		}
		if (HasId)
		{
			output.WriteRawTag(29);
			output.WriteFixed32(Id);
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
		if (HasType)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Type);
		}
		if (host_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Host);
		}
		if (HasId)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ChannelId other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasType)
		{
			Type = other.Type;
		}
		if (other.host_ != null)
		{
			if (host_ == null)
			{
				Host = new Types.Host();
			}
			Host.MergeFrom(other.Host);
		}
		if (other.HasId)
		{
			Id = other.Id;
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
				Type = input.ReadUInt32();
				break;
			case 18u:
				if (host_ == null)
				{
					Host = new Types.Host();
				}
				input.ReadMessage(Host);
				break;
			case 29u:
				Id = input.ReadFixed32();
				break;
			}
		}
	}
}
