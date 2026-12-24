using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.OnlineService;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class GameAccountHandle : IMessage<GameAccountHandle>, IMessage, IEquatable<GameAccountHandle>, IDeepCloneable<GameAccountHandle>, IBufferMessage
{
	private static readonly MessageParser<GameAccountHandle> _parser = new MessageParser<GameAccountHandle>(() => new GameAccountHandle());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int IdFieldNumber = 1;

	private static readonly uint IdDefaultValue = 0u;

	private uint id_;

	public const int ProgramFieldNumber = 2;

	private static readonly uint ProgramDefaultValue = 0u;

	private uint program_;

	public const int RegionFieldNumber = 3;

	private static readonly uint RegionDefaultValue = 0u;

	private uint region_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GameAccountHandle> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => OnlineServiceReflection.Descriptor.MessageTypes[3];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Id
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return id_;
			}
			return IdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasId => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Program
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return program_;
			}
			return ProgramDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			program_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasProgram => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Region
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return region_;
			}
			return RegionDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			region_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRegion => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameAccountHandle()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameAccountHandle(GameAccountHandle other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		id_ = other.id_;
		program_ = other.program_;
		region_ = other.region_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameAccountHandle Clone()
	{
		return new GameAccountHandle(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearProgram()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRegion()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GameAccountHandle);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GameAccountHandle other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (Program != other.Program)
		{
			return false;
		}
		if (Region != other.Region)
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
		if (HasId)
		{
			num ^= Id.GetHashCode();
		}
		if (HasProgram)
		{
			num ^= Program.GetHashCode();
		}
		if (HasRegion)
		{
			num ^= Region.GetHashCode();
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
		if (HasId)
		{
			output.WriteRawTag(13);
			output.WriteFixed32(Id);
		}
		if (HasProgram)
		{
			output.WriteRawTag(21);
			output.WriteFixed32(Program);
		}
		if (HasRegion)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(Region);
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
		if (HasId)
		{
			num += 5;
		}
		if (HasProgram)
		{
			num += 5;
		}
		if (HasRegion)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Region);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GameAccountHandle other)
	{
		if (other != null)
		{
			if (other.HasId)
			{
				Id = other.Id;
			}
			if (other.HasProgram)
			{
				Program = other.Program;
			}
			if (other.HasRegion)
			{
				Region = other.Region;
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
			case 13u:
				Id = input.ReadFixed32();
				break;
			case 21u:
				Program = input.ReadFixed32();
				break;
			case 24u:
				Region = input.ReadUInt32();
				break;
			}
		}
	}
}
