namespace ASM_FOOD.Services
{
    /// <summary>
    /// Service for generating VietQR dynamic QR codes
    /// </summary>
    public class VietQRService
    {
        // VA account from Sepay
        private const string BankAccount = "VQRQAGOKB0590";
        private const string BankCode = "MBBank";
        private const string AccountName = "CHU LUONG NGOC ANH";

        /// <summary>
        /// Generate dynamic QR code URL for order payment
        /// Uses short format: just order ID (e.g., "123" for order 123)
        /// </summary>
        public string GenerateQRUrl(int orderId, decimal amount)
        {
            var description = orderId.ToString(); // Just the order ID number
            var amountParam = ((int)amount).ToString(); // Convert to integer (VND doesn't use decimals)
            
            return $"https://qr.sepay.vn/img?acc={BankAccount}&bank={BankCode}&amount={amountParam}&des={description}";
        }

        /// <summary>
        /// Get payment description for order - just the order ID
        /// </summary>
        public string GetPaymentDescription(int orderId)
        {
            return orderId.ToString();
        }

        /// <summary>
        /// Parse order ID from payment description
        /// Tries multiple formats:
        /// 1. Just numbers (e.g., "123")
        /// 2. DH prefix format (e.g., "DH000123")
        /// 3. Any number found in the string
        /// </summary>
        public int? ParseOrderIdFromDescription(string? description)
        {
            if (string.IsNullOrWhiteSpace(description))
                return null;

            // Try 1: Direct number parse (e.g., "123" or "000123")
            if (int.TryParse(description.Trim(), out int directOrderId))
                return directOrderId;

            // Try 2: Find DH prefix format (e.g., "DH000123")
            var dhMatch = System.Text.RegularExpressions.Regex.Match(
                description, 
                @"DH\s*(\d+)", 
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            
            if (dhMatch.Success && int.TryParse(dhMatch.Groups[1].Value, out int dhOrderId))
                return dhOrderId;

            // Try 3: Find any number in the string
            var numberMatch = System.Text.RegularExpressions.Regex.Match(description, @"\d+");
            if (numberMatch.Success && int.TryParse(numberMatch.Value, out int anyOrderId))
                return anyOrderId;

            return null;
        }

        /// <summary>
        /// Get bank account info
        /// </summary>
        public (string Account, string Bank, string Name) GetBankInfo()
        {
            return (BankAccount, BankCode, AccountName);
        }
    }
}
