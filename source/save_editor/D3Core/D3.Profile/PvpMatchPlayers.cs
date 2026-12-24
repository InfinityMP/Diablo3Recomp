using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Profile;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class PvpMatchPlayers : IMessage<PvpMatchPlayers>, IMessage, IEquatable<PvpMatchPlayers>, IDeepCloneable<PvpMatchPlayers>, IBufferMessage
{
	private static readonly MessageParser<PvpMatchPlayers> _parser = new MessageParser<PvpMatchPlayers>(() => new PvpMatchPlayers());

	private UnknownFieldSet _unknownFields;

	public const int Team0FieldNumber = 1;

	private static readonly FieldCodec<PvpMatchPlayer> _repeated_team0_codec = FieldCodec.ForMessage(10u, PvpMatchPlayer.Parser);

	private readonly RepeatedField<PvpMatchPlayer> team0_ = new RepeatedField<PvpMatchPlayer>();

	public const int Team1FieldNumber = 2;

	private static readonly FieldCodec<PvpMatchPlayer> _repeated_team1_codec = FieldCodec.ForMessage(18u, PvpMatchPlayer.Parser);

	private readonly RepeatedField<PvpMatchPlayer> team1_ = new RepeatedField<PvpMatchPlayer>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PvpMatchPlayers> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[13];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PvpMatchPlayer> Team0 => team0_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PvpMatchPlayer> Team1 => team1_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PvpMatchPlayers()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PvpMatchPlayers(PvpMatchPlayers other)
		: this()
	{
		team0_ = other.team0_.Clone();
		team1_ = other.team1_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PvpMatchPlayers Clone()
	{
		return new PvpMatchPlayers(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PvpMatchPlayers);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PvpMatchPlayers other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!team0_.Equals(other.team0_))
		{
			return false;
		}
		if (!team1_.Equals(other.team1_))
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
		num ^= team0_.GetHashCode();
		num ^= team1_.GetHashCode();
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
		team0_.WriteTo(ref output, _repeated_team0_codec);
		team1_.WriteTo(ref output, _repeated_team1_codec);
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
		num += team0_.CalculateSize(_repeated_team0_codec);
		num += team1_.CalculateSize(_repeated_team1_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PvpMatchPlayers other)
	{
		if (other != null)
		{
			team0_.Add(other.team0_);
			team1_.Add(other.team1_);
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
			case 10u:
				team0_.AddEntriesFrom(ref input, _repeated_team0_codec);
				break;
			case 18u:
				team1_.AddEntriesFrom(ref input, _repeated_team1_codec);
				break;
			}
		}
	}
}
