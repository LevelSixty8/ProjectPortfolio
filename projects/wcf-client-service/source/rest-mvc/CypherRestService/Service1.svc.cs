namespace CypherRestService
{
    public class Service1 : IService1
    {
        public string EncryptMessage(string text, string seed)
        {
            return Transform(text, seed, true);
        }

        public string DecryptMessage(string text, string seed)
        {
            return Transform(text, seed, false);
        }

        private static string Transform(string input, string seedText, bool encrypt)
        {
            if (input == null)
            {
                return "";
            }

            int seed = NormalizeSeed(seedText);
            char[] result = new char[input.Length];

            for (int i = 0; i < input.Length; i++)
            {
                int evenOrOddOffset = (i % 2 == 0) ? 2 : 3;
                int shift = seed + evenOrOddOffset;

                if (encrypt)
                {
                    result[i] = (char)(input[i] + shift);
                }
                else
                {
                    result[i] = (char)(input[i] - shift);
                }
            }

            return new string(result);
        }

        private static int NormalizeSeed(string seedText)
        {
            int seed;

            if (!int.TryParse(seedText, out seed))
            {
                seed = 2;
            }

            if (seed < 2)
            {
                return 2;
            }

            if (seed > 5)
            {
                return 5;
            }

            return seed;
        }
    }
}
