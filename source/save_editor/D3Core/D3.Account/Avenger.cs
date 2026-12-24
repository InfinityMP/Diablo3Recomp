using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Text;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Account;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Avenger : IMessage<Avenger>, IMessage, IEquatable<Avenger>, IDeepCloneable<Avenger>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum State
		{
			[OriginalName("ALIVE")]
			Alive,
			[OriginalName("KILLED_PLAYER")]
			KilledPlayer,
			[OriginalName("KILLED")]
			Killed
		}
	}

	private static readonly MessageParser<Avenger> _parser = new MessageParser<Avenger>(() => new Avenger());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int DeprecatedPlayerKillsFieldNumber = 1;

	private static readonly uint DeprecatedPlayerKillsDefaultValue = 1u;

	private uint deprecatedPlayerKills_;

	public const int AvengerNameFieldNumber = 2;

	private static readonly string AvengerNameDefaultValue = Encoding.UTF8.GetString(Convert.FromBase64String("QXZlbmdlcg=="), 0, 7);

	private string avengerName_;

	public const int DeprecatedMonsterSnoFieldNumber = 3;

	private static readonly int DeprecatedMonsterSnoDefaultValue = -1;

	private int deprecatedMonsterSno_;

	public const int DeprecatedResolvedFieldNumber = 4;

	private static readonly bool DeprecatedResolvedDefaultValue = false;

	private bool deprecatedResolved_;

	public const int DeprecatedResultFieldNumber = 5;

	private static readonly Types.State DeprecatedResultDefaultValue = Types.State.Alive;

	private Types.State deprecatedResult_;

	public const int SentFromFieldNumber = 6;

	private static readonly ulong SentFromDefaultValue = 0uL;

	private ulong sentFrom_;

	public const int AffixBucketFieldNumber = 7;

	private static readonly int AffixBucketDefaultValue = 0;

	private int affixBucket_;

	public const int VictimsFieldNumber = 8;

	private static readonly FieldCodec<AvengerVictim> _repeated_victims_codec = FieldCodec.ForMessage(66u, AvengerVictim.Parser);

	private readonly RepeatedField<AvengerVictim> victims_ = new RepeatedField<AvengerVictim>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Avenger> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes[8];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DeprecatedPlayerKills
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return deprecatedPlayerKills_;
			}
			return DeprecatedPlayerKillsDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			deprecatedPlayerKills_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedPlayerKills => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AvengerName
	{
		get
		{
			return avengerName_ ?? AvengerNameDefaultValue;
		}
		set
		{
			avengerName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAvengerName => avengerName_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DeprecatedMonsterSno
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return deprecatedMonsterSno_;
			}
			return DeprecatedMonsterSnoDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			deprecatedMonsterSno_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedMonsterSno => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DeprecatedResolved
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return deprecatedResolved_;
			}
			return DeprecatedResolvedDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			deprecatedResolved_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedResolved => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.State DeprecatedResult
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return deprecatedResult_;
			}
			return DeprecatedResultDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			deprecatedResult_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedResult => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong SentFrom
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return sentFrom_;
			}
			return SentFromDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			sentFrom_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSentFrom => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AffixBucket
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return affixBucket_;
			}
			return AffixBucketDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			affixBucket_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAffixBucket => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AvengerVictim> Victims => victims_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Avenger()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Avenger(Avenger other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		deprecatedPlayerKills_ = other.deprecatedPlayerKills_;
		avengerName_ = other.avengerName_;
		deprecatedMonsterSno_ = other.deprecatedMonsterSno_;
		deprecatedResolved_ = other.deprecatedResolved_;
		deprecatedResult_ = other.deprecatedResult_;
		sentFrom_ = other.sentFrom_;
		affixBucket_ = other.affixBucket_;
		victims_ = other.victims_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Avenger Clone()
	{
		return new Avenger(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedPlayerKills()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAvengerName()
	{
		avengerName_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedMonsterSno()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedResolved()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedResult()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSentFrom()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAffixBucket()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Avenger);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Avenger other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DeprecatedPlayerKills != other.DeprecatedPlayerKills)
		{
			return false;
		}
		if (AvengerName != other.AvengerName)
		{
			return false;
		}
		if (DeprecatedMonsterSno != other.DeprecatedMonsterSno)
		{
			return false;
		}
		if (DeprecatedResolved != other.DeprecatedResolved)
		{
			return false;
		}
		if (DeprecatedResult != other.DeprecatedResult)
		{
			return false;
		}
		if (SentFrom != other.SentFrom)
		{
			return false;
		}
		if (AffixBucket != other.AffixBucket)
		{
			return false;
		}
		if (!victims_.Equals(other.victims_))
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
		if (HasDeprecatedPlayerKills)
		{
			num ^= DeprecatedPlayerKills.GetHashCode();
		}
		if (HasAvengerName)
		{
			num ^= AvengerName.GetHashCode();
		}
		if (HasDeprecatedMonsterSno)
		{
			num ^= DeprecatedMonsterSno.GetHashCode();
		}
		if (HasDeprecatedResolved)
		{
			num ^= DeprecatedResolved.GetHashCode();
		}
		if (HasDeprecatedResult)
		{
			num ^= DeprecatedResult.GetHashCode();
		}
		if (HasSentFrom)
		{
			num ^= SentFrom.GetHashCode();
		}
		if (HasAffixBucket)
		{
			num ^= AffixBucket.GetHashCode();
		}
		num ^= victims_.GetHashCode();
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
		if (HasDeprecatedPlayerKills)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(DeprecatedPlayerKills);
		}
		if (HasAvengerName)
		{
			output.WriteRawTag(18);
			output.WriteString(AvengerName);
		}
		if (HasDeprecatedMonsterSno)
		{
			output.WriteRawTag(24);
			output.WriteSInt32(DeprecatedMonsterSno);
		}
		if (HasDeprecatedResolved)
		{
			output.WriteRawTag(32);
			output.WriteBool(DeprecatedResolved);
		}
		if (HasDeprecatedResult)
		{
			output.WriteRawTag(40);
			output.WriteEnum((int)DeprecatedResult);
		}
		if (HasSentFrom)
		{
			output.WriteRawTag(48);
			output.WriteUInt64(SentFrom);
		}
		if (HasAffixBucket)
		{
			output.WriteRawTag(56);
			output.WriteInt32(AffixBucket);
		}
		victims_.WriteTo(ref output, _repeated_victims_codec);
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
		if (HasDeprecatedPlayerKills)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DeprecatedPlayerKills);
		}
		if (HasAvengerName)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AvengerName);
		}
		if (HasDeprecatedMonsterSno)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(DeprecatedMonsterSno);
		}
		if (HasDeprecatedResolved)
		{
			num += 2;
		}
		if (HasDeprecatedResult)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DeprecatedResult);
		}
		if (HasSentFrom)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(SentFrom);
		}
		if (HasAffixBucket)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AffixBucket);
		}
		num += victims_.CalculateSize(_repeated_victims_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Avenger other)
	{
		if (other != null)
		{
			if (other.HasDeprecatedPlayerKills)
			{
				DeprecatedPlayerKills = other.DeprecatedPlayerKills;
			}
			if (other.HasAvengerName)
			{
				AvengerName = other.AvengerName;
			}
			if (other.HasDeprecatedMonsterSno)
			{
				DeprecatedMonsterSno = other.DeprecatedMonsterSno;
			}
			if (other.HasDeprecatedResolved)
			{
				DeprecatedResolved = other.DeprecatedResolved;
			}
			if (other.HasDeprecatedResult)
			{
				DeprecatedResult = other.DeprecatedResult;
			}
			if (other.HasSentFrom)
			{
				SentFrom = other.SentFrom;
			}
			if (other.HasAffixBucket)
			{
				AffixBucket = other.AffixBucket;
			}
			victims_.Add(other.victims_);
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
				DeprecatedPlayerKills = input.ReadUInt32();
				break;
			case 18u:
				AvengerName = input.ReadString();
				break;
			case 24u:
				DeprecatedMonsterSno = input.ReadSInt32();
				break;
			case 32u:
				DeprecatedResolved = input.ReadBool();
				break;
			case 40u:
				DeprecatedResult = (Types.State)input.ReadEnum();
				break;
			case 48u:
				SentFrom = input.ReadUInt64();
				break;
			case 56u:
				AffixBucket = input.ReadInt32();
				break;
			case 66u:
				victims_.AddEntriesFrom(ref input, _repeated_victims_codec);
				break;
			}
		}
	}
}
