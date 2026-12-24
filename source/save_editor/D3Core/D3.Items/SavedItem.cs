using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using D3.OnlineService;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.Items;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class SavedItem : IMessage<SavedItem>, IMessage, IEquatable<SavedItem>, IDeepCloneable<SavedItem>, IBufferMessage
{
	private static readonly MessageParser<SavedItem> _parser = new MessageParser<SavedItem>(() => new SavedItem());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int IdFieldNumber = 1;

	private ItemId id_;

	public const int OwnerEntityIdFieldNumber = 2;

	private EntityId ownerEntityId_;

	public const int SocketIdFieldNumber = 3;

	private ItemId socketId_;

	public const int HirelingClassFieldNumber = 4;

	private static readonly int HirelingClassDefaultValue = 0;

	private int hirelingClass_;

	public const int ItemSlotFieldNumber = 5;

	private static readonly int ItemSlotDefaultValue = 0;

	private int itemSlot_;

	public const int SquareIndexFieldNumber = 6;

	private static readonly int SquareIndexDefaultValue = 0;

	private int squareIndex_;

	public const int UsedSocketCountFieldNumber = 7;

	private static readonly uint UsedSocketCountDefaultValue = 0u;

	private uint usedSocketCount_;

	public const int GeneratorFieldNumber = 8;

	private Generator generator_;

	public const int FriendGiftInfoFieldNumber = 9;

	private FriendGiftInfo friendGiftInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SavedItem> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ItemsReflection.Descriptor.MessageTypes[6];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemId Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityId OwnerEntityId
	{
		get
		{
			return ownerEntityId_;
		}
		set
		{
			ownerEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemId SocketId
	{
		get
		{
			return socketId_;
		}
		set
		{
			socketId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HirelingClass
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return hirelingClass_;
			}
			return HirelingClassDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			hirelingClass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHirelingClass => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemSlot
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return itemSlot_;
			}
			return ItemSlotDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			itemSlot_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasItemSlot => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SquareIndex
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return squareIndex_;
			}
			return SquareIndexDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			squareIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSquareIndex => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint UsedSocketCount
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return usedSocketCount_;
			}
			return UsedSocketCountDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			usedSocketCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUsedSocketCount => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Generator Generator
	{
		get
		{
			return generator_;
		}
		set
		{
			generator_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FriendGiftInfo FriendGiftInfo
	{
		get
		{
			return friendGiftInfo_;
		}
		set
		{
			friendGiftInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedItem()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedItem(SavedItem other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		id_ = ((other.id_ != null) ? other.id_.Clone() : null);
		ownerEntityId_ = ((other.ownerEntityId_ != null) ? other.ownerEntityId_.Clone() : null);
		socketId_ = ((other.socketId_ != null) ? other.socketId_.Clone() : null);
		hirelingClass_ = other.hirelingClass_;
		itemSlot_ = other.itemSlot_;
		squareIndex_ = other.squareIndex_;
		usedSocketCount_ = other.usedSocketCount_;
		generator_ = ((other.generator_ != null) ? other.generator_.Clone() : null);
		friendGiftInfo_ = ((other.friendGiftInfo_ != null) ? other.friendGiftInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SavedItem Clone()
	{
		return new SavedItem(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHirelingClass()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearItemSlot()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSquareIndex()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUsedSocketCount()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SavedItem);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SavedItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Id, other.Id))
		{
			return false;
		}
		if (!object.Equals(OwnerEntityId, other.OwnerEntityId))
		{
			return false;
		}
		if (!object.Equals(SocketId, other.SocketId))
		{
			return false;
		}
		if (HirelingClass != other.HirelingClass)
		{
			return false;
		}
		if (ItemSlot != other.ItemSlot)
		{
			return false;
		}
		if (SquareIndex != other.SquareIndex)
		{
			return false;
		}
		if (UsedSocketCount != other.UsedSocketCount)
		{
			return false;
		}
		if (!object.Equals(Generator, other.Generator))
		{
			return false;
		}
		if (!object.Equals(FriendGiftInfo, other.FriendGiftInfo))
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
		if (id_ != null)
		{
			num ^= Id.GetHashCode();
		}
		if (ownerEntityId_ != null)
		{
			num ^= OwnerEntityId.GetHashCode();
		}
		if (socketId_ != null)
		{
			num ^= SocketId.GetHashCode();
		}
		if (HasHirelingClass)
		{
			num ^= HirelingClass.GetHashCode();
		}
		if (HasItemSlot)
		{
			num ^= ItemSlot.GetHashCode();
		}
		if (HasSquareIndex)
		{
			num ^= SquareIndex.GetHashCode();
		}
		if (HasUsedSocketCount)
		{
			num ^= UsedSocketCount.GetHashCode();
		}
		if (generator_ != null)
		{
			num ^= Generator.GetHashCode();
		}
		if (friendGiftInfo_ != null)
		{
			num ^= FriendGiftInfo.GetHashCode();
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
		if (id_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Id);
		}
		if (ownerEntityId_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(OwnerEntityId);
		}
		if (socketId_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(SocketId);
		}
		if (HasHirelingClass)
		{
			output.WriteRawTag(32);
			output.WriteSInt32(HirelingClass);
		}
		if (HasItemSlot)
		{
			output.WriteRawTag(40);
			output.WriteSInt32(ItemSlot);
		}
		if (HasSquareIndex)
		{
			output.WriteRawTag(48);
			output.WriteSInt32(SquareIndex);
		}
		if (HasUsedSocketCount)
		{
			output.WriteRawTag(56);
			output.WriteUInt32(UsedSocketCount);
		}
		if (generator_ != null)
		{
			output.WriteRawTag(66);
			output.WriteMessage(Generator);
		}
		if (friendGiftInfo_ != null)
		{
			output.WriteRawTag(74);
			output.WriteMessage(FriendGiftInfo);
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
		if (id_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Id);
		}
		if (ownerEntityId_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OwnerEntityId);
		}
		if (socketId_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SocketId);
		}
		if (HasHirelingClass)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(HirelingClass);
		}
		if (HasItemSlot)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(ItemSlot);
		}
		if (HasSquareIndex)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(SquareIndex);
		}
		if (HasUsedSocketCount)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UsedSocketCount);
		}
		if (generator_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Generator);
		}
		if (friendGiftInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FriendGiftInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SavedItem other)
	{
		if (other == null)
		{
			return;
		}
		if (other.id_ != null)
		{
			if (id_ == null)
			{
				Id = new ItemId();
			}
			Id.MergeFrom(other.Id);
		}
		if (other.ownerEntityId_ != null)
		{
			if (ownerEntityId_ == null)
			{
				OwnerEntityId = new EntityId();
			}
			OwnerEntityId.MergeFrom(other.OwnerEntityId);
		}
		if (other.socketId_ != null)
		{
			if (socketId_ == null)
			{
				SocketId = new ItemId();
			}
			SocketId.MergeFrom(other.SocketId);
		}
		if (other.HasHirelingClass)
		{
			HirelingClass = other.HirelingClass;
		}
		if (other.HasItemSlot)
		{
			ItemSlot = other.ItemSlot;
		}
		if (other.HasSquareIndex)
		{
			SquareIndex = other.SquareIndex;
		}
		if (other.HasUsedSocketCount)
		{
			UsedSocketCount = other.UsedSocketCount;
		}
		if (other.generator_ != null)
		{
			if (generator_ == null)
			{
				Generator = new Generator();
			}
			Generator.MergeFrom(other.Generator);
		}
		if (other.friendGiftInfo_ != null)
		{
			if (friendGiftInfo_ == null)
			{
				FriendGiftInfo = new FriendGiftInfo();
			}
			FriendGiftInfo.MergeFrom(other.FriendGiftInfo);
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
				if (id_ == null)
				{
					Id = new ItemId();
				}
				input.ReadMessage(Id);
				break;
			case 18u:
				if (ownerEntityId_ == null)
				{
					OwnerEntityId = new EntityId();
				}
				input.ReadMessage(OwnerEntityId);
				break;
			case 26u:
				if (socketId_ == null)
				{
					SocketId = new ItemId();
				}
				input.ReadMessage(SocketId);
				break;
			case 32u:
				HirelingClass = input.ReadSInt32();
				break;
			case 40u:
				ItemSlot = input.ReadSInt32();
				break;
			case 48u:
				SquareIndex = input.ReadSInt32();
				break;
			case 56u:
				UsedSocketCount = input.ReadUInt32();
				break;
			case 66u:
				if (generator_ == null)
				{
					Generator = new Generator();
				}
				input.ReadMessage(Generator);
				break;
			case 74u:
				if (friendGiftInfo_ == null)
				{
					FriendGiftInfo = new FriendGiftInfo();
				}
				input.ReadMessage(FriendGiftInfo);
				break;
			}
		}
	}
}
