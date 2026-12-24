using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Account;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class AvengerData : IMessage<AvengerData>, IMessage, IEquatable<AvengerData>, IDeepCloneable<AvengerData>, IBufferMessage
{
	private static readonly MessageParser<AvengerData> _parser = new MessageParser<AvengerData>(() => new AvengerData());

	private UnknownFieldSet _unknownFields;

	public const int DeprecatedAvengerHardcoreFieldNumber = 1;

	private Avenger deprecatedAvengerHardcore_;

	public const int AvengerSoloFieldNumber = 2;

	private Avenger avengerSolo_;

	public const int AvengerFriendsFieldNumber = 3;

	private Avenger avengerFriends_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AvengerData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AccountReflection.Descriptor.MessageTypes[9];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Avenger DeprecatedAvengerHardcore
	{
		get
		{
			return deprecatedAvengerHardcore_;
		}
		set
		{
			deprecatedAvengerHardcore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Avenger AvengerSolo
	{
		get
		{
			return avengerSolo_;
		}
		set
		{
			avengerSolo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Avenger AvengerFriends
	{
		get
		{
			return avengerFriends_;
		}
		set
		{
			avengerFriends_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvengerData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvengerData(AvengerData other)
		: this()
	{
		deprecatedAvengerHardcore_ = ((other.deprecatedAvengerHardcore_ != null) ? other.deprecatedAvengerHardcore_.Clone() : null);
		avengerSolo_ = ((other.avengerSolo_ != null) ? other.avengerSolo_.Clone() : null);
		avengerFriends_ = ((other.avengerFriends_ != null) ? other.avengerFriends_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvengerData Clone()
	{
		return new AvengerData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AvengerData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AvengerData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(DeprecatedAvengerHardcore, other.DeprecatedAvengerHardcore))
		{
			return false;
		}
		if (!object.Equals(AvengerSolo, other.AvengerSolo))
		{
			return false;
		}
		if (!object.Equals(AvengerFriends, other.AvengerFriends))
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
		if (deprecatedAvengerHardcore_ != null)
		{
			num ^= DeprecatedAvengerHardcore.GetHashCode();
		}
		if (avengerSolo_ != null)
		{
			num ^= AvengerSolo.GetHashCode();
		}
		if (avengerFriends_ != null)
		{
			num ^= AvengerFriends.GetHashCode();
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
		if (deprecatedAvengerHardcore_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(DeprecatedAvengerHardcore);
		}
		if (avengerSolo_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(AvengerSolo);
		}
		if (avengerFriends_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(AvengerFriends);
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
		if (deprecatedAvengerHardcore_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DeprecatedAvengerHardcore);
		}
		if (avengerSolo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AvengerSolo);
		}
		if (avengerFriends_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AvengerFriends);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AvengerData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.deprecatedAvengerHardcore_ != null)
		{
			if (deprecatedAvengerHardcore_ == null)
			{
				DeprecatedAvengerHardcore = new Avenger();
			}
			DeprecatedAvengerHardcore.MergeFrom(other.DeprecatedAvengerHardcore);
		}
		if (other.avengerSolo_ != null)
		{
			if (avengerSolo_ == null)
			{
				AvengerSolo = new Avenger();
			}
			AvengerSolo.MergeFrom(other.AvengerSolo);
		}
		if (other.avengerFriends_ != null)
		{
			if (avengerFriends_ == null)
			{
				AvengerFriends = new Avenger();
			}
			AvengerFriends.MergeFrom(other.AvengerFriends);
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
				if (deprecatedAvengerHardcore_ == null)
				{
					DeprecatedAvengerHardcore = new Avenger();
				}
				input.ReadMessage(DeprecatedAvengerHardcore);
				break;
			case 18u:
				if (avengerSolo_ == null)
				{
					AvengerSolo = new Avenger();
				}
				input.ReadMessage(AvengerSolo);
				break;
			case 26u:
				if (avengerFriends_ == null)
				{
					AvengerFriends = new Avenger();
				}
				input.ReadMessage(AvengerFriends);
				break;
			}
		}
	}
}
