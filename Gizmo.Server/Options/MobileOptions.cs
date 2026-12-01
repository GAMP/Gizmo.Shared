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
        [StoreOptionKey("ABOUT_ITEMS")]
        [DefaultValue(null)]
        [CustomValidation(typeof(MobileOptions), nameof(ValidateAboutItems))]
        [MessagePack.Key(5)]
        public string? AboutItems { get; init; }

        public static ValidationResult? ValidateAboutItems(string? value) =>
            TryReadAboutItems(value, out _) ? ValidationResult.Success :
                new ValidationResult("About items must have a title, a built-in icon and either text or an absolute HTTP or HTTPS link.");

        public static bool TryReadAboutItems(string? value, out AboutItem[] items)
        {
            items = [];
            if (string.IsNullOrWhiteSpace(value))
                return true;

            try
            {
                var parsed = JsonSerializer.Deserialize<AboutItem[]>(value);
                if (parsed == null || parsed.Any(item => !IsValidAboutItem(item)))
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
            if (item == null || string.IsNullOrWhiteSpace(item.Title) ||
                item.Icon is not (AboutItem.DocumentIcon or AboutItem.LinkIcon))
                return false;

            var hasLink = !string.IsNullOrWhiteSpace(item.Url);
            var hasText = !string.IsNullOrWhiteSpace(item.Text);
            return hasLink != hasText &&
                (!hasLink || Uri.TryCreate(item.Url, UriKind.Absolute, out var uri) &&
                    (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps));
        }

        public sealed class AboutItem
        {
            public const string DocumentIcon = "document";
            public const string LinkIcon = "link";

            public string Title { get; init; } = string.Empty;

            public string Icon { get; init; } = DocumentIcon;

            public string? Url { get; init; }

            public string? Text { get; init; }
        }
    }
}
