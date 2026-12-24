using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Profile;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ClassInfo : IMessage<ClassInfo>, IMessage, IEquatable<ClassInfo>, IDeepCloneable<ClassInfo>, IBufferMessage
{
	private static readonly MessageParser<ClassInfo> _parser = new MessageParser<ClassInfo>(() => new ClassInfo());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int PlaytimeFieldNumber = 1;

	private static readonly ulong PlaytimeDefaultValue = 0uL;

	private ulong playtime_;

	public const int HighestLevelFieldNumber = 2;

	private static readonly uint HighestLevelDefaultValue = 0u;

	private uint highestLevel_;

	public const int DeprecatedHighestDifficultyFieldNumber = 3;

	private static readonly uint DeprecatedHighestDifficultyDefaultValue = 0u;

	private uint deprecatedHighestDifficulty_;

	public const int PvpGamesFieldNumber = 4;

	private static readonly uint PvpGamesDefaultValue = 0u;

	private uint pvpGames_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ClassInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong Playtime
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return playtime_;
			}
			return PlaytimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			playtime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPlaytime => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HighestLevel
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return highestLevel_;
			}
			return HighestLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			highestLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighestLevel => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DeprecatedHighestDifficulty
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return deprecatedHighestDifficulty_;
			}
			return DeprecatedHighestDifficultyDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			deprecatedHighestDifficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecatedHighestDifficulty => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PvpGames
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return pvpGames_;
			}
			return PvpGamesDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			pvpGames_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPvpGames => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClassInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClassInfo(ClassInfo other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		playtime_ = other.playtime_;
		highestLevel_ = other.highestLevel_;
		deprecatedHighestDifficulty_ = other.deprecatedHighestDifficulty_;
		pvpGames_ = other.pvpGames_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClassInfo Clone()
	{
		return new ClassInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPlaytime()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighestLevel()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecatedHighestDifficulty()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPvpGames()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ClassInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ClassInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Playtime != other.Playtime)
		{
			return false;
		}
		if (HighestLevel != other.HighestLevel)
		{
			return false;
		}
		if (DeprecatedHighestDifficulty != other.DeprecatedHighestDifficulty)
		{
			return false;
		}
		if (PvpGames != other.PvpGames)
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
		if (HasPlaytime)
		{
			num ^= Playtime.GetHashCode();
		}
		if (HasHighestLevel)
		{
			num ^= HighestLevel.GetHashCode();
		}
		if (HasDeprecatedHighestDifficulty)
		{
			num ^= DeprecatedHighestDifficulty.GetHashCode();
		}
		if (HasPvpGames)
		{
			num ^= PvpGames.GetHashCode();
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
		if (HasPlaytime)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(Playtime);
		}
		if (HasHighestLevel)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(HighestLevel);
		}
		if (HasDeprecatedHighestDifficulty)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(DeprecatedHighestDifficulty);
		}
		if (HasPvpGames)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(PvpGames);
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
		if (HasPlaytime)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Playtime);
		}
		if (HasHighestLevel)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HighestLevel);
		}
		if (HasDeprecatedHighestDifficulty)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DeprecatedHighestDifficulty);
		}
		if (HasPvpGames)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PvpGames);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ClassInfo other)
	{
		if (other != null)
		{
			if (other.HasPlaytime)
			{
				Playtime = other.Playtime;
			}
			if (other.HasHighestLevel)
			{
				HighestLevel = other.HighestLevel;
			}
			if (other.HasDeprecatedHighestDifficulty)
			{
				DeprecatedHighestDifficulty = other.DeprecatedHighestDifficulty;
			}
			if (other.HasPvpGames)
			{
				PvpGames = other.PvpGames;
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
				Playtime = input.ReadUInt64();
				break;
			case 16u:
				HighestLevel = input.ReadUInt32();
				break;
			case 24u:
				DeprecatedHighestDifficulty = input.ReadUInt32();
				break;
			case 32u:
				PvpGames = input.ReadUInt32();
				break;
			}
		}
	}
}
