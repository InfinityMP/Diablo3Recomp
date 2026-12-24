using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.Profile;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace D3.Console;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Profile : IMessage<Profile>, IMessage, IEquatable<Profile>, IDeepCloneable<Profile>, IBufferMessage
{
	private static readonly MessageParser<Profile> _parser = new MessageParser<Profile>(() => new Profile());

	private UnknownFieldSet _unknownFields;

	public const int AccountProfileFieldNumber = 1;

	private AccountProfile accountProfile_;

	public const int FallenHeroesFieldNumber = 2;

	private static readonly FieldCodec<HeroInfo> _repeated_fallenHeroes_codec = FieldCodec.ForMessage(18u, HeroInfo.Parser);

	private readonly RepeatedField<HeroInfo> fallenHeroes_ = new RepeatedField<HeroInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Profile> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ConsoleReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AccountProfile AccountProfile
	{
		get
		{
			return accountProfile_;
		}
		set
		{
			accountProfile_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HeroInfo> FallenHeroes => fallenHeroes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Profile()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Profile(Profile other)
		: this()
	{
		accountProfile_ = ((other.accountProfile_ != null) ? other.accountProfile_.Clone() : null);
		fallenHeroes_ = other.fallenHeroes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Profile Clone()
	{
		return new Profile(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Profile);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Profile other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(AccountProfile, other.AccountProfile))
		{
			return false;
		}
		if (!fallenHeroes_.Equals(other.fallenHeroes_))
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
		if (accountProfile_ != null)
		{
			num ^= AccountProfile.GetHashCode();
		}
		num ^= fallenHeroes_.GetHashCode();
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
		if (accountProfile_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(AccountProfile);
		}
		fallenHeroes_.WriteTo(ref output, _repeated_fallenHeroes_codec);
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
		if (accountProfile_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AccountProfile);
		}
		num += fallenHeroes_.CalculateSize(_repeated_fallenHeroes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Profile other)
	{
		if (other == null)
		{
			return;
		}
		if (other.accountProfile_ != null)
		{
			if (accountProfile_ == null)
			{
				AccountProfile = new AccountProfile();
			}
			AccountProfile.MergeFrom(other.AccountProfile);
		}
		fallenHeroes_.Add(other.fallenHeroes_);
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
				if (accountProfile_ == null)
				{
					AccountProfile = new AccountProfile();
				}
				input.ReadMessage(AccountProfile);
				break;
			case 18u:
				fallenHeroes_.AddEntriesFrom(ref input, _repeated_fallenHeroes_codec);
				break;
			}
		}
	}
}
