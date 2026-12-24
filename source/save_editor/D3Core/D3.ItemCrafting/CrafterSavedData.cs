using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.GameBalance;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.ItemCrafting;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class CrafterSavedData : IMessage<CrafterSavedData>, IMessage, IEquatable<CrafterSavedData>, IDeepCloneable<CrafterSavedData>, IBufferMessage
{
	private static readonly MessageParser<CrafterSavedData> _parser = new MessageParser<CrafterSavedData>(() => new CrafterSavedData());

	private UnknownFieldSet _unknownFields;

	public const int CrafterDataFieldNumber = 1;

	private static readonly FieldCodec<CrafterData> _repeated_crafterData_codec = FieldCodec.ForMessage(10u, D3.ItemCrafting.CrafterData.Parser);

	private readonly RepeatedField<CrafterData> crafterData_ = new RepeatedField<CrafterData>();

	public const int TransmogDataFieldNumber = 2;

	private BitPackedGbidArray transmogData_;

	public const int DeprecatedDevilsHandDataFieldNumber = 3;

	private CrafterDevilsHandData deprecatedDevilsHandData_;

	public const int ExtractedLegendariesDataFieldNumber = 4;

	private BitPackedGbidArray extractedLegendariesData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CrafterSavedData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ItemCraftingReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CrafterData> CrafterData => crafterData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BitPackedGbidArray TransmogData
	{
		get
		{
			return transmogData_;
		}
		set
		{
			transmogData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CrafterDevilsHandData DeprecatedDevilsHandData
	{
		get
		{
			return deprecatedDevilsHandData_;
		}
		set
		{
			deprecatedDevilsHandData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BitPackedGbidArray ExtractedLegendariesData
	{
		get
		{
			return extractedLegendariesData_;
		}
		set
		{
			extractedLegendariesData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CrafterSavedData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CrafterSavedData(CrafterSavedData other)
		: this()
	{
		crafterData_ = other.crafterData_.Clone();
		transmogData_ = ((other.transmogData_ != null) ? other.transmogData_.Clone() : null);
		deprecatedDevilsHandData_ = ((other.deprecatedDevilsHandData_ != null) ? other.deprecatedDevilsHandData_.Clone() : null);
		extractedLegendariesData_ = ((other.extractedLegendariesData_ != null) ? other.extractedLegendariesData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CrafterSavedData Clone()
	{
		return new CrafterSavedData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CrafterSavedData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CrafterSavedData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!crafterData_.Equals(other.crafterData_))
		{
			return false;
		}
		if (!object.Equals(TransmogData, other.TransmogData))
		{
			return false;
		}
		if (!object.Equals(DeprecatedDevilsHandData, other.DeprecatedDevilsHandData))
		{
			return false;
		}
		if (!object.Equals(ExtractedLegendariesData, other.ExtractedLegendariesData))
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
		num ^= crafterData_.GetHashCode();
		if (transmogData_ != null)
		{
			num ^= TransmogData.GetHashCode();
		}
		if (deprecatedDevilsHandData_ != null)
		{
			num ^= DeprecatedDevilsHandData.GetHashCode();
		}
		if (extractedLegendariesData_ != null)
		{
			num ^= ExtractedLegendariesData.GetHashCode();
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
		crafterData_.WriteTo(ref output, _repeated_crafterData_codec);
		if (transmogData_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(TransmogData);
		}
		if (deprecatedDevilsHandData_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(DeprecatedDevilsHandData);
		}
		if (extractedLegendariesData_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(ExtractedLegendariesData);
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
		num += crafterData_.CalculateSize(_repeated_crafterData_codec);
		if (transmogData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TransmogData);
		}
		if (deprecatedDevilsHandData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DeprecatedDevilsHandData);
		}
		if (extractedLegendariesData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ExtractedLegendariesData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CrafterSavedData other)
	{
		if (other == null)
		{
			return;
		}
		crafterData_.Add(other.crafterData_);
		if (other.transmogData_ != null)
		{
			if (transmogData_ == null)
			{
				TransmogData = new BitPackedGbidArray();
			}
			TransmogData.MergeFrom(other.TransmogData);
		}
		if (other.deprecatedDevilsHandData_ != null)
		{
			if (deprecatedDevilsHandData_ == null)
			{
				DeprecatedDevilsHandData = new CrafterDevilsHandData();
			}
			DeprecatedDevilsHandData.MergeFrom(other.DeprecatedDevilsHandData);
		}
		if (other.extractedLegendariesData_ != null)
		{
			if (extractedLegendariesData_ == null)
			{
				ExtractedLegendariesData = new BitPackedGbidArray();
			}
			ExtractedLegendariesData.MergeFrom(other.ExtractedLegendariesData);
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
				crafterData_.AddEntriesFrom(ref input, _repeated_crafterData_codec);
				break;
			case 18u:
				if (transmogData_ == null)
				{
					TransmogData = new BitPackedGbidArray();
				}
				input.ReadMessage(TransmogData);
				break;
			case 26u:
				if (deprecatedDevilsHandData_ == null)
				{
					DeprecatedDevilsHandData = new CrafterDevilsHandData();
				}
				input.ReadMessage(DeprecatedDevilsHandData);
				break;
			case 34u:
				if (extractedLegendariesData_ == null)
				{
					ExtractedLegendariesData = new BitPackedGbidArray();
				}
				input.ReadMessage(ExtractedLegendariesData);
				break;
			}
		}
	}
}
