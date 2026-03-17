using ConsoleApp1.Models;

namespace ConsoleApp1.Services
{
    public class RentalService
    {
        private List<Rental> _rentals = new List<Rental>();

        public void RentItem(User user, Equipment item)
        {
            if (!item.IsAvailable)
            {
                Console.WriteLine($"Error: {item.Name} is currently unavailable.");
                return;
            }

            int activeCount =

                _rentals.Count(r => r.Renter.Id == user.Id && r.ActualReturnDate == null);
            if (activeCount >= user.MaxRentalLimit)
            {
                Console.WriteLine($"Error: {user.FirstName} has reached their limit of {user.MaxRentalLimit} items.");
                return;
            }

            var newRental =

                new Rental
                {
                    Renter = user,
                    Item = item,
                    RentalDate = DateTime.Now,
                    DueDate = DateTime.Now.AddDays(7)
                };

            _rentals.Add(newRental);
            item.IsAvailable = false;
            Console.WriteLine($"Success: {item.Name} rented to {user.FirstName}.");
        }

        public void ReturnItem(Equipment item)
        {
            var rental = _rentals.FirstOrDefault(r => r.Item.Id == item.Id && r.ActualReturnDate == null);

            if (rental != null)
            {
                rental.ActualReturnDate = DateTime.Now;
                item.IsAvailable = true;

                if (rental.ActualReturnDate > rental.DueDate)
                {
                    rental.PenaltyFee = 50.00m;
                    Console.WriteLine($"Late return! Penalty: {rental.PenaltyFee}");
                }
                else
                {
                    Console.WriteLine("Returned on time. No penalty.");
                }
            }
        }

        public void ShowReport()
        {
            Console.WriteLine($"Total Rentals: {_rentals.Count}");
            foreach (var r in _rentals)
            {
                string status = r.ActualReturnDate == null ? "Active" : "Returned";
                Console.WriteLine($"- {r.Item.Name} rented by {r.Renter.LastName} ({status})");
            }
        }
    }
}