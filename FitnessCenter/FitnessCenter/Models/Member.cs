using System;
using FitnessCenter.Interfaces;

namespace FitnessCenter.Models
{
    public abstract class Member : ITrainable
    {
        private int id;
        private string name;
        private string email;
        private DateTime joinDate;
        private static int totalMembers = 0;

        public int Id
        {
            get { return id; }
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    name = value;
            }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public DateTime JoinDate
        {
            get { return joinDate; }
        }

        public static int TotalMembers
        {
            get { return totalMembers; }
        }

        protected Member(string name, string email)
        {
            totalMembers++;
            this.id = totalMembers;
            this.name = name;
            this.email = email;
            this.joinDate = DateTime.Now;
        }

        public abstract void Train();

        public virtual string GetMembershipInfo()
        {
            return $"[ID: {id}] Name: {name} | Email: {email} | Joined: {joinDate.ToShortDateString()}";
        }

        public virtual void DisplayDetails()
        {
            Console.WriteLine(GetMembershipInfo());
        }
    }
}