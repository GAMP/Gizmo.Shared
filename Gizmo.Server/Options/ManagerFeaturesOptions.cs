using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace Gizmo.Server.Options
{
    /// <summary>
    /// Manager features options.
    /// </summary>
    [OptionsConfigurationSection("MANAGER:FEATURES")]
    [StoreOptionsGroup("MANAGER_FEATURES")]
    [MessagePack.MessagePackObject()]
    public sealed class ManagerFeaturesOptions : IStoreOptions
    {
        [Name("Sales module", "SERVER_OPTION_MANAGER_FEATURES_SALES_MODULE_NAME")]
        [ExtendedDescription("Enable sales module", "SERVER_OPTION_MANAGER_FEATURES_SALES_MODULE_DESCRIPTION")]
        [DefaultValue(true)]
        [StoreOptionKey("SALES_MODULE")]
        [MessagePack.Key(0)]
        public bool SalesModule { get; init; }

        [Name("Reservations module", "SERVER_OPTION_MANAGER_FEATURES_RESERVATIONS_MODULE_NAME")]
        [ExtendedDescription("Enable reservations module", "SERVER_OPTION_MANAGER_FEATURES_RESERVATIONS_MODULE_DESCRIPTION")]
        [DefaultValue(true)]
        [StoreOptionKey("RESERVATIONS_MODULE")]
        [MessagePack.Key(1)]
        public bool ReservationsModule { get; init; }

        [Name("Guest as default user type", "SERVER_OPTION_MANAGER_FEATURES_DEFAULT_USER_TYPE_GUEST_NAME")]
        [ExtendedDescription("Advanced login selects guest instead of member by default", "SERVER_OPTION_MANAGER_FEATURES_DEFAULT_USER_TYPE_GUEST_DESCRIPTION")]
        [DefaultValue(false)]
        [StoreOptionKey("DEFAULT_USER_TYPE_GUEST")]
        [MessagePack.Key(2)]
        public bool DefaultUserTypeGuest { get; init; }

        [Name("Logout after shift end", "SERVER_OPTION_MANAGER_FEATURES_LOGOUT_AFTER_SHIFT_END_NAME")]
        [ExtendedDescription("Log the operator out of the manager after the shift is closed", "SERVER_OPTION_MANAGER_FEATURES_LOGOUT_AFTER_SHIFT_END_DESCRIPTION")]
        [DefaultValue(false)]
        [StoreOptionKey("LOGOUT_AFTER_SHIFT_END")]
        [MessagePack.Key(3)]
        public bool LogoutAfterShiftEnd { get; init; }
    }
}
