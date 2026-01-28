using System;
using System.Collections.Generic;
using System.Text;

namespace ride_engine_application.enums
{
    public enum RegisterStatus
    {
        Success = 0,
        EmailAlreadyExists = 1,
        PasswordsDoNotMatch = 2,
        InvalidData = 3,
        Failed = 4
    }

}
