using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Hireling;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class SavedData : IMessage<SavedData>, IMessage, IEquatable<SavedData>, IDeepCloneable<SavedData>, IBufferMessage
{
	private static readonly MessageParser<SavedData> _parser = new MessageParser<SavedData>(() => new SavedData());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int HirelingsFieldNumber = 1;

	private static readonly FieldCodec<Info> _repeated_hirelings_codec = FieldCodec.ForMessage(10u, Info.Parser);

	private readonly RepeatedField<Info> hirelings_ = new RepeatedField<Info>();

	public const int ActiveHirelingFieldNumber = 2;

	private static readonly uint ActiveHirelingDefaultValue = 0u;

	private uint activeHireling_;

	public const int AvailableHirelingsBitfieldFieldNumber = 3;

	private static readonly uint AvailableHirelingsBitfieldDefaultValue = 0u;

	private uint availableHirelingsBitfield_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SavedData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HirelingReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Info> Hirelings => hirelings_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ActiveHireling
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return activeHireling_;
			}
			return ActiveHirelingDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			activeHireling_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasActiveHireling => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AvailableHirelingsBitfield
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return availableHirelingsBitfield_;
			}
			return AvailableHirelingsBitfieldDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			availableHirelingsBitfield_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAvailableHirelingsBitfield => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedData(SavedData other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		hirelings_ = other.hirelings_.Clone();
		activeHireling_ = other.activeHireling_;
		availableHirelingsBitfield_ = other.availableHirelingsBitfield_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedData Clone()
	{
		return new SavedData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearActiveHireling()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAvailableHirelingsBitfield()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SavedData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SavedData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!hirelings_.Equals(other.hirelings_))
		{
			return false;
		}
		if (ActiveHireling != other.ActiveHireling)
		{
			return false;
		}
		if (AvailableHirelingsBitfield != other.AvailableHirelingsBitfield)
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
		num ^= hirelings_.GetHashCode();
		if (HasActiveHireling)
		{
			num ^= ActiveHireling.GetHashCode();
		}
		if (HasAvailableHirelingsBitfield)
		{
			num ^= AvailableHirelingsBitfield.GetHashCode();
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
		hirelings_.WriteTo(ref output, _repeated_hirelings_codec);
		if (HasActiveHireling)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(ActiveHireling);
		}
		if (HasAvailableHirelingsBitfield)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(AvailableHirelingsBitfield);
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
		num += hirelings_.CalculateSize(_repeated_hirelings_codec);
		if (HasActiveHireling)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ActiveHireling);
		}
		if (HasAvailableHirelingsBitfield)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AvailableHirelingsBitfield);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SavedData other)
	{
		if (other != null)
		{
			hirelings_.Add(other.hirelings_);
			if (other.HasActiveHireling)
			{
				ActiveHireling = other.ActiveHireling;
			}
			if (other.HasAvailableHirelingsBitfield)
			{
				AvailableHirelingsBitfield = other.AvailableHirelingsBitfield;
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
				hirelings_.AddEntriesFrom(ref input, _repeated_hirelings_codec);
				break;
			case 16u:
				ActiveHireling = input.ReadUInt32();
				break;
			case 24u:
				AvailableHirelingsBitfield = input.ReadUInt32();
				break;
			}
		}
	}
}
