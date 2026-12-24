using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.ChallengeRifts;
using D3.OnlineService;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Account;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Digest : IMessage<Digest>, IMessage, IEquatable<Digest>, IDeepCloneable<Digest>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum Flags
		{
			[OriginalName("HARDCORE_HERO_UNLOCKED_DEPRECATED")]
			HardcoreHeroUnlockedDeprecated = 1,
			[OriginalName("ADVENTURE_MODE_UNLOCKED_DEPRECATED")]
			AdventureModeUnlockedDeprecated,
			[OriginalName("PARAGON_100_VANILLA_FEAT")]
			Paragon100VanillaFeat,
			[OriginalName("MASTER_DIFFICULTY_UNLOCKED_DEPRECATED")]
			MasterDifficultyUnlockedDeprecated,
			[OriginalName("TORMENT_DIFFICULTY_UNLOCKED_DEPRECATED")]
			TormentDifficultyUnlockedDeprecated,
			[OriginalName("ADVENTURE_MODE_TUTORIAL_PLAYED")]
			AdventureModeTutorialPlayed,
			[OriginalName("HARDCORE_MASTER_DIFFICULTY_UNLOCKED_DEPRECATED")]
			HardcoreMasterDifficultyUnlockedDeprecated,
			[OriginalName("HARDCORE_TORMENT_DIFFICULTY_UNLOCKED_DEPRECATED")]
			HardcoreTormentDifficultyUnlockedDeprecated,
			[OriginalName("HARDCORE_ADVENTURE_MODE_UNLOCKED_DEPRECATED")]
			HardcoreAdventureModeUnlockedDeprecated,
			[OriginalName("TORMENT_DIFFICULTY_7_AND_OVER_UNLOCKED_DEPRECATED")]
			TormentDifficulty7AndOverUnlockedDeprecated,
			[OriginalName("HARDCORE_TORMENT_DIFFICULTY_7_AND_OVER_UNLOCKED_DEPRECATED")]
			HardcoreTormentDifficulty7AndOverUnlockedDeprecated,
			[OriginalName("BANNED")]
			Banned
		}
	}

	private static readonly MessageParser<Digest> _parser = new MessageParser<Digest>(() => new Digest());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int VersionFieldNumber = 1;

	private static readonly uint VersionDefaultValue = 0u;

	private uint version_;

	public const int LastPlayedHeroIdFieldNumber = 2;

	private EntityId lastPlayedHeroId_;

	public const int BannerConfigurationFieldNumber = 3;

	private BannerConfiguration bannerConfiguration_;

	public const int FlagsFieldNumber = 4;

	private static readonly uint FlagsDefaultValue = 0u;

	private uint flags_;

	public const int PvpCooldownFieldNumber = 5;

	private static readonly ulong PvpCooldownDefaultValue = 0uL;

	private ulong pvpCooldown_;

	public const int SeasonIdFieldNumber = 7;

	private static readonly uint SeasonIdDefaultValue = 0u;

	private uint seasonId_;

	public const int GuildIdFieldNumber = 8;

	private static readonly ulong GuildIdDefaultValue = 0uL;

	private ulong guildId_;

	public const int AltLevelsFieldNumber = 9;

	private static readonly FieldCodec<uint> _repeated_altLevels_codec = FieldCodec.ForUInt32(72u);

	private readonly RepeatedField<uint> altLevels_ = new RepeatedField<uint>();

	public const int StashTabsRewardedFromSeasonsFieldNumber = 10;

	private static readonly uint StashTabsRewardedFromSeasonsDefaultValue = 0u;

	private uint stashTabsRewardedFromSeasons_;

	public const int RebirthsUsedFieldNumber = 11;

	private static readonly uint RebirthsUsedDefaultValue = 0u;

	private uint rebirthsUsed_;

	public const int PatchVersionFieldNumber = 12;

	private static readonly string PatchVersionDefaultValue = "";

	private string patchVersion_;

	public const int ChallengeRiftAccountDataFieldNumber = 13;

	private AccountData challengeRiftAccountData_;

	public const int CompletedSoloRiftFieldNumber = 14;

	private static readonly bool CompletedSoloRiftDefaultValue = false;

	private bool completedSoloRift_;

	public const int LastPublishTimeFieldNumber = 15;

	private static readonly uint LastPublishTimeDefaultValue = 0u;

	private uint lastPublishTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Digest> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes[1];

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
	public EntityId LastPlayedHeroId
	{
		get
		{
			return lastPlayedHeroId_;
		}
		set
		{
			lastPlayedHeroId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BannerConfiguration BannerConfiguration
	{
		get
		{
			return bannerConfiguration_;
		}
		set
		{
			bannerConfiguration_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Flags
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return flags_;
			}
			return FlagsDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			flags_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlags => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong PvpCooldown
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return pvpCooldown_;
			}
			return PvpCooldownDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			pvpCooldown_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPvpCooldown => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SeasonId
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return seasonId_;
			}
			return SeasonIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			seasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSeasonId => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong GuildId
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return guildId_;
			}
			return GuildIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			guildId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGuildId => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AltLevels => altLevels_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint StashTabsRewardedFromSeasons
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return stashTabsRewardedFromSeasons_;
			}
			return StashTabsRewardedFromSeasonsDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			stashTabsRewardedFromSeasons_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStashTabsRewardedFromSeasons => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint RebirthsUsed
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return rebirthsUsed_;
			}
			return RebirthsUsedDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			rebirthsUsed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRebirthsUsed => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PatchVersion
	{
		get
		{
			return patchVersion_ ?? PatchVersionDefaultValue;
		}
		set
		{
			patchVersion_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPatchVersion => patchVersion_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccountData ChallengeRiftAccountData
	{
		get
		{
			return challengeRiftAccountData_;
		}
		set
		{
			challengeRiftAccountData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CompletedSoloRift
	{
		get
		{
			if ((_hasBits0 & 0x80) != 0)
			{
				return completedSoloRift_;
			}
			return CompletedSoloRiftDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			completedSoloRift_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCompletedSoloRift => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LastPublishTime
	{
		get
		{
			if ((_hasBits0 & 0x100) != 0)
			{
				return lastPublishTime_;
			}
			return LastPublishTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			lastPublishTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastPublishTime => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Digest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Digest(Digest other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		version_ = other.version_;
		lastPlayedHeroId_ = ((other.lastPlayedHeroId_ != null) ? other.lastPlayedHeroId_.Clone() : null);
		bannerConfiguration_ = ((other.bannerConfiguration_ != null) ? other.bannerConfiguration_.Clone() : null);
		flags_ = other.flags_;
		pvpCooldown_ = other.pvpCooldown_;
		seasonId_ = other.seasonId_;
		guildId_ = other.guildId_;
		altLevels_ = other.altLevels_.Clone();
		stashTabsRewardedFromSeasons_ = other.stashTabsRewardedFromSeasons_;
		rebirthsUsed_ = other.rebirthsUsed_;
		patchVersion_ = other.patchVersion_;
		challengeRiftAccountData_ = ((other.challengeRiftAccountData_ != null) ? other.challengeRiftAccountData_.Clone() : null);
		completedSoloRift_ = other.completedSoloRift_;
		lastPublishTime_ = other.lastPublishTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Digest Clone()
	{
		return new Digest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVersion()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlags()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPvpCooldown()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSeasonId()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGuildId()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStashTabsRewardedFromSeasons()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRebirthsUsed()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPatchVersion()
	{
		patchVersion_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCompletedSoloRift()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastPublishTime()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Digest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Digest other)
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
		if (!object.Equals(LastPlayedHeroId, other.LastPlayedHeroId))
		{
			return false;
		}
		if (!object.Equals(BannerConfiguration, other.BannerConfiguration))
		{
			return false;
		}
		if (Flags != other.Flags)
		{
			return false;
		}
		if (PvpCooldown != other.PvpCooldown)
		{
			return false;
		}
		if (SeasonId != other.SeasonId)
		{
			return false;
		}
		if (GuildId != other.GuildId)
		{
			return false;
		}
		if (!altLevels_.Equals(other.altLevels_))
		{
			return false;
		}
		if (StashTabsRewardedFromSeasons != other.StashTabsRewardedFromSeasons)
		{
			return false;
		}
		if (RebirthsUsed != other.RebirthsUsed)
		{
			return false;
		}
		if (PatchVersion != other.PatchVersion)
		{
			return false;
		}
		if (!object.Equals(ChallengeRiftAccountData, other.ChallengeRiftAccountData))
		{
			return false;
		}
		if (CompletedSoloRift != other.CompletedSoloRift)
		{
			return false;
		}
		if (LastPublishTime != other.LastPublishTime)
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
		if (lastPlayedHeroId_ != null)
		{
			num ^= LastPlayedHeroId.GetHashCode();
		}
		if (bannerConfiguration_ != null)
		{
			num ^= BannerConfiguration.GetHashCode();
		}
		if (HasFlags)
		{
			num ^= Flags.GetHashCode();
		}
		if (HasPvpCooldown)
		{
			num ^= PvpCooldown.GetHashCode();
		}
		if (HasSeasonId)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (HasGuildId)
		{
			num ^= GuildId.GetHashCode();
		}
		num ^= altLevels_.GetHashCode();
		if (HasStashTabsRewardedFromSeasons)
		{
			num ^= StashTabsRewardedFromSeasons.GetHashCode();
		}
		if (HasRebirthsUsed)
		{
			num ^= RebirthsUsed.GetHashCode();
		}
		if (HasPatchVersion)
		{
			num ^= PatchVersion.GetHashCode();
		}
		if (challengeRiftAccountData_ != null)
		{
			num ^= ChallengeRiftAccountData.GetHashCode();
		}
		if (HasCompletedSoloRift)
		{
			num ^= CompletedSoloRift.GetHashCode();
		}
		if (HasLastPublishTime)
		{
			num ^= LastPublishTime.GetHashCode();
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
		if (lastPlayedHeroId_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(LastPlayedHeroId);
		}
		if (bannerConfiguration_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(BannerConfiguration);
		}
		if (HasFlags)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(Flags);
		}
		if (HasPvpCooldown)
		{
			output.WriteRawTag(40);
			output.WriteUInt64(PvpCooldown);
		}
		if (HasSeasonId)
		{
			output.WriteRawTag(56);
			output.WriteUInt32(SeasonId);
		}
		if (HasGuildId)
		{
			output.WriteRawTag(64);
			output.WriteUInt64(GuildId);
		}
		altLevels_.WriteTo(ref output, _repeated_altLevels_codec);
		if (HasStashTabsRewardedFromSeasons)
		{
			output.WriteRawTag(80);
			output.WriteUInt32(StashTabsRewardedFromSeasons);
		}
		if (HasRebirthsUsed)
		{
			output.WriteRawTag(88);
			output.WriteUInt32(RebirthsUsed);
		}
		if (HasPatchVersion)
		{
			output.WriteRawTag(98);
			output.WriteString(PatchVersion);
		}
		if (challengeRiftAccountData_ != null)
		{
			output.WriteRawTag(106);
			output.WriteMessage(ChallengeRiftAccountData);
		}
		if (HasCompletedSoloRift)
		{
			output.WriteRawTag(112);
			output.WriteBool(CompletedSoloRift);
		}
		if (HasLastPublishTime)
		{
			output.WriteRawTag(120);
			output.WriteUInt32(LastPublishTime);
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
		if (lastPlayedHeroId_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LastPlayedHeroId);
		}
		if (bannerConfiguration_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BannerConfiguration);
		}
		if (HasFlags)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Flags);
		}
		if (HasPvpCooldown)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(PvpCooldown);
		}
		if (HasSeasonId)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(SeasonId);
		}
		if (HasGuildId)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GuildId);
		}
		num += altLevels_.CalculateSize(_repeated_altLevels_codec);
		if (HasStashTabsRewardedFromSeasons)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(StashTabsRewardedFromSeasons);
		}
		if (HasRebirthsUsed)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(RebirthsUsed);
		}
		if (HasPatchVersion)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PatchVersion);
		}
		if (challengeRiftAccountData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChallengeRiftAccountData);
		}
		if (HasCompletedSoloRift)
		{
			num += 2;
		}
		if (HasLastPublishTime)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LastPublishTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Digest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasVersion)
		{
			Version = other.Version;
		}
		if (other.lastPlayedHeroId_ != null)
		{
			if (lastPlayedHeroId_ == null)
			{
				LastPlayedHeroId = new EntityId();
			}
			LastPlayedHeroId.MergeFrom(other.LastPlayedHeroId);
		}
		if (other.bannerConfiguration_ != null)
		{
			if (bannerConfiguration_ == null)
			{
				BannerConfiguration = new BannerConfiguration();
			}
			BannerConfiguration.MergeFrom(other.BannerConfiguration);
		}
		if (other.HasFlags)
		{
			Flags = other.Flags;
		}
		if (other.HasPvpCooldown)
		{
			PvpCooldown = other.PvpCooldown;
		}
		if (other.HasSeasonId)
		{
			SeasonId = other.SeasonId;
		}
		if (other.HasGuildId)
		{
			GuildId = other.GuildId;
		}
		altLevels_.Add(other.altLevels_);
		if (other.HasStashTabsRewardedFromSeasons)
		{
			StashTabsRewardedFromSeasons = other.StashTabsRewardedFromSeasons;
		}
		if (other.HasRebirthsUsed)
		{
			RebirthsUsed = other.RebirthsUsed;
		}
		if (other.HasPatchVersion)
		{
			PatchVersion = other.PatchVersion;
		}
		if (other.challengeRiftAccountData_ != null)
		{
			if (challengeRiftAccountData_ == null)
			{
				ChallengeRiftAccountData = new AccountData();
			}
			ChallengeRiftAccountData.MergeFrom(other.ChallengeRiftAccountData);
		}
		if (other.HasCompletedSoloRift)
		{
			CompletedSoloRift = other.CompletedSoloRift;
		}
		if (other.HasLastPublishTime)
		{
			LastPublishTime = other.LastPublishTime;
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
				if (lastPlayedHeroId_ == null)
				{
					LastPlayedHeroId = new EntityId();
				}
				input.ReadMessage(LastPlayedHeroId);
				break;
			case 26u:
				if (bannerConfiguration_ == null)
				{
					BannerConfiguration = new BannerConfiguration();
				}
				input.ReadMessage(BannerConfiguration);
				break;
			case 32u:
				Flags = input.ReadUInt32();
				break;
			case 40u:
				PvpCooldown = input.ReadUInt64();
				break;
			case 56u:
				SeasonId = input.ReadUInt32();
				break;
			case 64u:
				GuildId = input.ReadUInt64();
				break;
			case 72u:
			case 74u:
				altLevels_.AddEntriesFrom(ref input, _repeated_altLevels_codec);
				break;
			case 80u:
				StashTabsRewardedFromSeasons = input.ReadUInt32();
				break;
			case 88u:
				RebirthsUsed = input.ReadUInt32();
				break;
			case 98u:
				PatchVersion = input.ReadString();
				break;
			case 106u:
				if (challengeRiftAccountData_ == null)
				{
					ChallengeRiftAccountData = new AccountData();
				}
				input.ReadMessage(ChallengeRiftAccountData);
				break;
			case 112u:
				CompletedSoloRift = input.ReadBool();
				break;
			case 120u:
				LastPublishTime = input.ReadUInt32();
				break;
			}
		}
	}
}
