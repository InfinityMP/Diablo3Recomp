using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Achievements;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class DBAchievement : IMessage<DBAchievement>, IMessage, IEquatable<DBAchievement>, IDeepCloneable<DBAchievement>, IBufferMessage
{
	private static readonly MessageParser<DBAchievement> _parser = new MessageParser<DBAchievement>(() => new DBAchievement());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int AchievementFieldNumber = 1;

	private static readonly uint AchievementDefaultValue = 0u;

	private uint achievement_;

	public const int CompletionFieldNumber = 2;

	private static readonly uint CompletionDefaultValue = 0u;

	private uint completion_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DBAchievement> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AchievementsReflection.Descriptor.MessageTypes[6];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Achievement
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return achievement_;
			}
			return AchievementDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			achievement_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAchievement => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Completion
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return completion_;
			}
			return CompletionDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			completion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCompletion => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DBAchievement()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DBAchievement(DBAchievement other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		achievement_ = other.achievement_;
		completion_ = other.completion_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DBAchievement Clone()
	{
		return new DBAchievement(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAchievement()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCompletion()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DBAchievement);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DBAchievement other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Achievement != other.Achievement)
		{
			return false;
		}
		if (Completion != other.Completion)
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
		if (HasAchievement)
		{
			num ^= Achievement.GetHashCode();
		}
		if (HasCompletion)
		{
			num ^= Completion.GetHashCode();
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
		if (HasAchievement)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(Achievement);
		}
		if (HasCompletion)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(Completion);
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
		if (HasAchievement)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Achievement);
		}
		if (HasCompletion)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Completion);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DBAchievement other)
	{
		if (other != null)
		{
			if (other.HasAchievement)
			{
				Achievement = other.Achievement;
			}
			if (other.HasCompletion)
			{
				Completion = other.Completion;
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
				Achievement = input.ReadUInt32();
				break;
			case 16u:
				Completion = input.ReadUInt32();
				break;
			}
		}
	}
}
