using BCryptHelper = BCrypt.Net.BCrypt;

public class Cryptography
{
    public static string Hash(string Text)
    {
        // $2a$11$drZIc8SYQIQJPJWSK5kdF.
        // $2a$11$drZIc8SYQIQJPJWSK5kdF.hpbzJaopP4oFtVSWrOy3JwC69foZT9O
        string Salt = BCryptHelper.GenerateSalt();
        return BCryptHelper.HashPassword(Text, Salt);
    }
    public static bool VerifyHash(string Text, string HashedText)
    {
        return BCryptHelper.Verify(Text, HashedText);
    }
}