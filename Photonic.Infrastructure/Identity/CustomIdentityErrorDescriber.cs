using Microsoft.AspNetCore.Identity;

namespace Photonic.Infrastructure.Identity
{
    public class CustomIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError DuplicateUserName(string userName)
        {
            return new IdentityError
            {
                Code = nameof(DuplicateUserName),
                Description = $"Имейлът вече е регистриран"
            };
        }
    }
}
