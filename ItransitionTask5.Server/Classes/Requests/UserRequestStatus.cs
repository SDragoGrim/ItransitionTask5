namespace ItransitionTask5.Server.Classes.Requests;

public enum UserRequestType
{
    Unverify = 0,
    Activate = 1,
    Block = 2,
    Remove = 3,
}

public static class UserRequestStatusHelper
{
    public static UserStatus ToStatus(this UserRequestType requestStatus)
    {
        var status = (requestStatus) switch
        {
            UserRequestType.Unverify => UserStatus.Unverified,
            UserRequestType.Activate => UserStatus.Active,
            UserRequestType.Block => UserStatus.Blocked,
            UserRequestType.Remove => throw new NotImplementedException("User has no status removed. Use function for delete"),
        };

        return status;
    }
}
