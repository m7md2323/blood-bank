namespace Domain.Enums;

public enum NotificationType
{
    Initial,//the default notification type
    //for User
    UserRequestDeclined,
    
    UserRequestAccepted,
    //for Hospital
    InsufficientBloodUnits,

    //for BloodRequest
    BloodRequestDeclined,
    BloodRequestAccepted,

    //for BloodBank

    ShortageAlert,
    
}
