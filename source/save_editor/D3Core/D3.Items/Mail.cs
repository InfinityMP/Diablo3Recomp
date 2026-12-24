using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.OnlineService;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Items;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Mail : IMessage<Mail>, IMessage, IEquatable<Mail>, IDeepCloneable<Mail>, IBufferMessage
{
	private static readonly MessageParser<Mail> _parser = new MessageParser<Mail>(() => new Mail());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int AccountToFieldNumber = 1;

	private EntityId accountTo_;

	public const int AccountFromFieldNumber = 2;

	private EntityId accountFrom_;

	public const int MailIdFieldNumber = 3;

	private static readonly ulong MailIdDefaultValue = 0uL;

	private ulong mailId_;

	public const int TitleFieldNumber = 4;

	private static readonly string TitleDefaultValue = "";

	private string title_;

	public const int BodyFieldNumber = 5;

	private static readonly string BodyDefaultValue = "";

	private string body_;

	public const int StatusFieldNumber = 6;

	private static readonly uint StatusDefaultValue = 0u;

	private uint status_;

	public const int SendTimeFieldNumber = 7;

	private static readonly uint SendTimeDefaultValue = 0u;

	private uint sendTime_;

	public const int AttachmentsFieldNumber = 8;

	private MailAttachments attachments_;

	public const int PartitionIdFieldNumber = 9;

	private static readonly uint PartitionIdDefaultValue = 0u;

	private uint partitionId_;

	public const int SeasonCreatedFieldNumber = 10;

	private static readonly uint SeasonCreatedDefaultValue = 0u;

	private uint seasonCreated_;

	public const int ExpireAtFieldNumber = 11;

	private static readonly ulong ExpireAtDefaultValue = 0uL;

	private ulong expireAt_;

	public const int FlagsFieldNumber = 12;

	private static readonly uint FlagsDefaultValue = 0u;

	private uint flags_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Mail> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ItemsReflection.Descriptor.MessageTypes[9];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityId AccountTo
	{
		get
		{
			return accountTo_;
		}
		set
		{
			accountTo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityId AccountFrom
	{
		get
		{
			return accountFrom_;
		}
		set
		{
			accountFrom_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong MailId
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return mailId_;
			}
			return MailIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			mailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMailId => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Title
	{
		get
		{
			return title_ ?? TitleDefaultValue;
		}
		set
		{
			title_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTitle => title_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Body
	{
		get
		{
			return body_ ?? BodyDefaultValue;
		}
		set
		{
			body_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBody => body_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Status
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return status_;
			}
			return StatusDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			status_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStatus => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SendTime
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return sendTime_;
			}
			return SendTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			sendTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSendTime => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MailAttachments Attachments
	{
		get
		{
			return attachments_;
		}
		set
		{
			attachments_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PartitionId
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return partitionId_;
			}
			return PartitionIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			partitionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPartitionId => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SeasonCreated
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return seasonCreated_;
			}
			return SeasonCreatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			seasonCreated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSeasonCreated => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong ExpireAt
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return expireAt_;
			}
			return ExpireAtDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			expireAt_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasExpireAt => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Flags
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return flags_;
			}
			return FlagsDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			flags_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlags => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Mail()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Mail(Mail other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		accountTo_ = ((other.accountTo_ != null) ? other.accountTo_.Clone() : null);
		accountFrom_ = ((other.accountFrom_ != null) ? other.accountFrom_.Clone() : null);
		mailId_ = other.mailId_;
		title_ = other.title_;
		body_ = other.body_;
		status_ = other.status_;
		sendTime_ = other.sendTime_;
		attachments_ = ((other.attachments_ != null) ? other.attachments_.Clone() : null);
		partitionId_ = other.partitionId_;
		seasonCreated_ = other.seasonCreated_;
		expireAt_ = other.expireAt_;
		flags_ = other.flags_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Mail Clone()
	{
		return new Mail(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMailId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTitle()
	{
		title_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBody()
	{
		body_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStatus()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSendTime()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPartitionId()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSeasonCreated()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearExpireAt()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlags()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Mail);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Mail other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(AccountTo, other.AccountTo))
		{
			return false;
		}
		if (!object.Equals(AccountFrom, other.AccountFrom))
		{
			return false;
		}
		if (MailId != other.MailId)
		{
			return false;
		}
		if (Title != other.Title)
		{
			return false;
		}
		if (Body != other.Body)
		{
			return false;
		}
		if (Status != other.Status)
		{
			return false;
		}
		if (SendTime != other.SendTime)
		{
			return false;
		}
		if (!object.Equals(Attachments, other.Attachments))
		{
			return false;
		}
		if (PartitionId != other.PartitionId)
		{
			return false;
		}
		if (SeasonCreated != other.SeasonCreated)
		{
			return false;
		}
		if (ExpireAt != other.ExpireAt)
		{
			return false;
		}
		if (Flags != other.Flags)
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
		if (accountTo_ != null)
		{
			num ^= AccountTo.GetHashCode();
		}
		if (accountFrom_ != null)
		{
			num ^= AccountFrom.GetHashCode();
		}
		if (HasMailId)
		{
			num ^= MailId.GetHashCode();
		}
		if (HasTitle)
		{
			num ^= Title.GetHashCode();
		}
		if (HasBody)
		{
			num ^= Body.GetHashCode();
		}
		if (HasStatus)
		{
			num ^= Status.GetHashCode();
		}
		if (HasSendTime)
		{
			num ^= SendTime.GetHashCode();
		}
		if (attachments_ != null)
		{
			num ^= Attachments.GetHashCode();
		}
		if (HasPartitionId)
		{
			num ^= PartitionId.GetHashCode();
		}
		if (HasSeasonCreated)
		{
			num ^= SeasonCreated.GetHashCode();
		}
		if (HasExpireAt)
		{
			num ^= ExpireAt.GetHashCode();
		}
		if (HasFlags)
		{
			num ^= Flags.GetHashCode();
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
		if (accountTo_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(AccountTo);
		}
		if (accountFrom_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(AccountFrom);
		}
		if (HasMailId)
		{
			output.WriteRawTag(24);
			output.WriteUInt64(MailId);
		}
		if (HasTitle)
		{
			output.WriteRawTag(34);
			output.WriteString(Title);
		}
		if (HasBody)
		{
			output.WriteRawTag(42);
			output.WriteString(Body);
		}
		if (HasStatus)
		{
			output.WriteRawTag(48);
			output.WriteUInt32(Status);
		}
		if (HasSendTime)
		{
			output.WriteRawTag(56);
			output.WriteUInt32(SendTime);
		}
		if (attachments_ != null)
		{
			output.WriteRawTag(66);
			output.WriteMessage(Attachments);
		}
		if (HasPartitionId)
		{
			output.WriteRawTag(72);
			output.WriteUInt32(PartitionId);
		}
		if (HasSeasonCreated)
		{
			output.WriteRawTag(80);
			output.WriteUInt32(SeasonCreated);
		}
		if (HasExpireAt)
		{
			output.WriteRawTag(88);
			output.WriteUInt64(ExpireAt);
		}
		if (HasFlags)
		{
			output.WriteRawTag(96);
			output.WriteUInt32(Flags);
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
		if (accountTo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AccountTo);
		}
		if (accountFrom_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AccountFrom);
		}
		if (HasMailId)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MailId);
		}
		if (HasTitle)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Title);
		}
		if (HasBody)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Body);
		}
		if (HasStatus)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Status);
		}
		if (HasSendTime)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(SendTime);
		}
		if (attachments_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Attachments);
		}
		if (HasPartitionId)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PartitionId);
		}
		if (HasSeasonCreated)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(SeasonCreated);
		}
		if (HasExpireAt)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ExpireAt);
		}
		if (HasFlags)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Flags);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Mail other)
	{
		if (other == null)
		{
			return;
		}
		if (other.accountTo_ != null)
		{
			if (accountTo_ == null)
			{
				AccountTo = new EntityId();
			}
			AccountTo.MergeFrom(other.AccountTo);
		}
		if (other.accountFrom_ != null)
		{
			if (accountFrom_ == null)
			{
				AccountFrom = new EntityId();
			}
			AccountFrom.MergeFrom(other.AccountFrom);
		}
		if (other.HasMailId)
		{
			MailId = other.MailId;
		}
		if (other.HasTitle)
		{
			Title = other.Title;
		}
		if (other.HasBody)
		{
			Body = other.Body;
		}
		if (other.HasStatus)
		{
			Status = other.Status;
		}
		if (other.HasSendTime)
		{
			SendTime = other.SendTime;
		}
		if (other.attachments_ != null)
		{
			if (attachments_ == null)
			{
				Attachments = new MailAttachments();
			}
			Attachments.MergeFrom(other.Attachments);
		}
		if (other.HasPartitionId)
		{
			PartitionId = other.PartitionId;
		}
		if (other.HasSeasonCreated)
		{
			SeasonCreated = other.SeasonCreated;
		}
		if (other.HasExpireAt)
		{
			ExpireAt = other.ExpireAt;
		}
		if (other.HasFlags)
		{
			Flags = other.Flags;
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
			case 10u:
				if (accountTo_ == null)
				{
					AccountTo = new EntityId();
				}
				input.ReadMessage(AccountTo);
				break;
			case 18u:
				if (accountFrom_ == null)
				{
					AccountFrom = new EntityId();
				}
				input.ReadMessage(AccountFrom);
				break;
			case 24u:
				MailId = input.ReadUInt64();
				break;
			case 34u:
				Title = input.ReadString();
				break;
			case 42u:
				Body = input.ReadString();
				break;
			case 48u:
				Status = input.ReadUInt32();
				break;
			case 56u:
				SendTime = input.ReadUInt32();
				break;
			case 66u:
				if (attachments_ == null)
				{
					Attachments = new MailAttachments();
				}
				input.ReadMessage(Attachments);
				break;
			case 72u:
				PartitionId = input.ReadUInt32();
				break;
			case 80u:
				SeasonCreated = input.ReadUInt32();
				break;
			case 88u:
				ExpireAt = input.ReadUInt64();
				break;
			case 96u:
				Flags = input.ReadUInt32();
				break;
			}
		}
	}
}
