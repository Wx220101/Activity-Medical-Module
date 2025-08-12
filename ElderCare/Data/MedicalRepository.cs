using Dapper;
using System.Collections.Generic;

public class MedicalRepository
{
    private readonly OracleDb _db;
    public MedicalRepository(OracleDb db) => _db = db;

    // 语音助手：按老人查询所有提醒
    public IEnumerable<VoiceAssistantReminder> GetReminders(int elderlyId)
    {
        using var conn = _db.CreateConnection();
        var sql = @"
            SELECT  REMINDER_ID        AS ReminderId,
                    ORDER_ID           AS OrderId,
                    ELDERLY_ID         AS ElderlyId,
                    REMINDER_TIME      AS ReminderTime,
                    REMINDER_COUNT     AS ReminderCount,
                    REMINDER_STATUS    AS ReminderStatus
            FROM    VOICEASSISTANTREMINDER
            WHERE   ELDERLY_ID = :elderlyId
            ORDER BY REMINDER_TIME DESC";
        return conn.Query<VoiceAssistantReminder>(sql, new { elderlyId });
    }

    // 语音助手：新增提醒（ORDER_ID 可选）
    public int AddReminder(int elderlyId, DateTime reminderTime, long? orderId = null)
    {
        using var conn = _db.CreateConnection();
        var sql = @"
            INSERT INTO VOICEASSISTANTREMINDER
                (ORDER_ID, ELDERLY_ID, REMINDER_TIME, REMINDER_COUNT, REMINDER_STATUS)
            VALUES
                (:OrderId, :ElderlyId, :ReminderTime, 0, '待提醒')";
        return conn.Execute(sql, new
        {
            OrderId = orderId,
            ElderlyId = elderlyId,
            ReminderTime = reminderTime
        });
    }

    // 语音助手：确认提醒（状态改“已确认”，计数 +1）
    public int ConfirmReminder(long reminderId)
    {
        using var conn = _db.CreateConnection();
        var sql = @"
            UPDATE VOICEASSISTANTREMINDER
               SET REMINDER_STATUS = '已确认',
                   REMINDER_COUNT  = NVL(REMINDER_COUNT, 0) + 1
             WHERE REMINDER_ID = :Id";
        return conn.Execute(sql, new { Id = reminderId });
    }

    // 上报一次健康监测数据 -> 与阈值表比对，超限则写预警
    // 只用你给出的阈值表和预警表字段；ALERT_TIME 用 SYSDATE
    public void ReportHealth(HealthMonitoringRecord record)
    {
        using var conn = _db.CreateConnection();

        // 取该老人该指标的阈值
        var th = conn.QueryFirstOrDefault<(double MinValue, double MaxValue)>(@"
            SELECT  MIN_VALUE AS MinValue,
                    MAX_VALUE AS MaxValue
            FROM    HEALTHTHRESHOLDS
            WHERE   ELDERLY_ID = :elderlyId
            AND     DATA_TYPE  = :metric
            FETCH FIRST 1 ROWS ONLY",
            new { elderlyId = record.ElderlyId, metric = record.Metric });

        // 有阈值并且超限 -> 写 HEALTHALERTS
        if (th != default && (record.Value < th.MinValue || record.Value > th.MaxValue))
        {
            conn.Execute(@"
                INSERT INTO HEALTHALERTS
                    (ELDERLY_ID, ALERT_TYPE, ALERT_TIME, ALERT_VALUE, STATUS)
                VALUES
                    (:ElderlyId, :AlertType, SYSDATE, :AlertValue, '待处理')",
                new
                {
                    ElderlyId = record.ElderlyId,
                    AlertType = record.Metric,
                    AlertValue = record.Value.ToString()
                });
        }
    }

    // 查询某位老人的预警
    public IEnumerable<HealthAlert> GetAlerts(int elderlyId)
    {
        using var conn = _db.CreateConnection();
        var sql = @"
            SELECT  ALERT_ID            AS AlertId,
                    ELDERLY_ID          AS ElderlyId,
                    ALERT_TYPE          AS AlertType,
                    ALERT_TIME          AS AlertTime,
                    ALERT_VALUE         AS AlertValue,
                    NOTIFIED_STAFF_ID   AS NotifiedStaffId,
                    STATUS              AS Status
            FROM    HEALTHALERTS
            WHERE   ELDERLY_ID = :elderlyId
            ORDER BY ALERT_TIME DESC";
        return conn.Query<HealthAlert>(sql, new { elderlyId });
    }

}
