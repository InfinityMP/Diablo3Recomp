using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.ChallengeRifts;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ChallengeData : IMessage<ChallengeData>, IMessage, IEquatable<ChallengeData>, IDeepCloneable<ChallengeData>, IBufferMessage
{
	private static readonly MessageParser<ChallengeData> _parser = new MessageParser<ChallengeData>(() => new ChallengeData());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ChallengeNumberFieldNumber = 1;

	private static readonly uint ChallengeNumberDefaultValue = 0u;

	private uint challengeNumber_;

	public const int ChallengeStartUnixTimeFieldNumber = 2;

	private static readonly long ChallengeStartUnixTimeDefaultValue = 0L;

	private long challengeStartUnixTime_;

	public const int ChallengeLastBroadcastUnixTimeFieldNumber = 3;

	private static readonly long ChallengeLastBroadcastUnixTimeDefaultValue = 0L;

	private long challengeLastBroadcastUnixTime_;

	public const int ChallengeEndUnixTimeConsoleFieldNumber = 4;

	private static readonly long ChallengeEndUnixTimeConsoleDefaultValue = 0L;

	private long challengeEndUnixTimeConsole_;

	public const int ChallengeHashFieldNumber = 5;

	private static readonly ulong ChallengeHashDefaultValue = 0uL;

	private ulong challengeHash_;

	public const int ChallengeNephalemOrbMultiplierFieldNumber = 6;

	private static readonly float ChallengeNephalemOrbMultiplierDefaultValue = 1f;

	private float challengeNephalemOrbMultiplier_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ChallengeData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ChallengeRiftsReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ChallengeNumber
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return challengeNumber_;
			}
			return ChallengeNumberDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			challengeNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasChallengeNumber => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ChallengeStartUnixTime
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return challengeStartUnixTime_;
			}
			return ChallengeStartUnixTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			challengeStartUnixTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasChallengeStartUnixTime => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ChallengeLastBroadcastUnixTime
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return challengeLastBroadcastUnixTime_;
			}
			return ChallengeLastBroadcastUnixTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			challengeLastBroadcastUnixTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasChallengeLastBroadcastUnixTime => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ChallengeEndUnixTimeConsole
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return challengeEndUnixTimeConsole_;
			}
			return ChallengeEndUnixTimeConsoleDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			challengeEndUnixTimeConsole_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasChallengeEndUnixTimeConsole => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong ChallengeHash
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return challengeHash_;
			}
			return ChallengeHashDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			challengeHash_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasChallengeHash => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ChallengeNephalemOrbMultiplier
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return challengeNephalemOrbMultiplier_;
			}
			return ChallengeNephalemOrbMultiplierDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			challengeNephalemOrbMultiplier_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasChallengeNephalemOrbMultiplier => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChallengeData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChallengeData(ChallengeData other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		challengeNumber_ = other.challengeNumber_;
		challengeStartUnixTime_ = other.challengeStartUnixTime_;
		challengeLastBroadcastUnixTime_ = other.challengeLastBroadcastUnixTime_;
		challengeEndUnixTimeConsole_ = other.challengeEndUnixTimeConsole_;
		challengeHash_ = other.challengeHash_;
		challengeNephalemOrbMultiplier_ = other.challengeNephalemOrbMultiplier_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChallengeData Clone()
	{
		return new ChallengeData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearChallengeNumber()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearChallengeStartUnixTime()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearChallengeLastBroadcastUnixTime()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearChallengeEndUnixTimeConsole()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearChallengeHash()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearChallengeNephalemOrbMultiplier()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChallengeData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChallengeData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChallengeNumber != other.ChallengeNumber)
		{
			return false;
		}
		if (ChallengeStartUnixTime != other.ChallengeStartUnixTime)
		{
			return false;
		}
		if (ChallengeLastBroadcastUnixTime != other.ChallengeLastBroadcastUnixTime)
		{
			return false;
		}
		if (ChallengeEndUnixTimeConsole != other.ChallengeEndUnixTimeConsole)
		{
			return false;
		}
		if (ChallengeHash != other.ChallengeHash)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ChallengeNephalemOrbMultiplier, other.ChallengeNephalemOrbMultiplier))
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
		if (HasChallengeNumber)
		{
			num ^= ChallengeNumber.GetHashCode();
		}
		if (HasChallengeStartUnixTime)
		{
			num ^= ChallengeStartUnixTime.GetHashCode();
		}
		if (HasChallengeLastBroadcastUnixTime)
		{
			num ^= ChallengeLastBroadcastUnixTime.GetHashCode();
		}
		if (HasChallengeEndUnixTimeConsole)
		{
			num ^= ChallengeEndUnixTimeConsole.GetHashCode();
		}
		if (HasChallengeHash)
		{
			num ^= ChallengeHash.GetHashCode();
		}
		if (HasChallengeNephalemOrbMultiplier)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ChallengeNephalemOrbMultiplier);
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
		if (HasChallengeNumber)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(ChallengeNumber);
		}
		if (HasChallengeStartUnixTime)
		{
			output.WriteRawTag(16);
			output.WriteInt64(ChallengeStartUnixTime);
		}
		if (HasChallengeLastBroadcastUnixTime)
		{
			output.WriteRawTag(24);
			output.WriteInt64(ChallengeLastBroadcastUnixTime);
		}
		if (HasChallengeEndUnixTimeConsole)
		{
			output.WriteRawTag(32);
			output.WriteInt64(ChallengeEndUnixTimeConsole);
		}
		if (HasChallengeHash)
		{
			output.WriteRawTag(40);
			output.WriteUInt64(ChallengeHash);
		}
		if (HasChallengeNephalemOrbMultiplier)
		{
			output.WriteRawTag(53);
			output.WriteFloat(ChallengeNephalemOrbMultiplier);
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
		if (HasChallengeNumber)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ChallengeNumber);
		}
		if (HasChallengeStartUnixTime)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ChallengeStartUnixTime);
		}
		if (HasChallengeLastBroadcastUnixTime)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ChallengeLastBroadcastUnixTime);
		}
		if (HasChallengeEndUnixTimeConsole)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ChallengeEndUnixTimeConsole);
		}
		if (HasChallengeHash)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ChallengeHash);
		}
		if (HasChallengeNephalemOrbMultiplier)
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
	public void MergeFrom(ChallengeData other)
	{
		if (other != null)
		{
			if (other.HasChallengeNumber)
			{
				ChallengeNumber = other.ChallengeNumber;
			}
			if (other.HasChallengeStartUnixTime)
			{
				ChallengeStartUnixTime = other.ChallengeStartUnixTime;
			}
			if (other.HasChallengeLastBroadcastUnixTime)
			{
				ChallengeLastBroadcastUnixTime = other.ChallengeLastBroadcastUnixTime;
			}
			if (other.HasChallengeEndUnixTimeConsole)
			{
				ChallengeEndUnixTimeConsole = other.ChallengeEndUnixTimeConsole;
			}
			if (other.HasChallengeHash)
			{
				ChallengeHash = other.ChallengeHash;
			}
			if (other.HasChallengeNephalemOrbMultiplier)
			{
				ChallengeNephalemOrbMultiplier = other.ChallengeNephalemOrbMultiplier;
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
				ChallengeNumber = input.ReadUInt32();
				break;
			case 16u:
				ChallengeStartUnixTime = input.ReadInt64();
				break;
			case 24u:
				ChallengeLastBroadcastUnixTime = input.ReadInt64();
				break;
			case 32u:
				ChallengeEndUnixTimeConsole = input.ReadInt64();
				break;
			case 40u:
				ChallengeHash = input.ReadUInt64();
				break;
			case 53u:
				ChallengeNephalemOrbMultiplier = input.ReadFloat();
				break;
			}
		}
	}
}
