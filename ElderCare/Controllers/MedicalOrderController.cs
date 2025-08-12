using Dapper;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;

[ApiController]
[Route("api/[controller]")]
public class MedicalOrderController : ControllerBase
{
    private readonly OracleDb _db;

    public MedicalOrderController(OracleDb db) => _db = db;

    // GET: /api/MedicalOrder
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        using var conn = _db.CreateConnection();
        var sql = @"
            SELECT  ORDER_ID     AS OrderId,
                    ELDERLY_ID   AS ElderlyId,
                    STAFF_ID     AS StaffId,
                    MEDICINE_ID  AS MedicineId,
                    ORDER_DATE   AS OrderDate,
                    DOSAGE       AS Dosage,
                    FREQUENCY    AS Frequency,
                    DURATION     AS Duration
            FROM    MEDICALORDERS
            ORDER BY ORDER_DATE DESC";
        var result = await conn.QueryAsync<MedicalOrder>(sql);
        return Ok(result);
    }

    // POST: /api/MedicalOrder
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] MedicalOrder order)
    {
        if (order == null) return BadRequest("Body 不能为空。");

        using var conn = _db.CreateConnection();
        var sql = @"
            INSERT INTO MEDICALORDERS
                (ELDERLY_ID, STAFF_ID, MEDICINE_ID, ORDER_DATE, DOSAGE, FREQUENCY, DURATION)
            VALUES
                (:ElderlyId, :StaffId, :MedicineId, :OrderDate, :Dosage, :Frequency, :Duration)";
        var rows = await conn.ExecuteAsync(sql, order);
        return rows > 0 ? Ok(new { inserted = rows }) : BadRequest("插入失败");
    }

    // GET: /api/MedicalOrder/by-elderly/123
    [HttpGet("by-elderly/{elderlyId:int}")]
    public async Task<IActionResult> GetByElderly(int elderlyId)
    {
        using var conn = _db.CreateConnection();
        var sql = @"
            SELECT  ORDER_ID     AS OrderId,
                    ELDERLY_ID   AS ElderlyId,
                    STAFF_ID     AS StaffId,
                    MEDICINE_ID  AS MedicineId,
                    ORDER_DATE   AS OrderDate,
                    DOSAGE       AS Dosage,
                    FREQUENCY    AS Frequency,
                    DURATION     AS Duration
            FROM    MEDICALORDERS
            WHERE   ELDERLY_ID = :elderlyId
            ORDER BY ORDER_DATE DESC";
        var result = await conn.QueryAsync<MedicalOrder>(sql, new { elderlyId });
        return Ok(result);
    }
}
