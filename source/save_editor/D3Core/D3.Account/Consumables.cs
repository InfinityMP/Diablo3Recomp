using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Account;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Consumables : IMessage<Consumables>, IMessage, IEquatable<Consumables>, IDeepCloneable<Consumables>, IBufferMessage
{
	private static readonly MessageParser<Consumables> _parser = new MessageParser<Consumables>(() => new Consumables());

	private UnknownFieldSet _unknownFields;

	public const int ConsumedLicensesFieldNumber = 1;

	private static readonly FieldCodec<Consumable> _repeated_consumedLicenses_codec = FieldCodec.ForMessage(10u, Consumable.Parser);

	private readonly RepeatedField<Consumable> consumedLicenses_ = new RepeatedField<Consumable>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Consumables> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes[16];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Consumable> ConsumedLicenses => consumedLicenses_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Consumables()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Consumables(Consumables other)
		: this()
	{
		consumedLicenses_ = other.consumedLicenses_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Consumables Clone()
	{
		return new Consumables(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Consumables);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Consumables other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!consumedLicenses_.Equals(other.consumedLicenses_))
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
		num ^= consumedLicenses_.GetHashCode();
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
		consumedLicenses_.WriteTo(ref output, _repeated_consumedLicenses_codec);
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
		num += consumedLicenses_.CalculateSize(_repeated_consumedLicenses_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Consumables other)
	{
		if (other != null)
		{
			consumedLicenses_.Add(other.consumedLicenses_);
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
				consumedLicenses_.AddEntriesFrom(ref input, _repeated_consumedLicenses_codec);
			}
		}
	}
}
