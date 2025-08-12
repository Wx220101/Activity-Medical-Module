using Dapper;
using System.Data;

public class ActivityRepository
{
    private readonly OracleDb _db;
    public ActivityRepository(OracleDb db) => _db = db;

    public IEnumerable<ActivitySchedule> GetAll() =>
        _db.CreateConnection().Query<ActivitySchedule>("SELECT * FROM ActivitySchedule");

    public ActivitySchedule GetById(int id) =>
        _db.CreateConnection().QueryFirstOrDefault<ActivitySchedule>("SELECT * FROM ActivitySchedule WHERE ActivityId = :id", new { id });

    public void Add(ActivitySchedule a) =>
        _db.CreateConnection().Execute("INSERT INTO ActivitySchedule (ActivityName, ActivityTime, Location, StaffId, Description) VALUES (:ActivityName, :ActivityTime, :Location, :StaffId, :Description)", a);
}
