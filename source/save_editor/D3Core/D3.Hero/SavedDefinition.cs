using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.AttributeSerializer;
using D3.Items;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class SavedDefinition : IMessage<SavedDefinition>, IMessage, IEquatable<SavedDefinition>, IDeepCloneable<SavedDefinition>, IBufferMessage
{
	private static readonly MessageParser<SavedDefinition> _parser = new MessageParser<SavedDefinition>(() => new SavedDefinition());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int VersionFieldNumber = 1;

	private static readonly uint VersionDefaultValue = 0u;

	private uint version_;

	public const int DigestFieldNumber = 2;

	private Digest digest_;

	public const int SavedAttributesFieldNumber = 3;

	private SavedAttributes savedAttributes_;

	public const int SavedDataFieldNumber = 4;

	private SavedData savedData_;

	public const int SavedQuestFieldNumber = 5;

	private static readonly FieldCodec<SavedQuest> _repeated_savedQuest_codec = FieldCodec.ForMessage(42u, D3.Hero.SavedQuest.Parser);

	private readonly RepeatedField<SavedQuest> savedQuest_ = new RepeatedField<SavedQuest>();

	public const int ItemsFieldNumber = 6;

	private ItemList items_;

	public const int QuestRewardHistoryFieldNumber = 7;

	private static readonly FieldCodec<QuestRewardHistoryEntry> _repeated_questRewardHistory_codec = FieldCodec.ForMessage(58u, QuestRewardHistoryEntry.Parser);

	private readonly RepeatedField<QuestRewardHistoryEntry> questRewardHistory_ = new RepeatedField<QuestRewardHistoryEntry>();

	public const int AcceptedLicenseBitsFieldNumber = 8;

	private static readonly ulong AcceptedLicenseBitsDefaultValue = 0uL;

	private ulong acceptedLicenseBits_;

	public const int ConsoleDataFieldNumber = 10;

	private ConsoleData consoleData_;

	public const int EquipmentManagerDataFieldNumber = 11;

	private EquipmentManagerData equipmentManagerData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SavedDefinition> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroReflection.Descriptor.MessageTypes[3];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Version
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return version_;
			}
			return VersionDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			version_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVersion => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Digest Digest
	{
		get
		{
			return digest_;
		}
		set
		{
			digest_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedAttributes SavedAttributes
	{
		get
		{
			return savedAttributes_;
		}
		set
		{
			savedAttributes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedData SavedData
	{
		get
		{
			return savedData_;
		}
		set
		{
			savedData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SavedQuest> SavedQuest => savedQuest_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemList Items
	{
		get
		{
			return items_;
		}
		set
		{
			items_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<QuestRewardHistoryEntry> QuestRewardHistory => questRewardHistory_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong AcceptedLicenseBits
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return acceptedLicenseBits_;
			}
			return AcceptedLicenseBitsDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			acceptedLicenseBits_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAcceptedLicenseBits => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsoleData ConsoleData
	{
		get
		{
			return consoleData_;
		}
		set
		{
			consoleData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EquipmentManagerData EquipmentManagerData
	{
		get
		{
			return equipmentManagerData_;
		}
		set
		{
			equipmentManagerData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedDefinition()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedDefinition(SavedDefinition other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		version_ = other.version_;
		digest_ = ((other.digest_ != null) ? other.digest_.Clone() : null);
		savedAttributes_ = ((other.savedAttributes_ != null) ? other.savedAttributes_.Clone() : null);
		savedData_ = ((other.savedData_ != null) ? other.savedData_.Clone() : null);
		savedQuest_ = other.savedQuest_.Clone();
		items_ = ((other.items_ != null) ? other.items_.Clone() : null);
		questRewardHistory_ = other.questRewardHistory_.Clone();
		acceptedLicenseBits_ = other.acceptedLicenseBits_;
		consoleData_ = ((other.consoleData_ != null) ? other.consoleData_.Clone() : null);
		equipmentManagerData_ = ((other.equipmentManagerData_ != null) ? other.equipmentManagerData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedDefinition Clone()
	{
		return new SavedDefinition(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVersion()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAcceptedLicenseBits()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SavedDefinition);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SavedDefinition other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Version != other.Version)
		{
			return false;
		}
		if (!object.Equals(Digest, other.Digest))
		{
			return false;
		}
		if (!object.Equals(SavedAttributes, other.SavedAttributes))
		{
			return false;
		}
		if (!object.Equals(SavedData, other.SavedData))
		{
			return false;
		}
		if (!savedQuest_.Equals(other.savedQuest_))
		{
			return false;
		}
		if (!object.Equals(Items, other.Items))
		{
			return false;
		}
		if (!questRewardHistory_.Equals(other.questRewardHistory_))
		{
			return false;
		}
		if (AcceptedLicenseBits != other.AcceptedLicenseBits)
		{
			return false;
		}
		if (!object.Equals(ConsoleData, other.ConsoleData))
		{
			return false;
		}
		if (!object.Equals(EquipmentManagerData, other.EquipmentManagerData))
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
		if (HasVersion)
		{
			num ^= Version.GetHashCode();
		}
		if (digest_ != null)
		{
			num ^= Digest.GetHashCode();
		}
		if (savedAttributes_ != null)
		{
			num ^= SavedAttributes.GetHashCode();
		}
		if (savedData_ != null)
		{
			num ^= SavedData.GetHashCode();
		}
		num ^= savedQuest_.GetHashCode();
		if (items_ != null)
		{
			num ^= Items.GetHashCode();
		}
		num ^= questRewardHistory_.GetHashCode();
		if (HasAcceptedLicenseBits)
		{
			num ^= AcceptedLicenseBits.GetHashCode();
		}
		if (consoleData_ != null)
		{
			num ^= ConsoleData.GetHashCode();
		}
		if (equipmentManagerData_ != null)
		{
			num ^= EquipmentManagerData.GetHashCode();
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
		if (HasVersion)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(Version);
		}
		if (digest_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Digest);
		}
		if (savedAttributes_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(SavedAttributes);
		}
		if (savedData_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(SavedData);
		}
		savedQuest_.WriteTo(ref output, _repeated_savedQuest_codec);
		if (items_ != null)
		{
			output.WriteRawTag(50);
			output.WriteMessage(Items);
		}
		questRewardHistory_.WriteTo(ref output, _repeated_questRewardHistory_codec);
		if (HasAcceptedLicenseBits)
		{
			output.WriteRawTag(64);
			output.WriteUInt64(AcceptedLicenseBits);
		}
		if (consoleData_ != null)
		{
			output.WriteRawTag(82);
			output.WriteMessage(ConsoleData);
		}
		if (equipmentManagerData_ != null)
		{
			output.WriteRawTag(90);
			output.WriteMessage(EquipmentManagerData);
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
		if (HasVersion)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		if (digest_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Digest);
		}
		if (savedAttributes_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SavedAttributes);
		}
		if (savedData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SavedData);
		}
		num += savedQuest_.CalculateSize(_repeated_savedQuest_codec);
		if (items_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Items);
		}
		num += questRewardHistory_.CalculateSize(_repeated_questRewardHistory_codec);
		if (HasAcceptedLicenseBits)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(AcceptedLicenseBits);
		}
		if (consoleData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ConsoleData);
		}
		if (equipmentManagerData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EquipmentManagerData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SavedDefinition other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasVersion)
		{
			Version = other.Version;
		}
		if (other.digest_ != null)
		{
			if (digest_ == null)
			{
				Digest = new Digest();
			}
			Digest.MergeFrom(other.Digest);
		}
		if (other.savedAttributes_ != null)
		{
			if (savedAttributes_ == null)
			{
				SavedAttributes = new SavedAttributes();
			}
			SavedAttributes.MergeFrom(other.SavedAttributes);
		}
		if (other.savedData_ != null)
		{
			if (savedData_ == null)
			{
				SavedData = new SavedData();
			}
			SavedData.MergeFrom(other.SavedData);
		}
		savedQuest_.Add(other.savedQuest_);
		if (other.items_ != null)
		{
			if (items_ == null)
			{
				Items = new ItemList();
			}
			Items.MergeFrom(other.Items);
		}
		questRewardHistory_.Add(other.questRewardHistory_);
		if (other.HasAcceptedLicenseBits)
		{
			AcceptedLicenseBits = other.AcceptedLicenseBits;
		}
		if (other.consoleData_ != null)
		{
			if (consoleData_ == null)
			{
				ConsoleData = new ConsoleData();
			}
			ConsoleData.MergeFrom(other.ConsoleData);
		}
		if (other.equipmentManagerData_ != null)
		{
			if (equipmentManagerData_ == null)
			{
				EquipmentManagerData = new EquipmentManagerData();
			}
			EquipmentManagerData.MergeFrom(other.EquipmentManagerData);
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
			case 8u:
				Version = input.ReadUInt32();
				break;
			case 18u:
				if (digest_ == null)
				{
					Digest = new Digest();
				}
				input.ReadMessage(Digest);
				break;
			case 26u:
				if (savedAttributes_ == null)
				{
					SavedAttributes = new SavedAttributes();
				}
				input.ReadMessage(SavedAttributes);
				break;
			case 34u:
				if (savedData_ == null)
				{
					SavedData = new SavedData();
				}
				input.ReadMessage(SavedData);
				break;
			case 42u:
				savedQuest_.AddEntriesFrom(ref input, _repeated_savedQuest_codec);
				break;
			case 50u:
				if (items_ == null)
				{
					Items = new ItemList();
				}
				input.ReadMessage(Items);
				break;
			case 58u:
				questRewardHistory_.AddEntriesFrom(ref input, _repeated_questRewardHistory_codec);
				break;
			case 64u:
				AcceptedLicenseBits = input.ReadUInt64();
				break;
			case 82u:
				if (consoleData_ == null)
				{
					ConsoleData = new ConsoleData();
				}
				input.ReadMessage(ConsoleData);
				break;
			case 90u:
				if (equipmentManagerData_ == null)
				{
					EquipmentManagerData = new EquipmentManagerData();
				}
				input.ReadMessage(EquipmentManagerData);
				break;
			}
		}
	}
}
