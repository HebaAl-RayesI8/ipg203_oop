using System;
using System.Collections.Generic;
using FitnessCenter.Models;
using FitnessCenter.Services;

namespace FitnessCenter.Services
{
    public delegate void MembershipExpiredHandler(string memberName);

    public class TrainingCenter
    {
        private string centerName;
        private string location;
        private List<Member> members;

        public event MembershipExpiredHandler OnMembershipExpired;

        public string CenterName
        {
            get { return centerName; }
            set { centerName = value; }
        }

        public string Location
        {
            get { return location; }
            set { location = value; }
        }

        public TrainingCenter(string centerName, string location)
        {
            this.centerName = centerName;
            this.location = location;
            this.members = new List<Member>();
        }

        public void AddMember(Member member)
        {
            if (!DataValidator.IsValidName(member.Name) || !DataValidator.IsValidEmail(member.Email))
            {
                Console.WriteLine($"  [ERROR] Failed to add member — invalid data provided.");
                return;
            }
            members.Add(member);
            Console.WriteLine($"  Member '{member.Name}' added successfully.");
        }

        public void StartAllTrainings()
        {
            Console.WriteLine($"\n========== Training Sessions at {centerName} ==========");
            foreach (Member member in members)
            {
                member.Train();
            }
        }

        public void DisplayAllMembers()
        {
            Console.WriteLine($"\n========== Registered Members — {centerName} ==========");
            foreach (Member member in members)
            {
                member.DisplayDetails();
            }
            Console.WriteLine($"--------------------------------------------------");
            Console.WriteLine($"Total Members: {Member.TotalMembers}");
        }

        public void NotifyExpiredMemberships(List<string> expiredNames)
        {
            Console.WriteLine("\n========== Membership Expiry Notifications ==========");
            foreach (string name in expiredNames)
            {
                OnMembershipExpired?.Invoke(name);
            }
        }
    }
}