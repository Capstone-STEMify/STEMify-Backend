using System.ComponentModel;

namespace Identity.Domain.Enums;

public enum UserStatus
{
    [Description("Pending")]
    Pending = 0,
    
    [Description("Active")]
    Active = 1,
    
    [Description("Disabled")]
    Disabled = 2,
    
    [Description("Deleted")]
    Deleted = 3,
    
    [Description("Locked")]
    Locked = 4
} 