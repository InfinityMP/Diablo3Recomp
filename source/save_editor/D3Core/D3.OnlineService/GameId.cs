using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace D3.OnlineService;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class GameId : IMessage<GameId>, IMessage, IEquatable<GameId>, IDeepCloneable<GameId>, IBufferMessage
{
	private static readonly MessageParser<GameId> _parser = new MessageParser<GameId>(() => new GameId());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int MatchmakerHostFieldNumber = 1;

	private static readonly ulong MatchmakerHostDefaultValue = 0uL;

	private ulong matchmakerHost_;

	public const int MatchmakerProxyFieldNumber = 2;

	private static readonly ulong MatchmakerProxyDefaultValue = 0uL;

	private ulong matchmakerProxy_;

	public const int MatchmakerIdFieldNumber = 5;

	private static readonly uint MatchmakerIdDefaultValue = 0u;

	private uint matchmakerId_;

	public const int GameserverHostFieldNumber = 3;

	private static readonly ulong GameserverHostDefaultValue = 0uL;

	private ulong gameserverHost_;

	public const int GameserverProxyFieldNumber = 4;

	private static readonly ulong GameserverProxyDefaultValue = 0uL;

	private ulong gameserverProxy_;

	public const int GameInstanceIdFieldNumber = 6;

	private static readonly uint GameInstanceIdDefaultValue = 0u;

	private uint gameInstanceId_;

	public const int MatchmakerGuidFieldNumber = 7;

	private static readonly ulong MatchmakerGuidDefaultValue = 0uL;

	private ulong matchmakerGuid_;

	public const int GameserverGuidFieldNumber = 8;

	private static readonly ulong GameserverGuidDefaultValue = 0uL;

	private ulong gameserverGuid_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GameId> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => OnlineServiceReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong MatchmakerHost
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return matchmakerHost_;
			}
			return MatchmakerHostDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			matchmakerHost_ = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMatchmakerHost => (_hasBits0 & 1) != 0;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong MatchmakerProxy
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return matchmakerProxy_;
			}
			return MatchmakerProxyDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			matchmakerProxy_ = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMatchmakerProxy => (_hasBits0 & 2) != 0;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MatchmakerId
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return matchmakerId_;
			}
			return MatchmakerIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			matchmakerId_ = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMatchmakerId => (_hasBits0 & 0x10) != 0;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong GameserverHost
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return gameserverHost_;
			}
			return GameserverHostDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			gameserverHost_ = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGameserverHost => (_hasBits0 & 4) != 0;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong GameserverProxy
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return gameserverProxy_;
			}
			return GameserverProxyDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			gameserverProxy_ = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGameserverProxy => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GameInstanceId
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return gameInstanceId_;
			}
			return GameInstanceIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			gameInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGameInstanceId => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong MatchmakerGuid
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return matchmakerGuid_;
			}
			return MatchmakerGuidDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			matchmakerGuid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMatchmakerGuid => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong GameserverGuid
	{
		get
		{
			if ((_hasBits0 & 0x80) != 0)
			{
				return gameserverGuid_;
			}
			return GameserverGuidDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			gameserverGuid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGameserverGuid => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameId()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameId(GameId other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		matchmakerHost_ = other.matchmakerHost_;
		matchmakerProxy_ = other.matchmakerProxy_;
		matchmakerId_ = other.matchmakerId_;
		gameserverHost_ = other.gameserverHost_;
		gameserverProxy_ = other.gameserverProxy_;
		gameInstanceId_ = other.gameInstanceId_;
		matchmakerGuid_ = other.matchmakerGuid_;
		gameserverGuid_ = other.gameserverGuid_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameId Clone()
	{
		return new GameId(this);
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMatchmakerHost()
	{
		_hasBits0 &= -2;
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMatchmakerProxy()
	{
		_hasBits0 &= -3;
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMatchmakerId()
	{
		_hasBits0 &= -17;
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGameserverHost()
	{
		_hasBits0 &= -5;
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGameserverProxy()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGameInstanceId()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMatchmakerGuid()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGameserverGuid()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GameId);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GameId other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MatchmakerHost != other.MatchmakerHost)
		{
			return false;
		}
		if (MatchmakerProxy != other.MatchmakerProxy)
		{
			return false;
		}
		if (MatchmakerId != other.MatchmakerId)
		{
			return false;
		}
		if (GameserverHost != other.GameserverHost)
		{
			return false;
		}
		if (GameserverProxy != other.GameserverProxy)
		{
			return false;
		}
		if (GameInstanceId != other.GameInstanceId)
		{
			return false;
		}
		if (MatchmakerGuid != other.MatchmakerGuid)
		{
			return false;
		}
		if (GameserverGuid != other.GameserverGuid)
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
		if (HasMatchmakerHost)
		{
			num ^= MatchmakerHost.GetHashCode();
		}
		if (HasMatchmakerProxy)
		{
			num ^= MatchmakerProxy.GetHashCode();
		}
		if (HasMatchmakerId)
		{
			num ^= MatchmakerId.GetHashCode();
		}
		if (HasGameserverHost)
		{
			num ^= GameserverHost.GetHashCode();
		}
		if (HasGameserverProxy)
		{
			num ^= GameserverProxy.GetHashCode();
		}
		if (HasGameInstanceId)
		{
			num ^= GameInstanceId.GetHashCode();
		}
		if (HasMatchmakerGuid)
		{
			num ^= MatchmakerGuid.GetHashCode();
		}
		if (HasGameserverGuid)
		{
			num ^= GameserverGuid.GetHashCode();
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
		if (HasMatchmakerHost)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(MatchmakerHost);
		}
		if (HasMatchmakerProxy)
		{
			output.WriteRawTag(16);
			output.WriteUInt64(MatchmakerProxy);
		}
		if (HasGameserverHost)
		{
			output.WriteRawTag(24);
			output.WriteUInt64(GameserverHost);
		}
		if (HasGameserverProxy)
		{
			output.WriteRawTag(32);
			output.WriteUInt64(GameserverProxy);
		}
		if (HasMatchmakerId)
		{
			output.WriteRawTag(40);
			output.WriteUInt32(MatchmakerId);
		}
		if (HasGameInstanceId)
		{
			output.WriteRawTag(48);
			output.WriteUInt32(GameInstanceId);
		}
		if (HasMatchmakerGuid)
		{
			output.WriteRawTag(56);
			output.WriteUInt64(MatchmakerGuid);
		}
		if (HasGameserverGuid)
		{
			output.WriteRawTag(64);
			output.WriteUInt64(GameserverGuid);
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
		if (HasMatchmakerHost)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MatchmakerHost);
		}
		if (HasMatchmakerProxy)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MatchmakerProxy);
		}
		if (HasMatchmakerId)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MatchmakerId);
		}
		if (HasGameserverHost)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GameserverHost);
		}
		if (HasGameserverProxy)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GameserverProxy);
		}
		if (HasGameInstanceId)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GameInstanceId);
		}
		if (HasMatchmakerGuid)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MatchmakerGuid);
		}
		if (HasGameserverGuid)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GameserverGuid);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GameId other)
	{
		if (other != null)
		{
			if (other.HasMatchmakerHost)
			{
				MatchmakerHost = other.MatchmakerHost;
			}
			if (other.HasMatchmakerProxy)
			{
				MatchmakerProxy = other.MatchmakerProxy;
			}
			if (other.HasMatchmakerId)
			{
				MatchmakerId = other.MatchmakerId;
			}
			if (other.HasGameserverHost)
			{
				GameserverHost = other.GameserverHost;
			}
			if (other.HasGameserverProxy)
			{
				GameserverProxy = other.GameserverProxy;
			}
			if (other.HasGameInstanceId)
			{
				GameInstanceId = other.GameInstanceId;
			}
			if (other.HasMatchmakerGuid)
			{
				MatchmakerGuid = other.MatchmakerGuid;
			}
			if (other.HasGameserverGuid)
			{
				GameserverGuid = other.GameserverGuid;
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
				MatchmakerHost = input.ReadUInt64();
				break;
			case 16u:
				MatchmakerProxy = input.ReadUInt64();
				break;
			case 24u:
				GameserverHost = input.ReadUInt64();
				break;
			case 32u:
				GameserverProxy = input.ReadUInt64();
				break;
			case 40u:
				MatchmakerId = input.ReadUInt32();
				break;
			case 48u:
				GameInstanceId = input.ReadUInt32();
				break;
			case 56u:
				MatchmakerGuid = input.ReadUInt64();
				break;
			case 64u:
				GameserverGuid = input.ReadUInt64();
				break;
			}
		}
	}
}
