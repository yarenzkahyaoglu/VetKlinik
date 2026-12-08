namespace VetKlinik.Core.Common;

public interface ICurrentUser
{
    string? UserId { get; }
    bool IsAdmin { get; }
    bool IsVeteriner { get; }
}
