using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.Hero;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.ChallengeRifts;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class AccountData : IMessage<AccountData>, IMessage, IEquatable<AccountData>, IDeepCloneable<AccountData>, IBufferMessage
{
	private static readonly MessageParser<AccountData> _parser = new MessageParser<AccountData>(() => new AccountData());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int LastChallengeRewardEarnedFieldNumber = 1;

	private static readonly uint LastChallengeRewardEarnedDefaultValue = 0u;

	private uint lastChallengeRewardEarned_;

	public const int LastChallengeTriedFieldNumber = 2;

	private static readonly uint LastChallengeTriedDefaultValue = 0u;

	private uint lastChallengeTried_;

	public const int SavedConversationsFieldNumber = 3;

	private SavedConversations savedConversations_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AccountData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ChallengeRiftsReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LastChallengeRewardEarned
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return lastChallengeRewardEarned_;
			}
			return LastChallengeRewardEarnedDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			lastChallengeRewardEarned_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastChallengeRewardEarned => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LastChallengeTried
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return lastChallengeTried_;
			}
			return LastChallengeTriedDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			lastChallengeTried_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastChallengeTried => (_hasBits0 & 2) != 0;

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
	public AccountData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccountData(AccountData other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		lastChallengeRewardEarned_ = other.lastChallengeRewardEarned_;
		lastChallengeTried_ = other.lastChallengeTried_;
		savedConversations_ = ((other.savedConversations_ != null) ? other.savedConversations_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccountData Clone()
	{
		return new AccountData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastChallengeRewardEarned()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastChallengeTried()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AccountData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AccountData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LastChallengeRewardEarned != other.LastChallengeRewardEarned)
		{
			return false;
		}
		if (LastChallengeTried != other.LastChallengeTried)
		{
			return false;
		}
		if (!object.Equals(SavedConversations, other.SavedConversations))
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
		if (HasLastChallengeRewardEarned)
		{
			num ^= LastChallengeRewardEarned.GetHashCode();
		}
		if (HasLastChallengeTried)
		{
			num ^= LastChallengeTried.GetHashCode();
		}
		if (savedConversations_ != null)
		{
			num ^= SavedConversations.GetHashCode();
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
		if (HasLastChallengeRewardEarned)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(LastChallengeRewardEarned);
		}
		if (HasLastChallengeTried)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(LastChallengeTried);
		}
		if (savedConversations_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(SavedConversations);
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
		if (HasLastChallengeRewardEarned)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LastChallengeRewardEarned);
		}
		if (HasLastChallengeTried)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LastChallengeTried);
		}
		if (savedConversations_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SavedConversations);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AccountData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasLastChallengeRewardEarned)
		{
			LastChallengeRewardEarned = other.LastChallengeRewardEarned;
		}
		if (other.HasLastChallengeTried)
		{
			LastChallengeTried = other.LastChallengeTried;
		}
		if (other.savedConversations_ != null)
		{
			if (savedConversations_ == null)
			{
				SavedConversations = new SavedConversations();
			}
			SavedConversations.MergeFrom(other.SavedConversations);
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
				LastChallengeRewardEarned = input.ReadUInt32();
				break;
			case 16u:
				LastChallengeTried = input.ReadUInt32();
				break;
			case 26u:
				if (savedConversations_ == null)
				{
					SavedConversations = new SavedConversations();
				}
				input.ReadMessage(SavedConversations);
				break;
			}
		}
	}
}
