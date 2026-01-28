using ride_engine_application.enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ride_engine_application.models
{
    public record RegisterResponse(
      bool Success,
      RegisterStatus Status
    );
}
