using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class SavedConversations : IMessage<SavedConversations>, IMessage, IEquatable<SavedConversations>, IDeepCloneable<SavedConversations>, IBufferMessage
{
	private static readonly MessageParser<SavedConversations> _parser = new MessageParser<SavedConversations>(() => new SavedConversations());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int PlayedConversationsBitfieldFieldNumber = 1;

	private static readonly ByteString PlayedConversationsBitfieldDefaultValue = ByteString.Empty;

	private ByteString playedConversationsBitfield_;

	public const int SnoSavedConversationsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_snoSavedConversations_codec = FieldCodec.ForSFixed32(21u);

	private readonly RepeatedField<int> snoSavedConversations_ = new RepeatedField<int>();

	public const int SnoSavedConversationsBitfieldFieldNumber = 3;

	private static readonly ByteString SnoSavedConversationsBitfieldDefaultValue = ByteString.Empty;

	private ByteString snoSavedConversationsBitfield_;

	public const int BitfieldLeadingNullBytesFieldNumber = 4;

	private static readonly int BitfieldLeadingNullBytesDefaultValue = 0;

	private int bitfieldLeadingNullBytes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SavedConversations> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroCommonReflection.Descriptor.MessageTypes[6];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString PlayedConversationsBitfield
	{
		get
		{
			return playedConversationsBitfield_ ?? PlayedConversationsBitfieldDefaultValue;
		}
		set
		{
			playedConversationsBitfield_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPlayedConversationsBitfield => playedConversationsBitfield_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SnoSavedConversations => snoSavedConversations_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString SnoSavedConversationsBitfield
	{
		get
		{
			return snoSavedConversationsBitfield_ ?? SnoSavedConversationsBitfieldDefaultValue;
		}
		set
		{
			snoSavedConversationsBitfield_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSnoSavedConversationsBitfield => snoSavedConversationsBitfield_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BitfieldLeadingNullBytes
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return bitfieldLeadingNullBytes_;
			}
			return BitfieldLeadingNullBytesDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			bitfieldLeadingNullBytes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBitfieldLeadingNullBytes => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedConversations()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedConversations(SavedConversations other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		playedConversationsBitfield_ = other.playedConversationsBitfield_;
		snoSavedConversations_ = other.snoSavedConversations_.Clone();
		snoSavedConversationsBitfield_ = other.snoSavedConversationsBitfield_;
		bitfieldLeadingNullBytes_ = other.bitfieldLeadingNullBytes_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedConversations Clone()
	{
		return new SavedConversations(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPlayedConversationsBitfield()
	{
		playedConversationsBitfield_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSnoSavedConversationsBitfield()
	{
		snoSavedConversationsBitfield_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBitfieldLeadingNullBytes()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SavedConversations);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SavedConversations other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayedConversationsBitfield != other.PlayedConversationsBitfield)
		{
			return false;
		}
		if (!snoSavedConversations_.Equals(other.snoSavedConversations_))
		{
			return false;
		}
		if (SnoSavedConversationsBitfield != other.SnoSavedConversationsBitfield)
		{
			return false;
		}
		if (BitfieldLeadingNullBytes != other.BitfieldLeadingNullBytes)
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
		if (HasPlayedConversationsBitfield)
		{
			num ^= PlayedConversationsBitfield.GetHashCode();
		}
		num ^= snoSavedConversations_.GetHashCode();
		if (HasSnoSavedConversationsBitfield)
		{
			num ^= SnoSavedConversationsBitfield.GetHashCode();
		}
		if (HasBitfieldLeadingNullBytes)
		{
			num ^= BitfieldLeadingNullBytes.GetHashCode();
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
		if (HasPlayedConversationsBitfield)
		{
			output.WriteRawTag(10);
			output.WriteBytes(PlayedConversationsBitfield);
		}
		snoSavedConversations_.WriteTo(ref output, _repeated_snoSavedConversations_codec);
		if (HasSnoSavedConversationsBitfield)
		{
			output.WriteRawTag(26);
			output.WriteBytes(SnoSavedConversationsBitfield);
		}
		if (HasBitfieldLeadingNullBytes)
		{
			output.WriteRawTag(32);
			output.WriteInt32(BitfieldLeadingNullBytes);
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
		if (HasPlayedConversationsBitfield)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(PlayedConversationsBitfield);
		}
		num += snoSavedConversations_.CalculateSize(_repeated_snoSavedConversations_codec);
		if (HasSnoSavedConversationsBitfield)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(SnoSavedConversationsBitfield);
		}
		if (HasBitfieldLeadingNullBytes)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BitfieldLeadingNullBytes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SavedConversations other)
	{
		if (other != null)
		{
			if (other.HasPlayedConversationsBitfield)
			{
				PlayedConversationsBitfield = other.PlayedConversationsBitfield;
			}
			snoSavedConversations_.Add(other.snoSavedConversations_);
			if (other.HasSnoSavedConversationsBitfield)
			{
				SnoSavedConversationsBitfield = other.SnoSavedConversationsBitfield;
			}
			if (other.HasBitfieldLeadingNullBytes)
			{
				BitfieldLeadingNullBytes = other.BitfieldLeadingNullBytes;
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
				PlayedConversationsBitfield = input.ReadBytes();
				break;
			case 18u:
			case 21u:
				snoSavedConversations_.AddEntriesFrom(ref input, _repeated_snoSavedConversations_codec);
				break;
			case 26u:
				SnoSavedConversationsBitfield = input.ReadBytes();
				break;
			case 32u:
				BitfieldLeadingNullBytes = input.ReadInt32();
				break;
			}
		}
	}
}
