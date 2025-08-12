using Dapper;
using System.Collections.Generic;

public class ActivityParticipationRepository
{
    private readonly OracleDb _db;
    public ActivityParticipationRepository(OracleDb db) => _db = db;

    // 报名：写入状态，注册时间可传空，空则用当前时间
    public void Register(ActivityParticipation ap)
    {
        using var conn = _db.CreateConnection();
        var sql = @"
            INSERT INTO SYS.ACTIVITYPARTICIPATION
                (ACTIVITY_ID, ELDERLY_ID, STATUS, REGISTRATION_TIME)
            VALUES
                (:ActivityId, :ElderlyId, :Status, NVL(:RegistrationTime, SYSDATE))";
        conn.Execute(sql, new
        {
            ap.ActivityId,
            ap.ElderlyId,
            ap.Status,
            ap.RegistrationTime
        });
    }

    // 签到：置为“已参加”，记录签到时间（可传空 -> SYSDATE）
    public void SignIn(int elderlyId, int activityId)
    {
        using var conn = _db.CreateConnection();
        var sql = @"
            UPDATE SYS.ACTIVITYPARTICIPATION
               SET STATUS = '已参加',
                   CHECK_IN_TIME = NVL(:CheckInTime, SYSDATE)
             WHERE ELDERLY_ID = :elderlyId
               AND ACTIVITY_ID = :activityId";
        conn.Execute(sql, new { elderlyId, activityId, CheckInTime = (object?)null });
    }

    // 按活动查询
    public IEnumerable<ActivityParticipation> GetByActivity(int activityId)
    {
        using var conn = _db.CreateConnection();
        var sql = @"
            SELECT PARTICIPATION_ID  AS ParticipationId,
                   ACTIVITY_ID        AS ActivityId,
                   ELDERLY_ID         AS ElderlyId,
                   STATUS             AS Status,
                   REGISTRATION_TIME  AS RegistrationTime,
                   CHECK_IN_TIME      AS CheckInTime,
                   FEEDBACK           AS Feedback
              FROM SYS.ACTIVITYPARTICIPATION
             WHERE ACTIVITY_ID = :activityId";
        return conn.Query<ActivityParticipation>(sql, new { activityId });
    }

    // 按老人查询
    public IEnumerable<ActivityParticipation> GetByElder(int elderlyId)
    {
        using var conn = _db.CreateConnection();
        var sql = @"
            SELECT PARTICIPATION_ID  AS ParticipationId,
                   ACTIVITY_ID        AS ActivityId,
                   ELDERLY_ID         AS ElderlyId,
                   STATUS             AS Status,
                   REGISTRATION_TIME  AS RegistrationTime,
                   CHECK_IN_TIME      AS CheckInTime,
                   FEEDBACK           AS Feedback
              FROM SYS.ACTIVITYPARTICIPATION
             WHERE ELDERLY_ID = :elderlyId";
        return conn.Query<ActivityParticipation>(sql, new { elderlyId });
    }
}
