using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Achievements;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class PartitionSnapshot : IMessage<PartitionSnapshot>, IMessage, IEquatable<PartitionSnapshot>, IDeepCloneable<PartitionSnapshot>, IBufferMessage
{
	private static readonly MessageParser<PartitionSnapshot> _parser = new MessageParser<PartitionSnapshot>(() => new PartitionSnapshot());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int PartitionFieldNumber = 1;

	private static readonly uint PartitionDefaultValue = 0u;

	private uint partition_;

	public const int AchievementsFieldNumber = 2;

	private Snapshot achievements_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PartitionSnapshot> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AchievementsReflection.Descriptor.MessageTypes[3];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Partition
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return partition_;
			}
			return PartitionDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			partition_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPartition => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Snapshot Achievements
	{
		get
		{
			return achievements_;
		}
		set
		{
			achievements_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PartitionSnapshot()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PartitionSnapshot(PartitionSnapshot other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		partition_ = other.partition_;
		achievements_ = ((other.achievements_ != null) ? other.achievements_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PartitionSnapshot Clone()
	{
		return new PartitionSnapshot(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPartition()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PartitionSnapshot);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PartitionSnapshot other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Partition != other.Partition)
		{
			return false;
		}
		if (!object.Equals(Achievements, other.Achievements))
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
		if (HasPartition)
		{
			num ^= Partition.GetHashCode();
		}
		if (achievements_ != null)
		{
			num ^= Achievements.GetHashCode();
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
		if (HasPartition)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(Partition);
		}
		if (achievements_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Achievements);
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
		if (HasPartition)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Partition);
		}
		if (achievements_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Achievements);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PartitionSnapshot other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasPartition)
		{
			Partition = other.Partition;
		}
		if (other.achievements_ != null)
		{
			if (achievements_ == null)
			{
				Achievements = new Snapshot();
			}
			Achievements.MergeFrom(other.Achievements);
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
				Partition = input.ReadUInt32();
				break;
			case 18u:
				if (achievements_ == null)
				{
					Achievements = new Snapshot();
				}
				input.ReadMessage(Achievements);
				break;
			}
		}
	}
}
