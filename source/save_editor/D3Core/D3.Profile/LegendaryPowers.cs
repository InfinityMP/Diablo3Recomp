using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Profile;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class LegendaryPowers : IMessage<LegendaryPowers>, IMessage, IEquatable<LegendaryPowers>, IDeepCloneable<LegendaryPowers>, IBufferMessage
{
	private static readonly MessageParser<LegendaryPowers> _parser = new MessageParser<LegendaryPowers>(() => new LegendaryPowers());

	private UnknownFieldSet _unknownFields;

	public const int GbidLegendaryPowersFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_gbidLegendaryPowers_codec = FieldCodec.ForSFixed32(13u);

	private readonly RepeatedField<int> gbidLegendaryPowers_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LegendaryPowers> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[6];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> GbidLegendaryPowers => gbidLegendaryPowers_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LegendaryPowers()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LegendaryPowers(LegendaryPowers other)
		: this()
	{
		gbidLegendaryPowers_ = other.gbidLegendaryPowers_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LegendaryPowers Clone()
	{
		return new LegendaryPowers(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LegendaryPowers);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LegendaryPowers other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!gbidLegendaryPowers_.Equals(other.gbidLegendaryPowers_))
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
		num ^= gbidLegendaryPowers_.GetHashCode();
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
		gbidLegendaryPowers_.WriteTo(ref output, _repeated_gbidLegendaryPowers_codec);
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
		num += gbidLegendaryPowers_.CalculateSize(_repeated_gbidLegendaryPowers_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LegendaryPowers other)
	{
		if (other != null)
		{
			gbidLegendaryPowers_.Add(other.gbidLegendaryPowers_);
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
			if (num != 10 && num != 13)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				gbidLegendaryPowers_.AddEntriesFrom(ref input, _repeated_gbidLegendaryPowers_codec);
			}
		}
	}
}
