using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ConsoleRandomVendorSeedList : IMessage<ConsoleRandomVendorSeedList>, IMessage, IEquatable<ConsoleRandomVendorSeedList>, IDeepCloneable<ConsoleRandomVendorSeedList>, IBufferMessage
{
	private static readonly MessageParser<ConsoleRandomVendorSeedList> _parser = new MessageParser<ConsoleRandomVendorSeedList>(() => new ConsoleRandomVendorSeedList());

	private UnknownFieldSet _unknownFields;

	public const int ConsoleRandomVendorSeedFieldNumber = 1;

	private static readonly FieldCodec<ConsoleRandomVendorSeed> _repeated_consoleRandomVendorSeed_codec = FieldCodec.ForMessage(10u, D3.Hero.ConsoleRandomVendorSeed.Parser);

	private readonly RepeatedField<ConsoleRandomVendorSeed> consoleRandomVendorSeed_ = new RepeatedField<ConsoleRandomVendorSeed>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ConsoleRandomVendorSeedList> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroReflection.Descriptor.MessageTypes[7];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConsoleRandomVendorSeed> ConsoleRandomVendorSeed => consoleRandomVendorSeed_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleRandomVendorSeedList()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleRandomVendorSeedList(ConsoleRandomVendorSeedList other)
		: this()
	{
		consoleRandomVendorSeed_ = other.consoleRandomVendorSeed_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleRandomVendorSeedList Clone()
	{
		return new ConsoleRandomVendorSeedList(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConsoleRandomVendorSeedList);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConsoleRandomVendorSeedList other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!consoleRandomVendorSeed_.Equals(other.consoleRandomVendorSeed_))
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
		num ^= consoleRandomVendorSeed_.GetHashCode();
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
		consoleRandomVendorSeed_.WriteTo(ref output, _repeated_consoleRandomVendorSeed_codec);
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
		num += consoleRandomVendorSeed_.CalculateSize(_repeated_consoleRandomVendorSeed_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConsoleRandomVendorSeedList other)
	{
		if (other != null)
		{
			consoleRandomVendorSeed_.Add(other.consoleRandomVendorSeed_);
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
				consoleRandomVendorSeed_.AddEntriesFrom(ref input, _repeated_consoleRandomVendorSeed_codec);
			}
		}
	}
}
