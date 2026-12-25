using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using Microsoft.Extensions.Options;

namespace Gizmo.Server.Options
{
    [OptionsConfigurationSection("POSAUTOMATION")]
    [StoreOptionsGroup("POS_AUTOMATION")]
    [MessagePack.MessagePackObject()]
    public sealed class POSAutomationOptions : IStoreOptions
    {
        [Name("Auto delivery", "SERVER_OPTION_POS_AUTOMATION_AUTO_DELIVERY_NAME")]
        [StoreOptionKey("AUTO_DELIVERY")]
        [DefaultValue(true)]
        [MessagePack.Key(0)]
        public bool AutoDelivery { get; init; }

        [Name("Auto prepare", "SERVER_OPTION_POS_AUTOMATION_AUTO_PREPARE_NAME")]
        [StoreOptionKey("AUTO_PREPARE")]
        [DefaultValue(true)]
        [MessagePack.Key(1)]
        public bool AutoPrepare { get; init; }

        [Name("Auto guest login", "SERVER_OPTION_POS_AUTO_GUEST_LOGIN_NAME")]
        [StoreOptionKey("AUTO_GUEST_LOGIN")]
        [DefaultValue(false)]
        [MessagePack.Key(2)]
        public bool AutoGuestLogin { get; set; }

        [Name("Disable print receipt by default", "DISABLE_PRINT_RECEIPT_BY_DEFAULT")]
        [StoreOptionKey("DISABLE_PRINT_RECEIPT_BY_DEFAULT")]
        [DefaultValue(false)]
        [MessagePack.Key(3)]
        public bool DisablePrintReceiptByDefault { get; set; }

        /// <summary>
        /// Payment method selected by default on the manager cart payment page.
        /// </summary>
        /// <remarks>
        /// <see langword="null"/> selects nothing, zero selects pay later, otherwise a payment method id.
        /// </remarks>
        [Name("Default payment method", "SERVER_OPTION_POS_AUTOMATION_DEFAULT_PAYMENT_METHOD_NAME")]
        [StoreOptionKey("DEFAULT_PAYMENT_METHOD")]
        [MessagePack.Key(4)]
        public int? DefaultPaymentMethodId { get; set; }
    }
}
