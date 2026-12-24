using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.GameBalance;
using D3.Hireling;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Hero;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class SavedData : IMessage<SavedData>, IMessage, IEquatable<SavedData>, IDeepCloneable<SavedData>, IBufferMessage
{
	private static readonly MessageParser<SavedData> _parser = new MessageParser<SavedData>(() => new SavedData());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int TimePlayedFieldNumber = 1;

	private static readonly uint TimePlayedDefaultValue = 0u;

	private uint timePlayed_;

	public const int ActivatedWaypointsFieldNumber = 2;

	private static readonly uint ActivatedWaypointsDefaultValue = 0u;

	private uint activatedWaypoints_;

	public const int HirelingSavedDataFieldNumber = 3;

	private D3.Hireling.SavedData hirelingSavedData_;

	public const int LastLevelTimeFieldNumber = 4;

	private static readonly uint LastLevelTimeDefaultValue = 0u;

	private uint lastLevelTime_;

	public const int LearnedLoreFieldNumber = 5;

	private BitPackedGbidArray learnedLore_;

	public const int SavedConversationsFieldNumber = 6;

	private SavedConversations savedConversations_;

	public const int SnoTraitsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_snoTraits_codec = FieldCodec.ForSFixed32(61u);

	private readonly RepeatedField<int> snoTraits_ = new RepeatedField<int>();

	public const int SavePointFieldNumber = 8;

	private SavePointData_Proto savePoint_;

	public const int GbidPotionButtonFieldNumber = 9;

	private static readonly int GbidPotionButtonDefaultValue = -1;

	private int gbidPotionButton_;

	public const int ActiveSkillsFieldNumber = 10;

	private static readonly FieldCodec<SkillWithRune> _repeated_activeSkills_codec = FieldCodec.ForMessage(82u, SkillWithRune.Parser);

	private readonly RepeatedField<SkillWithRune> activeSkills_ = new RepeatedField<SkillWithRune>();

	public const int SkillSlotEverAssignedFieldNumber = 11;

	private static readonly ByteString SkillSlotEverAssignedDefaultValue = ByteString.Empty;

	private ByteString skillSlotEverAssigned_;

	public const int SkillVersionFieldNumber = 12;

	private static readonly uint SkillVersionDefaultValue = 0u;

	private uint skillVersion_;

	public const int BossKillFlagsFieldNumber = 13;

	private static readonly FieldCodec<uint> _repeated_bossKillFlags_codec = FieldCodec.ForUInt32(104u);

	private readonly RepeatedField<uint> bossKillFlags_ = new RepeatedField<uint>();

	public const int EventFlagsFieldNumber = 14;

	private static readonly uint EventFlagsDefaultValue = 0u;

	private uint eventFlags_;

	public const int SkillKitVersionFieldNumber = 15;

	private static readonly uint SkillKitVersionDefaultValue = 0u;

	private uint skillKitVersion_;

	public const int PotionButtonItemFieldNumber = 16;

	private SavedItemLink potionButtonItem_;

	public const int MainQuestHandicapSnapshotFieldNumber = 17;

	private static readonly int MainQuestHandicapSnapshotDefaultValue = -1;

	private int mainQuestHandicapSnapshot_;

	public const int GbidLegendaryPowersFieldNumber = 18;

	private static readonly FieldCodec<int> _repeated_gbidLegendaryPowers_codec = FieldCodec.ForSFixed32(149u);

	private readonly RepeatedField<int> gbidLegendaryPowers_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SavedData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => HeroReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint TimePlayed
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return timePlayed_;
			}
			return TimePlayedDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			timePlayed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTimePlayed => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ActivatedWaypoints
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return activatedWaypoints_;
			}
			return ActivatedWaypointsDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			activatedWaypoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasActivatedWaypoints => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public D3.Hireling.SavedData HirelingSavedData
	{
		get
		{
			return hirelingSavedData_;
		}
		set
		{
			hirelingSavedData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LastLevelTime
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return lastLevelTime_;
			}
			return LastLevelTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			lastLevelTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastLevelTime => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BitPackedGbidArray LearnedLore
	{
		get
		{
			return learnedLore_;
		}
		set
		{
			learnedLore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedConversations SavedConversations
	{
		get
		{
			return savedConversations_;
		}
		set
		{
			savedConversations_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SnoTraits => snoTraits_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavePointData_Proto SavePoint
	{
		get
		{
			return savePoint_;
		}
		set
		{
			savePoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GbidPotionButton
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return gbidPotionButton_;
			}
			return GbidPotionButtonDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			gbidPotionButton_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGbidPotionButton => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SkillWithRune> ActiveSkills => activeSkills_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString SkillSlotEverAssigned
	{
		get
		{
			return skillSlotEverAssigned_ ?? SkillSlotEverAssignedDefaultValue;
		}
		set
		{
			skillSlotEverAssigned_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSkillSlotEverAssigned => skillSlotEverAssigned_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SkillVersion
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return skillVersion_;
			}
			return SkillVersionDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			skillVersion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSkillVersion => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BossKillFlags => bossKillFlags_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EventFlags
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return eventFlags_;
			}
			return EventFlagsDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			eventFlags_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEventFlags => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SkillKitVersion
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return skillKitVersion_;
			}
			return SkillKitVersionDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			skillKitVersion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSkillKitVersion => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedItemLink PotionButtonItem
	{
		get
		{
			return potionButtonItem_;
		}
		set
		{
			potionButtonItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MainQuestHandicapSnapshot
	{
		get
		{
			if ((_hasBits0 & 0x80) != 0)
			{
				return mainQuestHandicapSnapshot_;
			}
			return MainQuestHandicapSnapshotDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			mainQuestHandicapSnapshot_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMainQuestHandicapSnapshot => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> GbidLegendaryPowers => gbidLegendaryPowers_;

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
		timePlayed_ = other.timePlayed_;
		activatedWaypoints_ = other.activatedWaypoints_;
		hirelingSavedData_ = ((other.hirelingSavedData_ != null) ? other.hirelingSavedData_.Clone() : null);
		lastLevelTime_ = other.lastLevelTime_;
		learnedLore_ = ((other.learnedLore_ != null) ? other.learnedLore_.Clone() : null);
		savedConversations_ = ((other.savedConversations_ != null) ? other.savedConversations_.Clone() : null);
		snoTraits_ = other.snoTraits_.Clone();
		savePoint_ = ((other.savePoint_ != null) ? other.savePoint_.Clone() : null);
		gbidPotionButton_ = other.gbidPotionButton_;
		activeSkills_ = other.activeSkills_.Clone();
		skillSlotEverAssigned_ = other.skillSlotEverAssigned_;
		skillVersion_ = other.skillVersion_;
		bossKillFlags_ = other.bossKillFlags_.Clone();
		eventFlags_ = other.eventFlags_;
		skillKitVersion_ = other.skillKitVersion_;
		potionButtonItem_ = ((other.potionButtonItem_ != null) ? other.potionButtonItem_.Clone() : null);
		mainQuestHandicapSnapshot_ = other.mainQuestHandicapSnapshot_;
		gbidLegendaryPowers_ = other.gbidLegendaryPowers_.Clone();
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
	public void ClearTimePlayed()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearActivatedWaypoints()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastLevelTime()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGbidPotionButton()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSkillSlotEverAssigned()
	{
		skillSlotEverAssigned_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSkillVersion()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEventFlags()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSkillKitVersion()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMainQuestHandicapSnapshot()
	{
		_hasBits0 &= -129;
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
		if (TimePlayed != other.TimePlayed)
		{
			return false;
		}
		if (ActivatedWaypoints != other.ActivatedWaypoints)
		{
			return false;
		}
		if (!object.Equals(HirelingSavedData, other.HirelingSavedData))
		{
			return false;
		}
		if (LastLevelTime != other.LastLevelTime)
		{
			return false;
		}
		if (!object.Equals(LearnedLore, other.LearnedLore))
		{
			return false;
		}
		if (!object.Equals(SavedConversations, other.SavedConversations))
		{
			return false;
		}
		if (!snoTraits_.Equals(other.snoTraits_))
		{
			return false;
		}
		if (!object.Equals(SavePoint, other.SavePoint))
		{
			return false;
		}
		if (GbidPotionButton != other.GbidPotionButton)
		{
			return false;
		}
		if (!activeSkills_.Equals(other.activeSkills_))
		{
			return false;
		}
		if (SkillSlotEverAssigned != other.SkillSlotEverAssigned)
		{
			return false;
		}
		if (SkillVersion != other.SkillVersion)
		{
			return false;
		}
		if (!bossKillFlags_.Equals(other.bossKillFlags_))
		{
			return false;
		}
		if (EventFlags != other.EventFlags)
		{
			return false;
		}
		if (SkillKitVersion != other.SkillKitVersion)
		{
			return false;
		}
		if (!object.Equals(PotionButtonItem, other.PotionButtonItem))
		{
			return false;
		}
		if (MainQuestHandicapSnapshot != other.MainQuestHandicapSnapshot)
		{
			return false;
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
		if (HasTimePlayed)
		{
			num ^= TimePlayed.GetHashCode();
		}
		if (HasActivatedWaypoints)
		{
			num ^= ActivatedWaypoints.GetHashCode();
		}
		if (hirelingSavedData_ != null)
		{
			num ^= HirelingSavedData.GetHashCode();
		}
		if (HasLastLevelTime)
		{
			num ^= LastLevelTime.GetHashCode();
		}
		if (learnedLore_ != null)
		{
			num ^= LearnedLore.GetHashCode();
		}
		if (savedConversations_ != null)
		{
			num ^= SavedConversations.GetHashCode();
		}
		num ^= snoTraits_.GetHashCode();
		if (savePoint_ != null)
		{
			num ^= SavePoint.GetHashCode();
		}
		if (HasGbidPotionButton)
		{
			num ^= GbidPotionButton.GetHashCode();
		}
		num ^= activeSkills_.GetHashCode();
		if (HasSkillSlotEverAssigned)
		{
			num ^= SkillSlotEverAssigned.GetHashCode();
		}
		if (HasSkillVersion)
		{
			num ^= SkillVersion.GetHashCode();
		}
		num ^= bossKillFlags_.GetHashCode();
		if (HasEventFlags)
		{
			num ^= EventFlags.GetHashCode();
		}
		if (HasSkillKitVersion)
		{
			num ^= SkillKitVersion.GetHashCode();
		}
		if (potionButtonItem_ != null)
		{
			num ^= PotionButtonItem.GetHashCode();
		}
		if (HasMainQuestHandicapSnapshot)
		{
			num ^= MainQuestHandicapSnapshot.GetHashCode();
		}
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
		if (HasTimePlayed)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(TimePlayed);
		}
		if (HasActivatedWaypoints)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(ActivatedWaypoints);
		}
		if (hirelingSavedData_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(HirelingSavedData);
		}
		if (HasLastLevelTime)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(LastLevelTime);
		}
		if (learnedLore_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(LearnedLore);
		}
		if (savedConversations_ != null)
		{
			output.WriteRawTag(50);
			output.WriteMessage(SavedConversations);
		}
		snoTraits_.WriteTo(ref output, _repeated_snoTraits_codec);
		if (savePoint_ != null)
		{
			output.WriteRawTag(66);
			output.WriteMessage(SavePoint);
		}
		if (HasGbidPotionButton)
		{
			output.WriteRawTag(77);
			output.WriteSFixed32(GbidPotionButton);
		}
		activeSkills_.WriteTo(ref output, _repeated_activeSkills_codec);
		if (HasSkillSlotEverAssigned)
		{
			output.WriteRawTag(90);
			output.WriteBytes(SkillSlotEverAssigned);
		}
		if (HasSkillVersion)
		{
			output.WriteRawTag(96);
			output.WriteUInt32(SkillVersion);
		}
		bossKillFlags_.WriteTo(ref output, _repeated_bossKillFlags_codec);
		if (HasEventFlags)
		{
			output.WriteRawTag(112);
			output.WriteUInt32(EventFlags);
		}
		if (HasSkillKitVersion)
		{
			output.WriteRawTag(120);
			output.WriteUInt32(SkillKitVersion);
		}
		if (potionButtonItem_ != null)
		{
			output.WriteRawTag(130, 1);
			output.WriteMessage(PotionButtonItem);
		}
		if (HasMainQuestHandicapSnapshot)
		{
			output.WriteRawTag(136, 1);
			output.WriteInt32(MainQuestHandicapSnapshot);
		}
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
		if (HasTimePlayed)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(TimePlayed);
		}
		if (HasActivatedWaypoints)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ActivatedWaypoints);
		}
		if (hirelingSavedData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HirelingSavedData);
		}
		if (HasLastLevelTime)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LastLevelTime);
		}
		if (learnedLore_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LearnedLore);
		}
		if (savedConversations_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SavedConversations);
		}
		num += snoTraits_.CalculateSize(_repeated_snoTraits_codec);
		if (savePoint_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SavePoint);
		}
		if (HasGbidPotionButton)
		{
			num += 5;
		}
		num += activeSkills_.CalculateSize(_repeated_activeSkills_codec);
		if (HasSkillSlotEverAssigned)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(SkillSlotEverAssigned);
		}
		if (HasSkillVersion)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(SkillVersion);
		}
		num += bossKillFlags_.CalculateSize(_repeated_bossKillFlags_codec);
		if (HasEventFlags)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EventFlags);
		}
		if (HasSkillKitVersion)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(SkillKitVersion);
		}
		if (potionButtonItem_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PotionButtonItem);
		}
		if (HasMainQuestHandicapSnapshot)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MainQuestHandicapSnapshot);
		}
		num += gbidLegendaryPowers_.CalculateSize(_repeated_gbidLegendaryPowers_codec);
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
		if (other == null)
		{
			return;
		}
		if (other.HasTimePlayed)
		{
			TimePlayed = other.TimePlayed;
		}
		if (other.HasActivatedWaypoints)
		{
			ActivatedWaypoints = other.ActivatedWaypoints;
		}
		if (other.hirelingSavedData_ != null)
		{
			if (hirelingSavedData_ == null)
			{
				HirelingSavedData = new D3.Hireling.SavedData();
			}
			HirelingSavedData.MergeFrom(other.HirelingSavedData);
		}
		if (other.HasLastLevelTime)
		{
			LastLevelTime = other.LastLevelTime;
		}
		if (other.learnedLore_ != null)
		{
			if (learnedLore_ == null)
			{
				LearnedLore = new BitPackedGbidArray();
			}
			LearnedLore.MergeFrom(other.LearnedLore);
		}
		if (other.savedConversations_ != null)
		{
			if (savedConversations_ == null)
			{
				SavedConversations = new SavedConversations();
			}
			SavedConversations.MergeFrom(other.SavedConversations);
		}
		snoTraits_.Add(other.snoTraits_);
		if (other.savePoint_ != null)
		{
			if (savePoint_ == null)
			{
				SavePoint = new SavePointData_Proto();
			}
			SavePoint.MergeFrom(other.SavePoint);
		}
		if (other.HasGbidPotionButton)
		{
			GbidPotionButton = other.GbidPotionButton;
		}
		activeSkills_.Add(other.activeSkills_);
		if (other.HasSkillSlotEverAssigned)
		{
			SkillSlotEverAssigned = other.SkillSlotEverAssigned;
		}
		if (other.HasSkillVersion)
		{
			SkillVersion = other.SkillVersion;
		}
		bossKillFlags_.Add(other.bossKillFlags_);
		if (other.HasEventFlags)
		{
			EventFlags = other.EventFlags;
		}
		if (other.HasSkillKitVersion)
		{
			SkillKitVersion = other.SkillKitVersion;
		}
		if (other.potionButtonItem_ != null)
		{
			if (potionButtonItem_ == null)
			{
				PotionButtonItem = new SavedItemLink();
			}
			PotionButtonItem.MergeFrom(other.PotionButtonItem);
		}
		if (other.HasMainQuestHandicapSnapshot)
		{
			MainQuestHandicapSnapshot = other.MainQuestHandicapSnapshot;
		}
		gbidLegendaryPowers_.Add(other.gbidLegendaryPowers_);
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
				TimePlayed = input.ReadUInt32();
				break;
			case 16u:
				ActivatedWaypoints = input.ReadUInt32();
				break;
			case 26u:
				if (hirelingSavedData_ == null)
				{
					HirelingSavedData = new D3.Hireling.SavedData();
				}
				input.ReadMessage(HirelingSavedData);
				break;
			case 32u:
				LastLevelTime = input.ReadUInt32();
				break;
			case 42u:
				if (learnedLore_ == null)
				{
					LearnedLore = new BitPackedGbidArray();
				}
				input.ReadMessage(LearnedLore);
				break;
			case 50u:
				if (savedConversations_ == null)
				{
					SavedConversations = new SavedConversations();
				}
				input.ReadMessage(SavedConversations);
				break;
			case 58u:
			case 61u:
				snoTraits_.AddEntriesFrom(ref input, _repeated_snoTraits_codec);
				break;
			case 66u:
				if (savePoint_ == null)
				{
					SavePoint = new SavePointData_Proto();
				}
				input.ReadMessage(SavePoint);
				break;
			case 77u:
				GbidPotionButton = input.ReadSFixed32();
				break;
			case 82u:
				activeSkills_.AddEntriesFrom(ref input, _repeated_activeSkills_codec);
				break;
			case 90u:
				SkillSlotEverAssigned = input.ReadBytes();
				break;
			case 96u:
				SkillVersion = input.ReadUInt32();
				break;
			case 104u:
			case 106u:
				bossKillFlags_.AddEntriesFrom(ref input, _repeated_bossKillFlags_codec);
				break;
			case 112u:
				EventFlags = input.ReadUInt32();
				break;
			case 120u:
				SkillKitVersion = input.ReadUInt32();
				break;
			case 130u:
				if (potionButtonItem_ == null)
				{
					PotionButtonItem = new SavedItemLink();
				}
				input.ReadMessage(PotionButtonItem);
				break;
			case 136u:
				MainQuestHandicapSnapshot = input.ReadInt32();
				break;
			case 146u:
			case 149u:
				gbidLegendaryPowers_.AddEntriesFrom(ref input, _repeated_gbidLegendaryPowers_codec);
				break;
			}
		}
	}
}
