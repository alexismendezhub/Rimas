namespace Rimas.Helpers
{
    public class StringsHelper
    {
        public static string SplitByUppercase(string value)
        {
            System.Text.StringBuilder result = new System.Text.StringBuilder();

            for (int i = 0; i < value.Length; i++)
            {
                Char character = value[i];

                if (i > 0 && i < value.Length - 1)
                {
                    if (Char.IsUpper(character) && (!Char.IsUpper(value[i - 1]) || !Char.IsUpper(value[i + 1])))
                        result.Append(' ');

                }
                else if (i > 0 && i == value.Length - 1)
                {
                    if (Char.IsUpper(character) && (!Char.IsUpper(value[i - 1])))
                        result.Append(' ');

                }
                result.Append(character);
            }

            return result.ToString();
        }
    }
}