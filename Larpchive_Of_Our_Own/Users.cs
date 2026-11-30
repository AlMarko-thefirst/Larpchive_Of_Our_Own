using System;
using System.Collections.Generic;
using System.Text;

namespace Larpchive_Of_Our_Own
{
    public class Users : BaseEntity
    {
        private string email;
        private string username;
        private DateTime dateOfCreation;
        private bool isverified;
        private string password;
        public bool IsVerified { get => isverified; set => isverified = value; }
        public string Email { get => email; set => email = value; }
        public DateTime DateOfCreation { get => dateOfCreation; set => dateOfCreation = value; }
        public string Username { get => username; set => username = value; }
        public string Password { get => password; set => password = value; }
    }
}
