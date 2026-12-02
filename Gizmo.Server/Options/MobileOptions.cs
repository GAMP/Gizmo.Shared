using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace Gizmo.Server.Options
{
    /// <summary>
    /// Mobile app options.
    /// </summary>
    [OptionsConfigurationSection("MOBILE")]
    [StoreOptionsGroup("MOBILE")]
    [MessagePack.MessagePackObject()]
    public sealed class MobileOptions : IStoreOptions
    {
        public const int WelcomeLabelMaxLength = 40;
        public const int WelcomeSloganLineMaxLength = 60;
        public const int WelcomeDescriptionMaxLength = 240;
        public const int AboutItemsMaxCount = 20;
        public const int AboutItemTitleMaxLength = 60;
        public const int AboutItemUrlMaxLength = 2048;
        public const int AboutItemTextMaxLength = 10000;

        /// <summary>
        /// Gets mobile app logo image id.
        /// </summary>
        [Name("Logo image")]
        [ExtendedDescription("Specifies mobile app logo image")]
        [StoreOptionKey("LOGO_IMAGE_ID")]
        [DefaultValue(null)]
        [MessagePack.Key(0)]
        public int? LogoImageId
        {
            get; init;
        }

        /// <summary>
        /// Gets the label above the welcome title.
        /// </summary>
        [Name("Welcome label")]
        [ExtendedDescription("Specifies the label above the mobile app welcome title")]
        [StoreOptionKey("WELCOME_LABEL")]
        [DefaultValue(null)]
        [StringLength(WelcomeLabelMaxLength)]
        [RegularExpression(@"\A[^\r\n]*\z", ErrorMessage = "The {0} field must be a single line.")]
        [MessagePack.Key(1)]
        public string? WelcomeLabel { get; init; }

        /// <summary>
        /// Gets the first line of the welcome slogan.
        /// </summary>
        [Name("Welcome slogan line 1")]
        [ExtendedDescription("Specifies the first line of the mobile app welcome slogan")]
        [StoreOptionKey("WELCOME_SLOGAN_LINE_1")]
        [DefaultValue(null)]
        [StringLength(WelcomeSloganLineMaxLength)]
        [RegularExpression(@"\A[^\r\n]*\z", ErrorMessage = "The {0} field must be a single line.")]
        [MessagePack.Key(2)]
        public string? WelcomeSloganLine1 { get; init; }

        /// <summary>
        /// Gets the second line of the welcome slogan.
        /// </summary>
        [Name("Welcome slogan line 2")]
        [ExtendedDescription("Specifies the second line of the mobile app welcome slogan")]
        [StoreOptionKey("WELCOME_SLOGAN_LINE_2")]
        [DefaultValue(null)]
        [StringLength(WelcomeSloganLineMaxLength)]
        [RegularExpression(@"\A[^\r\n]*\z", ErrorMessage = "The {0} field must be a single line.")]
        [MessagePack.Key(3)]
        public string? WelcomeSloganLine2 { get; init; }

        /// <summary>
        /// Gets the description below the welcome slogan.
        /// </summary>
        [Name("Welcome description")]
        [ExtendedDescription("Specifies the description below the mobile app welcome slogan")]
        [StoreOptionKey("WELCOME_DESCRIPTION")]
        [DefaultValue(null)]
        [StringLength(WelcomeDescriptionMaxLength)]
        [MessagePack.Key(4)]
        public string? WelcomeDescription { get; init; }

        /// <summary>
        /// Gets the ordered About items as JSON.
        /// </summary>
        [Name("About items")]
        [ExtendedDescription("Specifies the ordered items of the mobile app About screen")]
        [StoreOptionKey("ABOUT_ITEMS")]
        [DefaultValue(null)]
        [CustomValidation(typeof(MobileOptions), nameof(ValidateAboutItems))]
        [MessagePack.Key(5)]
        public string? AboutItems { get; init; }

        public static ValidationResult? ValidateAboutItems(string? value) =>
            TryReadAboutItems(value, out _) ? ValidationResult.Success :
                new ValidationResult($"About items must be at most {AboutItemsMaxCount}, each with a title of at most {AboutItemTitleMaxLength} characters, " +
                    $"an optional icon image and either text of at most {AboutItemTextMaxLength} characters or an absolute HTTP or HTTPS link of at most {AboutItemUrlMaxLength} characters.");

        public static bool TryReadAboutItems(string? value, out AboutItem[] items)
        {
            items = [];
            if (string.IsNullOrWhiteSpace(value))
                return true;

            try
            {
                var parsed = JsonSerializer.Deserialize<AboutItem[]>(value);
                if (parsed == null || parsed.Length > AboutItemsMaxCount || parsed.Any(item => !IsValidAboutItem(item)))
                    return false;

                items = parsed;
                return true;
            }
            catch (JsonException)
            {
                return false;
            }
        }

        private static bool IsValidAboutItem(AboutItem? item)
        {
            // Icon is kept for items saved before IconImageId; new items leave it null
            if (item == null || string.IsNullOrWhiteSpace(item.Title) || item.Title.Length > AboutItemTitleMaxLength ||
                item.Icon is not (null or AboutItem.DocumentIcon or AboutItem.LinkIcon) || item.IconImageId <= 0)
                return false;

            var hasLink = !string.IsNullOrWhiteSpace(item.Url);
            var hasText = !string.IsNullOrWhiteSpace(item.Text);
            return hasLink != hasText &&
                (item.Url?.Length ?? 0) <= AboutItemUrlMaxLength && (item.Text?.Length ?? 0) <= AboutItemTextMaxLength &&
                (!hasLink || Uri.TryCreate(item.Url, UriKind.Absolute, out var uri) &&
                    (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps));
        }

        public sealed class AboutItem
        {
            public const string DocumentIcon = "document";
            public const string LinkIcon = "link";

            public string Title { get; init; } = string.Empty;

            public string? Icon { get; init; }

            /// <summary>
            /// File image ID of the icon uploaded by the operator (SVG or PNG); null shows the built-in icon of the item kind.
            /// </summary>
            public int? IconImageId { get; init; }

            public string? Url { get; init; }

            public string? Text { get; init; }
        }
    }
}
