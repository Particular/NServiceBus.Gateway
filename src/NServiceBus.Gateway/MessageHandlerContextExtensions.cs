#nullable enable

namespace NServiceBus
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Threading.Tasks;
    using Particular.Obsoletes;

    /// <summary>
    /// Extension methods for sending to sites via the Gateway.
    /// </summary>
    public static class MessageHandlerContextExtensions
    {
        /// <summary>
        /// Sends the message to all sites with matching site keys registered with the gateway.
        /// </summary>
        /// <param name="context">The message session that sends the message.</param>
        /// <param name="siteKeys">The sites to send the message to via the Gateway.</param>
        /// <param name="message">The message to send.</param>
        /// <remarks>To use callbacks with SendToSites then use <see cref="SendOptions"/> with <see cref="SendOptionsExtensions.RouteToSites"/></remarks>
        [PreObsolete("https://github.com/Particular/NServiceBus/issues/7906",
            ReplacementTypeOrMember = "Send<T>(T, SendOptions) or Send(object, Type, SendOptions)",
            Note = "The object-only overload uses message.GetType() at runtime which is not trimming safe. Use the generic or explicit Type overload instead.")]
        [RequiresUnreferencedCode(RuntimeTypeRoutingTrimmingMessage)]
        public static Task SendToSites(this IMessageHandlerContext context, IEnumerable<string> siteKeys, object message)
        {
            var options = new SendOptions();
            options.RouteToSites(siteKeys.ToArray());
            return context.Send(message, options);
        }

        /// <summary>
        /// Sends the message to all sites with matching site keys registered with the gateway. The declared type controls how the message is routed and the message type header recorded on the message.
        /// </summary>
        /// <param name="context">The context that sends the message.</param>
        /// <param name="siteKeys">The sites to send the message to via the Gateway.</param>
        /// <param name="message">The message to send.</param>
        /// <typeparam name="T">The type used to send the message. It determines how the message is routed and the message type header recorded on the message, and can differ from the runtime type of the message instance as long as the instance is assignable to T.</typeparam>
        /// <returns></returns>
        [OverloadResolutionPriority(-1)]
        public static Task SendToSites<[DynamicallyAccessedMembers(MessageMemberAccess)] T>(this IMessageHandlerContext context, IEnumerable<string> siteKeys, T message)
            => SendToSites(context, siteKeys, message!, typeof(T));

        /// <summary>
        /// Sends the message to all sites with matching site keys registered with the gateway. The declared type controls how the message is routed and the message type header recorded on the message.
        /// </summary>
        /// <param name="context">The context that sends the message.</param>
        /// <param name="siteKeys">The sites to send the message to via the Gateway.</param>
        /// <param name="message">The message to send. Must be assignable to <paramref name="messageType" />.</param>
        /// <param name="messageType">The declared logical message type. It can differ from the runtime type of <paramref name="message" /> as long as the instance is assignable to it.</param>
        /// <returns></returns>
        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = DefaultInterfaceTrimmingSuppressionJustification)]
        public static Task SendToSites(this IMessageHandlerContext context, IEnumerable<string> siteKeys, object message, [DynamicallyAccessedMembers(MessageMemberAccess)] Type messageType)
        {
            Validate(message, messageType);
            return SendToSites(context, siteKeys, message);
        }

        /// <summary>
        /// Sends the message to all sites with matching site keys registered with the gateway.
        /// </summary>
        /// <param name="context">The message session that sends the message.</param>
        /// <param name="siteKeys">The sites to send the message to via the Gateway.</param>
        /// <param name="message">The message to send.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken" /></param>
        /// <remarks>To use callbacks with SendToSites then use <see cref="SendOptions"/> with <see cref="SendOptionsExtensions.RouteToSites"/></remarks>
        [PreObsolete("https://github.com/Particular/NServiceBus/issues/7906",
            ReplacementTypeOrMember = "Send<T>(T, SendOptions) or Send(object, Type, SendOptions)",
            Note = "The object-only overload uses message.GetType() at runtime which is not trimming safe. Use the generic or explicit Type overload instead.")]
        [RequiresUnreferencedCode(RuntimeTypeRoutingTrimmingMessage)]
        public static Task SendToSites(this IMessageSession context, IEnumerable<string> siteKeys, object message, CancellationToken cancellationToken = default)
        {
            var options = new SendOptions();
            options.RouteToSites(siteKeys.ToArray());
            return context.Send(message, options, cancellationToken);
        }

        /// <summary>
        /// Sends the message to all sites with matching site keys registered with the gateway.
        /// </summary>
        /// <param name="context">The message session that sends the message.</param>
        /// <param name="siteKeys">The sites to send the message to via the Gateway.</param>
        /// <param name="message">The message to send.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken" /></param>
        /// <typeparam name="T">The type used to send the message. It determines how the message is routed and the message type header recorded on the message, and can differ from the runtime type of the message instance as long as the instance is assignable to T.</typeparam>
        [OverloadResolutionPriority(-1)]
        public static Task SendToSites<[DynamicallyAccessedMembers(MessageMemberAccess)] T>(this IMessageSession context, IEnumerable<string> siteKeys, T message, CancellationToken cancellationToken = default)
            => SendToSites(context, siteKeys, message!, typeof(T), cancellationToken);

        /// <summary>
        /// Sends the message to all sites with matching site keys registered with the gateway. The declared type controls how the message is routed and the message type header recorded on the message.
        /// </summary>
        /// <param name="context">The message session that sends the message.</param>
        /// <param name="siteKeys">The sites to send the message to via the Gateway.</param>
        /// <param name="message">The message to send. Must be assignable to <paramref name="messageType" />.</param>
        /// <param name="messageType">The declared logical message type. It can differ from the runtime type of <paramref name="message" /> as long as the instance is assignable to it.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken" /></param>
        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = DefaultInterfaceTrimmingSuppressionJustification)]
        public static Task SendToSites(this IMessageSession context, IEnumerable<string> siteKeys, object message, [DynamicallyAccessedMembers(MessageMemberAccess)] Type messageType, CancellationToken cancellationToken = default)
        {
            Validate(message, messageType);
            return SendToSites(context, siteKeys, message, cancellationToken);
        }

        const string RuntimeTypeRoutingTrimmingMessage = "When trimming is enabled, routing a message using its runtime type cannot be statically analyzed by the trimmer. Use the generic overload or, when the message type is not known at compile time, the overload accepting an explicit Type.";
        const string DefaultInterfaceTrimmingSuppressionJustification = "The default interface implementation preserves compatibility with third-party implementations. Built-in implementations override this method and preserve the declared message type.";

        const DynamicallyAccessedMemberTypes MessageMemberAccess = DynamicallyAccessedMemberTypes.PublicConstructors
                                                                          | DynamicallyAccessedMemberTypes.NonPublicConstructors
                                                                          | DynamicallyAccessedMemberTypes.PublicProperties
                                                                          | DynamicallyAccessedMemberTypes.Interfaces;

        internal static void Validate(object message, [DynamicallyAccessedMembers(MessageMemberAccess)] Type messageType)
        {
            ArgumentNullException.ThrowIfNull(message);
            ArgumentNullException.ThrowIfNull(messageType);
            if (!messageType.IsInstanceOfType(message))
            {
                throw new ArgumentException($"The message instance of type '{message.GetType()}' is not assignable to the declared message type '{messageType}'.", nameof(message));
            }
        }
    }
}