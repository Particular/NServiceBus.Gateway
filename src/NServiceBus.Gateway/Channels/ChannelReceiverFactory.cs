namespace NServiceBus.Gateway.Channels
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;

    class ChannelReceiverFactory
    {
        public ChannelReceiverFactory([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] Type receiverType)
        {
            RegisterReceiver(receiverType);
        }

        public IChannelReceiver GetReceiver(string channelType)
        {
            var storedReceiver = receivers[channelType];
            return Activator.CreateInstance(storedReceiver.Type) as IChannelReceiver;
        }

        void RegisterReceiver([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] Type receiver)
        {
            var channelTypes =
                receiver.GetCustomAttributes(true).OfType<ChannelTypeAttribute>().ToList();
            if (channelTypes.Any())
            {
                channelTypes.ForEach(type => RegisterReceiver(receiver, type.Type));
            }
            else
            {
                RegisterReceiver(receiver, receiver.Name.Substring(0, receiver.Name.IndexOf("Channel")));
            }
        }

        void RegisterReceiver([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] Type receiver, string type)
        {
            receivers.Add(type, new(receiver));
        }

        readonly Dictionary<string, StoredReceiver> receivers = new(StringComparer.OrdinalIgnoreCase);

        record StoredReceiver([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)][property: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] Type Type);
    }
}