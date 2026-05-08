using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Konscious.Security.Cryptography;
using System.Security.Cryptography;

namespace OAIP_Labaratory_10
{
    public class Artist
    {
        public int Id { get; set; }
        public string Surname { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = "User";
        public string Phone { get; set; } = null!;
        public string ArtDirection { get; set; } = null!;
        public DateTime DateFirstExhibition { get; set; }
        public DateTime Birthday { get; set; }

        public Artist() { }

        public Artist(int id,
            string surname, string name, string email,
            string password, string role,
            string phone, string artDirection,
            DateTime dateFirstExhibition, DateTime birthday)
        {
            Id = id;
            Surname = surname;
            Name = name;
            Email = email;
            Password = password;
            Role = role;
            Phone = phone;
            ArtDirection = artDirection;
            DateFirstExhibition = dateFirstExhibition;
            Birthday = birthday;
        }
    }
}
