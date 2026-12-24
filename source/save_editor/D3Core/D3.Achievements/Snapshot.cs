using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Achievements;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Snapshot : IMessage<Snapshot>, IMessage, IEquatable<Snapshot>, IDeepCloneable<Snapshot>, IBufferMessage
{
	private static readonly MessageParser<Snapshot> _parser = new MessageParser<Snapshot>(() => new Snapshot());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int AchievementSnapshotFieldNumber = 1;

	private static readonly FieldCodec<AchievementUpdateRecord> _repeated_achievementSnapshot_codec = FieldCodec.ForMessage(10u, AchievementUpdateRecord.Parser);

	private readonly RepeatedField<AchievementUpdateRecord> achievementSnapshot_ = new RepeatedField<AchievementUpdateRecord>();

	public const int CriteriaSnapshotFieldNumber = 2;

	private static readonly FieldCodec<CriteriaUpdateRecord> _repeated_criteriaSnapshot_codec = FieldCodec.ForMessage(18u, CriteriaUpdateRecord.Parser);

	private readonly RepeatedField<CriteriaUpdateRecord> criteriaSnapshot_ = new RepeatedField<CriteriaUpdateRecord>();

	public const int HeaderFieldNumber = 3;

	private static readonly ulong HeaderDefaultValue = 0uL;

	private ulong header_;

	public const int ContentHandleFieldNumber = 4;

	private static readonly string ContentHandleDefaultValue = "";

	private string contentHandle_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Snapshot> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AchievementsReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AchievementUpdateRecord> AchievementSnapshot => achievementSnapshot_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CriteriaUpdateRecord> CriteriaSnapshot => criteriaSnapshot_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong Header
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return header_;
			}
			return HeaderDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			header_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHeader => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ContentHandle
	{
		get
		{
			return contentHandle_ ?? ContentHandleDefaultValue;
		}
		set
		{
			contentHandle_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasContentHandle => contentHandle_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Snapshot()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Snapshot(Snapshot other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		achievementSnapshot_ = other.achievementSnapshot_.Clone();
		criteriaSnapshot_ = other.criteriaSnapshot_.Clone();
		header_ = other.header_;
		contentHandle_ = other.contentHandle_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Snapshot Clone()
	{
		return new Snapshot(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHeader()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearContentHandle()
	{
		contentHandle_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Snapshot);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Snapshot other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!achievementSnapshot_.Equals(other.achievementSnapshot_))
		{
			return false;
		}
		if (!criteriaSnapshot_.Equals(other.criteriaSnapshot_))
		{
			return false;
		}
		if (Header != other.Header)
		{
			return false;
		}
		if (ContentHandle != other.ContentHandle)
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
		num ^= achievementSnapshot_.GetHashCode();
		num ^= criteriaSnapshot_.GetHashCode();
		if (HasHeader)
		{
			num ^= Header.GetHashCode();
		}
		if (HasContentHandle)
		{
			num ^= ContentHandle.GetHashCode();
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
		achievementSnapshot_.WriteTo(ref output, _repeated_achievementSnapshot_codec);
		criteriaSnapshot_.WriteTo(ref output, _repeated_criteriaSnapshot_codec);
		if (HasHeader)
		{
			output.WriteRawTag(24);
			output.WriteUInt64(Header);
		}
		if (HasContentHandle)
		{
			output.WriteRawTag(34);
			output.WriteString(ContentHandle);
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
		num += achievementSnapshot_.CalculateSize(_repeated_achievementSnapshot_codec);
		num += criteriaSnapshot_.CalculateSize(_repeated_criteriaSnapshot_codec);
		if (HasHeader)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Header);
		}
		if (HasContentHandle)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ContentHandle);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Snapshot other)
	{
		if (other != null)
		{
			achievementSnapshot_.Add(other.achievementSnapshot_);
			criteriaSnapshot_.Add(other.criteriaSnapshot_);
			if (other.HasHeader)
			{
				Header = other.Header;
			}
			if (other.HasContentHandle)
			{
				ContentHandle = other.ContentHandle;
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
				achievementSnapshot_.AddEntriesFrom(ref input, _repeated_achievementSnapshot_codec);
				break;
			case 18u:
				criteriaSnapshot_.AddEntriesFrom(ref input, _repeated_criteriaSnapshot_codec);
				break;
			case 24u:
				Header = input.ReadUInt64();
				break;
			case 34u:
				ContentHandle = input.ReadString();
				break;
			}
		}
	}
}
