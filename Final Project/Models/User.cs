using System;
using System.Collections.Generic;
using System.Text;
namespace Final_Project.Models
{
    public class User
    {
        private string _password;

        public int Id { get; set; }
        public string Fullname { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }

        public string Password
        {
            get { return _password; }
            set
            {
                if (!string.IsNullOrEmpty(value) && value.Length >= 8)
                {
                    _password = value;
                }
            }
        }

        public User(int id, string fullname, string email, string password, string role = "Viewer")
        {
            Id = id;
            Fullname = fullname;
            Email = email;
            Password = password;
            Role = role;
        }

        public bool ChangePassword(string newPassword)
        {
            if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 8 || newPassword == _password)
            {
                return false;
            }

            _password = newPassword;
            return true;
        }

        public override string ToString()
        {
            return $"{Id}|{Fullname}|{Email}|{Password}|{Role}";
        }
    }
}
