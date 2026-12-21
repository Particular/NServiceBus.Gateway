namespace NServiceBus.Gateway.Tests
{
    using System;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;
    using NUnit.Framework;

    [TestFixture]
    public class MessageHandlerContextExtensionsTests
    {
        [Test]
        public async Task SendToSites_on_session_with_explicit_type_sends_with_declared_type()
        {
            var session = DispatchProxy.Create<IMessageSession, SendRecorder>();

            await session.SendToSites(["SiteA", "SiteB"], new DerivedMessage(), typeof(BaseMessage));

            AssertSentWithDeclaredType((SendRecorder)(object)session, typeof(BaseMessage));
        }

        [Test]
        public async Task SendToSites_on_session_with_generic_type_sends_with_declared_type()
        {
            var session = DispatchProxy.Create<IMessageSession, SendRecorder>();

            await session.SendToSites<BaseMessage>(["SiteA", "SiteB"], new DerivedMessage());

            AssertSentWithDeclaredType((SendRecorder)(object)session, typeof(BaseMessage));
        }

        [Test]
        public async Task SendToSites_on_handler_context_with_explicit_type_sends_with_declared_type()
        {
            var context = DispatchProxy.Create<IMessageHandlerContext, SendRecorder>();

            await context.SendToSites(["SiteA", "SiteB"], new DerivedMessage(), typeof(BaseMessage));

            AssertSentWithDeclaredType((SendRecorder)(object)context, typeof(BaseMessage));
        }

        [Test]
        public async Task SendToSites_on_handler_context_with_generic_type_sends_with_declared_type()
        {
            var context = DispatchProxy.Create<IMessageHandlerContext, SendRecorder>();

            await context.SendToSites<BaseMessage>(["SiteA", "SiteB"], new DerivedMessage());

            AssertSentWithDeclaredType((SendRecorder)(object)context, typeof(BaseMessage));
        }

        [Test]
        public void SendToSites_with_explicit_type_rejects_message_not_assignable_to_declared_type()
        {
            var session = DispatchProxy.Create<IMessageSession, SendRecorder>();

            Assert.ThrowsAsync<ArgumentException>(() => session.SendToSites(["SiteA"], new UnrelatedMessage(), typeof(BaseMessage)));
            Assert.That(((SendRecorder)(object)session).SentMessageType, Is.Null);
        }

        static void AssertSentWithDeclaredType(SendRecorder recorder, Type expectedMessageType)
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(recorder.SentMessageType, Is.EqualTo(expectedMessageType));
                Assert.That(recorder.SentOptions?.GetSitesRoutingTo(), Is.EqualTo(new[] { "SiteA", "SiteB" }).AsCollection);
            }
        }

        public class SendRecorder : DispatchProxy
        {
            public Type SentMessageType { get; private set; }
            public SendOptions SentOptions { get; private set; }

            protected override object Invoke(MethodInfo targetMethod, object[] args)
            {
                var parameters = targetMethod.GetParameters();
                if (targetMethod.Name != "Send" || parameters.Length < 3 || parameters[1].ParameterType != typeof(Type))
                {
                    throw new InvalidOperationException($"Unexpected call to {targetMethod.Name}({string.Join(", ", parameters.Select(p => p.ParameterType.Name))}).");
                }

                SentMessageType = (Type)args[1];
                SentOptions = (SendOptions)args[2];
                return Task.CompletedTask;
            }
        }

        public class BaseMessage : IMessage
        {
        }

        public class DerivedMessage : BaseMessage
        {
        }

        public class UnrelatedMessage : IMessage
        {
        }
    }
}
