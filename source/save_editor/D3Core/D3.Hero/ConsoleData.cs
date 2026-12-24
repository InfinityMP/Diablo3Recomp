using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.Profile;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ConsoleData : IMessage<ConsoleData>, IMessage, IEquatable<ConsoleData>, IDeepCloneable<ConsoleData>, IBufferMessage
{
	private static readonly MessageParser<ConsoleData> _parser = new MessageParser<ConsoleData>(() => new ConsoleData());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int HeroProfileFieldNumber = 1;

	private HeroProfile heroProfile_;

	public const int LastPlayedHandicapFieldNumber = 2;

	private static readonly int LastPlayedHandicapDefaultValue = 2;

	private int lastPlayedHandicap_;

	public const int KillerNameFieldNumber = 3;

	private static readonly string KillerNameDefaultValue = "";

	private string killerName_;

	public const int LastPlayedAdventureModeActFieldNumber = 4;

	private static readonly int LastPlayedAdventureModeActDefaultValue = 0;

	private int lastPlayedAdventureModeAct_;

	public const int RandomItemVendorSeedListFieldNumber = 5;

	private ConsoleRandomVendorSeedList randomItemVendorSeedList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ConsoleData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroReflection.Descriptor.MessageTypes[8];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HeroProfile HeroProfile
	{
		get
		{
			return heroProfile_;
		}
		set
		{
			heroProfile_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastPlayedHandicap
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return lastPlayedHandicap_;
			}
			return LastPlayedHandicapDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			lastPlayedHandicap_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastPlayedHandicap => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string KillerName
	{
		get
		{
			return killerName_ ?? KillerNameDefaultValue;
		}
		set
		{
			killerName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasKillerName => killerName_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastPlayedAdventureModeAct
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return lastPlayedAdventureModeAct_;
			}
			return LastPlayedAdventureModeActDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			lastPlayedAdventureModeAct_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastPlayedAdventureModeAct => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleRandomVendorSeedList RandomItemVendorSeedList
	{
		get
		{
			return randomItemVendorSeedList_;
		}
		set
		{
			randomItemVendorSeedList_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleData(ConsoleData other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		heroProfile_ = ((other.heroProfile_ != null) ? other.heroProfile_.Clone() : null);
		lastPlayedHandicap_ = other.lastPlayedHandicap_;
		killerName_ = other.killerName_;
		lastPlayedAdventureModeAct_ = other.lastPlayedAdventureModeAct_;
		randomItemVendorSeedList_ = ((other.randomItemVendorSeedList_ != null) ? other.randomItemVendorSeedList_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleData Clone()
	{
		return new ConsoleData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastPlayedHandicap()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearKillerName()
	{
		killerName_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastPlayedAdventureModeAct()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConsoleData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConsoleData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(HeroProfile, other.HeroProfile))
		{
			return false;
		}
		if (LastPlayedHandicap != other.LastPlayedHandicap)
		{
			return false;
		}
		if (KillerName != other.KillerName)
		{
			return false;
		}
		if (LastPlayedAdventureModeAct != other.LastPlayedAdventureModeAct)
		{
			return false;
		}
		if (!object.Equals(RandomItemVendorSeedList, other.RandomItemVendorSeedList))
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
		if (heroProfile_ != null)
		{
			num ^= HeroProfile.GetHashCode();
		}
		if (HasLastPlayedHandicap)
		{
			num ^= LastPlayedHandicap.GetHashCode();
		}
		if (HasKillerName)
		{
			num ^= KillerName.GetHashCode();
		}
		if (HasLastPlayedAdventureModeAct)
		{
			num ^= LastPlayedAdventureModeAct.GetHashCode();
		}
		if (randomItemVendorSeedList_ != null)
		{
			num ^= RandomItemVendorSeedList.GetHashCode();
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
		if (heroProfile_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(HeroProfile);
		}
		if (HasLastPlayedHandicap)
		{
			output.WriteRawTag(16);
			output.WriteSInt32(LastPlayedHandicap);
		}
		if (HasKillerName)
		{
			output.WriteRawTag(26);
			output.WriteString(KillerName);
		}
		if (HasLastPlayedAdventureModeAct)
		{
			output.WriteRawTag(32);
			output.WriteSInt32(LastPlayedAdventureModeAct);
		}
		if (randomItemVendorSeedList_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(RandomItemVendorSeedList);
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
		if (heroProfile_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HeroProfile);
		}
		if (HasLastPlayedHandicap)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(LastPlayedHandicap);
		}
		if (HasKillerName)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KillerName);
		}
		if (HasLastPlayedAdventureModeAct)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(LastPlayedAdventureModeAct);
		}
		if (randomItemVendorSeedList_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RandomItemVendorSeedList);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConsoleData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.heroProfile_ != null)
		{
			if (heroProfile_ == null)
			{
				HeroProfile = new HeroProfile();
			}
			HeroProfile.MergeFrom(other.HeroProfile);
		}
		if (other.HasLastPlayedHandicap)
		{
			LastPlayedHandicap = other.LastPlayedHandicap;
		}
		if (other.HasKillerName)
		{
			KillerName = other.KillerName;
		}
		if (other.HasLastPlayedAdventureModeAct)
		{
			LastPlayedAdventureModeAct = other.LastPlayedAdventureModeAct;
		}
		if (other.randomItemVendorSeedList_ != null)
		{
			if (randomItemVendorSeedList_ == null)
			{
				RandomItemVendorSeedList = new ConsoleRandomVendorSeedList();
			}
			RandomItemVendorSeedList.MergeFrom(other.RandomItemVendorSeedList);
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
				if (heroProfile_ == null)
				{
					HeroProfile = new HeroProfile();
				}
				input.ReadMessage(HeroProfile);
				break;
			case 16u:
				LastPlayedHandicap = input.ReadSInt32();
				break;
			case 26u:
				KillerName = input.ReadString();
				break;
			case 32u:
				LastPlayedAdventureModeAct = input.ReadSInt32();
				break;
			case 42u:
				if (randomItemVendorSeedList_ == null)
				{
					RandomItemVendorSeedList = new ConsoleRandomVendorSeedList();
				}
				input.ReadMessage(RandomItemVendorSeedList);
				break;
			}
		}
	}
}
