using System;
using System.Collections.Generic;
using FitnessCenter.Models;
using FitnessCenter.Services;

namespace FitnessCenter
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("======================================================");
            Console.WriteLine("      Fitness Center Management System");
            Console.WriteLine("======================================================\n");

            TrainingCenter center = new TrainingCenter("Elite Fitness Center", "Damascus, Syria");

            center.OnMembershipExpired += (memberName) =>
            {
                Console.WriteLine($"  [NOTIFICATION] Membership expired for: {memberName}. Please renew your subscription.");
            };

            Console.WriteLine("--- Adding Members ---");

            RegularMember m1 = new RegularMember("Ahmad Saleh", "ahmad@gmail.com", 3);
            PremiumMember m2 = new PremiumMember("Lina Hassan", "lina@gmail.com", "Coach Omar", 12);
            VIPMember m3 = new VIPMember("Kareem Nasser", "kareem@gmail.com", "VIP-01", 300.0);
            RegularMember m4 = new RegularMember("Sara Mahmoud", "sara@gmail.com", 5);
            PremiumMember m5 = new PremiumMember("Nour Ali", "nour@gmail.com", "Coach Rima", 8);

            center.AddMember(m1);
            center.AddMember(m2);
            center.AddMember(m3);
            center.AddMember(m4);
            center.AddMember(m5);

            center.DisplayAllMembers();

            center.StartAllTrainings();

            List<string> expiredList = new List<string>() { "Ahmad Saleh", "Sara Mahmoud" };
            center.NotifyExpiredMemberships(expiredList);

            Console.WriteLine($"\n>>> Total members registered in the system: {Member.TotalMembers}");
            Console.WriteLine("\n==================== Program Ended ====================");
        }
    }
}