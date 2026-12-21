namespace NServiceBus.Gateway.Channels
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;

    class ChannelSenderFactory
    {
        public ChannelSenderFactory([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] Type senderType)
        {
            RegisterSender(senderType);
        }

        public IChannelSender GetSender(string channelType)
        {
            var storedSender = senders[channelType];
            return Activator.CreateInstance(storedSender.Type) as IChannelSender;
        }

        void RegisterSender([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] Type sender)
        {
            var channelTypes =
                sender.GetCustomAttributes(true).OfType<ChannelTypeAttribute>().ToList();
            if (channelTypes.Any())
            {
                channelTypes.ForEach(type => RegisterSender(sender, type.Type));
            }
            else
            {
                RegisterSender(sender, sender.Name.Substring(0, sender.Name.IndexOf("Channel")));
            }
        }

        void RegisterSender([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] Type sender, string type)
        {
            senders.Add(type, new(sender));
        }

        readonly Dictionary<string, StoredSender> senders = new(StringComparer.OrdinalIgnoreCase);

        record StoredSender([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)][property: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] Type Type);

    }
}