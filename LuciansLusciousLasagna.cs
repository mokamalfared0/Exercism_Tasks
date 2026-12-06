class Lasagna
{
    int minutes_in_oven = 40;
    
    public int ExpectedMinutesInOven() => minutes_in_oven;

    public int RemainingMinutesInOven(int actual_minutes) => minutes_in_oven - actual_minutes;

    public int PreparationTimeInMinutes(int number_of_layers) => 2*number_of_layers;

    public int ElapsedTimeInMinutes(int number_of_layers , int time_in_oven) => (2*number_of_layers) + time_in_oven;
}
