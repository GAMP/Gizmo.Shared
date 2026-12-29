
using System.Collections.Generic;
using System.Linq;

namespace Gizmo.Client.Options
{
    /// <summary>
    /// Reservation options.
    /// </summary>
    [MessagePack.MessagePackObject()]
    public sealed class ClientReservationOptions
    {
        /// <summary>
        /// Reservation alert time.
        /// </summary>
        [MessagePack.Key(0)]
        public int? AlertBeforeTime { get; set; }

        /// <summary>
        /// Login block after time.
        /// </summary>
        [MessagePack.Key(1)]
        public int? LoginBlockAfterTime { get; set; }

        /// <summary>
        /// Reservation notifications.
        /// </summary>
        [MessagePack.Key(2)]
        public IEnumerable<NotificationOption> Notifications { get; set; } = Enumerable.Empty<NotificationOption>();

        /// <summary>
        /// Whether a reservation leaves the sessions running on its hosts instead of ending them.
        /// </summary>
        /// <remarks>
        /// Mirrors the server's reservation option of the same name. The client does nothing by it but word its
        /// reservation texts: with this on it must not tell a customer that the session will end.
        /// </remarks>
        [MessagePack.Key(3)]
        public bool DisableSessionEviction { get; set; }
    }
}
