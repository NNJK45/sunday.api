namespace SUNDAY.DTO.Ticket.Results
{
    public class Result
    {
        public bool Success { get; set; } = false;
        public string Message { get; set; } = string.Empty;
        public TicketResult? TicketResult { get; set; }

    }
}
