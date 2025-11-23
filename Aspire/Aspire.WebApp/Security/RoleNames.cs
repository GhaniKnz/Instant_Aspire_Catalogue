namespace Aspire.WebApp.Security;

// constantes des roles qu'on check un peu partout
public static class RoleNames
{
    public const string Reader = "reader";
    public const string ReaderFr = "lecteur";
    public const string User = "user";

    public const string Admin = "admin";
    public const string AdminFr = "gestionnaire";

    public const string ReaderRoles = Reader + "," + ReaderFr + "," + User;
    public const string AdminOnly = Admin + "," + AdminFr;
    public const string ReaderOrAdmin = ReaderRoles + "," + AdminOnly;
}
