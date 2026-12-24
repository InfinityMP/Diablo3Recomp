using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Profile;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ParagonPointAllocation : IMessage<ParagonPointAllocation>, IMessage, IEquatable<ParagonPointAllocation>, IDeepCloneable<ParagonPointAllocation>, IBufferMessage
{
	private static readonly MessageParser<ParagonPointAllocation> _parser = new MessageParser<ParagonPointAllocation>(() => new ParagonPointAllocation());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int SlotFieldNumber = 1;

	private static readonly uint SlotDefaultValue = 0u;

	private uint slot_;

	public const int PointsFieldNumber = 2;

	private static readonly uint PointsDefaultValue = 0u;

	private uint points_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ParagonPointAllocation> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[4];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Slot
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return slot_;
			}
			return SlotDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			slot_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSlot => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Points
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return points_;
			}
			return PointsDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			points_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPoints => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ParagonPointAllocation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ParagonPointAllocation(ParagonPointAllocation other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		slot_ = other.slot_;
		points_ = other.points_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ParagonPointAllocation Clone()
	{
		return new ParagonPointAllocation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSlot()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPoints()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ParagonPointAllocation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ParagonPointAllocation other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Slot != other.Slot)
		{
			return false;
		}
		if (Points != other.Points)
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
		if (HasSlot)
		{
			num ^= Slot.GetHashCode();
		}
		if (HasPoints)
		{
			num ^= Points.GetHashCode();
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
		if (HasSlot)
		{
			output.WriteRawTag(13);
			output.WriteFixed32(Slot);
		}
		if (HasPoints)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(Points);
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
		if (HasSlot)
		{
			num += 5;
		}
		if (HasPoints)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Points);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ParagonPointAllocation other)
	{
		if (other != null)
		{
			if (other.HasSlot)
			{
				Slot = other.Slot;
			}
			if (other.HasPoints)
			{
				Points = other.Points;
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
				Slot = input.ReadFixed32();
				break;
			case 16u:
				Points = input.ReadUInt32();
				break;
			}
		}
	}
}
