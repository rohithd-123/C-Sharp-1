
    public class BinaryFloatHelper
    {
        // Convert float/double to binary string
        public string ConvertFloatToBinary(double number, int fractionBits = 23)
        {
            bool isNegative = number < 0;
            if (isNegative) number = -number;

            long integerPart = (long)Math.Floor(number);
            double fractionalPart = number - integerPart;

            string integerBinary = Convert.ToString(integerPart, 2);

            string fractionalBinary = "";
            int count = 0;
            while (fractionalPart > 0 && count < fractionBits)
            {
                fractionalPart *= 2;
                if (fractionalPart >= 1)
                {
                    fractionalBinary += "1";
                    fractionalPart -= 1;
                }
                else
                {
                    fractionalBinary += "0";
                }
                count++;
            }

            string result = (isNegative ? "-" : "") + integerBinary;
            if (fractionalBinary != "") result += "." + fractionalBinary;

            return result;
        }

        // Add two binary strings with fractions
        public string AddBinaryStrings(string binary1, string binary2)
        {
            string[] parts1 = binary1.Split('.');
            string[] parts2 = binary2.Split('.');

            string integer1 = parts1[0];
            string fractional1 = parts1.Length > 1 ? parts1[1] : "";
            string integer2 = parts2[0];
            string fractional2 = parts2.Length > 1 ? parts2[1] : "";

            int maxFractionLength = Math.Max(fractional1.Length, fractional2.Length);
            fractional1 = fractional1.PadRight(maxFractionLength, '0');
            fractional2 = fractional2.PadRight(maxFractionLength, '0');

            string sumFraction = "";
            int carry = 0;

            for (int i = maxFractionLength - 1; i >= 0; i--)
            {
                int bit1 = fractional1[i] - '0';
                int bit2 = fractional2[i] - '0';
                int sum = bit1 + bit2 + carry;
                sumFraction = (sum % 2) + sumFraction;
                carry = sum / 2;
            }

            int maxIntegerLength = Math.Max(integer1.Length, integer2.Length);
            integer1 = integer1.PadLeft(maxIntegerLength, '0');
            integer2 = integer2.PadLeft(maxIntegerLength, '0');

            string sumInteger = "";
            for (int i = maxIntegerLength - 1; i >= 0; i--)
            {
                int bit1 = integer1[i] - '0';
                int bit2 = integer2[i] - '0';
                int sum = bit1 + bit2 + carry;
                sumInteger = (sum % 2) + sumInteger;
                carry = sum / 2;
            }

            if (carry > 0) sumInteger = "1" + sumInteger;

            return sumFraction.TrimEnd('0') == "" ? sumInteger : sumInteger + "." + sumFraction.TrimEnd('0');
        }

        // Convert binary string to float/double
        public double ConvertBinaryToFloat(string binary)
        {
            string[] parts = binary.Split('.');
            string integerPart = parts[0];
            string fractionalPart = parts.Length > 1 ? parts[1] : "";

            double result = 0;
            int power = 0;

            for (int i = integerPart.Length - 1; i >= 0; i--)
            {
                if (integerPart[i] == '1') result += Math.Pow(2, power);
                power++;
            }

            for (int i = 0; i < fractionalPart.Length; i++)
            {
                if (fractionalPart[i] == '1') result += Math.Pow(2, -(i + 1));
            }

            return result;
        }

        // Validate inputs
        public bool TryParseInputs(string input1, string input2, out double number1, out double number2, out string errorMessage)
        {
            number1 = 0;
            number2 = 0;

            bool valid1 = double.TryParse(input1, out number1);
            bool valid2 = double.TryParse(input2, out number2);

            if (!valid1 || !valid2)
            {
                errorMessage = "Invalid input. Please enter valid float numbers.";
                return false;
            }

            errorMessage = "";
            return true;
        }

        // Compute sum and return all results
        public (bool isValid, string errorMessage, string binary1, string binary2, string sumBinary, double sumFloat) ComputeSum(string input1, string input2)
        {
            if (!TryParseInputs(input1, input2, out double number1, out double number2, out string errorMessage))
            {
                return (false, errorMessage, "", "", "", 0);
            }

            string binary1 = ConvertFloatToBinary(number1);
            string binary2 = ConvertFloatToBinary(number2);
            string sumBinary = AddBinaryStrings(binary1, binary2);
            double sumFloat = ConvertBinaryToFloat(sumBinary);

            return (true, "", binary1, binary2, sumBinary, sumFloat);
        }
    }