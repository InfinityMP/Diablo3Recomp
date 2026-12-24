using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.OnlineService;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Achievements;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class AchievementAwardedNotification : IMessage<AchievementAwardedNotification>, IMessage, IEquatable<AchievementAwardedNotification>, IDeepCloneable<AchievementAwardedNotification>, IBufferMessage
{
	private static readonly MessageParser<AchievementAwardedNotification> _parser = new MessageParser<AchievementAwardedNotification>(() => new AchievementAwardedNotification());

	private UnknownFieldSet _unknownFields;

	public const int GameAccountIdFieldNumber = 1;

	private GameAccountHandle gameAccountId_;

	public const int AchievementIdsFieldNumber = 2;

	private static readonly FieldCodec<ulong> _repeated_achievementIds_codec = FieldCodec.ForUInt64(16u);

	private readonly RepeatedField<ulong> achievementIds_ = new RepeatedField<ulong>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AchievementAwardedNotification> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AchievementsReflection.Descriptor.MessageTypes[5];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameAccountHandle GameAccountId
	{
		get
		{
			return gameAccountId_;
		}
		set
		{
			gameAccountId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> AchievementIds => achievementIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementAwardedNotification()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementAwardedNotification(AchievementAwardedNotification other)
		: this()
	{
		gameAccountId_ = ((other.gameAccountId_ != null) ? other.gameAccountId_.Clone() : null);
		achievementIds_ = other.achievementIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementAwardedNotification Clone()
	{
		return new AchievementAwardedNotification(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AchievementAwardedNotification);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AchievementAwardedNotification other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(GameAccountId, other.GameAccountId))
		{
			return false;
		}
		if (!achievementIds_.Equals(other.achievementIds_))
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
		if (gameAccountId_ != null)
		{
			num ^= GameAccountId.GetHashCode();
		}
		num ^= achievementIds_.GetHashCode();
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
		if (gameAccountId_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(GameAccountId);
		}
		achievementIds_.WriteTo(ref output, _repeated_achievementIds_codec);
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
		if (gameAccountId_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GameAccountId);
		}
		num += achievementIds_.CalculateSize(_repeated_achievementIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AchievementAwardedNotification other)
	{
		if (other == null)
		{
			return;
		}
		if (other.gameAccountId_ != null)
		{
			if (gameAccountId_ == null)
			{
				GameAccountId = new GameAccountHandle();
			}
			GameAccountId.MergeFrom(other.GameAccountId);
		}
		achievementIds_.Add(other.achievementIds_);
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
				if (gameAccountId_ == null)
				{
					GameAccountId = new GameAccountHandle();
				}
				input.ReadMessage(GameAccountId);
				break;
			case 16u:
			case 18u:
				achievementIds_.AddEntriesFrom(ref input, _repeated_achievementIds_codec);
				break;
			}
		}
	}
}
