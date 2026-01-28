using ride_engine_application.enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ride_engine_application.models
{
    public record LoginResponse(
      bool Success,
      LoginStatus Status,
      string? Token
    );
}
