using System;

namespace Gestion_de_items_confiamed.Models
{
    public enum Relevance
    {
        Low,
        High
    }

    public enum Status
    {
        Pending,
        Completed
    }

    public class WorkItem
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime DueDate { get; set; }
        public Relevance Relevance { get; set; }
        public Status Status { get; set; }
        public string AssignedTo { get; set; }
    }
}
