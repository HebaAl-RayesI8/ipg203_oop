namespace FitnessCenter.Services
{
    public static class DataValidator
    {
        public static bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) && name.Trim().Length >= 3;
        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;
            return email.Contains("@") && email.Contains(".") && email.Length >= 6;
        }

        public static bool IsValidSessionCount(int count)
        {
            return count > 0 && count <= 7;
        }

        public static bool IsValidFee(double fee)
        {
            return fee > 0;
        }
    }
}