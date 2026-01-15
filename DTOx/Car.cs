namespace DTOx
{
    public class Car
    {
        public int year { get; set; }

        public string make { get; set; }

        public Car() { }

        public Car(int year, string make)
        {
            this.year = year;
            this.make = make;
        }
    }
}
