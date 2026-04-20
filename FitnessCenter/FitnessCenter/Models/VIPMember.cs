using System;

namespace FitnessCenter.Models
{
    public class VIPMember : Member
    {
        private string privateRoomCode;
        private double monthlyFee;

        public string PrivateRoomCode
        {
            get { return privateRoomCode; }
        }

        public double MonthlyFee
        {
            get { return monthlyFee; }
        }

        public VIPMember(string name, string email, string privateRoomCode, double monthlyFee) : base(name, email)
        {
            this.privateRoomCode = privateRoomCode;
            this.monthlyFee = monthlyFee;
        }

        public override void Train()
        {
            Console.WriteLine($"  [VIP] {Name} is using private room '{privateRoomCode}' — Monthly fee: ${monthlyFee}.");
        }

        public override string GetMembershipInfo()
        {
            return base.GetMembershipInfo() + $" | Type: VIP | Room: {privateRoomCode} | Fee: ${monthlyFee}";
        }
    }
}