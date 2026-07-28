namespace FoodRescue.API.DTOs
{
    public class UpdateRequestDto
    {
        public int Quantity { get; set; }

        public string RequestStatus { get; set; } = string.Empty;
    }
}
