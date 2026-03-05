namespace SUNDAY.REPOSITORIES.Invitations.Interfaces
{
    public interface IInvitationRepository
    {
        Task SendUserInvitation(string code);
        Task SendUserReservationCode(string code);
        Task SendUserInvitation(string code, string name);
    }
}
