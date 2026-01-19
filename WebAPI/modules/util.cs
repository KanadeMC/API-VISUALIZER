using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace WebAPI.modules
{
    public class util
    {
        public static string GetRandomName()
        {
            string[] names = "Alfa November Bravo Oscar Charlie Papa Delta Quebec Echo Romeo Foxtrot Sierra Golf Tango Hotel Uniform India Victor Juliett Whiskey Kilo Xray Lima Yankee Mike Zulu".Split(" ");
            Random rand = new Random();
            int index = rand.Next(0, names.Length);
            return names[index];
        }
        public class AuthOptions
        {
            public const string ISSUER = "MyAuthServer"; // издатель токена
            public const string AUDIENCE = "MyAuthClient"; // потребитель токена
            const string KEY = "mysupersecret_secretsecretsecretkey!123";   // ключ для шифрации
            public static SymmetricSecurityKey GetSymmetricSecurityKey() =>
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(KEY));
        }
    }
}