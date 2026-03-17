namespace ConsoleApp1.Models

{
    public class Rental
    {
        public User Renter { get; set; } 
        public Equipment Item { get; set; } 
        public DateTime RentalDate { get; set; } 
        public DateTime DueDate { get; set; } 
        public DateTime? ActualReturnDate { get; set; } 
        public decimal PenaltyFee { get; set; } = 0; 

        public bool IsOverdue => DateTime.Now > DueDate && ActualReturnDate == null;
    }
}