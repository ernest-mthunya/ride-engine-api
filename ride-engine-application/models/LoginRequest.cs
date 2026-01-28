using System;
using System.Collections.Generic;
using System.Text;

namespace ride_engine_application.models
{
    public record LoginRequest(
      string Email,
      string Password
    );

}
