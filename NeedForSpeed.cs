class RemoteControlCar
{
    int speed;
    int batteryDrain;
    int drive;
    int battery =100;
    public RemoteControlCar(int speed , int batteryDrain){
        this.speed = speed;
        this.batteryDrain = batteryDrain;
    }

    public void Drive()
    {
        if(battery>=batteryDrain){
            drive += speed;
            battery -=  batteryDrain;
        }else{
            Console.WriteLine("Battery is low");
        }
    }
    
    public bool BatteryDrained()
    {
        if(battery<batteryDrain){
            return true;
        }else{
            return false;
        }
    }

    public int DistanceDriven()
    {
        return drive;
    }

    public static RemoteControlCar Nitro()
    {
        RemoteControlCar nitro_car = new RemoteControlCar(50, 4);
        return nitro_car;
    }
}

class RaceTrack
{
    int distance;
    public RaceTrack(int distance){
        this.distance = distance;
    }

    public bool TryFinishTrack(RemoteControlCar car)
    {
        while(!car.BatteryDrained()&& car.DistanceDriven()<distance){
            car.Drive();
        }
        return car.DistanceDriven() >= distance;
        
    }
}
