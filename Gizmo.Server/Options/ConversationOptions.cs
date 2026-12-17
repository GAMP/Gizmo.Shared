using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace Gizmo.Server.Options
{
    /// <summary>
    /// Conversation options: which kinds of conversation the venue has turned on.
    /// </summary>
    /// <remarks>
    /// Experimental, so everything is off until the venue turns it on. A switch gates the capability on the server, not
    /// only what a client offers; while it is off the conversations of that kind are hidden, not deleted, and they come
    /// back when it is turned on again.
    /// </remarks>
    [OptionsConfigurationSection("CONVERSATIONS")]
    [StoreOptionsGroup("CONVERSATIONS")]
    [MessagePack.MessagePackObject()]
    public sealed class ConversationOptions : IStoreOptions
    {
        /// <summary>
        /// Whether operators may talk to each other: start a conversation with a colleague, and add a colleague to a
        /// conversation with an AI.
        /// </summary>
        [Name("Enable conversations between operators", "SERVER_OPTION_CONVERSATIONS_ENABLE_INTERNAL_NAME")]
        [StoreOptionKey("ENABLE_INTERNAL")]
        [DefaultValue(false)]
        [MessagePack.Key(0)]
        public bool EnableInternal
        {
            get; init;
        }

        /// <summary>
        /// Whether operators may talk to AI models: start a conversation with one, add one to a conversation, and get its
        /// answers.
        /// </summary>
        [Name("Enable conversations with AI", "SERVER_OPTION_CONVERSATIONS_ENABLE_AI_NAME")]
        [StoreOptionKey("ENABLE_AI")]
        [DefaultValue(false)]
        [MessagePack.Key(1)]
        public bool EnableAI
        {
            get; init;
        }

        /// <summary>
        /// Whether operators may talk to Gizmo support.
        /// </summary>
        [Name("Enable conversations with Gizmo support", "SERVER_OPTION_CONVERSATIONS_ENABLE_SUPPORT_NAME")]
        [StoreOptionKey("ENABLE_SUPPORT")]
        [DefaultValue(false)]
        [MessagePack.Key(2)]
        public bool EnableSupport
        {
            get; init;
        }
    }
}
