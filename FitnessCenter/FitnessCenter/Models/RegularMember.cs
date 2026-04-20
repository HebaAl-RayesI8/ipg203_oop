using System;

namespace FitnessCenter.Models
{
    public class RegularMember : Member
    {
        private int sessionsPerWeek;

        public int SessionsPerWeek
        {
            get { return sessionsPerWeek; }
            set
            {
                if (value > 0 && value <= 7)
                    sessionsPerWeek = value;
            }
        }

        public RegularMember(string name, string email, int sessionsPerWeek) : base(name, email)
        {
            this.sessionsPerWeek = sessionsPerWeek;
        }

        public override void Train()
        {
            Console.WriteLine($"  [Regular] {Name} is attending {sessionsPerWeek} group session(s) this week.");
        }

        public override string GetMembershipInfo()
        {
            return base.GetMembershipInfo() + $" | Type: Regular | Sessions/Week: {sessionsPerWeek}";
        }
    }
}