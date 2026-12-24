using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.OnlineService;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Items;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class EmbeddedGenerator : IMessage<EmbeddedGenerator>, IMessage, IEquatable<EmbeddedGenerator>, IDeepCloneable<EmbeddedGenerator>, IBufferMessage
{
	private static readonly MessageParser<EmbeddedGenerator> _parser = new MessageParser<EmbeddedGenerator>(() => new EmbeddedGenerator());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private ItemId id_;

	public const int GeneratorFieldNumber = 2;

	private Generator generator_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EmbeddedGenerator> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ItemsReflection.Descriptor.MessageTypes[4];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemId Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Generator Generator
	{
		get
		{
			return generator_;
		}
		set
		{
			generator_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EmbeddedGenerator()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EmbeddedGenerator(EmbeddedGenerator other)
		: this()
	{
		id_ = ((other.id_ != null) ? other.id_.Clone() : null);
		generator_ = ((other.generator_ != null) ? other.generator_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EmbeddedGenerator Clone()
	{
		return new EmbeddedGenerator(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EmbeddedGenerator);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EmbeddedGenerator other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Id, other.Id))
		{
			return false;
		}
		if (!object.Equals(Generator, other.Generator))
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
		if (id_ != null)
		{
			num ^= Id.GetHashCode();
		}
		if (generator_ != null)
		{
			num ^= Generator.GetHashCode();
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
		if (id_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Id);
		}
		if (generator_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Generator);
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
		if (id_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Id);
		}
		if (generator_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Generator);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EmbeddedGenerator other)
	{
		if (other == null)
		{
			return;
		}
		if (other.id_ != null)
		{
			if (id_ == null)
			{
				Id = new ItemId();
			}
			Id.MergeFrom(other.Id);
		}
		if (other.generator_ != null)
		{
			if (generator_ == null)
			{
				Generator = new Generator();
			}
			Generator.MergeFrom(other.Generator);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				if (id_ == null)
				{
					Id = new ItemId();
				}
				input.ReadMessage(Id);
				break;
			case 18u:
				if (generator_ == null)
				{
					Generator = new Generator();
				}
				input.ReadMessage(Generator);
				break;
			}
		}
	}
}
