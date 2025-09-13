namespace Gestion_de_usuarios_confiamed.Models
{
    public class User
    {
        public string Username { get; set; }
        public int AssignedItemsCount { get; set; }
        public int PendingItemsCount { get; set; }
        public int HighRelevanceItemsCount { get; set; }
    }
}