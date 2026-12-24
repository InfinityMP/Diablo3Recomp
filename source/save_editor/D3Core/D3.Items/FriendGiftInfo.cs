using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Text;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Items;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FriendGiftInfo : IMessage<FriendGiftInfo>, IMessage, IEquatable<FriendGiftInfo>, IDeepCloneable<FriendGiftInfo>, IBufferMessage
{
	private static readonly MessageParser<FriendGiftInfo> _parser = new MessageParser<FriendGiftInfo>(() => new FriendGiftInfo());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int IdFriendRecipientFieldNumber = 1;

	private static readonly ulong IdFriendRecipientDefaultValue = 0uL;

	private ulong idFriendRecipient_;

	public const int RecipientNameFieldNumber = 2;

	private static readonly string RecipientNameDefaultValue = Encoding.UTF8.GetString(Convert.FromBase64String("Tk9ORQ=="), 0, 4);

	private string recipientName_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FriendGiftInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ItemsReflection.Descriptor.MessageTypes[5];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong IdFriendRecipient
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return idFriendRecipient_;
			}
			return IdFriendRecipientDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			idFriendRecipient_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIdFriendRecipient => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string RecipientName
	{
		get
		{
			return recipientName_ ?? RecipientNameDefaultValue;
		}
		set
		{
			recipientName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRecipientName => recipientName_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FriendGiftInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FriendGiftInfo(FriendGiftInfo other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		idFriendRecipient_ = other.idFriendRecipient_;
		recipientName_ = other.recipientName_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FriendGiftInfo Clone()
	{
		return new FriendGiftInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIdFriendRecipient()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRecipientName()
	{
		recipientName_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FriendGiftInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FriendGiftInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IdFriendRecipient != other.IdFriendRecipient)
		{
			return false;
		}
		if (RecipientName != other.RecipientName)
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
		if (HasIdFriendRecipient)
		{
			num ^= IdFriendRecipient.GetHashCode();
		}
		if (HasRecipientName)
		{
			num ^= RecipientName.GetHashCode();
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
		if (HasIdFriendRecipient)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(IdFriendRecipient);
		}
		if (HasRecipientName)
		{
			output.WriteRawTag(18);
			output.WriteString(RecipientName);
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
		if (HasIdFriendRecipient)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IdFriendRecipient);
		}
		if (HasRecipientName)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RecipientName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FriendGiftInfo other)
	{
		if (other != null)
		{
			if (other.HasIdFriendRecipient)
			{
				IdFriendRecipient = other.IdFriendRecipient;
			}
			if (other.HasRecipientName)
			{
				RecipientName = other.RecipientName;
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
				IdFriendRecipient = input.ReadUInt64();
				break;
			case 18u:
				RecipientName = input.ReadString();
				break;
			}
		}
	}
}
