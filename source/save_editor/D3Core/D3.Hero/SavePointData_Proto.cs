using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class SavePointData_Proto : IMessage<SavePointData_Proto>, IMessage, IEquatable<SavePointData_Proto>, IDeepCloneable<SavePointData_Proto>, IBufferMessage
{
	private static readonly MessageParser<SavePointData_Proto> _parser = new MessageParser<SavePointData_Proto>(() => new SavePointData_Proto());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int SnoWorldFieldNumber = 1;

	private static readonly int SnoWorldDefaultValue = -1;

	private int snoWorld_;

	public const int SavepointNumberFieldNumber = 2;

	private static readonly int SavepointNumberDefaultValue = -1;

	private int savepointNumber_;

	public const int CreatesPortalFieldNumber = 3;

	private static readonly uint CreatesPortalDefaultValue = 0u;

	private uint createsPortal_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SavePointData_Proto> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroCommonReflection.Descriptor.MessageTypes[7];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SnoWorld
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return snoWorld_;
			}
			return SnoWorldDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			snoWorld_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSnoWorld => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SavepointNumber
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return savepointNumber_;
			}
			return SavepointNumberDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			savepointNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSavepointNumber => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CreatesPortal
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return createsPortal_;
			}
			return CreatesPortalDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			createsPortal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCreatesPortal => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavePointData_Proto()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavePointData_Proto(SavePointData_Proto other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		snoWorld_ = other.snoWorld_;
		savepointNumber_ = other.savepointNumber_;
		createsPortal_ = other.createsPortal_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavePointData_Proto Clone()
	{
		return new SavePointData_Proto(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSnoWorld()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSavepointNumber()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCreatesPortal()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SavePointData_Proto);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SavePointData_Proto other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SnoWorld != other.SnoWorld)
		{
			return false;
		}
		if (SavepointNumber != other.SavepointNumber)
		{
			return false;
		}
		if (CreatesPortal != other.CreatesPortal)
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
		if (HasSnoWorld)
		{
			num ^= SnoWorld.GetHashCode();
		}
		if (HasSavepointNumber)
		{
			num ^= SavepointNumber.GetHashCode();
		}
		if (HasCreatesPortal)
		{
			num ^= CreatesPortal.GetHashCode();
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
		if (HasSnoWorld)
		{
			output.WriteRawTag(13);
			output.WriteSFixed32(SnoWorld);
		}
		if (HasSavepointNumber)
		{
			output.WriteRawTag(16);
			output.WriteSInt32(SavepointNumber);
		}
		if (HasCreatesPortal)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(CreatesPortal);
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
		if (HasSnoWorld)
		{
			num += 5;
		}
		if (HasSavepointNumber)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(SavepointNumber);
		}
		if (HasCreatesPortal)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CreatesPortal);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SavePointData_Proto other)
	{
		if (other != null)
		{
			if (other.HasSnoWorld)
			{
				SnoWorld = other.SnoWorld;
			}
			if (other.HasSavepointNumber)
			{
				SavepointNumber = other.SavepointNumber;
			}
			if (other.HasCreatesPortal)
			{
				CreatesPortal = other.CreatesPortal;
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
				SnoWorld = input.ReadSFixed32();
				break;
			case 16u:
				SavepointNumber = input.ReadSInt32();
				break;
			case 24u:
				CreatesPortal = input.ReadUInt32();
				break;
			}
		}
	}
}
