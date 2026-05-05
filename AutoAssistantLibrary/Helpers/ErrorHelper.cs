using AutoAssistantLibrary.Requests;
using AutoAssistantLibrary.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Helpers
{
    public class ErrorHelper
    {
        public static void ThrowError(string message)
        {
            throw new Exception(message);
        }

        /// <summary>
        /// Throws errors if values inside login are invalid.
        /// </summary>
        /// <param name="login"></param>
        public static void CheckLogin(LoginCredentials login)
        {
            if (login == null)
                ThrowError("Login was null.");

            CheckUsername(login.Username);

            CheckPassword(login.Session);
        }

        public static string GetPlatformError(string platform)
        {
            if (platform == null)
                return "Platform was null.";

            if (string.IsNullOrWhiteSpace(platform))
                return "Platform was empty.";

            if (platform.Length > 200)
                return "Platform was too long. Must be 200 or less characters.";

            return null;
        }

        public static bool IsPasswordCorrect(string passwordFromDatabase, string passwordFromUser)
        {
            //return true;
            return passwordFromDatabase.Equals(passwordFromUser);
        }

        public static string GetEmailError(string email)
        {
            if (email == null)
                return "Email was null.";

            if (email.Length > 150)
                return "Email was too long. It must be at most 150 characters.";

            if (string.IsNullOrWhiteSpace(email))
                return "Email was empty.";

            return null;
        }

        public static void CheckUsername(string username)
        {
            if (username == null)
                ThrowError("Username was null.");

            if (username.Length < 1)
                ThrowError("You must enter a username!");

            if (username.Length > 50)
                ThrowError("Username was too long. It has to be 50 or less characters long.");

            //if (username.Length < 4)
            //    return "Username was too short. It must be at least 4 characters.";

            if (!areUsernameCharactersValid(username))
                ThrowError("Usernames can only contain A-Z, a-z, 0-9, and " + string.Join(", ", VALID_SPECIAL_USERNAME_SYMBOLS) + " characters.");
        }

        private static readonly char[] VALID_SPECIAL_USERNAME_SYMBOLS = { '$', '-', '_', '.', '+', '!', '\'', '(', ')', ',' };

        private static bool areUsernameCharactersValid(string username)
        {
            for (int i = 0; i < username.Length; i++)
                if (!isUsernameCharacterValid(username[i]))
                    return false;

            return true;
        }

        private static bool isUsernameCharacterValid(char c)
        {
            if ((c >= 'A' && c <= 'Z') ||
                (c >= 'a' && c <= 'z') ||
                (c >= '0' && c <= '9') ||
                VALID_SPECIAL_USERNAME_SYMBOLS.Contains(c))
                return true;

            return false;
        }

        public static void CheckPassword(string password)
        {
            if (password == null)
                ThrowError("Password was null.");

            if (password.Length != 64)
                ThrowError("Password was not correct length.");

            for (int i = 0; i < password.Length; i++)
                if (!isHex(password[i]))
                    ThrowError("Password had invalid characters.");
        }

        private static bool isHex(char c)
        {
            if (c >= '0' && c <= '9')
                return true;

            if (c >= 'a' && c <= 'f')
                return true;

            return false;
        }
    }
}
