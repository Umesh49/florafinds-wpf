public class ScheduleVisit
{
    private static int lastAssignedID = 0;

    public int ScheduleID { get; private set; }
    public DateTime ScheduleDate { get; set; }
    public TimeSpan ScheduleTime { get; set; }
    public string VolunteerName { get; set; }
    public string ClientName { get; set; }
    public string Status { get; set; }

    public ScheduleVisit()
    {
        ScheduleID = ++lastAssignedID;
    }
}
