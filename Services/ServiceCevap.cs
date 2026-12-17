namespace WebProgVetKlinik.Services
{
    public class ServiceCevap
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }

        public static ServiceCevap Ok() => new() { Success = true };
        public static ServiceCevap Fail(string message) => new() { Success = false, ErrorMessage = message };
    }
}
