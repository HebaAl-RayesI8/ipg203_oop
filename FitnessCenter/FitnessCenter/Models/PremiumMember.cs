using System;

namespace FitnessCenter.Models
{
    public class PremiumMember : Member
    {
        private string trainerName;
        private int trainingHoursPerMonth;

        public string TrainerName
        {
            get { return trainerName; }
            set { trainerName = value; }
        }

        public int TrainingHoursPerMonth
        {
            get { return trainingHoursPerMonth; }
            set
            {
                if (value > 0)
                    trainingHoursPerMonth = value;
            }
        }

        public PremiumMember(string name, string email, string trainerName, int hoursPerMonth) : base(name, email)
        {
            this.trainerName = trainerName;
            this.trainingHoursPerMonth = hoursPerMonth;
        }

        public override void Train()
        {
            Console.WriteLine($"  [Premium] {Name} is training with {trainerName} — {trainingHoursPerMonth} hours/month.");
        }

        public override string GetMembershipInfo()
        {
            return base.GetMembershipInfo() + $" | Type: Premium | Trainer: {trainerName} | Hours/Month: {trainingHoursPerMonth}";
        }
    }
}