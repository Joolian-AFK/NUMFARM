
public static class RomanNumerals
{
    // used to convert any number into a Roman Numeral, useful for Numball Generator Upgrades
    public static string NumberToNumeral(int number)
    {
        // number to numeral values
        int[] numbers = { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };
        string[] numerals = { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };

        int index = 0;
        string numeral = "";

        while(number > 0)
        {
            if (numbers[index] <= number)
            {
                numeral += numerals[index];
                number -= numbers[index];
            }
            else
            {
                index++;
            }
        }

        return numeral;
    }
}
