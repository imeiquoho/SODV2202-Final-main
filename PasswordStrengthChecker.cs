using System.Text.RegularExpressions;

namespace SODV2202_Final
{
    public class PasswordStrengthChecker
    {
        // -----------------------------
        // MAIN METHOD used by Form1.cs
        // -----------------------------
        public string Evaluate(string password)
        {
            // This returns text only (for display)
            return EvaluateStrength(password);
        }

        // -----------------------------
        // NEW METHOD: numeric score (0-100)
        // -----------------------------
        public int EvaluateNumeric(string password)
        {
            int score = 0;

            if (!string.IsNullOrEmpty(password))
            {
                if (password.Length >= 8) score++;
                if (Regex.IsMatch(password, "[A-Z]")) score++;
                if (Regex.IsMatch(password, "[0-9]")) score++;
                if (Regex.IsMatch(password, "[^a-zA-Z0-9]")) score++;
            }

            // Map score 0-4 to 0-100 for progress bar
            return score switch
            {
                0 => 20,
                1 => 40,
                2 => 60,
                3 => 80,
                4 => 100,
                _ => 0
            };
        }

        // -----------------------------
        // Logic preserved: text version
        // -----------------------------
        private string EvaluateStrength(string password)
        {
            if (string.IsNullOrEmpty(password)) return "Very Weak";

            int score = 0;
            if (password.Length >= 8) score++;
            if (Regex.IsMatch(password, "[A-Z]")) score++;
            if (Regex.IsMatch(password, "[0-9]")) score++;
            if (Regex.IsMatch(password, "[^a-zA-Z0-9]")) score++;

            return score switch
            {
                0 => "Very Weak",
                1 => "Weak",
                2 => "Moderate",
                3 => "Strong",
                _ => "Very Strong"
            };
        }

        // ---------------------------------------------------
        // EXTRA: Used for DB password history saving + filter
        // ---------------------------------------------------
        public PasswordStrengthDetails ComputeDetails(string password)
        {
            return new PasswordStrengthDetails
            {
                Length = password.Length,
                ContainsUppercase = Regex.IsMatch(password, "[A-Z]"),
                ContainsNumbers = Regex.IsMatch(password, "[0-9]"),
                ContainsSymbols = Regex.IsMatch(password, "[^a-zA-Z0-9]")
            };
        }
    }

    // Helper class used for filtering and DB
    public class PasswordStrengthDetails
    {
        public int Length { get; set; }
        public bool ContainsUppercase { get; set; }
        public bool ContainsNumbers { get; set; }
        public bool ContainsSymbols { get; set; }
    }
}
