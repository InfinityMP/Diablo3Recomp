using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Account;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class BannerConfiguration : IMessage<BannerConfiguration>, IMessage, IEquatable<BannerConfiguration>, IDeepCloneable<BannerConfiguration>, IBufferMessage
{
	private static readonly MessageParser<BannerConfiguration> _parser = new MessageParser<BannerConfiguration>(() => new BannerConfiguration());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int BannerShapeFieldNumber = 1;

	private static readonly uint BannerShapeDefaultValue = 0u;

	private uint bannerShape_;

	public const int SigilMainFieldNumber = 2;

	private static readonly uint SigilMainDefaultValue = 0u;

	private uint sigilMain_;

	public const int SigilAccentFieldNumber = 3;

	private static readonly uint SigilAccentDefaultValue = 0u;

	private uint sigilAccent_;

	public const int PatternColorFieldNumber = 4;

	private static readonly uint PatternColorDefaultValue = 0u;

	private uint patternColor_;

	public const int BackgroundColorFieldNumber = 5;

	private static readonly uint BackgroundColorDefaultValue = 0u;

	private uint backgroundColor_;

	public const int SigilColorFieldNumber = 6;

	private static readonly uint SigilColorDefaultValue = 0u;

	private uint sigilColor_;

	public const int SigilPlacementFieldNumber = 7;

	private static readonly uint SigilPlacementDefaultValue = 0u;

	private uint sigilPlacement_;

	public const int PatternFieldNumber = 8;

	private static readonly uint PatternDefaultValue = 0u;

	private uint pattern_;

	public const int UseSigilVariantFieldNumber = 9;

	private static readonly bool UseSigilVariantDefaultValue = false;

	private bool useSigilVariant_;

	public const int EpicBannerFieldNumber = 10;

	private static readonly uint EpicBannerDefaultValue = 0u;

	private uint epicBanner_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BannerConfiguration> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BannerShape
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return bannerShape_;
			}
			return BannerShapeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			bannerShape_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBannerShape => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SigilMain
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return sigilMain_;
			}
			return SigilMainDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			sigilMain_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSigilMain => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SigilAccent
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return sigilAccent_;
			}
			return SigilAccentDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			sigilAccent_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSigilAccent => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PatternColor
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return patternColor_;
			}
			return PatternColorDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			patternColor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPatternColor => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BackgroundColor
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return backgroundColor_;
			}
			return BackgroundColorDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			backgroundColor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBackgroundColor => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SigilColor
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return sigilColor_;
			}
			return SigilColorDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			sigilColor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSigilColor => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SigilPlacement
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return sigilPlacement_;
			}
			return SigilPlacementDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			sigilPlacement_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSigilPlacement => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Pattern
	{
		get
		{
			if ((_hasBits0 & 0x80) != 0)
			{
				return pattern_;
			}
			return PatternDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			pattern_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPattern => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseSigilVariant
	{
		get
		{
			if ((_hasBits0 & 0x100) != 0)
			{
				return useSigilVariant_;
			}
			return UseSigilVariantDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			useSigilVariant_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUseSigilVariant => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EpicBanner
	{
		get
		{
			if ((_hasBits0 & 0x200) != 0)
			{
				return epicBanner_;
			}
			return EpicBannerDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			epicBanner_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEpicBanner => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BannerConfiguration()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BannerConfiguration(BannerConfiguration other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		bannerShape_ = other.bannerShape_;
		sigilMain_ = other.sigilMain_;
		sigilAccent_ = other.sigilAccent_;
		patternColor_ = other.patternColor_;
		backgroundColor_ = other.backgroundColor_;
		sigilColor_ = other.sigilColor_;
		sigilPlacement_ = other.sigilPlacement_;
		pattern_ = other.pattern_;
		useSigilVariant_ = other.useSigilVariant_;
		epicBanner_ = other.epicBanner_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BannerConfiguration Clone()
	{
		return new BannerConfiguration(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBannerShape()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSigilMain()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSigilAccent()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPatternColor()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBackgroundColor()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSigilColor()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSigilPlacement()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPattern()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUseSigilVariant()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEpicBanner()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BannerConfiguration);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BannerConfiguration other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BannerShape != other.BannerShape)
		{
			return false;
		}
		if (SigilMain != other.SigilMain)
		{
			return false;
		}
		if (SigilAccent != other.SigilAccent)
		{
			return false;
		}
		if (PatternColor != other.PatternColor)
		{
			return false;
		}
		if (BackgroundColor != other.BackgroundColor)
		{
			return false;
		}
		if (SigilColor != other.SigilColor)
		{
			return false;
		}
		if (SigilPlacement != other.SigilPlacement)
		{
			return false;
		}
		if (Pattern != other.Pattern)
		{
			return false;
		}
		if (UseSigilVariant != other.UseSigilVariant)
		{
			return false;
		}
		if (EpicBanner != other.EpicBanner)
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
		if (HasBannerShape)
		{
			num ^= BannerShape.GetHashCode();
		}
		if (HasSigilMain)
		{
			num ^= SigilMain.GetHashCode();
		}
		if (HasSigilAccent)
		{
			num ^= SigilAccent.GetHashCode();
		}
		if (HasPatternColor)
		{
			num ^= PatternColor.GetHashCode();
		}
		if (HasBackgroundColor)
		{
			num ^= BackgroundColor.GetHashCode();
		}
		if (HasSigilColor)
		{
			num ^= SigilColor.GetHashCode();
		}
		if (HasSigilPlacement)
		{
			num ^= SigilPlacement.GetHashCode();
		}
		if (HasPattern)
		{
			num ^= Pattern.GetHashCode();
		}
		if (HasUseSigilVariant)
		{
			num ^= UseSigilVariant.GetHashCode();
		}
		if (HasEpicBanner)
		{
			num ^= EpicBanner.GetHashCode();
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
		if (HasBannerShape)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(BannerShape);
		}
		if (HasSigilMain)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(SigilMain);
		}
		if (HasSigilAccent)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(SigilAccent);
		}
		if (HasPatternColor)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(PatternColor);
		}
		if (HasBackgroundColor)
		{
			output.WriteRawTag(40);
			output.WriteUInt32(BackgroundColor);
		}
		if (HasSigilColor)
		{
			output.WriteRawTag(48);
			output.WriteUInt32(SigilColor);
		}
		if (HasSigilPlacement)
		{
			output.WriteRawTag(56);
			output.WriteUInt32(SigilPlacement);
		}
		if (HasPattern)
		{
			output.WriteRawTag(64);
			output.WriteUInt32(Pattern);
		}
		if (HasUseSigilVariant)
		{
			output.WriteRawTag(72);
			output.WriteBool(UseSigilVariant);
		}
		if (HasEpicBanner)
		{
			output.WriteRawTag(80);
			output.WriteUInt32(EpicBanner);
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
		if (HasBannerShape)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BannerShape);
		}
		if (HasSigilMain)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(SigilMain);
		}
		if (HasSigilAccent)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(SigilAccent);
		}
		if (HasPatternColor)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PatternColor);
		}
		if (HasBackgroundColor)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BackgroundColor);
		}
		if (HasSigilColor)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(SigilColor);
		}
		if (HasSigilPlacement)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(SigilPlacement);
		}
		if (HasPattern)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Pattern);
		}
		if (HasUseSigilVariant)
		{
			num += 2;
		}
		if (HasEpicBanner)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EpicBanner);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BannerConfiguration other)
	{
		if (other != null)
		{
			if (other.HasBannerShape)
			{
				BannerShape = other.BannerShape;
			}
			if (other.HasSigilMain)
			{
				SigilMain = other.SigilMain;
			}
			if (other.HasSigilAccent)
			{
				SigilAccent = other.SigilAccent;
			}
			if (other.HasPatternColor)
			{
				PatternColor = other.PatternColor;
			}
			if (other.HasBackgroundColor)
			{
				BackgroundColor = other.BackgroundColor;
			}
			if (other.HasSigilColor)
			{
				SigilColor = other.SigilColor;
			}
			if (other.HasSigilPlacement)
			{
				SigilPlacement = other.SigilPlacement;
			}
			if (other.HasPattern)
			{
				Pattern = other.Pattern;
			}
			if (other.HasUseSigilVariant)
			{
				UseSigilVariant = other.UseSigilVariant;
			}
			if (other.HasEpicBanner)
			{
				EpicBanner = other.EpicBanner;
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
			case 8u:
				BannerShape = input.ReadUInt32();
				break;
			case 16u:
				SigilMain = input.ReadUInt32();
				break;
			case 24u:
				SigilAccent = input.ReadUInt32();
				break;
			case 32u:
				PatternColor = input.ReadUInt32();
				break;
			case 40u:
				BackgroundColor = input.ReadUInt32();
				break;
			case 48u:
				SigilColor = input.ReadUInt32();
				break;
			case 56u:
				SigilPlacement = input.ReadUInt32();
				break;
			case 64u:
				Pattern = input.ReadUInt32();
				break;
			case 72u:
				UseSigilVariant = input.ReadBool();
				break;
			case 80u:
				EpicBanner = input.ReadUInt32();
				break;
			}
		}
	}
}
