using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using Microsoft.Extensions.Options;

namespace Gizmo.Server.Options
{
    /// <summary>
    /// Kiosk access options.
    /// </summary>
    [OptionsConfigurationSection("KIOSK")]
    [StoreOptionsGroup("KIOSK")]
    [MessagePack.MessagePackObject()]
    public sealed class KioskOptions : IStoreOptions
    {
        /// <summary>
        /// Symbols a kiosk key is made of, no 0/O and no 1/I so a key can be typed from a printout.
        /// </summary>
        public const string KeyAlphabet = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";

        /// <summary>
        /// Number of key symbols, without group separators.
        /// </summary>
        public const int KeyLength = 20;

        /// <summary>
        /// Number of symbols in a key group.
        /// </summary>
        public const int KeyGroupLength = 4;

        /// <summary>
        /// Stored key format, five groups of four symbols separated by dashes.
        /// </summary>
        public const string KeyPattern = "^[2-9A-HJ-NP-Z]{4}(-[2-9A-HJ-NP-Z]{4}){4}$";

        /// <summary>
        /// Gets kiosk key.
        /// </summary>
        /// <remarks>
        /// No key turns kiosk access off.
        /// </remarks>
        [Name("Kiosk key", "SERVER_OPTION_KIOSK_KEY_NAME")]
        [ExtendedDescription("Key the kiosk screens use to read kiosk data, no key turns kiosk access off", "SERVER_OPTION_KIOSK_KEY_DESCRIPTION")]
        [StoreOptionKey("KEY")]
        [RegularExpression(KeyPattern)]
        [MessagePack.Key(0)]
        public string? Key { get; init; }
    }
}
