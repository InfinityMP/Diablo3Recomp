using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Items;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class CurrencyData : IMessage<CurrencyData>, IMessage, IEquatable<CurrencyData>, IDeepCloneable<CurrencyData>, IBufferMessage
{
	private static readonly MessageParser<CurrencyData> _parser = new MessageParser<CurrencyData>(() => new CurrencyData());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int GbidDeprecatedFieldNumber = 1;

	private static readonly int GbidDeprecatedDefaultValue = 0;

	private int gbidDeprecated_;

	public const int CountFieldNumber = 2;

	private static readonly long CountDefaultValue = 0L;

	private long count_;

	public const int IdFieldNumber = 3;

	private static readonly uint IdDefaultValue = 0u;

	private uint id_;

	public const int DataPersistFlagsFieldNumber = 4;

	private static readonly uint DataPersistFlagsDefaultValue = 0u;

	private uint dataPersistFlags_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CurrencyData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ItemsReflection.Descriptor.MessageTypes[11];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GbidDeprecated
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return gbidDeprecated_;
			}
			return GbidDeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			gbidDeprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGbidDeprecated => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Count
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return count_;
			}
			return CountDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			count_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCount => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Id
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return id_;
			}
			return IdDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasId => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DataPersistFlags
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return dataPersistFlags_;
			}
			return DataPersistFlagsDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			dataPersistFlags_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDataPersistFlags => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CurrencyData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CurrencyData(CurrencyData other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		gbidDeprecated_ = other.gbidDeprecated_;
		count_ = other.count_;
		id_ = other.id_;
		dataPersistFlags_ = other.dataPersistFlags_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CurrencyData Clone()
	{
		return new CurrencyData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGbidDeprecated()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCount()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearId()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDataPersistFlags()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CurrencyData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CurrencyData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GbidDeprecated != other.GbidDeprecated)
		{
			return false;
		}
		if (Count != other.Count)
		{
			return false;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (DataPersistFlags != other.DataPersistFlags)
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
		if (HasGbidDeprecated)
		{
			num ^= GbidDeprecated.GetHashCode();
		}
		if (HasCount)
		{
			num ^= Count.GetHashCode();
		}
		if (HasId)
		{
			num ^= Id.GetHashCode();
		}
		if (HasDataPersistFlags)
		{
			num ^= DataPersistFlags.GetHashCode();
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
		if (HasGbidDeprecated)
		{
			output.WriteRawTag(13);
			output.WriteSFixed32(GbidDeprecated);
		}
		if (HasCount)
		{
			output.WriteRawTag(16);
			output.WriteInt64(Count);
		}
		if (HasId)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(Id);
		}
		if (HasDataPersistFlags)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(DataPersistFlags);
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
		if (HasGbidDeprecated)
		{
			num += 5;
		}
		if (HasCount)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Count);
		}
		if (HasId)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Id);
		}
		if (HasDataPersistFlags)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DataPersistFlags);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CurrencyData other)
	{
		if (other != null)
		{
			if (other.HasGbidDeprecated)
			{
				GbidDeprecated = other.GbidDeprecated;
			}
			if (other.HasCount)
			{
				Count = other.Count;
			}
			if (other.HasId)
			{
				Id = other.Id;
			}
			if (other.HasDataPersistFlags)
			{
				DataPersistFlags = other.DataPersistFlags;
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
			case 13u:
				GbidDeprecated = input.ReadSFixed32();
				break;
			case 16u:
				Count = input.ReadInt64();
				break;
			case 24u:
				Id = input.ReadUInt32();
				break;
			case 32u:
				DataPersistFlags = input.ReadUInt32();
				break;
			}
		}
	}
}
