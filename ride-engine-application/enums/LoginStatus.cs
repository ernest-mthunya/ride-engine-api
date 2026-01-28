using System;
using System.Collections.Generic;
using System.Text;

namespace ride_engine_application.enums
{
    public enum LoginStatus
    {
        Success = 0,
        InvalidCredentials = 1,
        UserNotFound = 2,
        AccountLocked = 3,
        PasswordExpired = 4
    }

}
