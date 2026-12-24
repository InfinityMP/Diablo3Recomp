using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Profile;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class KillerInfo : IMessage<KillerInfo>, IMessage, IEquatable<KillerInfo>, IDeepCloneable<KillerInfo>, IBufferMessage
{
	private static readonly MessageParser<KillerInfo> _parser = new MessageParser<KillerInfo>(() => new KillerInfo());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int SnoKillerFieldNumber = 1;

	private static readonly int SnoKillerDefaultValue = -1;

	private int snoKiller_;

	public const int RarityFieldNumber = 2;

	private static readonly uint RarityDefaultValue = 0u;

	private uint rarity_;

	public const int RareNameGbidsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_rareNameGbids_codec = FieldCodec.ForInt32(24u);

	private readonly RepeatedField<int> rareNameGbids_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KillerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[7];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SnoKiller
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return snoKiller_;
			}
			return SnoKillerDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			snoKiller_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSnoKiller => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Rarity
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return rarity_;
			}
			return RarityDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRarity => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RareNameGbids => rareNameGbids_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KillerInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KillerInfo(KillerInfo other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		snoKiller_ = other.snoKiller_;
		rarity_ = other.rarity_;
		rareNameGbids_ = other.rareNameGbids_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KillerInfo Clone()
	{
		return new KillerInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSnoKiller()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRarity()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KillerInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KillerInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SnoKiller != other.SnoKiller)
		{
			return false;
		}
		if (Rarity != other.Rarity)
		{
			return false;
		}
		if (!rareNameGbids_.Equals(other.rareNameGbids_))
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
		if (HasSnoKiller)
		{
			num ^= SnoKiller.GetHashCode();
		}
		if (HasRarity)
		{
			num ^= Rarity.GetHashCode();
		}
		num ^= rareNameGbids_.GetHashCode();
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
		if (HasSnoKiller)
		{
			output.WriteRawTag(8);
			output.WriteInt32(SnoKiller);
		}
		if (HasRarity)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(Rarity);
		}
		rareNameGbids_.WriteTo(ref output, _repeated_rareNameGbids_codec);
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
		if (HasSnoKiller)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SnoKiller);
		}
		if (HasRarity)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Rarity);
		}
		num += rareNameGbids_.CalculateSize(_repeated_rareNameGbids_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KillerInfo other)
	{
		if (other != null)
		{
			if (other.HasSnoKiller)
			{
				SnoKiller = other.SnoKiller;
			}
			if (other.HasRarity)
			{
				Rarity = other.Rarity;
			}
			rareNameGbids_.Add(other.rareNameGbids_);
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
				SnoKiller = input.ReadInt32();
				break;
			case 16u:
				Rarity = input.ReadUInt32();
				break;
			case 24u:
			case 26u:
				rareNameGbids_.AddEntriesFrom(ref input, _repeated_rareNameGbids_codec);
				break;
			}
		}
	}
}
