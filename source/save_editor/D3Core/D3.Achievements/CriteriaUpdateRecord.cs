using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Achievements;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class CriteriaUpdateRecord : IMessage<CriteriaUpdateRecord>, IMessage, IEquatable<CriteriaUpdateRecord>, IDeepCloneable<CriteriaUpdateRecord>, IBufferMessage
{
	private static readonly MessageParser<CriteriaUpdateRecord> _parser = new MessageParser<CriteriaUpdateRecord>(() => new CriteriaUpdateRecord());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int CriteriaId32AndFlags8FieldNumber = 1;

	private static readonly uint CriteriaId32AndFlags8DefaultValue = 0u;

	private uint criteriaId32AndFlags8_;

	public const int StartTime32FieldNumber = 2;

	private static readonly uint StartTime32DefaultValue = 0u;

	private uint startTime32_;

	public const int Quantity32FieldNumber = 3;

	private static readonly uint Quantity32DefaultValue = 0u;

	private uint quantity32_;

	public const int AchievementSetFieldNumber = 4;

	private static readonly uint AchievementSetDefaultValue = 0u;

	private uint achievementSet_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CriteriaUpdateRecord> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AchievementsReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CriteriaId32AndFlags8
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return criteriaId32AndFlags8_;
			}
			return CriteriaId32AndFlags8DefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			criteriaId32AndFlags8_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCriteriaId32AndFlags8 => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint StartTime32
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return startTime32_;
			}
			return StartTime32DefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			startTime32_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStartTime32 => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Quantity32
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return quantity32_;
			}
			return Quantity32DefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			quantity32_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasQuantity32 => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AchievementSet
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return achievementSet_;
			}
			return AchievementSetDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			achievementSet_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAchievementSet => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CriteriaUpdateRecord()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CriteriaUpdateRecord(CriteriaUpdateRecord other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		criteriaId32AndFlags8_ = other.criteriaId32AndFlags8_;
		startTime32_ = other.startTime32_;
		quantity32_ = other.quantity32_;
		achievementSet_ = other.achievementSet_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CriteriaUpdateRecord Clone()
	{
		return new CriteriaUpdateRecord(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCriteriaId32AndFlags8()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStartTime32()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearQuantity32()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAchievementSet()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CriteriaUpdateRecord);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CriteriaUpdateRecord other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CriteriaId32AndFlags8 != other.CriteriaId32AndFlags8)
		{
			return false;
		}
		if (StartTime32 != other.StartTime32)
		{
			return false;
		}
		if (Quantity32 != other.Quantity32)
		{
			return false;
		}
		if (AchievementSet != other.AchievementSet)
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
		if (HasCriteriaId32AndFlags8)
		{
			num ^= CriteriaId32AndFlags8.GetHashCode();
		}
		if (HasStartTime32)
		{
			num ^= StartTime32.GetHashCode();
		}
		if (HasQuantity32)
		{
			num ^= Quantity32.GetHashCode();
		}
		if (HasAchievementSet)
		{
			num ^= AchievementSet.GetHashCode();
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
		if (HasCriteriaId32AndFlags8)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(CriteriaId32AndFlags8);
		}
		if (HasStartTime32)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(StartTime32);
		}
		if (HasQuantity32)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(Quantity32);
		}
		if (HasAchievementSet)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(AchievementSet);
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
		if (HasCriteriaId32AndFlags8)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CriteriaId32AndFlags8);
		}
		if (HasStartTime32)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(StartTime32);
		}
		if (HasQuantity32)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Quantity32);
		}
		if (HasAchievementSet)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AchievementSet);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CriteriaUpdateRecord other)
	{
		if (other != null)
		{
			if (other.HasCriteriaId32AndFlags8)
			{
				CriteriaId32AndFlags8 = other.CriteriaId32AndFlags8;
			}
			if (other.HasStartTime32)
			{
				StartTime32 = other.StartTime32;
			}
			if (other.HasQuantity32)
			{
				Quantity32 = other.Quantity32;
			}
			if (other.HasAchievementSet)
			{
				AchievementSet = other.AchievementSet;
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
				CriteriaId32AndFlags8 = input.ReadUInt32();
				break;
			case 16u:
				StartTime32 = input.ReadUInt32();
				break;
			case 24u:
				Quantity32 = input.ReadUInt32();
				break;
			case 32u:
				AchievementSet = input.ReadUInt32();
				break;
			}
		}
	}
}
