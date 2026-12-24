namespace CypherSoapServiceApp
{
    public class Service1 : IService1
    {
        private int NormalizeSeed(int seed)
        {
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

        public string cypherencrypt(string enstr, int seed)
        {
            if (enstr == null)
            {
                return "";
            }

            seed = NormalizeSeed(seed);
            char[] result = new char[enstr.Length];

            for (int i = 0; i < enstr.Length; i++)
            {
                int eo = (i % 2 == 0) ? 2 : 3;
                int x = seed + eo;
                result[i] = (char)(enstr[i] + x);
            }

            return new string(result);
        }

        public string cypherdecrypt(string destr, int seed)
        {
            if (destr == null)
            {
                return "";
            }

            seed = NormalizeSeed(seed);
            char[] result = new char[destr.Length];

            for (int i = 0; i < destr.Length; i++)
            {
                int eo = (i % 2 == 0) ? 2 : 3;
                int x = seed + eo;
                result[i] = (char)(destr[i] - x);
            }

            return new string(result);
        }
    }
}