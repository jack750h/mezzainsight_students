using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Service
{
    public class LoginService
    {
        private readonly LoginRepo repo;

        public LoginService()
        {
            repo = new LoginRepo();
        }

        public Login ValidateUser(string username, string password)
        {
            return repo.ValidateUser(username, password);
        }

        public bool UpdateLoginTime(int userID)
        {
            return repo.UpdateLoginTime(userID);
        }

        public List<Login> GetAccounts()
        {
            return repo.GetAccounts();
        }

        public Login GetAccount(int userID)
        {
            return repo.GetAccount(userID);
        }

        public List<AccessLevel> GetAccessLevels()
        {
            return repo.GetAccessLevels();
        }

        public bool DoesUsernameExist(string username)
        {
            return repo.DoesUsernameExist(username);
        }

        public Login CreateAccount(Login info)
        {
            return repo.CreateAccount(info);
        }

        public Login EditAccount(Login info)
        {
                return repo.EditAccount(info);
        }

        public bool UpdateSecretKey(int userID, string key)
        {
            return repo.UpdateSecretKey(userID, key);
        }

        #region Validations
        public List<ValidationResult> ValidateLogin(Login login)
        {
            var results = new List<ValidationResult>();

            if (!string.IsNullOrWhiteSpace(login.Username) && login.UserID == 0)
            {
                if (DoesUsernameExist(login.Username))
                {
                    results.Add(new ValidationResult("This username is already taken. Please choose a different one.", new[] { nameof(login.Username) }));
                }
            }

            return results;
        }
        #endregion
    }
}
