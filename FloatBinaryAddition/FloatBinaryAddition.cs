namespace FloatBinaryAddition
{
    public class FloatBinaryAddition
    {
        /// <summary>
        /// Performs binary addition of two float numbers.
        /// </summary>
        public string FloatToBinary(float number)
        {
            int bits = BitConverter.SingleToInt32Bits(number);
            return Convert.ToString(bits, 2).PadLeft(32, '0');
        }
        /// <summary>
        /// Converts a 32-bit binary string back to float.
        /// </summary>
        public float BinaryToFloat(string binary)
        {
            int bits = Convert.ToInt32(binary, 2);
            return BitConverter.Int32BitsToSingle(bits);
        }
        /// <summary>
        /// Performs addition of two floats using binary representation.
        /// </summary>
        public float AddFloats(float a, float b)
        {
            string binA = FloatToBinary(a);
            string binB = FloatToBinary(b);
            int expA = Convert.ToInt32(binA.Substring(1, 8), 2);
            int expB = Convert.ToInt32(binB.Substring(1, 8), 2);
            long mantA = Convert.ToInt64("1" + binA.Substring(9), 2);
            long mantB = Convert.ToInt64("1" + binB.Substring(9), 2);
            // Align exponents
            while (expA < expB)
            {
                mantA >>= 1;
                expA++;
            }
            while (expB < expA)
            {
                mantB >>= 1;
                expB++;
            }
            long sumMant = mantA + mantB;
            int resultExp = expA;
            // Normalize if mantissa exceeds 24 bits
            if ((sumMant & (1L << 24)) != 0)
            {
                sumMant >>= 1;
                resultExp++;
            }
            // Take 23 bits for mantissa
            long mantissaResult = sumMant & 0x7FFFFF;
            string resultBinary = "0" + Convert.ToString(resultExp, 2).PadLeft(8, '0') +
                                  Convert.ToString(mantissaResult, 2).PadLeft(23, '0');
            return BinaryToFloat(resultBinary);
        }
        /// <summary>
        /// Displays the binary representation of inputs and result.
        /// </summary>
        public void DisplayBinaryAddition(float a, float b)
        {
            string binA = FloatToBinary(a);
            string binB = FloatToBinary(b);
            float sum = AddFloats(a, b);
            string binSum = FloatToBinary(sum);
            Console.WriteLine($"A: {a} -> {binA}");
            Console.WriteLine($"B: {b} -> {binB}");
            Console.WriteLine($"Sum: {sum} -> {binSum}");
        }
    }
}
