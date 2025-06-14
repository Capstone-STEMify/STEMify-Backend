using Identity.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Identity.Infrastructure.Data.Configurations;

public static class ValueObjectConverters
{
    public static readonly ValueConverter<FullName, string> FullNameConverter =
        new ValueConverter<FullName, string>(
            fullName => fullName.Value,
            value => FullName.Create(value));

    public static readonly ValueConverter<Email, string> EmailConverter =
        new ValueConverter<Email, string>(
            email => email.Value,
            value => Email.Create(value));

    public static readonly ValueConverter<UserName, string> UserNameConverter =
        new ValueConverter<UserName, string>(
            userName => userName.Value,
            value => UserName.Create(value));
}