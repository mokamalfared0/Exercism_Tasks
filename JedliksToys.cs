class RemoteControlCar
{
    public static RemoteControlCar Buy() => new RemoteControlCar();
    
    private int _batteryPercentage = 100;
    private int _distance = 0;
    
    public string DistanceDisplay() => $"Driven {_distance} meters";

    public string BatteryDisplay()
    {
        if(_batteryPercentage>0){
            return $"Battery at {_batteryPercentage}%";
        }else{
            return "Battery empty";
        }
    }

    public void Drive()
    {
        if(_batteryPercentage>0){
            _distance += 20;
            _batteryPercentage -=1;
        }
    }
}
