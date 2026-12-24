using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.Achievements;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Account;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ConsoleData : IMessage<ConsoleData>, IMessage, IEquatable<ConsoleData>, IDeepCloneable<ConsoleData>, IBufferMessage
{
	private static readonly MessageParser<ConsoleData> _parser = new MessageParser<ConsoleData>(() => new ConsoleData());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int VersionRequiredFieldNumber = 1;

	private static readonly uint VersionRequiredDefaultValue = 0u;

	private uint versionRequired_;

	public const int AchievementSnapshotFieldNumber = 2;

	private Snapshot achievementSnapshot_;

	public const int HighestCompletedDifficultyDeprecatedFieldNumber = 3;

	private static readonly int HighestCompletedDifficultyDeprecatedDefaultValue = -1;

	private int highestCompletedDifficultyDeprecated_;

	public const int HasDemoSaveFieldNumber = 4;

	private static readonly bool HasDemoSaveDefaultValue = false;

	private bool hasDemoSave_;

	public const int AvengerDataFieldNumber = 5;

	private AvengerData avengerData_;

	public const int ProgressFieldNumber = 6;

	private static readonly float ProgressDefaultValue = 0f;

	private float progress_;

	public const int HasBnetAccountFieldNumber = 7;

	private static readonly bool HasBnetAccountDefaultValue = false;

	private bool hasBnetAccount_;

	public const int LegacyLicenseBitsFieldNumber = 8;

	private static readonly uint LegacyLicenseBitsDefaultValue = 0u;

	private uint legacyLicenseBits_;

	public const int LeaderboardHealAchievementsFieldNumber = 9;

	private static readonly uint LeaderboardHealAchievementsDefaultValue = 0u;

	private uint leaderboardHealAchievements_;

	public const int LeaderboardHealConquestsFieldNumber = 10;

	private static readonly FieldCodec<ulong> _repeated_leaderboardHealConquests_codec = FieldCodec.ForUInt64(80u);

	private readonly RepeatedField<ulong> leaderboardHealConquests_ = new RepeatedField<ulong>();

	public const int ChallengeRiftRewardFieldNumber = 11;

	private static readonly FieldCodec<ConsoleChallengeRiftReward> _repeated_challengeRiftReward_codec = FieldCodec.ForMessage(90u, ConsoleChallengeRiftReward.Parser);

	private readonly RepeatedField<ConsoleChallengeRiftReward> challengeRiftReward_ = new RepeatedField<ConsoleChallengeRiftReward>();

	public const int ChallengeRiftPersonalBestRiftNumberFieldNumber = 12;

	private static readonly uint ChallengeRiftPersonalBestRiftNumberDefaultValue = 0u;

	private uint challengeRiftPersonalBestRiftNumber_;

	public const int ChallengeRiftPersonalBestFieldNumber = 13;

	private static readonly FieldCodec<ConsoleChallengeRiftPersonalBest> _repeated_challengeRiftPersonalBest_codec = FieldCodec.ForMessage(106u, ConsoleChallengeRiftPersonalBest.Parser);

	private readonly RepeatedField<ConsoleChallengeRiftPersonalBest> challengeRiftPersonalBest_ = new RepeatedField<ConsoleChallengeRiftPersonalBest>();

	public const int ConsoleCubeBaseSeedFieldNumber = 14;

	private static readonly uint ConsoleCubeBaseSeedDefaultValue = 666u;

	private uint consoleCubeBaseSeed_;

	public const int NfpDefaultTimeFieldNumber = 15;

	private static readonly int NfpDefaultTimeDefaultValue = 0;

	private int nfpDefaultTime_;

	public const int NfpGoblinTimeFieldNumber = 16;

	private static readonly int NfpGoblinTimeDefaultValue = 0;

	private int nfpGoblinTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ConsoleData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes[12];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint VersionRequired
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return versionRequired_;
			}
			return VersionRequiredDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			versionRequired_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVersionRequired => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Snapshot AchievementSnapshot
	{
		get
		{
			return achievementSnapshot_;
		}
		set
		{
			achievementSnapshot_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HighestCompletedDifficultyDeprecated
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return highestCompletedDifficultyDeprecated_;
			}
			return HighestCompletedDifficultyDeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			highestCompletedDifficultyDeprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestCompletedDifficultyDeprecated => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDemoSave
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return hasDemoSave_;
			}
			return HasDemoSaveDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			hasDemoSave_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHasDemoSave => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvengerData AvengerData
	{
		get
		{
			return avengerData_;
		}
		set
		{
			avengerData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Progress
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return progress_;
			}
			return ProgressDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			progress_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasProgress => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBnetAccount
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return hasBnetAccount_;
			}
			return HasBnetAccountDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			hasBnetAccount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHasBnetAccount => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LegacyLicenseBits
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return legacyLicenseBits_;
			}
			return LegacyLicenseBitsDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			legacyLicenseBits_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLegacyLicenseBits => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LeaderboardHealAchievements
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return leaderboardHealAchievements_;
			}
			return LeaderboardHealAchievementsDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			leaderboardHealAchievements_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLeaderboardHealAchievements => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> LeaderboardHealConquests => leaderboardHealConquests_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConsoleChallengeRiftReward> ChallengeRiftReward => challengeRiftReward_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ChallengeRiftPersonalBestRiftNumber
	{
		get
		{
			if ((_hasBits0 & 0x80) != 0)
			{
				return challengeRiftPersonalBestRiftNumber_;
			}
			return ChallengeRiftPersonalBestRiftNumberDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			challengeRiftPersonalBestRiftNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasChallengeRiftPersonalBestRiftNumber => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConsoleChallengeRiftPersonalBest> ChallengeRiftPersonalBest => challengeRiftPersonalBest_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ConsoleCubeBaseSeed
	{
		get
		{
			if ((_hasBits0 & 0x100) != 0)
			{
				return consoleCubeBaseSeed_;
			}
			return ConsoleCubeBaseSeedDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			consoleCubeBaseSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasConsoleCubeBaseSeed => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NfpDefaultTime
	{
		get
		{
			if ((_hasBits0 & 0x200) != 0)
			{
				return nfpDefaultTime_;
			}
			return NfpDefaultTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			nfpDefaultTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNfpDefaultTime => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NfpGoblinTime
	{
		get
		{
			if ((_hasBits0 & 0x400) != 0)
			{
				return nfpGoblinTime_;
			}
			return NfpGoblinTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			nfpGoblinTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNfpGoblinTime => (_hasBits0 & 0x400) != 0;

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
		versionRequired_ = other.versionRequired_;
		achievementSnapshot_ = ((other.achievementSnapshot_ != null) ? other.achievementSnapshot_.Clone() : null);
		highestCompletedDifficultyDeprecated_ = other.highestCompletedDifficultyDeprecated_;
		hasDemoSave_ = other.hasDemoSave_;
		avengerData_ = ((other.avengerData_ != null) ? other.avengerData_.Clone() : null);
		progress_ = other.progress_;
		hasBnetAccount_ = other.hasBnetAccount_;
		legacyLicenseBits_ = other.legacyLicenseBits_;
		leaderboardHealAchievements_ = other.leaderboardHealAchievements_;
		leaderboardHealConquests_ = other.leaderboardHealConquests_.Clone();
		challengeRiftReward_ = other.challengeRiftReward_.Clone();
		challengeRiftPersonalBestRiftNumber_ = other.challengeRiftPersonalBestRiftNumber_;
		challengeRiftPersonalBest_ = other.challengeRiftPersonalBest_.Clone();
		consoleCubeBaseSeed_ = other.consoleCubeBaseSeed_;
		nfpDefaultTime_ = other.nfpDefaultTime_;
		nfpGoblinTime_ = other.nfpGoblinTime_;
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
	public void ClearVersionRequired()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestCompletedDifficultyDeprecated()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHasDemoSave()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearProgress()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHasBnetAccount()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLegacyLicenseBits()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLeaderboardHealAchievements()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearChallengeRiftPersonalBestRiftNumber()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearConsoleCubeBaseSeed()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNfpDefaultTime()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNfpGoblinTime()
	{
		_hasBits0 &= -1025;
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
		if (VersionRequired != other.VersionRequired)
		{
			return false;
		}
		if (!object.Equals(AchievementSnapshot, other.AchievementSnapshot))
		{
			return false;
		}
		if (HighestCompletedDifficultyDeprecated != other.HighestCompletedDifficultyDeprecated)
		{
			return false;
		}
		if (HasDemoSave != other.HasDemoSave)
		{
			return false;
		}
		if (!object.Equals(AvengerData, other.AvengerData))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Progress, other.Progress))
		{
			return false;
		}
		if (HasBnetAccount != other.HasBnetAccount)
		{
			return false;
		}
		if (LegacyLicenseBits != other.LegacyLicenseBits)
		{
			return false;
		}
		if (LeaderboardHealAchievements != other.LeaderboardHealAchievements)
		{
			return false;
		}
		if (!leaderboardHealConquests_.Equals(other.leaderboardHealConquests_))
		{
			return false;
		}
		if (!challengeRiftReward_.Equals(other.challengeRiftReward_))
		{
			return false;
		}
		if (ChallengeRiftPersonalBestRiftNumber != other.ChallengeRiftPersonalBestRiftNumber)
		{
			return false;
		}
		if (!challengeRiftPersonalBest_.Equals(other.challengeRiftPersonalBest_))
		{
			return false;
		}
		if (ConsoleCubeBaseSeed != other.ConsoleCubeBaseSeed)
		{
			return false;
		}
		if (NfpDefaultTime != other.NfpDefaultTime)
		{
			return false;
		}
		if (NfpGoblinTime != other.NfpGoblinTime)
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
		if (HasVersionRequired)
		{
			num ^= VersionRequired.GetHashCode();
		}
		if (achievementSnapshot_ != null)
		{
			num ^= AchievementSnapshot.GetHashCode();
		}
		if (HasHighestCompletedDifficultyDeprecated)
		{
			num ^= HighestCompletedDifficultyDeprecated.GetHashCode();
		}
		if (HasHasDemoSave)
		{
			num ^= HasDemoSave.GetHashCode();
		}
		if (avengerData_ != null)
		{
			num ^= AvengerData.GetHashCode();
		}
		if (HasProgress)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Progress);
		}
		if (HasHasBnetAccount)
		{
			num ^= HasBnetAccount.GetHashCode();
		}
		if (HasLegacyLicenseBits)
		{
			num ^= LegacyLicenseBits.GetHashCode();
		}
		if (HasLeaderboardHealAchievements)
		{
			num ^= LeaderboardHealAchievements.GetHashCode();
		}
		num ^= leaderboardHealConquests_.GetHashCode();
		num ^= challengeRiftReward_.GetHashCode();
		if (HasChallengeRiftPersonalBestRiftNumber)
		{
			num ^= ChallengeRiftPersonalBestRiftNumber.GetHashCode();
		}
		num ^= challengeRiftPersonalBest_.GetHashCode();
		if (HasConsoleCubeBaseSeed)
		{
			num ^= ConsoleCubeBaseSeed.GetHashCode();
		}
		if (HasNfpDefaultTime)
		{
			num ^= NfpDefaultTime.GetHashCode();
		}
		if (HasNfpGoblinTime)
		{
			num ^= NfpGoblinTime.GetHashCode();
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
		if (HasVersionRequired)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(VersionRequired);
		}
		if (achievementSnapshot_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(AchievementSnapshot);
		}
		if (HasHighestCompletedDifficultyDeprecated)
		{
			output.WriteRawTag(24);
			output.WriteSInt32(HighestCompletedDifficultyDeprecated);
		}
		if (HasHasDemoSave)
		{
			output.WriteRawTag(32);
			output.WriteBool(HasDemoSave);
		}
		if (avengerData_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(AvengerData);
		}
		if (HasProgress)
		{
			output.WriteRawTag(53);
			output.WriteFloat(Progress);
		}
		if (HasHasBnetAccount)
		{
			output.WriteRawTag(56);
			output.WriteBool(HasBnetAccount);
		}
		if (HasLegacyLicenseBits)
		{
			output.WriteRawTag(64);
			output.WriteUInt32(LegacyLicenseBits);
		}
		if (HasLeaderboardHealAchievements)
		{
			output.WriteRawTag(72);
			output.WriteUInt32(LeaderboardHealAchievements);
		}
		leaderboardHealConquests_.WriteTo(ref output, _repeated_leaderboardHealConquests_codec);
		challengeRiftReward_.WriteTo(ref output, _repeated_challengeRiftReward_codec);
		if (HasChallengeRiftPersonalBestRiftNumber)
		{
			output.WriteRawTag(96);
			output.WriteUInt32(ChallengeRiftPersonalBestRiftNumber);
		}
		challengeRiftPersonalBest_.WriteTo(ref output, _repeated_challengeRiftPersonalBest_codec);
		if (HasConsoleCubeBaseSeed)
		{
			output.WriteRawTag(112);
			output.WriteUInt32(ConsoleCubeBaseSeed);
		}
		if (HasNfpDefaultTime)
		{
			output.WriteRawTag(120);
			output.WriteInt32(NfpDefaultTime);
		}
		if (HasNfpGoblinTime)
		{
			output.WriteRawTag(128, 1);
			output.WriteInt32(NfpGoblinTime);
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
		if (HasVersionRequired)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(VersionRequired);
		}
		if (achievementSnapshot_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AchievementSnapshot);
		}
		if (HasHighestCompletedDifficultyDeprecated)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(HighestCompletedDifficultyDeprecated);
		}
		if (HasHasDemoSave)
		{
			num += 2;
		}
		if (avengerData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AvengerData);
		}
		if (HasProgress)
		{
			num += 5;
		}
		if (HasHasBnetAccount)
		{
			num += 2;
		}
		if (HasLegacyLicenseBits)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LegacyLicenseBits);
		}
		if (HasLeaderboardHealAchievements)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LeaderboardHealAchievements);
		}
		num += leaderboardHealConquests_.CalculateSize(_repeated_leaderboardHealConquests_codec);
		num += challengeRiftReward_.CalculateSize(_repeated_challengeRiftReward_codec);
		if (HasChallengeRiftPersonalBestRiftNumber)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ChallengeRiftPersonalBestRiftNumber);
		}
		num += challengeRiftPersonalBest_.CalculateSize(_repeated_challengeRiftPersonalBest_codec);
		if (HasConsoleCubeBaseSeed)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ConsoleCubeBaseSeed);
		}
		if (HasNfpDefaultTime)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NfpDefaultTime);
		}
		if (HasNfpGoblinTime)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(NfpGoblinTime);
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
		if (other.HasVersionRequired)
		{
			VersionRequired = other.VersionRequired;
		}
		if (other.achievementSnapshot_ != null)
		{
			if (achievementSnapshot_ == null)
			{
				AchievementSnapshot = new Snapshot();
			}
			AchievementSnapshot.MergeFrom(other.AchievementSnapshot);
		}
		if (other.HasHighestCompletedDifficultyDeprecated)
		{
			HighestCompletedDifficultyDeprecated = other.HighestCompletedDifficultyDeprecated;
		}
		if (other.HasHasDemoSave)
		{
			HasDemoSave = other.HasDemoSave;
		}
		if (other.avengerData_ != null)
		{
			if (avengerData_ == null)
			{
				AvengerData = new AvengerData();
			}
			AvengerData.MergeFrom(other.AvengerData);
		}
		if (other.HasProgress)
		{
			Progress = other.Progress;
		}
		if (other.HasHasBnetAccount)
		{
			HasBnetAccount = other.HasBnetAccount;
		}
		if (other.HasLegacyLicenseBits)
		{
			LegacyLicenseBits = other.LegacyLicenseBits;
		}
		if (other.HasLeaderboardHealAchievements)
		{
			LeaderboardHealAchievements = other.LeaderboardHealAchievements;
		}
		leaderboardHealConquests_.Add(other.leaderboardHealConquests_);
		challengeRiftReward_.Add(other.challengeRiftReward_);
		if (other.HasChallengeRiftPersonalBestRiftNumber)
		{
			ChallengeRiftPersonalBestRiftNumber = other.ChallengeRiftPersonalBestRiftNumber;
		}
		challengeRiftPersonalBest_.Add(other.challengeRiftPersonalBest_);
		if (other.HasConsoleCubeBaseSeed)
		{
			ConsoleCubeBaseSeed = other.ConsoleCubeBaseSeed;
		}
		if (other.HasNfpDefaultTime)
		{
			NfpDefaultTime = other.NfpDefaultTime;
		}
		if (other.HasNfpGoblinTime)
		{
			NfpGoblinTime = other.NfpGoblinTime;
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
				VersionRequired = input.ReadUInt32();
				break;
			case 18u:
				if (achievementSnapshot_ == null)
				{
					AchievementSnapshot = new Snapshot();
				}
				input.ReadMessage(AchievementSnapshot);
				break;
			case 24u:
				HighestCompletedDifficultyDeprecated = input.ReadSInt32();
				break;
			case 32u:
				HasDemoSave = input.ReadBool();
				break;
			case 42u:
				if (avengerData_ == null)
				{
					AvengerData = new AvengerData();
				}
				input.ReadMessage(AvengerData);
				break;
			case 53u:
				Progress = input.ReadFloat();
				break;
			case 56u:
				HasBnetAccount = input.ReadBool();
				break;
			case 64u:
				LegacyLicenseBits = input.ReadUInt32();
				break;
			case 72u:
				LeaderboardHealAchievements = input.ReadUInt32();
				break;
			case 80u:
			case 82u:
				leaderboardHealConquests_.AddEntriesFrom(ref input, _repeated_leaderboardHealConquests_codec);
				break;
			case 90u:
				challengeRiftReward_.AddEntriesFrom(ref input, _repeated_challengeRiftReward_codec);
				break;
			case 96u:
				ChallengeRiftPersonalBestRiftNumber = input.ReadUInt32();
				break;
			case 106u:
				challengeRiftPersonalBest_.AddEntriesFrom(ref input, _repeated_challengeRiftPersonalBest_codec);
				break;
			case 112u:
				ConsoleCubeBaseSeed = input.ReadUInt32();
				break;
			case 120u:
				NfpDefaultTime = input.ReadInt32();
				break;
			case 128u:
				NfpGoblinTime = input.ReadInt32();
				break;
			}
		}
	}
}
