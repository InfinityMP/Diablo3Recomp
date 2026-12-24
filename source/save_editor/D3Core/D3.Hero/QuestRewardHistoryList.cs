using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class QuestRewardHistoryList : IMessage<QuestRewardHistoryList>, IMessage, IEquatable<QuestRewardHistoryList>, IDeepCloneable<QuestRewardHistoryList>, IBufferMessage
{
	private static readonly MessageParser<QuestRewardHistoryList> _parser = new MessageParser<QuestRewardHistoryList>(() => new QuestRewardHistoryList());

	private UnknownFieldSet _unknownFields;

	public const int QuestRewardHistoryFieldNumber = 1;

	private static readonly FieldCodec<QuestRewardHistoryEntry> _repeated_questRewardHistory_codec = FieldCodec.ForMessage(10u, QuestRewardHistoryEntry.Parser);

	private readonly RepeatedField<QuestRewardHistoryEntry> questRewardHistory_ = new RepeatedField<QuestRewardHistoryEntry>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<QuestRewardHistoryList> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroCommonReflection.Descriptor.MessageTypes[14];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<QuestRewardHistoryEntry> QuestRewardHistory => questRewardHistory_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestRewardHistoryList()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestRewardHistoryList(QuestRewardHistoryList other)
		: this()
	{
		questRewardHistory_ = other.questRewardHistory_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestRewardHistoryList Clone()
	{
		return new QuestRewardHistoryList(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as QuestRewardHistoryList);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(QuestRewardHistoryList other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!questRewardHistory_.Equals(other.questRewardHistory_))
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
		num ^= questRewardHistory_.GetHashCode();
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
		questRewardHistory_.WriteTo(ref output, _repeated_questRewardHistory_codec);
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
		num += questRewardHistory_.CalculateSize(_repeated_questRewardHistory_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(QuestRewardHistoryList other)
	{
		if (other != null)
		{
			questRewardHistory_.Add(other.questRewardHistory_);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				questRewardHistory_.AddEntriesFrom(ref input, _repeated_questRewardHistory_codec);
			}
		}
	}
}
