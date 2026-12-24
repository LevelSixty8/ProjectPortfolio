namespace CypherMvcClient.Models
{
    public class CypherViewModel
    {
        public string InputText { get; set; }
        public int Seed { get; set; } = 2;
        public string Result { get; set; }
        public string ErrorMessage { get; set; }
    }
}
